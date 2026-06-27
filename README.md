# .NET Final Exam

Four independent ASP.NET Core projects, one folder per task. Requires the .NET 10 SDK.

## Task 1 — Authentication (ASP.NET Core MVC)
Folder: `Task1`

In-memory `Dictionary<string,string>` of username → password. `AccountController` has
`Register` (GET form + POST that validates against the dictionary and signs the user in with a
cookie, redirecting to `Home/Index`) and `Unregister` (signs out, redirects to `Register`).

```bash
cd Task1
dotnet run
```
Seeded users: `admin` / `admin123`, `luka` / `password`.

## Task 2 — SumSquares Web API + console client
Folder: `Task2`

- `Task2_Api`: `MathController.SumSquares` accepts `x-www-form-urlencoded` POST (`a`, `b`) and
  returns the sum of the squares as JSON.
- `Task2_Client`: console app that posts two numbers and prints the response.

```bash
# Terminal 1
cd Task2/Task2_Api
dotnet run            # listens on http://localhost:5288

# Terminal 2
cd Task2/Task2_Client
dotnet run
```

## Task 3 — RaisingToPower with AJAX (ASP.NET Core MVC)
Folder: `Task3`

`HomeController.RaisingToPower(double number, int power)` returns the power plus inputs as JSON.
The `Index` view sends both numbers via an AJAX GET request and displays the result.

```bash
cd Task3
dotnet run
```

## Task 4 — WebSocket reverse-text chat
Folder: `Task4`

`HomeController.Chat` accepts a WebSocket connection, reverses each received message, and sends it
back. The `Index` view connects via WebSocket, sends typed text, and shows the reversed reply.

```bash
cd Task4
dotnet run
```
