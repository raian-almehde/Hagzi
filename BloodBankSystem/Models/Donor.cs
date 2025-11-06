using System;

namespace BloodBankSystem.Models
{
    public class Donor
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public int Age { get; set; }
        public BloodType BloodType { get; set; }
        public string PhoneNumber { get; set; }
        public string Email { get; set; }
        public string Address { get; set; }
        public DateTime LastDonationDate { get; set; }
        public int TotalDonations { get; set; }
        public bool IsEligibleToDonate { get; set; }

        public Donor()
        {
            Id = Guid.NewGuid().ToString();
            TotalDonations = 0;
            IsEligibleToDonate = true;
            LastDonationDate = DateTime.MinValue;
        }

        public override string ToString()
        {
            return $"ID: {Id}\n" +
                   $"Name: {Name}\n" +
                   $"Age: {Age}\n" +
                   $"Blood Type: {BloodType.ToDisplayString()}\n" +
                   $"Phone: {PhoneNumber}\n" +
                   $"Email: {Email}\n" +
                   $"Address: {Address}\n" +
                   $"Last Donation: {(LastDonationDate == DateTime.MinValue ? "Never" : LastDonationDate.ToShortDateString())}\n" +
                   $"Total Donations: {TotalDonations}\n" +
                   $"Eligible to Donate: {(IsEligibleToDonate ? "Yes" : "No")}";
        }
    }
}
