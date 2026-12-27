# API Request Files

`.http` files for manually exercising the API. They work in:

- **JetBrains Rider** — built in (right-click a request → *Run HTTP Request*)
- **Visual Studio 17.9+** — built in
- **VS Code** — with the [REST Client](https://marketplace.visualstudio.com/items?itemName=humao.rest-client) extension

## Running them

1. Start the API:

   ```bash
   dotnet run --project Api/Api.csproj
   ```

2. Open the `.http` file and click the ▶ button next to a request.

Each file is self-contained and defines its own `@baseUrl`.

| File | Covers |
|---|---|
| `authors.http` | `POST /api/Author` — create, duplicate, validation |
| `blogs.http` | `POST /api/Blog`, `GET /api/Blog/{id}`, `GET /api/Blog/{id}/posts` |
| `categories.http` | `POST /api/Category` — create, duplicate, validation |
| `posts.http` | `POST /api/Post`, `/clone`, `/{id}/categories` |

## Base URL

`@baseUrl` defaults to `http://localhost:5121`, which is what the default
`dotnet run` profile binds.

The API calls `UseHttpsRedirection()`, but the http-only profile cannot resolve
an https port, so the middleware logs a warning and does not redirect — plain
http requests work as-is.

If you run the **https** profile instead, change `@baseUrl` to
`https://localhost:7235` and trust the development certificate:

```bash
dotnet dev-certs https --trust
```

## Response handling

Responses that need a value in a later request are captured with `# @name` and
read back with `{{name.response.body.$.value}}`:

```http
# @name createBlog
POST {{baseUrl}}/api/Blog
Content-Type: application/json

{ "id": null, "name": "My Blog", "siteUri": "https://example.com" }
```

```http
GET {{baseUrl}}/api/Blog/{{createBlog.response.body.$.value}}
```

Each request carries an assertion block that checks the status code:

```http
> {%
    client.test("Created", function () {
        client.assert(response.status === 200, "Expected 200 but got " + response.status);
    });
%}
```

## Running against a fresh database

The create requests use fixed names, so **running a file twice against the same
database makes the create request return `409 Conflict`** (or `400` for blogs
and categories, which report duplicates as validation failures). That is the
API behaving correctly — reset the database to start over:

```bash
dotnet ef database update --project Data/Data.csproj --startup-project Api/Api.csproj \
  --connection "Server=localhost,1433;Database=entity-framework-learn;User Id=sa;Password=...;TrustServerCertificate=True;"
```

Or simply edit the name/email/siteUri values in the file before each run.

## Status codes

| Code | Meaning |
|---|---|
| `200` | Success |
| `400` | Validation failure — malformed guid, blank field, or a duplicate blog/category |
| `404` | The requested resource does not exist |
| `409` | Duplicate author or post |
| `500` | Unhandled error |
