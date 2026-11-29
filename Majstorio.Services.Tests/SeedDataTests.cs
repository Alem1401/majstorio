using Majstorio.Services.Database;
using Majstorio.Services.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Metadata;
using Xunit;

namespace Majstorio.Services.Tests;

public class SeedDataTests : IDisposable
{
    private readonly MajstorioDbContext _ctx;

    public SeedDataTests()
    {
        _ctx = new MajstorioDbContext(new DbContextOptionsBuilder<MajstorioDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString()).Options);
        _ctx.Database.EnsureCreated();
    }

    [Fact]
    public void EveryTable_HasSeedData()
    {
        foreach (var entityType in _ctx.GetService<IDesignTimeModel>().Model.GetEntityTypes()
            .Where(entityType => entityType.ClrType.Namespace != "Microsoft.AspNetCore.Identity"))
        {
            var rowCount = entityType.GetSeedData().Count();
            Assert.True(rowCount > 0, $"{entityType.ClrType.Name} has no seed data.");
        }
    }

    [Theory]
    [InlineData("desktop", UserRole.Administrator)]
    [InlineData("mobile", UserRole.Customer)]
    [InlineData("tradesperson", UserRole.Tradesperson)]
    [InlineData("electrician", UserRole.Tradesperson)]
    [InlineData("customer", UserRole.Customer)]
    [InlineData("applicant", UserRole.Customer)]
    [InlineData("painter", UserRole.Tradesperson)]
    [InlineData("carpenter", UserRole.Tradesperson)]
    [InlineData("acservice", UserRole.Tradesperson)]
    [InlineData("plumber", UserRole.Tradesperson)]
    [InlineData("sara", UserRole.Customer)]
    [InlineData("tarik", UserRole.Customer)]
    [InlineData("ena", UserRole.Customer)]
    [InlineData("applicant2", UserRole.Customer)]
    public async Task SeededAccounts_LogInWithPasswordTest(string userName, UserRole role)
    {
        var userManager = TestSupport.NewUserManager(_ctx);
        var user = (await userManager.FindByNameAsync(userName.ToUpper()))!;

        Assert.Equal(role, user.Role);
        Assert.True(user.IsActive);
        Assert.True(await userManager.CheckPasswordAsync(user, "test"));
    }

    [Fact]
    public async Task OnlyApprovedProfiles_BelongToTradespeople()
    {
        var profiles = await _ctx.TradespersonProfiles.Include(profile => profile.User).ToListAsync();

        Assert.All(profiles, profile =>
            Assert.Equal(profile.IsApproved, profile.User.Role == UserRole.Tradesperson));
    }

    public void Dispose() => _ctx.Dispose();
}
