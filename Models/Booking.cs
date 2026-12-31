using System.Text.Json;
using System.Text.Json.Serialization;

namespace RestSharpAutomation.Models;

// Property names match the API's JSON, which is all lower case.
public sealed record Booking
{
    public required string Firstname { get; init; }
    public required string Lastname { get; init; }
    public required int Totalprice { get; init; }
    public required bool Depositpaid { get; init; }
    public required BookingDates Bookingdates { get; init; }
    public string? Additionalneeds { get; init; }
}

public sealed record BookingDates(string Checkin, string Checkout)
{
    public static BookingDates From(DateOnly checkin, int nights) =>
        new(checkin.ToString("yyyy-MM-dd"), checkin.AddDays(nights).ToString("yyyy-MM-dd"));
}

public sealed record CreatedBooking(int Bookingid, Booking Booking);

public sealed record BookingId(int Bookingid);

public sealed record AuthResponse(string? Token, string? Reason);

/// <summary>Reads JSON as a contract: a missing field, an extra field or a wrong type is an error.</summary>
public static class Contract
{
    private static readonly JsonSerializerOptions Strict = new(JsonSerializerDefaults.Web)
    {
        UnmappedMemberHandling = JsonUnmappedMemberHandling.Disallow,
        RespectRequiredConstructorParameters = true,
        RespectNullableAnnotations = true,
        NumberHandling = JsonNumberHandling.Strict,
    };

    public static T Read<T>(string? json) => JsonSerializer.Deserialize<T>(json ?? "", Strict)!;
}
