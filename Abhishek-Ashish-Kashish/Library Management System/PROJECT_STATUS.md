# Shelfwise Project Status

Last reviewed: 2026-11-21

## Progress overview

The Shelfwise Library Management System, Digital Library Real Book Reading & Notes Workspace (Phases 1–8), and the Global Responsive UI & Three-Section Navbar Grid Architecture are fully implemented, verified, and operational. Overall test pass rate is **100% (144/144 tests passed)**, and headless Chrome browser verification across 10 viewports and 3 authenticated roles passed **100% (30/30 checks passed, 0 collisions, 0 clipping, 0 horizontal overflow)**.

## Implemented

- ASP.NET Core MVC application using .NET 10, EF Core 10, ASP.NET Core Identity, and Razor views.
- SQL Server support with existing migrations, plus SQLite development fallback and platform launch scripts (`start.bat`, `start.sh`, `run.ps1`).
- Admin and member portals with responsive Warm Archive / Wooden Shelf styling.
- Book catalogue, category management, member registry, and profile/settings flows.
- Book issue, return, lost-book, overdue, fine, and payment workflows.
- Research Paper Marketplace with author submissions, peer reviews, royalty distributions, and open-access licensing.
- **Three-Section Responsive Grid Navbar & Element Overlap Fix:**
  - Resolved all horizontal element collisions and search bar / link overlapping by implementing a strict 3-section layout: `grid-template-columns: auto minmax(0, 1fr) auto;` on desktop ($\ge 992px$) and streamlined 2-element flex on mobile ($< 992px$).
  - Eliminated desktop control clutter on mobile/tablet viewports ($< 992px$); moved search, notifications/notices, theme toggles, and user actions into the dedicated slide-out drawer (`#swMobileDrawer`), leaving only Brand and Hamburger in the header.
  - Implemented multi-tier adaptive link grouping:
    - $\ge 1600px$: Full inline role navigation (all 10 Admin links inline).
    - $1400px - 1599px$: 7 primary links inline + grouped Admin Desk dropdown.
    - $1200px - 1399px$: 6 primary links inline + grouped Desk dropdown.
    - $992px - 1199px$: 4-5 core links inline + compact Desk dropdown, elastic search bounds ($80px - 120px$).
    - $< 992px$: Full mobile drawer navigation.
  - Corrected notification badge positioning (`top: -2px; right: -2px; pointer-events: none;`) to prevent protrusion onto user profile avatar.
  - Aligned profile button vertical height ($38px$) and dropdown menu positioning (`z-index: 1050`, `--bs-position: end`).
  - Automated headless Chrome verification with bounding-box collision detection across 10 viewports (1920x1080, 1440x900, 1366x768, 1280x800, 1024x768, 768x1024, 430x932, 390x844, 375x812, 360x800) across Admin, Staff, and Member roles (**30/30 PASSED, 0 collisions, 0 clipping, 0 horizontal overflow, 45 screenshots captured in `artifacts/screenshots/`**).
- **Global Responsive UI & Navigation Overhaul:**
  - Resolved desktop navbar clipping and search bar overflow by replacing fixed-pixel layouts with flexible containers, adaptive search bounds, and consolidating multi-item role desks (Admin Desk, Staff Circulation) into responsive dropdown menus on screens between 992px and 1399px.
  - Implemented full Walnut Archive slide-out mobile drawer (`#swMobileDrawer`) for mobile and tablet screens (< 992px) with complete role-aware navigation links, nested collapsible groups (`<details class="sw-mobile-group">`), search bar, account badge, theme toggles, and logout actions.
  - Complete mobile drawer ergonomics: focus trapping, focus restoration, backdrop blur overlay (`.sw-mobile-overlay`), Escape key handling, and body scroll locking (`sw-drawer-open`).
  - Eliminated arbitrary `overflow-x: hidden` shortcuts on body/html; resolved layout overflow at source with fluid grid constraints, `min-width: 0`, and `.table-responsive`.
  - Comprehensive automated Headless Chrome verification across 9 viewports (1920x1080, 1440x900, 1280x800, 1024x768, 768x1024, 430x932, 390x844, 375x812, 360x800) across Admin, Staff, and Member roles (27/27 test suites passed, 0 horizontal overflow, 0 search clipping, 35 screenshots archived).
- **Digital Library & Workspace (Phases 1–8 Complete):**
  - Secure Admin book upload workflow with PDF magic byte validation (`%PDF-1.4`), SHA-256 calculation, and storage outside `wwwroot` (`App_Data/DigitalLibrary/`).
  - Automatic seed/provisioning for public-domain classics (*The Art of War*, *Frankenstein*, *The Time Machine*) with authentic multi-page PDFs.
  - In-browser PDF reading workspace with PDF.js, page navigation, direct page jumping, zoom controls, fit width/page, fullscreen, and text search.
  - Side-by-side personal notes editor powered by Quill.js with rich text formatting, autosave debounce, version increments, and quote citation with page references.
  - Multi-color persistent highlights (yellow, sage, blue, terracotta) and page bookmarks with document version isolation.
  - Reading progress tracking (current page, total pages, percent complete, last read timestamp) and Member Dashboard "Continue Reading" resume shelf.
  - Printable sanitized note exports.
  - Antiforgery token header configuration (`builder.Services.AddAntiforgery(options => options.HeaderName = "RequestVerificationToken");`) enabling robust client-side fetch calls.
  - Strict security barriers: anonymous access blocking, authorization checks, and cross-user data isolation.

## Verification

- `dotnet build`: passed, 0 errors, 0 warnings.
- `dotnet run --no-build -- --run-tests`: **144/144 passed (100%)**.
- `VerifyDigitalLibraryIntegration.ps1`: **14/14 steps passed (100%)**.
- `VerifySecurityAndSessionPersistence.ps1`: **All 5 security test groups passed (100%)**.
- `start.bat`: verified cold server launch, environment configuration, database fallback, and hot-reuse detection.

## Remaining work

1. Set `SHELFWISE_ADMIN_RECOVERY_PASSWORD` and `SHELFWISE_CONFIRM_ADMIN_RECOVERY=admin@shelfwise.local`, then run `dotnet run -- --recover-admin-account` against the existing SQL Server database. The command verifies password, role, active state, lockout, and failure count without logging the password.
2. Restart the web app so it loads the updated login code, then manually verify Admin login and the Dashboard, overdue register, issue/return, and report flows.
3. Run broader browser checks for responsive layouts and authentication/authorization workflows.
4. Before production deployment, configure secrets and hosting-specific settings outside source control and perform a deployment review.

## Suggested teammate work

- **QA:** complete browser workflows and document reproducible issues in this file.
- **Frontend:** review desktop/tablet/mobile pages and keyboard accessibility.
- **Backend:** review reports, circulation edge cases, and SQL Server integration behavior.
- **Setup/docs:** validate Windows, macOS, and Linux setup using clean development databases.

Update this file when work is completed so the team has one shared progress checklist.
