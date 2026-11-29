using Majstorio.Services.Database;
using Majstorio.Services.Enums;
using Majstorio.Services.Mapping;
using Majstorio.Services.Services;
using Mapster;
using MapsterMapper;
using Xunit;

namespace Majstorio.Services.Tests;

// The numbers the screens from the seminar application show next to the lists and the profile.
public class MockupFieldsTests : IDisposable
{
    private readonly MajstorioDbContext _ctx = TestSupport.NewInMemoryContext();
    private readonly Scenario _s;

    public MockupFieldsTests() => _s = new Scenario(_ctx);

    public void Dispose() => _ctx.Dispose();

    [Fact]
    public async Task CategoryList_CountsEachApprovedTradespersonOnce()
    {
        _s.AddProfile(isApproved: false);
        _ctx.TradespersonServices.Add(new TradespersonService
        {
            TradespersonProfile = _s.Profile, ServiceCategory = _s.Category, Name = "Second service",
            Description = "Second service", MinimumPrice = 10m, MaximumPrice = 20m, EstimatedDurationMinutes = 30
        });
        await _ctx.SaveChangesAsync();
        var config = new TypeAdapterConfig();
        new ServiceCategoryMappingProfile().Register(config);
        var categories = new ServiceCategoryService(_ctx, new Mapper(config));

        var page = (await categories.GetServiceCategoriesAsync(new())).Value!;

        Assert.Equal(1, Assert.Single(page.Items).TradespersonCount);
    }

    [Fact]
    public async Task RequestList_ShowsOfferCountAndAppointmentOnlyToTheAdministrator()
    {
        var accepted = _s.AddOffer(status: OfferStatus.Accepted);
        _s.AddOffer(_s.AddProfile());
        _ctx.Appointments.Add(new Appointment
        {
            Offer = accepted, StartUtc = _s.Start, EndUtc = _s.Start.AddHours(1), Status = AppointmentStatus.Confirmed
        });
        await _ctx.SaveChangesAsync();
        var requests = new ServiceRequestService(_ctx, TestSupport.NewMapper(), new FakeMessagePublisher());

        var forAdministrator = (await requests.GetServiceRequestsAsync(TestSupport.As(_s.Administrator), new())).Value!;
        var forCustomer = (await requests.GetServiceRequestsAsync(TestSupport.As(_s.Customer), new())).Value!;

        var row = Assert.Single(forAdministrator.Items);
        Assert.Equal(2, row.OfferCount);
        Assert.Equal(_s.Start, row.AppointmentStartUtc);
        Assert.Equal(0, Assert.Single(forCustomer.Items).OfferCount);
        Assert.Null(forCustomer.Items[0].AppointmentStartUtc);
    }

    [Fact]
    public async Task Profile_ShowsAverageResponseTime_AndIsFoundByCityName()
    {
        var profiles = new TradespersonProfileService(_ctx);
        var customer = TestSupport.As(_s.Customer);

        var before = (await profiles.GetProfileByIdAsync(customer, _s.Profile.Id)).Value!;
        var offer = _s.AddOffer();
        offer.CreatedAtUtc = _s.Request.CreatedAtUtc.AddHours(3);
        await _ctx.SaveChangesAsync();
        var after = (await profiles.GetProfileByIdAsync(customer, _s.Profile.Id)).Value!;
        var byCity = (await profiles.GetProfilesAsync(TestSupport.As(_s.Administrator), new() { Name = _s.City.Name })).Value!;

        Assert.Null(before.AverageResponseHours);
        Assert.Equal(3, after.AverageResponseHours!.Value, 3);
        Assert.Equal(_s.Profile.Id, Assert.Single(byCity.Items).Id);
    }
}
