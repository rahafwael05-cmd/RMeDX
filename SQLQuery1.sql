CREATE TABLE nurses (
    nurse_id BIGINT UNSIGNED PRIMARY KEY,
    license_number VARCHAR(100) NOT NULL UNIQUE,
    FOREIGN KEY (nurse_id) REFERENCES users(user_id)
);
CREATE TABLE patient_nurses (
    patient_nurse_id BIGINT UNSIGNED AUTO_INCREMENT PRIMARY KEY,
    patient_id BIGINT UNSIGNED NOT NULL,
    nurse_id BIGINT UNSIGNED NOT NULL,
    assigned_at DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    is_primary TINYINT(1) NOT NULL DEFAULT 0,
    UNIQUE (patient_id, nurse_id),
    FOREIGN KEY (patient_id) REFERENCES patients(patient_id),
    FOREIGN KEY (nurse_id) REFERENCES nurses(nurse_id)
);
CREATE TABLE vital_readings (
    vital_reading_id BIGINT UNSIGNED AUTO_INCREMENT PRIMARY KEY,
    patient_id BIGINT UNSIGNED NOT NULL,
    recorded_by_nurse_id BIGINT UNSIGNED NOT NULL,
    reading_type ENUM('blood_pressure','temperature','heart_rate','respiratory_rate','oxygen_saturation','blood_glucose','weight','other') NOT NULL,
    reading_value VARCHAR(100) NOT NULL,
    unit VARCHAR(20),
    recorded_at DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    notes TEXT,
    FOREIGN KEY (patient_id) REFERENCES patients(patient_id),
    FOREIGN KEY (recorded_by_nurse_id) REFERENCES nurses(nurse_id)
);