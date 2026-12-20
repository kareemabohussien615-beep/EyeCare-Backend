/* =====================================================================
   EyeCare - كويريز القراءة (SELECT) لكل أجزاء السيستم
   ---------------------------------------------------------------------
   الملف ده بيقرأ بس، ومش بيغيّر أي داتا. شغّله براحتك.
   في SSMS: علّم على كويري واحدة بالماوس واضغط F5 عشان تشغلها لوحدها.
   لو الجداول فيها صفوف قليلة، شغّل السيرفر مرة (scripts\run-demo.ps1): بيضيف 20 صف وأكتر لكل جدول.
   كل كويري ليها رابط في الـ API مكتوب في docs/guides/CONNECT-MOBILE-AND-FRONTEND.md
   ===================================================================== */
USE EyeCareDb;
SET NOCOUNT ON;
GO

/* =============== 1) الحسابات (Users) =============== */

-- 1.1 كل المستخدمين واسم كل واحد حسب دوره (الأدمن والصيدلي مالهمش اسم في الداتابيز)
SELECT u.UserId, u.Email, u.Role, COALESCE(p.FullName, d.FullName, N'-') AS FullName,
       u.Phone, u.IsActive, u.IsEmailVerified
FROM Users u
LEFT JOIN Patients p ON p.UserId = u.UserId
LEFT JOIN Doctors  d ON d.UserId = u.UserId
ORDER BY u.Role, u.UserId;

-- 1.2 عدد المستخدمين في كل دور
SELECT Role, COUNT(*) AS UsersCount FROM Users GROUP BY Role ORDER BY UsersCount DESC;

-- 1.3 تسجيل الدخول: أول خطوة هي البحث بالإيميل (الباسورد متشفّر، والمقارنة بتتم في الكود)
SELECT UserId, Email, Role, IsActive, IsEmailVerified, LEFT(PasswordHash, 7) + '...' AS HashStart
FROM Users WHERE Email = 'omar.khaled@eyecare.test';

-- 1.4 الحسابات الموقوفة أو اللي ما أكدتش الإيميل (فاضية لحد ما حد يسجل حساب جديد)
SELECT UserId, Email, Role, IsActive, IsEmailVerified
FROM Users WHERE IsActive = 0 OR IsEmailVerified = 0;

-- 1.5 طلبات استرجاع الباسورد وحالة كل طلب
SELECT t.TokenId, u.Email, t.ExpiresAt, t.UsedAt,
       CASE WHEN t.UsedAt IS NOT NULL THEN 'Used'
            WHEN t.ExpiresAt < SYSUTCDATETIME() THEN 'Expired' ELSE 'Valid' END AS TokenState
FROM PasswordResetTokens t JOIN Users u ON u.UserId = t.UserId;

-- 1.6 الأجهزة اللي لسه داخلة (Refresh Tokens شغالة). بتظهر بعد ما حد يعمل Login
SELECT u.Email, r.CreatedAt, r.ExpiresAt
FROM RefreshTokens r JOIN Users u ON u.UserId = r.UserId
WHERE r.RevokedAt IS NULL AND r.ExpiresAt > SYSUTCDATETIME();

-- 1.7 طلبات تأكيد الإيميل اللي لسه ما اتأكدتش (فاضية لحد ما حد يسجل حساب جديد)
SELECT u.Email, e.CreatedAt, e.ExpiresAt
FROM EmailVerificationTokens e JOIN Users u ON u.UserId = e.UserId
WHERE e.UsedAt IS NULL;

-- 1.8 المستخدمين الجداد في كل شهر
SELECT FORMAT(CreatedAt, 'yyyy-MM') AS [Month], COUNT(*) AS NewUsers
FROM Users GROUP BY FORMAT(CreatedAt, 'yyyy-MM') ORDER BY [Month];
GO

/* =============== 2) الدكاترة والتخصصات =============== */

-- 2.1 كل الدكاترة بالتخصص
SELECT d.DoctorId, d.FullName, s.Name AS Specialization, d.City, d.ConsultationFee, d.VerificationStatus
FROM Doctors d JOIN Specializations s ON s.SpecializationId = d.SpecializationId
ORDER BY d.FullName;

-- 2.2 البحث عن دكتور بالاسم والمدينة والتخصص (نفس فكرة GET /api/v1/doctors)
DECLARE @Name NVARCHAR(150) = NULL, @City NVARCHAR(100) = N'Cairo', @SpecializationId INT = NULL;
SELECT d.DoctorId, d.FullName, s.Name AS Specialization, d.City, d.ConsultationFee
FROM Doctors d
JOIN Specializations s ON s.SpecializationId = d.SpecializationId
JOIN Users u ON u.UserId = d.UserId
WHERE d.VerificationStatus = 'Verified' AND u.IsActive = 1
  AND (@Name IS NULL OR d.FullName LIKE N'%' + @Name + N'%')
  AND (@City IS NULL OR d.City = @City)
  AND (@SpecializationId IS NULL OR d.SpecializationId = @SpecializationId)
ORDER BY d.FullName;

-- 2.3 عدد الدكاترة ومتوسط سعر الكشف في كل تخصص
SELECT s.Name, COUNT(d.DoctorId) AS Doctors, CAST(AVG(d.ConsultationFee) AS DECIMAL(10,2)) AS AvgFee
FROM Specializations s LEFT JOIN Doctors d ON d.SpecializationId = s.SpecializationId
GROUP BY s.Name ORDER BY Doctors DESC, s.Name;

-- 2.4 الدكاترة اللي مستنيين توثيق الأدمن (فاضية في الداتا التجريبية لحد ما دكتور جديد يسجل)
SELECT DoctorId, FullName, LicenseNo, City FROM Doctors WHERE VerificationStatus = 'Pending';

-- 2.5 عدد الدكاترة في كل مدينة
SELECT City, COUNT(*) AS Doctors FROM Doctors GROUP BY City ORDER BY Doctors DESC, City;

-- 2.6 أرخص دكتور في كل تخصص
SELECT Specialization, FullName, City, ConsultationFee
FROM (SELECT s.Name AS Specialization, d.FullName, d.City, d.ConsultationFee,
             ROW_NUMBER() OVER (PARTITION BY s.SpecializationId ORDER BY d.ConsultationFee, d.DoctorId) AS RowNo
      FROM Doctors d JOIN Specializations s ON s.SpecializationId = d.SpecializationId
      WHERE d.VerificationStatus = 'Verified') x
WHERE RowNo = 1 ORDER BY ConsultationFee;
GO

/* =============== 3) المواعيد والحجز =============== */

-- 3.1 المواعيد الفاضية الجاية لكل دكتور
SELECT d.FullName AS Doctor, a.SlotId, a.SlotDate, a.StartTime, a.EndTime
FROM DoctorAvailabilities a JOIN Doctors d ON d.DoctorId = a.DoctorId
WHERE a.IsBooked = 0 AND a.SlotDate > CAST(GETDATE() AS DATE) ORDER BY a.SlotDate, a.StartTime;

-- 3.2 كل الحجوزات بالمريض والدكتور والوقت
SELECT ap.AppointmentId, p.FullName AS Patient, d.FullName AS Doctor, s.SlotDate, s.StartTime, ap.Type, ap.Status
FROM Appointments ap
JOIN Patients p ON p.PatientId = ap.PatientId
JOIN Doctors  d ON d.DoctorId  = ap.DoctorId
JOIN DoctorAvailabilities s ON s.SlotId = ap.SlotId
ORDER BY s.SlotDate, s.StartTime;

-- 3.3 حجوزات مريض معين
DECLARE @PatientId INT = 1;
SELECT ap.AppointmentId, d.FullName AS Doctor, s.SlotDate, s.StartTime, ap.Status
FROM Appointments ap
JOIN Doctors d ON d.DoctorId = ap.DoctorId
JOIN DoctorAvailabilities s ON s.SlotId = ap.SlotId
WHERE ap.PatientId = @PatientId ORDER BY s.SlotDate;

-- 3.4 جدول دكتور في يوم معين
DECLARE @DoctorId INT = 1, @Day DATE = '2026-12-07';
SELECT s.StartTime, s.EndTime, s.IsBooked, p.FullName AS Patient, ap.Status
FROM DoctorAvailabilities s
LEFT JOIN Appointments ap ON ap.SlotId = s.SlotId
LEFT JOIN Patients p ON p.PatientId = ap.PatientId
WHERE s.DoctorId = @DoctorId AND s.SlotDate = @Day ORDER BY s.StartTime;

-- 3.5 عدد الحجوزات في كل حالة
SELECT Status, COUNT(*) AS AppointmentsCount FROM Appointments GROUP BY Status;

-- 3.6 تاريخ كل ميعاد اتلغى حجزه: كام مرة اتلغى، ومحجوز دلوقتي ولا لأ
SELECT s.SlotId, s.SlotDate, s.StartTime,
       SUM(CASE WHEN ap.Status = 'Cancelled' THEN 1 ELSE 0 END) AS CancelledBookings,
       SUM(CASE WHEN ap.Status <> 'Cancelled' THEN 1 ELSE 0 END) AS ActiveBookings
FROM DoctorAvailabilities s JOIN Appointments ap ON ap.SlotId = s.SlotId
GROUP BY s.SlotId, s.SlotDate, s.StartTime
HAVING SUM(CASE WHEN ap.Status = 'Cancelled' THEN 1 ELSE 0 END) > 0;

-- 3.7 الحجوزات الجاية
SELECT s.SlotDate, s.StartTime, p.FullName AS Patient, d.FullName AS Doctor, ap.Type
FROM Appointments ap
JOIN DoctorAvailabilities s ON s.SlotId = ap.SlotId
JOIN Patients p ON p.PatientId = ap.PatientId
JOIN Doctors  d ON d.DoctorId  = ap.DoctorId
WHERE ap.Status = 'Scheduled' AND s.SlotDate >= CAST(GETDATE() AS DATE)
ORDER BY s.SlotDate, s.StartTime;

-- 3.8 أكتر ساعات عليها حجز
SELECT DATEPART(HOUR, s.StartTime) AS [Hour], COUNT(*) AS Appointments
FROM Appointments ap JOIN DoctorAvailabilities s ON s.SlotId = ap.SlotId
WHERE ap.Status <> 'Cancelled' GROUP BY DATEPART(HOUR, s.StartTime) ORDER BY Appointments DESC;

-- 3.9 كل دكتور: كام كشف تم، وكام اتلغى، وكام مريض ما جاش
SELECT d.FullName,
       SUM(CASE WHEN ap.Status = 'Completed' THEN 1 ELSE 0 END) AS Completed,
       SUM(CASE WHEN ap.Status = 'Cancelled' THEN 1 ELSE 0 END) AS Cancelled,
       SUM(CASE WHEN ap.Status = 'NoShow'    THEN 1 ELSE 0 END) AS NoShow
FROM Doctors d JOIN Appointments ap ON ap.DoctorId = d.DoctorId
GROUP BY d.DoctorId, d.FullName ORDER BY Completed DESC, d.FullName;
GO

/* =============== 4) فحص الأعراض =============== */

-- 4.1 كل الفحوصات والنصيحة
SELECT c.CheckId, p.FullName, c.CheckDate, c.AffectedEye, c.Redness, c.Itching, c.Pain, c.Discharge,
       c.Summary, c.Advice, c.RecommendDoctor
FROM SymptomChecks c JOIN Patients p ON p.PatientId = c.PatientId ORDER BY c.CheckDate DESC;

-- 4.2 المرضى اللي السيستم نصحهم يروحوا لدكتور، وعندهم كام حجز جاي
SELECT p.PatientId, p.FullName, COUNT(a.AppointmentId) AS UpcomingAppointments
FROM Patients p
LEFT JOIN Appointments a ON a.PatientId = p.PatientId AND a.Status = 'Scheduled'
WHERE EXISTS (SELECT 1 FROM SymptomChecks c WHERE c.PatientId = p.PatientId AND c.RecommendDoctor = 1)
GROUP BY p.PatientId, p.FullName;

-- 4.3 أكتر الأعراض انتشارًا
SELECT v.Symptom, SUM(CAST(v.HasIt AS INT)) AS Checks
FROM SymptomChecks c
CROSS APPLY (VALUES (N'احمرار', c.Redness), (N'حكة', c.Itching), (N'إفرازات', c.Discharge), (N'ألم', c.Pain)) v(Symptom, HasIt)
GROUP BY v.Symptom ORDER BY Checks DESC;
GO

/* =============== 5) صور العين ونتايج الـ AI =============== */

-- 5.1 كل صورة وآخر نتيجة ليها
SELECT i.ImageId, p.FullName, i.ImageType, i.EyeSide, i.QualityStatus, r.PredictedDisease, r.ConfidenceScore, r.IsUncertain
FROM EyeImages i
JOIN Patients p ON p.PatientId = i.PatientId
OUTER APPLY (SELECT TOP 1 * FROM AIResults x WHERE x.ImageId = i.ImageId ORDER BY x.ResultNo DESC) r
ORDER BY i.ImageId;

-- 5.2 النتايج اللي الموديل مش متأكد منها (محتاجة دكتور)
SELECT ImageId, ResultNo, PredictedDisease, ConfidenceScore, ModelVersion
FROM AIResults WHERE IsUncertain = 1 ORDER BY ConfidenceScore;

-- 5.3 الأمراض الأكتر ظهورًا
SELECT PredictedDisease, COUNT(*) AS Results, CAST(AVG(ConfidenceScore) AS DECIMAL(5,4)) AS AvgConfidence
FROM AIResults GROUP BY PredictedDisease ORDER BY Results DESC, PredictedDisease;

-- 5.4 صور اتحللت أكتر من مرة (عشان كده المفتاح مركب: ImageId + ResultNo)
SELECT ImageId, COUNT(*) AS Analyses FROM AIResults GROUP BY ImageId HAVING COUNT(*) > 1;

-- 5.5 ★ الناس اللي عندهم مرض معين (غيّر اسم المرض براحتك)
-- Cataract = مياه بيضاء | Glaucoma = مياه زرقاء | Diabetic Retinopathy = اعتلال الشبكية السكري
-- Macular Edema = تورم مركز الشبكية | Dry Eye Syndrome = جفاف العين | Corneal Abrasion = خدش القرنية
-- القاعدة: رأي الدكتور المؤكد الأول، وإلا آخر نتيجة AI طالما الدكتور ما رفضهاش. المريض بيظهر مرة واحدة.
DECLARE @Disease NVARCHAR(150) = N'Cataract';
SELECT PatientId, FullName, Gender, Age, Phone, EyeSide, ConfidenceScore, ReviewStatus, Doctor
FROM (SELECT p.PatientId, p.FullName, p.Gender, u.Phone, i.EyeSide, r.ConfidenceScore,
             DATEDIFF(YEAR, p.BirthDate, GETDATE())
               - CASE WHEN DATEADD(YEAR, DATEDIFF(YEAR, p.BirthDate, GETDATE()), p.BirthDate) > GETDATE() THEN 1 ELSE 0 END AS Age,
             ISNULL(rv.ReviewStatus, 'NotReviewed') AS ReviewStatus, d.FullName AS Doctor,
             ROW_NUMBER() OVER (PARTITION BY p.PatientId ORDER BY r.AnalyzedAt DESC, r.ImageId DESC, r.ResultNo DESC) AS RowNo
      FROM AIResults r
      JOIN EyeImages i ON i.ImageId = r.ImageId
      JOIN Patients  p ON p.PatientId = i.PatientId
      JOIN Users     u ON u.UserId = p.UserId
      LEFT JOIN DoctorReviews rv ON rv.ImageId = r.ImageId AND rv.ResultNo = r.ResultNo
      LEFT JOIN Doctors d ON d.DoctorId = rv.DoctorId
      WHERE r.PredictedDisease = @Disease
        AND (rv.ReviewStatus = 'Confirmed'
       OR (ISNULL(rv.ReviewStatus, '') <> 'Rejected'
           AND NOT EXISTS (SELECT 1 FROM AIResults x WHERE x.ImageId = r.ImageId AND x.ResultNo > r.ResultNo)))) x
WHERE RowNo = 1 ORDER BY FullName;

-- 5.6 عدد المرضى في كل مرض، وكام واحد الدكتور أكد حالته
SELECT r.PredictedDisease, COUNT(DISTINCT i.PatientId) AS Patients,
       COUNT(DISTINCT CASE WHEN rv.ReviewStatus = 'Confirmed' THEN i.PatientId END) AS ConfirmedPatients
FROM AIResults r
JOIN EyeImages i ON i.ImageId = r.ImageId
LEFT JOIN DoctorReviews rv ON rv.ImageId = r.ImageId AND rv.ResultNo = r.ResultNo
WHERE (rv.ReviewStatus = 'Confirmed'
       OR (ISNULL(rv.ReviewStatus, '') <> 'Rejected'
           AND NOT EXISTS (SELECT 1 FROM AIResults x WHERE x.ImageId = r.ImageId AND x.ResultNo > r.ResultNo)))
GROUP BY r.PredictedDisease ORDER BY Patients DESC, r.PredictedDisease;

-- 5.7 كل مرض حسب النوع (رجالة وستات)
SELECT r.PredictedDisease,
       COUNT(DISTINCT CASE WHEN p.Gender = 'Male'   THEN p.PatientId END) AS Male,
       COUNT(DISTINCT CASE WHEN p.Gender = 'Female' THEN p.PatientId END) AS Female
FROM AIResults r
JOIN EyeImages i ON i.ImageId = r.ImageId
JOIN Patients  p ON p.PatientId = i.PatientId
LEFT JOIN DoctorReviews rv ON rv.ImageId = r.ImageId AND rv.ResultNo = r.ResultNo
WHERE (rv.ReviewStatus = 'Confirmed'
       OR (ISNULL(rv.ReviewStatus, '') <> 'Rejected'
           AND NOT EXISTS (SELECT 1 FROM AIResults x WHERE x.ImageId = r.ImageId AND x.ResultNo > r.ResultNo)))
GROUP BY r.PredictedDisease ORDER BY r.PredictedDisease;

-- 5.8 مرضى عندهم أكتر من مرض
SELECT p.PatientId, p.FullName, COUNT(DISTINCT r.PredictedDisease) AS Diseases
FROM AIResults r
JOIN EyeImages i ON i.ImageId = r.ImageId
JOIN Patients  p ON p.PatientId = i.PatientId
LEFT JOIN DoctorReviews rv ON rv.ImageId = r.ImageId AND rv.ResultNo = r.ResultNo
WHERE r.PredictedDisease <> 'Normal' AND (rv.ReviewStatus = 'Confirmed'
       OR (ISNULL(rv.ReviewStatus, '') <> 'Rejected'
           AND NOT EXISTS (SELECT 1 FROM AIResults x WHERE x.ImageId = r.ImageId AND x.ResultNo > r.ResultNo)))
GROUP BY p.PatientId, p.FullName HAVING COUNT(DISTINCT r.PredictedDisease) > 1;

-- 5.9 مرضى عندهم مرض ومالهمش حجز جاي (محتاجين متابعة)
SELECT DISTINCT p.PatientId, p.FullName, u.Phone, r.PredictedDisease
FROM AIResults r
JOIN EyeImages i ON i.ImageId = r.ImageId
JOIN Patients  p ON p.PatientId = i.PatientId
JOIN Users     u ON u.UserId = p.UserId
LEFT JOIN DoctorReviews rv ON rv.ImageId = r.ImageId AND rv.ResultNo = r.ResultNo
WHERE r.PredictedDisease <> 'Normal' AND (rv.ReviewStatus = 'Confirmed'
       OR (ISNULL(rv.ReviewStatus, '') <> 'Rejected'
           AND NOT EXISTS (SELECT 1 FROM AIResults x WHERE x.ImageId = r.ImageId AND x.ResultNo > r.ResultNo)))
  AND NOT EXISTS (SELECT 1 FROM Appointments a JOIN DoctorAvailabilities s ON s.SlotId = a.SlotId
                  WHERE a.PatientId = p.PatientId AND a.Status = 'Scheduled' AND s.SlotDate >= CAST(GETDATE() AS DATE))
ORDER BY p.FullName;

-- 5.10 جودة الصور
SELECT QualityStatus, COUNT(*) AS Images FROM EyeImages GROUP BY QualityStatus ORDER BY Images DESC;
GO

/* =============== 6) مراجعة الدكتور =============== */

-- 6.1 كل مراجعة: المريض، رأي الـ AI، ورأي الدكتور
SELECT rv.ReviewId, p.FullName AS Patient, r.PredictedDisease, r.ConfidenceScore,
       d.FullName AS Doctor, rv.ReviewStatus, rv.Notes, rv.Recommendations
FROM DoctorReviews rv
JOIN AIResults r ON r.ImageId = rv.ImageId AND r.ResultNo = rv.ResultNo
JOIN EyeImages i ON i.ImageId = r.ImageId
JOIN Patients  p ON p.PatientId = i.PatientId
JOIN Doctors   d ON d.DoctorId = rv.DoctorId;

-- 6.2 الحالات اللي مستنية رأي الدكتور
SELECT rv.ReviewId, d.FullName AS Doctor, rv.AssignedAt
FROM DoctorReviews rv JOIN Doctors d ON d.DoctorId = rv.DoctorId WHERE rv.ReviewStatus = 'Pending';

-- 6.3 نتايج AI لسه محدش راجعها
SELECT r.ImageId, r.ResultNo, r.PredictedDisease
FROM AIResults r
LEFT JOIN DoctorReviews rv ON rv.ImageId = r.ImageId AND rv.ResultNo = r.ResultNo
WHERE rv.ReviewId IS NULL;

-- 6.4 مراجعات اتحددلها ميعاد متابعة
SELECT rv.ReviewId, d.FullName AS Doctor, s.SlotDate, s.StartTime
FROM DoctorReviews rv
JOIN Doctors d ON d.DoctorId = rv.DoctorId
JOIN Appointments a ON a.AppointmentId = rv.FollowUpAppointmentId
JOIN DoctorAvailabilities s ON s.SlotId = a.SlotId;

-- 6.5 الدكتور بيتفق مع الـ AI قد إيه في كل مرض؟
SELECT r.PredictedDisease,
       SUM(CASE WHEN rv.ReviewStatus = 'Confirmed' THEN 1 ELSE 0 END) AS Confirmed,
       SUM(CASE WHEN rv.ReviewStatus = 'Rejected'  THEN 1 ELSE 0 END) AS Rejected
FROM DoctorReviews rv JOIN AIResults r ON r.ImageId = rv.ImageId AND r.ResultNo = rv.ResultNo
WHERE rv.ReviewStatus IN ('Confirmed', 'Rejected')
GROUP BY r.PredictedDisease ORDER BY r.PredictedDisease;

-- 6.6 متوسط وقت رد كل دكتور بالساعات
SELECT d.FullName, COUNT(*) AS Reviews, AVG(DATEDIFF(HOUR, rv.AssignedAt, rv.ReviewDate)) AS AvgHours
FROM DoctorReviews rv JOIN Doctors d ON d.DoctorId = rv.DoctorId
WHERE rv.ReviewDate IS NOT NULL GROUP BY d.DoctorId, d.FullName ORDER BY AvgHours;
GO

/* =============== 7) الروشتات =============== */

-- 7.1 كل روشتة بالأدوية اللي فيها
SELECT pr.PrescriptionId, p.FullName AS Patient, d.FullName AS Doctor, pr.IssueDate,
       it.ItemNo, it.MedicineName, it.Dosage, it.Frequency, it.Duration
FROM Prescriptions pr
JOIN Patients p ON p.PatientId = pr.PatientId
JOIN Doctors  d ON d.DoctorId  = pr.DoctorId
LEFT JOIN PrescriptionItems it ON it.PrescriptionId = pr.PrescriptionId
ORDER BY pr.PrescriptionId, it.ItemNo;

-- 7.2 أدوية الروشتات موجودة في أنهي صيدلية؟ (الربط بالاسم)
SELECT it.PrescriptionId, it.MedicineName, ph.Name AS Pharmacy, pm.Price, pm.StockQuantity
FROM PrescriptionItems it
LEFT JOIN Medicines m ON m.Name = it.MedicineName
LEFT JOIN PharmacyMedicines pm ON pm.MedicineId = m.MedicineId AND pm.Availability = 1
LEFT JOIN Pharmacies ph ON ph.PharmacyId = pm.PharmacyId
ORDER BY it.PrescriptionId;

-- 7.3 أكتر الأدوية اللي بتتكتب في الروشتات
SELECT MedicineName, COUNT(*) AS TimesPrescribed
FROM PrescriptionItems GROUP BY MedicineName ORDER BY TimesPrescribed DESC, MedicineName;

-- 7.4 كل دكتور كتب كام روشتة
SELECT d.FullName, COUNT(pr.PrescriptionId) AS Prescriptions
FROM Doctors d JOIN Prescriptions pr ON pr.DoctorId = d.DoctorId
GROUP BY d.DoctorId, d.FullName ORDER BY Prescriptions DESC, d.FullName;
GO

/* =============== 8) الصيدليات والأدوية =============== */

-- 8.1 الصيدليات وعدد الصيادلة والأدوية في كل واحدة
SELECT ph.PharmacyId, ph.Name, ph.Location, ph.DeliveryService, ph.VerificationStatus,
       (SELECT COUNT(*) FROM Pharmacists x WHERE x.PharmacyId = ph.PharmacyId) AS Pharmacists,
       (SELECT COUNT(*) FROM PharmacyMedicines y WHERE y.PharmacyId = ph.PharmacyId) AS Medicines
FROM Pharmacies ph;

-- 8.2 البحث عن دوا ومقارنة السعر بين الصيدليات
DECLARE @Medicine NVARCHAR(150) = N'Artificial';
SELECT m.Name AS Medicine, ph.Name AS Pharmacy, pm.Price, pm.StockQuantity, pm.Availability
FROM PharmacyMedicines pm
JOIN Medicines m ON m.MedicineId = pm.MedicineId
JOIN Pharmacies ph ON ph.PharmacyId = pm.PharmacyId
WHERE m.Name LIKE N'%' + @Medicine + N'%' ORDER BY pm.Price;

-- 8.3 أدوية خلصت أو قربت تخلص (أقل من 20)
SELECT ph.Name AS Pharmacy, m.Name AS Medicine, pm.StockQuantity
FROM PharmacyMedicines pm
JOIN Medicines m ON m.MedicineId = pm.MedicineId
JOIN Pharmacies ph ON ph.PharmacyId = pm.PharmacyId
WHERE pm.StockQuantity < 20 ORDER BY pm.StockQuantity;

-- 8.4 الأدوية اللي لازملها روشتة
SELECT MedicineId, Name, DosageForm FROM Medicines WHERE RequiresPrescription = 1;

-- 8.5 الصيادلة وكل واحد شغال فين
SELECT x.PharmacistId, u.Email, x.LicenseNo, x.HireDate, ph.Name AS Pharmacy
FROM Pharmacists x JOIN Users u ON u.UserId = x.UserId JOIN Pharmacies ph ON ph.PharmacyId = x.PharmacyId;

-- 8.6 أرخص صيدلية لكل دوا
SELECT Medicine, Pharmacy, Location, Price
FROM (SELECT m.Name AS Medicine, ph.Name AS Pharmacy, ph.Location, pm.Price,
             ROW_NUMBER() OVER (PARTITION BY m.MedicineId ORDER BY pm.Price, ph.PharmacyId) AS RowNo
      FROM PharmacyMedicines pm
      JOIN Medicines m ON m.MedicineId = pm.MedicineId
      JOIN Pharmacies ph ON ph.PharmacyId = pm.PharmacyId
      WHERE pm.Availability = 1 AND pm.StockQuantity > 0 AND ph.VerificationStatus = 'Verified') x
WHERE RowNo = 1 ORDER BY Medicine;

-- 8.7 أدوية مش موجودة في أي صيدلية دلوقتي
SELECT m.MedicineId, m.Name FROM Medicines m
WHERE NOT EXISTS (SELECT 1 FROM PharmacyMedicines pm JOIN Pharmacies ph ON ph.PharmacyId = pm.PharmacyId
                  WHERE pm.MedicineId = m.MedicineId AND pm.Availability = 1 AND pm.StockQuantity > 0
                    AND ph.VerificationStatus = 'Verified');

-- 8.8 الصيدليات اللي مستنية موافقة الأدمن
SELECT PharmacyId, Name, Location, Phone FROM Pharmacies WHERE VerificationStatus = 'Pending';
GO

/* =============== 9) طلبات الأدوية =============== */

-- 9.1 كل الطلبات بالأصناف
SELECT o.OrderId, p.FullName AS Patient, ph.Name AS Pharmacy, o.Status, o.DeliveryOption,
       m.Name AS Medicine, i.Quantity, i.UnitPrice, i.Quantity * i.UnitPrice AS LineTotal, o.TotalPrice
FROM MedicineOrders o
JOIN Patients p ON p.PatientId = o.PatientId
JOIN Pharmacies ph ON ph.PharmacyId = o.PharmacyId
JOIN OrderItems i ON i.OrderId = o.OrderId
JOIN Medicines m ON m.MedicineId = i.MedicineId
ORDER BY o.OrderId;

-- 9.2 الطلبات اللي لسه ما خلصتش
SELECT OrderId, PatientId, PharmacyId, OrderDate, Status, TotalPrice
FROM MedicineOrders WHERE Status NOT IN ('Delivered', 'Cancelled') ORDER BY OrderDate;

-- 9.3 مبيعات كل صيدلية
SELECT ph.Name, COUNT(o.OrderId) AS Orders,
       COALESCE(SUM(CASE WHEN o.Status = 'Delivered' THEN o.TotalPrice ELSE 0 END), 0) AS DeliveredRevenue,
       COALESCE(SUM(CASE WHEN o.Status <> 'Cancelled' THEN o.TotalPrice ELSE 0 END), 0) AS AllRevenue
FROM Pharmacies ph LEFT JOIN MedicineOrders o ON o.PharmacyId = ph.PharmacyId
GROUP BY ph.PharmacyId, ph.Name ORDER BY AllRevenue DESC;

-- 9.4 الأدوية الأكتر مبيعًا
SELECT m.Name, SUM(i.Quantity) AS SoldQuantity
FROM OrderItems i JOIN Medicines m ON m.MedicineId = i.MedicineId
JOIN MedicineOrders o ON o.OrderId = i.OrderId
WHERE o.Status <> 'Cancelled' GROUP BY m.Name ORDER BY SoldQuantity DESC;

-- 9.5 عدد الطلبات في كل حالة
SELECT Status, COUNT(*) AS Orders FROM MedicineOrders GROUP BY Status ORDER BY Orders DESC;

-- 9.6 المبيعات في كل شهر
SELECT FORMAT(OrderDate, 'yyyy-MM') AS [Month], COUNT(*) AS Orders, SUM(TotalPrice) AS Revenue
FROM MedicineOrders WHERE Status <> 'Cancelled'
GROUP BY FORMAT(OrderDate, 'yyyy-MM') ORDER BY [Month];

-- 9.7 أكتر المرضى شراء
SELECT TOP 10 p.FullName, COUNT(*) AS Orders, SUM(o.TotalPrice) AS TotalSpent
FROM MedicineOrders o JOIN Patients p ON p.PatientId = o.PatientId
WHERE o.Status <> 'Cancelled' GROUP BY p.PatientId, p.FullName ORDER BY TotalSpent DESC;
GO

/* =============== 10) الإشعارات وسجل النشاط =============== */

-- 10.1 إشعارات كل مستخدم، والجديد الأول
SELECT u.Email, n.Title, n.Message, n.IsRead, n.CreatedAt
FROM Notifications n JOIN Users u ON u.UserId = n.UserId ORDER BY n.CreatedAt DESC;

-- 10.2 عدد الإشعارات اللي ما اتقرتش
SELECT u.Email, COUNT(*) AS Unread
FROM Notifications n JOIN Users u ON u.UserId = n.UserId WHERE n.IsRead = 0 GROUP BY u.Email;

-- 10.3 سجل النشاط: مين عمل إيه وإمتى
SELECT l.CreatedAt, u.Email, u.Role, l.Action
FROM ActivityLogs l JOIN Users u ON u.UserId = l.UserId ORDER BY l.CreatedAt DESC;

-- 10.4 الأدمن وصلاحياتهم
SELECT a.AdminId, u.Email, a.CanManageUsers, a.CanManageDoctors, a.CanManagePharmacies, a.CanMonitorActivity
FROM Admins a JOIN Users u ON u.UserId = a.UserId;
GO

/* =============== 11) كويريز كبيرة للعرض قدام الدكتور =============== */

-- 11.1 رحلة المريض كاملة: صورة -> AI -> مراجعة الدكتور
SELECT p.FullName AS Patient, i.ImageId, i.UploadDate, r.PredictedDisease, r.ConfidenceScore,
       COALESCE(d.FullName, N'لسه') AS ReviewedBy, COALESCE(rv.ReviewStatus, 'NotReviewed') AS ReviewStatus
FROM Patients p
JOIN EyeImages i ON i.PatientId = p.PatientId
LEFT JOIN AIResults r ON r.ImageId = i.ImageId
LEFT JOIN DoctorReviews rv ON rv.ImageId = r.ImageId AND rv.ResultNo = r.ResultNo
LEFT JOIN Doctors d ON d.DoctorId = rv.DoctorId
ORDER BY p.FullName, i.UploadDate, r.ResultNo;

-- 11.2 ملخص كل مريض
SELECT p.PatientId, p.FullName,
       (SELECT COUNT(*) FROM EyeImages x      WHERE x.PatientId = p.PatientId) AS Images,
       (SELECT COUNT(*) FROM Appointments x   WHERE x.PatientId = p.PatientId) AS Appointments,
       (SELECT COUNT(*) FROM Prescriptions x  WHERE x.PatientId = p.PatientId) AS Prescriptions,
       (SELECT COUNT(*) FROM MedicineOrders x WHERE x.PatientId = p.PatientId) AS Orders,
       (SELECT COUNT(*) FROM SymptomChecks x  WHERE x.PatientId = p.PatientId) AS SymptomChecks
FROM Patients p ORDER BY p.PatientId;

-- 11.3 أرقام لوحة الأدمن
SELECT (SELECT COUNT(*) FROM Patients) AS Patients,
       (SELECT COUNT(*) FROM Doctors WHERE VerificationStatus = 'Verified') AS VerifiedDoctors,
       (SELECT COUNT(*) FROM Appointments WHERE Status = 'Scheduled') AS UpcomingAppointments,
       (SELECT COUNT(*) FROM AIResults) AS AIResults,
       (SELECT COUNT(*) FROM DoctorReviews WHERE ReviewStatus = 'Pending') AS PendingReviews,
       (SELECT COUNT(*) FROM MedicineOrders WHERE Status = 'Pending') AS PendingOrders;

-- 11.4 ترتيب الدكاترة حسب عدد الحجوزات (Window Function)
SELECT d.FullName, COUNT(a.AppointmentId) AS Appointments,
       DENSE_RANK() OVER (ORDER BY COUNT(a.AppointmentId) DESC) AS DoctorRank
FROM Doctors d LEFT JOIN Appointments a ON a.DoctorId = d.DoctorId
GROUP BY d.DoctorId, d.FullName ORDER BY DoctorRank, d.FullName;

-- 11.5 مرضى دكتور معين وأمراضهم
DECLARE @MyDoctorId INT = 1;
SELECT DISTINCT p.PatientId, p.FullName, r.PredictedDisease, rv.ReviewStatus
FROM DoctorReviews rv
JOIN AIResults r ON r.ImageId = rv.ImageId AND r.ResultNo = rv.ResultNo
JOIN EyeImages i ON i.ImageId = r.ImageId
JOIN Patients  p ON p.PatientId = i.PatientId
WHERE rv.DoctorId = @MyDoctorId ORDER BY p.FullName;
GO

/* =============== 12) التأكد إن الداتا سليمة =============== */

-- 12.1 كل الفحوصات دي لازم النتيجة تبقى 0
SELECT N'إجمالي الطلب مش مساوي مجموع الأصناف' AS CheckName, COUNT(*) AS Problems
FROM (SELECT o.OrderId FROM MedicineOrders o JOIN OrderItems i ON i.OrderId = o.OrderId
      GROUP BY o.OrderId, o.TotalPrice HAVING o.TotalPrice <> SUM(i.Quantity * i.UnitPrice)) x
UNION ALL
SELECT N'دوا مطلوب من صيدلية مش بتبيعه', COUNT(*)
FROM MedicineOrders o JOIN OrderItems i ON i.OrderId = o.OrderId
LEFT JOIN PharmacyMedicines pm ON pm.PharmacyId = o.PharmacyId AND pm.MedicineId = i.MedicineId
WHERE pm.PharmacyId IS NULL
UNION ALL
SELECT N'طلب بروشتة مريض تاني', COUNT(*)
FROM MedicineOrders o JOIN Prescriptions pr ON pr.PrescriptionId = o.PrescriptionId WHERE pr.PatientId <> o.PatientId
UNION ALL
SELECT N'حجز على ميعاد دكتور تاني', COUNT(*)
FROM Appointments a JOIN DoctorAvailabilities s ON s.SlotId = a.SlotId WHERE s.DoctorId <> a.DoctorId
UNION ALL
SELECT N'مستخدم من غير بروفايل يناسب دوره', COUNT(*)
FROM Users u
WHERE (u.Role = 'Patient'    AND NOT EXISTS (SELECT 1 FROM Patients x    WHERE x.UserId = u.UserId))
   OR (u.Role = 'Doctor'     AND NOT EXISTS (SELECT 1 FROM Doctors x     WHERE x.UserId = u.UserId))
   OR (u.Role = 'Pharmacist' AND NOT EXISTS (SELECT 1 FROM Pharmacists x WHERE x.UserId = u.UserId))
   OR (u.Role = 'Admin'      AND NOT EXISTS (SELECT 1 FROM Admins x      WHERE x.UserId = u.UserId));

-- 12.2 كل الجداول وعدد الصفوف
SELECT t.name AS TableName, SUM(p.rows) AS TotalRows
FROM sys.tables t JOIN sys.partitions p ON p.object_id = t.object_id AND p.index_id IN (0, 1)
WHERE t.name NOT IN ('__EFMigrationsHistory', 'sysdiagrams') GROUP BY t.name ORDER BY t.name;

-- 12.3 كل العلاقات بين الجداول (Foreign Keys)
SELECT OBJECT_NAME(fk.parent_object_id) AS FromTable, OBJECT_NAME(fk.referenced_object_id) AS ToTable, fk.name AS Relation
FROM sys.foreign_keys fk ORDER BY FromTable, ToTable;
GO
