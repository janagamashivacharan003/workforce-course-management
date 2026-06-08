# Workforce Course Management API

An **ASP.NET Core 8 Web API** for managing employee skill development — including courses, enrollments, and completion tracking. Built with Entity Framework Core and SQL Server.

## Tech Stack
- .NET 8 / ASP.NET Core Web API
- Entity Framework Core (Code-First)
- SQL Server
- LINQ, Stored Procedures
- Swagger / OpenAPI

## Features
- Manage domain-specific training courses
- Enroll employees in courses
- Track completion status and progress
- Filter courses by department or skill domain

## Endpoints

| Method | Endpoint | Description |
|--------|----------|-------------|
| GET | /api/courses | List all courses |
| GET | /api/courses/{id} | Get course details |
| POST | /api/courses | Create a course |
| PUT | /api/courses/{id} | Update a course |
| POST | /api/enrollments | Enroll employee in course |
| GET | /api/enrollments/employee/{empId} | Get employee enrollments |
| PUT | /api/enrollments/{id}/complete | Mark enrollment complete |

## Getting Started

`ash
dotnet restore
dotnet ef database update
dotnet run --project WorkforceCourseManagement.Api
`
"@ "Add README"

Push-File workforce-course-management "WorkforceCourseManagement.Api/WorkforceCourseManagement.Api.csproj" @"
<Project Sdk="Microsoft.NET.Sdk.Web">
  <PropertyGroup>
    <TargetFramework>net8.0</TargetFramework>
    <Nullable>enable</Nullable>
    <ImplicitUsings>enable</ImplicitUsings>
  </PropertyGroup>
  <ItemGroup>
    <PackageReference Include="Microsoft.EntityFrameworkCore.SqlServer" Version="8.0.0" />
    <PackageReference Include="Microsoft.EntityFrameworkCore.Tools" Version="8.0.0" />
    <PackageReference Include="Swashbuckle.AspNetCore" Version="6.5.0" />
  </ItemGroup>
</Project>