# Composite — Hospital Management System

## Hospital problem
Organize hospital departments and subdepartments as a tree.

## What we implemented
- A department interface is shared by leaves and groups.
- A department group can contain other departments or groups.
- Cost calculation and display work recursively through the tree.

## Run this solution
```bash
dotnet build HospitalManagementSystem.Composite.sln
dotnet run --project HospitalManagementSystem.Composite.csproj
```
