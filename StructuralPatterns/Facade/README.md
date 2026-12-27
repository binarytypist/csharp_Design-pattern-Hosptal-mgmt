# Facade — Hospital Management System

## Hospital problem
Provide one method for admitting a patient.

## What we implemented
- The facade coordinates appointment, room, and notification services.
- The client calls one admission method.
- Internal service coordination remains hidden behind the facade.

## Run this solution
```bash
dotnet build HospitalManagementSystem.Facade.sln
dotnet run --project HospitalManagementSystem.Facade.csproj
```
