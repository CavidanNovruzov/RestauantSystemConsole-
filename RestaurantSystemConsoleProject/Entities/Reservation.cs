
//•	Restaurant → DiningTables (1–N)
//•	Restaurant → Reservations (1–N) + 
//•	DiningTable → Reservations (1–N) +

namespace RestaurantSystemConsoleProject.Entities;
public class Reservation
{
    public int Id { get; set; }
    public int RestaurantId { get; set; }
    public int DiningTableId { get; set; }
    public string CustomerName { get; set; }
    public int GuestCount { get; set; }
    public DateTime ReservationDate { get; set; }
    public DateTime CreatedAt { get; set; }
    public Restaurant Restaurant { get; set; }
    public DiningTable DiningTable { get; set; }
}
