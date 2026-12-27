# Command — Hospital Management System

## Hospital problem
Represent booking or cancelling an appointment as a command.

## What we implemented
- Booking and cancellation commands encapsulate appointment operations.
- An invoker executes and undoes the selected command.
- Each command remembers the previous status for undo.

## Run this solution
```bash
dotnet build HospitalManagementSystem.Command.sln
dotnet run --project HospitalManagementSystem.Command.csproj
```
