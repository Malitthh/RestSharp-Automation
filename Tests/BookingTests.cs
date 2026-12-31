using System.Net;
using RestSharpAutomation.TestData;

namespace RestSharpAutomation.Tests;

public sealed class BookingTests(ApiFixture fixture) : IClassFixture<ApiFixture>
{
    [Fact]
    [Trait("Category", "Smoke")]
    public async Task Create_returns_the_booking_with_an_id()
    {
        var booking = BookingData.Valid();

        var response = await fixture.Api.CreateAsync(booking);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        fixture.DeleteLater(response.Data!.Bookingid);
        Assert.True(response.Data.Bookingid > 0);
        Assert.Equal(booking, response.Data.Booking);
    }

    [Fact]
    public async Task Get_returns_what_was_created()
    {
        var (id, booking) = await fixture.CreateBookingAsync();

        var response = await fixture.Api.GetAsync(id);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(booking, response.Data);
    }

    [Fact]
    public async Task Search_by_name_finds_only_that_booking()
    {
        var (id, booking) = await fixture.CreateBookingAsync();

        var response = await fixture.Api.FindByNameAsync(booking.Firstname, booking.Lastname);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(id, Assert.Single(response.Data!).Bookingid);
    }

    [Fact]
    public async Task Put_replaces_the_whole_booking()
    {
        var (id, _) = await fixture.CreateBookingAsync();
        var replacement = BookingData.Valid() with { Totalprice = 999, Depositpaid = false };

        var response = await fixture.Api.ReplaceAsync(id, replacement, fixture.Token);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(replacement, (await fixture.Api.GetAsync(id)).Data);
    }

    [Fact]
    public async Task Patch_changes_only_the_field_that_was_sent()
    {
        var (id, booking) = await fixture.CreateBookingAsync();

        var response = await fixture.Api.ChangeAsync(id, new { totalprice = 75 }, fixture.Token);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(booking with { Totalprice = 75 }, (await fixture.Api.GetAsync(id)).Data);
    }

    [Fact]
    public async Task Deleted_booking_cannot_be_found()
    {
        var (id, _) = await fixture.CreateBookingAsync();

        var response = await fixture.Api.DeleteAsync(id, fixture.Token);

        Assert.Equal(HttpStatusCode.Created, response.StatusCode); // this API answers a delete with 201
        Assert.Equal(HttpStatusCode.NotFound, (await fixture.Api.GetAsync(id)).StatusCode);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("not-a-real-token")]
    public async Task Change_without_a_valid_token_is_refused(string? token)
    {
        var (id, booking) = await fixture.CreateBookingAsync();

        var response = await fixture.Api.ChangeAsync(id, new { totalprice = 1 }, token);

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
        Assert.Equal(booking, (await fixture.Api.GetAsync(id)).Data);
    }

    [Fact]
    public async Task Delete_without_a_token_is_refused()
    {
        var (id, booking) = await fixture.CreateBookingAsync();

        var response = await fixture.Api.DeleteAsync(id, token: null);

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
        Assert.Equal(booking, (await fixture.Api.GetAsync(id)).Data);
    }

    [Fact]
    public async Task Incomplete_booking_is_not_created()
    {
        var response = await fixture.Api.CreateAsync(new { firstname = "OnlyAFirstName" });

        Assert.False(response.IsSuccessStatusCode, $"Accepted an incomplete booking: {response.Content}");
        Assert.Null(response.Data);
    }
}
