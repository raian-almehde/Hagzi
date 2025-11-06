using System.Globalization;

namespace BloodBankApp.Models
{
    public class DonationRecord
    {
        public string DonorNationalId { get; set; } = string.Empty;
        public string DonorName { get; set; } = string.Empty;
        public string BloodType { get; set; } = string.Empty;
        public int Units { get; set; }
        public DateTime DonationDate { get; set; } = DateTime.Now;

        public override string ToString()
        {
            return $"تبرع من: {DonorName} ({DonorNationalId}) | الفصيلة: {BloodType} | الوحدات: {Units} | التاريخ: {DonationDate.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture)}";
        }
    }
}
