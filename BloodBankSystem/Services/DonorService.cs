using System;
using System.Collections.Generic;
using System.Linq;
using BloodBankSystem.Models;
using BloodBankSystem.DataCollection;

namespace BloodBankSystem.Services
{
    public class DonorService
    {
        private readonly BloodBankDatabase _db;

        public DonorService()
        {
            _db = BloodBankDatabase.Instance;
        }

        /// <summary>
        /// Register a new donor
        /// </summary>
        public string RegisterDonor(Donor donor)
        {
            if (donor == null)
                throw new ArgumentNullException(nameof(donor));

            if (string.IsNullOrWhiteSpace(donor.Name))
                throw new ArgumentException("Donor name is required");

            if (donor.Age < 18 || donor.Age > 65)
                throw new ArgumentException("Donor age must be between 18 and 65");

            if (string.IsNullOrWhiteSpace(donor.PhoneNumber))
                throw new ArgumentException("Phone number is required");

            _db.Donors.Add(donor);
            return donor.Id;
        }

        /// <summary>
        /// Get donor by ID
        /// </summary>
        public Donor GetDonorById(string id)
        {
            return _db.Donors.FindOne(d => d.Id == id);
        }

        /// <summary>
        /// Get all donors
        /// </summary>
        public List<Donor> GetAllDonors()
        {
            return _db.Donors.GetAll();
        }

        /// <summary>
        /// Search donors by name
        /// </summary>
        public List<Donor> SearchDonorsByName(string name)
        {
            return _db.Donors.Find(d => d.Name.Contains(name, StringComparison.OrdinalIgnoreCase));
        }

        /// <summary>
        /// Get donors by blood type
        /// </summary>
        public List<Donor> GetDonorsByBloodType(BloodType bloodType)
        {
            return _db.Donors.Find(d => d.BloodType == bloodType);
        }

        /// <summary>
        /// Get eligible donors (can donate now)
        /// </summary>
        public List<Donor> GetEligibleDonors()
        {
            return _db.Donors.Find(d => d.IsEligibleToDonate &&
                                       (DateTime.Now - d.LastDonationDate).TotalDays >= 56);
        }

        /// <summary>
        /// Update donor information
        /// </summary>
        public bool UpdateDonor(Donor donor)
        {
            if (donor == null || string.IsNullOrEmpty(donor.Id))
                return false;

            return _db.Donors.Update(d => d.Id == donor.Id, donor);
        }

        /// <summary>
        /// Record a donation
        /// </summary>
        public void RecordDonation(string donorId)
        {
            var donor = GetDonorById(donorId);
            if (donor == null)
                throw new ArgumentException("Donor not found");

            donor.LastDonationDate = DateTime.Now;
            donor.TotalDonations++;
            UpdateDonor(donor);
        }

        /// <summary>
        /// Check if donor is eligible to donate
        /// </summary>
        public bool CheckEligibility(string donorId)
        {
            var donor = GetDonorById(donorId);
            if (donor == null)
                return false;

            if (!donor.IsEligibleToDonate)
                return false;

            // Check if 8 weeks (56 days) have passed since last donation
            var daysSinceLastDonation = (DateTime.Now - donor.LastDonationDate).TotalDays;
            return daysSinceLastDonation >= 56;
        }

        /// <summary>
        /// Delete donor
        /// </summary>
        public bool DeleteDonor(string donorId)
        {
            return _db.Donors.DeleteOne(d => d.Id == donorId);
        }

        /// <summary>
        /// Get donor statistics
        /// </summary>
        public DonorStatistics GetStatistics()
        {
            var allDonors = GetAllDonors();
            return new DonorStatistics
            {
                TotalDonors = allDonors.Count,
                EligibleDonors = GetEligibleDonors().Count,
                TotalDonations = allDonors.Sum(d => d.TotalDonations),
                DonorsByBloodType = allDonors.GroupBy(d => d.BloodType)
                                            .ToDictionary(g => g.Key, g => g.Count())
            };
        }
    }

    public class DonorStatistics
    {
        public int TotalDonors { get; set; }
        public int EligibleDonors { get; set; }
        public int TotalDonations { get; set; }
        public Dictionary<BloodType, int> DonorsByBloodType { get; set; }

        public override string ToString()
        {
            var result = $"=== Donor Statistics ===\n" +
                        $"Total Donors: {TotalDonors}\n" +
                        $"Eligible Donors: {EligibleDonors}\n" +
                        $"Total Donations: {TotalDonations}\n" +
                        $"\nDonors by Blood Type:\n";

            foreach (var kvp in DonorsByBloodType)
            {
                result += $"  {kvp.Key.ToDisplayString()}: {kvp.Value}\n";
            }

            return result;
        }
    }
}
