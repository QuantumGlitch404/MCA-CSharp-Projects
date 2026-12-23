using LibrarySystem.Application.Common;
using LibrarySystem.Domain.Entities;
using LibrarySystem.Domain.Enums;
using LibrarySystem.Infrastructure.Identity;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace LibrarySystem.Infrastructure.Persistence;

public static class LibraryDbContextSeed
{
    public static async Task InitializeDatabaseAsync(IServiceProvider services)
    {
        using var scope = services.CreateScope();
        var provider = scope.ServiceProvider;
        var logger = provider.GetRequiredService<ILoggerFactory>().CreateLogger("DatabaseInitializer");
        var context = provider.GetRequiredService<LibraryDbContext>();
        var configuration = provider.GetRequiredService<IConfiguration>();

        try
        {
            if (context.Database.IsSqlite())
            {
                var pendingMigrations = await context.Database.GetPendingMigrationsAsync();
                if (pendingMigrations.Any())
                {
                    logger.LogInformation("Applying pending SQLite EF Core migrations...");
                    await context.Database.MigrateAsync();
                }
                else
                {
                    await context.Database.EnsureCreatedAsync();
                }
            }
            else
            {
                logger.LogInformation("Ensuring database schema exists for provider {Provider}...", context.Database.ProviderName);
                await context.Database.EnsureCreatedAsync();
            }

            await SeedSettingsAsync(context, configuration);
            var memberId = await SeedCatalogAndSampleDataAsync(context);
            await SeedIdentityAsync(provider, context, configuration, memberId);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "An error occurred while initializing or seeding the database.");
            throw;
        }
    }

    private static async Task SeedSettingsAsync(LibraryDbContext context, IConfiguration configuration)
    {
        if (await context.LibrarySettings.AnyAsync())
        {
            return;
        }

        context.LibrarySettings.Add(new LibrarySettings
        {
            LoanPeriodDays = configuration.GetValue("LibrarySettings:LoanPeriodDays", 14),
            FinePerDay = configuration.GetValue("LibrarySettings:FinePerDay", 5.00m),
            ReservationExpiryDays = configuration.GetValue("LibrarySettings:ReservationExpiryDays", 3)
        });

        await context.SaveChangesAsync();
    }

    private static async Task<int?> SeedCatalogAndSampleDataAsync(LibraryDbContext context)
    {
        if (await context.Books.AnyAsync())
        {
            var existingMember = await context.Members.OrderBy(m => m.Id).FirstOrDefaultAsync();
            return existingMember?.Id;
        }

        var authors = new List<Author>
        {
            new() { FirstName = "Robert", LastName = "Martin", Nationality = "American", Biography = "Software engineer and author of Clean Code." },
            new() { FirstName = "Martin", LastName = "Kleppmann", Nationality = "German", Biography = "Distributed systems researcher and author." },
            new() { FirstName = "George", LastName = "Orwell", Nationality = "British", Biography = "English novelist and essayist." },
            new() { FirstName = "Frank", LastName = "Herbert", Nationality = "American", Biography = "Science fiction author best known for Dune." },
            new() { FirstName = "Jane", LastName = "Austen", Nationality = "British", Biography = "Classic English novelist." },
            new() { FirstName = "Eric", LastName = "Evans", Nationality = "American", Biography = "Author of Domain-Driven Design." }
        };
        context.Authors.AddRange(authors);

        var publishers = new List<Publisher>
        {
            new() { Name = "Prentice Hall", Address = "Upper Saddle River, NJ", Email = "info@prenticehall.example" },
            new() { Name = "O'Reilly Media", Address = "Sebastopol, CA", Email = "info@oreilly.example" },
            new() { Name = "Penguin Classics", Address = "London, UK", Email = "classics@penguin.example" },
            new() { Name = "Chilton Books", Address = "Philadelphia, PA", Email = "hello@chilton.example" }
        };
        context.Publishers.AddRange(publishers);

        var genres = new List<Genre>
        {
            new() { Name = "Software Engineering", Description = "Architecture, craftsmanship, and software design." },
            new() { Name = "Data Systems", Description = "Databases, distributed systems, and engineering." },
            new() { Name = "Classic Fiction", Description = "Timeless literary fiction." },
            new() { Name = "Science Fiction", Description = "Speculative and futuristic fiction." },
            new() { Name = "Dystopian", Description = "Dystopian and political fiction." }
        };
        context.Genres.AddRange(genres);

        await context.SaveChangesAsync();

        var books = new List<Book>
        {
            new()
            {
                ISBN = "978-0132350884",
                Title = "Clean Code",
                AuthorId = authors[0].Id,
                PublisherId = publishers[0].Id,
                GenreId = genres[0].Id,
                PublishedYear = 2008,
                TotalCopies = 5,
                AvailableCopies = 4,
                Language = "English",
                Description = "A handbook of agile software craftsmanship."
            },
            new()
            {
                ISBN = "978-1449373320",
                Title = "Designing Data-Intensive Applications",
                AuthorId = authors[1].Id,
                PublisherId = publishers[1].Id,
                GenreId = genres[1].Id,
                PublishedYear = 2017,
                TotalCopies = 4,
                AvailableCopies = 3,
                Language = "English",
                Description = "The big ideas behind reliable, scalable, and maintainable systems."
            },
            new()
            {
                ISBN = "978-0451524935",
                Title = "1984",
                AuthorId = authors[2].Id,
                PublisherId = publishers[2].Id,
                GenreId = genres[4].Id,
                PublishedYear = 1949,
                TotalCopies = 6,
                AvailableCopies = 6,
                Language = "English",
                Description = "A dystopian social science fiction novel."
            },
            new()
            {
                ISBN = "978-0441172719",
                Title = "Dune",
                AuthorId = authors[3].Id,
                PublisherId = publishers[3].Id,
                GenreId = genres[3].Id,
                PublishedYear = 1965,
                TotalCopies = 3,
                AvailableCopies = 3,
                Language = "English",
                Description = "Epic science fiction novel set on the desert planet Arrakis."
            },
            new()
            {
                ISBN = "978-0141439518",
                Title = "Pride and Prejudice",
                AuthorId = authors[4].Id,
                PublisherId = publishers[2].Id,
                GenreId = genres[2].Id,
                PublishedYear = 1813,
                TotalCopies = 4,
                AvailableCopies = 4,
                Language = "English",
                Description = "A classic romantic novel of manners."
            },
            new()
            {
                ISBN = "978-0321125217",
                Title = "Domain-Driven Design",
                AuthorId = authors[5].Id,
                PublisherId = publishers[0].Id,
                GenreId = genres[0].Id,
                PublishedYear = 2003,
                TotalCopies = 2,
                AvailableCopies = 2,
                Language = "English",
                Description = "Tackling complexity in the heart of software."
            }
        };
        context.Books.AddRange(books);

        var members = new List<Member>
        {
            new()
            {
                MemberCode = "M001",
                FirstName = "Aarav",
                LastName = "Sharma",
                Email = "member@library.local",
                Phone = "+91-9876543210",
                Address = "42 Library Lane, Bengaluru",
                MembershipDate = DateTime.UtcNow.AddMonths(-6),
                Status = MemberStatus.Active
            },
            new()
            {
                MemberCode = "M002",
                FirstName = "Priya",
                LastName = "Nair",
                Email = "priya.nair@library.local",
                Phone = "+91-9876543211",
                Address = "18 Park Avenue, Mumbai",
                MembershipDate = DateTime.UtcNow.AddMonths(-3),
                Status = MemberStatus.Active
            },
            new()
            {
                MemberCode = "M003",
                FirstName = "Rohan",
                LastName = "Verma",
                Email = "rohan.verma@library.local",
                Phone = "+91-9876543212",
                Address = "7 Station Road, Pune",
                MembershipDate = DateTime.UtcNow.AddMonths(-10),
                Status = MemberStatus.Suspended
            }
        };
        context.Members.AddRange(members);
        await context.SaveChangesAsync();

        var now = DateTime.UtcNow;

        // One active on-time loan
        var activeLoan = new Loan
        {
            BookId = books[0].Id,
            MemberId = members[0].Id,
            LoanDate = now.AddDays(-5),
            DueDate = now.AddDays(9),
            Status = LoanStatus.Active,
            FineAmount = 0m
        };

        // One overdue active loan (for immediate UI & API demonstration)
        var overdueLoan = new Loan
        {
            BookId = books[1].Id,
            MemberId = members[1].Id,
            LoanDate = now.AddDays(-20),
            DueDate = now.AddDays(-6),
            Status = LoanStatus.Overdue,
            FineAmount = 0m
        };

        // One returned late loan with an unpaid fine
        var returnedLateLoan = new Loan
        {
            BookId = books[2].Id,
            MemberId = members[0].Id,
            LoanDate = now.AddDays(-30),
            DueDate = now.AddDays(-16),
            ReturnDate = now.AddDays(-13),
            Status = LoanStatus.Returned,
            FineAmount = 15.00m
        };

        context.Loans.AddRange(activeLoan, overdueLoan, returnedLateLoan);
        await context.SaveChangesAsync();

        context.Fines.Add(new Fine
        {
            LoanId = returnedLateLoan.Id,
            Amount = 15.00m,
            IsPaid = false
        });
        await context.SaveChangesAsync();

        return members[0].Id;
    }

    private static async Task SeedIdentityAsync(
        IServiceProvider provider,
        LibraryDbContext context,
        IConfiguration configuration,
        int? sampleMemberId)
    {
        var roleManager = provider.GetRequiredService<RoleManager<IdentityRole>>();
        var userManager = provider.GetRequiredService<UserManager<ApplicationUser>>();

        foreach (var role in new[] { Roles.Admin, Roles.Librarian, Roles.Member })
        {
            if (!await roleManager.RoleExistsAsync(role))
            {
                await roleManager.CreateAsync(new IdentityRole(role));
            }
        }

        await EnsureUserAsync(
            userManager,
            email: configuration["SeedUsers:AdminEmail"] ?? "admin@library.local",
            password: configuration["SeedUsers:AdminPassword"] ?? "Admin@Library123!",
            fullName: "System Administrator",
            role: Roles.Admin,
            isAdmin: true,
            memberId: null);

        await EnsureUserAsync(
            userManager,
            email: configuration["SeedUsers:LibrarianEmail"] ?? "librarian@library.local",
            password: configuration["SeedUsers:LibrarianPassword"] ?? "Librarian@Library123!",
            fullName: "Head Librarian",
            role: Roles.Librarian,
            isAdmin: false,
            memberId: null);

        var memberEmail = configuration["SeedUsers:MemberEmail"] ?? "member@library.local";
        var memberUser = await EnsureUserAsync(
            userManager,
            email: memberEmail,
            password: configuration["SeedUsers:MemberPassword"] ?? "Member@Library123!",
            fullName: "Aarav Sharma",
            role: Roles.Member,
            isAdmin: false,
            memberId: sampleMemberId);

        if (sampleMemberId.HasValue && memberUser is not null)
        {
            var member = await context.Members.FindAsync(sampleMemberId.Value);
            if (member is not null && string.IsNullOrEmpty(member.UserId))
            {
                member.UserId = memberUser.Id;
                await context.SaveChangesAsync();
            }
        }
    }

    private static async Task<ApplicationUser?> EnsureUserAsync(
        UserManager<ApplicationUser> userManager,
        string email,
        string password,
        string fullName,
        string role,
        bool isAdmin,
        int? memberId)
    {
        var user = await userManager.FindByEmailAsync(email);
        if (user is not null)
        {
            return user;
        }

        user = new ApplicationUser
        {
            UserName = email,
            Email = email,
            EmailConfirmed = true,
            FullName = fullName,
            IsAdmin = isAdmin,
            MemberId = memberId
        };

        var result = await userManager.CreateAsync(user, password);
        if (!result.Succeeded)
        {
            var errors = string.Join("; ", result.Errors.Select(e => e.Description));
            throw new InvalidOperationException($"Failed to seed user '{email}': {errors}");
        }

        await userManager.AddToRoleAsync(user, role);
        return user;
    }
}
