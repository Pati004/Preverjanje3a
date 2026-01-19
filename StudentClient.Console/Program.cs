using StudentClient.ConsoleApp;

Console.WriteLine("=== Student Client ===");
Console.WriteLine("Zaženi najprej REST storitev (StudentService.Rest).");
Console.Write("Base URL REST [http://localhost:5000/]: ");
var baseUrl = (Console.ReadLine() ?? "").Trim();
if (string.IsNullOrWhiteSpace(baseUrl))
    baseUrl = "http://localhost:5000/";

var api = new ApiClient(baseUrl);
var menu = new AppMenu(api);
await menu.RunAsync();
