
//•	Restaurant → DiningTables (1–N) +
//•	Restaurant → Reservations (1–N) +
//•	DiningTable → Reservations (1–N)

namespace RestaurantSystemConsoleProject.Entities;
public class Restaurant
{
    public int Id { get; set; }
    public string Name { get; set; }
    public string City { get; set; }
    public DateTime CreatedAt { get; set; }
    public ICollection<DiningTable> DiningTables { get; set; }
    public ICollection<Reservation> Reservations { get; set; }
}
