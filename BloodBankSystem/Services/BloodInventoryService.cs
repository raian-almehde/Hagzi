using System;
using System.Collections.Generic;
using System.Linq;
using BloodBankSystem.Models;
using BloodBankSystem.DataCollection;

namespace BloodBankSystem.Services
{
    public class BloodInventoryService
    {
        private readonly BloodBankDatabase _db;
        private readonly DonorService _donorService;

        public BloodInventoryService()
        {
            _db = BloodBankDatabase.Instance;
            _donorService = new DonorService();
        }

        /// <summary>
        /// Add blood unit to inventory from donation
        /// </summary>
        public string AddBloodUnit(string donorId, string location = "Main Storage")
        {
            var donor = _donorService.GetDonorById(donorId);
            if (donor == null)
                throw new ArgumentException("Donor not found");

            if (!_donorService.CheckEligibility(donorId))
                throw new InvalidOperationException("Donor is not eligible to donate");

            var bloodUnit = new BloodUnit
            {
                DonorId = donorId,
                BloodType = donor.BloodType,
                Location = location,
                Status = BloodUnitStatus.Available
            };

            _db.BloodUnits.Add(bloodUnit);
            _donorService.RecordDonation(donorId);

            return bloodUnit.Id;
        }

        /// <summary>
        /// Get blood unit by ID
        /// </summary>
        public BloodUnit GetBloodUnitById(string id)
        {
            return _db.BloodUnits.FindOne(b => b.Id == id);
        }

        /// <summary>
        /// Get all blood units
        /// </summary>
        public List<BloodUnit> GetAllBloodUnits()
        {
            return _db.BloodUnits.GetAll();
        }

        /// <summary>
        /// Get available blood units by type
        /// </summary>
        public List<BloodUnit> GetAvailableBloodUnits(BloodType bloodType)
        {
            return _db.BloodUnits.Find(b => b.BloodType == bloodType &&
                                           b.Status == BloodUnitStatus.Available &&
                                           !b.IsExpired());
        }

        /// <summary>
        /// Get all available blood units
        /// </summary>
        public List<BloodUnit> GetAllAvailableBloodUnits()
        {
            return _db.BloodUnits.Find(b => b.Status == BloodUnitStatus.Available && !b.IsExpired());
        }

        /// <summary>
        /// Reserve blood unit for a patient
        /// </summary>
        public bool ReserveBloodUnit(string bloodUnitId)
        {
            var bloodUnit = GetBloodUnitById(bloodUnitId);
            if (bloodUnit == null || bloodUnit.Status != BloodUnitStatus.Available || bloodUnit.IsExpired())
                return false;

            bloodUnit.Status = BloodUnitStatus.Reserved;
            return _db.BloodUnits.Update(b => b.Id == bloodUnitId, bloodUnit);
        }

        /// <summary>
        /// Mark blood unit as used
        /// </summary>
        public bool UseBloodUnit(string bloodUnitId)
        {
            var bloodUnit = GetBloodUnitById(bloodUnitId);
            if (bloodUnit == null)
                return false;

            bloodUnit.Status = BloodUnitStatus.Used;
            return _db.BloodUnits.Update(b => b.Id == bloodUnitId, bloodUnit);
        }

        /// <summary>
        /// Remove expired blood units
        /// </summary>
        public int RemoveExpiredBloodUnits()
        {
            var expiredUnits = _db.BloodUnits.Find(b => b.IsExpired() && b.Status == BloodUnitStatus.Available);

            foreach (var unit in expiredUnits)
            {
                unit.Status = BloodUnitStatus.Expired;
                _db.BloodUnits.Update(b => b.Id == unit.Id, unit);
            }

            return expiredUnits.Count;
        }

        /// <summary>
        /// Get inventory by blood type
        /// </summary>
        public Dictionary<BloodType, int> GetInventoryByBloodType()
        {
            var availableUnits = GetAllAvailableBloodUnits();
            return availableUnits.GroupBy(b => b.BloodType)
                                .ToDictionary(g => g.Key, g => g.Count());
        }

        /// <summary>
        /// Check if blood type is available
        /// </summary>
        public bool IsBloodTypeAvailable(BloodType bloodType, int unitsRequired)
        {
            var availableUnits = GetAvailableBloodUnits(bloodType);
            return availableUnits.Count >= unitsRequired;
        }

        /// <summary>
        /// Get units expiring soon (within 7 days)
        /// </summary>
        public List<BloodUnit> GetUnitsExpiringSoon()
        {
            return _db.BloodUnits.Find(b => b.Status == BloodUnitStatus.Available &&
                                           !b.IsExpired() &&
                                           (b.ExpiryDate - DateTime.Now).TotalDays <= 7);
        }

        /// <summary>
        /// Get inventory statistics
        /// </summary>
        public InventoryStatistics GetStatistics()
        {
            var allUnits = GetAllBloodUnits();
            var availableUnits = GetAllAvailableBloodUnits();

            return new InventoryStatistics
            {
                TotalUnits = allUnits.Count,
                AvailableUnits = availableUnits.Count,
                ReservedUnits = allUnits.Count(b => b.Status == BloodUnitStatus.Reserved),
                UsedUnits = allUnits.Count(b => b.Status == BloodUnitStatus.Used),
                ExpiredUnits = allUnits.Count(b => b.Status == BloodUnitStatus.Expired || b.IsExpired()),
                UnitsExpiringSoon = GetUnitsExpiringSoon().Count,
                InventoryByBloodType = GetInventoryByBloodType()
            };
        }
    }

    public class InventoryStatistics
    {
        public int TotalUnits { get; set; }
        public int AvailableUnits { get; set; }
        public int ReservedUnits { get; set; }
        public int UsedUnits { get; set; }
        public int ExpiredUnits { get; set; }
        public int UnitsExpiringSoon { get; set; }
        public Dictionary<BloodType, int> InventoryByBloodType { get; set; }

        public override string ToString()
        {
            var result = $"=== Inventory Statistics ===\n" +
                        $"Total Units: {TotalUnits}\n" +
                        $"Available Units: {AvailableUnits}\n" +
                        $"Reserved Units: {ReservedUnits}\n" +
                        $"Used Units: {UsedUnits}\n" +
                        $"Expired Units: {ExpiredUnits}\n" +
                        $"Units Expiring Soon (7 days): {UnitsExpiringSoon}\n" +
                        $"\nAvailable Inventory by Blood Type:\n";

            foreach (var kvp in InventoryByBloodType.OrderByDescending(x => x.Value))
            {
                result += $"  {kvp.Key.ToDisplayString()}: {kvp.Value} units\n";
            }

            return result;
        }
    }
}
