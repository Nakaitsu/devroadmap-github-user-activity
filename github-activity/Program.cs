using github_activity;
using System.Net.Http.Json;
using System.Text.Json;


try
{
    if (args.Length == 1 && args[0].Trim() != string.Empty)
    {
        HttpClient httpClient = new HttpClient()
        {
            BaseAddress = new Uri("https://api.github.com")
        };

        httpClient.DefaultRequestHeaders.Add("User-Agent", "CLI-application");

        var eventUrl = $"users/{args[0]}/events";

        var githubActivity = await httpClient.GetFromJsonAsync<List<GithubEventDto>>(
            requestUri: eventUrl,
            options: new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });

        if(githubActivity.Count == 0)
        {
            Console.WriteLine("No recent activities!");
            return;
        }

        foreach (var action in githubActivity)
        {
            string eventDescriptionWithoutSufix = action.Type.Substring(0, action.Type.Length - "Event".Length);
            Console.WriteLine($"{eventDescriptionWithoutSufix} - {action.Repo.Name} ({action.Repo.Url})");
        }
    }
    else
        Console.WriteLine("You must provide a valid username as argument!");
}
catch (Exception ex)
{
    Console.WriteLine($"Something went wrong! {ex.Message}");
}