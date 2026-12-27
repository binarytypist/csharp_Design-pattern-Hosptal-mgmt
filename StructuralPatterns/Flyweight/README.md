# Flyweight — Hospital Management System

## Hospital problem
Share common medical procedure descriptions between hospital contexts.

## What we implemented
- A flyweight factory caches procedure descriptions by code.
- Contexts keep patient and room-specific data.
- Repeated procedures reuse the same description object.

## Run this solution
```bash
dotnet build HospitalManagementSystem.Flyweight.sln
dotnet run --project HospitalManagementSystem.Flyweight.csproj
```
