namespace DesignPatterns.CreationalPatterns.AbstractFactory;

// Client code - uses the abstract factory
public class Application
{
    private readonly IButton _button;
    private readonly ICheckbox _checkbox;

    public Application(IUIFactory factory)
    {
        _button = factory.CreateButton();
        _checkbox = factory.CreateCheckbox();
    }

    public void Render()
    {
        _button.Paint();
        _checkbox.Paint();
    }
}
