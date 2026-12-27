# Template Method — Hospital Management System

## Hospital problem
Define the steps of patient admission.

## What we implemented
- The base class defines the admission workflow.
- Concrete admissions customize validation and room assignment.
- Shared appointment and notification steps remain in the template.

## Run this solution
```bash
dotnet build HospitalManagementSystem.TemplateMethod.sln
dotnet run --project HospitalManagementSystem.TemplateMethod.csproj
```
