# Clean Architecture API

A complete example of a **.NET 10** API implementing Clean Architecture principles with Domain-Driven Design (DDD), CQRS, MediatR, YARP API Gateway, and FluentValidation.

## 🏗️ Architecture Overview

This solution demonstrates Clean Architecture with clear separation of concerns:

```
CleanArchitectureApi/
├── src/
│   ├── Core/
│   │   ├── Domain/                    # Enterprise business rules
│   │   │   ├── Common/               # Base entities, events
│   │   │   ├── Entities/             # Product aggregate root
│   │   │   ├── ValueObjects/         # Money, ProductName
│   │   │   ├── Events/               # Domain events
│   │   │   └── Repositories/         # Repository interfaces
│   │   └── Application/               # Application business rules
│   │       ├── Common/               # Interfaces, behaviors, mappings
│   │       └── Products/             # Commands, Queries, DTOs
│   ├── Infrastructure/
│   │   ├── Persistence/               # EF Core, repositories
│   │   └── Infrastructure/            # DateTime service, etc.
│   └── Presentation/
│       ├── API/                       # REST API (Port 5001)
│       └── ApiGateway/                # YARP Gateway (Port 5000)
```

### Key Patterns & Principles

- **Clean Architecture**: Dependency inversion, independent layers
- **Domain-Driven Design**: Aggregate roots, value objects, domain events
- **CQRS**: Command Query Responsibility Segregation using MediatR
- **Repository Pattern**: Abstract data access
- **API Gateway**: YARP reverse proxy with route transformation

## 🚀 Technology Stack

- **.NET 10.0** - Latest framework (net10.0)
- **C# 13** - Latest language features
- **MediatR** - CQRS implementation
- **FluentValidation** - Command validation
- **AutoMapper** - Object mapping
- **Entity Framework Core In-Memory** - Data persistence
- **YARP** - Reverse proxy for API Gateway
- **Swagger/OpenAPI** - API documentation
- **ASP.NET Core API Versioning** - API versioning

## 📋 Features

### Domain Layer
- Product aggregate root with business logic
- Value objects: Money (price validation), ProductName (name validation)
- Domain events: ProductCreated, ProductUpdated, ProductDeleted
- Repository abstractions

### Application Layer
- **Commands**: CreateProduct, UpdateProduct, DeleteProduct
- **Queries**: GetProductById, GetAllProducts (with pagination), GetProductsByPriceRange
- **FluentValidation**: Automatic validation for all commands
- **MediatR Pipeline Behaviors**:
  - ValidationBehavior - Validates commands before execution
  - LoggingBehavior - Logs all requests with timing
  - UnhandledExceptionBehavior - Global exception handling

### Infrastructure Layer
- EF Core In-Memory database
- Product repository implementation
- Unit of Work pattern
- Seed data (5 sample products)

### API Layer
- RESTful endpoints with proper HTTP status codes
- Global exception handling middleware
- API versioning (v1)
- Swagger UI documentation
- Health checks endpoint
- CORS configuration

### API Gateway Layer
- YARP reverse proxy
- Route transformation (/gateway/products → /api/v1/products)
- Custom header injection (X-Gateway)
- Health checks for downstream services

## 🎯 API Endpoints

### Via API (https://localhost:5001)

| Method | Endpoint | Description |
|--------|----------|-------------|
| GET | /api/v1/products | Get all products (paginated) |
| GET | /api/v1/products/{id} | Get product by ID |
| GET | /api/v1/products/price-range?min={min}&max={max} | Get products by price range |
| POST | /api/v1/products | Create a new product |
| PUT | /api/v1/products/{id} | Update a product |
| DELETE | /api/v1/products/{id} | Delete a product |
| GET | /health | Health check |
| GET | /swagger | Swagger UI |

### Via Gateway (https://localhost:5000)

All endpoints are accessible through the gateway with `/gateway` prefix:

| Method | Endpoint | Routes To |
|--------|----------|-----------|
| GET | /gateway/products | API: /api/v1/products |
| POST | /gateway/products | API: /api/v1/products |
| GET | /gateway/health | API: /health |

## 🏃 How to Run

### Prerequisites
- **.NET 10.0 SDK** or later
- IDE (Visual Studio 2022, VS Code, or Rider)

### Build the Solution

```bash
dotnet build
```

### Run the API (Terminal 1)

```bash
dotnet run --project src/Presentation/API/API.csproj
```

API will be available at: **https://localhost:5001**
Swagger UI: **https://localhost:5001/swagger**

### Run the Gateway (Terminal 2)

```bash
dotnet run --project src/Presentation/ApiGateway/ApiGateway.csproj
```

Gateway will be available at: **https://localhost:5000**

## 📝 Example Requests

### Create a Product (via Gateway)

```bash
curl -X POST https://localhost:5000/gateway/products \
  -H "Content-Type: application/json" \
  -d '{
    "name": "Smartphone",
    "description": "Latest model smartphone",
    "price": 799.99,
    "stock": 50
  }'
```

**Response (201 Created):**
```json
{
  "id": "3fa85f64-5717-4562-b3fc-2c963f66afa6",
  "name": "Smartphone",
  "description": "Latest model smartphone",
  "price": 799.99,
  "stock": 50,
  "createdAt": "2024-01-26T10:30:00Z",
  "updatedAt": "2024-01-26T10:30:00Z"
}
```

### Get All Products (with pagination)

```bash
curl https://localhost:5000/gateway/products?page=1&pageSize=10
```

**Response (200 OK):**
```json
{
  "items": [
    {
      "id": "...",
      "name": "Laptop",
      "description": "High-performance laptop",
      "price": 999.99,
      "stock": 10,
      "createdAt": "...",
      "updatedAt": "..."
    }
  ],
  "page": 1,
  "pageSize": 10,
  "totalCount": 5,
  "totalPages": 1,
  "hasPreviousPage": false,
  "hasNextPage": false
}
```

### Get Product by ID

```bash
curl https://localhost:5000/gateway/products/{id}
```

### Get Products by Price Range

```bash
curl "https://localhost:5000/gateway/products/price-range?min=50&max=500"
```

### Update a Product

```bash
curl -X PUT https://localhost:5000/gateway/products/{id} \
  -H "Content-Type: application/json" \
  -d '{
    "id": "{id}",
    "name": "Updated Product",
    "price": 899.99
  }'
```

**Response: 204 No Content**

### Delete a Product

```bash
curl -X DELETE https://localhost:5000/gateway/products/{id}
```

**Response: 204 No Content**

## 🔍 Validation Examples

### Invalid Product Creation (Name too long)

```bash
curl -X POST https://localhost:5000/gateway/products \
  -H "Content-Type: application/json" \
  -d '{
    "name": "This is a very long product name that exceeds the maximum allowed length of one hundred characters which should fail",
    "description": "Test",
    "price": 99.99,
    "stock": 10
  }'
```

**Response (400 Bad Request):**
```json
{
  "message": "Validation failed",
  "errors": [
    "Name must not exceed 100 characters"
  ]
}
```

### Invalid Product (Negative Price)

```bash
curl -X POST https://localhost:5000/gateway/products \
  -H "Content-Type: application/json" \
  -d '{
    "name": "Test Product",
    "description": "Test",
    "price": -10.00,
    "stock": 5
  }'
```

**Response (400 Bad Request):**
```json
{
  "message": "Validation failed",
  "errors": [
    "Price must be greater than 0"
  ]
}
```

## 🧪 Testing

The solution includes 5 pre-seeded products for immediate testing:
1. Laptop - $999.99
2. Mouse - $29.99
3. Keyboard - $79.99
4. Monitor - $399.99
5. Webcam - $89.99

## 📚 Project Structure Details

### Domain Layer
- **No dependencies** on other layers
- Contains pure business logic
- Implements value objects for type safety
- Domain events for cross-cutting concerns

### Application Layer
- Depends only on Domain
- MediatR handlers for commands and queries
- FluentValidation for input validation
- AutoMapper for DTO mapping

### Infrastructure Layer
- Implements interfaces from Application/Domain
- EF Core for data persistence
- Can be swapped without affecting business logic

### Presentation Layer
- Depends on Application and Infrastructure
- Controllers are thin, delegating to MediatR
- Exception handling middleware for consistent error responses

## 🔐 Security & Best Practices

- **Nullable reference types** enabled
- **Async/await** throughout
- **Logging** with ILogger
- **Health checks** for monitoring
- **API versioning** for evolution
- **CORS** configured (currently allows all for demo)
- **Global exception handling**
- **Input validation** with FluentValidation
- **Domain validation** in entities

## 🎓 Learning Resources

This project demonstrates:
- Clean Architecture by Uncle Bob
- Domain-Driven Design tactical patterns
- CQRS pattern implementation
- MediatR pipeline behaviors
- Repository and Unit of Work patterns
- API Gateway pattern with YARP

## 📄 License

This is a demo/educational project.