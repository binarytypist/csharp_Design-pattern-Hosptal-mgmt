using HospitalManagementSystem.Domain;

namespace HospitalManagementSystem.Command;

public interface ICommand
{
    void Execute();
    void Undo();
}

public sealed class BookAppointmentCommand : ICommand
{
    private readonly Appointment _appointment;
    private AppointmentStatus _previousStatus;

    public BookAppointmentCommand(Appointment appointment)
    {
        _appointment = appointment;
    }

    public void Execute()
    {
        _previousStatus = _appointment.Status;
        _appointment.Status = AppointmentStatus.Confirmed;
        Console.WriteLine($"Appointment {_appointment.Id} booked.");
    }

    public void Undo()
    {
        _appointment.Status = _previousStatus;
        Console.WriteLine($"Booking undone; status is {_appointment.Status}.");
    }
}

public sealed class CancelAppointmentCommand : ICommand
{
    private readonly Appointment _appointment;
    private AppointmentStatus _previousStatus;

    public CancelAppointmentCommand(Appointment appointment)
    {
        _appointment = appointment;
    }

    public void Execute()
    {
        _previousStatus = _appointment.Status;
        _appointment.Status = AppointmentStatus.Cancelled;
        Console.WriteLine($"Appointment {_appointment.Id} cancelled.");
    }

    public void Undo()
    {
        _appointment.Status = _previousStatus;
        Console.WriteLine($"Cancellation undone; status is {_appointment.Status}.");
    }
}

public sealed class AppointmentCommandInvoker
{
    private ICommand? _command;

    public void SetCommand(ICommand command) => _command = command;

    public void Execute() => (_command ?? throw new InvalidOperationException("No command selected.")).Execute();
    public void Undo() => (_command ?? throw new InvalidOperationException("No command selected.")).Undo();
}
