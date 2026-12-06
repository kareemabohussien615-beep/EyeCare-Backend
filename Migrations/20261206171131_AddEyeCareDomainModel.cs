using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace EyeCare.Api.Migrations
{
    /// <inheritdoc />
    public partial class AddEyeCareDomainModel : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Id",
                table: "Doctors",
                newName: "DoctorId");

            migrationBuilder.AddColumn<string>(
                name: "Bio",
                table: "Doctors",
                type: "nvarchar(1000)",
                maxLength: 1000,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "City",
                table: "Doctors",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<decimal>(
                name: "ConsultationFee",
                table: "Doctors",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<bool>(
                name: "IsVerified",
                table: "Doctors",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "LicenseNo",
                table: "Doctors",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<int>(
                name: "SpecializationId",
                table: "Doctors",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "UserId",
                table: "Doctors",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateTable(
                name: "DoctorAvailabilities",
                columns: table => new
                {
                    SlotId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DoctorId = table.Column<int>(type: "int", nullable: false),
                    SlotDate = table.Column<DateOnly>(type: "date", nullable: false),
                    StartTime = table.Column<TimeOnly>(type: "time", nullable: false),
                    EndTime = table.Column<TimeOnly>(type: "time", nullable: false),
                    IsBooked = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DoctorAvailabilities", x => x.SlotId);
                    table.CheckConstraint("CK_DoctorAvailabilities_TimeRange", "[EndTime] > [StartTime]");
                    table.ForeignKey(
                        name: "FK_DoctorAvailabilities_Doctors_DoctorId",
                        column: x => x.DoctorId,
                        principalTable: "Doctors",
                        principalColumn: "DoctorId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Specializations",
                columns: table => new
                {
                    SpecializationId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Specializations", x => x.SpecializationId);
                });

            migrationBuilder.CreateTable(
                name: "Users",
                columns: table => new
                {
                    UserId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FullName = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    Email = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    PasswordHash = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    Role = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    Phone = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "SYSUTCDATETIME()")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Users", x => x.UserId);
                    table.CheckConstraint("CK_Users_Role", "[Role] IN ('Admin', 'Doctor', 'Patient', 'Pharmacist')");
                });

            migrationBuilder.CreateTable(
                name: "Patients",
                columns: table => new
                {
                    PatientId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<int>(type: "int", nullable: false),
                    Gender = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    BirthDate = table.Column<DateOnly>(type: "date", nullable: false),
                    Address = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: false),
                    MedicalNotes = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Patients", x => x.PatientId);
                    table.CheckConstraint("CK_Patients_Gender", "[Gender] IN ('Male', 'Female', 'Other')");
                    table.ForeignKey(
                        name: "FK_Patients_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "UserId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Appointments",
                columns: table => new
                {
                    AppointmentId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PatientId = table.Column<int>(type: "int", nullable: false),
                    DoctorId = table.Column<int>(type: "int", nullable: false),
                    SlotId = table.Column<int>(type: "int", nullable: false),
                    Type = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    Status = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    Notes = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Appointments", x => x.AppointmentId);
                    table.CheckConstraint("CK_Appointments_Status", "[Status] IN ('Scheduled', 'Completed', 'Cancelled', 'NoShow')");
                    table.CheckConstraint("CK_Appointments_Type", "[Type] IN ('InPerson', 'Video', 'FollowUp')");
                    table.ForeignKey(
                        name: "FK_Appointments_DoctorAvailabilities_SlotId",
                        column: x => x.SlotId,
                        principalTable: "DoctorAvailabilities",
                        principalColumn: "SlotId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Appointments_Doctors_DoctorId",
                        column: x => x.DoctorId,
                        principalTable: "Doctors",
                        principalColumn: "DoctorId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Appointments_Patients_PatientId",
                        column: x => x.PatientId,
                        principalTable: "Patients",
                        principalColumn: "PatientId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "EyeImages",
                columns: table => new
                {
                    ImageId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PatientId = table.Column<int>(type: "int", nullable: false),
                    FilePath = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    MimeType = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    FileSize = table.Column<long>(type: "bigint", nullable: false),
                    ImageType = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    EyeSide = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    QualityStatus = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    UploadDate = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EyeImages", x => x.ImageId);
                    table.CheckConstraint("CK_EyeImages_EyeSide", "[EyeSide] IN ('Left', 'Right', 'Both')");
                    table.CheckConstraint("CK_EyeImages_ImageType", "[ImageType] IN ('Fundus', 'OCT', 'CT', 'XRay')");
                    table.CheckConstraint("CK_EyeImages_QualityStatus", "[QualityStatus] IN ('Good', 'Acceptable', 'Poor')");
                    table.ForeignKey(
                        name: "FK_EyeImages_Patients_PatientId",
                        column: x => x.PatientId,
                        principalTable: "Patients",
                        principalColumn: "PatientId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Prescriptions",
                columns: table => new
                {
                    PrescriptionId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PatientId = table.Column<int>(type: "int", nullable: false),
                    DoctorId = table.Column<int>(type: "int", nullable: false),
                    AppointmentId = table.Column<int>(type: "int", nullable: true),
                    IssueDate = table.Column<DateOnly>(type: "date", nullable: false),
                    Instructions = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Prescriptions", x => x.PrescriptionId);
                    table.ForeignKey(
                        name: "FK_Prescriptions_Appointments_AppointmentId",
                        column: x => x.AppointmentId,
                        principalTable: "Appointments",
                        principalColumn: "AppointmentId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Prescriptions_Doctors_DoctorId",
                        column: x => x.DoctorId,
                        principalTable: "Doctors",
                        principalColumn: "DoctorId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Prescriptions_Patients_PatientId",
                        column: x => x.PatientId,
                        principalTable: "Patients",
                        principalColumn: "PatientId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "AIResults",
                columns: table => new
                {
                    ImageId = table.Column<int>(type: "int", nullable: false),
                    ResultNo = table.Column<int>(type: "int", nullable: false),
                    PredictedDisease = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    ConfidenceScore = table.Column<decimal>(type: "decimal(5,4)", nullable: false),
                    IsUncertain = table.Column<bool>(type: "bit", nullable: false),
                    ModelVersion = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    AnalyzedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AIResults", x => new { x.ImageId, x.ResultNo });
                    table.CheckConstraint("CK_AIResults_ConfidenceScore", "[ConfidenceScore] >= 0 AND [ConfidenceScore] <= 1");
                    table.ForeignKey(
                        name: "FK_AIResults_EyeImages_ImageId",
                        column: x => x.ImageId,
                        principalTable: "EyeImages",
                        principalColumn: "ImageId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "DoctorReviews",
                columns: table => new
                {
                    ReviewId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ImageId = table.Column<int>(type: "int", nullable: false),
                    ResultNo = table.Column<int>(type: "int", nullable: false),
                    DoctorId = table.Column<int>(type: "int", nullable: false),
                    AssignedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ReviewStatus = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    Notes = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    Recommendations = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    ReviewDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    FollowUpAppointmentId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DoctorReviews", x => x.ReviewId);
                    table.CheckConstraint("CK_DoctorReviews_ReviewStatus", "[ReviewStatus] IN ('Pending', 'Confirmed', 'NeedsFollowUp', 'Rejected')");
                    table.ForeignKey(
                        name: "FK_DoctorReviews_AIResults_ImageId_ResultNo",
                        columns: x => new { x.ImageId, x.ResultNo },
                        principalTable: "AIResults",
                        principalColumns: new[] { "ImageId", "ResultNo" },
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_DoctorReviews_Appointments_FollowUpAppointmentId",
                        column: x => x.FollowUpAppointmentId,
                        principalTable: "Appointments",
                        principalColumn: "AppointmentId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_DoctorReviews_Doctors_DoctorId",
                        column: x => x.DoctorId,
                        principalTable: "Doctors",
                        principalColumn: "DoctorId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.InsertData(
                table: "DoctorAvailabilities",
                columns: new[] { "SlotId", "DoctorId", "EndTime", "IsBooked", "SlotDate", "StartTime" },
                values: new object[,]
                {
                    { 1, 1, new TimeOnly(9, 30, 0), true, new DateOnly(2026, 12, 7), new TimeOnly(9, 0, 0) },
                    { 2, 2, new TimeOnly(10, 30, 0), true, new DateOnly(2026, 12, 7), new TimeOnly(10, 0, 0) },
                    { 3, 3, new TimeOnly(11, 30, 0), true, new DateOnly(2026, 11, 30), new TimeOnly(11, 0, 0) },
                    { 4, 4, new TimeOnly(9, 30, 0), false, new DateOnly(2026, 11, 30), new TimeOnly(9, 0, 0) },
                    { 5, 5, new TimeOnly(10, 30, 0), true, new DateOnly(2026, 12, 1), new TimeOnly(10, 0, 0) },
                    { 6, 6, new TimeOnly(11, 30, 0), true, new DateOnly(2026, 12, 8), new TimeOnly(11, 0, 0) },
                    { 7, 7, new TimeOnly(9, 30, 0), false, new DateOnly(2026, 12, 1), new TimeOnly(9, 0, 0) },
                    { 8, 8, new TimeOnly(10, 30, 0), true, new DateOnly(2026, 12, 9), new TimeOnly(10, 0, 0) },
                    { 9, 9, new TimeOnly(11, 30, 0), true, new DateOnly(2026, 12, 2), new TimeOnly(11, 0, 0) },
                    { 10, 10, new TimeOnly(9, 30, 0), true, new DateOnly(2026, 12, 3), new TimeOnly(9, 0, 0) },
                    { 11, 1, new TimeOnly(10, 30, 0), false, new DateOnly(2026, 12, 10), new TimeOnly(10, 0, 0) },
                    { 12, 2, new TimeOnly(9, 30, 0), false, new DateOnly(2026, 12, 11), new TimeOnly(9, 0, 0) }
                });

            migrationBuilder.UpdateData(
                table: "Doctors",
                keyColumn: "DoctorId",
                keyValue: 1,
                columns: new[] { "Bio", "City", "ConsultationFee", "IsVerified", "LicenseNo", "SpecializationId", "UserId" },
                values: new object[] { "Retina specialist with 12 years of experience.", "Cairo", 350m, true, "EG-OPH-1001", 1, 1 });

            migrationBuilder.UpdateData(
                table: "Doctors",
                keyColumn: "DoctorId",
                keyValue: 2,
                columns: new[] { "Bio", "City", "ConsultationFee", "IsVerified", "LicenseNo", "SpecializationId", "UserId" },
                values: new object[] { "Cornea and refractive surgery specialist.", "Giza", 300m, true, "EG-OPH-1002", 2, 2 });

            migrationBuilder.UpdateData(
                table: "Doctors",
                keyColumn: "DoctorId",
                keyValue: 3,
                columns: new[] { "Bio", "City", "ConsultationFee", "IsVerified", "LicenseNo", "SpecializationId", "UserId" },
                values: new object[] { "Glaucoma consultant focused on early detection.", "Alexandria", 400m, true, "EG-OPH-1003", 3, 3 });

            migrationBuilder.UpdateData(
                table: "Doctors",
                keyColumn: "DoctorId",
                keyValue: 4,
                columns: new[] { "Bio", "City", "ConsultationFee", "IsVerified", "LicenseNo", "SpecializationId", "UserId" },
                values: new object[] { "Cataract surgeon.", "Cairo", 450m, true, "EG-OPH-1004", 4, 4 });

            migrationBuilder.UpdateData(
                table: "Doctors",
                keyColumn: "DoctorId",
                keyValue: 5,
                columns: new[] { "Bio", "City", "ConsultationFee", "IsVerified", "LicenseNo", "SpecializationId", "UserId" },
                values: new object[] { "Pediatric ophthalmology consultant.", "Cairo", 500m, true, "EG-OPH-1005", 5, 5 });

            migrationBuilder.UpdateData(
                table: "Doctors",
                keyColumn: "DoctorId",
                keyValue: 6,
                columns: new[] { "Bio", "City", "ConsultationFee", "IsVerified", "LicenseNo", "SpecializationId", "UserId" },
                values: new object[] { "Retina and vitreous specialist.", "Giza", 380m, true, "EG-OPH-1006", 1, 6 });

            migrationBuilder.UpdateData(
                table: "Doctors",
                keyColumn: "DoctorId",
                keyValue: 7,
                columns: new[] { "Bio", "City", "ConsultationFee", "IsVerified", "LicenseNo", "SpecializationId", "UserId" },
                values: new object[] { "Cornea specialist.", "Alexandria", 320m, true, "EG-OPH-1007", 2, 7 });

            migrationBuilder.UpdateData(
                table: "Doctors",
                keyColumn: "DoctorId",
                keyValue: 8,
                columns: new[] { "Bio", "City", "ConsultationFee", "IsVerified", "LicenseNo", "SpecializationId", "UserId" },
                values: new object[] { "Glaucoma specialist.", "Cairo", 420m, true, "EG-OPH-1008", 3, 8 });

            migrationBuilder.UpdateData(
                table: "Doctors",
                keyColumn: "DoctorId",
                keyValue: 9,
                columns: new[] { "Bio", "City", "ConsultationFee", "IsVerified", "LicenseNo", "SpecializationId", "UserId" },
                values: new object[] { "Cataract and lens specialist.", "Giza", 360m, true, "EG-OPH-1009", 4, 9 });

            migrationBuilder.UpdateData(
                table: "Doctors",
                keyColumn: "DoctorId",
                keyValue: 10,
                columns: new[] { "Bio", "City", "ConsultationFee", "IsVerified", "LicenseNo", "SpecializationId", "UserId" },
                values: new object[] { "General ophthalmology.", "Cairo", 250m, true, "EG-OPH-1010", 6, 10 });

            migrationBuilder.InsertData(
                table: "Specializations",
                columns: new[] { "SpecializationId", "Name" },
                values: new object[,]
                {
                    { 1, "Retina" },
                    { 2, "Cornea" },
                    { 3, "Glaucoma" },
                    { 4, "Cataract" },
                    { 5, "Pediatric Ophthalmology" },
                    { 6, "General Ophthalmology" }
                });

            migrationBuilder.InsertData(
                table: "Users",
                columns: new[] { "UserId", "CreatedAt", "Email", "FullName", "IsActive", "PasswordHash", "Phone", "Role" },
                values: new object[,]
                {
                    { 1, new DateTime(2025, 1, 10, 8, 0, 0, 0, DateTimeKind.Utc), "ahmed.ali@eyecare.test", "Dr. Ahmed Ali", true, "demo-hash-001", "+20-100-000-0001", "Doctor" },
                    { 2, new DateTime(2025, 1, 11, 9, 0, 0, 0, DateTimeKind.Utc), "mona.hassan@eyecare.test", "Dr. Mona Hassan", true, "demo-hash-002", "+20-100-000-0002", "Doctor" },
                    { 3, new DateTime(2025, 1, 12, 10, 0, 0, 0, DateTimeKind.Utc), "omar.samir@eyecare.test", "Dr. Omar Samir", true, "demo-hash-003", "+20-100-000-0003", "Doctor" },
                    { 4, new DateTime(2025, 1, 13, 8, 30, 0, 0, DateTimeKind.Utc), "sara.adel@eyecare.test", "Dr. Sara Adel", true, "demo-hash-004", "+20-100-000-0004", "Doctor" },
                    { 5, new DateTime(2025, 1, 14, 9, 30, 0, 0, DateTimeKind.Utc), "khaled.nabil@eyecare.test", "Dr. Khaled Nabil", true, "demo-hash-005", "+20-100-000-0005", "Doctor" },
                    { 6, new DateTime(2025, 1, 15, 10, 30, 0, 0, DateTimeKind.Utc), "heba.mostafa@eyecare.test", "Dr. Heba Mostafa", true, "demo-hash-006", "+20-100-000-0006", "Doctor" },
                    { 7, new DateTime(2025, 1, 16, 8, 15, 0, 0, DateTimeKind.Utc), "youssef.tarek@eyecare.test", "Dr. Youssef Tarek", true, "demo-hash-007", "+20-100-000-0007", "Doctor" },
                    { 8, new DateTime(2025, 1, 17, 9, 15, 0, 0, DateTimeKind.Utc), "nada.ibrahim@eyecare.test", "Dr. Nada Ibrahim", true, "demo-hash-008", "+20-100-000-0008", "Doctor" },
                    { 9, new DateTime(2025, 1, 18, 10, 15, 0, 0, DateTimeKind.Utc), "mahmoud.fathy@eyecare.test", "Dr. Mahmoud Fathy", true, "demo-hash-009", "+20-100-000-0009", "Doctor" },
                    { 10, new DateTime(2025, 1, 19, 8, 45, 0, 0, DateTimeKind.Utc), "rania.said@eyecare.test", "Dr. Rania Said", true, "demo-hash-010", "+20-100-000-0010", "Doctor" },
                    { 11, new DateTime(2025, 2, 1, 11, 0, 0, 0, DateTimeKind.Utc), "omar.khaled@eyecare.test", "Omar Khaled", true, "demo-hash-011", "+20-101-000-0011", "Patient" },
                    { 12, new DateTime(2025, 2, 2, 12, 0, 0, 0, DateTimeKind.Utc), "salma.mostafa@eyecare.test", "Salma Mostafa", true, "demo-hash-012", "+20-101-000-0012", "Patient" },
                    { 13, new DateTime(2025, 2, 3, 13, 0, 0, 0, DateTimeKind.Utc), "yousef.adel@eyecare.test", "Yousef Adel", true, "demo-hash-013", "+20-101-000-0013", "Patient" },
                    { 14, new DateTime(2025, 2, 4, 14, 0, 0, 0, DateTimeKind.Utc), "nour.hassan@eyecare.test", "Nour Hassan", true, "demo-hash-014", "+20-101-000-0014", "Patient" },
                    { 15, new DateTime(2025, 2, 5, 15, 0, 0, 0, DateTimeKind.Utc), "karim.tarek@eyecare.test", "Karim Tarek", true, "demo-hash-015", "+20-101-000-0015", "Patient" }
                });

            migrationBuilder.InsertData(
                table: "Patients",
                columns: new[] { "PatientId", "Address", "BirthDate", "Gender", "MedicalNotes", "UserId" },
                values: new object[,]
                {
                    { 1, "12 Nile View Street, Cairo", new DateOnly(1991, 4, 12), "Female", "Mild dry eye; uses lubricating drops.", 11 },
                    { 2, "48 Garden City, Giza", new DateOnly(1985, 9, 3), "Male", "Family history of glaucoma.", 12 },
                    { 3, "7 Corniche Road, Alexandria", new DateOnly(1998, 1, 27), "Female", null, 13 },
                    { 4, "22 El Nasr Street, Cairo", new DateOnly(1979, 11, 15), "Male", "Diabetic retinopathy screening.", 14 },
                    { 5, "9 University Avenue, Giza", new DateOnly(2001, 6, 8), "Female", "Seasonal eye allergy.", 15 }
                });

            migrationBuilder.InsertData(
                table: "Appointments",
                columns: new[] { "AppointmentId", "DoctorId", "Notes", "PatientId", "SlotId", "Status", "Type" },
                values: new object[,]
                {
                    { 1, 1, "Routine retina follow-up.", 1, 1, "Scheduled", "InPerson" },
                    { 2, 2, "Cornea review.", 2, 2, "Scheduled", "Video" },
                    { 3, 3, "Glaucoma pressure check completed.", 3, 3, "Completed", "FollowUp" },
                    { 4, 4, "Patient cancelled due to travel.", 4, 4, "Cancelled", "InPerson" },
                    { 5, 5, "Pediatric eye examination.", 5, 5, "Completed", "InPerson" },
                    { 6, 6, "Retina second opinion.", 1, 6, "Scheduled", "Video" },
                    { 7, 7, "Patient did not attend.", 2, 7, "NoShow", "InPerson" },
                    { 8, 8, "Glaucoma follow-up.", 3, 8, "Scheduled", "FollowUp" },
                    { 9, 9, "Cataract pre-operative assessment.", 4, 9, "Completed", "InPerson" },
                    { 10, 10, "General eye consultation.", 5, 10, "Completed", "Video" }
                });

            migrationBuilder.InsertData(
                table: "EyeImages",
                columns: new[] { "ImageId", "EyeSide", "FilePath", "FileSize", "ImageType", "MimeType", "PatientId", "QualityStatus", "UploadDate" },
                values: new object[,]
                {
                    { 1, "Right", "/uploads/eye-images/sample-001.jpg", 245760L, "Fundus", "image/jpeg", 1, "Good", new DateTime(2026, 11, 20, 9, 15, 0, 0, DateTimeKind.Utc) },
                    { 2, "Left", "/uploads/eye-images/sample-002.jpg", 231424L, "Fundus", "image/jpeg", 2, "Good", new DateTime(2026, 11, 21, 10, 20, 0, 0, DateTimeKind.Utc) },
                    { 3, "Right", "/uploads/eye-images/sample-003.jpg", 512000L, "OCT", "image/jpeg", 3, "Acceptable", new DateTime(2026, 11, 22, 11, 30, 0, 0, DateTimeKind.Utc) },
                    { 4, "Left", "/uploads/eye-images/sample-004.jpg", 198656L, "Fundus", "image/jpeg", 4, "Good", new DateTime(2026, 11, 23, 8, 45, 0, 0, DateTimeKind.Utc) },
                    { 5, "Right", "/uploads/eye-images/sample-005.jpg", 302080L, "Fundus", "image/jpeg", 5, "Poor", new DateTime(2026, 11, 24, 14, 5, 0, 0, DateTimeKind.Utc) },
                    { 6, "Left", "/uploads/eye-images/sample-006.jpg", 450560L, "OCT", "image/jpeg", 1, "Good", new DateTime(2026, 11, 25, 9, 50, 0, 0, DateTimeKind.Utc) },
                    { 7, "Right", "/uploads/eye-images/sample-007.jpg", 276480L, "Fundus", "image/jpeg", 2, "Acceptable", new DateTime(2026, 11, 26, 16, 10, 0, 0, DateTimeKind.Utc) },
                    { 8, "Left", "/uploads/eye-images/sample-008.jpg", 264192L, "Fundus", "image/jpeg", 4, "Good", new DateTime(2026, 11, 27, 12, 0, 0, 0, DateTimeKind.Utc) }
                });

            migrationBuilder.InsertData(
                table: "Prescriptions",
                columns: new[] { "PrescriptionId", "AppointmentId", "DoctorId", "Instructions", "IssueDate", "PatientId" },
                values: new object[,]
                {
                    { 1, null, 1, "Instill one drop of lubricating eye drops in both eyes three times daily for 30 days.", new DateOnly(2026, 11, 22), 1 },
                    { 2, null, 2, "Use prescribed glaucoma drops twice daily and return for a pressure check in two weeks.", new DateOnly(2026, 11, 23), 2 }
                });

            migrationBuilder.InsertData(
                table: "AIResults",
                columns: new[] { "ImageId", "ResultNo", "AnalyzedAt", "ConfidenceScore", "IsUncertain", "ModelVersion", "PredictedDisease" },
                values: new object[,]
                {
                    { 1, 1, new DateTime(2026, 11, 20, 9, 20, 0, 0, DateTimeKind.Utc), 0.93m, false, "v1.2.0", "Diabetic Retinopathy" },
                    { 1, 2, new DateTime(2026, 11, 25, 9, 55, 0, 0, DateTimeKind.Utc), 0.95m, false, "v2.0.0", "Diabetic Retinopathy" },
                    { 2, 1, new DateTime(2026, 11, 21, 10, 25, 0, 0, DateTimeKind.Utc), 0.81m, false, "v1.2.0", "Glaucoma Suspect" },
                    { 3, 1, new DateTime(2026, 11, 22, 11, 35, 0, 0, DateTimeKind.Utc), 0.67m, true, "v1.1.0", "Macular Edema" },
                    { 4, 1, new DateTime(2026, 11, 23, 8, 50, 0, 0, DateTimeKind.Utc), 0.88m, false, "v1.2.0", "Cataract" },
                    { 5, 1, new DateTime(2026, 11, 24, 14, 10, 0, 0, DateTimeKind.Utc), 0.72m, true, "v1.2.0", "Normal" },
                    { 6, 1, new DateTime(2026, 11, 25, 10, 0, 0, 0, DateTimeKind.Utc), 0.78m, false, "v2.0.0", "Corneal Abrasion" },
                    { 7, 1, new DateTime(2026, 11, 26, 16, 15, 0, 0, DateTimeKind.Utc), 0.84m, false, "v2.0.0", "Dry Eye Syndrome" },
                    { 8, 1, new DateTime(2026, 11, 27, 12, 5, 0, 0, DateTimeKind.Utc), 0.69m, true, "v2.0.0", "Normal" }
                });

            migrationBuilder.InsertData(
                table: "Prescriptions",
                columns: new[] { "PrescriptionId", "AppointmentId", "DoctorId", "Instructions", "IssueDate", "PatientId" },
                values: new object[,]
                {
                    { 3, 3, 3, "Apply anti-inflammatory eye drops twice daily for seven days.", new DateOnly(2026, 11, 30), 3 },
                    { 4, 9, 9, "Use lubricating drops as needed before cataract surgery.", new DateOnly(2026, 12, 2), 4 }
                });

            migrationBuilder.InsertData(
                table: "DoctorReviews",
                columns: new[] { "ReviewId", "AssignedAt", "DoctorId", "FollowUpAppointmentId", "ImageId", "Notes", "Recommendations", "ResultNo", "ReviewDate", "ReviewStatus" },
                values: new object[,]
                {
                    { 1, new DateTime(2026, 11, 21, 10, 0, 0, 0, DateTimeKind.Utc), 1, 1, 1, "Mild non-proliferative diabetic retinopathy.", "Schedule follow-up in 8 weeks and optimise glycaemic control.", 1, new DateTime(2026, 11, 22, 9, 0, 0, 0, DateTimeKind.Utc), "Confirmed" },
                    { 2, new DateTime(2026, 11, 22, 9, 0, 0, 0, DateTimeKind.Utc), 2, 2, 2, "Optic disc cupping suspicious for glaucoma.", "Perform visual field test and repeat pressure check.", 1, new DateTime(2026, 11, 23, 10, 0, 0, 0, DateTimeKind.Utc), "Confirmed" },
                    { 3, new DateTime(2026, 11, 23, 12, 0, 0, 0, DateTimeKind.Utc), 3, null, 3, "Possible macular edema; image quality limited.", "Repeat OCT and review in person.", 1, new DateTime(2026, 11, 24, 11, 0, 0, 0, DateTimeKind.Utc), "NeedsFollowUp" },
                    { 4, new DateTime(2026, 11, 24, 9, 0, 0, 0, DateTimeKind.Utc), 4, null, 4, "Age-related cataract changes.", "Discuss cataract surgery options.", 1, new DateTime(2026, 11, 25, 10, 0, 0, 0, DateTimeKind.Utc), "Confirmed" },
                    { 5, new DateTime(2026, 11, 26, 9, 0, 0, 0, DateTimeKind.Utc), 1, null, 1, "Re-analysis result awaiting final review.", null, 2, null, "Pending" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Doctors_LicenseNo",
                table: "Doctors",
                column: "LicenseNo",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Doctors_SpecializationId",
                table: "Doctors",
                column: "SpecializationId");

            migrationBuilder.CreateIndex(
                name: "IX_Doctors_UserId",
                table: "Doctors",
                column: "UserId",
                unique: true);

            migrationBuilder.AddCheckConstraint(
                name: "CK_Doctors_ConsultationFee",
                table: "Doctors",
                sql: "[ConsultationFee] >= 0");

            migrationBuilder.CreateIndex(
                name: "IX_Appointments_DoctorId",
                table: "Appointments",
                column: "DoctorId");

            migrationBuilder.CreateIndex(
                name: "IX_Appointments_PatientId",
                table: "Appointments",
                column: "PatientId");

            migrationBuilder.CreateIndex(
                name: "IX_Appointments_SlotId",
                table: "Appointments",
                column: "SlotId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_DoctorAvailabilities_DoctorId_SlotDate_StartTime",
                table: "DoctorAvailabilities",
                columns: new[] { "DoctorId", "SlotDate", "StartTime" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_DoctorReviews_DoctorId",
                table: "DoctorReviews",
                column: "DoctorId");

            migrationBuilder.CreateIndex(
                name: "IX_DoctorReviews_FollowUpAppointmentId",
                table: "DoctorReviews",
                column: "FollowUpAppointmentId",
                unique: true,
                filter: "[FollowUpAppointmentId] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_DoctorReviews_ImageId_ResultNo",
                table: "DoctorReviews",
                columns: new[] { "ImageId", "ResultNo" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_EyeImages_PatientId",
                table: "EyeImages",
                column: "PatientId");

            migrationBuilder.CreateIndex(
                name: "IX_Patients_UserId",
                table: "Patients",
                column: "UserId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Prescriptions_AppointmentId",
                table: "Prescriptions",
                column: "AppointmentId");

            migrationBuilder.CreateIndex(
                name: "IX_Prescriptions_DoctorId",
                table: "Prescriptions",
                column: "DoctorId");

            migrationBuilder.CreateIndex(
                name: "IX_Prescriptions_PatientId",
                table: "Prescriptions",
                column: "PatientId");

            migrationBuilder.CreateIndex(
                name: "IX_Specializations_Name",
                table: "Specializations",
                column: "Name",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Users_Email",
                table: "Users",
                column: "Email",
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_Doctors_Specializations_SpecializationId",
                table: "Doctors",
                column: "SpecializationId",
                principalTable: "Specializations",
                principalColumn: "SpecializationId",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Doctors_Users_UserId",
                table: "Doctors",
                column: "UserId",
                principalTable: "Users",
                principalColumn: "UserId",
                onDelete: ReferentialAction.Restrict);

            // Preserve the existing doctor names before retiring the legacy columns.
            // The ten existing Doctors rows are reused (DoctorId 1-10), and their
            // names now live in Users (UserId 1-10).
            migrationBuilder.Sql(
                """
                UPDATE [Users]
                SET [FullName] = [Doctors].[Name]
                FROM [Users]
                INNER JOIN [Doctors] ON [Doctors].[UserId] = [Users].[UserId];
                """);

            migrationBuilder.DropColumn(
                name: "Name",
                table: "Doctors");

            migrationBuilder.DropColumn(
                name: "Specialty",
                table: "Doctors");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Doctors_Specializations_SpecializationId",
                table: "Doctors");

            migrationBuilder.DropForeignKey(
                name: "FK_Doctors_Users_UserId",
                table: "Doctors");

            migrationBuilder.DropTable(
                name: "DoctorReviews");

            migrationBuilder.DropTable(
                name: "Prescriptions");

            migrationBuilder.DropTable(
                name: "Specializations");

            migrationBuilder.DropTable(
                name: "AIResults");

            migrationBuilder.DropTable(
                name: "Appointments");

            migrationBuilder.DropTable(
                name: "EyeImages");

            migrationBuilder.DropTable(
                name: "DoctorAvailabilities");

            migrationBuilder.DropTable(
                name: "Patients");

            migrationBuilder.DropTable(
                name: "Users");

            migrationBuilder.DropIndex(
                name: "IX_Doctors_LicenseNo",
                table: "Doctors");

            migrationBuilder.DropIndex(
                name: "IX_Doctors_SpecializationId",
                table: "Doctors");

            migrationBuilder.DropIndex(
                name: "IX_Doctors_UserId",
                table: "Doctors");

            migrationBuilder.DropCheckConstraint(
                name: "CK_Doctors_ConsultationFee",
                table: "Doctors");

            migrationBuilder.DropColumn(
                name: "Bio",
                table: "Doctors");

            migrationBuilder.DropColumn(
                name: "City",
                table: "Doctors");

            migrationBuilder.DropColumn(
                name: "ConsultationFee",
                table: "Doctors");

            migrationBuilder.DropColumn(
                name: "IsVerified",
                table: "Doctors");

            migrationBuilder.DropColumn(
                name: "LicenseNo",
                table: "Doctors");

            migrationBuilder.DropColumn(
                name: "SpecializationId",
                table: "Doctors");

            migrationBuilder.DropColumn(
                name: "UserId",
                table: "Doctors");

            migrationBuilder.RenameColumn(
                name: "DoctorId",
                table: "Doctors",
                newName: "Id");

            migrationBuilder.AddColumn<string>(
                name: "Name",
                table: "Doctors",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Specialty",
                table: "Doctors",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.UpdateData(
                table: "Doctors",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "Name", "Specialty" },
                values: new object[] { "Dr. Ahmed Ali", "Retina" });

            migrationBuilder.UpdateData(
                table: "Doctors",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "Name", "Specialty" },
                values: new object[] { "Dr. Mona Hassan", "Cornea" });

            migrationBuilder.UpdateData(
                table: "Doctors",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "Name", "Specialty" },
                values: new object[] { "Dr. Omar Samir", "Glaucoma" });

            migrationBuilder.UpdateData(
                table: "Doctors",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "Name", "Specialty" },
                values: new object[] { "Dr. Sara Adel", "Cataract" });

            migrationBuilder.UpdateData(
                table: "Doctors",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "Name", "Specialty" },
                values: new object[] { "Dr. Khaled Nabil", "Pediatric Ophthalmology" });

            migrationBuilder.UpdateData(
                table: "Doctors",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "Name", "Specialty" },
                values: new object[] { "Dr. Heba Mostafa", "Retina" });

            migrationBuilder.UpdateData(
                table: "Doctors",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "Name", "Specialty" },
                values: new object[] { "Dr. Youssef Tarek", "Cornea" });

            migrationBuilder.UpdateData(
                table: "Doctors",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "Name", "Specialty" },
                values: new object[] { "Dr. Nada Ibrahim", "Glaucoma" });

            migrationBuilder.UpdateData(
                table: "Doctors",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "Name", "Specialty" },
                values: new object[] { "Dr. Mahmoud Fathy", "Cataract" });

            migrationBuilder.UpdateData(
                table: "Doctors",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "Name", "Specialty" },
                values: new object[] { "Dr. Rania Said", "General Ophthalmology" });
        }
    }
}
