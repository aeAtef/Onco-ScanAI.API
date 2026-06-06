CREATE DATABASE OncoScanAIDB;
GO

USE OncoScanAIDB;
GO

-- =========================================
-- Patients Table
-- =========================================
CREATE TABLE Patients
(
    PatientID INT PRIMARY KEY IDENTITY(1,1),

    FirstName NVARCHAR(50) NOT NULL,
    LastName NVARCHAR(50) NOT NULL,

    Email NVARCHAR(100) UNIQUE NOT NULL,

    PasswordHash NVARCHAR(255) NOT NULL,

    BirthDate DATE NULL,

    Gender NVARCHAR(10) NULL,

    AccountType NVARCHAR(20) DEFAULT 'Normal',
    -- Normal / Premium / Admin

    CreatedAt DATETIME DEFAULT GETDATE()
);

-- =========================================
-- Xray Images Table
-- =========================================
CREATE TABLE XrayImages
(
    ImageID INT PRIMARY KEY IDENTITY(1,1),

    PatientID INT NOT NULL,

    ImagePath NVARCHAR(255) NOT NULL,

    UploadDate DATETIME DEFAULT GETDATE(),

    FOREIGN KEY (PatientID)
    REFERENCES Patients(PatientID)
    ON DELETE CASCADE
);

-- =========================================
-- Detection Results Table
-- =========================================
CREATE TABLE DetectionResults (
    ResultID INT PRIMARY KEY IDENTITY(1,1),

    ImageID INT NOT NULL,

    HasCancer BIT NOT NULL,

    CancerType VARCHAR(50),

    Confidence FLOAT,

    AIResponse NVARCHAR(MAX), 
    -- هنا بنخزن الـ JSON كامل من الـ FastAPI

    DetectionDate DATETIME DEFAULT GETDATE(),

    FOREIGN KEY (ImageID)
    REFERENCES XrayImages(ImageID)
);

-- =========================================
-- Segmentation Results Table
-- =========================================
CREATE TABLE SegmentationResults
(
    SegmentationID INT PRIMARY KEY IDENTITY(1,1),

    ImageID INT NOT NULL,

    SegmentedImagePath NVARCHAR(255) NOT NULL,

    SegmentationDate DATETIME DEFAULT GETDATE(),

    FOREIGN KEY (ImageID)
    REFERENCES XrayImages(ImageID)
    ON DELETE CASCADE
);

-- =========================================
-- Reports Table
-- =========================================
CREATE TABLE Reports
(
    ReportID INT PRIMARY KEY IDENTITY(1,1),

    PatientID INT NOT NULL,

    ImageID INT NOT NULL,

    ReportText NVARCHAR(MAX),

    GeneratedAt DATETIME DEFAULT GETDATE(),

    FOREIGN KEY (PatientID)
    REFERENCES Patients(PatientID),

    FOREIGN KEY (ImageID)
    REFERENCES XrayImages(ImageID)
);

-- =========================================
-- Chat Messages Table
-- =========================================
CREATE TABLE ChatMessages
(
    MessageID INT PRIMARY KEY IDENTITY(1,1),

    PatientID INT NOT NULL,

    Sender NVARCHAR(10) NOT NULL,
    -- User / AI

    Message NVARCHAR(MAX) NOT NULL,

    SentAt DATETIME DEFAULT GETDATE(),

    FOREIGN KEY (PatientID)
    REFERENCES Patients(PatientID)
    ON DELETE CASCADE
);

-- =========================================
-- Test Query
-- =========================================
SELECT * FROM Patients;