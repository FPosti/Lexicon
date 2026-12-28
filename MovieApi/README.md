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

Errors from the rules are returned as Problem Details JSON: `404` when something isn't found, `400` when a rule or validation fails, and `409` for conflicts such as a duplicate title.

## Login and access

Users, roles and hashed passwords are handled by ASP.NET Core Identity and stored in the same database. A login returns a JWT that is valid for 30 minutes.

| Endpoint | What it does |
|---|---|
| `POST /api/v1/auth/register` | Creates an account. New accounts always get the role `User`. |
| `POST /api/v1/auth/login` | Returns a token. The field `email` takes an email address or a user name, for example `admin`. |
| `GET /api/v1/securedata` | A test endpoint that only answers if the token is valid. |

The mobile app uses the same login at `/api/v2/auth/register` and `/api/v2/auth/login`.

| Who | Can do |
|---|---|
| Everyone | Read movies, actors, reviews and reports |
| Logged in | Write reviews |
| `Admin` | Create, change and delete movies, create and change actors, add actors to movies, and delete reviews |

Send the token in the header `Authorization: Bearer <token>`. Without a valid token the answer is `401`, and with the wrong role it is `403`.

## API versions

The version is part of the URL and must always be included. An address without a version, such as `/api/movies`, does not work and returns `404` or `400`.

- **v1 (administration):** all the endpoints above, at `/api/v1/...`.
- **v2 (mobile app):** a smaller set of endpoints with small responses, at `/api/v2/...`:

| Endpoint | What it does |
|---|---|
| `GET /api/v2/movies` | Lists movies as small cards: id, title, year, genre, average rating and number of reviews. Same filters and paging as v1. |
| `GET /api/v2/movies/{id}` | Returns everything for a movie page in one call: details, actors, average rating, number of reviews and the 3 latest reviews. |
| `GET /api/v2/movies/{movieId}/reviews` | Lists all reviews of a movie, with paging. |
| `POST /api/v2/movies/{movieId}/reviews` | Adds a review. Requires a login. |
| `GET /api/v2/reviews/{id}` | Gets one review. |

The average rating is rounded to one decimal, and is `null` when a movie has no reviews. Creating, changing and deleting movies, managing actors, deleting reviews and the reports are only in v1.

Each response includes an `api-supported-versions` header that lists the available versions.

## How the solution is organised

The solution follows a layered (Clean Architecture) structure. Each project has one job:

| Project | Responsibility |
|---|---|
| `Movie.Core` | Entities, DTOs, business rules, exceptions and repository interfaces. Depends on nothing else. |
| `Movie.Contracts` | Service interfaces used by the controllers. |
| `Movie.Services` | The business logic: the services that apply the rules, map entities to DTOs and create tokens. |
| `Movie.Data` | Entity Framework Core and Identity: the database context, users and roles, migrations, repositories, unit of work and seed data. |
| `Movie.Presentation` | The API controllers. They only translate HTTP requests into service calls. |
| `MovieApi` | The startup project: configuration, dependency injection, authentication, error handling, versioning, Swagger and the background job. |
| `Movie.Services.Tests` | Unit tests for the services, using in-memory fake repositories. |

## Getting started

You need the .NET 10 SDK and SQL Server LocalDB, which comes with Visual Studio.

1. Choose a signing key (at least 32 characters) and an admin password. They are saved as user secrets on your computer, not in Git. Run this from the solution folder:
   ```
   dotnet user-secrets set "Jwt:Key" "<your key>" --project MovieApi
   dotnet user-secrets set "AdminUser:Password" "<your password>" --project MovieApi
   ```
2. Create the database:
   ```
   dotnet tool install -g dotnet-ef
   dotnet ef database update --project Movie.Data --startup-project MovieApi
   ```
   The first command is only needed once.
3. Start the `MovieApi` project with the **http** launch profile. The account `admin` is created the first time, and updated if you later change its password in the user secrets. Use a strong password everywhere except on your own computer. In Development the database is also filled with example data.
4. Open **http://localhost:5074/swagger** to see and try every endpoint. Use the dropdown in the top-right corner to switch between v1 and v2.
5. To use a protected endpoint, run `POST /api/v1/auth/login`, copy the token, click **Authorize** and paste it there.

The file `MovieApi/MovieApi.http` contains ready-made example requests you can run from Visual Studio. They use the **https** launch profile. If you use **http**, change the address on the first lines of the file.

## Running the tests

```
dotnet test
```

The tests check the business rules in the services. They don't need a database or a running server.

## Code documentation

The endpoints are described in Swagger. DocFX builds a website that describes the C# code (classes, methods and namespaces) from the XML comments, with this README as the front page.

```
dotnet tool install -g docfx
docfx docfx.json --serve
```

The first command is only needed once. Then open **http://localhost:8080**. The generated folders `_site` and `api` are not saved in Git.
