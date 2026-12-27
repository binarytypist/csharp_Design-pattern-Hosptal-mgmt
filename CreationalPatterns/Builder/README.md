# Builder — Hospital Management System

## Hospital problem
Build a patient admission form step by step without a large constructor.

## What we implemented
- A builder collects patient, doctor, room, and insurance details.
- Each step returns the builder for a readable sequence.
- Build validates required values and creates the admission form.

## Run this solution
```bash
dotnet build HospitalManagementSystem.Builder.sln
dotnet run --project HospitalManagementSystem.Builder.csproj
```
