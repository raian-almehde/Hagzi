using BloodBankApp.Models;
using System.Collections.ObjectModel;

namespace BloodBankApp.Services
{
    public class DonationService
    {
        private readonly ObservableCollection<DonationRecord> donations = new();
        private readonly Dictionary<string, int> inventory = new(StringComparer.OrdinalIgnoreCase);
        private readonly DonorService donorService;

        public DonationService(DonorService donorService)
        {
            this.donorService = donorService;
        }

        public void AddDonation(Donor donor, int units)
        {
            var record = new DonationRecord
            {
                DonorNationalId = donor.NationalId,
                DonorName = donor.FullName,
                BloodType = donor.BloodType,
                Units = units,
            };

            donations.Add(record);

            if (!inventory.ContainsKey(donor.BloodType))
            {
                inventory[donor.BloodType] = 0;
            }

            inventory[donor.BloodType] += units;
        }

        public IEnumerable<DonationRecord> GetAll()
        {
            return donations;
        }

        public Dictionary<string, int> GetInventory()
        {
            return new Dictionary<string, int>(inventory, StringComparer.OrdinalIgnoreCase);
        }

        public bool AllocateUnits(string bloodType, int units)
        {
            if (!inventory.TryGetValue(bloodType, out var available) || available < units)
            {
                return false;
            }

            inventory[bloodType] = available - units;
            return true;
        }
    }
}
