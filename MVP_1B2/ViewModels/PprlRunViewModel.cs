
namespace MVP_1B2.Models.ViewModels
{
    public class PprlClientServiceViewModel
    {
        public string ServiceName { get; set; } = "";

        public decimal ServiceRate { get; set; }
    }

    public class PprlMatchViewModel
    {
        public string ClientRecordID { get; set; } = "";

        public string PartnerRecordCode { get; set; } = "";

        public int MatchingKeyCount { get; set; }

        public string MatchedKeys { get; set; } = "";

        public string Classification { get; set; } = "";

        // Associated client service information.

        public List<PprlClientServiceViewModel> ClientServices
        { get; set; } = new();
    }

    public class PprlRunViewModel
    {
        public bool HasRun { get; set; }

        public int OrganizationARecordCount { get; set; }

        public int OrganizationBRecordCount { get; set; }

        public int TokenRecordCount { get; set; }

        public List<PprlMatchViewModel> Matches
        { get; set; } = new();

        public List<string> UnmatchedClients
        { get; set; } = new();

        public List<string> UnmatchedPartners
        { get; set; } = new();

        // Enable or disable leakage demonstration.

        public bool ShowLeakageDemo { get; set; }
    }
}
