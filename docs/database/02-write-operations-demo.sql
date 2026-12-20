/* =====================================================================
   EyeCare - تجربة الإضافة والتعديل والحذف (INSERT / UPDATE / DELETE)
   ---------------------------------------------------------------------
   كل تجربة جوه Transaction وبتنتهي بـ ROLLBACK، يعني بترجع كل حاجة
   زي ما كانت. الداتا مش هتتغير مهما شغلت الملف.
   شغّل كل جزء لوحده (من BEGIN TRAN لحد ROLLBACK) عشان تشوف النتيجة.
   ===================================================================== */
USE EyeCareDb;
SET NOCOUNT ON;
SET XACT_ABORT OFF;
SET QUOTED_IDENTIFIER ON; -- لازم عشان الـ Unique Index اللي عليه شرط
GO

-- 1) تسجيل مريض جديد: صف في Users وصف في Patients مربوطين ببعض
BEGIN TRAN;
    INSERT INTO Users (Email, PasswordHash, Role, Phone, IsActive, IsEmailVerified, CreatedAt)
    VALUES ('demo.new.patient@eyecare.test', 'not-a-real-hash', 'Patient', '01000000999', 1, 0, SYSUTCDATETIME());
    DECLARE @NewUserId INT = SCOPE_IDENTITY();
    INSERT INTO Patients (UserId, FullName, Gender, BirthDate, Address)
    VALUES (@NewUserId, N'مريض تجريبي', 'Male', '2000-01-01', N'القاهرة');
    SELECT N'1) مريض جديد' AS Demo, u.Email, p.FullName
    FROM Users u JOIN Patients p ON p.UserId = u.UserId WHERE u.UserId = @NewUserId;
ROLLBACK;
GO

-- 2) حجز ميعاد: يتضاف الحجز، والميعاد يبقى محجوز
BEGIN TRAN;
    DECLARE @SlotId INT, @DoctorId INT;
    SELECT TOP 1 @SlotId = s.SlotId, @DoctorId = s.DoctorId
    FROM DoctorAvailabilities s
    WHERE s.IsBooked = 0 AND NOT EXISTS (SELECT 1 FROM Appointments a WHERE a.SlotId = s.SlotId)
    ORDER BY s.SlotId;
    INSERT INTO Appointments (PatientId, DoctorId, SlotId, Type, Status, Notes)
    VALUES (1, @DoctorId, @SlotId, 'InPerson', 'Scheduled', N'حجز تجريبي');
    UPDATE DoctorAvailabilities SET IsBooked = 1 WHERE SlotId = @SlotId;
    SELECT N'2) حجز جديد' AS Demo, a.AppointmentId, a.SlotId, a.Status, s.IsBooked
    FROM Appointments a JOIN DoctorAvailabilities s ON s.SlotId = a.SlotId WHERE a.SlotId = @SlotId;
ROLLBACK;
GO

-- 3) الداتابيز بترفض حجز نفس الميعاد مرتين (Unique Index على SlotId للحجوزات اللي مش ملغية)
BEGIN TRAN;
BEGIN TRY
    INSERT INTO Appointments (PatientId, DoctorId, SlotId, Type, Status) VALUES (2, 1, 1, 'InPerson', 'Scheduled');
    SELECT N'3) المفروض ده ما يحصلش' AS Demo;
END TRY
BEGIN CATCH
    SELECT N'3) اترفض: الميعاد محجوز' AS Demo, ERROR_NUMBER() AS ErrorNumber, ERROR_MESSAGE() AS ErrorMessage;
END CATCH;
IF @@TRANCOUNT > 0 ROLLBACK;
GO

-- 4) إلغاء حجز: الحالة تتغير، والميعاد يرجع فاضي، ومريض تاني يقدر يحجزه
BEGIN TRAN;
    UPDATE Appointments SET Status = 'Cancelled' WHERE AppointmentId = 1;
    UPDATE DoctorAvailabilities SET IsBooked = 0 WHERE SlotId = (SELECT SlotId FROM Appointments WHERE AppointmentId = 1);
    SELECT N'4) إلغاء حجز' AS Demo, a.Status, s.IsBooked
    FROM Appointments a JOIN DoctorAvailabilities s ON s.SlotId = a.SlotId WHERE a.AppointmentId = 1;
    INSERT INTO Appointments (PatientId, DoctorId, SlotId, Type, Status)
    SELECT 2, DoctorId, SlotId, 'InPerson', 'Scheduled' FROM Appointments WHERE AppointmentId = 1;
    SELECT N'4) نفس الميعاد بعد ما اتحجز تاني' AS Demo, a.AppointmentId, a.PatientId, a.Status
    FROM Appointments a WHERE a.SlotId = (SELECT SlotId FROM Appointments WHERE AppointmentId = 1);
ROLLBACK;
GO

-- 5) صورة جديدة ونتيجة الـ AI بتاعتها
BEGIN TRAN;
    INSERT INTO EyeImages (PatientId, FilePath, MimeType, FileSize, ImageType, EyeSide, QualityStatus, UploadDate)
    VALUES (1, '/uploads/eye-images/demo.jpg', 'image/jpeg', 250000, 'Fundus', 'Left', 'Good', SYSUTCDATETIME());
    DECLARE @ImageId INT = SCOPE_IDENTITY();
    INSERT INTO AIResults (ImageId, ResultNo, PredictedDisease, ConfidenceScore, IsUncertain, ModelVersion, AnalyzedAt)
    VALUES (@ImageId, 1, 'Cataract', 0.65, 1, 'demo', SYSUTCDATETIME());
    SELECT N'5) صورة ونتيجة' AS Demo, i.ImageId, r.PredictedDisease, r.ConfidenceScore, r.IsUncertain
    FROM EyeImages i JOIN AIResults r ON r.ImageId = i.ImageId WHERE i.ImageId = @ImageId;
ROLLBACK;
GO

-- 6) الدكتور يأكد حالة كانت مستنية
BEGIN TRAN;
    UPDATE DoctorReviews
    SET ReviewStatus = 'Confirmed', Notes = N'ملاحظات تجريبية', ReviewDate = SYSUTCDATETIME()
    WHERE ReviewStatus = 'Pending';
    SELECT N'6) مراجعات اتأكدت' AS Demo, @@ROWCOUNT AS UpdatedReviews;
ROLLBACK;
GO

-- 7) روشتة جديدة بدواين
BEGIN TRAN;
    INSERT INTO Prescriptions (PatientId, DoctorId, IssueDate, Instructions)
    VALUES (1, 1, CAST(SYSUTCDATETIME() AS DATE), N'روشتة تجريبية');
    DECLARE @PrescriptionId INT = SCOPE_IDENTITY();
    INSERT INTO PrescriptionItems (PrescriptionId, ItemNo, MedicineName, Dosage, Frequency, Duration)
    VALUES (@PrescriptionId, 1, 'Artificial Tears', '1 drop', '3 times daily', '2 weeks'),
           (@PrescriptionId, 2, 'Olopatadine', '1 drop', 'Twice daily', '1 week');
    SELECT N'7) روشتة جديدة' AS Demo, ItemNo, MedicineName, Dosage, Frequency
    FROM PrescriptionItems WHERE PrescriptionId = @PrescriptionId;
ROLLBACK;
GO

-- 8) طلب دوا: السعر بيتاخد من الصيدلية، والمخزون بينقص
BEGIN TRAN;
    DECLARE @Pharmacy INT = 1, @Med INT = 1, @Qty INT = 2, @Price DECIMAL(10,2);
    SELECT @Price = Price FROM PharmacyMedicines WHERE PharmacyId = @Pharmacy AND MedicineId = @Med;
    UPDATE PharmacyMedicines SET StockQuantity = StockQuantity - @Qty
    WHERE PharmacyId = @Pharmacy AND MedicineId = @Med AND StockQuantity >= @Qty;
    IF @@ROWCOUNT = 1
    BEGIN
        INSERT INTO MedicineOrders (PatientId, PharmacyId, OrderDate, Status, DeliveryOption, TotalPrice)
        VALUES (1, @Pharmacy, SYSUTCDATETIME(), 'Pending', 'Delivery', @Price * @Qty);
        DECLARE @OrderId INT = SCOPE_IDENTITY();
        INSERT INTO OrderItems (OrderId, MedicineId, Quantity, UnitPrice) VALUES (@OrderId, @Med, @Qty, @Price);
        SELECT N'8) طلب جديد' AS Demo, o.OrderId, o.TotalPrice, pm.StockQuantity AS StockAfter
        FROM MedicineOrders o JOIN PharmacyMedicines pm ON pm.PharmacyId = o.PharmacyId AND pm.MedicineId = @Med
        WHERE o.OrderId = @OrderId;
    END
    ELSE SELECT N'8) الكمية مش كفاية' AS Demo;
ROLLBACK;
GO

-- 9) طلب كمية أكبر من المخزون: مش بيتنفذ
BEGIN TRAN;
    UPDATE PharmacyMedicines SET StockQuantity = StockQuantity - 100000
    WHERE PharmacyId = 1 AND MedicineId = 1 AND StockQuantity >= 100000;
    SELECT N'9) كمية أكبر من المخزون' AS Demo,
           CASE WHEN @@ROWCOUNT = 0 THEN N'اترفض' ELSE N'المفروض ده ما يحصلش' END AS Result;
ROLLBACK;
GO

-- 10) الأدمن يوثق صيدلية، ويتسجل في سجل النشاط
BEGIN TRAN;
    UPDATE Pharmacies SET VerificationStatus = 'Verified' WHERE VerificationStatus = 'Pending';
    INSERT INTO ActivityLogs (UserId, Action, CreatedAt)
    SELECT TOP 1 UserId, N'Admin verified a pharmacy (demo)', SYSUTCDATETIME() FROM Admins;
    SELECT N'10) توثيق صيدلية' AS Demo, Name, VerificationStatus FROM Pharmacies;
ROLLBACK;
GO

-- 11) إشعار جديد، وبعدين المستخدم يقراه
BEGIN TRAN;
    INSERT INTO Notifications (UserId, Title, Message, IsRead, CreatedAt)
    VALUES (11, N'إشعار تجريبي', N'ميعادك بكرة', 0, SYSUTCDATETIME());
    DECLARE @NotificationId INT = SCOPE_IDENTITY();
    UPDATE Notifications SET IsRead = 1 WHERE NotificationId = @NotificationId;
    SELECT N'11) إشعار اتقرا' AS Demo, Title, IsRead FROM Notifications WHERE NotificationId = @NotificationId;
ROLLBACK;
GO

-- 12) الداتابيز بترفض قيمة غلط (Check Constraint): دور مش موجود
BEGIN TRAN;
BEGIN TRY
    UPDATE Users SET Role = 'Manager' WHERE UserId = 11;
    SELECT N'12) المفروض ده ما يحصلش' AS Demo;
END TRY
BEGIN CATCH
    SELECT N'12) اترفض: الدور غلط' AS Demo, ERROR_NUMBER() AS ErrorNumber, ERROR_MESSAGE() AS ErrorMessage;
END CATCH;
IF @@TRANCOUNT > 0 ROLLBACK;
GO

-- 13) الداتابيز بترفض حذف دكتور عليه حجوزات (Foreign Key)
BEGIN TRAN;
BEGIN TRY
    DELETE FROM Doctors WHERE DoctorId = 1;
    SELECT N'13) المفروض ده ما يحصلش' AS Demo;
END TRY
BEGIN CATCH
    SELECT N'13) اترفض: الدكتور مربوط ببيانات تانية' AS Demo, ERROR_NUMBER() AS ErrorNumber;
END CATCH;
IF @@TRANCOUNT > 0 ROLLBACK;
GO
