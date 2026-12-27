# Singleton — Hospital Management System

## Hospital problem
Maintain one shared hospital configuration object across the application.

## What we implemented
- The configuration has a private constructor.
- A lazy static instance is created only when first requested.
- All callers receive the same configuration instance.

## Run this solution
```bash
dotnet build HospitalManagementSystem.Singleton.sln
dotnet run --project HospitalManagementSystem.Singleton.csproj
```
