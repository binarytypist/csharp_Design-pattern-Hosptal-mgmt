# Hospital Management System — Design Patterns in C#

A clean collection of 23 independent .NET 11 console solutions. Every pattern uses the same hospital business model and solves a different hospital problem.

## Business objects

The shared `HospitalManagementSystem.Domain` project contains:

- `Patient`
- `Doctor`
- `Appointment`
- `MedicalReport`
- `HospitalRoom`
- `Invoice`
- `Payment`
- `Notification`

It also contains the enums used by those objects, such as `DoctorSpecialization`, `RoomType`, `AppointmentStatus`, and `NotificationChannel`.

## Repository structure

```text
CSDesignPatern/
├── HospitalManagementSystem.Domain/
├── CreationalPatterns/
│   ├── FactoryMethod/
│   ├── AbstractFactory/
│   ├── Builder/
│   ├── Prototype/
│   └── Singleton/
├── StructuralPatterns/
│   ├── Adapter/
│   ├── Bridge/
│   ├── Composite/
│   ├── Decorator/
│   ├── Facade/
│   ├── Flyweight/
│   └── Proxy/
└── BehavioralPatterns/
    ├── ChainOfResponsibility/
    ├── Command/
    ├── Interpreter/
    ├── Iterator/
    ├── Mediator/
    ├── Memento/
    ├── Observer/
    ├── State/
    ├── Strategy/
    ├── TemplateMethod/
    └── Visitor/
```

Each pattern folder contains its own solution (`.sln`), console project (`.csproj`), implementation, `Program.cs` demo, and `README.md`.

## Creational patterns

| Pattern | Hospital example | Solution |
| --- | --- | --- |
| Factory Method | Create an appointment for a dentist or cardiologist | [FactoryMethod](CreationalPatterns/FactoryMethod/HospitalManagementSystem.FactoryMethod.sln) |
| Abstract Factory | Create related services for a public or private hospital | [AbstractFactory](CreationalPatterns/AbstractFactory/HospitalManagementSystem.AbstractFactory.sln) |
| Builder | Build a patient admission form step by step | [Builder](CreationalPatterns/Builder/HospitalManagementSystem.Builder.sln) |
| Prototype | Copy an existing medical report template | [Prototype](CreationalPatterns/Prototype/HospitalManagementSystem.Prototype.sln) |
| Singleton | Maintain one shared hospital configuration object | [Singleton](CreationalPatterns/Singleton/HospitalManagementSystem.Singleton.sln) |

## Structural patterns

| Pattern | Hospital example | Solution |
| --- | --- | --- |
| Adapter | Connect an old laboratory system to the hospital system | [Adapter](StructuralPatterns/Adapter/HospitalManagementSystem.Adapter.sln) |
| Bridge | Separate notification types from delivery channels | [Bridge](StructuralPatterns/Bridge/HospitalManagementSystem.Bridge.sln) |
| Composite | Organize hospital departments and subdepartments | [Composite](StructuralPatterns/Composite/HospitalManagementSystem.Composite.sln) |
| Decorator | Add extra services to a hospital room bill | [Decorator](StructuralPatterns/Decorator/HospitalManagementSystem.Decorator.sln) |
| Facade | Provide one method for admitting a patient | [Facade](StructuralPatterns/Facade/HospitalManagementSystem.Facade.sln) |
| Flyweight | Share common medical procedure descriptions | [Flyweight](StructuralPatterns/Flyweight/HospitalManagementSystem.Flyweight.sln) |
| Proxy | Control access to a patient's medical report | [Proxy](StructuralPatterns/Proxy/HospitalManagementSystem.Proxy.sln) |

## Behavioral patterns

| Pattern | Hospital example | Solution |
| --- | --- | --- |
| Chain of Responsibility | Pass a patient request through approval levels | [ChainOfResponsibility](BehavioralPatterns/ChainOfResponsibility/HospitalManagementSystem.ChainOfResponsibility.sln) |
| Command | Represent booking or cancelling an appointment as a command | [Command](BehavioralPatterns/Command/HospitalManagementSystem.Command.sln) |
| Interpreter | Evaluate simple hospital search rules | [Interpreter](BehavioralPatterns/Interpreter/HospitalManagementSystem.Interpreter.sln) |
| Iterator | Traverse a collection of patients | [Iterator](BehavioralPatterns/Iterator/HospitalManagementSystem.Iterator.sln) |
| Mediator | Coordinate communication between hospital departments | [Mediator](BehavioralPatterns/Mediator/HospitalManagementSystem.Mediator.sln) |
| Memento | Save and restore a draft patient form | [Memento](BehavioralPatterns/Memento/HospitalManagementSystem.Memento.sln) |
| Observer | Notify subscribers when an appointment changes | [Observer](BehavioralPatterns/Observer/HospitalManagementSystem.Observer.sln) |
| State | Change appointment behavior based on its status | [State](BehavioralPatterns/State/HospitalManagementSystem.State.sln) |
| Strategy | Calculate bills using different pricing rules | [Strategy](BehavioralPatterns/Strategy/HospitalManagementSystem.Strategy.sln) |
| Template Method | Define the steps of patient admission | [TemplateMethod](BehavioralPatterns/TemplateMethod/HospitalManagementSystem.TemplateMethod.sln) |
| Visitor | Generate different reports from hospital entities | [Visitor](BehavioralPatterns/Visitor/HospitalManagementSystem.Visitor.sln) |

## Run a pattern

Install the .NET 11 SDK, open a pattern folder, and run its solution:

```bash
dotnet build HospitalManagementSystem.FactoryMethod.sln
dotnet run --project HospitalManagementSystem.FactoryMethod.csproj
```

Each pattern README explains the hospital problem, the implementation, and the commands for that solution.

## What we have done

- Created one shared hospital domain with all eight requested business objects.
- Added five creational, seven structural, and eleven behavioral pattern solutions.
- Kept every pattern independent so it can be opened and run separately.
- Added a runnable console demonstration and a README to every pattern.
- Used nullable reference types and implicit usings throughout the .NET 11 projects.
