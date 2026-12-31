using System.Net;
using RestSharpAutomation.Config;
using RestSharpAutomation.Support;
using RestSharpAutomation.TestData;

namespace RestSharpAutomation.Tests;

/// <summary>Only staff with a valid login may change or cancel a booking.</summary>
[Trait("Risk", "R3")]
public sealed class PermissionTests(ApiFixture fixture) : IClassFixture<ApiFixture>
{
    [Fact]
    [Trait("Category", "Smoke")]
    public async Task Correct_login_returns_a_token()
    {
        var response = await fixture.Api.LoginAsync(Settings.Current.Username, Settings.Current.Password);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.False(string.IsNullOrWhiteSpace(response.Data?.Token));
    }

    [Theory]
    [InlineData("admin", "wrong-password")]
    [InlineData("nobody", "password123")]
    [InlineData("ADMIN", "password123")]
    [InlineData("", "")]
    public async Task Wrong_login_returns_no_token(string username, string password)
    {
        var response = await fixture.Api.LoginAsync(username, password);

        Assert.Null(response.Data?.Token);
        Assert.Equal("Bad credentials", response.Data?.Reason);
    }

    [Theory]
    [InlineData("PUT", null)]
    [InlineData("PUT", "not-a-real-token")]
    [InlineData("PATCH", null)]
    [InlineData("PATCH", "not-a-real-token")]
    [InlineData("DELETE", null)]
    [InlineData("DELETE", "not-a-real-token")]
    public async Task Without_a_valid_token_nothing_changes(string method, string? token)
    {
        var (id, booking) = await fixture.CreateBookingAsync();

        var status = method switch
        {
            "PUT" => (await fixture.Api.ReplaceAsync(id, BookingData.Valid(), token)).StatusCode,
            "PATCH" => (await fixture.Api.ChangeAsync(id, new { totalprice = 1 }, token)).StatusCode,
            _ => (await fixture.Api.DeleteAsync(id, token)).StatusCode,
        };

        Assert.Equal(HttpStatusCode.Forbidden, status);
        Assert.Equal(booking, (await fixture.Api.GetAsync(id)).Data);
    }
}
