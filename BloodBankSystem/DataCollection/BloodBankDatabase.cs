using BloodBankSystem.Models;

namespace BloodBankSystem.DataCollection
{
    /// <summary>
    /// Main database class containing all data collections
    /// </summary>
    public class BloodBankDatabase
    {
        private static BloodBankDatabase _instance;
        private static readonly object _lock = new object();

        public DataStore<Donor> Donors { get; private set; }
        public DataStore<BloodUnit> BloodUnits { get; private set; }
        public DataStore<Patient> Patients { get; private set; }
        public DataStore<BloodRequest> BloodRequests { get; private set; }

        private BloodBankDatabase()
        {
            Donors = new DataStore<Donor>();
            BloodUnits = new DataStore<BloodUnit>();
            Patients = new DataStore<Patient>();
            BloodRequests = new DataStore<BloodRequest>();
        }

        /// <summary>
        /// Singleton instance of the database
        /// </summary>
        public static BloodBankDatabase Instance
        {
            get
            {
                if (_instance == null)
                {
                    lock (_lock)
                    {
                        if (_instance == null)
                        {
                            _instance = new BloodBankDatabase();
                        }
                    }
                }
                return _instance;
            }
        }

        /// <summary>
        /// Reset database (useful for testing)
        /// </summary>
        public void Reset()
        {
            Donors.Clear();
            BloodUnits.Clear();
            Patients.Clear();
            BloodRequests.Clear();
        }

        /// <summary>
        /// Get statistics about the database
        /// </summary>
        public DatabaseStats GetStats()
        {
            return new DatabaseStats
            {
                TotalDonors = Donors.Count(),
                TotalBloodUnits = BloodUnits.Count(),
                TotalPatients = Patients.Count(),
                TotalRequests = BloodRequests.Count()
            };
        }
    }

    public class DatabaseStats
    {
        public int TotalDonors { get; set; }
        public int TotalBloodUnits { get; set; }
        public int TotalPatients { get; set; }
        public int TotalRequests { get; set; }

        public override string ToString()
        {
            return $"=== Database Statistics ===\n" +
                   $"Total Donors: {TotalDonors}\n" +
                   $"Total Blood Units: {TotalBloodUnits}\n" +
                   $"Total Patients: {TotalPatients}\n" +
                   $"Total Requests: {TotalRequests}";
        }
    }
}
