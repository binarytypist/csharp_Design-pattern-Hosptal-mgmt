namespace DesignPatterns.CreationalPatterns.AbstractFactory;

// Concrete product - Windows Button
public class WindowsButton : IButton
{
    public void Paint()
    {
        Console.WriteLine("Rendering a Windows style button");
    }
}

// Concrete product - Windows Checkbox
public class WindowsCheckbox : ICheckbox
{
    public void Paint()
    {
        Console.WriteLine("Rendering a Windows style checkbox");
    }
}

// Concrete product - Mac Button
public class MacButton : IButton
{
    public void Paint()
    {
        Console.WriteLine("Rendering a Mac style button");
    }
}

// Concrete product - Mac Checkbox
public class MacCheckbox : ICheckbox
{
    public void Paint()
    {
        Console.WriteLine("Rendering a Mac style checkbox");
    }
}
