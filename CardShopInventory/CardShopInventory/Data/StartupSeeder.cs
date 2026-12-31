using Microsoft.EntityFrameworkCore;
using CardShopInventory.Models;
using CardShopInventory.Services;

namespace CardShopInventory.Data;

/// <summary>
/// Fills an empty database when the app starts. Free hosting wipes the database
/// on every restart, so the admin account and sample inventory are recreated here.
/// </summary>
public static class StartupSeeder
{
    private const int MinimumPasswordLength = 8;

    public static async Task SeedAdminAsync(
        IAdminAccountService accounts, string? username, string? password, ILogger logger)
    {
        if (string.IsNullOrWhiteSpace(username) || string.IsNullOrEmpty(password)) return;
        if (await accounts.AdminExistsAsync()) return;

        if (password.Length < MinimumPasswordLength)
        {
            logger.LogWarning(
                "Admin account not created: Admin:Password must be at least {Length} characters.",
                MinimumPasswordLength);
            return;
        }

        await accounts.CreateAdminAsync(username, password);
    }

    public static async Task SeedSampleInventoryAsync(IDbContextFactory<AppDbContext> contextFactory)
    {
        await using var context = await contextFactory.CreateDbContextAsync();
        if (await context.InventoryItems.AnyAsync()) return;

        context.AddRange(
            new Card { Name = "Ember Drake", SetName = "Sample Set", CardNumber = "001", Price = 24.99m, Quantity = 3 },
            new Card { Name = "Tidecaller Oracle", SetName = "Sample Set", CardNumber = "014", Price = 8.50m, Quantity = 6 },
            new Card { Name = "Ironwood Sentinel", SetName = "Sample Set", CardNumber = "027", Price = 3.25m, Quantity = 12, Condition = "Lightly Played" },
            new Card { Name = "Moonlit Duelist", SetName = "Sample Set", CardNumber = "042", Price = 41.00m, Quantity = 1 },
            new Card { Name = "Gearwork Familiar", SetName = "Sample Set", CardNumber = "058", Price = 1.10m, Quantity = 20 },
            new SealedProduct { Name = "Sample Set Booster Pack", Manufacturer = "Example Games", ProductType = "Booster Pack", UnitsPerPackage = 12, Price = 4.49m, Quantity = 48 },
            new SealedProduct { Name = "Sample Set Booster Box", Manufacturer = "Example Games", ProductType = "Booster Box", UnitsPerPackage = 24, Price = 99.99m, Quantity = 4 });

        await context.SaveChangesAsync();
    }
}
