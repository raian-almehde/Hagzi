namespace BloodBankApp.Models
{
    public class Donor
    {
        public string FullName { get; set; } = string.Empty;
        public string NationalId { get; set; } = string.Empty;
        public string BloodType { get; set; } = string.Empty;
        public string Address { get; set; } = string.Empty;
        public string PhoneNumber { get; set; } = string.Empty;
        public override string ToString()
        {
            return $"المتبرع: {FullName} | الهوية: {NationalId} | الفصيلة: {BloodType} | الهاتف: {PhoneNumber}";
        }
    }
}
