using System.Net;
using RestSharpAutomation.Config;

namespace RestSharpAutomation.Tests;

public sealed class AuthTests(ApiFixture fixture) : IClassFixture<ApiFixture>
{
    [Fact]
    [Trait("Category", "Smoke")]
    public async Task Api_is_up()
    {
        var response = await fixture.Api.PingAsync();

        Assert.Equal(HttpStatusCode.Created, response.StatusCode); // this API answers /ping with 201
    }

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
    [InlineData("", "")]
    public async Task Wrong_login_returns_no_token(string username, string password)
    {
        var response = await fixture.Api.LoginAsync(username, password);

        // The API answers 200 here, not 401, so the body is what proves the login was refused.
        Assert.Null(response.Data?.Token);
        Assert.Equal("Bad credentials", response.Data?.Reason);
    }
}
