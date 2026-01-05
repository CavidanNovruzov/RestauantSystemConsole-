
using Microsoft.EntityFrameworkCore;
using RestaurantSystemConsoleProject.DAL.EFCore;
using RestaurantSystemConsoleProject.Entities;
using RestaurantSystemConsoleProject.Entities.DTOs.Restaurant;
using RestaurantSystemConsoleProject.Validators.Restaurant;


namespace RestaurantSystemConsoleProject.Services;

public class RestaurantService
{
    private readonly RestaurantSystemDbContext _context;
    private readonly CreateRestaurantRequestDtoValidators _createValidator;
    public RestaurantService(RestaurantSystemDbContext context, CreateRestaurantRequestDtoValidators createValidator)
    {
        _context = context;
        _createValidator = createValidator;
    }

    public async Task AddRestaurant(CreateRestaurantRequestDto dto)
    {
       var result= await _createValidator.ValidateAsync(dto);

        if (!result.IsValid)
         {
              foreach (var error in result.Errors)
              {
                Console.WriteLine(error.ErrorMessage);
              }
              return;
        }

        Restaurant restaurant = new Restaurant
        {
            Name = dto.Name,
            City = dto.City
        };

        try
        {
            await _context.Restaurants.AddAsync(restaurant);
            await _context.SaveChangesAsync();
            Console.WriteLine("Restoran elave edildi");
            Console.WriteLine();
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }

    }

    public async Task<ICollection<Restaurant>> ListRestaurants()
    {   
        var result = await _context.Restaurants
            .AsNoTrackingWithIdentityResolution()
            .ToListAsync();


        if (!result.Any())
        {
            Console.WriteLine("Restoran tapılmadı");
            return new List<Restaurant>();
        }

        return result;
    }

    public async Task DeleteRestaurant(int id)
    {
        var restaurant = await _context.Restaurants.FindAsync(id);
        if (restaurant == null)
        {
            Console.WriteLine("Restoran tapilmadi");
            Console.WriteLine();
            return;
        }
        _context.Restaurants.Remove(restaurant);
        await _context.SaveChangesAsync();
        Console.WriteLine("Restoran silindi");
    }
}
