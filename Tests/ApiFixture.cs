using System.Net;
using RestSharpAutomation.Api;
using RestSharpAutomation.Config;
using RestSharpAutomation.Models;
using RestSharpAutomation.TestData;

namespace RestSharpAutomation.Tests;

/// <summary>Logs in once per test class, and deletes every booking its tests created.</summary>
public sealed class ApiFixture : IAsyncLifetime
{
    private readonly List<int> _created = [];

    public BookingApi Api { get; } = new(Settings.Current);
    public string Token { get; private set; } = "";

    public async Task InitializeAsync()
    {
        var login = await Api.LoginAsync(Settings.Current.Username, Settings.Current.Password);
        Token = login.Data?.Token
            ?? throw new InvalidOperationException($"Login failed: {(int)login.StatusCode} {login.ErrorMessage ?? login.Content}");
    }

    public async Task<(int Id, Booking Booking)> CreateBookingAsync()
    {
        var booking = BookingData.Valid();
        var response = await Api.CreateAsync(booking);
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var id = response.Data!.Bookingid;
        DeleteLater(id);
        return (id, booking);
    }

    public void DeleteLater(int id) => _created.Add(id);

    public async Task DisposeAsync()
    {
        foreach (var id in _created)
            await Api.DeleteAsync(id, Token);
        Api.Dispose();
    }
}
