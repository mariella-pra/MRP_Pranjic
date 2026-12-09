# Media Ratings Platform (MRP) – Intermediate Submission

RESTful HTTP server in C# (.NET 10) for managing media entries (movies, series, games)
Built with HttpListener, data stored in PostgreSQL (Docker)

**GitHub Repo:** https://github.com/mariella-pra/MRP_Pranjic

## Scope  (Intermediate)

- HTTP server with routing and JSON requests/responses
- User registration and login, token-based authorization (Authorization: Bearer <token>)
- CRUD for media entries (only the creator may edit/delete)
- PostgreSQL persistence (running in Docker)
- Model classes User, MediaEntry, Rating

## API (Intermediate)

All endpoints use JSON. Protected endpoints need the header `Authorization: Bearer <token>`

| Method | Route | Auth | Success | Errors |
|---|---|---|---|---|
| POST | `/api/users/register` | no | 201 | 400 invalid data, 409 username exists |
| POST | `/api/users/login` | no | 200 (`token`, `userId`) | 400 missing fields, 401 wrong credentials |
| GET | `/api/media` | yes | 200 (list) | 401 |
| POST | `/api/media` | yes | 201 | 400 invalid data, 401 |
| GET | `/api/media/{id}` | yes | 200 | 401, 404 |
| PUT | `/api/media/{id}` | yes (creator) | 200 | 400, 401, 403 not the creator, 404 |
| DELETE | `/api/media/{id}` | yes (creator) | 204 | 401, 403 not the creator, 404 |

Example request bodies:

```json
{ "username": "user1", "password": "password123" }
```

```json
{
  "title": "Movie 1",
  "description": "Thriller",
  "mediaType": "movie",
  "releaseYear": 2015,
  "genres": ["thriller"],
  "ageRestriction": 12
}
```

## Project structure

```
MRP.sln
docker-compose.yml        PostgreSQL in Docker
sql/init.sql              database schema
postman/                  Postman collection
MRP/
  Program.cs              start: database check, HTTP server
  Server/                 HttpRestServer, HttpRestServerEventArgs (request/response)
  Handlers/               endpoints (UserHandler, SessionHandler, MediaHandler)
  Repositories/           database access (repository pattern, SQL with parameters)
  User.cs, MediaEntry.cs, Rating.cs, Session.cs, Atom.cs    domain model
```

Layers: `Handlers` (HTTP) -> model classes (rules, authorization) -> `Repositories` (SQL) -> PostgreSQL
