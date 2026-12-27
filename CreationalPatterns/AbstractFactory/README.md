# Abstract Factory — Hospital Management System

## Hospital problem
Create related registration and billing services for a public or private hospital.

## What we implemented
- A factory interface creates families of hospital services.
- Public and private factories provide consistent service families.
- The client receives registration and billing objects without concrete instantiation.

## Run this solution
```bash
dotnet build HospitalManagementSystem.AbstractFactory.sln
dotnet run --project HospitalManagementSystem.AbstractFactory.csproj
```
