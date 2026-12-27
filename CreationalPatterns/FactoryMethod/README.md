# Factory Method — Hospital Management System

## Hospital problem
Create an appointment for a dentist or a cardiologist without coupling the client to a concrete doctor.

## What we implemented
- An abstract appointment factory defines the creation step.
- Dentist and cardiologist factories supply the appropriate doctor.
- The client works with the same appointment creation API.

## Run this solution
```bash
dotnet build HospitalManagementSystem.FactoryMethod.sln
dotnet run --project HospitalManagementSystem.FactoryMethod.csproj
```
