namespace __SOLUTION__.Infrastructure.FakeExternal;

public class FakeExternalService(HttpClient httpClient)
{
    private HttpClient HttpClient { get; } = httpClient;

    public async Task<string> GetFakeAsync()
    {
        var response = await HttpClient.GetAsync("https://github.com");
        return await response.Content.ReadAsStringAsync();
    }
}
