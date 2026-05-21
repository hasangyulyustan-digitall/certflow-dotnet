using CertFlow.Api.Models;
using CertFlow.Api.Services;
using Microsoft.EntityFrameworkCore;

namespace CertFlow.Api.Data;

public static class SeedData
{
    public static async Task InitializeAsync(CertFlowDbContext db)
    {
        await db.Database.EnsureCreatedAsync();
        await db.Database.ExecuteSqlRawAsync("""ALTER TABLE "Users" ADD COLUMN IF NOT EXISTS "PasswordHash" text NOT NULL DEFAULT ''""");

        var passwordHasher = new PasswordHasher();
        if (await db.Users.AnyAsync())
        {
            var usersWithoutPassword = await db.Users.Where(x => x.PasswordHash == string.Empty).ToListAsync();
            foreach (var user in usersWithoutPassword)
            {
                user.PasswordHash = passwordHasher.Hash("password1");
            }

            if (usersWithoutPassword.Count > 0) await db.SaveChangesAsync();
            return;
        }

        var demoPassword = passwordHasher.Hash("password1");
        var manager = new AppUser { Id = Guid.NewGuid(), FullName = "Maria Manager", Email = "manager@company.local", PasswordHash = demoPassword, Department = "Software Engineering", Role = UserRole.Manager };
        var employee = new AppUser { Id = Guid.NewGuid(), FullName = "Demo Employee", Email = "employee@company.local", PasswordHash = demoPassword, Department = "Software Engineering", Role = UserRole.Employee, ManagerId = manager.Id };
        var hr = new AppUser { Id = Guid.NewGuid(), FullName = "Helen HR", Email = "hr@company.local", PasswordHash = demoPassword, Department = "HR", Role = UserRole.Hr };
        var finance = new AppUser { Id = Guid.NewGuid(), FullName = "Filip Finance", Email = "finance@company.local", PasswordHash = demoPassword, Department = "Finance", Role = UserRole.Finance };
        var admin = new AppUser { Id = Guid.NewGuid(), FullName = "Admin User", Email = "admin@company.local", PasswordHash = demoPassword, Department = "IT", Role = UserRole.Admin };

        var certificates = new[]
        {
            new Certificate { Id = Guid.NewGuid(), Vendor = "Microsoft", Name = "Azure Fundamentals", ExamCode = "AZ-900", Category = "Cloud", Level = "Fundamentals", DefaultExamCost = 99, BonusAmount = 100, ValidityMonths = 12, OfficialUrl = "https://learn.microsoft.com/certifications/azure-fundamentals/" },
            new Certificate { Id = Guid.NewGuid(), Vendor = "Microsoft", Name = "Azure Developer Associate", ExamCode = "AZ-204", Category = "Cloud", Level = "Associate", DefaultExamCost = 165, BonusAmount = 300, ValidityMonths = 12 },
            new Certificate { Id = Guid.NewGuid(), Vendor = "AWS", Name = "Solutions Architect Associate", ExamCode = "SAA-C03", Category = "Cloud", Level = "Associate", DefaultExamCost = 150, BonusAmount = 300, ValidityMonths = 36 },
            new Certificate { Id = Guid.NewGuid(), Vendor = "ISTQB", Name = "Certified Tester Foundation Level", ExamCode = "CTFL", Category = "QA", Level = "Foundation", DefaultExamCost = 200, BonusAmount = 200, ValidityMonths = null },
            new Certificate { Id = Guid.NewGuid(), Vendor = "Scrum.org", Name = "Professional Scrum Master I", ExamCode = "PSM I", Category = "Agile", Level = "Foundation", DefaultExamCost = 150, BonusAmount = 150 }
        };

        db.Users.AddRange(manager, employee, hr, finance, admin);
        db.Certificates.AddRange(certificates);
        await db.SaveChangesAsync();
    }
}
