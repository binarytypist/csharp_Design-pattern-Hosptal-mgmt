namespace DesignPatterns.StructuralPatterns.Adapter;

// Target interface that the client expects
public interface ITarget
{
    string Request();
}

// Adaptee - existing class with a different interface
public class Adaptee
{
    public string SpecificRequest()
    {
        return "Specific request from Adaptee";
    }
}

// Adapter - makes Adaptee compatible with ITarget
public class Adapter : ITarget
{
    private readonly Adaptee _adaptee;

    public Adapter(Adaptee adaptee)
    {
        _adaptee = adaptee;
    }

    public string Request()
    {
        return $"Adapter: ( {_adaptee.SpecificRequest()} )";
    }
}
