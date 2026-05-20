IF DB_ID(N'PDMS_DB') IS NULL
BEGIN
    EXEC(N'CREATE DATABASE [PDMS_DB]');
END
GO

USE [PDMS_DB];
GO

SET XACT_ABORT ON;
GO

IF OBJECT_ID(N'dbo.Roles', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Roles
    (
        RoleID INT IDENTITY(1,1) CONSTRAINT PK_Roles PRIMARY KEY,
        RoleName NVARCHAR(30) NOT NULL CONSTRAINT UQ_Roles_RoleName UNIQUE,
        Description NVARCHAR(200) NULL
    );
END
GO

IF OBJECT_ID(N'dbo.Users', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Users
    (
        UserID INT IDENTITY(1,1) CONSTRAINT PK_Users PRIMARY KEY,
        RoleID INT NOT NULL,
        Name NVARCHAR(100) NOT NULL,
        Email NVARCHAR(120) NOT NULL CONSTRAINT UQ_Users_Email UNIQUE,
        [Password] NVARCHAR(60) NOT NULL,
        Phone NVARCHAR(30) NULL,
        IsActive BIT NOT NULL CONSTRAINT DF_Users_IsActive DEFAULT(1),
        CreatedAt DATETIME2 NOT NULL CONSTRAINT DF_Users_CreatedAt DEFAULT(SYSDATETIME()),
        CONSTRAINT FK_Users_Roles FOREIGN KEY (RoleID) REFERENCES dbo.Roles(RoleID)
    );
END
GO

IF OBJECT_ID(N'dbo.Departments', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Departments
    (
        DepartmentID INT IDENTITY(1,1) CONSTRAINT PK_Departments PRIMARY KEY,
        DepartmentName NVARCHAR(100) NOT NULL CONSTRAINT UQ_Departments_DepartmentName UNIQUE,
        Description NVARCHAR(250) NULL
    );
END
GO

IF OBJECT_ID(N'dbo.Admins', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Admins
    (
        AdminID INT IDENTITY(1,1) CONSTRAINT PK_Admins PRIMARY KEY,
        UserID INT NOT NULL CONSTRAINT UQ_Admins_UserID UNIQUE,
        Name NVARCHAR(100) NOT NULL,
        Phone NVARCHAR(30) NULL,
        CONSTRAINT FK_Admins_Users FOREIGN KEY (UserID) REFERENCES dbo.Users(UserID)
    );
END
GO

IF OBJECT_ID(N'dbo.Doctors', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Doctors
    (
        DoctorID INT IDENTITY(1,1) CONSTRAINT PK_Doctors PRIMARY KEY,
        UserID INT NOT NULL CONSTRAINT UQ_Doctors_UserID UNIQUE,
        DepartmentID INT NOT NULL,
        Specialization NVARCHAR(100) NOT NULL,
        Qualification NVARCHAR(100) NULL,
        Phone NVARCHAR(30) NULL,
        CONSTRAINT FK_Doctors_Users FOREIGN KEY (UserID) REFERENCES dbo.Users(UserID),
        CONSTRAINT FK_Doctors_Departments FOREIGN KEY (DepartmentID) REFERENCES dbo.Departments(DepartmentID)
    );
END
GO

IF OBJECT_ID(N'dbo.Patients', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Patients
    (
        PatientID INT IDENTITY(1,1) CONSTRAINT PK_Patients PRIMARY KEY,
        UserID INT NOT NULL CONSTRAINT UQ_Patients_UserID UNIQUE,
        Gender NVARCHAR(20) NULL,
        DOB DATE NULL,
        Address NVARCHAR(250) NULL,
        BloodGroup NVARCHAR(10) NULL,
        CONSTRAINT FK_Patients_Users FOREIGN KEY (UserID) REFERENCES dbo.Users(UserID)
    );
END
GO

IF OBJECT_ID(N'dbo.PatientPhones', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.PatientPhones
    (
        PhoneID INT IDENTITY(1,1) CONSTRAINT PK_PatientPhones PRIMARY KEY,
        PatientID INT NOT NULL,
        PhoneNo NVARCHAR(30) NOT NULL,
        CONSTRAINT FK_PatientPhones_Patients FOREIGN KEY (PatientID) REFERENCES dbo.Patients(PatientID)
    );
END
GO

IF OBJECT_ID(N'dbo.TestCategories', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.TestCategories
    (
        CategoryID INT IDENTITY(1,1) CONSTRAINT PK_TestCategories PRIMARY KEY,
        CategoryName NVARCHAR(100) NOT NULL CONSTRAINT UQ_TestCategories_CategoryName UNIQUE,
        Description NVARCHAR(250) NULL
    );
END
GO

IF OBJECT_ID(N'dbo.Tests', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Tests
    (
        TestID INT IDENTITY(1,1) CONSTRAINT PK_Tests PRIMARY KEY,
        CategoryID INT NOT NULL,
        TestName NVARCHAR(100) NOT NULL CONSTRAINT UQ_Tests_TestName UNIQUE,
        Description NVARCHAR(250) NULL,
        Price DECIMAL(10,2) NOT NULL,
        CONSTRAINT FK_Tests_TestCategories FOREIGN KEY (CategoryID) REFERENCES dbo.TestCategories(CategoryID),
        CONSTRAINT CK_Tests_Price CHECK (Price >= 0)
    );
END
GO

IF OBJECT_ID(N'dbo.Appointments', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Appointments
    (
        AppointmentID INT IDENTITY(1,1) CONSTRAINT PK_Appointments PRIMARY KEY,
        PatientID INT NOT NULL,
        DoctorID INT NOT NULL,
        AppointmentDate DATE NOT NULL,
        AppointmentTime TIME(0) NOT NULL,
        Status NVARCHAR(20) NOT NULL CONSTRAINT DF_Appointments_Status DEFAULT(N'Pending'),
        Notes NVARCHAR(250) NULL,
        CONSTRAINT FK_Appointments_Patients FOREIGN KEY (PatientID) REFERENCES dbo.Patients(PatientID),
        CONSTRAINT FK_Appointments_Doctors FOREIGN KEY (DoctorID) REFERENCES dbo.Doctors(DoctorID),
        CONSTRAINT CK_Appointments_Status CHECK (Status IN (N'Pending', N'Approved', N'Completed', N'Cancelled', N'Rejected'))
    );
END
GO

IF OBJECT_ID(N'dbo.Reports', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Reports
    (
        ReportID INT IDENTITY(1,1) CONSTRAINT PK_Reports PRIMARY KEY,
        AppointmentID INT NOT NULL CONSTRAINT UQ_Reports_AppointmentID UNIQUE,
        ReportDate DATE NOT NULL CONSTRAINT DF_Reports_ReportDate DEFAULT(CONVERT(DATE, GETDATE())),
        Diagnosis NVARCHAR(250) NOT NULL,
        Comments NVARCHAR(500) NULL,
        ReportStatus NVARCHAR(20) NOT NULL CONSTRAINT DF_Reports_Status DEFAULT(N'Draft'),
        CONSTRAINT FK_Reports_Appointments FOREIGN KEY (AppointmentID) REFERENCES dbo.Appointments(AppointmentID),
        CONSTRAINT CK_Reports_Status CHECK (ReportStatus IN (N'Draft', N'Submitted', N'Approved', N'Rejected'))
    );
END
GO

IF OBJECT_ID(N'dbo.ReportDetails', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.ReportDetails
    (
        ReportDetailID INT IDENTITY(1,1) CONSTRAINT PK_ReportDetails PRIMARY KEY,
        ReportID INT NOT NULL,
        TestID INT NOT NULL,
        ResultValue NVARCHAR(100) NOT NULL,
        NormalRange NVARCHAR(100) NULL,
        Unit NVARCHAR(30) NULL,
        CONSTRAINT FK_ReportDetails_Reports FOREIGN KEY (ReportID) REFERENCES dbo.Reports(ReportID),
        CONSTRAINT FK_ReportDetails_Tests FOREIGN KEY (TestID) REFERENCES dbo.Tests(TestID),
        CONSTRAINT UQ_ReportDetails_Report_Test UNIQUE (ReportID, TestID)
    );
END
GO

IF OBJECT_ID(N'dbo.Payments', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Payments
    (
        PaymentID INT IDENTITY(1,1) CONSTRAINT PK_Payments PRIMARY KEY,
        PatientID INT NOT NULL,
        AppointmentID INT NOT NULL,
        Amount DECIMAL(10,2) NOT NULL,
        PaymentMethod NVARCHAR(40) NOT NULL,
        PaymentStatus NVARCHAR(20) NOT NULL CONSTRAINT DF_Payments_Status DEFAULT(N'Pending'),
        PaymentDate DATE NOT NULL CONSTRAINT DF_Payments_Date DEFAULT(CONVERT(DATE, GETDATE())),
        CONSTRAINT FK_Payments_Patients FOREIGN KEY (PatientID) REFERENCES dbo.Patients(PatientID),
        CONSTRAINT FK_Payments_Appointments FOREIGN KEY (AppointmentID) REFERENCES dbo.Appointments(AppointmentID),
        CONSTRAINT CK_Payments_Amount CHECK (Amount > 0),
        CONSTRAINT CK_Payments_Status CHECK (PaymentStatus IN (N'Pending', N'Paid', N'Failed', N'Refunded'))
    );
END
GO

IF NOT EXISTS (SELECT 1 FROM dbo.Roles WHERE RoleName = N'Admin')
    INSERT INTO dbo.Roles(RoleName, Description) VALUES (N'Admin', N'Manages the full pathology department system.');
IF NOT EXISTS (SELECT 1 FROM dbo.Roles WHERE RoleName = N'Doctor')
    INSERT INTO dbo.Roles(RoleName, Description) VALUES (N'Doctor', N'Creates diagnosis, report and test result information.');
IF NOT EXISTS (SELECT 1 FROM dbo.Roles WHERE RoleName = N'Patient')
    INSERT INTO dbo.Roles(RoleName, Description) VALUES (N'Patient', N'Books appointments, views reports and pays bills.');
GO

IF NOT EXISTS (SELECT 1 FROM dbo.Departments WHERE DepartmentName = N'Haematology')
    INSERT INTO dbo.Departments(DepartmentName, Description) VALUES (N'Haematology', N'Blood cell count, ESR and related tests.');
IF NOT EXISTS (SELECT 1 FROM dbo.Departments WHERE DepartmentName = N'Biochemistry')
    INSERT INTO dbo.Departments(DepartmentName, Description) VALUES (N'Biochemistry', N'Sugar, liver, kidney and enzyme tests.');
IF NOT EXISTS (SELECT 1 FROM dbo.Departments WHERE DepartmentName = N'Microbiology')
    INSERT INTO dbo.Departments(DepartmentName, Description) VALUES (N'Microbiology', N'Culture, sensitivity and infection studies.');
GO

IF NOT EXISTS (SELECT 1 FROM dbo.TestCategories WHERE CategoryName = N'Blood')
    INSERT INTO dbo.TestCategories(CategoryName, Description) VALUES (N'Blood', N'Common blood investigations.');
IF NOT EXISTS (SELECT 1 FROM dbo.TestCategories WHERE CategoryName = N'Biochemistry')
    INSERT INTO dbo.TestCategories(CategoryName, Description) VALUES (N'Biochemistry', N'Chemical pathology investigations.');
IF NOT EXISTS (SELECT 1 FROM dbo.TestCategories WHERE CategoryName = N'Immunology')
    INSERT INTO dbo.TestCategories(CategoryName, Description) VALUES (N'Immunology', N'Antigen, antibody and hormone tests.');
IF NOT EXISTS (SELECT 1 FROM dbo.TestCategories WHERE CategoryName = N'Radiography')
    INSERT INTO dbo.TestCategories(CategoryName, Description) VALUES (N'Radiography', N'X-ray and imaging-based investigations.');
GO

DECLARE @BloodCategoryID INT = (SELECT CategoryID FROM dbo.TestCategories WHERE CategoryName = N'Blood');
DECLARE @BioCategoryID INT = (SELECT CategoryID FROM dbo.TestCategories WHERE CategoryName = N'Biochemistry');
DECLARE @ImmCategoryID INT = (SELECT CategoryID FROM dbo.TestCategories WHERE CategoryName = N'Immunology');
DECLARE @RadioCategoryID INT = (SELECT CategoryID FROM dbo.TestCategories WHERE CategoryName = N'Radiography');

IF NOT EXISTS (SELECT 1 FROM dbo.Tests WHERE TestName = N'CBC')
    INSERT INTO dbo.Tests(CategoryID, TestName, Description, Price) VALUES (@BloodCategoryID, N'CBC', N'Complete blood count', 450.00);
IF NOT EXISTS (SELECT 1 FROM dbo.Tests WHERE TestName = N'Fasting Blood Sugar')
    INSERT INTO dbo.Tests(CategoryID, TestName, Description, Price) VALUES (@BioCategoryID, N'Fasting Blood Sugar', N'Glucose level after fasting', 300.00);
IF NOT EXISTS (SELECT 1 FROM dbo.Tests WHERE TestName = N'Lipid Profile')
    INSERT INTO dbo.Tests(CategoryID, TestName, Description, Price) VALUES (@BioCategoryID, N'Lipid Profile', N'Cholesterol and triglyceride panel', 1200.00);
IF NOT EXISTS (SELECT 1 FROM dbo.Tests WHERE TestName = N'TSH')
    INSERT INTO dbo.Tests(CategoryID, TestName, Description, Price) VALUES (@ImmCategoryID, N'TSH', N'Thyroid stimulating hormone', 900.00);
IF NOT EXISTS (SELECT 1 FROM dbo.Tests WHERE TestName = N'Chest X-Ray')
    INSERT INTO dbo.Tests(CategoryID, TestName, Description, Price) VALUES (@RadioCategoryID, N'Chest X-Ray', N'Basic chest imaging', 700.00);
GO

DECLARE @AdminRoleID INT = (SELECT RoleID FROM dbo.Roles WHERE RoleName = N'Admin');
DECLARE @DoctorRoleID INT = (SELECT RoleID FROM dbo.Roles WHERE RoleName = N'Doctor');
DECLARE @PatientRoleID INT = (SELECT RoleID FROM dbo.Roles WHERE RoleName = N'Patient');
DECLARE @HaematologyID INT = (SELECT DepartmentID FROM dbo.Departments WHERE DepartmentName = N'Haematology');
DECLARE @BiochemistryID INT = (SELECT DepartmentID FROM dbo.Departments WHERE DepartmentName = N'Biochemistry');
DECLARE @AdminUserID INT;
DECLARE @DoctorUserID INT;
DECLARE @PatientUserID INT;
DECLARE @NishatUserID INT;
DECLARE @DoctorID INT;
DECLARE @PatientID INT;
DECLARE @NishatPatientID INT;
DECLARE @AppointmentID INT;
DECLARE @ReportID INT;

IF NOT EXISTS (SELECT 1 FROM dbo.Users WHERE Email = N'admin@pdms.local')
BEGIN
    INSERT INTO dbo.Users(RoleID, Name, Email, [Password], Phone)
    VALUES (@AdminRoleID, N'System Admin', N'admin@pdms.local', N'admin123', N'01700000001');
    SET @AdminUserID = SCOPE_IDENTITY();
    INSERT INTO dbo.Admins(UserID, Name, Phone) VALUES (@AdminUserID, N'System Admin', N'01700000001');
END

IF NOT EXISTS (SELECT 1 FROM dbo.Users WHERE Email = N'doctor@pdms.local')
BEGIN
    INSERT INTO dbo.Users(RoleID, Name, Email, [Password], Phone)
    VALUES (@DoctorRoleID, N'Dr. Ayesha Rahman', N'doctor@pdms.local', N'doctor123', N'01700000002');
    SET @DoctorUserID = SCOPE_IDENTITY();
    INSERT INTO dbo.Doctors(UserID, DepartmentID, Specialization, Qualification, Phone)
    VALUES (@DoctorUserID, @HaematologyID, N'Clinical Pathology', N'MBBS, FCPS', N'01700000002');
END

IF NOT EXISTS (SELECT 1 FROM dbo.Users WHERE Email = N'dr.karim@pdms.local')
BEGIN
    INSERT INTO dbo.Users(RoleID, Name, Email, [Password], Phone)
    VALUES (@DoctorRoleID, N'Dr. Hasan Karim', N'dr.karim@pdms.local', N'doctor123', N'01700000004');
    SET @DoctorUserID = SCOPE_IDENTITY();
    INSERT INTO dbo.Doctors(UserID, DepartmentID, Specialization, Qualification, Phone)
    VALUES (@DoctorUserID, @BiochemistryID, N'Biochemistry', N'MBBS, MD', N'01700000004');
END

SET @AdminUserID = (SELECT UserID FROM dbo.Users WHERE Email = N'admin@pdms.local');
IF @AdminUserID IS NOT NULL
BEGIN
    UPDATE dbo.Users
    SET Name = N'System Admin',
        Phone = N'01700000001'
    WHERE UserID = @AdminUserID;

    IF NOT EXISTS (SELECT 1 FROM dbo.Admins WHERE UserID = @AdminUserID)
        INSERT INTO dbo.Admins(UserID, Name, Phone) VALUES (@AdminUserID, N'System Admin', N'01700000001');
    ELSE
        UPDATE dbo.Admins
        SET Name = N'System Admin',
            Phone = N'01700000001'
        WHERE UserID = @AdminUserID;
END

SET @DoctorUserID = (SELECT UserID FROM dbo.Users WHERE Email = N'doctor@pdms.local');
IF @DoctorUserID IS NOT NULL
BEGIN
    UPDATE dbo.Users
    SET Name = N'Dr. Ayesha Rahman',
        Phone = N'01700000002'
    WHERE UserID = @DoctorUserID;

    IF NOT EXISTS (SELECT 1 FROM dbo.Doctors WHERE UserID = @DoctorUserID)
        INSERT INTO dbo.Doctors(UserID, DepartmentID, Specialization, Qualification, Phone)
        VALUES (@DoctorUserID, @HaematologyID, N'Clinical Pathology', N'MBBS, FCPS', N'01700000002');
    ELSE
        UPDATE dbo.Doctors
        SET DepartmentID = @HaematologyID,
            Specialization = N'Clinical Pathology',
            Qualification = N'MBBS, FCPS',
            Phone = N'01700000002'
        WHERE UserID = @DoctorUserID;
END

SET @DoctorUserID = (SELECT UserID FROM dbo.Users WHERE Email = N'dr.karim@pdms.local');
IF @DoctorUserID IS NOT NULL
BEGIN
    UPDATE dbo.Users
    SET Name = N'Dr. Hasan Karim',
        Phone = N'01700000004'
    WHERE UserID = @DoctorUserID;

    IF NOT EXISTS (SELECT 1 FROM dbo.Doctors WHERE UserID = @DoctorUserID)
        INSERT INTO dbo.Doctors(UserID, DepartmentID, Specialization, Qualification, Phone)
        VALUES (@DoctorUserID, @BiochemistryID, N'Biochemistry', N'MBBS, MD', N'01700000004');
    ELSE
        UPDATE dbo.Doctors
        SET DepartmentID = @BiochemistryID,
            Specialization = N'Biochemistry',
            Qualification = N'MBBS, MD',
            Phone = N'01700000004'
        WHERE UserID = @DoctorUserID;
END

SET @PatientUserID = (SELECT UserID FROM dbo.Users WHERE Email = N'patient@pdms.local');
IF @PatientUserID IS NOT NULL
BEGIN
    UPDATE dbo.Users
    SET Name = N'Nusrat Jahan',
        Phone = N'01700000003'
    WHERE UserID = @PatientUserID;

    IF NOT EXISTS (SELECT 1 FROM dbo.Patients WHERE UserID = @PatientUserID)
    BEGIN
        INSERT INTO dbo.Patients(UserID, Gender, DOB, Address, BloodGroup)
        VALUES (@PatientUserID, N'Female', '2001-04-15', N'Dhanmondi, Dhaka', N'B+');
        SET @PatientID = SCOPE_IDENTITY();
    END
    ELSE
    BEGIN
        UPDATE dbo.Patients
        SET Gender = N'Female',
            DOB = '2001-04-15',
            Address = N'Dhanmondi, Dhaka',
            BloodGroup = N'B+'
        WHERE UserID = @PatientUserID;

        SET @PatientID = (SELECT PatientID FROM dbo.Patients WHERE UserID = @PatientUserID);
    END

    IF @PatientID IS NOT NULL
       AND NOT EXISTS (SELECT 1 FROM dbo.PatientPhones WHERE PatientID = @PatientID AND PhoneNo = N'01700000003')
        INSERT INTO dbo.PatientPhones(PatientID, PhoneNo) VALUES (@PatientID, N'01700000003');
END

SET @NishatUserID = (SELECT UserID FROM dbo.Users WHERE Email = N'nishat@pdms.local');
SET @NishatPatientID = (SELECT PatientID FROM dbo.Patients WHERE UserID = @NishatUserID);
IF @NishatPatientID IS NOT NULL
    DELETE FROM dbo.PatientPhones WHERE PatientID = @NishatPatientID;
IF @NishatPatientID IS NOT NULL
    DELETE FROM dbo.Patients WHERE PatientID = @NishatPatientID;
IF @NishatUserID IS NOT NULL
    DELETE FROM dbo.Users WHERE UserID = @NishatUserID;

SET @DoctorID = (SELECT TOP 1 DoctorID FROM dbo.Doctors ORDER BY DoctorID);
SET @PatientID = (SELECT TOP 1 PatientID FROM dbo.Patients ORDER BY PatientID);

IF @DoctorID IS NOT NULL AND @PatientID IS NOT NULL
    AND NOT EXISTS (SELECT 1 FROM dbo.Appointments WHERE PatientID = @PatientID AND DoctorID = @DoctorID)
BEGIN
    INSERT INTO dbo.Appointments(PatientID, DoctorID, AppointmentDate, AppointmentTime, Status, Notes)
    VALUES (@PatientID, @DoctorID, CONVERT(DATE, DATEADD(DAY, 1, GETDATE())), '10:30', N'Approved', N'Fever and weakness; CBC requested.');
    SET @AppointmentID = SCOPE_IDENTITY();

    INSERT INTO dbo.Reports(AppointmentID, Diagnosis, Comments, ReportStatus)
    VALUES (@AppointmentID, N'Probable viral fever', N'CBC suggests mild infection. Drink water and follow up if fever continues.', N'Submitted');
    SET @ReportID = SCOPE_IDENTITY();

    INSERT INTO dbo.ReportDetails(ReportID, TestID, ResultValue, NormalRange, Unit)
    SELECT @ReportID, TestID, N'12.4', N'11.5 - 15.5', N'g/dL'
    FROM dbo.Tests
    WHERE TestName = N'CBC';

    INSERT INTO dbo.Payments(PatientID, AppointmentID, Amount, PaymentMethod, PaymentStatus)
    VALUES (@PatientID, @AppointmentID, 450.00, N'Cash', N'Paid');
END
GO
