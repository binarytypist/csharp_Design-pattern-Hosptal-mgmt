# Design Patterns in C#

A clean implementation of Gang of Four (GoF) design patterns in C# .NET 11.

## Project Structure

```
DesignPatterns/
├── CreationalPatterns/
│   └── AbstractFactory/
│       ├── IUIFactory.cs          # Abstract factory & product interfaces
│       ├── ConcreteProducts.cs    # Windows & Mac UI elements
│       ├── ConcreteFactories.cs   # Windows & Mac factories
│       └── Application.cs         # Client code
├── StructuralPatterns/
│   └── Adapter/
│       └── Adapter.cs             # Adapter pattern implementation
└── BehavioralPatterns/
    └── Observer/
        └── Observer.cs            # Observer pattern implementation
```

## Patterns Included

### Creational Patterns
- **Abstract Factory** — Provides an interface for creating families of related objects without specifying their concrete classes. Demonstrated with Windows/Mac UI factories.

### Structural Patterns
- **Adapter** — Converts the interface of a class into another interface clients expect. Demonstrated with a legacy `Adaptee` wrapped by an `Adapter`.

### Behavioral Patterns
- **Observer** — Defines a one-to-many dependency so that when one object changes state, all its dependents are notified. Demonstrated with a news agency and subscribers.

## Getting Started

```bash
# Restore and build
 dotnet build

# Run the demonstrations
 dotnet run --project DesignPatterns
```

## Requirements

- .NET 11.0 or later
- C# 12 or later
