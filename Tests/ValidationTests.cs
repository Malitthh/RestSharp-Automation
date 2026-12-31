using System.Net;
using RestSharpAutomation.Models;
using RestSharpAutomation.Support;
using RestSharpAutomation.TestData;

namespace RestSharpAutomation.Tests;

/// <summary>
/// Wrong input must be refused with 400, and nothing may be saved.
/// This API gets most of it wrong. Each fault is a known issue, described in docs/TEST-STRATEGY.md.
/// </summary>
[Trait("Risk", "R5")]
public sealed class ValidationTests(ApiFixture fixture) : IClassFixture<ApiFixture>
{
    [Theory]
    [InlineData(1)]
    [InlineData(30)]
    public async Task Stay_of_one_night_or_more_is_accepted(int nights)
    {
        var booking = BookingData.Valid() with { Bookingdates = BookingDates.From(BookingData.Checkin, nights) };

        var (id, _) = await fixture.CreateBookingAsync(booking);

        Assert.Equal(booking.Bookingdates, (await fixture.Api.GetAsync(id)).Data?.Bookingdates);
    }

    [Fact]
    public async Task Incomplete_replacement_is_refused_and_changes_nothing()
    {
        var (id, booking) = await fixture.CreateBookingAsync();

        var response = await fixture.Api.ReplaceAsync(id, new { firstname = "Only" }, fixture.Token);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Equal(booking, (await fixture.Api.GetAsync(id)).Data);
    }

    [Fact]
    [Trait("Known", "BOOK-1")]
    public Task Checkout_before_checkin_is_refused() => IsRefusedAsync("BOOK-1",
        BookingData.Valid() with { Bookingdates = BookingDates.From(BookingData.Checkin, nights: -4) });

    [Fact]
    [Trait("Known", "BOOK-2")]
    public Task Negative_price_is_refused() => IsRefusedAsync("BOOK-2", BookingData.Valid() with { Totalprice = -5 });

    [Fact]
    [Trait("Known", "BOOK-3")]
    public Task Text_that_is_not_a_date_is_refused() => IsRefusedAsync("BOOK-3",
        BookingData.Valid() with { Bookingdates = new BookingDates("not-a-date", "2030-01-01") });

    [Fact]
    [Trait("Known", "BOOK-4")]
    public Task Missing_fields_are_refused_politely() => IsRefusedAsync("BOOK-4", new { firstname = "Only" });

    [Fact]
    [Trait("Known", "BOOK-5")]
    public async Task Deposit_sent_as_text_is_not_turned_around() =>
        await KnownIssue.ExpectFailureAsync("BOOK-5", async () =>
        {
            var booking = BookingData.Valid();
            var response = await fixture.SendBookingAsync(new
            {
                booking.Firstname,
                booking.Lastname,
                booking.Totalprice,
                Depositpaid = "false",
                booking.Bookingdates,
            });

            Assert.False(response.Data?.Booking.Depositpaid, "An unpaid deposit was saved as paid");
        });

    [Fact]
    [Trait("Known", "BOOK-7")]
    public async Task Cents_are_not_lost() => await KnownIssue.ExpectFailureAsync("BOOK-7", async () =>
    {
        var booking = BookingData.Valid();
        var response = await fixture.SendBookingAsync(new
        {
            booking.Firstname,
            booking.Lastname,
            Totalprice = 10.75,
            booking.Depositpaid,
            booking.Bookingdates,
        });

        Assert.Contains("10.75", response.Content);
    });

    private Task IsRefusedAsync(string issue, object body) => KnownIssue.ExpectFailureAsync(issue, async () =>
        Assert.Equal(HttpStatusCode.BadRequest, (await fixture.SendBookingAsync(body)).StatusCode));
}
