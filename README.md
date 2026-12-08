# Wedding Guest Manager

A wedding website built with C# and ASP.NET Core MVC. Visitors can explore event information, browse a photo gallery and register as wedding guests. Administrators can manage guest details and RSVP responses, track attendance, and filter and sort the guest list.

## Features

- Public home, event and gallery pages with a consistent wedding theme.
- Guest registration with name, email and optional phone number.
- Account registration, login and logout using ASP.NET Core Identity.
- Role-based access with `Admin` and `User` roles.
- Admin pages for viewing, editing and deleting guests, with a confirmation step before deletion.
- Admin-managed RSVP responses, including attendance, number of attendees and a message.
- Summary cards for total guests, attending guests and guests not attending.
- Attendance filtering combined with sorting by name or registration date, in either direction.
- JSON API endpoints for event information and an Admin-only guest list.
- Database persistence through Entity Framework Core migrations and asynchronous LINQ queries.

Guest registration and account registration are separate: registering as a wedding guest does not create a login account. New login accounts receive the `User` role. Guest administration and RSVP updates require the `Admin` role.

## Tech stack

- C# and .NET 8
- ASP.NET Core MVC and Razor views
- ASP.NET Core Identity and Razor Pages
- Entity Framework Core 8
- SQL Server Express LocalDB
- Bootstrap, HTML and CSS

## Run locally

These instructions use Windows and Visual Studio with SQL Server Express LocalDB.

### Prerequisites

- Visual Studio 2022 with the **ASP.NET and web development** workload and .NET 8 support.
- .NET 8 SDK.
- SQL Server Express LocalDB installed.

### Set up the database and start the application

1. Clone or download this repository.
2. Open `WebApplication1.sln` in Visual Studio.
3. Restore the NuGet packages. If needed, right-click the solution and select **Restore NuGet Packages**.
4. Check `ConnectionStrings:DefaultConnection` in `appsettings.json`. The included configuration uses the LocalDB instance `(localdb)\MSSQLLocalDB` and the database `WeddingWebsiteTest`.
5. Open **Tools > NuGet Package Manager > Package Manager Console**, select `WebApplication1` as the default project and run:

   ```powershell
   Update-Database
   ```

6. Select the **https** launch profile and start the application. This profile runs in the `Development` environment at [https://localhost:7077](https://localhost:7077).

The included migrations create the database schema and add sample guests and a wedding event. Apply them before the first launch; the application does not apply migrations automatically. See Microsoft's [migration documentation](https://learn.microsoft.com/en-us/ef/core/managing-schemas/migrations/applying?tabs=vs) for more about `Update-Database`.

### Create an Admin account

There is no predefined Admin login. Create an account in your local database, then assign it the Admin role:

1. Leave `AdminAccount:Email` unset for the first launch.
2. Start the application and choose **Register account**. Register with your chosen email address and password.
3. Stop the application.
4. In Solution Explorer, right-click the `WebApplication1` project and select **Manage User Secrets**.
5. Add the following setting, preserving any other settings already in the file:

   ```json
   {
     "AdminAccount": {
       "Email": "admin@example.com"
     }
   }
   ```

6. Replace `admin@example.com` with the email address of the account you just registered.
7. Restart the application using the **https** profile. Log out and log in again to refresh the account's role information.

The **List Guests** navigation link should now be visible. Admin role assignment through this setting runs only in `Development`. The account must already exist, or startup will report that the Admin account was not found. Changing the configured email does not remove Admin access from previously assigned accounts.

The setting is stored locally using [ASP.NET Core User Secrets](https://learn.microsoft.com/en-us/aspnet/core/security/app-secrets?view=aspnetcore-8.0), outside the repository. User accounts and password hashes are stored in your local Identity database. Email confirmation is not required by the current application configuration.

## API endpoints

| Method | Endpoint | Access | Description |
| --- | --- | --- | --- |
| GET | `/api/events` | Public | Lists events ordered by title. |
| GET | `/api/events/{id}` | Public | Returns one event, or `404` if it does not exist. |
| GET | `/api/guests` | Admin | Lists guest IDs, names and RSVP attendance values. |

The guest endpoint supports these optional query parameters:

| Parameter | Values | Default |
| --- | --- | --- |
| `attending` | `true` or `false` | All guests |
| `sortOrder` | `name_asc`, `name_desc`, `date_asc`, `date_desc` | `name_asc` |

For example, `/api/guests?attending=true&sortOrder=name_desc` returns attending guests ordered by name descending. Date sorting uses the guest registration date.

To try the guest endpoint in a browser, log in as an Admin and open it in the same browser session. It uses the application's Identity authentication cookie. Requests without a login receive `401`; logged-in users without the Admin role receive `403`, both with a JSON message.

An RSVP attendance value of `null` means no response has been recorded; `true` means attending and `false` means not attending.
