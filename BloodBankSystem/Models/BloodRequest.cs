using System;

namespace BloodBankSystem.Models
{
    public class BloodRequest
    {
        public string Id { get; set; }
        public string PatientId { get; set; }
        public BloodType BloodType { get; set; }
        public int UnitsRequired { get; set; }
        public DateTime RequestDate { get; set; }
        public RequestPriority Priority { get; set; }
        public RequestStatus Status { get; set; }
        public string Notes { get; set; }
        public DateTime? FulfilledDate { get; set; }

        public BloodRequest()
        {
            Id = Guid.NewGuid().ToString();
            RequestDate = DateTime.Now;
            Status = RequestStatus.Pending;
        }

        public override string ToString()
        {
            return $"ID: {Id}\n" +
                   $"Patient ID: {PatientId}\n" +
                   $"Blood Type: {BloodType.ToDisplayString()}\n" +
                   $"Units Required: {UnitsRequired}\n" +
                   $"Request Date: {RequestDate.ToShortDateString()}\n" +
                   $"Priority: {Priority}\n" +
                   $"Status: {Status}\n" +
                   $"Notes: {Notes}\n" +
                   $"Fulfilled Date: {(FulfilledDate.HasValue ? FulfilledDate.Value.ToShortDateString() : "Not yet")}";
        }
    }

    public enum RequestPriority
    {
        Low,
        Normal,
        High,
        Critical
    }

    public enum RequestStatus
    {
        Pending,
        Approved,
        PartiallyFulfilled,
        Fulfilled,
        Cancelled,
        Rejected
    }
}
