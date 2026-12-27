namespace HospitalManagementSystem.Domain;

public sealed class Notification
{
    public Notification(int id, string recipient, string message, NotificationChannel channel)
    {
        Id = id;
        Recipient = recipient;
        Message = message;
        Channel = channel;
    }

    public int Id { get; }
    public string Recipient { get; }
    public string Message { get; }
    public NotificationChannel Channel { get; }
    public bool IsSent { get; set; }
}
