# Mediator — Hospital Management System

## Hospital problem
Coordinate communication between hospital departments.

## What we implemented
- Departments communicate through a mediator instead of each other.
- The mediator coordinates reception, doctor, and billing responses.
- The client sends one appointment request to the mediator.

## Run this solution
```bash
dotnet build HospitalManagementSystem.Mediator.sln
dotnet run --project HospitalManagementSystem.Mediator.csproj
```
