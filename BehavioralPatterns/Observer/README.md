# Observer — Hospital Management System

## Hospital problem
Notify subscribers when an appointment changes.

## What we implemented
- The subject maintains a list of appointment observers.
- Email and SMS observers react to appointment changes.
- The client notifies all subscribers after a status change.

## Run this solution
```bash
dotnet build HospitalManagementSystem.Observer.sln
dotnet run --project HospitalManagementSystem.Observer.csproj
```
