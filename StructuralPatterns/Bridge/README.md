# Bridge — Hospital Management System

## Hospital problem
Separate notification types from delivery channels.

## What we implemented
- Appointment and payment messages represent notification content.
- Email and SMS channels represent delivery mechanisms.
- The bridge combines either message with either channel independently.

## Run this solution
```bash
dotnet build HospitalManagementSystem.Bridge.sln
dotnet run --project HospitalManagementSystem.Bridge.csproj
```
