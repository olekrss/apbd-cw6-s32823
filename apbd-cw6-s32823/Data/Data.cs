using apbd_cw6_s32823.Models;

namespace apbd_cw6_s32823.Data;

public static class Data
{
    public static List<Room> Rooms { get; set; } = new List<Room>()
    {
        new Room { Id = 1, Name = "Lab 101", BuildingCode = "A", Floor = 1, Capacity = 30, HasProjector = true, IsActive = true },
        new Room { Id = 2, Name = "Conference Room A", BuildingCode = "A", Floor = 1, Capacity = 10, HasProjector = true, IsActive = true },
        new Room { Id = 3, Name = "Workshop 201", BuildingCode = "B", Floor = 2, Capacity = 20, HasProjector = false, IsActive = true },
        new Room { Id = 4, Name = "Storage 001", BuildingCode = "C", Floor = 0, Capacity = 5, HasProjector = false, IsActive = false }
    };

    public static List<Reservation> Reservations { get; set; } = new List<Reservation>()
    {
        new Reservation { Id = 1, RoomId = 1, OrganizerName = "John Doe", Topic = "C# Basics", Date = DateTime.Parse("2026-05-10"), StartTime = TimeSpan.Parse("09:00"), EndTime = TimeSpan.Parse("11:00"), Status = "confirmed" },
        new Reservation { Id = 2, RoomId = 2, OrganizerName = "Jane Smith", Topic = "Team Sync", Date = DateTime.Parse("2026-05-10"), StartTime = TimeSpan.Parse("12:00"), EndTime = TimeSpan.Parse("13:00"), Status = "planned" },
        new Reservation { Id = 3, RoomId = 1, OrganizerName = "Alice Brown", Topic = "Advanced LINQ", Date = DateTime.Parse("2026-05-11"), StartTime = TimeSpan.Parse("10:00"), EndTime = TimeSpan.Parse("15:00"), Status = "confirmed" },
        new Reservation { Id = 4, RoomId = 3, OrganizerName = "Bob White", Topic = "Design Patterns", Date = DateTime.Parse("2026-05-12"), StartTime = TimeSpan.Parse("14:00"), EndTime = TimeSpan.Parse("16:00"), Status = "cancelled" }
    };
}