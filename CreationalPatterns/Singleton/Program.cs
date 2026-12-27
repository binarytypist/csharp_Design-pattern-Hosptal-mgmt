using HospitalManagementSystem.Singleton;

HospitalConfiguration first = HospitalConfiguration.Current;
HospitalConfiguration second = HospitalConfiguration.Current;

Console.WriteLine($"Hospital: {first.HospitalName}");
Console.WriteLine($"Same configuration instance: {ReferenceEquals(first, second)}");
