namespace RestaurantSystemConsoleProject.Entities.DTOs.ReservationDTOs;

public class UpdateReservationRequestDto
{
    public int GuestCount { get; set; }
    public DateTime ReservationDate { get; set; }
}
