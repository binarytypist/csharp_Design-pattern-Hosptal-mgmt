using HospitalManagementSystem.Domain;

namespace HospitalManagementSystem.Interpreter;

public interface IHospitalSearchExpression
{
    bool Interpret(Appointment appointment);
}

public sealed class PatientNameExpression : IHospitalSearchExpression
{
    private readonly string _name;

    public PatientNameExpression(string name)
    {
        _name = name;
    }

    public bool Interpret(Appointment appointment) =>
        appointment.Patient.FullName.Contains(_name, StringComparison.OrdinalIgnoreCase);
}

public sealed class DoctorSpecializationExpression : IHospitalSearchExpression
{
    private readonly DoctorSpecialization _specialization;

    public DoctorSpecializationExpression(DoctorSpecialization specialization)
    {
        _specialization = specialization;
    }

    public bool Interpret(Appointment appointment) => appointment.Doctor.Specialization == _specialization;
}

public sealed class AndExpression : IHospitalSearchExpression
{
    private readonly IHospitalSearchExpression _left;
    private readonly IHospitalSearchExpression _right;

    public AndExpression(IHospitalSearchExpression left, IHospitalSearchExpression right)
    {
        _left = left;
        _right = right;
    }

    public bool Interpret(Appointment appointment) => _left.Interpret(appointment) && _right.Interpret(appointment);
}
