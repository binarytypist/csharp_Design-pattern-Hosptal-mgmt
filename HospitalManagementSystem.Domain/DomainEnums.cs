namespace HospitalManagementSystem.Domain;

public enum DoctorSpecialization
{
    GeneralMedicine,
    Dentistry,
    Cardiology,
    Pediatrics,
    Neurology
}

public enum RoomType
{
    General,
    Private,
    Emergency,
    Isolation
}

public enum AppointmentStatus
{
    Scheduled,
    Confirmed,
    Completed,
    Cancelled
}

public enum InvoiceStatus
{
    Draft,
    Issued,
    Paid
}

public enum PaymentStatus
{
    Pending,
    Completed,
    Failed
}

public enum NotificationChannel
{
    Email,
    Sms
}
