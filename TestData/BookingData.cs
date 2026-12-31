using RestSharpAutomation.Models;

namespace RestSharpAutomation.TestData;

public static class BookingData
{
    /// <summary>A valid booking. The last name is unique, so a test only ever finds its own data.</summary>
    public static Booking Valid() => new()
    {
        Firstname = "Practice",
        Lastname = $"Guest-{Guid.NewGuid():N}",
        Totalprice = 250,
        Depositpaid = true,
        Bookingdates = new BookingDates("2027-03-01", "2027-03-05"),
        Additionalneeds = "Breakfast",
    };
}
