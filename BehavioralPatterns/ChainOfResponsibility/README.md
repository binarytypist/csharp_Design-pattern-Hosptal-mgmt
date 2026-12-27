# Chain of Responsibility — Hospital Management System

## Hospital problem
Pass a patient request through reception, doctor, and finance approval levels.

## What we implemented
- Each approval handler can delegate to the next handler.
- Handlers can approve or reject a request independently.
- The client sends the request to the first handler in the chain.

## Run this solution
```bash
dotnet build HospitalManagementSystem.ChainOfResponsibility.sln
dotnet run --project HospitalManagementSystem.ChainOfResponsibility.csproj
```
