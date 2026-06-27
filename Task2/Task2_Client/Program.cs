using System.Net.Http;

// The console application calls the SumSquares Web API action,
// receives the response, and prints it.

// Base URL of the running Task2_Api project (http profile).
const string apiUrl = "http://localhost:5288/api/math/SumSquares";

Console.Write("Enter first number:  ");
var aText = Console.ReadLine();

Console.Write("Enter second number: ");
var bText = Console.ReadLine();

using var client = new HttpClient();

// Submit the two numbers as x-www-form-urlencoded data.
var content = new FormUrlEncodedContent(new Dictionary<string, string>
{
    ["a"] = aText ?? "0",
    ["b"] = bText ?? "0",
});

try
{
    var response = await client.PostAsync(apiUrl, content);
    response.EnsureSuccessStatusCode();

    var body = await response.Content.ReadAsStringAsync();
    Console.WriteLine();
    Console.WriteLine("Response from server:");
    Console.WriteLine(body);
}
catch (Exception ex)
{
    Console.WriteLine($"Request failed: {ex.Message}");
    Console.WriteLine("Make sure the Task2_Api project is running (dotnet run) first.");
}
