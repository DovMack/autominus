# Autominus - Car Marketplace API

A RESTful API built with ASP.NET Core 8.0 for managing car listings with a three-tier hierarchy: Brands (Markes) → Models (Modeliai) → Listings (Masinos).

## 🚀 Features

- **Three-tier car hierarchy**: Brands → Models → Car Listings
- **JWT Authentication**: Secure token-based authentication with access and refresh tokens
- **Role-based Authorization**: Three roles (ForumAdmin, ForumUser, Guest) with granular permissions
- **Pagination**: Built-in pagination support for listing endpoints
- **FluentValidation**: Request validation with detailed error messages
- **Swagger/OpenAPI**: Interactive API documentation
- **MySQL Database**: Persistent storage with Entity Framework Core

## 🏗️ Architecture

### Entities

```
Markes (Brands)
└── Modeliai (Models)
    └── Masinos (Car Listings)
```

### User Roles

- **ForumAdmin**: Full CRUD access to all resources
- **ForumUser**: Can create listings, edit/delete own listings
- **Guest**: Read-only access (role exists but not assigned during registration)

### Authorization Rules

| Endpoint | GET | POST | PUT | DELETE |
|----------|-----|------|-----|--------|
| Markes | Public | Admin | Admin | Admin |
| Modeliai | Public | Admin | Admin | Admin |
| Masinos | Public | User/Admin | Owner/Admin | Owner/Admin |

## 🛠️ Tech Stack

- **Framework**: ASP.NET Core 8.0 (Minimal APIs)
- **Database**: MySQL 8.0
- **ORM**: Entity Framework Core 9.0.10
- **Authentication**: ASP.NET Core Identity + JWT
- **Validation**: FluentValidation
- **Documentation**: Swagger/OpenAPI

## 📋 Prerequisites

- .NET 8.0 SDK
- MySQL 8.0 (via Docker Compose or standalone)
- Azure CLI (for deployment)

## 🚦 Getting Started

### Local Development

1. **Clone the repository**
```bash
git clone <repository-url>
cd autominus
```

2. **Start MySQL with Docker Compose**
```bash
cd Data
docker-compose up -d
```

3. **Update connection string** (if needed)
Edit `appsettings.json`:
```json
"ConnectionStrings": {
  "MySqlConnection": "Server=127.0.0.1;Port=3306;Database=myappdb;User=root;Password=root;"
}
```

4. **Run database migrations**
```bash
dotnet ef database update
```

5. **Run the application**
```bash
dotnet run
```

The API will be available at `http://localhost:5185`

### Default Admin Credentials

```
Username: admin
Password: AdminPassword123!
```

## 📚 API Endpoints

### Authentication

- `POST /api/register` - Register new user (assigns ForumUser role)
- `POST /api/login` - Login and receive JWT tokens
- `POST /api/accessToken` - Refresh access token
- `POST /api/logout` - Logout (invalidates tokens)

### Markes (Brands)

- `GET /api/markes` - List all brands (paginated)
- `GET /api/markes/{id}` - Get single brand
- `POST /api/markes` - Create brand (Admin only)
- `PUT /api/markes/{id}` - Update brand (Admin only)
- `DELETE /api/markes/{id}` - Delete brand (Admin only)

### Modeliai (Models)

- `GET /api/markes/{markesId}/modeliai` - List models for a brand
- `GET /api/markes/{markesId}/modeliai/{id}` - Get single model
- `POST /api/markes/{markesId}/modeliai` - Create model (Admin only)
- `PUT /api/markes/{markesId}/modeliai/{id}` - Update model (Admin only)
- `DELETE /api/markes/{markesId}/modeliai/{id}` - Delete model (Admin only)

### Masinos (Car Listings)

- `GET /api/markes/{markesId}/modeliai/{modelisId}/masinos` - List car listings
- `GET /api/markes/{markesId}/modeliai/{modelisId}/masinos/{id}` - Get single listing
- `POST /api/markes/{markesId}/modeliai/{modelisId}/masinos` - Create listing (User/Admin)
- `PUT /api/markes/{markesId}/modeliai/{modelisId}/masinos/{id}` - Update listing (Owner/Admin)
- `DELETE /api/markes/{markesId}/modeliai/{modelisId}/masinos/{id}` - Delete listing (Owner/Admin)

## 🔐 Authentication Flow

1. **Register**: `POST /api/register`
```json
{
  "userName": "user123",
  "email": "user@example.com",
  "password": "Password123!"
}
```

2. **Login**: `POST /api/login`
```json
{
  "userName": "user123",
  "password": "Password123!"
}
```

Response:
```json
{
  "accessToken": "eyJhbGc...",
  "refreshToken": "eyJhbGc..."
}
```

3. **Use Access Token**: Add header to authenticated requests
```
Authorization: Bearer eyJhbGc...
```

4. **Refresh Token**: When access token expires (10 min)
```json
POST /api/accessToken
{
  "refreshToken": "eyJhbGc..."
}
```

## 📄 Pagination

All list endpoints support pagination via query parameters:

```
GET /api/markes?pageNumber=1&pageSize=10
```

Response includes pagination metadata in the `Pagination` header:
```json
{
  "totalCount": 50,
  "pageSize": 10,
  "currentPage": 1,
  "totalPages": 5,
  "previousPageLink": null,
  "nextPageLink": "/api/markes?pageNumber=2&pageSize=10"
}
```

## 🌐 Azure Deployment

### Quick Deploy

```bash
# Login to Azure
az login

# Set .NET 8 runtime
az webapp config set -n <app-name> -g <resource-group> --net-framework-version v8.0

# Publish and deploy
dotnet publish -c Release -o ./publish
Compress-Archive -Path ./publish/* -DestinationPath ./deploy.zip -Force
az webapp deployment source config-zip -g <resource-group> -n <app-name> --src ./deploy.zip
```

### Configuration

Set these application settings in Azure:

```bash
az webapp config appsettings set -g <resource-group> -n <app-name> --settings \
  "Jwt__ValidIssuer=autominus" \
  "Jwt__ValidAudience=TrustedClient" \
  "Jwt__Secret=<your-secret-key-min-32-chars>"
```

Set MySQL connection string:

```bash
az webapp config connection-string set -g <resource-group> -n <app-name> -t MySql \
  --settings MySqlConnection="Server=<server>.mysql.database.azure.com;Port=3306;Database=myappdb;User=<admin>;Password=<password>;SslMode=Required;"
```

## 🧪 Testing with Swagger

1. Navigate to `http://localhost:5185/swagger`
2. Use the `/api/login` endpoint to get a token
3. Click "Authorize" button and enter: `Bearer <your-token>`
4. Test endpoints with authentication

## 📦 Database Migrations

```bash
# Add new migration
dotnet ef migrations add <MigrationName>

# Apply migrations
dotnet ef database update

# Remove last migration
dotnet ef migrations remove
```

## 🔧 Configuration

### JWT Settings (`appsettings.json`)

```json
{
  "Jwt": {
    "ValidIssuer": "autominus",
    "ValidAudience": "TrustedClient",
    "Secret": "your-secret-key-at-least-32-characters-long"
  }
}
```

### Token Lifetimes

- **Access Token**: 10 minutes
- **Refresh Token**: 24 hours

## 🐛 Known Issues

- FluentValidation version warning (11.x vs 12.x) - can be ignored
- JWT issuer/audience validation temporarily disabled for refresh tokens

## 📝 License

This project is for educational purposes.

## 👥 Default Users

The application automatically seeds an admin user on first run:

- **Username**: admin
- **Email**: admin@example.com
- **Password**: AdminPassword123!
- **Role**: ForumAdmin

## 🔗 Links

- **Local API**: http://localhost:5185
- **Local Swagger**: http://localhost:5185/swagger
- **Azure Deployment**: https://autominus-app-123.azurewebsites.net

## 💡 Example Request

Create a car listing:

```bash
curl -X POST "http://localhost:5185/api/markes/1/modeliai/1/masinos" \
  -H "Authorization: Bearer <token>" \
  -H "Content-Type: application/json" \
  -d '{
    "name": "2020 Toyota Camry",
    "description": "Excellent condition, low mileage",
    "price": 25999.99
  }'
```

## 🤝 Contributing

Contributions are welcome! Please ensure all tests pass and follow the existing code style.
