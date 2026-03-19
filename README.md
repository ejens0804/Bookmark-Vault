# Bookmark Vault API

A RESTful ASP.NET Core 8 Web API for saving, tagging, categorizing, and searching web bookmarks. Built with Entity Framework Core, SQLite, a layered architecture (Controller → Service → Repository), xUnit tests, and AWS Lambda deployment.

## Tech Stack

- **Framework:** ASP.NET Core 8 (C#)
- **ORM:** Entity Framework Core 8 (Code-First)
- **Database:** SQLite (local dev) / SQLite on Lambda `/tmp` (production)
- **Testing:** xUnit + EF Core InMemory Provider + WebApplicationFactory
- **Documentation:** Swagger / OpenAPI
- **Cloud:** AWS Lambda + API Gateway (via SAM/CloudFormation)
- **CI/CD:** GitHub Actions (build → test → deploy)

## Project Structure

```
BookmarkVault/
├── BookmarkVault.sln
├── .github/
│   └── workflows/
│       └── ci-cd.yml                  # GitHub Actions: build, test, deploy
├── src/
│   ├── BookmarkVault.Core/            # Models, DTOs, Interfaces (no dependencies)
│   │   ├── Models/
│   │   │   ├── Bookmark.cs
│   │   │   ├── BookmarkTag.cs         # Many-to-many join entity
│   │   │   ├── Category.cs
│   │   │   └── Tag.cs
│   │   ├── DTOs/
│   │   │   ├── BookmarkDtos.cs        # Create, Update, Search, Response DTOs
│   │   │   ├── CategoryDtos.cs
│   │   │   └── TagDtos.cs
│   │   └── Interfaces/
│   │       ├── IBookmarkRepository.cs
│   │       ├── IBookmarkService.cs
│   │       ├── ICategoryRepository.cs
│   │       ├── ICategoryService.cs
│   │       ├── ITagRepository.cs
│   │       └── ITagService.cs
│   ├── BookmarkVault.Infrastructure/   # EF Core DbContext, Repos, Services
│   │   ├── Data/
│   │   │   └── AppDbContext.cs         # Fluent API config, join table setup
│   │   ├── Repositories/
│   │   │   ├── BookmarkRepository.cs   # Search with composable IQueryable
│   │   │   ├── CategoryRepository.cs
│   │   │   └── TagRepository.cs        # GetOrCreate pattern for tags
│   │   └── Services/
│   │       ├── BookmarkService.cs      # Business logic + DTO mapping
│   │       ├── CategoryService.cs
│   │       └── TagService.cs
│   └── BookmarkVault.Api/             # Controllers, Program.cs, AWS config
│       ├── Controllers/
│       │   ├── BookmarksController.cs
│       │   ├── CategoriesController.cs
│       │   └── TagsController.cs
│       ├── Program.cs                  # DI wiring + Lambda hosting
│       ├── appsettings.json
│       ├── aws-lambda-tools-defaults.json
│       └── serverless.template         # SAM/CloudFormation template
└── tests/
    └── BookmarkVault.Tests/
        ├── TestDbContextFactory.cs     # Creates isolated in-memory databases
        ├── Unit/
        │   ├── BookmarkServiceTests.cs # 13 unit tests
        │   ├── CategoryServiceTests.cs # 6 unit tests
        │   └── TagServiceTests.cs      # 4 unit tests
        └── Integration/
            ├── TestWebApplicationFactory.cs  # Swaps SQLite for InMemory
            └── BookmarksApiTests.cs          # 8 integration tests (real HTTP)
```

## Getting Started

### Prerequisites

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- (For deployment) [AWS CLI](https://aws.amazon.com/cli/) + [Amazon.Lambda.Tools](https://github.com/aws/aws-extensions-for-dotnet-cli)

### Run Locally

```bash
# Clone the repo
git clone <your-repo-url>
cd BookmarkVault

# Restore packages
dotnet restore

# Create the initial database migration
cd src/BookmarkVault.Api
dotnet ef migrations add InitialCreate --project ../BookmarkVault.Infrastructure

# Run the API (migrations auto-apply on startup)
dotnet run
```

The API will be available at `https://localhost:5001` (or `http://localhost:5000`).
Swagger UI: `https://localhost:5001/swagger`

### Run Tests

```bash
# From the solution root
cd BookmarkVault
dotnet test --verbosity normal
```

This runs all 31 tests (23 unit + 8 integration). The integration tests spin up a real test server using `WebApplicationFactory` with an in-memory database — no external dependencies needed.

## API Endpoints

### Bookmarks

| Method | Route | Description |
|--------|-------|-------------|
| GET | `/api/bookmarks` | List all bookmarks |
| GET | `/api/bookmarks/{id}` | Get bookmark by ID |
| GET | `/api/bookmarks/search` | Search with filters (see below) |
| POST | `/api/bookmarks` | Create a bookmark |
| PUT | `/api/bookmarks/{id}` | Update a bookmark |
| DELETE | `/api/bookmarks/{id}` | Delete a bookmark |

**Search query parameters:**

| Parameter | Type | Description |
|-----------|------|-------------|
| `keyword` | string | Searches title and description (case-insensitive) |
| `tagName` | string | Filter by exact tag name |
| `categoryId` | int | Filter by category ID |
| `isFavorite` | bool | Filter by favorite status |
| `page` | int | Page number (default: 1) |
| `pageSize` | int | Results per page (default: 20, max: 100) |

### Categories

| Method | Route | Description |
|--------|-------|-------------|
| GET | `/api/categories` | List all categories (with bookmark counts) |
| GET | `/api/categories/{id}` | Get category by ID |
| POST | `/api/categories` | Create a category |
| PUT | `/api/categories/{id}` | Update a category |
| DELETE | `/api/categories/{id}` | Delete a category |

### Tags

| Method | Route | Description |
|--------|-------|-------------|
| GET | `/api/tags` | List all tags (with bookmark counts) |
| GET | `/api/tags/{id}` | Get tag by ID |
| POST | `/api/tags` | Create a tag |
| DELETE | `/api/tags/{id}` | Delete a tag |

## Example Requests

### Create a category

```json
POST /api/categories
{
  "name": "Development",
  "description": "Software development resources"
}
```

### Create a bookmark with tags

```json
POST /api/bookmarks
{
  "title": "Entity Framework Core Docs",
  "url": "https://learn.microsoft.com/en-us/ef/core/",
  "description": "Official EF Core documentation",
  "isFavorite": true,
  "categoryId": 1,
  "tags": ["csharp", "ef-core", "documentation"]
}
```

### Search bookmarks

```
GET /api/bookmarks/search?tagName=csharp&isFavorite=true&page=1&pageSize=10
```

**Response:**
```json
{
  "items": [
    {
      "id": 1,
      "title": "Entity Framework Core Docs",
      "url": "https://learn.microsoft.com/en-us/ef/core/",
      "description": "Official EF Core documentation",
      "isFavorite": true,
      "createdAt": "2025-01-15T10:30:00Z",
      "updatedAt": "2025-01-15T10:30:00Z",
      "categoryId": 1,
      "categoryName": "Development",
      "tags": ["csharp", "documentation", "ef-core"]
    }
  ],
  "totalCount": 1,
  "page": 1,
  "pageSize": 10
}
```

## Data Model

```
┌──────────────┐       ┌──────────────┐       ┌──────────────┐
│   Category   │       │   Bookmark   │       │     Tag      │
├──────────────┤       ├──────────────┤       ├──────────────┤
│ Id (PK)      │──1:N──│ Id (PK)      │──M:N──│ Id (PK)      │
│ Name (UQ)    │       │ Title        │       │ Name (UQ)    │
│ Description  │       │ Url          │       │ CreatedAt    │
│ CreatedAt    │       │ Description  │       └──────────────┘
└──────────────┘       │ IsFavorite   │              │
                       │ CategoryId   │       ┌──────────────┐
                       │ CreatedAt    │       │ BookmarkTag  │
                       │ UpdatedAt    │       ├──────────────┤
                       └──────────────┘       │ BookmarkId   │
                                              │ TagId        │
                                              └──────────────┘
```

## AWS Deployment

### Option A: Deploy via CLI (manual)

```bash
# Install the Lambda deployment tool
dotnet tool install -g Amazon.Lambda.Tools

# Deploy
cd src/BookmarkVault.Api
dotnet lambda deploy-serverless \
  --stack-name BookmarkVaultApi \
  --s3-bucket YOUR-S3-BUCKET-NAME \
  --region us-west-2
```

### Option B: Deploy via GitHub Actions (automated)

Add these secrets to your GitHub repository settings:

| Secret | Description |
|--------|-------------|
| `AWS_ACCESS_KEY_ID` | IAM user access key with Lambda/CloudFormation/S3/API Gateway permissions |
| `AWS_SECRET_ACCESS_KEY` | IAM user secret key |
| `AWS_S3_DEPLOY_BUCKET` | S3 bucket name for deployment artifacts |

Then push to `main` — the CI/CD pipeline will build, test, and deploy automatically.

### How It Works on Lambda

- `AddAWSLambdaHosting()` in Program.cs swaps the Kestrel server for Lambda's request handler — the rest of the ASP.NET Core code is identical
- The `serverless.template` creates a Lambda function + HTTP API Gateway that proxies all routes to your app
- SQLite writes to `/tmp/bookmarkvault.db` on Lambda (set via environment variable in the template)
- The database is recreated on cold starts since `/tmp` is ephemeral — this is fine for a demo; a production app would use RDS

## Testing Summary

| Test File | Count | Type | What It Tests |
|-----------|-------|------|---------------|
| BookmarkServiceTests | 13 | Unit | CRUD, tag auto-creation, category validation, search filters |
| CategoryServiceTests | 6 | Unit | CRUD, duplicate name prevention, self-rename edge case |
| TagServiceTests | 4 | Unit | CRUD, duplicate name prevention |
| BookmarksApiTests | 8 | Integration | Full HTTP lifecycle, validation errors, 404s, search |
| **Total** | **31** | | |
