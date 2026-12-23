CREATE DATABASE HospitalDB;
GO
USE HospitalDB;
GO

-- 1. İstifadəçilər (Giriş üçün)
CREATE TABLE Users (
    UserId INT PRIMARY KEY IDENTITY(1,1),
    Username NVARCHAR(50) NOT NULL UNIQUE,
    Password NVARCHAR(100) NOT NULL,
    FullName NVARCHAR(100) NOT NULL,
    Role NVARCHAR(30) NOT NULL
);

-- 2. Şöbələr
CREATE TABLE Departments (
    DepartmentId INT PRIMARY KEY IDENTITY(1,1),
    Name NVARCHAR(60) NOT NULL UNIQUE
);

-- 3. Həkimlər
CREATE TABLE Doctors (
    DoctorId INT PRIMARY KEY IDENTITY(1,1),
    FullName NVARCHAR(100) NOT NULL,
    Phone NVARCHAR(25) NULL,
    Fee DECIMAL(10,2) NOT NULL CHECK (Fee > 0),
    Experience INT NOT NULL DEFAULT 0 CHECK (Experience >= 0),
    DepartmentId INT NOT NULL FOREIGN KEY REFERENCES Departments(DepartmentId)
);

-- 4. Pasiyentlər
CREATE TABLE Patients (
    PatientId INT PRIMARY KEY IDENTITY(1,1),
    FinCode CHAR(7) NOT NULL UNIQUE CHECK (LEN(FinCode) = 7),
    FullName NVARCHAR(100) NOT NULL,
    Phone NVARCHAR(25) NOT NULL,
    BirthDate DATE NOT NULL,
    Gender NVARCHAR(10) NOT NULL CHECK (Gender IN (N'Kişi', N'Qadın')),
    Address NVARCHAR(150) NULL,
    CreatedAt DATETIME NOT NULL DEFAULT GETDATE()
);

-- 5. Qəbullar (Randevular)
CREATE TABLE Appointments (
    AppointmentId INT PRIMARY KEY IDENTITY(1,1),
    PatientId INT NOT NULL FOREIGN KEY REFERENCES Patients(PatientId),
    DoctorId INT NOT NULL FOREIGN KEY REFERENCES Doctors(DoctorId),
    AppointmentDate DATE NOT NULL,
    AppointmentTime NVARCHAR(5) NOT NULL,
    Fee DECIMAL(10,2) NOT NULL CHECK (Fee > 0),
    Status NVARCHAR(25) NOT NULL DEFAULT N'Gözləmədə'
        CHECK (Status IN (N'Gözləmədə', N'Tamamlandı', N'Ləğv edildi')),
    Notes NVARCHAR(250) NULL,
    CreatedAt DATETIME NOT NULL DEFAULT GETDATE()
);

-- Biznes qaydası: Eyni həkim, tarix və saatda yalnız 1 aktiv qəbul ola bilər
CREATE UNIQUE INDEX UX_Doctor_ActiveSlot
ON Appointments (DoctorId, AppointmentDate, AppointmentTime)
WHERE Status <> N'Ləğv edildi';
GO

-- ================= TEST MƏLUMATLARI =================

INSERT INTO Users (Username, Password, FullName, Role) VALUES
('admin', '1234', N'Baş Qeydiyyatçı', N'Admin'),
('qeydiyyat', '1234', N'Aynur Əliyeva', N'Qeydiyyatçı');

INSERT INTO Departments (Name) VALUES
(N'Kardiologiya'),
(N'Nevrologiya'),
(N'Pediatriya'),
(N'Terapiya'),
(N'Travmatologiya');

INSERT INTO Doctors (FullName, Phone, Fee, Experience, DepartmentId) VALUES
(N'Dr. Əli Məmmədov', '050-211-10-20', 60.00, 12, 1),
(N'Dr. Leyla Həsənova', '055-322-45-67', 55.00, 9, 1),
(N'Dr. Kamran Əliyev', '051-400-11-22', 50.00, 8, 2),
(N'Dr. Nərgiz Quliyeva', '070-515-30-40', 45.00, 6, 3),
(N'Dr. Rəşad Vəliyev', '050-610-77-88', 40.00, 10, 4),
(N'Dr. Tural Rəhimov', '055-700-99-00', 70.00, 14, 5);

INSERT INTO Patients (FinCode, FullName, Phone, BirthDate, Gender, Address) VALUES
('5A1B2C3', N'Elvin Qasımov', '050-333-11-22', '1992-05-14', N'Kişi', N'Bakı, Yasamal'),
('6X9Y8Z7', N'Səbinə Kərimova', '055-444-22-33', '1998-09-20', N'Qadın', N'Bakı, Nərimanov'),
('4K7M2N1', N'Orxan Babayev', '070-555-33-44', '1985-01-08', N'Kişi', N'Sumqayıt'),
('3P8R5T6', N'Günel Rzayeva', '051-666-44-55', '2001-11-30', N'Qadın', N'Bakı, Xətai'),
('7D2F4H9', N'Fərid İsmayılov', '050-777-55-66', '1979-03-25', N'Kişi', N'Bakı, Binəqədi');

INSERT INTO Appointments (PatientId, DoctorId, AppointmentDate, AppointmentTime, Fee, Status, Notes) VALUES
(1, 1, CAST(GETDATE() AS DATE), '09:30', 60.00, N'Tamamlandı', N'EKQ yoxlanışı aparıldı'),
(2, 4, CAST(GETDATE() AS DATE), '10:30', 45.00, N'Gözləmədə', N'İlkin müayinə'),
(3, 3, CAST(GETDATE() AS DATE), '12:00', 50.00, N'Gözləmədə', N'Baş ağrısı şikayəti'),
(4, 2, DATEADD(DAY, -1, CAST(GETDATE() AS DATE)), '14:00', 55.00, N'Tamamlandı', N'Kontrol müayinə'),
(5, 6, DATEADD(DAY, 1, CAST(GETDATE() AS DATE)), '11:00', 70.00, N'Gözləmədə', N'Rentgen nəticəsi ilə gələcək');
GO