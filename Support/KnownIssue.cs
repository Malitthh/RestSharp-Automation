using Xunit.Sdk;

namespace RestSharpAutomation.Support;

/// <summary>
/// Runs a check that should pass but does not yet, because the API has a reported fault.
/// The test stays green while the fault is there and turns red when it is fixed,
/// so nobody forgets to turn it back into a normal test.
/// </summary>
public static class KnownIssue
{
    public static async Task ExpectFailureAsync(string id, Func<Task> check)
    {
        try
        {
            await check();
        }
        catch (XunitException)
        {
            return;
        }

        Assert.Fail($"{id} looks fixed. Remove the KnownIssue wrapper and close it in docs/TEST-STRATEGY.md.");
    }
}
