# GameStore

A simple REST API for managing video games. The solution contains a single ASP.NET Core Minimal API project targeting .NET 10.

> **Current status:** the CRUD endpoints operate on a static in-memory list. Although SQLite, Entity Framework Core, and migrations are configured, the endpoints do not yet read or save games in the database. Changes made through the API are lost when the application restarts.

## Implemented functionality

The API exposes these routes under `/games`:

| Method | Route | Description |
| --- | --- | --- |
| GET | `/games` | Returns all games in the in-memory list. |
| GET | `/games/{id}` | Returns a game, or responds with `404` if it does not exist. |
| POST | `/games` | Adds a game to the list and returns `201 Created` with the resource location. |
| PUT | `/games/{id}` | Replaces a game's data; returns `204 No Content` or `404` if it does not exist. |
| DELETE | `/games/{id}` | Deletes the specified game and returns `204 No Content`. |
| DELETE | `/games` | Clears the list and returns `204 No Content`. |

At startup, the in-memory list contains three sample records: Street Fighter II, Final Fantasy VII Rebirth, and Astro Bot. Genres are free-form text in requests; they are not currently checked against the genres seeded in SQLite.

### Input validation

The create and update DTOs apply these rules:

- `Name`: required, up to 50 characters.
- `Genre`: required, up to 20 characters.
- `Price`: required, between 1 and 100.
- Date: required and in ISO date format (`YYYY-MM-DD`).

The date property in the create DTO is named `Date`; in the update DTO it is named `ReleaseDate`. Responses use `ReleaseDate`.

## Technologies and NuGet packages

- **ASP.NET Core Minimal API**, included in the .NET SDK, for defining and running the endpoints.
- **Microsoft.EntityFrameworkCore.Sqlite 10.0.15**: SQLite provider for Entity Framework Core.
- **Microsoft.EntityFrameworkCore.Design 10.0.15**: EF Core design-time and migration tools. It is marked as a private dependency so its assets are not propagated to projects that reference this API.

No other NuGet packages are declared directly in `GameStore.api.csproj`.

## Persistence setup

The data configuration is located in `GameStore.api/Data`:

- `GameStoreContext` defines the `Games` and `Genres` sets.
- The configured connection points to `GameStore.api/GameStore.db` using `Data Source=GameStore.db`.
- On startup, the application applies any pending migrations.
- The initial migration creates the `Games` and `Genres` tables; each game has a foreign key to a genre.
- If the genres table is empty, the application adds Fighting, RPG, Platformer, Racing, and Sports.

This database infrastructure is separate from the current CRUD implementation: the endpoints use a static list of `GameDto` objects and do not use `GameStoreContext`.

## Project structure

```text
GameStore/
├── GameStore.slnx
└── GameStore.api/
    ├── Data/
    │   ├── DataExtensions.cs
    │   ├── GameStoreContext.cs
    │   └── Migrations/
    ├── Dtos/
    │   ├── CreateGameDto.cs
    │   ├── GameDto.cs
    │   └── UpdateGameDto.cs
    ├── Endpoints/
    │   └── GamesEndpoints.cs
    ├── Models/
    │   ├── Game.cs
    │   └── Genre.cs
    ├── Properties/
    │   └── launchSettings.json
    ├── GameStore.api.csproj
    ├── GameStore.db
    ├── appsettings.json
    └── games.http
```

## Requirements

- .NET SDK 10.0
- NuGet, to restore the declared packages

## Run locally

From the solution root directory:

```bash
dotnet restore GameStore.slnx
dotnet run --project GameStore.api/GameStore.api.csproj
```

The launch profiles configure HTTP at `http://localhost:5067` and HTTPS at `https://localhost:7032` (HTTP on port 5067 is also enabled). The `GameStore.api/games.http` file includes example requests.

## Examples

Create a game (the create request's date property is named `date`):

```http
POST http://localhost:5067/games
Content-Type: application/json

{
  "name": "Celeste",
  "genre": "Platformer",
  "price": 19.99,
  "date": "2018-01-25"
}
```

Update a game (the date property here is named `releaseDate`):

```http
PUT http://localhost:5067/games/1
Content-Type: application/json

{
  "name": "Street Fighter II Turbo",
  "genre": "Fighting",
  "price": 9.99,
  "releaseDate": "1992-07-15"
}
```

The GET and DELETE routes in the table above can also be tested. The `games.http` file contains a collection of example requests.

## Remaining work

The project has basic in-memory CRUD and an initial SQLite persistence setup. To preserve games across restarts, the next functional step would be to connect the endpoints to `GameStoreContext` and align the create flow with the stored entities and genres.