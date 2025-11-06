using System;

namespace BloodBankSystem.Models
{
    public class Patient
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public int Age { get; set; }
        public BloodType BloodType { get; set; }
        public string PhoneNumber { get; set; }
        public string MedicalRecordNumber { get; set; }
        public string Hospital { get; set; }
        public DateTime AdmissionDate { get; set; }

        public Patient()
        {
            Id = Guid.NewGuid().ToString();
            AdmissionDate = DateTime.Now;
        }

        public override string ToString()
        {
            return $"ID: {Id}\n" +
                   $"Name: {Name}\n" +
                   $"Age: {Age}\n" +
                   $"Blood Type: {BloodType.ToDisplayString()}\n" +
                   $"Phone: {PhoneNumber}\n" +
                   $"Medical Record: {MedicalRecordNumber}\n" +
                   $"Hospital: {Hospital}\n" +
                   $"Admission Date: {AdmissionDate.ToShortDateString()}";
        }
    }
}
