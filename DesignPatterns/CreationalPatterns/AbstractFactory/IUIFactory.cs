namespace DesignPatterns.CreationalPatterns.AbstractFactory;

// Abstract Factory interface
public interface IUIFactory
{
    IButton CreateButton();
    ICheckbox CreateCheckbox();
}

// Abstract product - Button
public interface IButton
{
    void Paint();
}

// Abstract product - Checkbox
public interface ICheckbox
{
    void Paint();
}
