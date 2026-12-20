using System.Security.Cryptography;
using EyeCare.Api.Common.Constants;
using EyeCare.Api.Common.Time;
using EyeCare.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace EyeCare.Api.Data;

/// <summary>
/// Development only. Adds at least 20 invented, related records to every table, once.
/// The random seed is fixed, so every laptop gets the same people and diseases; dates are
/// relative to the day it first runs. Accounts: patient01..20, doctor01..20,
/// pharmacist01..20 and admin01..20 @eyecare.test, with the development password.
/// </summary>
public static class DevSampleDataSeeder
{
    private const int Count = 20;
    private const string FirstSampleEmail = "patient01@eyecare.test";

    private static readonly string[] MaleNames =
        ["Ali", "Hossam", "Mostafa", "Amr", "Tamer", "Walid", "Sherif", "Ibrahim", "Hany", "Adel"];

    private static readonly string[] FemaleNames =
        ["Aya", "Dina", "Fatma", "Hagar", "Laila", "Mariam", "Reem", "Yasmin", "Amira", "Noha"];

    private static readonly string[] FamilyNames =
        ["Abdelrahman", "El Sayed", "Gamal", "Farouk", "Mansour", "Shawky", "Zaki", "Ramadan", "Salem", "Ghoneim", "Badr", "Lotfy"];

    private static readonly string[] Cities =
        ["Cairo", "Giza", "Alexandria", "Tanta", "Mansoura", "Shibin El Kom", "Zagazig", "Assiut", "Aswan", "Ismailia"];

    private static readonly string[] SpecializationNames =
    [
        "Neuro-Ophthalmology", "Oculoplastics", "Uveitis", "Refractive Surgery", "Ocular Oncology",
        "Vitreoretinal Surgery", "Strabismus", "Contact Lenses", "Low Vision Rehabilitation", "Ocular Genetics",
        "Corneal Transplant", "Medical Retina", "LASIK", "Dry Eye Clinic", "Ocular Imaging",
        "Eye Trauma", "Diabetic Eye Care", "Orbital Surgery", "Ocular Allergy", "Lacrimal System"
    ];

    private static readonly (string Name, string Description, string Form, bool NeedsPrescription)[] MedicineRows =
    [
        ("Timolol", "Lowers eye pressure", "Eye Drops", true),
        ("Latanoprost", "Lowers eye pressure", "Eye Drops", true),
        ("Dorzolamide", "Lowers eye pressure", "Eye Drops", true),
        ("Brimonidine", "Lowers eye pressure", "Eye Drops", true),
        ("Prednisolone Acetate", "Reduces eye inflammation", "Eye Drops", true),
        ("Dexamethasone", "Reduces eye inflammation", "Eye Drops", true),
        ("Moxifloxacin", "Antibiotic for eye infections", "Eye Drops", true),
        ("Ciprofloxacin", "Antibiotic for eye infections", "Eye Drops", true),
        ("Ketorolac", "Relieves eye pain and swelling", "Eye Drops", true),
        ("Nepafenac", "Relieves pain around eye surgery", "Eye Drops", true),
        ("Carboxymethylcellulose", "Lubricant for dry eyes", "Eye Drops", false),
        ("Sodium Hyaluronate", "Lubricant for dry eyes", "Eye Gel", false),
        ("Cyclosporine", "Helps long-term dry eye", "Eye Drops", true),
        ("Ketotifen", "Relief for eye allergy", "Eye Drops", false),
        ("Atropine", "Widens the pupil", "Eye Drops", true),
        ("Tropicamide", "Widens the pupil for examination", "Eye Drops", true),
        ("Acyclovir", "Antiviral for eye infections", "Eye Ointment", true),
        ("Erythromycin", "Antibiotic for eyelid infections", "Eye Ointment", true),
        ("Acetazolamide", "Lowers eye pressure", "Tablets", true),
        ("Lutein", "Eye health supplement", "Capsules", false)
    ];

    private static readonly string[] PharmacyNames =
    [
        "Al Hayat", "Al Amal", "El Nour", "Al Salam", "El Rahma", "Al Delta", "El Nile", "Al Madina", "El Safa", "Al Waha",
        "El Fath", "Al Noor Eye", "El Horreya", "Al Andalus", "El Galaa", "Al Zahraa", "El Tawheed", "Al Manar", "El Gomhoreya", "Al Yasmin"
    ];

    /// <summary>One disease per image; the first 20 are reviewed by a doctor.</summary>
    private static readonly string[] Diseases =
    [
        "Cataract", "Glaucoma", "Diabetic Retinopathy", "Cataract", "Dry Eye Syndrome", "Macular Edema",
        "Cataract", "Normal", "Glaucoma", "Diabetic Retinopathy", "Cataract", "Diabetic Retinopathy",
        "Glaucoma", "Macular Edema", "Cataract", "Dry Eye Syndrome", "Corneal Abrasion", "Cataract",
        "Diabetic Retinopathy", "Normal", "Cataract", "Glaucoma", "Dry Eye Syndrome", "Diabetic Retinopathy"
    ];

    public static async Task SeedAsync(IServiceProvider services, CancellationToken cancellationToken = default)
    {
        await using var scope = services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();

        if (await db.Users.AnyAsync(u => u.Email == FirstSampleEmail, cancellationToken))
        {
            return;
        }

        var random = new Random(60);
        var today = DateOnly.FromDateTime(ClinicClock.Now);
        DateTime At(int daysFromToday, int hour = 9) =>
            today.AddDays(daysFromToday).ToDateTime(new TimeOnly(hour, random.Next(0, 60)));
        T Pick<T>(IReadOnlyList<T> values) => values[random.Next(values.Count)];

        // Names that a teammate may already have added are reused, not duplicated.
        var existingSpecializations = await db.Specializations.ToDictionaryAsync(
            s => s.Name, StringComparer.OrdinalIgnoreCase, cancellationToken);
        var specializations = SpecializationNames
            .Select(name => existingSpecializations.GetValueOrDefault(name) ?? new Specialization { Name = name })
            .ToList();
        db.Specializations.AddRange(specializations.Where(s => s.SpecializationId == 0));

        // ---------------------------------------------------------------- accounts
        User NewUser(string role, string prefix, int i, bool isActive = true, bool isEmailVerified = true) => new()
        {
            Email = $"{prefix}{i + 1:00}@eyecare.test",
            PasswordHash = SeedPassword.Default,
            Role = role,
            Phone = $"+20-{(role switch { Roles.Patient => 102, Roles.Doctor => 103, Roles.Pharmacist => 104, _ => 105 })}-555-{i + 1:0000}",
            IsActive = isActive,
            IsEmailVerified = isEmailVerified,
            CreatedAt = At(-90 + i)
        };

        var patients = Enumerable.Range(0, Count).Select(i =>
        {
            var male = i % 2 == 0;
            return new Patient
            {
                User = NewUser(Roles.Patient, "patient", i, isActive: i != 19, isEmailVerified: i < 18),
                FullName = $"{(male ? MaleNames : FemaleNames)[i / 2]} {Pick(FamilyNames)}",
                Gender = male ? "Male" : "Female",
                BirthDate = today.AddYears(-random.Next(18, 80)).AddDays(-random.Next(0, 365)),
                Address = $"{random.Next(1, 120)} El Geish Street, {Pick(Cities)}",
                MedicalNotes = Pick<string?>([null, "Diabetes type 2.", "High blood pressure.", "Wears glasses.", "Family history of glaucoma."])
            };
        }).ToList();
        db.Patients.AddRange(patients);

        var doctors = Enumerable.Range(0, Count).Select(i => new Doctor
        {
            User = NewUser(Roles.Doctor, "doctor", i),
            FullName = $"Dr. {(i % 2 == 0 ? FemaleNames : MaleNames)[9 - i / 2]} {Pick(FamilyNames)}",
            LicenseNo = $"EG-OPH-{2001 + i}",
            City = Pick(Cities),
            ConsultationFee = random.Next(4, 14) * 50,
            Bio = $"{random.Next(3, 25)} years of experience in {SpecializationNames[i]}.",
            Specialization = specializations[i],
            VerificationStatus = i < 16 ? VerificationStatuses.Verified
                : i < 19 ? VerificationStatuses.Pending
                : VerificationStatuses.Rejected
        }).ToList();
        db.Doctors.AddRange(doctors);
        var verifiedDoctors = doctors.Where(d => d.VerificationStatus == VerificationStatuses.Verified).ToList();

        var pharmacies = PharmacyNames.Select((name, i) => new Pharmacy
        {
            Name = $"{name} Pharmacy",
            Location = Pick(Cities),
            Phone = $"+20-106-555-{i + 1:0000}",
            DeliveryService = random.Next(3) > 0,
            WorkingHours = Pick(["24 Hours", "9 AM - 12 AM", "10 AM - 10 PM"]),
            VerificationStatus = i < 16 ? VerificationStatuses.Verified : VerificationStatuses.Pending
        }).ToList();
        db.Pharmacies.AddRange(pharmacies);

        db.Pharmacists.AddRange(pharmacies.Select((pharmacy, i) => new Pharmacist
        {
            // Pharmacists of a pharmacy that is not approved yet cannot log in.
            User = NewUser(Roles.Pharmacist, "pharmacist", i, isActive: pharmacy.VerificationStatus == VerificationStatuses.Verified),
            Pharmacy = pharmacy,
            LicenseNo = $"PH-{2001 + i}",
            HireDate = today.AddDays(-random.Next(100, 2000))
        }));

        var admins = Enumerable.Range(0, Count).Select(i => new Admin
        {
            User = NewUser(Roles.Admin, "admin", i),
            CanManageUsers = i == 0 || random.Next(2) == 0,
            CanManageDoctors = i == 0 || random.Next(2) == 0,
            CanManagePharmacies = i == 0 || random.Next(2) == 0,
            CanMonitorActivity = i == 0 || random.Next(2) == 0
        }).ToList();
        db.Admins.AddRange(admins);

        // ---------------------------------------------------------------- medicines and stock
        var existingMedicines = (await db.Medicines.ToListAsync(cancellationToken))
            .GroupBy(m => m.Name, StringComparer.OrdinalIgnoreCase)
            .ToDictionary(g => g.Key, g => g.First(), StringComparer.OrdinalIgnoreCase);
        var medicines = MedicineRows.Select(row => existingMedicines.GetValueOrDefault(row.Name) ?? new Medicine
        {
            Name = row.Name,
            Description = row.Description,
            DosageForm = row.Form,
            RequiresPrescription = row.NeedsPrescription
        }).ToList();
        db.Medicines.AddRange(medicines.Where(m => m.MedicineId == 0));

        var stock = new Dictionary<(Pharmacy, Medicine), PharmacyMedicine>();
        PharmacyMedicine Stock(Pharmacy pharmacy, Medicine medicine, bool mustBeAvailable)
        {
            if (stock.TryGetValue((pharmacy, medicine), out var row))
            {
                return row;
            }

            var quantity = mustBeAvailable ? random.Next(10, 120) : random.Next(5) == 0 ? 0 : random.Next(1, 120);
            row = new PharmacyMedicine
            {
                Pharmacy = pharmacy,
                Medicine = medicine,
                Price = random.Next(5, 60) * 5,
                StockQuantity = quantity,
                Availability = quantity > 0
            };
            stock.Add((pharmacy, medicine), row);
            db.PharmacyMedicines.Add(row);
            return row;
        }

        // ---------------------------------------------------------------- the patient journey
        var appointments = new List<Appointment>();

        for (var i = 0; i < Count; i++)
        {
            var patient = patients[i];
            var doctor = verifiedDoctors[i % verifiedDoctors.Count];
            var isPast = i < 10;

            var status = i switch
            {
                7 or 9 or 18 => AppointmentStatuses.Cancelled,
                8 => AppointmentStatuses.NoShow,
                _ => isPast ? AppointmentStatuses.Completed : AppointmentStatuses.Scheduled
            };
            var needsFollowUp = i is >= 10 and < 14;

            var start = new TimeOnly(10, 0).AddMinutes(i % 6 * 30);
            var appointment = new Appointment
            {
                Patient = patient,
                Doctor = doctor,
                Slot = new DoctorAvailability
                {
                    Doctor = doctor,
                    SlotDate = today.AddDays(isPast ? i - 12 : i - 6),
                    StartTime = start,
                    EndTime = start.AddMinutes(30),
                    IsBooked = status != AppointmentStatuses.Cancelled
                },
                Type = needsFollowUp ? "FollowUp" : Pick(["InPerson", "Video"]),
                Status = status,
                Notes = Pick<string?>([null, "Blurry vision.", "Routine check.", "Eye pain at night."])
            };
            appointments.Add(appointment);
            db.Appointments.Add(appointment);

            // A free slot as well, so every doctor can be booked.
            var freeStart = new TimeOnly(18, i < verifiedDoctors.Count ? 0 : 30);
            db.DoctorAvailabilities.Add(new DoctorAvailability
            {
                Doctor = doctor,
                SlotDate = today.AddDays(4 + i % 7),
                StartTime = freeStart,
                EndTime = freeStart.AddMinutes(30)
            });

            var redness = random.Next(2) == 0;
            var itching = random.Next(2) == 0;
            var discharge = random.Next(3) == 0;
            var pain = random.Next(3) == 0;
            var symptoms = new[] { (redness, "redness"), (itching, "itching"), (discharge, "discharge"), (pain, "pain") }
                .Where(s => s.Item1).Select(s => s.Item2).ToList();
            var seeDoctor = pain || discharge;
            db.SymptomChecks.Add(new SymptomCheck
            {
                Patient = patient,
                CheckDate = At(i - 42),
                AffectedEye = Pick(["Left", "Right", "Both"]),
                Redness = redness,
                Itching = itching,
                Discharge = discharge,
                Pain = pain,
                Summary = symptoms.Count == 0 ? "No main symptoms" : $"Reported: {string.Join(", ", symptoms)}",
                Advice = seeDoctor ? "See an eye doctor soon" : "Rest your eyes and avoid rubbing them",
                RecommendDoctor = seeDoctor
            });
        }

        for (var i = 0; i < Diseases.Length; i++)
        {
            // The last images belong to patients who already have one.
            var patient = patients[i % Count];
            var uploadedAt = At(i % Count - 40, 8);
            var confidence = Math.Round((decimal)(0.55 + random.NextDouble() * 0.44), 4);

            var result = new AIResult
            {
                EyeImage = new EyeImage
                {
                    Patient = patient,
                    FilePath = $"/uploads/eye-images/sample-{101 + i}.jpg",
                    MimeType = "image/jpeg",
                    FileSize = random.Next(150, 900) * 1024,
                    ImageType = Diseases[i] == "Macular Edema" ? "OCT" : "Fundus",
                    EyeSide = Pick(["Left", "Right"]),
                    QualityStatus = Pick(["Good", "Good", "Acceptable"]),
                    UploadDate = uploadedAt
                },
                ResultNo = 1,
                PredictedDisease = Diseases[i],
                ConfidenceScore = confidence,
                IsUncertain = confidence < 0.70m,
                ModelVersion = "v2.0.0",
                AnalyzedAt = uploadedAt.AddMinutes(2)
            };
            db.AIResults.Add(result);

            if (i >= Count)
            {
                continue; // Waiting for a doctor.
            }

            var appointment = appointments[i];
            var reviewStatus = i switch
            {
                >= 10 and < 14 => "NeedsFollowUp",
                >= 14 and < 17 => "Pending",
                19 => "Rejected",
                _ => "Confirmed"
            };
            var isReviewed = reviewStatus != "Pending";
            db.DoctorReviews.Add(new DoctorReview
            {
                AIResult = result,
                Doctor = appointment.Doctor,
                AssignedAt = uploadedAt.AddHours(3),
                ReviewStatus = reviewStatus,
                Notes = isReviewed ? $"Reviewed the image. AI result: {Diseases[i]}." : null,
                Recommendations = !isReviewed ? null
                    : reviewStatus == "Rejected" ? "Upload a clearer image."
                    : Diseases[i] == "Cataract" ? "Discuss cataract surgery options."
                    : "Follow the treatment and come back for a check.",
                ReviewDate = isReviewed ? uploadedAt.AddDays(1) : null,
                FollowUpAppointment = reviewStatus == "NeedsFollowUp" ? appointment : null
            });

            // ------------------------------------------------------------ prescription and order
            var medicine = medicines.First(m => m.Name.Equals(Diseases[i] switch
            {
                "Glaucoma" => "Latanoprost",
                "Cataract" or "Diabetic Retinopathy" => "Nepafenac",
                "Macular Edema" => "Ketorolac",
                "Corneal Abrasion" => "Moxifloxacin",
                _ => "Carboxymethylcellulose"
            }, StringComparison.OrdinalIgnoreCase));
            var extra = medicines.First(m => m.Name.Equals("Sodium Hyaluronate", StringComparison.OrdinalIgnoreCase));

            var prescription = new Prescription
            {
                Patient = patient,
                Doctor = appointment.Doctor,
                Appointment = appointment.Status == AppointmentStatuses.Completed ? appointment : null,
                IssueDate = appointment.Status == AppointmentStatuses.Completed
                    ? appointment.Slot.SlotDate
                    : DateOnly.FromDateTime(uploadedAt).AddDays(1),
                Instructions = "Wash your hands before using the medicine."
            };
            db.Prescriptions.Add(prescription);

            var prescribed = i % 3 == 0 ? new[] { medicine, extra } : [medicine];
            for (var n = 0; n < prescribed.Length; n++)
            {
                db.PrescriptionItems.Add(new PrescriptionItem
                {
                    Prescription = prescription,
                    ItemNo = n + 1,
                    MedicineName = prescribed[n].Name,
                    Dosage = "1 drop",
                    Frequency = Pick(["Once daily", "Twice daily", "3 times daily"]),
                    Duration = Pick(["1 week", "2 weeks", "1 month"])
                });
            }

            var pharmacy = pharmacies[i % 16];
            var order = new MedicineOrder
            {
                Patient = patient,
                Pharmacy = pharmacy,
                Prescription = prescription,
                OrderDate = prescription.IssueDate.ToDateTime(new TimeOnly(15, random.Next(0, 60))),
                Status = Pick(["Pending", "Preparing", "Ready", "Delivered", "Delivered", "Cancelled"]),
                DeliveryOption = pharmacy.DeliveryService ? Pick(["Delivery", "Pickup"]) : "Pickup"
            };
            foreach (var item in prescribed)
            {
                var price = Stock(pharmacy, item, mustBeAvailable: true).Price;
                var quantity = random.Next(1, 4);
                order.TotalPrice += price * quantity;
                db.OrderItems.Add(new OrderItem { Order = order, Medicine = item, Quantity = quantity, UnitPrice = price });
            }
            db.MedicineOrders.Add(order);

            // ------------------------------------------------------------ notifications and log
            db.Notifications.Add(new Notification
            {
                User = patient.User,
                Title = isReviewed ? "Result Reviewed" : "Image Received",
                Message = isReviewed ? "A doctor reviewed your eye image." : "Your image is waiting for a doctor.",
                IsRead = random.Next(2) == 0,
                CreatedAt = uploadedAt.AddDays(1)
            });
            db.ActivityLogs.Add(new ActivityLog
            {
                User = i % 4 == 3 ? admins[i].User : patient.User,
                Action = (i % 4) switch
                {
                    0 => "Patient uploaded an eye image",
                    1 => "Patient booked an appointment",
                    2 => "Patient placed a medicine order",
                    _ => "Admin verified a doctor"
                },
                CreatedAt = uploadedAt
            });

            // ------------------------------------------------------------ tokens: random hashes that open nothing
            var usedAt = i % 2 == 0 ? At(-20 + i / 2) : (DateTime?)null;
            db.PasswordResetTokens.Add(new PasswordResetToken
            {
                User = patient.User,
                TokenHash = RandomHash(),
                ExpiresAt = At(-19 + i / 2),
                UsedAt = usedAt
            });
            db.EmailVerificationTokens.Add(new EmailVerificationToken
            {
                User = patient.User,
                TokenHash = RandomHash(),
                CreatedAt = patient.User.CreatedAt,
                ExpiresAt = patient.User.CreatedAt.AddDays(1),
                UsedAt = patient.User.IsEmailVerified ? patient.User.CreatedAt.AddHours(1) : null
            });
            db.RefreshTokens.Add(new RefreshToken
            {
                User = patient.User,
                TokenHash = RandomHash(),
                CreatedAt = At(-10),
                ExpiresAt = At(-3),
                RevokedAt = i % 2 == 0 ? At(-5) : null
            });
        }

        // Every pharmacy sells a few more medicines, so prices can be compared.
        foreach (var pharmacy in pharmacies)
        {
            for (var n = 0; n < 4; n++)
            {
                Stock(pharmacy, Pick(medicines), mustBeAvailable: false);
            }
        }

        // One SaveChanges is one transaction: all the sample data or none of it.
        await db.SaveChangesAsync(cancellationToken);
    }

    private static string RandomHash() => Convert.ToHexString(RandomNumberGenerator.GetBytes(32));
}
