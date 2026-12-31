using RestSharpAutomation.Models;
using RestSharpAutomation.Support;
using RestSharpAutomation.TestData;

namespace RestSharpAutomation.Tests;

/// <summary>The front desk finds a guest by name or by date.</summary>
[Trait("Risk", "R4")]
public sealed class SearchTests(ApiFixture fixture) : IClassFixture<ApiFixture>
{
    [Fact]
    public async Task Full_name_finds_only_that_booking()
    {
        var (id, booking) = await fixture.CreateBookingAsync();
        await fixture.CreateBookingAsync();

        var found = await fixture.Api.SearchAsync(("firstname", booking.Firstname), ("lastname", booking.Lastname));

        Assert.Equal(id, Assert.Single(found.Data!).Bookingid);
    }

    [Fact]
    public async Task Unknown_name_gives_an_empty_list()
    {
        var found = await fixture.Api.SearchAsync(("lastname", BookingData.Valid().Lastname));

        Assert.True(found.IsSuccessStatusCode);
        Assert.Empty(found.Data!);
    }

    [Theory]
    [InlineData(-1, true)]
    [InlineData(1, false)]
    public async Task Checkin_filter_finds_later_arrivals(int daysFromCheckin, bool expected)
    {
        var (id, booking) = await fixture.CreateBookingAsync();

        Assert.Equal(expected, (await IdsFromAsync(booking, daysFromCheckin)).Contains(id));
    }

    [Fact]
    [Trait("Known", "BOOK-6")]
    public Task Checkin_filter_includes_the_day_itself() => KnownIssue.ExpectFailureAsync("BOOK-6", async () =>
    {
        var (id, booking) = await fixture.CreateBookingAsync();

        Assert.Contains(id, await IdsFromAsync(booking, daysFromCheckin: 0));
    });

    private async Task<IEnumerable<int>> IdsFromAsync(Booking booking, int daysFromCheckin)
    {
        var from = BookingData.Checkin.AddDays(daysFromCheckin).ToString("yyyy-MM-dd");
        var found = await fixture.Api.SearchAsync(("lastname", booking.Lastname), ("checkin", from));
        return found.Data!.Select(item => item.Bookingid);
    }
}
