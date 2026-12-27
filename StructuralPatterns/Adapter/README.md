# Adapter — Hospital Management System

## Hospital problem
Connect an old laboratory system to the hospital system.

## What we implemented
- The legacy laboratory exposes an old string-based API.
- The adapter implements the hospital laboratory interface.
- The adapter translates a medical report into the legacy request.

## Run this solution
```bash
dotnet build HospitalManagementSystem.Adapter.sln
dotnet run --project HospitalManagementSystem.Adapter.csproj
```
