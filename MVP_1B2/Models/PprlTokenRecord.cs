namespace MVP_1B2.Models
{
    public class PprlTokenRecord
    {
        public int ID { get; set; }

        // ORG-A or ORG-B
        public string SourceSystem { get; set; } = string.Empty;

        // ID of the original record
        public Guid SourceRecordID { get; set; }

        // HMAC tokens
        public string? EmailDobToken { get; set; }

        public string? PhoneDobToken { get; set; }

        public string? NameDobToken { get; set; }

        public DateTime CreatedAtUtc { get; set; }
    }
}
