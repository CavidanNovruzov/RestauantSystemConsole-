using FluentValidation;
using RestaurantSystemConsoleProject.Entities.DTOs.ReservationDTOs;

namespace RestaurantSystemConsoleProject.Validators.Reservation;

public class UpdateReservationRequestDtoValidators : AbstractValidator<UpdateReservationRequestDto>
{
    public UpdateReservationRequestDtoValidators()
    {

        RuleFor(reserv => reserv.GuestCount)
            .GreaterThanOrEqualTo(1).WithMessage("Qonaq sayı 1-dən balaca olmamalıdır");

        RuleFor(reserv => reserv.ReservationDate)
             .Must(date => date >= DateTime.Now)
             .WithMessage("Rezervasiya tarixi indiki tarixdən əvvəl ola bilməz");
    }
}
