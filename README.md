# SurveyBasket

An ASP.NET Core API for managing polls. Give a poll a date range, save it as a draft, then publish it when it’s ready. The dates and the publication flag are separate. Sending the publish request twice puts the poll back in its original state.

## From draft to published

These requests used a fresh SQL Server database and a local Identity account. For a new checkout, start with the local setup below.

Send JSON to `POST /Auth/login` with `email` and `password`. Copy `accessToken` from the `200 OK` response into the bearer header.

```http
POST /api/Polls HTTP/1.1
Host: localhost:5246
Authorization: Bearer <accessToken>
Content-Type: application/json

{
  "title": "Friday demo slot",
  "summary": "Choose a time for the project demo.",
  "startsAt": "2035-06-01",
  "endsAt": "2035-06-08"
}
```

The API returned `201 Created` with `id: 1` and `isPublished: false`. Use the ID from your response and a new title on each run. The database enforces unique titles.

| Try next with the same bearer token | Observed result |
| --- | --- |
| Repeat the POST with title `Second demo` and both dates set to `2035-06-01` | `400 Bad Request` |
| `PUT /api/Polls/1/toggle-publish` with no body | `204 No Content` |
| `GET /api/Polls/1` | `200 OK` with `isPublished: true` |
| Toggle a missing ID | `400 Bad Request` |

`GET /api/Polls` without a bearer token returned `401`. To rotate tokens, send `POST /Auth/refresh` with the access token in `token` and its paired `refreshToken`. Use the new pair returned on success.

## Where the decision happens

1. [PollsController](SurveyBasket.Api/Controllers/PollsController.cs) requires authorization and builds the creation response with a link to the new poll.
2. The [validator for PollRequest](SurveyBasket.Api/Contracts/Authentication/LoginRequestValidator.cs) checks a 3–100 character title, a 3–1500 character summary, a start no earlier than today and an end strictly after the start. Look at the generic type in this file.
3. [PollService](SurveyBasket.Api/Services/PollService.cs) looks up the ID before toggling `IsPublished`. A missing poll returns a failure before any write. Since this operation inverts the flag, check the current state before retrying a request.
4. [ApplicationDbContext](SurveyBasket.Api/Persistence/ApplicationDbContext.cs) records the acting user when EF Core saves a change.

## Run locally

Use the .NET 10 SDK, `dotnet-ef` 10 and a disposable SQL Server database. The PowerShell 7.3+ example assumes Windows with SQL Server Express LocalDB. Run it at the repository root. For another SQL Server instance, substitute its local connection string. Keep the spelling `DefualtConnection`.

```powershell
$env:ConnectionStrings__DefualtConnection = 'Server=(localdb)\MSSQLLocalDB;Database=SurveyBasketDemo;Integrated Security=True;TrustServerCertificate=True'
$env:JWT__Key = [Convert]::ToBase64String([Security.Cryptography.RandomNumberGenerator]::GetBytes(48))
$env:JWT__Issuer = 'polls-local'
$env:JWT__Audience = 'polls-client'
$env:JWT__ExpireMinutes = '30'
$env:AllowedOrigins__0 = 'http://localhost:5246'
dotnet build SurveyBasket.Api
dotnet ef database update --project SurveyBasket.Api
```

If you need the EF tool, run `dotnet tool install --global dotnet-ef --version "10.*"` first.

### Create one local test account

The API has login and refresh endpoints, with no registration route or seeded login. For a fresh database, save this temporary .NET 10 file as `Provision.cs` next to the `SurveyBasket.Api` directory, outside the project. It uses the same Identity service as the API.

```csharp
#:property PublishAot=false
#:project ./SurveyBasket.Api/SurveyBasket.Api.csproj
#:sdk Microsoft.NET.Sdk.Web
using Microsoft.AspNetCore.Identity;
using SurveyBasket.Api;
using SurveyBasket.Api.Entities;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddDependencies(builder.Configuration);
using var app = builder.Build();
using var scope = app.Services.CreateScope();
var users = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
var email = "polls@example.test";
var result = await users.CreateAsync(new ApplicationUser {
    UserName = email, Email = email, FirstName = "Sam", LastName = "Test"
}, Environment.GetEnvironmentVariable("DEMO_PASSWORD")!);
Console.WriteLine(result.Succeeded ? "Created" : string.Join(", ", result.Errors.Select(e => e.Code)));
```

In the same shell, set a disposable password, run the helper once and check that it prints `Created`. Use `polls@example.test` and the value you chose for login. Leave the helper out of version control.

```powershell
$env:DEMO_PASSWORD = Read-Host -MaskInput 'Local test password (include upper, lower, digit and punctuation)'
dotnet run --file Provision.cs
dotnet run --project SurveyBasket.Api --launch-profile http
```

Open [Swagger UI](http://localhost:5246/swagger) in Development or request `GET http://localhost:5246/api/Polls` to check for the authentication challenge. Use loopback only for this HTTP example.

[MIT license](LICENSE.txt)
