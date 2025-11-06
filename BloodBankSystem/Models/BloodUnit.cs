using System;

namespace BloodBankSystem.Models
{
    public class BloodUnit
    {
        public string Id { get; set; }
        public string DonorId { get; set; }
        public BloodType BloodType { get; set; }
        public DateTime CollectionDate { get; set; }
        public DateTime ExpiryDate { get; set; }
        public double VolumeInML { get; set; }
        public BloodUnitStatus Status { get; set; }
        public string Location { get; set; }

        public BloodUnit()
        {
            Id = Guid.NewGuid().ToString();
            CollectionDate = DateTime.Now;
            ExpiryDate = DateTime.Now.AddDays(35); // Blood typically expires in 35 days
            VolumeInML = 450; // Standard blood donation volume
            Status = BloodUnitStatus.Available;
        }

        public bool IsExpired()
        {
            return DateTime.Now > ExpiryDate;
        }

        public override string ToString()
        {
            return $"ID: {Id}\n" +
                   $"Donor ID: {DonorId}\n" +
                   $"Blood Type: {BloodType.ToDisplayString()}\n" +
                   $"Collection Date: {CollectionDate.ToShortDateString()}\n" +
                   $"Expiry Date: {ExpiryDate.ToShortDateString()}\n" +
                   $"Volume: {VolumeInML} ml\n" +
                   $"Status: {Status}\n" +
                   $"Location: {Location}\n" +
                   $"Expired: {(IsExpired() ? "Yes" : "No")}";
        }
    }

    public enum BloodUnitStatus
    {
        Available,
        Reserved,
        Used,
        Expired,
        Quarantine
    }
}
