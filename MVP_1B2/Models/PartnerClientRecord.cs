namespace MVP_1B2.Models
{
    public class PartnerClientRecord
    {
        public Guid ID { get; set; }

        // Identifier assigned by Organization B
        public string PartnerRecordCode { get; set; } = string.Empty;

        // Personal information maintained by Organization B
        public string Name { get; set; } = string.Empty;

        public string Address { get; set; } = string.Empty;

        public string? Email { get; set; }

        public string? PhoneNumber { get; set; }

        public DateTime DateOfBirth { get; set; }
    }
}
