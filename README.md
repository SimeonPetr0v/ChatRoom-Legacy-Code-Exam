# ChatRoom Legacy Code Exam

**Student:** Simeon Petrov · **Class:** _<your class>_

A refactored version of the SoftUni ChatRoom exam skeleton. It provides
registration, login, chat rooms, messages and room-membership management.
The original exam instructions are in [docs/05.Working-with-Legacy-Code-Exam.docx](docs/05.Working-with-Legacy-Code-Exam.docx).

## Requirements

- **.NET 10 SDK** (built and tested with SDK 10.0.401)
- **SQL Server Express LocalDB** (installed with Visual Studio) or another SQL Server instance.
  The tests do **not** need SQL Server.

## Local database setup

The default connection string in `ChatRoom.WebApp/appsettings.json` is:

```text
Server=(localdb)\mssqllocaldb;Database=ChatRoom;Trusted_Connection=True;MultipleActiveResultSets=true
```

The database is created and seeded automatically when the application starts.
To use another SQL Server instance, override the connection string without
editing the committed file, for example with user secrets:

```text
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "<connection string>" --project ChatRoom.WebApp
```

If an old `ChatRoom` database exists from the .NET 6 version, drop it so it is
recreated with the current seed (`sqllocaldb` / SQL Server Object Explorer).

## Run and test

From the solution directory:

```text
dotnet restore ChatRoom.sln
dotnet build ChatRoom.sln
dotnet test ChatRoom.sln
dotnet run --project ChatRoom.WebApp
```

The launch profile serves `https://localhost:13369` and `http://localhost:13370`.

Demonstration accounts (username = password): `guest`, `guest2`, `maria`.

## What changed

### Framework upgrade

- All five projects target **net10.0**. Shared settings (target framework,
  nullable reference types, implicit usings) live in `Directory.Build.props`.
- Package versions are managed centrally in `Directory.Packages.props`.
  All EF Core / ASP.NET Core packages are aligned on **10.0.16**
  (previously a mix of 6.0.11 and 7.0.0 for InMemory).
- Removed obsolete or unused packages: `Microsoft.AspNetCore.Identity 2.2.0`,
  `Microsoft.AspNetCore.Mvc.Razor.RuntimeCompilation`,
  `Microsoft.VisualStudio.Web.CodeGeneration.Design`,
  `Microsoft.EntityFrameworkCore.Tools`, `Moq`, and the unused `AddHttpClient()` registration.
- Test packages: NUnit 4.6, NUnit3TestAdapter 6.4, Microsoft.NET.Test.Sdk 18.13.
- The Identity validation scripts now load from the app's own `wwwroot/lib`
  (the Identity UI path and the retired `ajax.aspnetcdn.com` CDN no longer work).

### Service layer

- Controllers no longer touch `ApplicationDbContext`; they use
  `IChatService`, `IHomeService`, `IMessageService` and `IUserService`,
  registered with `services.AddChatRoomServices()`.
- Service output models live in `ChatRoom.Services/Models/*`. Request/form
  models with validation attributes stay in `ChatRoom.WebApp/Models/*`.
- Services return a `ServiceResult` / `ServiceResult<T>` with a status
  (`Success`, `NotFound`, `Forbidden`, `Invalid`). Authorization (owner or
  member checks) is enforced in the services; controllers only map results to
  HTTP responses (`404`, `401`, or a redirect with an error message).
- All database access is asynchronous (`ToListAsync`, `FirstOrDefaultAsync`,
  `SaveChangesAsync`, ...), and the async calls are awaited all the way up to
  the controller actions. There is no `.Result`, `.Wait()` or `Task.Run`.

### Bugs and poor decisions fixed

- `ApplicationDbContext` called `Database.EnsureCreated()` in its constructor,
  i.e. on every request. The database is now created once at startup.
- Any logged-in user could post a message to any room, even one they were not a
  member of. Messages are now only accepted from room members.
- Antiforgery tokens are now validated for every POST action (global filter).
- Room details used `Users.Find(...)` inside a LINQ projection and ran several
  separate queries. They now use a few targeted no-tracking queries.
- Creating a room took two `SaveChanges` calls. It now saves the room and the
  owner's membership in one transaction.
- Views no longer receive EF entities (`ChatUser`); they get small DTOs.
- Ownership checks in views compare user IDs instead of user names.
- Seed users have fixed IDs and security stamps, so the seed is deterministic.
- Fixed invalid markup in the details view (unclosed `<p>` tags,
  `card .bg-light`) and a JavaScript error when a room had no messages.
- `RegisterModel.OnGetAsync` was a synchronous `void` method with an async name.
- `TestDb` blocked on async calls (`.Wait()`) and built a `UserManager` from
  `null` arguments. It now seeds the in-memory database directly, uses a GUID
  for the database name and implements its properties as read-only.

### Room membership management

- **Add User** lists only users who are not members yet; selecting one adds them.
  Adding a user who is already a member is rejected, so no duplicate
  memberships are created.
- **Remove User** lists the room's members (except the owner, who cannot be
  removed from their own room); selecting one removes the membership.
- Only the room owner can open or submit these pages (`401` otherwise).
  A missing room returns `404`. An unknown user, a duplicate add or removing a
  non-member shows an error message and changes nothing.
- After a successful change, the user is redirected to the room details page
  with the updated member list.

### Tests

`ChatRoom.Tests` has 38 NUnit tests that use `UnitTestsBase` and
`TestDb` (EF Core InMemory). They cover room details, creation, editing and
deletion (including cascades), a user's rooms, message creation, the
add/remove candidate lists, membership changes, duplicate adds, invalid rooms
and users, and non-owner or non-member attempts. Persisted changes are
checked through a separate `DbContext`.

## Source

Original teaching material: SoftUni / Software University, Software Engineering
course, Working with Legacy Code exam skeleton. The original ChatRoom project
is at <https://github.com/SoftUni/ChatRoom>. Existing third-party license files
are retained in `ChatRoom.WebApp/wwwroot/lib`.
