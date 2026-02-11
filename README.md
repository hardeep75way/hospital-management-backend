# Hospital Management System - Backend API

A robust ASP.NET Core Web API for managing hospital operations including appointments, doctors, patients, and departments with role-based authentication and authorization.

## 🚀 Features

- **Authentication & Authorization**: JWT-based authentication with role-based access control (Admin, Doctor, Patient)
- **User Management**: Secure registration and login with BCrypt password hashing
- **Doctor Management**: CRUD operations for doctors with Excel bulk import functionality
- **Department Management**: Manage hospital departments and their associated doctors
- **Appointment System**: Complete appointment scheduling with conflict detection and status management
- **Patient Management**: Auto-creation of patient profiles linked to user accounts
- **Excel Import**: Bulk upload doctors via Excel files with validation
- **Global Exception Handling**: Centralized error handling with custom business exceptions
- **Clean Architecture**: Separation of concerns with Application, Domain, and Infrastructure layers

## 🛠️ Technology Stack

- **.NET Core 8.0**: Latest long-term support version
- **ASP.NET Core Web API**: RESTful API framework
- **Entity Framework Core**: ORM for database operations
- **MySQL 8.0.21**: Relational database
- **JWT Bearer Authentication**: Secure token-based authentication
- **BCrypt.Net**: Password hashing library
- **EPPlus**: Excel file processing
- **Swagger/OpenAPI**: API documentation

## 📋 Prerequisites

- .NET SDK 8.0 or later
- MySQL Server 8.0 or later
- Visual Studio 2022, Rider, or VS Code
- Postman or similar API testing tool (optional)

## ⚙️ Installation & Setup

### 1. Clone the Repository

```bash
git clone <repository-url>
cd Hospital_Management_Backend
```

### 2. Configure Database Connection

Update the connection string in `appsettings.json`:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost;Port=3306;Database=HospitalManagementDB;Uid=root;Pwd=yourpassword;"
  }
}
```

### 3. Apply Migrations

```bash
cd Hospital_Management
dotnet ef database update
```

### 4. Run the Application

```bash
dotnet run
```

The API will be available at `https://localhost:7027`

### 5. Access API Documentation

Navigate to `https://localhost:7027/swagger` to view the Swagger UI documentation.

## 🗂️ Project Structure

```
Hospital_Management/
├── Application/
│   ├── DTOs/                    # Data Transfer Objects
│   ├── Interfaces/              # Service and Repository Interfaces
│   ├── Services/                # Business Logic Services
│   ├── Validators/              # Input Validation Logic
│   └── Mappers/                 # Entity-DTO Mapping
├── Domain/
│   ├── Entities/                # Database Entity Models
│   └── Enums/                   # Enumeration Types
├── Infrastructure/
│   ├── Data/                    # DbContext and Database Seeding
│   └── Repositories/            # Data Access Layer
├── Controllers/                 # API Endpoints
├── Middleware/                  # Custom Middleware
├── Helpers/                     # Utility Classes
└── Migrations/                  # EF Core Migrations
```

## 🔐 Authentication

### Register a New User

```http
POST /api/auth/register
Content-Type: application/json

{
  "name": "John Doe",
  "email": "john@example.com",
  "password": "SecurePass123",
  "role": 3
}
```

**Roles:**
- `1` = Admin
- `2` = Doctor
- `3` = Patient

### Login

```http
POST /api/auth/login
Content-Type: application/json

{
  "email": "john@example.com",
  "password": "SecurePass123"
}
```

**Response:**
```json
{
  "token": "eyJhbGciOiJIUzI1NiIs...",
  "userId": "guid",
  "name": "John Doe",
  "email": "john@example.com",
  "role": 3
}
```

### Using the Token

Include the JWT token in the Authorization header for protected endpoints:

```http
Authorization: Bearer eyJhbGciOiJIUzI1NiIs...
```

## 📡 API Endpoints

### Authentication
- `POST /api/auth/register` - Register new user
- `POST /api/auth/login` - User login

### Departments
- `GET /api/admin/departments` - Get all departments
- `GET /api/admin/departments/{id}` - Get department by ID
- `POST /api/admin/departments` - Create department (Admin only)
- `PUT /api/admin/departments/{id}` - Update department (Admin only)
- `DELETE /api/admin/departments/{id}` - Delete department (Admin only)

### Doctors
- `GET /api/doctors` - Get all doctors (public)
- `GET /api/admin/doctors` - Get all doctors (Admin)
- `GET /api/admin/doctors/{id}` - Get doctor by ID
- `POST /api/admin/doctors` - Create doctor (Admin only)
- `PUT /api/admin/doctors/{id}` - Update doctor (Admin only)
- `DELETE /api/admin/doctors/{id}` - Delete doctor (Admin only)
- `POST /api/admin/doctors/upload-excel` - Bulk upload doctors (Admin only)

### Appointments
- `POST /api/appointments` - Book appointment (Patient only)
- `GET /api/appointments/my` - Get patient's appointments (Patient only)
- `GET /api/doctor/appointments` - Get doctor's appointments (Doctor only)
- `PATCH /api/appointments/{id}/status` - Update appointment status (Doctor only)

## 📊 Database Schema

### Key Entities

**Users**
- Id, Name, Email, PasswordHash, Role, CreatedAt

**Patients**
- Id, Name, Email, UserId, CreatedAt

**Doctors**
- Id, Name, Email, Specialization, DepartmentId, UserId, CreatedAt

**Departments**
- Id, Name, CreatedAt

**Appointments**
- Id, PatientId, DoctorId, DepartmentId, AppointmentDateTime, Status, CreatedAt

### Enumerations

**UserRole**
- Admin = 1
- Doctor = 2
- Patient = 3

**AppointmentStatus**
- Scheduled = 1
- InProgress = 2
- Completed = 3
- Cancelled = 4

## 📤 Excel Upload Format

For bulk doctor uploads, use an Excel file with the following columns (exact case and order):

| Name | Email | Password | Specialization | DepartmentName |
|------|-------|----------|----------------|----------------|
| Dr. Smith | smith@hospital.com | Pass123 | Cardiology | Cardiology |
| Dr. Jones | jones@hospital.com | Pass456 | Neurology | Neurology |

**Important Notes:**
- Headers are case-sensitive
- DepartmentName must match existing department names
- All fields are required

## 🔧 Configuration

### JWT Settings (`appsettings.json`)

```json
{
  "Jwt": {
    "Key": "your-super-secret-key-minimum-32-characters-long",
    "Issuer": "HospitalManagementAPI",
    "Audience": "HospitalManagementClient",
    "ExpiryInHours": 24
  }
}
```

### CORS Configuration

The API allows CORS from the Angular frontend by default. Update in `Program.cs` if needed.

## 🛡️ Security Features

- Passwords are hashed using BCrypt with automatic salt generation
- JWT tokens with configurable expiration
- Role-based authorization on all protected endpoints
- User ID resolved from JWT claims for data isolation
- Global exception handling to prevent information leakage

## 🧪 Testing

### Using Swagger UI

1. Navigate to `https://localhost:7027/swagger`
2. Click "Authorize" and enter: `Bearer <your-token>`
3. Test endpoints directly from the browser

### Using Postman or HTTP files

Use the included `Hospital_Management.http` file with VS Code REST Client extension or import into Postman.

## 🐛 Error Handling

The API uses standardized error responses:

```json
{
  "StatusCode": 400,
  "Message": "Business Rule Violation",
  "Details": "Appointment date must be in the future",
  "Timestamp": "2026-02-11T14:57:39.407006Z"
}
```

**Common Status Codes:**
- `200` - Success
- `201` - Created
- `400` - Bad Request / Validation Error
- `401` - Unauthorized
- `403` - Forbidden
- `404` - Not Found
- `500` - Internal Server Error

## 🚀 Deployment

### Production Considerations

1. Update connection strings for production database
2. Change JWT secret key to a strong, unique value
3. Enable HTTPS and configure SSL certificates
4. Set appropriate CORS origins
5. Configure logging (Application Insights, Serilog, etc.)
6. Enable rate limiting
7. Set up database backups

### Docker Deployment (Optional)

```dockerfile
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
EXPOSE 80
EXPOSE 443

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY ["Hospital_Management.csproj", "./"]
RUN dotnet restore
COPY . .
RUN dotnet build -c Release -o /app/build

FROM build AS publish
RUN dotnet publish -c Release -o /app/publish

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "Hospital_Management.dll"]
```

## 📝 License

This project is part of an assessment and is intended for educational purposes.

## 👥 Support

For issues or questions, please contact the development team or create an issue in the repository.
