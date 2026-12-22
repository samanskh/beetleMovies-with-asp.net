# BeetleMovies API

An ASP.NET Core Minimal API for a movie catalog. It supports movie CRUD, case-insensitive title search for the seeded catalog, and many-to-many links between movies and directors. Entity Framework Core stores the catalog in SQLite.

## Run locally

Install the .NET 10 SDK, then run this from the repository root:

```sh
dotnet run --project BeetleMovies.API --launch-profile http
```

The development profile applies the checked-in migration and seeds a new database with **11 movies and 16 directors**. It uses `BeetleMovies.API/BeetleMovies.db` and keeps existing data between runs. To choose another database, set the environment variable `ConnectionStrings__BeetleMovieStr` to a SQLite connection string.

- Browse the [seeded movies](http://localhost:5228/movies).
- Try [a title search](http://localhost:5228/movies?movieName=coco) or view [the directors of Coco](http://localhost:5228/movies/3/directors).
- Open the [OpenAPI document](http://localhost:5228/openapi/v1.json), or send the requests in [BeetleMovies.API.http](BeetleMovies.API/BeetleMovies.API.http) from an HTTP client.

## Endpoints

| Method | Path | Successful response |
| --- | --- | --- |
| GET | `/movies?movieName=coco` | `200` with matching movies, or `204` if there are no matches |
| GET | `/movies/{id}` | `200` with one movie |
| POST | `/movies` | `201` with the created movie and a `Location` header |
| PUT | `/movies/{id}` | `200` after updating the movie |
| DELETE | `/movies/{id}` | `204` after deleting the movie |
| GET | `/movies/{id}/directors` | `200` with a list, which can be empty |
| POST | `/movies/{id}/directors` | `204` after linking an existing director |

Movie creation and updates accept `title`, `year`, and `rating`. The title must be non-blank and at most 100 characters. The year must be between 1 and 9999, and the rating must be between 0 and 10. For updates, the path identifies the movie. Invalid inputs return `400`. A missing movie or director on a route that requires one returns `404`.

To link an existing director, send `{"directorId": 4}` to the movie's directors endpoint. The GET response for a movie's directors gives their IDs. Repeating the same link leaves only one association.

The local development API is unauthenticated.
