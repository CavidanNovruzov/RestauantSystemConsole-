namespace RestaurantSystemConsoleProject.Entities.DTOs.ReservationDTOs;

public class CreateReservationRequestDto
{
    public int RestaurantId { get; set; }
    public int DiningTableId { get; set; }
    public string CustomerName { get; set; }
    public int GuestCount { get; set; }
    public DateTime ReservationDate { get; set; }
}
