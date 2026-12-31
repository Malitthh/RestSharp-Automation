# RestSharp-Automation

API tests in C# with [RestSharp](https://restsharp.dev) and [xUnit](https://xunit.net), against [Restful Booker](https://restful-booker.herokuapp.com/apidoc/index.html), a free hotel booking API made for practising. It covers login, create, read, search, update, delete and the cases that must be refused.

## What you need

- [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0). Check it with `dotnet --version`; it should start with `10.`
- [Git](https://git-scm.com/downloads)
- Any editor, for example [Visual Studio Code](https://code.visualstudio.com) with the C# Dev Kit extension

No account or API key is needed.

## Quick start

```bash
git clone https://github.com/Malitthh/RestSharp-Automation.git
cd RestSharp-Automation
dotnet test
```

The first run downloads the packages. You should see 15 tests pass.

To get a report you can open in a browser:

```bash
dotnet test --logger "html;LogFileName=report.html"
```

Open `TestResults/report.html`.

## Project layout

```
Api/BookingApi.cs         one method per endpoint, no checks
Config/settings.json      address, demo login and timeout
Models/Booking.cs         the JSON as C# records
TestData/BookingData.cs   builds a valid booking with a unique name
Tests/ApiFixture.cs       logs in once, deletes what the tests created
Tests/*Tests.cs           the tests
```

The idea: `BookingApi` only sends requests, and the tests decide what is correct. If an address changes, you fix one line.

## Other ways to run

```bash
# only the quick checks
dotnet test --filter "Category=Smoke"

# one class
dotnet test --filter "FullyQualifiedName~AuthTests"

# show each test name
dotnet test --logger "console;verbosity=normal"
```

`BOOKER_BASE_URL` points the tests at another copy of the API without editing a file.

## Add your own test

Put this inside the class in `Tests/BookingTests.cs` and run `dotnet test`:

```csharp
[Fact]
public async Task Booking_without_extras_is_accepted()
{
    var booking = BookingData.Valid() with { Additionalneeds = null };

    var response = await fixture.Api.CreateAsync(booking);

    Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    fixture.DeleteLater(response.Data!.Bookingid);
    Assert.Equal(booking.Lastname, response.Data.Booking.Lastname);
}
```

## Practise

1. Search by `checkin` and `checkout` dates.
2. Send a PUT without a token and prove nothing changed.
3. Create a booking whose checkout is before its checkin. Does the API accept it? Should it?
4. Turn three create tests into one `[Theory]` with different data.
5. Delete the same booking twice. What does the second answer say?

## Good to know about this API

- It is shared and resets often, so tests make their own data and never count on ids that are already there.
- Some answers are unusual on purpose: a wrong login gives 200 with `Bad credentials`, a delete gives 201, and an incomplete booking gives 500 where 400 would be right. These are good bugs to practise reporting.

## Problems

| What you see | What to do |
| --- | --- |
| `No .NET SDKs were found` | Only the runtime is installed. Install the SDK from the link above. |
| Timeouts on the first run | The free server was asleep. Run it again. |
| `An Application Control policy has blocked this file` | Windows Smart App Control blocks programs that were just built. Run the tests on GitHub instead: fork the repo and open the Actions tab. |

## Contributing

Fork the repo, make a branch, add a test, check that `dotnet test` passes, and open a pull request. For questions, [open an issue](https://github.com/Malitthh/RestSharp-Automation/issues).
