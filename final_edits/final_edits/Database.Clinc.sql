USE master
GO

-- لو الداتا بيز موجودة نحذفها
IF DB_ID('ClinicDB') IS NOT NULL
DROP DATABASE ClinicDB
GO

-- إنشاء الداتا بيز
CREATE DATABASE ClinicDB
GO

USE ClinicDB
GO

-- 
-- USERS (Login)

CREATE TABLE users (
    username VARCHAR(50) PRIMARY KEY,
    password VARCHAR(100) NOT NULL
)
GO

-- يوزر جاهز
INSERT INTO users (username, password)
VALUES ('admin', '1234')
GO


-- PATIENTS

CREATE TABLE patients (
    patient_id INT IDENTITY(1,1) PRIMARY KEY,
    patient_name VARCHAR(100) NOT NULL,
    birth_date DATE,
    age INT,
    phone VARCHAR(20),
    gender VARCHAR(10)
)
GO


-- APPOINTMENTS

CREATE TABLE appointments (
    appointment_id INT IDENTITY(1,1) PRIMARY KEY,
    patient_id INT NOT NULL,
    appointment_date DATE NOT NULL,
    appointment_time TIME NOT NULL,
    status VARCHAR(50) NULL,
    notes VARCHAR(200) NULL,

    FOREIGN KEY (patient_id)
    REFERENCES patients(patient_id)
    ON DELETE CASCADE
)
GO

-- MEDICAL RECORDS

CREATE TABLE medical_records (
    record_id INT IDENTITY(1,1) PRIMARY KEY,
    patient_id INT NOT NULL,
    visit_date DATE NOT NULL,
    diagnosis VARCHAR(500) NULL,
    treatment VARCHAR(500) NULL,
    total_cost DECIMAL(10,2) NULL,

    FOREIGN KEY (patient_id)
    REFERENCES patients(patient_id)
    ON DELETE CASCADE
)
GO