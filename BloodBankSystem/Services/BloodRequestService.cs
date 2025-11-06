using System;
using System.Collections.Generic;
using System.Linq;
using BloodBankSystem.Models;
using BloodBankSystem.DataCollection;

namespace BloodBankSystem.Services
{
    public class BloodRequestService
    {
        private readonly BloodBankDatabase _db;
        private readonly PatientService _patientService;
        private readonly BloodInventoryService _inventoryService;

        public BloodRequestService()
        {
            _db = BloodBankDatabase.Instance;
            _patientService = new PatientService();
            _inventoryService = new BloodInventoryService();
        }

        /// <summary>
        /// Create a new blood request
        /// </summary>
        public string CreateRequest(BloodRequest request)
        {
            if (request == null)
                throw new ArgumentNullException(nameof(request));

            var patient = _patientService.GetPatientById(request.PatientId);
            if (patient == null)
                throw new ArgumentException("Patient not found");

            if (request.UnitsRequired <= 0)
                throw new ArgumentException("Units required must be greater than 0");

            _db.BloodRequests.Add(request);
            return request.Id;
        }

        /// <summary>
        /// Get request by ID
        /// </summary>
        public BloodRequest GetRequestById(string id)
        {
            return _db.BloodRequests.FindOne(r => r.Id == id);
        }

        /// <summary>
        /// Get all requests
        /// </summary>
        public List<BloodRequest> GetAllRequests()
        {
            return _db.BloodRequests.GetAll();
        }

        /// <summary>
        /// Get pending requests
        /// </summary>
        public List<BloodRequest> GetPendingRequests()
        {
            return _db.BloodRequests.Find(r => r.Status == RequestStatus.Pending ||
                                              r.Status == RequestStatus.Approved ||
                                              r.Status == RequestStatus.PartiallyFulfilled);
        }

        /// <summary>
        /// Get requests by patient
        /// </summary>
        public List<BloodRequest> GetRequestsByPatient(string patientId)
        {
            return _db.BloodRequests.Find(r => r.PatientId == patientId);
        }

        /// <summary>
        /// Get requests by priority
        /// </summary>
        public List<BloodRequest> GetRequestsByPriority(RequestPriority priority)
        {
            return _db.BloodRequests.Find(r => r.Priority == priority)
                                   .OrderBy(r => r.RequestDate)
                                   .ToList();
        }

        /// <summary>
        /// Approve a request
        /// </summary>
        public bool ApproveRequest(string requestId)
        {
            var request = GetRequestById(requestId);
            if (request == null || request.Status != RequestStatus.Pending)
                return false;

            // Check if blood is available
            if (!_inventoryService.IsBloodTypeAvailable(request.BloodType, request.UnitsRequired))
            {
                request.Status = RequestStatus.Rejected;
                request.Notes = "Insufficient blood units available";
                return _db.BloodRequests.Update(r => r.Id == requestId, request);
            }

            request.Status = RequestStatus.Approved;
            return _db.BloodRequests.Update(r => r.Id == requestId, request);
        }

        /// <summary>
        /// Fulfill a request
        /// </summary>
        public bool FulfillRequest(string requestId, List<string> bloodUnitIds)
        {
            var request = GetRequestById(requestId);
            if (request == null || request.Status != RequestStatus.Approved)
                return false;

            if (bloodUnitIds.Count != request.UnitsRequired)
            {
                request.Status = RequestStatus.PartiallyFulfilled;
            }
            else
            {
                request.Status = RequestStatus.Fulfilled;
                request.FulfilledDate = DateTime.Now;
            }

            // Mark blood units as used
            foreach (var unitId in bloodUnitIds)
            {
                _inventoryService.UseBloodUnit(unitId);
            }

            return _db.BloodRequests.Update(r => r.Id == requestId, request);
        }

        /// <summary>
        /// Cancel a request
        /// </summary>
        public bool CancelRequest(string requestId, string reason)
        {
            var request = GetRequestById(requestId);
            if (request == null)
                return false;

            request.Status = RequestStatus.Cancelled;
            request.Notes = reason;
            return _db.BloodRequests.Update(r => r.Id == requestId, request);
        }

        /// <summary>
        /// Get critical requests (high priority and not fulfilled)
        /// </summary>
        public List<BloodRequest> GetCriticalRequests()
        {
            return _db.BloodRequests.Find(r => r.Priority == RequestPriority.Critical &&
                                              (r.Status == RequestStatus.Pending ||
                                               r.Status == RequestStatus.Approved ||
                                               r.Status == RequestStatus.PartiallyFulfilled))
                                   .OrderBy(r => r.RequestDate)
                                   .ToList();
        }

        /// <summary>
        /// Get request statistics
        /// </summary>
        public RequestStatistics GetStatistics()
        {
            var allRequests = GetAllRequests();

            return new RequestStatistics
            {
                TotalRequests = allRequests.Count,
                PendingRequests = allRequests.Count(r => r.Status == RequestStatus.Pending),
                ApprovedRequests = allRequests.Count(r => r.Status == RequestStatus.Approved),
                FulfilledRequests = allRequests.Count(r => r.Status == RequestStatus.Fulfilled),
                CancelledRequests = allRequests.Count(r => r.Status == RequestStatus.Cancelled),
                RejectedRequests = allRequests.Count(r => r.Status == RequestStatus.Rejected),
                CriticalRequests = GetCriticalRequests().Count,
                RequestsByBloodType = allRequests.GroupBy(r => r.BloodType)
                                                .ToDictionary(g => g.Key, g => g.Count())
            };
        }
    }

    public class RequestStatistics
    {
        public int TotalRequests { get; set; }
        public int PendingRequests { get; set; }
        public int ApprovedRequests { get; set; }
        public int FulfilledRequests { get; set; }
        public int CancelledRequests { get; set; }
        public int RejectedRequests { get; set; }
        public int CriticalRequests { get; set; }
        public Dictionary<BloodType, int> RequestsByBloodType { get; set; }

        public override string ToString()
        {
            var result = $"=== Request Statistics ===\n" +
                        $"Total Requests: {TotalRequests}\n" +
                        $"Pending: {PendingRequests}\n" +
                        $"Approved: {ApprovedRequests}\n" +
                        $"Fulfilled: {FulfilledRequests}\n" +
                        $"Cancelled: {CancelledRequests}\n" +
                        $"Rejected: {RejectedRequests}\n" +
                        $"Critical: {CriticalRequests}\n" +
                        $"\nRequests by Blood Type:\n";

            foreach (var kvp in RequestsByBloodType.OrderByDescending(x => x.Value))
            {
                result += $"  {kvp.Key.ToDisplayString()}: {kvp.Value}\n";
            }

            return result;
        }
    }
}
