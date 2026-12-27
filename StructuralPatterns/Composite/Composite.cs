using HospitalManagementSystem.Domain;

namespace HospitalManagementSystem.Composite;

public interface IHospitalDepartment
{
    string GetName();
    decimal GetMonthlyCost();
    void Display(string indent);
}

public sealed class Department : IHospitalDepartment
{
    private readonly string _name;
    private readonly Doctor _doctor;
    private readonly decimal _monthlyCost;

    public Department(string name, Doctor doctor, decimal monthlyCost)
    {
        _name = name;
        _doctor = doctor;
        _monthlyCost = monthlyCost;
    }

    public string GetName() => _name;
    public decimal GetMonthlyCost() => _monthlyCost;

    public void Display(string indent) =>
        Console.WriteLine($"{indent}- {_name}: {_doctor.FullName} ({_monthlyCost:C}/month)");
}

public sealed class DepartmentGroup : IHospitalDepartment
{
    private readonly string _name;
    private readonly List<IHospitalDepartment> _children = new();

    public DepartmentGroup(string name)
    {
        _name = name;
    }

    public void Add(IHospitalDepartment department) => _children.Add(department);
    public string GetName() => _name;

    public decimal GetMonthlyCost() => _children.Sum(child => child.GetMonthlyCost());

    public void Display(string indent)
    {
        Console.WriteLine($"{indent}+ {_name}");
        foreach (IHospitalDepartment child in _children)
        {
            child.Display(indent + "  ");
        }
    }
}
