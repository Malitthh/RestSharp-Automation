# Code guide

How we write code here, and why. Each idea points to a place where you can see it.

## The principles

| Principle | In plain words | Where to look |
| --- | --- | --- |
| Single responsibility | One class has one reason to change | `BookingApi` sends, tests judge, `BookingData` builds, `Settings` reads |
| Don't repeat yourself | A fact lives in one place | The `Accept` header is set once, in `BookingApi` |
| Dependency injection | A class is given what it needs | xUnit passes `ApiFixture` into each test class |
| Immutable data | Data does not change after it is made | `Booking` is a `record`; change it with `with { ... }` |
| Independent tests | Any test can run alone, in any order | Each test makes its own booking with a unique name |
| Arrange, act, assert | Prepare, do one thing, check | The blank lines inside every test |
| Fail fast | Stop early with a clear message | `ApiFixture` stops when the login fails |
| Keep it simple | No layer without a job | There is no base test class, because nothing would go in it |

## Weak and better

The weak examples are from the first version of this repo.

### 1. A test must not need another test

```csharp
// weak: reads the id that a different test saved to a file
var existingData = JArray.Parse(File.ReadAllText(responseFilePath));
string objectId = existingData.Last["id"].ToString();
```

```csharp
// better: makes the booking it needs
var (id, booking) = await fixture.CreateBookingAsync();
```

xUnit does not promise an order. The weak test fails when it runs first, and the file fills with old data.

### 2. Check what was saved, not only the status

```csharp
// weak
Assert.Equal(200, (int)response.StatusCode);
Assert.NotNull(content["id"]);
```

```csharp
// better: reads it back and compares every field
Assert.Equal(booking, (await fixture.Api.GetAsync(id)).Data);
```

BOOK-7 answers 200 and has an id, and the price is still wrong. The weak check never sees it.

### 3. Give data a type

```csharp
// weak: a typing mistake is only found when the test runs
var body = @"{ ""name"": ""ASUS"", ""data"": { ""price"": 1599.99 } }";
```

```csharp
// better: the compiler checks the names, and the test shows only what matters
BookingData.Valid() with { Totalprice = -5 }
```

### 4. Say what was wrong

```csharp
// weak
Assert.True(false, "Response data file does not exist.");
```

```csharp
// better
Assert.True(median < SlowestAcceptable, $"Median answer took {median.TotalMilliseconds:F0} ms");
```

A good message lets you understand the failure without starting a debugger.

### 5. Never accept a fault as correct

```csharp
// weak: green today, and it will fail when somebody fixes the API
Assert.Equal(HttpStatusCode.InternalServerError, response.StatusCode);
```

```csharp
// better: says what is right, and names the bug
IsRefusedAsync("BOOK-4", new { firstname = "Only" });
```

## Comments

- At most **2 lines**, or **5** above a class or record.
- At most **120 characters** in any line, code too.
- Write **why**: a limit, a trap, an odd answer. The code already says what it does.
- No history, no `TODO`, no switched-off code. Git remembers the old version.

```csharp
// weak: says what the next line already says
// Test to get all objects

// better: you could not know this from the code
// Far enough ahead that no other user's booking is likely to share the dates.
```

## What checks these rules

| Rule | Checked by |
| --- | --- |
| Comment length, line length, leftovers | `RepoRulesTests`, using `Support/CodeRules.cs` |
| Every test has a risk, every risk has a test | `RepoRulesTests` |
| Layout and style | `dotnet format --verify-no-changes`, using `.editorconfig` |
| No compiler warnings | `TreatWarningsAsErrors` in the project file |

All of them run on GitHub for every pull request. A rule that only lives in a document is soon forgotten.
