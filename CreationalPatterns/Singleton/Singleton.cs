namespace HospitalManagementSystem.Singleton;

public sealed class HospitalConfiguration
{
    private static readonly Lazy<HospitalConfiguration> LazyInstance = new(() => new HospitalConfiguration());

    private HospitalConfiguration()
    {
        HospitalName = "General Hospital";
        DefaultCurrency = "USD";
        MaxAppointmentsPerDay = 50;
    }

    public static HospitalConfiguration Current => LazyInstance.Value;

    public string HospitalName { get; }
    public string DefaultCurrency { get; }
    public int MaxAppointmentsPerDay { get; }
}
