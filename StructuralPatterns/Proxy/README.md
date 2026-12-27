# Proxy — Hospital Management System

## Hospital problem
Control access to a patient's medical report.

## What we implemented
- The real service stores and returns medical reports.
- The proxy checks the requesting role before delegation.
- Unauthorized requests are rejected without exposing the real service.

## Run this solution
```bash
dotnet build HospitalManagementSystem.Proxy.sln
dotnet run --project HospitalManagementSystem.Proxy.csproj
```
