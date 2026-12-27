using HospitalManagementSystem.Domain;

namespace HospitalManagementSystem.State;

public interface IAppointmentState
{
    void Handle(Appointment appointment);
}

public sealed class ScheduledState : IAppointmentState
{
    public void Handle(Appointment appointment)
    {
        appointment.Status = AppointmentStatus.Confirmed;
        Console.WriteLine("Scheduled appointment confirmed.");
    }
}

public sealed class ConfirmedState : IAppointmentState
{
    public void Handle(Appointment appointment)
    {
        appointment.Status = AppointmentStatus.Completed;
        Console.WriteLine("Confirmed appointment completed.");
    }
}

public sealed class CompletedState : IAppointmentState
{
    public void Handle(Appointment appointment) => Console.WriteLine("Appointment is already completed.");
}

public sealed class CancelledState : IAppointmentState
{
    public void Handle(Appointment appointment) => Console.WriteLine("Cancelled appointment cannot be processed.");
}

public sealed class AppointmentStateManager
{
    public void Process(Appointment appointment)
    {
        IAppointmentState state = appointment.Status switch
        {
            AppointmentStatus.Scheduled => new ScheduledState(),
            AppointmentStatus.Confirmed => new ConfirmedState(),
            AppointmentStatus.Completed => new CompletedState(),
            AppointmentStatus.Cancelled => new CancelledState(),
            _ => throw new ArgumentOutOfRangeException(nameof(appointment))
        };
        state.Handle(appointment);
    }
}
