using DesignPatterns.CreationalPatterns.AbstractFactory;
using DesignPatterns.StructuralPatterns.Adapter;
using DesignPatterns.BehavioralPatterns.Observer;

Console.WriteLine("=== Design Patterns Demonstrations ===\n");

// 1. Abstract Factory Pattern (Creational)
Console.WriteLine("--- Abstract Factory Pattern ---");
IUIFactory windowsFactory = new WindowsUIFactory();
var windowsApp = new Application(windowsFactory);
Console.WriteLine("Windows Application:");
windowsApp.Render();

Console.WriteLine();
IUIFactory macFactory = new MacUIFactory();
var macApp = new Application(macFactory);
Console.WriteLine("Mac Application:");
macApp.Render();

// 2. Adapter Pattern (Structural)
Console.WriteLine("\n--- Adapter Pattern ---");
var adaptee = new Adaptee();
ITarget adapter = new Adapter(adaptee);
Console.WriteLine($"Client: {adapter.Request()}");

// 3. Observer Pattern (Behavioral)
Console.WriteLine("\n--- Observer Pattern ---");
var newsAgency = new NewsAgency();
var subscriber1 = new Subscriber("Alice");
var subscriber2 = new Subscriber("Bob");

newsAgency.Attach(subscriber1);
newsAgency.Attach(subscriber2);

newsAgency.PublishNews("Breaking: Design Patterns are fun!");

newsAgency.Detach(subscriber1);
newsAgency.PublishNews("Update: New structural patterns added.");

Console.WriteLine("\n=== End of Demonstrations ===");
