using FluentValidation;
using RestaurantSystemConsoleProject.Entities.DTOs.Restaurant;

namespace RestaurantSystemConsoleProject.Validators.Restaurant;

public class CreateRestaurantRequestDtoValidators : AbstractValidator<CreateRestaurantRequestDto>
{
    public CreateRestaurantRequestDtoValidators()
    {
        RuleFor(r => r.Name)
            .NotEmpty().WithMessage("Restaurant adı boş ola bilməz");
    }
}
