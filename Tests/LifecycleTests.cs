using System.Net;
using RestSharpAutomation.Support;
using RestSharpAutomation.TestData;

namespace RestSharpAutomation.Tests;

/// <summary>What a guest and the front desk do with one booking, from first to last.</summary>
public sealed class LifecycleTests(ApiFixture fixture) : IClassFixture<ApiFixture>
{
    [Fact]
    [Trait("Risk", "R1")]
    [Trait("Category", "Smoke")]
    public async Task New_booking_is_saved_exactly_as_sent()
    {
        var (id, booking) = await fixture.CreateBookingAsync();

        var saved = await fixture.Api.GetAsync(id);

        Assert.Equal(HttpStatusCode.OK, saved.StatusCode);
        Assert.Equal(booking, saved.Data);
    }

    [Theory]
    [Trait("Risk", "R1")]
    [InlineData("Zoë", "Late arrival: 23:30")]
    [InlineData("මලිත්", "සිංහල")]
    [InlineData("O'Brien", "Room \"5\" & <quiet>")]
    public async Task Names_and_notes_keep_every_character(string firstname, string needs)
    {
        var (id, booking) = await fixture.CreateBookingAsync(
            BookingData.Valid() with { Firstname = firstname, Additionalneeds = needs });

        Assert.Equal(booking, (await fixture.Api.GetAsync(id)).Data);
    }

    [Fact]
    [Trait("Risk", "R1")]
    public async Task Extras_are_optional()
    {
        var (id, booking) = await fixture.CreateBookingAsync(BookingData.Valid() with { Additionalneeds = null });

        Assert.Equal(booking.Lastname, (await fixture.Api.GetAsync(id)).Data?.Lastname);
    }

    [Fact]
    [Trait("Risk", "R2")]
    public async Task Put_replaces_the_whole_booking()
    {
        var (id, _) = await fixture.CreateBookingAsync();
        var replacement = BookingData.Valid() with { Totalprice = 999, Depositpaid = false };

        var response = await fixture.Api.ReplaceAsync(id, replacement, fixture.Token);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(replacement, (await fixture.Api.GetAsync(id)).Data);
    }

    [Fact]
    [Trait("Risk", "R2")]
    public async Task Patch_changes_only_the_field_that_was_sent()
    {
        var (id, booking) = await fixture.CreateBookingAsync();

        var response = await fixture.Api.ChangeAsync(id, new { totalprice = 75 }, fixture.Token);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(booking with { Totalprice = 75 }, (await fixture.Api.GetAsync(id)).Data);
    }

    [Fact]
    [Trait("Risk", "R2")]
    public async Task Cancelled_booking_is_gone_everywhere()
    {
        var (id, booking) = await fixture.CreateBookingAsync();

        var response = await fixture.Api.DeleteAsync(id, fixture.Token);

        Assert.True(response.IsSuccessStatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await fixture.Api.GetAsync(id)).StatusCode);
        Assert.Empty((await fixture.Api.SearchAsync(("lastname", booking.Lastname))).Data!);
    }
}
