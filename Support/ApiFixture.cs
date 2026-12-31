using System.Net;
using RestSharp;
using RestSharpAutomation.Api;
using RestSharpAutomation.Config;
using RestSharpAutomation.Models;
using RestSharpAutomation.TestData;

namespace RestSharpAutomation.Support;

/// <summary>Logs in once per test class, and deletes every booking its tests created.</summary>
public sealed class ApiFixture : IAsyncLifetime
{
    private readonly List<int> _created = [];

    public BookingApi Api { get; } = new(Settings.Current);
    public string Token { get; private set; } = "";

    public async Task InitializeAsync()
    {
        var login = await Api.LoginAsync(Settings.Current.Username, Settings.Current.Password);
        Token = login.Data?.Token ?? throw new InvalidOperationException(
            $"Login failed: {(int)login.StatusCode} {login.ErrorMessage ?? login.Content}");
    }

    /// <summary>Sends a booking and remembers its id for the clean-up, also when it should have been refused.</summary>
    public async Task<RestResponse<CreatedBooking>> SendBookingAsync(object body)
    {
        var response = await Api.CreateAsync(body);
        if (response.Data is { } created)
            _created.Add(created.Bookingid);
        return response;
    }

    /// <summary>The starting point for tests that need a saved booking.</summary>
    public async Task<(int Id, Booking Booking)> CreateBookingAsync(Booking? booking = null)
    {
        booking ??= BookingData.Valid();
        var response = await SendBookingAsync(booking);
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        return (response.Data!.Bookingid, booking);
    }

    public async Task DisposeAsync()
    {
        foreach (var id in _created)
            await Api.DeleteAsync(id, Token);
        Api.Dispose();
    }
}
