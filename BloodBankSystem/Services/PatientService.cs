using System;
using System.Collections.Generic;
using System.Linq;
using BloodBankSystem.Models;
using BloodBankSystem.DataCollection;

namespace BloodBankSystem.Services
{
    public class PatientService
    {
        private readonly BloodBankDatabase _db;

        public PatientService()
        {
            _db = BloodBankDatabase.Instance;
        }

        /// <summary>
        /// Register a new patient
        /// </summary>
        public string RegisterPatient(Patient patient)
        {
            if (patient == null)
                throw new ArgumentNullException(nameof(patient));

            if (string.IsNullOrWhiteSpace(patient.Name))
                throw new ArgumentException("Patient name is required");

            if (string.IsNullOrWhiteSpace(patient.MedicalRecordNumber))
                throw new ArgumentException("Medical record number is required");

            if (string.IsNullOrWhiteSpace(patient.Hospital))
                throw new ArgumentException("Hospital is required");

            _db.Patients.Add(patient);
            return patient.Id;
        }

        /// <summary>
        /// Get patient by ID
        /// </summary>
        public Patient GetPatientById(string id)
        {
            return _db.Patients.FindOne(p => p.Id == id);
        }

        /// <summary>
        /// Get all patients
        /// </summary>
        public List<Patient> GetAllPatients()
        {
            return _db.Patients.GetAll();
        }

        /// <summary>
        /// Search patients by name
        /// </summary>
        public List<Patient> SearchPatientsByName(string name)
        {
            return _db.Patients.Find(p => p.Name.Contains(name, StringComparison.OrdinalIgnoreCase));
        }

        /// <summary>
        /// Get patient by medical record number
        /// </summary>
        public Patient GetPatientByMedicalRecordNumber(string mrn)
        {
            return _db.Patients.FindOne(p => p.MedicalRecordNumber == mrn);
        }

        /// <summary>
        /// Get patients by blood type
        /// </summary>
        public List<Patient> GetPatientsByBloodType(BloodType bloodType)
        {
            return _db.Patients.Find(p => p.BloodType == bloodType);
        }

        /// <summary>
        /// Get patients by hospital
        /// </summary>
        public List<Patient> GetPatientsByHospital(string hospital)
        {
            return _db.Patients.Find(p => p.Hospital.Contains(hospital, StringComparison.OrdinalIgnoreCase));
        }

        /// <summary>
        /// Update patient information
        /// </summary>
        public bool UpdatePatient(Patient patient)
        {
            if (patient == null || string.IsNullOrEmpty(patient.Id))
                return false;

            return _db.Patients.Update(p => p.Id == patient.Id, patient);
        }

        /// <summary>
        /// Delete patient
        /// </summary>
        public bool DeletePatient(string patientId)
        {
            return _db.Patients.DeleteOne(p => p.Id == patientId);
        }
    }
}
