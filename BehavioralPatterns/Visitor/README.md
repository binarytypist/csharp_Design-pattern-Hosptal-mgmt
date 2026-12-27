# Visitor — Hospital Management System

## Hospital problem
Generate different reports from hospital entities.

## What we implemented
- Each hospital entity accepts a visitor through double dispatch.
- The report visitor defines operations for patient, doctor, and invoice entities.
- New report operations can be added without changing the entities.

## Run this solution
```bash
dotnet build HospitalManagementSystem.Visitor.sln
dotnet run --project HospitalManagementSystem.Visitor.csproj
```
