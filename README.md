# Movies API:  ASP.NET Core Minimal API with MongoDB

A RESTful API built with **ASP.NET Core 8.0** and **MongoDB**, using the `sample_mflix.movies` collection from MongoDB Atlas. Provides endpoints for movie **CRUD**, **filtering**, and **statistics**.

**Tech Stack**: ASP.NET Core 8.0, C#, MongoDB/MongoDB Atlas, Minimal API, Swagger.

> **Refactor Notice**: Modernised version of a MongoDB API I built in 2023, updated for **ASP.NET 8**, the **latest MongoDB C# driver**, and improved structure and performance.

---

## Refactor Highlights (Compared to 2023 Version)
* Updated to **ASP.NET Core 8** and the latest **MongoDB C# driver**
* Reworked into a cleaner **Minimal API** structure with simpler DI and endpoint setup
* Updated **BSON serialisers** (non-nullable decimals, improved integer handling)
* Added indexes on commonly queried fields (year, rating, genres)
* Streamlined several queries and added **pagination** to heavier endpoints
* Implemented a **global fixed-window rate limiter** (30 req/min + queue)

---

## Features
* **CRUD operations** for movies
* **Filtering** by title, rating, year, genres, or multi-criteria via POST search
* **Statistics** such as movie counts, average ratings, and grouped rating data
* **Pagination** support for large result sets
* **Optimised MongoDB queries** using indexes, projections, and aggregations
* **Custom BSON serialisers** for handling mixed numeric field types
* **Global rate limiting** applied to all endpoints (30 req/min with queueing)

---

## API Endpoints

### Movies

* **GET /api/movies**: All movies (with optional limit)
* **GET /api/movies/{id}**: Movie by ID
* **GET /api/movies/page/{page}**: Paginated movies
* **GET /api/movies/genres**: Movies by genre
* **GET /api/movies/sort**: Sorted movies (title, plot, year, release date, rating)
* **GET /api/movies/{id}/sort**: Movie by ID (projected fields)
* **POST /api/movies**: Create new movie
* **PUT /api/movies/{id}/append/cast**: Add cast member
* **PUT /api/movies/{id}/edit/title**: Update title
* **PUT /api/movies/{id}/movie**: Update full movie
* **DELETE /api/movies/{id}**: Delete movie

### Filters

* **GET /api/movies/filter/{title}**: By title
* **GET /api/movies/filter/rating**: By rating
* **GET /api/movies/filter/rating/range**: Rating range e.g., between 7.5 to 8.5.
* **GET /api/movies/filter/year/range**: Year range
* **POST /api/movies/filter/search**: Advanced filter (title, genre, year, etc.)

### Statistics

* **GET /api/movies/stats/year**: Movie count per year
* **GET /api/movies/stats/average/{year}**: Average rating in given year
* **GET /api/movies/stats/rating/grouped**: Grouped rating stats
* **GET /api/movies/stats/rating/{year}**: Ratings by release year

---

## Custom BSON Serialisers

Used to handle inconsistent BSON types in MongoDB:

* **CustomDecimalSerializer**: Handles conversion between non-nullable `decimal` and `string`, for the `rating` field.
* **CustomIntSerializer**: Handles conversion between `int` and `string`, for the `year` and `votes` fields.

---

## Running the Project

```
dotnet restore
dotnet build
dotnet run
```

Swagger UI available at: `http://localhost:<port>/`

---

## Notes
* Requires valid MongoDB (Atlas or local) connection
* Designed for extensibility (logging, caching, performance tuning)
* Updated for ASP.NET 8 + latest MongoDB driver