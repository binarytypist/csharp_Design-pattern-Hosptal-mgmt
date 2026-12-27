using HospitalManagementSystem.Domain;

namespace HospitalManagementSystem.FactoryMethod;

public abstract class AppointmentFactory
{
    public Appointment CreateAppointment(Patient patient, string doctorName, int appointmentId)
    {
        Doctor doctor = CreateDoctor(doctorName);
        return new Appointment(appointmentId, patient, doctor, DateTime.UtcNow.AddDays(1));
    }

    protected abstract Doctor CreateDoctor(string doctorName);
}

public sealed class DentistAppointmentFactory : AppointmentFactory
{
    protected override Doctor CreateDoctor(string doctorName) =>
        new(1, doctorName, DoctorSpecialization.Dentistry);
}

public sealed class CardiologistAppointmentFactory : AppointmentFactory
{
    protected override Doctor CreateDoctor(string doctorName) =>
        new(2, doctorName, DoctorSpecialization.Cardiology);
}
