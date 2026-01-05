using FluentValidation;
using RestaurantSystemConsoleProject.Entities.DTOs.ReservationDTOs;

namespace RestaurantSystemConsoleProject.Validators.Reservation;

public class CreateReservationRequestDtoValidators : AbstractValidator<CreateReservationRequestDto>
{
    public CreateReservationRequestDtoValidators()
    {
        RuleFor(reserv => reserv.CustomerName)
            .NotEmpty().WithMessage("Rezervasiya edən şəxsin adı yazılmalıdır"); 

        RuleFor(reserv => reserv.GuestCount)
            .GreaterThanOrEqualTo(1).WithMessage("Qonaq sayı 1-dən balaca olmamalıdır");

        RuleFor(reserv => reserv.ReservationDate)
             .Must(date => date >= DateTime.Now)
             .WithMessage("Rezervasiya tarixi indiki tarixdən əvvəl ola bilməz");
    }
}
