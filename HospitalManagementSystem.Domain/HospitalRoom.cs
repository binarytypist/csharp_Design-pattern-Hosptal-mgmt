namespace HospitalManagementSystem.Domain;

public sealed class HospitalRoom
{
    public HospitalRoom(string roomNumber, RoomType type, int capacity = 1)
    {
        RoomNumber = roomNumber;
        Type = type;
        Capacity = capacity;
        IsAvailable = true;
    }

    public string RoomNumber { get; }
    public RoomType Type { get; }
    public int Capacity { get; }
    public bool IsAvailable { get; set; }
}
