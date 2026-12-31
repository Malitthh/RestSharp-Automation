using RestSharpAutomation.Models;

namespace RestSharpAutomation.TestData;

public static class BookingData
{
    // Far enough ahead that no other user's booking is likely to share the dates.
    public static readonly DateOnly Checkin = DateOnly.FromDateTime(DateTime.UtcNow).AddYears(3);

    /// <summary>A valid booking. The last name is unique, so a test only ever finds its own data.</summary>
    public static Booking Valid() => new()
    {
        Firstname = "Practice",
        Lastname = $"Guest-{Guid.NewGuid():N}",
        Totalprice = 250,
        Depositpaid = true,
        Bookingdates = BookingDates.From(Checkin, nights: 4),
        Additionalneeds = "Breakfast",
    };
}
