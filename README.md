# Finals_Q1 Backend

ASP.NET Core Web API backend for the Todo Management System required in the Finals_Q1 activity.

## Project Structure

- `TodoApi/` - the Web API project
- `reactjs_lesson.md` - provided lesson guide
- `Finals (1).pdf` - provided PDF instructions

## Features

- `GET /api/todos` returns all todos
- `GET /api/todos/{id}` returns a single todo
- `POST /api/todos` creates a todo with a generated `Guid`
- `PUT /api/todos/{id}` updates title and completion status
- `DELETE /api/todos/{id}` removes a todo
- In-memory storage using `List<Todo>`
- CORS enabled for `http://localhost:5173`
- Validation rejects empty or whitespace-only titles

## Architecture Summary

- Uses ASP.NET Core controller-based routing
- Keeps state in a static in-memory list for simple CRUD behavior
- Uses request DTOs to separate API input from stored model data
- Returns REST-friendly status codes including `200 OK`, `201 Created`, `204 No Content`, `400 Bad Request`, and `404 Not Found`

## Run the Project

1. Open a terminal in `TodoApi`
2. Run `dotnet restore`
3. Run `dotnet run`

The API is configured to run on `http://localhost:5000`.
When you run it, the browser will automatically open to the local homepage, and from there you can click `GET /api/todos`.

## Example Requests

### Create a todo

```http
POST /api/todos
Content-Type: application/json

{
  "title": "Finish Finals_Q1 backend",
  "completed": false
}
```

### Update a todo

```http
PUT /api/todos/{id}
Content-Type: application/json

{
  "title": "Finish Finals_Q1 backend and README",
  "completed": true
}
```

## Technical Debt Note

The three technical debt items in the lesson are specifically for `Finals_Q2` (the React frontend). They do not apply to this backend repository.
