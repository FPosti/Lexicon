# MovieApi

MovieApi is a REST API for a movie database, built with ASP.NET Core on .NET 10. It stores movies, actors and reviews in SQL Server and lets a client browse, create, update and delete them. On top of that it offers a set of statistics reports and enforces a few business rules, for example how many reviews a movie may have.

## What you can do with it

### Movies
- List movies with paging, and filter by genre, year or actor: `GET /api/v1/movies?genre=Drama&year=2020&actor=Tom Hanks&page=1&pageSize=10`
- Get one movie, or its full details (synopsis, language, budget, reviews and actors): `GET /api/v1/movies/{id}` and `GET /api/v1/movies/{id}/details`
- Create a movie (`POST`), replace its basic data (`PUT`), change selected fields including the details with JSON Patch (`PATCH`), and delete it (`DELETE`).

### Actors
- List actors with paging, get one actor, create an actor and update an actor.
- Add an actor to a movie, with an optional role: `POST /api/v1/movies/{movieId}/actors/{actorId}?role=Hero`, or send `actorId` and `role` in the JSON body to `POST /api/v1/movies/{movieId}/actors`.

### Reviews
- List the reviews of a movie with paging, get one review, add a review to a movie and delete a review.
- A review has a reviewer name, a comment and a rating from 1 to 5.

### Reports
All reports are under `GET /api/v1/reports/...`:

| Endpoint | What it returns |
|---|---|
| `movies/top5pergenre` | The five movies with the highest average rating in each genre |
| `movies/average-ratings` | The average rating and number of reviews per genre |
| `actors/most-active` | The five actors who appear in the most movies |
| `movies/with-most-reviews` | The movie with the most reviews |
| `genres/popular` | Genres ordered by how many movies they have |
| `movies/longest-per-country` | The longest movie from each country |

Paging works the same everywhere: `page` starts at 1, `pageSize` defaults to 10 and is capped at 100.

## Business rules

The rules live in the service layer, so they apply no matter how the API is called:

- A movie title must be unique.
- A movie must belong to an existing genre. Director and country are optional, but must exist if given.
- A movie can have at most **10 reviews**. A movie older than **20 years** can have at most **5**.
- A **documentary** can have a budget of at most **1 000 000** and at most **10 actors**.
- An actor can only be added to the same movie once.
- A background job runs when the app starts and then every ten minutes. It removes the oldest reviews from movies older than 20 years that have more than 5 reviews, keeping the 5 newest.

Errors are returned as Problem Details JSON: `404` when something isn't found, `400` when a rule or validation fails, and `409` for conflicts such as a duplicate title.

## API versions

The version is part of the URL:

- **v1:** all the endpoints above, at `/api/v1/...`. The older addresses without a version, such as `/api/movies`, still work and are treated as v1.
- **v2:** `GET /api/v2/movies/{id}` returns the full movie details instead of the short movie summary.

Each response includes an `api-supported-versions` header that lists the available versions.

## How the solution is organised

The solution follows a layered (Clean Architecture) structure. Each project has one job:

| Project | Responsibility |
|---|---|
| `Movie.Core` | Entities, DTOs, business rules, exceptions and repository interfaces. Depends on nothing else. |
| `Movie.Contracts` | Service interfaces used by the controllers. |
| `Movie.Services` | The business logic: the services that apply the rules and map entities to DTOs. |
| `Movie.Data` | Entity Framework Core: the database context, migrations, repositories, unit of work and seed data. |
| `Movie.Presentation` | The API controllers. They only translate HTTP requests into service calls. |
| `MovieApi` | The startup project: configuration, dependency injection, error handling, versioning, Swagger and the background job. |
| `Movie.Services.Tests` | Unit tests for the services, using in-memory fake repositories. |

## Getting started

You need the .NET 10 SDK and SQL Server LocalDB, which comes with Visual Studio.

1. Create the database by running this from the solution folder:
   ```
   dotnet ef database update --project Movie.Data --startup-project MovieApi
   ```
2. Start the `MovieApi` project with the **http** launch profile. In Development the database is filled with example data.
3. Open **http://localhost:5074/swagger** to see and try every endpoint. Use the dropdown in the top-right corner to switch between v1 and v2.

The file `MovieApi/MovieApi.http` contains ready-made example requests you can run from Visual Studio.

## Running the tests

```
dotnet test
```

The tests check the business rules in the services. They don't need a database or a running server.
