using System.Security.Cryptography;
using System.Text;
using LibraryManagementSystem.Data;
using LibraryManagementSystem.Models;
using LibraryManagementSystem.Services;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace LibraryManagementSystem.Tests;

public static class MarketplaceTests
{
    public static bool Run() => Run(out _, out _);

    public static bool Run(out int passedCount, out int failedCount)
    {
        var passed = 0;
        var failed = 0;

        void Assert(bool condition, string testName)
        {
            if (condition)
            {
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine($"[PASS] {testName}");
                Console.ResetColor();
                passed++;
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"[FAIL] {testName}");
                Console.ResetColor();
                failed++;
            }
        }

        Console.WriteLine("--------------------------------------------------");
        Console.WriteLine("  PHASE 6: RESEARCH PAPER MARKETPLACE TESTS       ");
        Console.WriteLine("--------------------------------------------------");

        try
        {
            // ==================================================
            // 1. Commission Calculation Logic
            // ==================================================
            var price1 = 500.00m;
            var commRate1 = 15.00m;
            var commAmt1 = Math.Round(price1 * (commRate1 / 100m), 2);
            var net1 = price1 - commAmt1;
            Assert(commAmt1 == 75.00m && net1 == 425.00m,
                "Commission Calculation: ₹500 at 15% yields ₹75.00 fee and ₹425.00 author net");

            var price2 = 1250.50m;
            var commRate2 = 12.50m;
            var commAmt2 = Math.Round(price2 * (commRate2 / 100m), 2);
            var net2 = price2 - commAmt2;
            Assert(commAmt2 == 156.31m && net2 == 1094.19m,
                "Commission Calculation: ₹1,250.50 at 12.5% yields ₹156.31 fee and ₹1,094.19 author net");

            var price3 = 0.00m;
            var commRate3 = 15.00m;
            var commAmt3 = Math.Round(price3 * (commRate3 / 100m), 2);
            var net3 = price3 - commAmt3;
            Assert(commAmt3 == 0.00m && net3 == 0.00m,
                "Commission Calculation: Open Access ₹0 manuscript yields ₹0 commission and ₹0 earnings");

            // ==================================================
            // 2. Storage Security & PDF Signature Validation
            // ==================================================
            var validPdfHeader = "%PDF-1.7\n%âãÏÓ\n1 0 obj\n<< /Type /Catalog >>\nendobj\ntrailer\n<< /Root 1 0 R >>\n%%EOF"u8.ToArray();
            Assert(PaperStorageService.ValidatePdfHeader(validPdfHeader),
                "Storage Security: Valid %PDF- header byte sequence accepted");

            var exeHeader = "MZ\x90\x00\x03\x00\x00\x00"u8.ToArray();
            Assert(!PaperStorageService.ValidatePdfHeader(exeHeader),
                "Storage Security: Executable MZ header rejected");

            var htmlHeader = "<html><head><title>Phish</title></head></html>"u8.ToArray();
            Assert(!PaperStorageService.ValidatePdfHeader(htmlHeader),
                "Storage Security: HTML document header rejected");

            var emptyHeader = Array.Empty<byte>();
            Assert(!PaperStorageService.ValidatePdfHeader(emptyHeader),
                "Storage Security: Empty byte payload rejected");

            // Test Path Traversal Protection
            var tempBaseDir = Path.Combine(Path.GetTempPath(), "ShelfwiseMarketplace_" + Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(tempBaseDir);

            try
            {
                var testEnv = new TestWebHostEnvironment { ContentRootPath = tempBaseDir };
                var storage = new PaperStorageService(testEnv);

                var standardPath = storage.GetVerifiedPaperPath("paper_abc123.pdf");
                var expectedDir = Path.GetFullPath(Path.Combine(tempBaseDir, "App_Data", "MarketplacePapers"));
                Assert(standardPath.StartsWith(expectedDir, StringComparison.OrdinalIgnoreCase),
                    "Storage Path Security: Valid paper file resolves inside App_Data/MarketplacePapers");

                var traversalPath = storage.GetVerifiedPaperPath("../../../etc/shadow");
                Assert(traversalPath.StartsWith(expectedDir, StringComparison.OrdinalIgnoreCase) &&
                       Path.GetFileName(traversalPath) == "shadow",
                    "Storage Path Security: Traversal attack '../' stripped to file name inside safe root");

                var emptyThrown = false;
                try
                {
                    storage.GetVerifiedPaperPath("   ");
                }
                catch (ArgumentException)
                {
                    emptyThrown = true;
                }
                Assert(emptyThrown, "Storage Path Security: Blank filename throws ArgumentException");
            }
            finally
            {
                if (Directory.Exists(tempBaseDir))
                {
                    try { Directory.Delete(tempBaseDir, true); } catch { }
                }
            }

            // ==================================================
            // 3. Database & Relational Integrity (In-Memory SQLite)
            // ==================================================
            using var connection = new SqliteConnection("Data Source=:memory:");
            connection.Open();
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseSqlite(connection)
                .Options;

            using var db = new ApplicationDbContext(options);
            db.Database.EnsureCreated();

            // Seed Users
            var adminUser = new ApplicationUser { Id = "admin-1", UserName = "admin@test.com", Email = "admin@test.com" };
            var authorUser = new ApplicationUser { Id = "author-1", UserName = "author@test.com", Email = "author@test.com" };
            var buyerUser = new ApplicationUser { Id = "buyer-1", UserName = "buyer@test.com", Email = "buyer@test.com" };
            var strangerUser = new ApplicationUser { Id = "stranger-1", UserName = "stranger@test.com", Email = "stranger@test.com" };

            db.Users.AddRange(adminUser, authorUser, buyerUser, strangerUser);
            db.MarketplaceSettings.Add(new MarketplaceSettings { Id = 1, PlatformCommissionRate = 15.0m });

            // Seed 2 Papers: Paper 1 = Free Open Access, Paper 2 = Paid ₹500
            var freePaper = new ResearchPaper
            {
                Id = 1,
                Title = "Open Access Quantum Computing Primer",
                Abstract = "An extensive open-access foundational overview of quantum circuits, qubits, and Grover's algorithm.",
                Authors = "Dr. Alice Turing",
                Affiliation = "Institute for Quantum Research",
                Category = "Physics",
                Keywords = "quantum, computing, circuits",
                IsPaid = false,
                Price = 0.00m,
                Status = PaperStatus.Approved,
                CurrentVersion = 1,
                StorageFileName = "paper_free_01.pdf",
                OriginalFileName = "quantum-primer.pdf",
                ChecksumSha256 = "e3b0c44298fc1c149afbf4c8996fb92427ae41e4649b934ca495991b7852b855",
                PageCount = 18,
                FileSizeBytes = 1048576,
                SubmitterUserId = authorUser.Id,
                CopyrightAccepted = true,
                CopyrightAcceptedAtUtc = DateTime.UtcNow
            };

            var paidPaper = new ResearchPaper
            {
                Id = 2,
                Title = "High-Frequency Algorithmic Execution Systems",
                Abstract = "Empirical study on sub-microsecond order execution architectures, limit order books, and latency arbitrage.",
                Authors = "Dr. Alice Turing, Marcus Vance",
                Affiliation = "Institute for Quantum Research",
                Category = "Economics & Finance",
                Keywords = "finance, algorithms, latency",
                IsPaid = true,
                Price = 500.00m,
                Status = PaperStatus.Approved,
                CurrentVersion = 1,
                StorageFileName = "paper_paid_02.pdf",
                OriginalFileName = "hft-execution.pdf",
                ChecksumSha256 = "872983ac12094571259837198273918237192837192837192837192837192837",
                PageCount = 42,
                FileSizeBytes = 4194304,
                SubmitterUserId = authorUser.Id,
                CopyrightAccepted = true,
                CopyrightAcceptedAtUtc = DateTime.UtcNow
            };

            db.ResearchPapers.AddRange(freePaper, paidPaper);
            db.SaveChanges();

            var marketplaceService = new MarketplaceService(db);

            // ==================================================
            // 4. Access Rights Matrix Tests
            // ==================================================
            // Admin always has access
            var adminAccessTask = marketplaceService.CanUserAccessPaperAsync(adminUser.Id, paidPaper.Id, isAdminOrStaff: true);
            adminAccessTask.Wait();
            Assert(adminAccessTask.Result, "Access Matrix: Admin user is granted access to paid paper unconditionally");

            // Author always has access to own paper
            var authorAccessTask = marketplaceService.CanUserAccessPaperAsync(authorUser.Id, paidPaper.Id, isAdminOrStaff: false);
            authorAccessTask.Wait();
            Assert(authorAccessTask.Result, "Access Matrix: Author is granted access to their own manuscript");

            // Stranger cannot access paid paper without order
            var strangerAccessTask = marketplaceService.CanUserAccessPaperAsync(strangerUser.Id, paidPaper.Id, isAdminOrStaff: false);
            strangerAccessTask.Wait();
            Assert(!strangerAccessTask.Result, "Access Matrix: Unregistered stranger is denied access to paid paper");

            // Open access papers are readable once approved
            var strangerFreeTask = marketplaceService.CanUserAccessPaperAsync(strangerUser.Id, freePaper.Id, isAdminOrStaff: false);
            strangerFreeTask.Wait();
            Assert(strangerFreeTask.Result, "Access Matrix: Open Access approved paper is accessible for reading");

            // ==================================================
            // 5. Self-Purchase & Duplicate Purchase Prevention
            // ==================================================
            // Author attempting to buy own paper
            var selfBuyTask = marketplaceService.CanUserPurchasePaperAsync(authorUser.Id, paidPaper.Id);
            selfBuyTask.Wait();
            var (canSelfBuy, selfBuyReason) = selfBuyTask.Result;
            Assert(!canSelfBuy && (selfBuyReason?.Contains("own", StringComparison.OrdinalIgnoreCase) == true),
                "Self-Purchase Prevention: Author is blocked from purchasing their own paper");

            // Non-owner attempting to buy paper before purchase
            var buyerCanBuyTask = marketplaceService.CanUserPurchasePaperAsync(buyerUser.Id, paidPaper.Id);
            buyerCanBuyTask.Wait();
            var (canBuyerBuy, _) = buyerCanBuyTask.Result;
            Assert(canBuyerBuy, "Purchase Check: First-time buyer is allowed to purchase manuscript");

            // ==================================================
            // 6. Free Manuscript Acquisition (Zero-Cost Completed Order)
            // ==================================================
            var freeOrderTask = marketplaceService.CreateOrderAsync(buyerUser.Id, freePaper.Id, "FreeAccess");
            freeOrderTask.Wait();
            var (freeSuccess, freeOrder, freeErr) = freeOrderTask.Result;

            Assert(freeSuccess && freeOrder != null, "Free Acquisition: Order successfully created for open-access paper");
            Assert(freeOrder?.Amount == 0.00m && freeOrder?.PaymentStatus == PaperPaymentStatus.Completed,
                "Free Acquisition: Order completed with ₹0.00 price and Completed payment status");

            // Now buyer has access to free paper
            var buyerFreeAccessTask = marketplaceService.CanUserAccessPaperAsync(buyerUser.Id, freePaper.Id, isAdminOrStaff: false);
            buyerFreeAccessTask.Wait();
            Assert(buyerFreeAccessTask.Result, "Access Matrix: Buyer granted access to free paper after completed acquisition");

            // Duplicate acquisition test
            var duplicateFreeTask = marketplaceService.CanUserPurchasePaperAsync(buyerUser.Id, freePaper.Id);
            duplicateFreeTask.Wait();
            var (canDupFree, dupFreeReason) = duplicateFreeTask.Result;
            Assert(!canDupFree && (dupFreeReason?.Contains("already", StringComparison.OrdinalIgnoreCase) == true),
                "Duplicate Purchase Prevention: Buyer is blocked from re-acquiring already-owned paper");

            // ==================================================
            // 7. Paid Order Creation & Pending Payment Security
            // ==================================================
            var paidOrderTask = marketplaceService.CreateOrderAsync(buyerUser.Id, paidPaper.Id, "GatewayPending");
            paidOrderTask.Wait();
            var (paidSuccess, paidOrder, paidErr) = paidOrderTask.Result;

            Assert(paidSuccess && paidOrder != null, "Paid Order: Order created with GatewayPending method");
            Assert(paidOrder?.PaymentStatus == PaperPaymentStatus.Pending,
                "Paid Order: Initial payment status is strictly Pending");
            Assert(paidOrder?.PlatformCommissionRate == 15.0m &&
                   paidOrder?.PlatformCommissionAmount == 75.00m &&
                   paidOrder?.AuthorEarningsAmount == 425.00m,
                "Paid Order: Financial snapshot accurately records 15% platform commission (₹75) and author earnings (₹425)");

            // CRITICAL TEST: Pending order MUST NOT grant access to paid PDF!
            var pendingAccessTask = marketplaceService.CanUserAccessPaperAsync(buyerUser.Id, paidPaper.Id, isAdminOrStaff: false);
            pendingAccessTask.Wait();
            Assert(!pendingAccessTask.Result,
                "CRITICAL SECURITY: Pending paid order strictly DENIES access to PDF document");

            // Simulate Gateway Settlement (Transition Pending -> Completed)
            paidOrder!.PaymentStatus = PaperPaymentStatus.Completed;
            paidPaper.PurchaseCount++;
            db.SaveChanges();

            var completedAccessTask = marketplaceService.CanUserAccessPaperAsync(buyerUser.Id, paidPaper.Id, isAdminOrStaff: false);
            completedAccessTask.Wait();
            Assert(completedAccessTask.Result,
                "Payment Settlement: Completed paid order successfully grants access to PDF document");

            // Author financial metrics verification
            var authorMetricsTask = marketplaceService.GetAuthorMetricsAsync(authorUser.Id);
            authorMetricsTask.Wait();
            var metrics = authorMetricsTask.Result;
            Assert(metrics.TotalSubmissions == 2, "Author Metrics: Correct total submissions count (2)");
            Assert(metrics.ApprovedCount == 2, "Author Metrics: Correct approved papers count (2)");
            Assert(metrics.TotalSalesCount == 2, "Author Metrics: Correct total acquisitions count (1 free + 1 paid)");
            Assert(metrics.GrossRevenue == 500.00m, "Author Metrics: Correct gross revenue (₹500.00)");
            Assert(metrics.TotalCommissionDeducted == 75.00m, "Author Metrics: Correct commission retained (₹75.00)");
            Assert(metrics.NetEarnings == 425.00m, "Author Metrics: Correct net author earnings (₹425.00)");

            // ==================================================
            // 8. Immutable Version History on Correction / Revision
            // ==================================================
            var initialVersions = db.PaperVersions.Count(v => v.PaperId == paidPaper.Id);
            Assert(initialVersions == 0, "Version History: No manual revision history prior to author correction");

            // Set paper to CorrectionRequested so author can submit revisions
            paidPaper.Status = PaperStatus.CorrectionRequested;
            db.SaveChanges();

            // Author submits revision
            var revisionTask = marketplaceService.SubmitCorrectionAsync(
                paidPaper.Id,
                authorUser.Id,
                newPdfMeta: null, // retain existing document
                title: "High-Frequency Algorithmic Execution Systems (2nd Revised Ed.)",
                abstractText: "Updated empirical study with microseconds analysis and novel latency benchmarks.",
                authors: paidPaper.Authors,
                affiliation: paidPaper.Affiliation,
                category: paidPaper.Category,
                keywords: paidPaper.Keywords + ", benchmarks",
                changeSummary: "Updated Section 4 benchmark tables and added latency comparative graphs."
            );
            revisionTask.Wait();

            var reloadedPaper = db.ResearchPapers.First(p => p.Id == paidPaper.Id);
            Assert(reloadedPaper.CurrentVersion == 2, "Version History: CurrentVersion incremented to 2");
            Assert(reloadedPaper.Status == PaperStatus.PendingReview, "Version History: Paper returned to PendingReview status");

            var loggedVersions = db.PaperVersions.Where(v => v.PaperId == paidPaper.Id).OrderBy(v => v.VersionNumber).ToList();
            Assert(loggedVersions.Count == 1, "Version History: Exactly 1 immutable version history entry recorded");
            Assert(loggedVersions[0].VersionNumber == 2 &&
                   loggedVersions[0].ChangeSummary?.Contains("benchmark", StringComparison.OrdinalIgnoreCase) == true,
                "Version History: Version record stores VersionNumber 2 and author's ChangeSummary");

            // ==================================================
            // 9. Copyright Report & Manuscript Suspension Flow
            // ==================================================
            var claim = new PaperCopyrightReport
            {
                PaperId = freePaper.Id,
                ReporterName = "Prof. Harold Finch",
                ReporterEmail = "finch@cambridge.ac.uk",
                InfringedWorkTitle = "Foundations of Quantum Algorithms (1998)",
                InfringementDescription = "Direct plagiarism of Chapter 3 proof regarding polynomial bounds.",
                GoodFaithDeclaration = true,
                Status = CopyrightReportStatus.UnderReview,
                ReportedAtUtc = DateTime.UtcNow
            };
            db.PaperCopyrightReports.Add(claim);
            db.SaveChanges();

            Assert(claim.Id > 0, "Copyright DMCA: Infringement claim created in UnderReview status");

            // Admin resolves claim: Upholds claim & suspends paper
            claim.Status = CopyrightReportStatus.UpheldSuspended;
            claim.ResolvedAtUtc = DateTime.UtcNow;
            claim.ResolvedByUserId = adminUser.Id;
            freePaper.Status = PaperStatus.Suspended;
            freePaper.EditorialFeedback = "Suspended due to copyright claim #" + claim.Id;
            db.SaveChanges();

            var suspendedPaper = db.ResearchPapers.First(p => p.Id == freePaper.Id);
            Assert(suspendedPaper.Status == PaperStatus.Suspended,
                "Manuscript Suspension: ResearchPaper status updated to Suspended");

            // Verify catalogue excludes suspended paper
            var catalogPapers = db.ResearchPapers.Where(p => p.Status == PaperStatus.Approved).ToList();
            Assert(!catalogPapers.Any(p => p.Id == freePaper.Id),
                "Catalogue Integrity: Suspended manuscript completely excluded from approved catalogue query");

            // ==================================================
            // 10. ReportCopyright Authorization & Unpublished Paper Protection
            // ==================================================
            var approvedReportPaper = new ResearchPaper
            {
                Title = "Approved Reportable Paper",
                Abstract = "Approved paper abstract for DMCA copyright report testing.",
                Authors = "Dr. Approved",
                Affiliation = "Test Institute",
                Category = "Computer Science",
                Keywords = "approved, test",
                PublicationYear = 2026,
                IsPaid = false,
                Price = 0m,
                Status = PaperStatus.Approved,
                StorageFileName = "paper_approved_test.pdf",
                OriginalFileName = "approved.pdf",
                FileSizeBytes = 1024,
                PageCount = 1,
                ChecksumSha256 = "abc123",
                SubmitterUserId = authorUser.Id
            };
            var rejectedReportPaper = new ResearchPaper
            {
                Title = "Secret Rejected Paper Title",
                Abstract = "Rejected paper abstract for DMCA copyright report testing.",
                Authors = "Dr. Rejected",
                Affiliation = "Test Institute",
                Category = "Computer Science",
                Keywords = "rejected, test",
                PublicationYear = 2026,
                IsPaid = false,
                Price = 0m,
                Status = PaperStatus.Rejected,
                RejectionReason = "Test rejection",
                StorageFileName = "paper_rejected_test.pdf",
                OriginalFileName = "rejected.pdf",
                FileSizeBytes = 1024,
                PageCount = 1,
                ChecksumSha256 = "def456",
                SubmitterUserId = authorUser.Id
            };
            var pendingReportPaper = new ResearchPaper
            {
                Title = "Secret Pending Paper Title",
                Abstract = "Pending paper abstract for DMCA copyright report testing.",
                Authors = "Dr. Pending",
                Affiliation = "Test Institute",
                Category = "Computer Science",
                Keywords = "pending, test",
                PublicationYear = 2026,
                IsPaid = false,
                Price = 0m,
                Status = PaperStatus.PendingReview,
                StorageFileName = "paper_pending_test.pdf",
                OriginalFileName = "pending.pdf",
                FileSizeBytes = 1024,
                PageCount = 1,
                ChecksumSha256 = "ghi789",
                SubmitterUserId = authorUser.Id
            };
            db.ResearchPapers.AddRange(approvedReportPaper, rejectedReportPaper, pendingReportPaper);
            db.SaveChanges();

            var mpController = new LibraryManagementSystem.Controllers.MarketplaceController(
                db, marketplaceService, null!, null!);
            mpController.ControllerContext = new Microsoft.AspNetCore.Mvc.ControllerContext
            {
                HttpContext = new Microsoft.AspNetCore.Http.DefaultHttpContext()
            };
            mpController.TempData = new Microsoft.AspNetCore.Mvc.ViewFeatures.TempDataDictionary(
                mpController.HttpContext, new TestTempDataProvider());

            var getApproved = mpController.ReportCopyright(approvedReportPaper.Id, CancellationToken.None).GetAwaiter().GetResult();
            Assert(getApproved is Microsoft.AspNetCore.Mvc.ViewResult avr
                && avr.Model is LibraryManagementSystem.ViewModels.CopyrightReportInputModel avm
                && avm.PaperTitle == "Approved Reportable Paper",
                "ReportCopyright GET: Approved paper returns ViewResult with PaperTitle");

            var getRejected = mpController.ReportCopyright(rejectedReportPaper.Id, CancellationToken.None).GetAwaiter().GetResult();
            Assert(getRejected is Microsoft.AspNetCore.Mvc.NotFoundResult,
                "ReportCopyright GET: Rejected paper returns NotFound (title not exposed)");

            var getPending = mpController.ReportCopyright(pendingReportPaper.Id, CancellationToken.None).GetAwaiter().GetResult();
            Assert(getPending is Microsoft.AspNetCore.Mvc.NotFoundResult,
                "ReportCopyright GET: Pending paper returns NotFound (title not exposed)");

            var postApproved = mpController.ReportCopyright(new LibraryManagementSystem.ViewModels.CopyrightReportInputModel
            {
                PaperId = approvedReportPaper.Id,
                ReporterName = "Legal Counsel",
                ReporterEmail = "legal@example.test",
                InfringedWorkTitle = "Original Work",
                InfringementDescription = "Copyright claim on approved paper.",
                GoodFaithDeclaration = true
            }, CancellationToken.None).GetAwaiter().GetResult();
            Assert(postApproved is Microsoft.AspNetCore.Mvc.RedirectToActionResult
                && db.PaperCopyrightReports.Any(r => r.PaperId == approvedReportPaper.Id),
                "ReportCopyright POST: Approved paper creates copyright report and redirects");

            var reportCountBefore = db.PaperCopyrightReports.Count();
            var postRejected = mpController.ReportCopyright(new LibraryManagementSystem.ViewModels.CopyrightReportInputModel
            {
                PaperId = rejectedReportPaper.Id,
                ReporterName = "Attacker",
                ReporterEmail = "attacker@example.test",
                InfringedWorkTitle = "Original Work",
                InfringementDescription = "Attempted report on rejected paper.",
                GoodFaithDeclaration = true
            }, CancellationToken.None).GetAwaiter().GetResult();
            Assert(postRejected is Microsoft.AspNetCore.Mvc.NotFoundResult
                && db.PaperCopyrightReports.Count() == reportCountBefore,
                "ReportCopyright POST: Rejected paper returns NotFound and creates no report record");

            var postPending = mpController.ReportCopyright(new LibraryManagementSystem.ViewModels.CopyrightReportInputModel
            {
                PaperId = pendingReportPaper.Id,
                ReporterName = "Attacker",
                ReporterEmail = "attacker@example.test",
                InfringedWorkTitle = "Original Work",
                InfringementDescription = "Attempted report on pending paper.",
                GoodFaithDeclaration = true
            }, CancellationToken.None).GetAwaiter().GetResult();
            Assert(postPending is Microsoft.AspNetCore.Mvc.NotFoundResult
                && db.PaperCopyrightReports.Count() == reportCountBefore,
                "ReportCopyright POST: Pending paper returns NotFound and creates no report record");

            var reportPostMethod = typeof(LibraryManagementSystem.Controllers.MarketplaceController)
                .GetMethod(nameof(LibraryManagementSystem.Controllers.MarketplaceController.ReportCopyright),
                    new[] { typeof(LibraryManagementSystem.ViewModels.CopyrightReportInputModel), typeof(CancellationToken) });
            Assert(reportPostMethod is not null
                && reportPostMethod.GetCustomAttributes(typeof(Microsoft.AspNetCore.Mvc.ValidateAntiForgeryTokenAttribute), false).Any(),
                "ReportCopyright POST preserves [ValidateAntiForgeryToken]");

            // ==================================================
            // 11. DownloadCount Persistence & Authorization
            // ==================================================
            var dlTempDir = Path.Combine(Path.GetTempPath(), "ShelfwiseDlTest_" + Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(dlTempDir);
            try
            {
                var dlStorage = new PaperStorageService(new TestWebHostEnvironment { ContentRootPath = dlTempDir });
                var dlPdfBytes = "%PDF-1.4\n1 0 obj << /Type /Catalog >> endobj\ntrailer << /Root 1 0 R >>\n%%EOF"u8.ToArray();
                var dlTestPdfMeta = dlStorage.SavePaperStreamAsync(
                    new MemoryStream(dlPdfBytes), "download_test.pdf").GetAwaiter().GetResult();

                var dlFreePaper = new ResearchPaper
                {
                    Title = "Download Counter Free Paper",
                    Abstract = "Approved free paper for DownloadCount persistence testing.",
                    Authors = "Dr. Download",
                    Affiliation = "Test Institute",
                    Category = "Computer Science",
                    Keywords = "download, test",
                    PublicationYear = 2026,
                    IsPaid = false,
                    Price = 0m,
                    Status = PaperStatus.Approved,
                    StorageFileName = dlTestPdfMeta.StorageFileName,
                    OriginalFileName = "download_test.pdf",
                    FileSizeBytes = dlTestPdfMeta.FileSizeBytes,
                    PageCount = 1,
                    ChecksumSha256 = dlTestPdfMeta.ChecksumSha256,
                    SubmitterUserId = authorUser.Id,
                    DownloadCount = 0
                };
                var dlPaidPaper = new ResearchPaper
                {
                    Title = "Download Counter Paid Paper",
                    Abstract = "Approved paid paper for unauthorized DownloadCount testing.",
                    Authors = "Dr. Download",
                    Affiliation = "Test Institute",
                    Category = "Computer Science",
                    Keywords = "download, paid",
                    PublicationYear = 2026,
                    IsPaid = true,
                    Price = 250m,
                    Status = PaperStatus.Approved,
                    StorageFileName = dlTestPdfMeta.StorageFileName,
                    OriginalFileName = "paid_download_test.pdf",
                    FileSizeBytes = dlTestPdfMeta.FileSizeBytes,
                    PageCount = 1,
                    ChecksumSha256 = dlTestPdfMeta.ChecksumSha256,
                    SubmitterUserId = authorUser.Id,
                    DownloadCount = 0
                };
                var dlMissingFilePaper = new ResearchPaper
                {
                    Title = "Download Counter Missing File Paper",
                    Abstract = "Approved paper whose file is missing from disk.",
                    Authors = "Dr. Missing",
                    Affiliation = "Test Institute",
                    Category = "Computer Science",
                    Keywords = "missing, test",
                    PublicationYear = 2026,
                    IsPaid = false,
                    Price = 0m,
                    Status = PaperStatus.Approved,
                    StorageFileName = "paper_nonexistent_file.pdf",
                    OriginalFileName = "missing.pdf",
                    FileSizeBytes = 100,
                    PageCount = 1,
                    ChecksumSha256 = "0000",
                    SubmitterUserId = authorUser.Id,
                    DownloadCount = 0
                };
                db.ResearchPapers.AddRange(dlFreePaper, dlPaidPaper, dlMissingFilePaper);
                db.SaveChanges();

                var dlController = new LibraryManagementSystem.Controllers.MarketplaceController(
                    db, marketplaceService, dlStorage, null!);
                var dlClaims = new System.Security.Claims.ClaimsPrincipal(new System.Security.Claims.ClaimsIdentity(new[]
                {
                    new System.Security.Claims.Claim(System.Security.Claims.ClaimTypes.NameIdentifier, strangerUser.Id),
                    new System.Security.Claims.Claim(System.Security.Claims.ClaimTypes.Role, "Member")
                }, "TestAuth"));
                dlController.ControllerContext = new Microsoft.AspNetCore.Mvc.ControllerContext
                {
                    HttpContext = new Microsoft.AspNetCore.Http.DefaultHttpContext { User = dlClaims }
                };

                // 11a. First authorized download increments DownloadCount 0 -> 1 and returns PDF
                var dlRes1 = dlController.Download(dlFreePaper.Id, CancellationToken.None).GetAwaiter().GetResult();
                db.Entry(dlFreePaper).Reload();
                Assert(dlRes1 is Microsoft.AspNetCore.Mvc.PhysicalFileResult pf1
                    && pf1.ContentType == "application/pdf"
                    && dlFreePaper.DownloadCount == 1,
                    "Download: First authorized download returns application/pdf and persists DownloadCount = 1");

                // 11b. Second authorized download increments DownloadCount 1 -> 2
                var dlRes2 = dlController.Download(dlFreePaper.Id, CancellationToken.None).GetAwaiter().GetResult();
                db.Entry(dlFreePaper).Reload();
                Assert(dlRes2 is Microsoft.AspNetCore.Mvc.PhysicalFileResult pf2
                    && pf2.ContentType == "application/pdf"
                    && dlFreePaper.DownloadCount == 2,
                    "Download: Second authorized download persists DownloadCount = 2");

                // 11c. Unauthorized download of paid paper returns Forbid and does not increment
                var dlUnauth = dlController.Download(dlPaidPaper.Id, CancellationToken.None).GetAwaiter().GetResult();
                db.Entry(dlPaidPaper).Reload();
                Assert(dlUnauth is Microsoft.AspNetCore.Mvc.ForbidResult && dlPaidPaper.DownloadCount == 0,
                    "Download: Unauthorized download returns Forbid and leaves DownloadCount = 0");

                // 11d. Missing paper returns Forbid (does not leak existence or increment)
                var dlMissingPaper = dlController.Download(999999, CancellationToken.None).GetAwaiter().GetResult();
                Assert(dlMissingPaper is Microsoft.AspNetCore.Mvc.ForbidResult,
                    "Download: Missing paper returns Forbid without incrementing");

                // 11e. Missing stored PDF returns NotFound and does not increment
                var dlMissingFile = dlController.Download(dlMissingFilePaper.Id, CancellationToken.None).GetAwaiter().GetResult();
                db.Entry(dlMissingFilePaper).Reload();
                Assert(dlMissingFile is Microsoft.AspNetCore.Mvc.NotFoundObjectResult && dlMissingFilePaper.DownloadCount == 0,
                    "Download: Missing stored PDF returns NotFound and leaves DownloadCount = 0");

                // ==================================================
                // 12. AuthorMarketplaceController.Submit MaximumListingPrice Validation
                // ==================================================
                var subTempDir = Path.Combine(Path.GetTempPath(), "ShelfwiseSubTest_" + Guid.NewGuid().ToString("N"));
                Directory.CreateDirectory(subTempDir);
                try
                {
                    var subStorage = new PaperStorageService(new TestWebHostEnvironment { ContentRootPath = subTempDir });
                    var subActivityLogs = new ActivityLogService(db, new Microsoft.AspNetCore.Http.HttpContextAccessor(), Microsoft.Extensions.Logging.Abstractions.NullLogger<ActivityLogService>.Instance);
                    var subController = new LibraryManagementSystem.Controllers.AuthorMarketplaceController(
                        db, marketplaceService, subStorage, subActivityLogs);
                    var authorClaims = new System.Security.Claims.ClaimsPrincipal(new System.Security.Claims.ClaimsIdentity(new[]
                    {
                        new System.Security.Claims.Claim(System.Security.Claims.ClaimTypes.NameIdentifier, authorUser.Id),
                        new System.Security.Claims.Claim(System.Security.Claims.ClaimTypes.Role, "Member")
                    }, "TestAuth"));
                    var subHttpCtx = new Microsoft.AspNetCore.Http.DefaultHttpContext { User = authorClaims };
                    subController.ControllerContext = new Microsoft.AspNetCore.Mvc.ControllerContext { HttpContext = subHttpCtx };
                    subController.TempData = new Microsoft.AspNetCore.Mvc.ViewFeatures.TempDataDictionary(subHttpCtx, new TestTempDataProvider());

                    IFormFile MakePdfFile()
                    {
                        var ms = new MemoryStream(dlPdfBytes);
                        return new Microsoft.AspNetCore.Http.FormFile(ms, 0, dlPdfBytes.Length, "PdfFile", "manuscript.pdf");
                    }

                    LibraryManagementSystem.ViewModels.PaperSubmitViewModel MakeSubmitVm(string title, bool isPaid, decimal price) => new()
                    {
                        Title = title,
                        Abstract = "This is a valid academic abstract exceeding fifty characters for submission testing.",
                        Authors = "Dr. Author",
                        Affiliation = "Test University",
                        Category = "Computer Science",
                        Keywords = "test, pricing",
                        PublicationYear = 2026,
                        IsPaid = isPaid,
                        Price = price,
                        PdfFile = MakePdfFile(),
                        CopyrightAccepted = true
                    };

                    var settingsObj = marketplaceService.GetSettingsAsync().GetAwaiter().GetResult();
                    var originalMax = settingsObj.MaximumListingPrice;

                    // 12a. Free paper at ₹0 succeeds
                    var subFree = subController.Submit(MakeSubmitVm("Price Test Free", false, 0m), CancellationToken.None).GetAwaiter().GetResult();
                    Assert(subFree is Microsoft.AspNetCore.Mvc.RedirectToActionResult
                        && db.ResearchPapers.Any(p => p.Title == "Price Test Free" && p.Price == 0m),
                        "Submit Price: Free paper at ₹0 succeeds and persists");

                    // 12b. Paid paper below maximum succeeds
                    var subBelow = subController.Submit(MakeSubmitVm("Price Test Below", true, 500m), CancellationToken.None).GetAwaiter().GetResult();
                    Assert(subBelow is Microsoft.AspNetCore.Mvc.RedirectToActionResult
                        && db.ResearchPapers.Any(p => p.Title == "Price Test Below" && p.Price == 500m),
                        "Submit Price: Paid paper below maximum succeeds and persists");

                    // 12c. Paid paper exactly at maximum succeeds
                    var subExact = subController.Submit(MakeSubmitVm("Price Test Exact", true, originalMax), CancellationToken.None).GetAwaiter().GetResult();
                    Assert(subExact is Microsoft.AspNetCore.Mvc.RedirectToActionResult
                        && db.ResearchPapers.Any(p => p.Title == "Price Test Exact" && p.Price == originalMax),
                        "Submit Price: Paid paper exactly at MaximumListingPrice succeeds and persists");

                    // 12d. Paid paper above default maximum rejected without DB record or stored PDF
                    var papersBeforeReject = db.ResearchPapers.Count();
                    var filesDir = Path.Combine(subTempDir, "App_Data", "MarketplacePapers");
                    var filesBeforeReject = Directory.Exists(filesDir) ? Directory.GetFiles(filesDir).Length : 0;

                    var subAbove = subController.Submit(MakeSubmitVm("Price Test Above", true, originalMax + 1m), CancellationToken.None).GetAwaiter().GetResult();
                    var filesAfterAbove = Directory.Exists(filesDir) ? Directory.GetFiles(filesDir).Length : 0;
                    Assert(subAbove is Microsoft.AspNetCore.Mvc.ViewResult
                        && !subController.ModelState.IsValid
                        && db.ResearchPapers.Count() == papersBeforeReject
                        && filesAfterAbove == filesBeforeReject,
                        "Submit Price: Paid paper above MaximumListingPrice rejected without DB record or stored PDF");

                    // 12e. Invalid / zero price for paid listing rejected
                    subController.ModelState.Clear();
                    var subZeroPaid = subController.Submit(MakeSubmitVm("Price Test Zero Paid", true, 0m), CancellationToken.None).GetAwaiter().GetResult();
                    Assert(subZeroPaid is Microsoft.AspNetCore.Mvc.ViewResult
                        && !subController.ModelState.IsValid
                        && db.ResearchPapers.Count() == papersBeforeReject,
                        "Submit Price: Paid paper at ₹0 rejected without DB record");

                    subController.ModelState.Clear();
                    var subNegPaid = subController.Submit(MakeSubmitVm("Price Test Neg Paid", true, -5m), CancellationToken.None).GetAwaiter().GetResult();
                    Assert(subNegPaid is Microsoft.AspNetCore.Mvc.ViewResult
                        && !subController.ModelState.IsValid
                        && db.ResearchPapers.Count() == papersBeforeReject,
                        "Submit Price: Paid paper with negative price rejected without DB record");

                    // 12f. Dynamic MaximumListingPrice configuration change enforced
                    settingsObj.MaximumListingPrice = 1000m;
                    db.SaveChanges();
                    subController.ModelState.Clear();
                    var subCustomOver = subController.Submit(MakeSubmitVm("Price Test Custom Over", true, 1500m), CancellationToken.None).GetAwaiter().GetResult();
                    Assert(subCustomOver is Microsoft.AspNetCore.Mvc.ViewResult
                        && !subController.ModelState.IsValid
                        && db.ResearchPapers.Count() == papersBeforeReject,
                        "Submit Price: Updated MaximumListingPrice (₹1000) dynamically rejects ₹1500");

                    subController.ModelState.Clear();
                    var subCustomExact = subController.Submit(MakeSubmitVm("Price Test Custom Exact", true, 1000m), CancellationToken.None).GetAwaiter().GetResult();
                    Assert(subCustomExact is Microsoft.AspNetCore.Mvc.RedirectToActionResult
                        && db.ResearchPapers.Any(p => p.Title == "Price Test Custom Exact" && p.Price == 1000m),
                        "Submit Price: Updated MaximumListingPrice (₹1000) accepts ₹1000");

                    settingsObj.MaximumListingPrice = originalMax;
                    db.SaveChanges();
                }
                finally
                {
                    try { if (Directory.Exists(subTempDir)) Directory.Delete(subTempDir, true); } catch { }
                }
            }
            finally
            {
                try { if (Directory.Exists(dlTempDir)) Directory.Delete(dlTempDir, true); } catch { }
            }
        }
        catch (Exception ex)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"[CRITICAL EXCEPTION] MarketplaceTests: {ex.Message}\n{ex.StackTrace}");
            Console.ResetColor();
            failed++;
        }

        passedCount = passed;
        failedCount = failed;
        Console.WriteLine($"  Phase 6 Sub-suite: {passed} passed, {failed} failed");
        return failed == 0;
    }

    private sealed class TestTempDataProvider : Microsoft.AspNetCore.Mvc.ViewFeatures.ITempDataProvider
    {
        private readonly Dictionary<string, object?> _data = new();
        public IDictionary<string, object?> LoadTempData(Microsoft.AspNetCore.Http.HttpContext context) => _data;
        public void SaveTempData(Microsoft.AspNetCore.Http.HttpContext context, IDictionary<string, object?> values)
        {
            _data.Clear();
            foreach (var kv in values) _data[kv.Key] = kv.Value;
        }
    }
}
