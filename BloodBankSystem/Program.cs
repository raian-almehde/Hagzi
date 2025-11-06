using System;
using System.Linq;
using BloodBankSystem.Models;
using BloodBankSystem.Services;
using BloodBankSystem.Utils;
using BloodBankSystem.DataCollection;

namespace BloodBankSystem
{
    class Program
    {
        private static DonorService donorService;
        private static BloodInventoryService inventoryService;
        private static PatientService patientService;
        private static BloodRequestService requestService;

        static void Main(string[] args)
        {
            // Initialize services
            donorService = new DonorService();
            inventoryService = new BloodInventoryService();
            patientService = new PatientService();
            requestService = new BloodRequestService();

            // Load sample data
            LoadSampleData();

            // Main menu loop
            bool running = true;
            while (running)
            {
                running = ShowMainMenu();
            }
        }

        static bool ShowMainMenu()
        {
            ConsoleHelper.PrintHeader("Blood Bank Management System");
            Console.WriteLine("1. Donor Management");
            Console.WriteLine("2. Blood Inventory Management");
            Console.WriteLine("3. Patient Management");
            Console.WriteLine("4. Blood Request Management");
            Console.WriteLine("5. Reports and Statistics");
            Console.WriteLine("6. Exit");
            Console.WriteLine();

            var choice = ConsoleHelper.ReadLine("Enter your choice");

            switch (choice)
            {
                case "1":
                    DonorManagementMenu();
                    break;
                case "2":
                    InventoryManagementMenu();
                    break;
                case "3":
                    PatientManagementMenu();
                    break;
                case "4":
                    RequestManagementMenu();
                    break;
                case "5":
                    ReportsMenu();
                    break;
                case "6":
                    return false;
                default:
                    ConsoleHelper.PrintError("Invalid choice. Please try again.");
                    ConsoleHelper.PressAnyKeyToContinue();
                    break;
            }

            return true;
        }

        static void DonorManagementMenu()
        {
            ConsoleHelper.PrintHeader("Donor Management");
            Console.WriteLine("1. Register New Donor");
            Console.WriteLine("2. View All Donors");
            Console.WriteLine("3. Search Donor by Name");
            Console.WriteLine("4. View Eligible Donors");
            Console.WriteLine("5. Donate Blood");
            Console.WriteLine("6. Back to Main Menu");
            Console.WriteLine();

            var choice = ConsoleHelper.ReadLine("Enter your choice");

            switch (choice)
            {
                case "1":
                    RegisterDonor();
                    break;
                case "2":
                    ViewAllDonors();
                    break;
                case "3":
                    SearchDonor();
                    break;
                case "4":
                    ViewEligibleDonors();
                    break;
                case "5":
                    DonateBlood();
                    break;
                case "6":
                    return;
                default:
                    ConsoleHelper.PrintError("Invalid choice.");
                    ConsoleHelper.PressAnyKeyToContinue();
                    break;
            }
        }

        static void RegisterDonor()
        {
            ConsoleHelper.PrintHeader("Register New Donor");

            try
            {
                var donor = new Donor
                {
                    Name = ConsoleHelper.ReadLine("Full Name"),
                    Age = ConsoleHelper.ReadInt("Age"),
                    PhoneNumber = ConsoleHelper.ReadLine("Phone Number"),
                    Email = ConsoleHelper.ReadLine("Email"),
                    Address = ConsoleHelper.ReadLine("Address")
                };

                Console.WriteLine("\nBlood Types:");
                Console.WriteLine("1. A+  2. A-  3. B+  4. B-");
                Console.WriteLine("5. AB+ 6. AB- 7. O+  8. O-");
                var bloodTypeChoice = ConsoleHelper.ReadInt("Select Blood Type");
                donor.BloodType = (BloodType)(bloodTypeChoice - 1);

                var donorId = donorService.RegisterDonor(donor);
                ConsoleHelper.PrintSuccess($"Donor registered successfully! ID: {donorId}");
            }
            catch (Exception ex)
            {
                ConsoleHelper.PrintError($"Error: {ex.Message}");
            }

            ConsoleHelper.PressAnyKeyToContinue();
        }

        static void ViewAllDonors()
        {
            ConsoleHelper.PrintHeader("All Donors");

            var donors = donorService.GetAllDonors();
            if (donors.Count == 0)
            {
                ConsoleHelper.PrintWarning("No donors found.");
            }
            else
            {
                foreach (var donor in donors)
                {
                    Console.WriteLine(donor);
                    ConsoleHelper.PrintDivider();
                }
                ConsoleHelper.PrintInfo($"Total Donors: {donors.Count}");
            }

            ConsoleHelper.PressAnyKeyToContinue();
        }

        static void SearchDonor()
        {
            ConsoleHelper.PrintHeader("Search Donor");

            var name = ConsoleHelper.ReadLine("Enter donor name");
            var donors = donorService.SearchDonorsByName(name);

            if (donors.Count == 0)
            {
                ConsoleHelper.PrintWarning("No donors found.");
            }
            else
            {
                foreach (var donor in donors)
                {
                    Console.WriteLine(donor);
                    ConsoleHelper.PrintDivider();
                }
            }

            ConsoleHelper.PressAnyKeyToContinue();
        }

        static void ViewEligibleDonors()
        {
            ConsoleHelper.PrintHeader("Eligible Donors");

            var donors = donorService.GetEligibleDonors();
            if (donors.Count == 0)
            {
                ConsoleHelper.PrintWarning("No eligible donors found.");
            }
            else
            {
                foreach (var donor in donors)
                {
                    Console.WriteLine(donor);
                    ConsoleHelper.PrintDivider();
                }
                ConsoleHelper.PrintInfo($"Total Eligible Donors: {donors.Count}");
            }

            ConsoleHelper.PressAnyKeyToContinue();
        }

        static void DonateBlood()
        {
            ConsoleHelper.PrintHeader("Blood Donation");

            var donorId = ConsoleHelper.ReadLine("Enter Donor ID");
            var donor = donorService.GetDonorById(donorId);

            if (donor == null)
            {
                ConsoleHelper.PrintError("Donor not found.");
                ConsoleHelper.PressAnyKeyToContinue();
                return;
            }

            Console.WriteLine(donor);
            ConsoleHelper.PrintDivider();

            if (!donorService.CheckEligibility(donorId))
            {
                ConsoleHelper.PrintError("Donor is not eligible to donate at this time.");
                ConsoleHelper.PressAnyKeyToContinue();
                return;
            }

            try
            {
                var location = ConsoleHelper.ReadLine("Storage Location (default: Main Storage)");
                if (string.IsNullOrWhiteSpace(location))
                    location = "Main Storage";

                var bloodUnitId = inventoryService.AddBloodUnit(donorId, location);
                ConsoleHelper.PrintSuccess($"Blood donation recorded successfully! Blood Unit ID: {bloodUnitId}");
            }
            catch (Exception ex)
            {
                ConsoleHelper.PrintError($"Error: {ex.Message}");
            }

            ConsoleHelper.PressAnyKeyToContinue();
        }

        static void InventoryManagementMenu()
        {
            ConsoleHelper.PrintHeader("Blood Inventory Management");
            Console.WriteLine("1. View All Blood Units");
            Console.WriteLine("2. View Available Blood Units");
            Console.WriteLine("3. Search by Blood Type");
            Console.WriteLine("4. Remove Expired Units");
            Console.WriteLine("5. View Units Expiring Soon");
            Console.WriteLine("6. Back to Main Menu");
            Console.WriteLine();

            var choice = ConsoleHelper.ReadLine("Enter your choice");

            switch (choice)
            {
                case "1":
                    ViewAllBloodUnits();
                    break;
                case "2":
                    ViewAvailableBloodUnits();
                    break;
                case "3":
                    SearchByBloodType();
                    break;
                case "4":
                    RemoveExpiredUnits();
                    break;
                case "5":
                    ViewUnitsExpiringSoon();
                    break;
                case "6":
                    return;
                default:
                    ConsoleHelper.PrintError("Invalid choice.");
                    ConsoleHelper.PressAnyKeyToContinue();
                    break;
            }
        }

        static void ViewAllBloodUnits()
        {
            ConsoleHelper.PrintHeader("All Blood Units");

            var units = inventoryService.GetAllBloodUnits();
            if (units.Count == 0)
            {
                ConsoleHelper.PrintWarning("No blood units found.");
            }
            else
            {
                foreach (var unit in units)
                {
                    Console.WriteLine(unit);
                    ConsoleHelper.PrintDivider();
                }
                ConsoleHelper.PrintInfo($"Total Blood Units: {units.Count}");
            }

            ConsoleHelper.PressAnyKeyToContinue();
        }

        static void ViewAvailableBloodUnits()
        {
            ConsoleHelper.PrintHeader("Available Blood Units");

            var units = inventoryService.GetAllAvailableBloodUnits();
            if (units.Count == 0)
            {
                ConsoleHelper.PrintWarning("No available blood units found.");
            }
            else
            {
                var groupedUnits = units.GroupBy(u => u.BloodType);
                foreach (var group in groupedUnits)
                {
                    ConsoleHelper.PrintInfo($"\n{group.Key.ToDisplayString()}: {group.Count()} units");
                    foreach (var unit in group)
                    {
                        Console.WriteLine($"  ID: {unit.Id} | Volume: {unit.VolumeInML}ml | Expires: {unit.ExpiryDate.ToShortDateString()}");
                    }
                }
                ConsoleHelper.PrintDivider();
                ConsoleHelper.PrintInfo($"Total Available: {units.Count}");
            }

            ConsoleHelper.PressAnyKeyToContinue();
        }

        static void SearchByBloodType()
        {
            ConsoleHelper.PrintHeader("Search by Blood Type");

            Console.WriteLine("Blood Types:");
            Console.WriteLine("1. A+  2. A-  3. B+  4. B-");
            Console.WriteLine("5. AB+ 6. AB- 7. O+  8. O-");
            var bloodTypeChoice = ConsoleHelper.ReadInt("Select Blood Type");
            var bloodType = (BloodType)(bloodTypeChoice - 1);

            var units = inventoryService.GetAvailableBloodUnits(bloodType);
            if (units.Count == 0)
            {
                ConsoleHelper.PrintWarning($"No available units found for {bloodType.ToDisplayString()}");
            }
            else
            {
                foreach (var unit in units)
                {
                    Console.WriteLine(unit);
                    ConsoleHelper.PrintDivider();
                }
                ConsoleHelper.PrintInfo($"Total Available: {units.Count}");
            }

            ConsoleHelper.PressAnyKeyToContinue();
        }

        static void RemoveExpiredUnits()
        {
            ConsoleHelper.PrintHeader("Remove Expired Units");

            var count = inventoryService.RemoveExpiredBloodUnits();
            ConsoleHelper.PrintSuccess($"{count} expired units marked as expired.");

            ConsoleHelper.PressAnyKeyToContinue();
        }

        static void ViewUnitsExpiringSoon()
        {
            ConsoleHelper.PrintHeader("Units Expiring Soon (within 7 days)");

            var units = inventoryService.GetUnitsExpiringSoon();
            if (units.Count == 0)
            {
                ConsoleHelper.PrintSuccess("No units expiring soon.");
            }
            else
            {
                foreach (var unit in units)
                {
                    Console.WriteLine(unit);
                    ConsoleHelper.PrintDivider();
                }
                ConsoleHelper.PrintWarning($"Total Units Expiring Soon: {units.Count}");
            }

            ConsoleHelper.PressAnyKeyToContinue();
        }

        static void PatientManagementMenu()
        {
            ConsoleHelper.PrintHeader("Patient Management");
            Console.WriteLine("1. Register New Patient");
            Console.WriteLine("2. View All Patients");
            Console.WriteLine("3. Search Patient by Name");
            Console.WriteLine("4. Back to Main Menu");
            Console.WriteLine();

            var choice = ConsoleHelper.ReadLine("Enter your choice");

            switch (choice)
            {
                case "1":
                    RegisterPatient();
                    break;
                case "2":
                    ViewAllPatients();
                    break;
                case "3":
                    SearchPatient();
                    break;
                case "4":
                    return;
                default:
                    ConsoleHelper.PrintError("Invalid choice.");
                    ConsoleHelper.PressAnyKeyToContinue();
                    break;
            }
        }

        static void RegisterPatient()
        {
            ConsoleHelper.PrintHeader("Register New Patient");

            try
            {
                var patient = new Patient
                {
                    Name = ConsoleHelper.ReadLine("Full Name"),
                    Age = ConsoleHelper.ReadInt("Age"),
                    PhoneNumber = ConsoleHelper.ReadLine("Phone Number"),
                    MedicalRecordNumber = ConsoleHelper.ReadLine("Medical Record Number"),
                    Hospital = ConsoleHelper.ReadLine("Hospital")
                };

                Console.WriteLine("\nBlood Types:");
                Console.WriteLine("1. A+  2. A-  3. B+  4. B-");
                Console.WriteLine("5. AB+ 6. AB- 7. O+  8. O-");
                var bloodTypeChoice = ConsoleHelper.ReadInt("Select Blood Type");
                patient.BloodType = (BloodType)(bloodTypeChoice - 1);

                var patientId = patientService.RegisterPatient(patient);
                ConsoleHelper.PrintSuccess($"Patient registered successfully! ID: {patientId}");
            }
            catch (Exception ex)
            {
                ConsoleHelper.PrintError($"Error: {ex.Message}");
            }

            ConsoleHelper.PressAnyKeyToContinue();
        }

        static void ViewAllPatients()
        {
            ConsoleHelper.PrintHeader("All Patients");

            var patients = patientService.GetAllPatients();
            if (patients.Count == 0)
            {
                ConsoleHelper.PrintWarning("No patients found.");
            }
            else
            {
                foreach (var patient in patients)
                {
                    Console.WriteLine(patient);
                    ConsoleHelper.PrintDivider();
                }
                ConsoleHelper.PrintInfo($"Total Patients: {patients.Count}");
            }

            ConsoleHelper.PressAnyKeyToContinue();
        }

        static void SearchPatient()
        {
            ConsoleHelper.PrintHeader("Search Patient");

            var name = ConsoleHelper.ReadLine("Enter patient name");
            var patients = patientService.SearchPatientsByName(name);

            if (patients.Count == 0)
            {
                ConsoleHelper.PrintWarning("No patients found.");
            }
            else
            {
                foreach (var patient in patients)
                {
                    Console.WriteLine(patient);
                    ConsoleHelper.PrintDivider();
                }
            }

            ConsoleHelper.PressAnyKeyToContinue();
        }

        static void RequestManagementMenu()
        {
            ConsoleHelper.PrintHeader("Blood Request Management");
            Console.WriteLine("1. Create New Request");
            Console.WriteLine("2. View All Requests");
            Console.WriteLine("3. View Pending Requests");
            Console.WriteLine("4. View Critical Requests");
            Console.WriteLine("5. Approve Request");
            Console.WriteLine("6. Fulfill Request");
            Console.WriteLine("7. Cancel Request");
            Console.WriteLine("8. Back to Main Menu");
            Console.WriteLine();

            var choice = ConsoleHelper.ReadLine("Enter your choice");

            switch (choice)
            {
                case "1":
                    CreateRequest();
                    break;
                case "2":
                    ViewAllRequests();
                    break;
                case "3":
                    ViewPendingRequests();
                    break;
                case "4":
                    ViewCriticalRequests();
                    break;
                case "5":
                    ApproveRequest();
                    break;
                case "6":
                    FulfillRequest();
                    break;
                case "7":
                    CancelRequest();
                    break;
                case "8":
                    return;
                default:
                    ConsoleHelper.PrintError("Invalid choice.");
                    ConsoleHelper.PressAnyKeyToContinue();
                    break;
            }
        }

        static void CreateRequest()
        {
            ConsoleHelper.PrintHeader("Create Blood Request");

            try
            {
                var patientId = ConsoleHelper.ReadLine("Patient ID");
                var patient = patientService.GetPatientById(patientId);

                if (patient == null)
                {
                    ConsoleHelper.PrintError("Patient not found.");
                    ConsoleHelper.PressAnyKeyToContinue();
                    return;
                }

                Console.WriteLine("\nPatient Information:");
                Console.WriteLine(patient);
                ConsoleHelper.PrintDivider();

                Console.WriteLine("\nBlood Types:");
                Console.WriteLine("1. A+  2. A-  3. B+  4. B-");
                Console.WriteLine("5. AB+ 6. AB- 7. O+  8. O-");
                var bloodTypeChoice = ConsoleHelper.ReadInt("Select Blood Type");

                Console.WriteLine("\nPriority:");
                Console.WriteLine("1. Low  2. Normal  3. High  4. Critical");
                var priorityChoice = ConsoleHelper.ReadInt("Select Priority");

                var request = new BloodRequest
                {
                    PatientId = patientId,
                    BloodType = (BloodType)(bloodTypeChoice - 1),
                    UnitsRequired = ConsoleHelper.ReadInt("Units Required"),
                    Priority = (RequestPriority)(priorityChoice - 1),
                    Notes = ConsoleHelper.ReadLine("Notes (optional)")
                };

                var requestId = requestService.CreateRequest(request);
                ConsoleHelper.PrintSuccess($"Request created successfully! ID: {requestId}");
            }
            catch (Exception ex)
            {
                ConsoleHelper.PrintError($"Error: {ex.Message}");
            }

            ConsoleHelper.PressAnyKeyToContinue();
        }

        static void ViewAllRequests()
        {
            ConsoleHelper.PrintHeader("All Blood Requests");

            var requests = requestService.GetAllRequests();
            if (requests.Count == 0)
            {
                ConsoleHelper.PrintWarning("No requests found.");
            }
            else
            {
                foreach (var request in requests)
                {
                    Console.WriteLine(request);
                    ConsoleHelper.PrintDivider();
                }
                ConsoleHelper.PrintInfo($"Total Requests: {requests.Count}");
            }

            ConsoleHelper.PressAnyKeyToContinue();
        }

        static void ViewPendingRequests()
        {
            ConsoleHelper.PrintHeader("Pending Blood Requests");

            var requests = requestService.GetPendingRequests();
            if (requests.Count == 0)
            {
                ConsoleHelper.PrintSuccess("No pending requests.");
            }
            else
            {
                foreach (var request in requests)
                {
                    Console.WriteLine(request);
                    ConsoleHelper.PrintDivider();
                }
                ConsoleHelper.PrintInfo($"Total Pending: {requests.Count}");
            }

            ConsoleHelper.PressAnyKeyToContinue();
        }

        static void ViewCriticalRequests()
        {
            ConsoleHelper.PrintHeader("Critical Blood Requests");

            var requests = requestService.GetCriticalRequests();
            if (requests.Count == 0)
            {
                ConsoleHelper.PrintSuccess("No critical requests.");
            }
            else
            {
                foreach (var request in requests)
                {
                    Console.WriteLine(request);
                    ConsoleHelper.PrintDivider();
                }
                ConsoleHelper.PrintWarning($"Total Critical: {requests.Count}");
            }

            ConsoleHelper.PressAnyKeyToContinue();
        }

        static void ApproveRequest()
        {
            ConsoleHelper.PrintHeader("Approve Request");

            var requestId = ConsoleHelper.ReadLine("Request ID");
            var success = requestService.ApproveRequest(requestId);

            if (success)
                ConsoleHelper.PrintSuccess("Request approved successfully!");
            else
                ConsoleHelper.PrintError("Failed to approve request. Check request status and blood availability.");

            ConsoleHelper.PressAnyKeyToContinue();
        }

        static void FulfillRequest()
        {
            ConsoleHelper.PrintHeader("Fulfill Request");

            var requestId = ConsoleHelper.ReadLine("Request ID");
            var request = requestService.GetRequestById(requestId);

            if (request == null)
            {
                ConsoleHelper.PrintError("Request not found.");
                ConsoleHelper.PressAnyKeyToContinue();
                return;
            }

            Console.WriteLine(request);
            ConsoleHelper.PrintDivider();

            var availableUnits = inventoryService.GetAvailableBloodUnits(request.BloodType);
            ConsoleHelper.PrintInfo($"Available {request.BloodType.ToDisplayString()} units: {availableUnits.Count}");

            if (availableUnits.Count < request.UnitsRequired)
            {
                ConsoleHelper.PrintWarning("Insufficient blood units available.");
            }

            var bloodUnitIds = new System.Collections.Generic.List<string>();
            for (int i = 0; i < request.UnitsRequired && i < availableUnits.Count; i++)
            {
                bloodUnitIds.Add(availableUnits[i].Id);
            }

            var success = requestService.FulfillRequest(requestId, bloodUnitIds);

            if (success)
                ConsoleHelper.PrintSuccess($"Request fulfilled with {bloodUnitIds.Count} units!");
            else
                ConsoleHelper.PrintError("Failed to fulfill request.");

            ConsoleHelper.PressAnyKeyToContinue();
        }

        static void CancelRequest()
        {
            ConsoleHelper.PrintHeader("Cancel Request");

            var requestId = ConsoleHelper.ReadLine("Request ID");
            var reason = ConsoleHelper.ReadLine("Reason for cancellation");

            var success = requestService.CancelRequest(requestId, reason);

            if (success)
                ConsoleHelper.PrintSuccess("Request cancelled successfully!");
            else
                ConsoleHelper.PrintError("Failed to cancel request.");

            ConsoleHelper.PressAnyKeyToContinue();
        }

        static void ReportsMenu()
        {
            ConsoleHelper.PrintHeader("Reports and Statistics");
            Console.WriteLine("1. Donor Statistics");
            Console.WriteLine("2. Inventory Statistics");
            Console.WriteLine("3. Request Statistics");
            Console.WriteLine("4. Database Statistics");
            Console.WriteLine("5. Back to Main Menu");
            Console.WriteLine();

            var choice = ConsoleHelper.ReadLine("Enter your choice");

            switch (choice)
            {
                case "1":
                    ShowDonorStatistics();
                    break;
                case "2":
                    ShowInventoryStatistics();
                    break;
                case "3":
                    ShowRequestStatistics();
                    break;
                case "4":
                    ShowDatabaseStatistics();
                    break;
                case "5":
                    return;
                default:
                    ConsoleHelper.PrintError("Invalid choice.");
                    ConsoleHelper.PressAnyKeyToContinue();
                    break;
            }
        }

        static void ShowDonorStatistics()
        {
            ConsoleHelper.PrintHeader("Donor Statistics");
            var stats = donorService.GetStatistics();
            Console.WriteLine(stats);
            ConsoleHelper.PressAnyKeyToContinue();
        }

        static void ShowInventoryStatistics()
        {
            ConsoleHelper.PrintHeader("Inventory Statistics");
            var stats = inventoryService.GetStatistics();
            Console.WriteLine(stats);
            ConsoleHelper.PressAnyKeyToContinue();
        }

        static void ShowRequestStatistics()
        {
            ConsoleHelper.PrintHeader("Request Statistics");
            var stats = requestService.GetStatistics();
            Console.WriteLine(stats);
            ConsoleHelper.PressAnyKeyToContinue();
        }

        static void ShowDatabaseStatistics()
        {
            ConsoleHelper.PrintHeader("Database Statistics");
            var stats = BloodBankDatabase.Instance.GetStats();
            Console.WriteLine(stats);
            ConsoleHelper.PressAnyKeyToContinue();
        }

        static void LoadSampleData()
        {
            // Add sample donors
            var donor1 = new Donor
            {
                Name = "Ahmed Ali",
                Age = 30,
                BloodType = BloodType.OPositive,
                PhoneNumber = "0123456789",
                Email = "ahmed@example.com",
                Address = "Cairo, Egypt"
            };
            donorService.RegisterDonor(donor1);

            var donor2 = new Donor
            {
                Name = "Fatima Mohamed",
                Age = 25,
                BloodType = BloodType.ABPositive,
                PhoneNumber = "0123456788",
                Email = "fatima@example.com",
                Address = "Alexandria, Egypt"
            };
            donorService.RegisterDonor(donor2);

            // Add sample blood units
            inventoryService.AddBloodUnit(donor1.Id);
            inventoryService.AddBloodUnit(donor2.Id);
        }
    }
}
