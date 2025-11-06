using BloodBankApp.Models;
using System.Collections.ObjectModel;

namespace BloodBankApp.Services
{
    public class DonorService
    {
        private readonly ObservableCollection<Donor> donors = new();

        public void Add(Donor donor)
        {
            if (string.IsNullOrWhiteSpace(donor.NationalId))
            {
                throw new ArgumentException("يجب إدخال رقم الهوية");
            }

            if (FindByNationalId(donor.NationalId) != null)
            {
                throw new InvalidOperationException("المتبرع موجود مسبقاً");
            }

            donors.Add(donor);
        }

        public bool Remove(string nationalId)
        {
            var donor = FindByNationalId(nationalId);
            if (donor == null)
            {
                return false;
            }

            donors.Remove(donor);
            return true;
        }

        public Donor? FindByNationalId(string nationalId)
        {
            return donors.FirstOrDefault(d => d.NationalId.Equals(nationalId, StringComparison.OrdinalIgnoreCase));
        }

        public IEnumerable<Donor> GetAll()
        {
            return donors;
        }
    }
}
