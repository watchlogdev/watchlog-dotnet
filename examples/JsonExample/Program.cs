using Watchlog;

using var client = new WatchlogClient(); // reads WATCHLOG_API_KEY
var response = await client.SearchWatchesAsync(new SearchWatchesParams { Query = "submariner" });
Console.WriteLine(response.Json);
