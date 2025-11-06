namespace BloodBankSystem.Models
{
    public enum BloodType
    {
        APositive,   // A+
        ANegative,   // A-
        BPositive,   // B+
        BNegative,   // B-
        ABPositive,  // AB+
        ABNegative,  // AB-
        OPositive,   // O+
        ONegative    // O-
    }

    public static class BloodTypeExtensions
    {
        public static string ToDisplayString(this BloodType bloodType)
        {
            return bloodType switch
            {
                BloodType.APositive => "A+",
                BloodType.ANegative => "A-",
                BloodType.BPositive => "B+",
                BloodType.BNegative => "B-",
                BloodType.ABPositive => "AB+",
                BloodType.ABNegative => "AB-",
                BloodType.OPositive => "O+",
                BloodType.ONegative => "O-",
                _ => bloodType.ToString()
            };
        }
    }
}
