# PlantTracker Minimal API

A lightweight .NET minimal API for tracking plants, built with modern .NET practices utilizing [FastEndpoints](https://fast-endpoints.com/)

## Features

- 🌱 Plant management (CRUD operations)
- 📱 RESTful API endpoints
- 📄 API documentation with Swagger/OpenAPI

## Tech Stack

- .NET 9.0
- ASP.NET Core Minimal APIs
- Entity Framework Core
- SQL Server / SQLite
- Swagger/OpenAPI for documentation

## Getting Started

### Prerequisites

- .NET 9.0 SDK
- SQL Server or SQLite (for development)
- Visual Studio Code or Visual Studio

### Installation

1. Clone the repository:
```bash
git clone https://github.com/ckonkol1/dotnet-api-minimal.git
cd dotnet-projects/dotnet-api-minimal
```

2. Restore dependencies:
```bash
dotnet restore
```

3. Build the project
```bash
dotnet build
```

4. Run the application:
```bash
dotnet run
```

The API will be available at `https://localhost:7035` and `http://localhost:5234`.


## API Endpoints

The table below lists the available Web API endpoints. Complete endpoint documentation is also available in the OpenAPI specification file (PlantTracker.WebApi.json) and through the interactive Scalar UI that launches automatically when running the Web API.

| Method | Endpoint | Description |
|--------|----------------|----------------|
| GET    | `/plant`       | Get all plants |
| GET    | `/plant/{id}`  | Get plant      |
| PUT    | `/plant`       | Create plant   |
| PATCH  | `/plant/{id}`  | Update plant   |
| DELETE | `/plant/{id}`  | Delete plant   |

## Plant Table

The table below shows the Plant table structure: column names, data types, and required fields.

| Column | Data Type | Description | Required |
|--------|----------------|----------------|---- |
| Id                    | `string`          | Id of the plant. Value must be a Guid.             | ✅ |
| CommonName            | `string`          | Common Name of the plant.                          | ✅ |
| ScientificName        | `string`          | Scienific Name of the plant.                       | ✅ |
| Age                   | `int`             | Age of plant in years.                             | ✅ |
| Duration              | `string`          | Duration of plant (i.e. Annual, Perennial, Unknown)| ✅ |
| CreatedDateUtc        | `DateTimeOffset`  | Created Date and time of the record in UTC         | ✅ |
| ModifiedDateUtc       | `DateTimeOffset`  | Modified Date and time of the record in UTC        | ✅ |

## Development

### API Documentation

Once the application is running, visit:
- Swagger UI: `https://localhost:7035/swagger`
- OpenAPI spec: `https://localhost:7035/swagger/v1/swagger.json`

## Project Structure

```
dotnet-api-clean-architecture/
├── .github/
├── src/
│   ├── PlantTracker.WebApi.csproj/
│   │   ├── Constants/
│   │   ├── Endpoints/
│   │   ├── Interfaces/
│   │   ├── Mappings/
│   │   ├── Models/
│   │   ├── Repository/
│   │   ├── Validations/
│   │   └── Program.cs
├── tests/
├── .gitignore
└── README.md
```

## Support

For support, please open an issue in the GitHub repository or contact bytesizebrews@gmail.com