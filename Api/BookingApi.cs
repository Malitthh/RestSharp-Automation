using RestSharp;
using RestSharpAutomation.Config;
using RestSharpAutomation.Models;

namespace RestSharpAutomation.Api;

/// <summary>One method per endpoint. Methods return the raw response, so each test decides what is correct.</summary>
public sealed class BookingApi : IDisposable
{
    private readonly RestClient _client;

    public BookingApi(Settings settings)
    {
        _client = new RestClient(new RestClientOptions(settings.BaseUrl)
        {
            Timeout = TimeSpan.FromSeconds(settings.TimeoutSeconds),
        });
        _client.AddDefaultHeader("Accept", "application/json"); // without it this API answers 418
    }

    public Task<RestResponse> PingAsync() =>
        _client.ExecuteAsync(new RestRequest("ping"));

    public Task<RestResponse<AuthResponse>> LoginAsync(string username, string password) =>
        _client.ExecuteAsync<AuthResponse>(
            new RestRequest("auth", Method.Post).AddJsonBody(new { username, password }));

    /// <summary>Takes any object, so a test can also send a body that is wrong on purpose.</summary>
    public Task<RestResponse<CreatedBooking>> CreateAsync(object body) =>
        _client.ExecuteAsync<CreatedBooking>(new RestRequest("booking", Method.Post).AddJsonBody(body));

    public Task<RestResponse<Booking>> GetAsync(int id) =>
        _client.ExecuteAsync<Booking>(ForBooking(id, Method.Get));

    public Task<RestResponse<List<BookingId>>> SearchAsync(params (string Name, string Value)[] filters) =>
        _client.ExecuteAsync<List<BookingId>>(filters.Aggregate(
            new RestRequest("booking"), (request, filter) => request.AddQueryParameter(filter.Name, filter.Value)));

    public Task<RestResponse<Booking>> ReplaceAsync(int id, object body, string? token) =>
        _client.ExecuteAsync<Booking>(WithToken(ForBooking(id, Method.Put).AddJsonBody(body), token));

    public Task<RestResponse<Booking>> ChangeAsync(int id, object changes, string? token) =>
        _client.ExecuteAsync<Booking>(WithToken(ForBooking(id, Method.Patch).AddJsonBody(changes), token));

    public Task<RestResponse> DeleteAsync(int id, string? token) =>
        _client.ExecuteAsync(WithToken(ForBooking(id, Method.Delete), token));

    public void Dispose() => _client.Dispose();

    private static RestRequest ForBooking(int id, Method method) =>
        new RestRequest("booking/{id}", method).AddUrlSegment("id", id);

    private static RestRequest WithToken(RestRequest request, string? token) =>
        token is null ? request : request.AddHeader("Cookie", $"token={token}");
}
