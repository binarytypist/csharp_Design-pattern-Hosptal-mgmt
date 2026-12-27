# State — Hospital Management System

## Hospital problem
Change appointment behavior based on its status.

## What we implemented
- Scheduled, confirmed, completed, and cancelled states define different behavior.
- The state manager selects the current state from the appointment.
- Each transition changes the appointment status appropriately.

## Run this solution
```bash
dotnet build HospitalManagementSystem.State.sln
dotnet run --project HospitalManagementSystem.State.csproj
```
