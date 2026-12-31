# Test strategy

What we test in the hotel booking API, why, and what we leave out.

## Who depends on it

- **A guest** books a room. They need the booking to be saved exactly as they sent it.
- **The front desk** finds, changes and cancels bookings. They need the right booking, and nobody else may touch it.
- **Other systems**, such as a website or an app, read the answers. They break when a field changes.

## Risks

We start from what could hurt these people, then choose tests. High risks get more tests.

| Risk | What could go wrong | How bad | Tests |
| --- | --- | --- | --- |
| R1 | A booking is lost or saved with different details | High | `LifecycleTests`: create, special characters, optional extras |
| R2 | A change or cancellation is lost, or changes too much | High | `LifecycleTests`: PUT, PATCH, DELETE |
| R3 | Someone without a login changes a booking | High | `PermissionTests`: every method, without and with a false token |
| R4 | The front desk cannot find a guest, or finds the wrong one | Medium | `SearchTests` |
| R5 | Wrong data is accepted, such as a stay that ends before it starts | High | `ValidationTests` |
| R6 | An answer changes shape and breaks other systems | Medium | `ContractTests`: strict reading of the JSON |
| R7 | The API is down or too slow to use | Medium | `ContractTests`: median of five calls under 3 seconds |

Every test carries its risk as a label, so you can run one risk: `dotnet test --filter "Risk=R3"`.
`RepoRulesTests` fails if a test has no risk or a risk has no test.

## Techniques, each with one example

| Technique | Plain meaning | Example here |
| --- | --- | --- |
| Equivalence classes | Test one value from each group that behaves the same | Wrong password, unknown user, empty login |
| Boundary values | Test at the edge, because that is where bugs sit | A stay of 1 night, 0 days from the search date |
| Decision table | Test each combination of conditions | PUT, PATCH, DELETE × no token, false token |
| State change | Do something, then check the state after it | Delete, then the booking is gone from get and search |
| Contract check | The answer has exactly the agreed fields and types | `Contract.Read<Booking>` |
| Error guessing | Try what usually goes wrong | Quotes, `<`, `&` and Sinhala letters in a name |

## Known issues in the API

These are real faults, written the way you would report them. Each has a test that says what *should* happen.
The test passes while the fault is there and fails when it is fixed. See `Support/KnownIssue.cs`.

| Id | What we did | What happened | What should happen |
| --- | --- | --- | --- |
| BOOK-1 | Booked with checkout 4 days before checkin | 200, saved | 400, not saved |
| BOOK-2 | Booked with a price of -5 | 200, saved | 400, not saved |
| BOOK-3 | Booked with checkin `not-a-date` | 200, saved as `0NaN-aN-aN` | 400, not saved |
| BOOK-4 | Booked with only a first name | 500, server error | 400, with the missing fields |
| BOOK-5 | Sent `"false"` as text for the deposit | 200, saved as paid (`true`) | 400, or saved as `false` |
| BOOK-6 | Searched from the exact checkin day | The booking is not in the list | It is in the list; the API docs say "greater than or equal" |
| BOOK-7 | Booked with a price of 10.75 | 200, saved as 10 | Saved as 10.75, or 400 |

BOOK-5 and BOOK-7 are the ones to fix first: the guest's money is wrong and nobody gets an error.

Some answers are odd but do no harm, so they are not on the list: a wrong login gives 200 with a reason, and a
delete gives 201. Tests check the result of these, not the exact number.

## What we do not test, and why

- **Load.** The API is a free shared server. Sending heavy traffic to it would hurt other people.
- **A list of all bookings.** Everyone writes to it and it resets often, so any count would be luck.
- **Security beyond access control.** That needs permission and other tools.
- **Screens.** This API has none.

## When is it good enough?

- All tests pass, and no new known issue is added without a row in the table above.
- `dotnet format --verify-no-changes` reports nothing.
- A failure is explained before anyone runs the tests again. Running until it is green hides bugs.
