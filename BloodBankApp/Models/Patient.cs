namespace BloodBankApp.Models
{
    public class Patient
    {
        public string FullName { get; set; } = string.Empty;
        public string NationalId { get; set; } = string.Empty;
        public string BloodType { get; set; } = string.Empty;
        public string Diagnosis { get; set; } = string.Empty;
        public override string ToString()
        {
            return $"المريض: {FullName} | الهوية: {NationalId} | الفصيلة: {BloodType} | الحالة: {Diagnosis}";
        }
    }
}
