using BloodBankApp.Models;
using System.Collections.ObjectModel;

namespace BloodBankApp.Services
{
    public class PatientService
    {
        private readonly ObservableCollection<Patient> patients = new();

        public void Add(Patient patient)
        {
            if (string.IsNullOrWhiteSpace(patient.NationalId))
            {
                throw new ArgumentException("يجب إدخال رقم الهوية");
            }

            if (FindByNationalId(patient.NationalId) != null)
            {
                throw new InvalidOperationException("المريض موجود مسبقاً");
            }

            patients.Add(patient);
        }

        public bool Remove(string nationalId)
        {
            var patient = FindByNationalId(nationalId);
            if (patient == null)
            {
                return false;
            }

            patients.Remove(patient);
            return true;
        }

        public Patient? FindByNationalId(string nationalId)
        {
            return patients.FirstOrDefault(p => p.NationalId.Equals(nationalId, StringComparison.OrdinalIgnoreCase));
        }

        public IEnumerable<Patient> GetAll()
        {
            return patients;
        }
    }
}
