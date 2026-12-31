using CardShopInventory.Data;
using CardShopInventory.Services;
using Microsoft.Extensions.Logging.Abstractions;

namespace CardShopInventory.Tests;

public class StartupSeederTests
{
    [Fact]
    public async Task SeedAdmin_CreatesAccountFromSettings()
    {
        using var factory = new TestDbContextFactory();
        var accounts = new AdminAccountService(factory);

        await StartupSeeder.SeedAdminAsync(accounts, "owner", "test-password-123", NullLogger.Instance);

        Assert.True(await accounts.ValidateCredentialsAsync("owner", "test-password-123"));
    }

    [Theory]
    [InlineData(null, "test-password-123")]
    [InlineData("owner", null)]
    [InlineData("owner", "short")]
    public async Task SeedAdmin_SkipsMissingOrShortSettings(string? username, string? password)
    {
        using var factory = new TestDbContextFactory();
        var accounts = new AdminAccountService(factory);

        await StartupSeeder.SeedAdminAsync(accounts, username, password, NullLogger.Instance);

        Assert.False(await accounts.AdminExistsAsync());
    }

    [Fact]
    public async Task SeedSampleInventory_OnlyFillsAnEmptyDatabase()
    {
        using var factory = new TestDbContextFactory();

        await StartupSeeder.SeedSampleInventoryAsync(factory);
        await StartupSeeder.SeedSampleInventoryAsync(factory);

        using var context = factory.CreateDbContext();
        Assert.Equal(7, context.InventoryItems.Count());
    }
}
