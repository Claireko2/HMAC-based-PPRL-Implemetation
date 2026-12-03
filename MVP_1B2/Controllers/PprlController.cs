
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Hosting;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Hosting;
using MVP_1B2.Data;
using MVP_1B2.Models;
using MVP_1B2.Models.ViewModels;
using MVP_1B2.Services;

namespace MVP_1B2.Controllers
{
    [Authorize(Roles = "Administrator")]
    public class PprlController : Controller
    {
        private readonly ClientContext _context;
        private readonly IPprlTokenService _tokenService;
        private readonly IWebHostEnvironment _environment;

        public PprlController(
            ClientContext context,
            IPprlTokenService tokenService,
            IWebHostEnvironment environment)
        {
            _context = context;
            _tokenService = tokenService;
            _environment = environment;
        }

        [HttpGet]
        public IActionResult Index()
        {
            return View(new PprlRunViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Run(
            bool showLeakageDemo = false)
        {
            // ==========================================
            // 0. Restrict leakage demonstration
            // ==========================================

            if (showLeakageDemo && !_environment.IsDevelopment())
            {
                return Forbid();
            }

            // ==========================================
            // 1. Retrieve both datasets
            // ==========================================

            var clients = await _context.Clients
                .AsNoTracking()
                .ToListAsync();

            var partners = await _context.PartnerClientRecords
                .AsNoTracking()
                .ToListAsync();

            // ==========================================
            // 2. Generate tokens for each organization
            // ==========================================

            var organizationATokens = clients
                .Select(c => _tokenService.CreateTokens(
                    "ORG-A",
                    c.ID,
                    c.Name,
                    c.Email,
                    c.PhoneNumber,
                    c.DateOfBirth))
                .ToList();

            var organizationBTokens = partners
                .Select(p => _tokenService.CreateTokens(
                    "ORG-B",
                    p.ID,
                    p.Name,
                    p.Email,
                    p.PhoneNumber,
                    p.DateOfBirth))
                .ToList();

            // ==========================================
            // 3. Replace previous demo tokens
            // ==========================================

            var oldTokens = await _context.PprlTokenRecords
                .Where(t =>
                    t.SourceSystem == "ORG-A" ||
                    t.SourceSystem == "ORG-B")
                .ToListAsync();

            _context.PprlTokenRecords.RemoveRange(oldTokens);

            _context.PprlTokenRecords.AddRange(
                organizationATokens);

            _context.PprlTokenRecords.AddRange(
                organizationBTokens);

            await _context.SaveChangesAsync();

            // ==========================================
            // 4. Retrieve stored tokens for matching
            // ==========================================

            var storedTokens = await _context.PprlTokenRecords
                .AsNoTracking()
                .Where(t =>
                    t.SourceSystem == "ORG-A" ||
                    t.SourceSystem == "ORG-B")
                .ToListAsync();

            var tokensA = storedTokens
                .Where(t => t.SourceSystem == "ORG-A")
                .ToList();

            var tokensB = storedTokens
                .Where(t => t.SourceSystem == "ORG-B")
                .ToList();

            // ==========================================
            // 5. Initialize matching results
            // ==========================================

            var results = new List<PprlMatchViewModel>();

            var matchedClientIDs = new HashSet<Guid>();

            var matchedPartnerIDs = new HashSet<Guid>();

            var partnerCodes = partners.ToDictionary(
                p => p.ID,
                p => p.PartnerRecordCode);

            // Cache service information to avoid
            // repeated queries for the same client.

            var serviceLookup =
                new Dictionary<
                    Guid,
                    List<PprlClientServiceViewModel>>();

            // ==========================================
            // 6. Compare HMAC-SHA256 tokens
            // ==========================================

            foreach (var a in tokensA)
            {
                foreach (var b in tokensB)
                {
                    var matchedKeys = new List<string>();

                    // Email + DOB

                    if (a.EmailDobToken != null &&
                        a.EmailDobToken == b.EmailDobToken)
                    {
                        matchedKeys.Add("Email + DOB");
                    }

                    // Phone + DOB

                    if (a.PhoneDobToken != null &&
                        a.PhoneDobToken == b.PhoneDobToken)
                    {
                        matchedKeys.Add("Phone + DOB");
                    }

                    // Name + DOB

                    if (a.NameDobToken != null &&
                        a.NameDobToken == b.NameDobToken)
                    {
                        matchedKeys.Add("Name + DOB");
                    }

                    // Any matching key creates a candidate.

                    if (matchedKeys.Count > 0)
                    {
                        matchedClientIDs.Add(
                            a.SourceRecordID);

                        matchedPartnerIDs.Add(
                            b.SourceRecordID);

                        var match = new PprlMatchViewModel
                        {
                            ClientRecordID =
                                a.SourceRecordID
                                    .ToString("N")[..8],

                            PartnerRecordCode =
                                partnerCodes[b.SourceRecordID],

                            MatchingKeyCount =
                                matchedKeys.Count,

                            MatchedKeys =
                                string.Join(", ", matchedKeys),

                            Classification =
                                matchedKeys.Count == 3
                                    ? "Exact match"
                                    : "Partial candidate"
                        };

                        // ==================================
                        // 7. Privacy leakage demonstration
                        // ==================================
                        // Retrieve actual service information
                        // only for exact matches in demo mode.

                        if (showLeakageDemo &&
                            matchedKeys.Count == 3)
                        {
                            if (!serviceLookup.TryGetValue(
                                a.SourceRecordID,
                                out var services))
                            {
                                services = await _context
                                    .ClientServices
                                    .AsNoTracking()
                                    .Where(cs =>
                                        cs.ClientID ==
                                        a.SourceRecordID)
                                    .Select(cs =>
                                        new PprlClientServiceViewModel
                                        {
                                            ServiceName =
                                                cs.Service.Name,

                                            ServiceRate =
                                                cs.Service.Rate
                                        })
                                    .ToListAsync();

                                serviceLookup[a.SourceRecordID]
                                    = services;
                            }

                            match.ClientServices = services;
                        }

                        results.Add(match);
                    }
                }
            }

            // ==========================================
            // 8. Identify unmatched clients
            // ==========================================

            var unmatchedClients = tokensA
                .Where(t =>
                    !matchedClientIDs.Contains(
                        t.SourceRecordID))
                .Select(t =>
                    t.SourceRecordID.ToString("N")[..8])
                .ToList();

            // ==========================================
            // 9. Identify unmatched partners
            // ==========================================

            var unmatchedPartners = tokensB
                .Where(t =>
                    !matchedPartnerIDs.Contains(
                        t.SourceRecordID))
                .Select(t =>
                    partnerCodes[t.SourceRecordID])
                .ToList();

            // ==========================================
            // 10. Return results
            // ==========================================

            var viewModel = new PprlRunViewModel
            {
                HasRun = true,

                OrganizationARecordCount =
                    clients.Count,

                OrganizationBRecordCount =
                    partners.Count,

                TokenRecordCount =
                    storedTokens.Count,

                Matches = results,

                UnmatchedClients = unmatchedClients,

                UnmatchedPartners = unmatchedPartners,

                ShowLeakageDemo = showLeakageDemo
            };

            return View("Index", viewModel);
        }
    }
}
