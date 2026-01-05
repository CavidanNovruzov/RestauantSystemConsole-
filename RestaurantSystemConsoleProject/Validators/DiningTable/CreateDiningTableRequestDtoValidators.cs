using FluentValidation;
using RestaurantSystemConsoleProject.Entities.DTOs.DiningTableDTOs;

namespace RestaurantSystemConsoleProject.Validators.DiningTable;

public class CreateDiningTableRequestDtoValidators : AbstractValidator<CreateDiningTableRequestDto>
{
    public CreateDiningTableRequestDtoValidators()
    {
        RuleFor(dt=> dt.Capacity)
            .GreaterThan(1).WithMessage("Kapasitə 1 yaxud 1-dən böyük olmalıdır");
    }
}
