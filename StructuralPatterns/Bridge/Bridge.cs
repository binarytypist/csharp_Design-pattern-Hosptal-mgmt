using HospitalManagementSystem.Domain;

namespace HospitalManagementSystem.Bridge;

public interface INotificationMessage
{
    string GetMessage();
}

public sealed class AppointmentMessage : INotificationMessage
{
    private readonly Appointment _appointment;

    public AppointmentMessage(Appointment appointment)
    {
        _appointment = appointment;
    }

    public string GetMessage() => $"Appointment {_appointment.Id} is {_appointment.Status}.";
}

public sealed class PaymentMessage : INotificationMessage
{
    private readonly Payment _payment;

    public PaymentMessage(Payment payment)
    {
        _payment = payment;
    }

    public string GetMessage() => $"Payment {_payment.Id} is {_payment.Status}.";
}

public interface INotificationChannel
{
    void Send(string message);
}

public sealed class EmailChannel : INotificationChannel
{
    public void Send(string message) => Console.WriteLine($"Email: {message}");
}

public sealed class SmsChannel : INotificationChannel
{
    public void Send(string message) => Console.WriteLine($"SMS: {message}");
}

public abstract class NotificationBridge
{
    private readonly INotificationMessage _message;
    private readonly INotificationChannel _channel;

    protected NotificationBridge(INotificationMessage message, INotificationChannel channel)
    {
        _message = message;
        _channel = channel;
    }

    public void Send() => _channel.Send(_message.GetMessage());
}

public sealed class AppointmentNotification : NotificationBridge
{
    public AppointmentNotification(INotificationMessage message, INotificationChannel channel) : base(message, channel) { }
}

public sealed class PaymentNotification : NotificationBridge
{
    public PaymentNotification(INotificationMessage message, INotificationChannel channel) : base(message, channel) { }
}
