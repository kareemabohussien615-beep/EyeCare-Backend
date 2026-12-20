using System.Linq.Expressions;
using EyeCare.Api.Common.Constants;
using EyeCare.Api.Common.Exceptions;
using EyeCare.Api.Common.Responses;
using EyeCare.Api.DTOs.Doctors;
using EyeCare.Api.Models;
using EyeCare.Api.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace EyeCare.Api.Services.Doctors;

public sealed class DoctorService(IUnitOfWork uow) : IDoctorService
{
    private static readonly Expression<Func<Doctor, DoctorDto>> ToDto = d => new DoctorDto(
        d.DoctorId,
        d.FullName,
        d.City,
        d.ConsultationFee,
        d.Bio,
        d.SpecializationId,
        d.Specialization.Name);

    public async Task<PagedResult<DoctorDto>> SearchAsync(
        DoctorSearchRequest request,
        CancellationToken cancellationToken = default)
    {
        var query = VisibleDoctors();

        if (!string.IsNullOrWhiteSpace(request.Name))
        {
            var name = request.Name.Trim();
            query = query.Where(d => d.FullName.Contains(name));
        }

        if (!string.IsNullOrWhiteSpace(request.City))
        {
            var city = request.City.Trim();
            query = query.Where(d => d.City == city);
        }

        if (request.SpecializationId is int specializationId)
        {
            query = query.Where(d => d.SpecializationId == specializationId);
        }

        var totalCount = await query.CountAsync(cancellationToken);

        var items = await query
            .OrderBy(d => d.FullName)
            .ThenBy(d => d.DoctorId)
            .Skip((request.Page - 1) * request.PageSize)
            .Take(request.PageSize)
            .Select(ToDto)
            .ToListAsync(cancellationToken);

        return PagedResult<DoctorDto>.Create(items, request.Page, request.PageSize, totalCount);
    }

    public async Task<DoctorDto> GetByIdAsync(int doctorId, CancellationToken cancellationToken = default)
    {
        return await VisibleDoctors()
            .Where(d => d.DoctorId == doctorId)
            .Select(ToDto)
            .FirstOrDefaultAsync(cancellationToken)
            ?? throw new NotFoundException("The doctor was not found.");
    }

    public async Task<IReadOnlyList<SpecializationDto>> GetSpecializationsAsync(
        CancellationToken cancellationToken = default)
    {
        return await uow.Specializations.Query()
            .AsNoTracking()
            .OrderBy(s => s.Name)
            .Select(s => new SpecializationDto(s.SpecializationId, s.Name))
            .ToListAsync(cancellationToken);
    }

    /// <summary>Only verified doctors with an active account are shown to the public.</summary>
    private IQueryable<Doctor> VisibleDoctors() =>
        uow.Doctors.Query()
            .AsNoTracking()
            .Where(d => d.VerificationStatus == VerificationStatuses.Verified && d.User.IsActive);
}
