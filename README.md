# RestSharp-Automation

Tests for a hotel booking API, written in C# with [RestSharp](https://restsharp.dev) and [xUnit](https://xunit.net).

The API is [Restful Booker](https://restful-booker.herokuapp.com/apidoc/index.html), a free one made for practising. Guests book rooms with it and the front desk changes and cancels bookings. If it saves the wrong dates or the wrong price, a real person has no room or pays too much. These tests look for exactly that, and they have found seven faults so far.

## What you need

- [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0). Check it with `dotnet --version`; it should start with `10.`
- [Git](https://git-scm.com/downloads)
- An editor, for example [Visual Studio Code](https://code.visualstudio.com) with the C# Dev Kit extension

No account or API key is needed.

## Quick start

```bash
git clone https://github.com/Malitthh/RestSharp-Automation.git
cd RestSharp-Automation
dotnet test
```

The first run downloads the packages. You should see **44 tests pass**. The API really has faults, and seven of the tests are there to watch them; [the strategy](docs/TEST-STRATEGY.md#known-issues-in-the-api) lists them.

For a report you can open in a browser:

```bash
dotnet test --logger "html;LogFileName=report.html"
```

Open `TestResults/report.html`.

## Use the API by hand first

You cannot test what you do not know. Spend ten minutes here before reading code. These commands work in Git Bash, macOS and Linux.

1. Ask if it is awake: `curl -i https://restful-booker.herokuapp.com/ping`
2. Book a room, and note the `bookingid` in the answer:

   ```bash
   curl https://restful-booker.herokuapp.com/booking -H "Content-Type: application/json" -H "Accept: application/json" -d '{"firstname":"Sam","lastname":"Perera","totalprice":120,"depositpaid":true,"bookingdates":{"checkin":"2030-01-01","checkout":"2030-01-03"}}'
   ```

3. Read it back: `curl https://restful-booker.herokuapp.com/booking/ID -H "Accept: application/json"`
4. Send step 2 again with `"checkout":"2029-01-01"`. The guest leaves before they arrive. Is it accepted?
5. Send it with `"totalprice":10.75`. What price comes back?
6. Try to delete your booking without logging in: `curl -i -X DELETE https://restful-booker.herokuapp.com/booking/ID`

For each answer ask: *is this right for the guest?* That question is the job. The code only asks it faster.

## How it is laid out

```
Api/BookingApi.cs           how to call the API: one method per endpoint, no checks
Config/settings.json        address, demo login and timeout
Models/Booking.cs           the JSON as C# records, and the strict contract reader
TestData/BookingData.cs     builds a valid booking with a unique name
Support/ApiFixture.cs       logs in once, deletes what the tests created
Support/KnownIssue.cs       marks a reported fault
Support/CodeRules.cs        the writing rules, as code
Tests/LifecycleTests.cs     book, read, change, cancel
Tests/PermissionTests.cs    who may change a booking
Tests/SearchTests.cs        finding a guest
Tests/ValidationTests.cs    wrong input
Tests/ContractTests.cs      shape and speed of the answers
Tests/RepoRulesTests.cs     the repo checks itself
```

`BookingApi` knows *how* to ask. The tests know *what is right*. When an address changes, you fix one line and no test.

## Commands

```bash
# a quick check: is the API alive and does the main path work?
dotnet test --filter "Category=Smoke"

# one risk, for example access control
dotnet test --filter "Risk=R3"

# only the known faults
dotnet test --filter "Known~BOOK"

# only the writing rules; needs no internet
dotnet test --filter "Category=Rules"

# before a pull request
dotnet format --verify-no-changes
dotnet test
```

`BOOKER_BASE_URL` points the tests at another copy of the API without editing a file.

## Write your first test

Question: *can a guest change their name after booking?* Put this inside the class in `Tests/LifecycleTests.cs`:

```csharp
[Fact]
[Trait("Risk", "R2")]
public async Task Guest_can_correct_their_first_name()
{
    var (id, booking) = await fixture.CreateBookingAsync();

    await fixture.Api.ChangeAsync(id, new { firstname = "Corrected" }, fixture.Token);

    Assert.Equal(booking with { Firstname = "Corrected" }, (await fixture.Api.GetAsync(id)).Data);
}
```

Run it alone:

```bash
dotnet test --filter "FullyQualifiedName~Guest_can_correct"
```

Then **make it fail on purpose**: change one `"Corrected"` to `"Wrong"` and run it again. A test you have never seen fail may be checking nothing.

## Practise, from easy to hard

| Task | It is good when |
| --- | --- |
| 1. Search by last name only | It finds your booking and nothing else |
| 2. Cancel the same booking twice | You decided what the second answer *should* be before you looked |
| 3. Book for 0 nights | You wrote down whether a hotel should allow it, and why. If not, it is a known issue with a row in the table |
| 4. Send a price as text, `"abc"` | You found what is saved, and wrote a short bug report |
| 5. Read a booking as XML | The new method is in `BookingApi`, and the test does not build a request |
| 6. Make the tests run against your own copy | [Restful Booker is open source](https://github.com/mwinteringham/restful-booker). Start it with Docker, set `BOOKER_BASE_URL`, and fix BOOK-1 yourself. Its test should turn red to tell you |

## Read next

- [Test strategy](docs/TEST-STRATEGY.md): the risks, the techniques, the faults we found, and what we leave out
- [Code guide](docs/CODE-GUIDE.md): the principles, weak and better code side by side, and the comment rule

## Problems

| What you see | What to do |
| --- | --- |
| `No .NET SDKs were found` | Only the runtime is installed. Install the SDK from the link above. |
| Timeouts on the first run | The free server was asleep. Run it again. |
| `An Application Control policy has blocked this file` | Windows Smart App Control blocks programs that were just built. Run the tests on GitHub instead: fork the repo and open the Actions tab. |
| `BOOK-… looks fixed` | Good news. Remove the `KnownIssue` wrapper and the row in the strategy. |

## Contributing

Fork the repo, make a branch, add a test, run the two commands under "before a pull request", and open a pull request. For questions, [open an issue](https://github.com/Malitthh/RestSharp-Automation/issues).
