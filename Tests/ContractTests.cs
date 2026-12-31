using System.Diagnostics;
using RestSharpAutomation.Models;
using RestSharpAutomation.Support;

namespace RestSharpAutomation.Tests;

/// <summary>Other systems read these answers, so their shape and speed are promises too.</summary>
public sealed class ContractTests(ApiFixture fixture) : IClassFixture<ApiFixture>
{
    private const int Samples = 5;
    private static readonly TimeSpan SlowestAcceptable = TimeSpan.FromSeconds(3);

    [Fact]
    [Trait("Risk", "R6")]
    public async Task Answers_have_exactly_the_agreed_fields()
    {
        var (id, booking) = await fixture.CreateBookingAsync();

        var one = await fixture.Api.GetAsync(id);
        var found = await fixture.Api.SearchAsync(("lastname", booking.Lastname));

        Assert.Equal(booking, Contract.Read<Booking>(one.Content));
        Assert.Equal(id, Assert.Single(Contract.Read<List<BookingId>>(found.Content)).Bookingid);
        Assert.StartsWith("application/json", one.ContentType);
    }

    [Theory]
    [Trait("Risk", "R6")]
    [InlineData("""{ "bookingid": 1, "surprise": true }""")]
    [InlineData("""{ "bookingid": "1" }""")]
    [InlineData("{}")]
    public void Contract_check_notices_a_changed_answer(string changed) =>
        Assert.Throws<System.Text.Json.JsonException>(() => Contract.Read<BookingId>(changed));

    [Fact]
    [Trait("Risk", "R7")]
    [Trait("Category", "Smoke")]
    public async Task Api_is_up_and_usually_fast_enough()
    {
        var times = new List<TimeSpan>();
        for (var i = 0; i < Samples; i++)
        {
            var watch = Stopwatch.StartNew();
            Assert.True((await fixture.Api.PingAsync()).IsSuccessStatusCode);
            times.Add(watch.Elapsed);
        }

        // The middle value, because one slow answer from a free server proves nothing.
        var median = times.Order().ElementAt(Samples / 2);
        Assert.True(median < SlowestAcceptable, $"Median answer took {median.TotalMilliseconds:F0} ms");
    }
}
