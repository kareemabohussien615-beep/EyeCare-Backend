using EyeCare.Api.Common.Constants;
using EyeCare.Api.Common.Exceptions;
using EyeCare.Api.DTOs.Auth;
using EyeCare.Api.Models;
using EyeCare.Api.Repositories.Interfaces;
using EyeCare.Api.Services.Activity;
using EyeCare.Api.Services.Security;
using Microsoft.EntityFrameworkCore;

namespace EyeCare.Api.Services.Auth;

public sealed class RegistrationService : IRegistrationService
{
    private const string PendingStatus = "EmailVerificationRequired";

    private readonly IUnitOfWork _uow;
    private readonly IPasswordHasher _passwordHasher;
    private readonly IEmailVerificationService _emailVerification;
    private readonly IActivityLogService _activityLog;
    private readonly ILogger<RegistrationService> _logger;

    public RegistrationService(
        IUnitOfWork uow,
        IPasswordHasher passwordHasher,
        IEmailVerificationService emailVerification,
        IActivityLogService activityLog,
        ILogger<RegistrationService> logger)
    {
        _uow = uow;
        _passwordHasher = passwordHasher;
        _emailVerification = emailVerification;
        _activityLog = activityLog;
        _logger = logger;
    }

    public async Task<RegistrationResponse> RegisterPatientAsync(RegisterPatientRequest request, CancellationToken ct = default)
    {
        var email = NormalizeEmail(request.Email);
        await EnsureEmailIsFreeAsync(email, ct);

        var user = CreateUser(email, request.Password, request.Phone, Roles.Patient, isActive: true);

        return await CreateAccountAsync(
            user,
            userId => _uow.Patients.AddAsync(new Patient
            {
                UserId = userId,
                FullName = request.FullName.Trim(),
                Gender = NormalizeGender(request.Gender),
                BirthDate = request.BirthDate,
                Address = request.Address.Trim(),
                MedicalNotes = request.MedicalNotes?.Trim()
            }, ct),
            ct);
    }

    public async Task<RegistrationResponse> RegisterDoctorAsync(RegisterDoctorRequest request, CancellationToken ct = default)
    {
        var email = NormalizeEmail(request.Email);
        await EnsureEmailIsFreeAsync(email, ct);

        if (!await _uow.Specializations.AnyAsync(s => s.SpecializationId == request.SpecializationId, ct))
        {
            throw new BadRequestException("The specialization does not exist.");
        }

        var user = CreateUser(email, request.Password, request.Phone, Roles.Doctor, isActive: true);

        return await CreateAccountAsync(
            user,
            userId => _uow.Doctors.AddAsync(new Doctor
            {
                UserId = userId,
                FullName = request.FullName.Trim(),
                LicenseNo = request.LicenseNo.Trim(),
                City = request.City.Trim(),
                ConsultationFee = request.ConsultationFee,
                Bio = request.Bio?.Trim(),
                SpecializationId = request.SpecializationId,
                VerificationStatus = VerificationStatuses.Pending
            }, ct),
            ct);
    }

    public async Task<RegistrationResponse> RegisterPharmacistAsync(RegisterPharmacistRequest request, CancellationToken ct = default)
    {
        var email = NormalizeEmail(request.Email);
        await EnsureEmailIsFreeAsync(email, ct);

        if (!await _uow.Pharmacies.AnyAsync(p => p.PharmacyId == request.PharmacyId, ct))
        {
            throw new BadRequestException("The pharmacy does not exist.");
        }

        // Pending admin approval: the account stays inactive until an admin approves it (A3).
        var user = CreateUser(email, request.Password, request.Phone, Roles.Pharmacist, isActive: false);

        return await CreateAccountAsync(
            user,
            userId => _uow.Pharmacists.AddAsync(new Pharmacist
            {
                UserId = userId,
                PharmacyId = request.PharmacyId,
                LicenseNo = request.LicenseNo.Trim(),
                HireDate = request.HireDate
            }, ct),
            ct);
    }

    private User CreateUser(string email, string password, string phone, string role, bool isActive) => new()
    {
        Email = email,
        PasswordHash = _passwordHasher.Hash(password),
        Role = role,
        Phone = phone.Trim(),
        IsActive = isActive,
        IsEmailVerified = false
    };

    private async Task<RegistrationResponse> CreateAccountAsync(
        User user,
        Func<int, Task> addProfileAsync,
        CancellationToken ct)
    {
        try
        {
            // User and profile are saved together. If the profile fails, the user is rolled back too.
            await _uow.ExecuteInTransactionAsync(async () =>
            {
                await _uow.Users.AddAsync(user, ct);
                await _uow.SaveChangesAsync(ct); // gives us user.UserId

                await addProfileAsync(user.UserId);
                await _uow.SaveChangesAsync(ct);
            });
        }
        catch (DbUpdateException)
        {
            // Two requests with the same email can pass the first check at the same time.
            if (await _uow.Users.AnyAsync(u => u.Email == user.Email, ct))
            {
                throw new ConflictException("EMAIL_ALREADY_EXISTS");
            }

            throw;
        }

        await _activityLog.LogAsync(user.UserId, ActivityActions.UserRegistered);

        // After the commit. A failed email must not undo the registration.
        try
        {
            await _emailVerification.SendAsync(user.UserId, ct);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Could not send the verification email to user {UserId}", user.UserId);
        }

        return new RegistrationResponse(user.UserId, user.Email, user.Role, PendingStatus);
    }

    private async Task EnsureEmailIsFreeAsync(string email, CancellationToken ct)
    {
        if (await _uow.Users.AnyAsync(u => u.Email == email, ct))
        {
            throw new ConflictException("EMAIL_ALREADY_EXISTS");
        }
    }

    private static string NormalizeEmail(string email) => email.Trim().ToLowerInvariant();

    private static string NormalizeGender(string gender)
    {
        var value = gender.Trim();
        return char.ToUpperInvariant(value[0]) + value[1..].ToLowerInvariant();
    }
}