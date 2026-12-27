# Strategy — Hospital Management System

## Hospital problem
Calculate bills using different pricing rules.

## What we implemented
- Standard, insurance, and emergency strategies define different calculations.
- The billing context delegates to the selected strategy.
- The strategy can be changed at runtime without modifying the invoice.

## Run this solution
```bash
dotnet build HospitalManagementSystem.Strategy.sln
dotnet run --project HospitalManagementSystem.Strategy.csproj
```
