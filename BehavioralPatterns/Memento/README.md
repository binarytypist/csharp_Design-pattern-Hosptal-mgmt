# Memento — Hospital Management System

## Hospital problem
Save and restore a draft patient form.

## What we implemented
- The form creates a memento containing its current values.
- The caretaker stores the memento without inspecting it.
- Restore returns the form to the saved draft state.

## Run this solution
```bash
dotnet build HospitalManagementSystem.Memento.sln
dotnet run --project HospitalManagementSystem.Memento.csproj
```
