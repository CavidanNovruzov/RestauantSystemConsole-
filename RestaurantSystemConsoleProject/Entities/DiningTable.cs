

//•	Restaurant → DiningTables (1–N) +
//•	Restaurant → Reservations (1–N)
//•	DiningTable → Reservations (1–N) +

namespace RestaurantSystemConsoleProject.Entities;
public class DiningTable
{
    public int Id { get; set; }
    public int RestaurantId { get; set; }
    public int DiningTableNumber { get; set; }
    public int Capacity { get; set; }
    public bool IsActive { get; set; }
    public Restaurant Restaurant { get; set; }
    public ICollection<Reservation> Reservations { get; set; }
}
