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

public sealed record BookingDates(string Checkin, string Checkout);

public sealed record CreatedBooking(int Bookingid, Booking Booking);

public sealed record BookingId(int Bookingid);

public sealed record AuthResponse(string? Token, string? Reason);
