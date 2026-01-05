
using Microsoft.EntityFrameworkCore;
using RestaurantSystemConsoleProject.DAL.EFCore;
using RestaurantSystemConsoleProject.Entities;
using RestaurantSystemConsoleProject.Entities.DTOs.DiningTableDTOs;
using RestaurantSystemConsoleProject.Validators.DiningTable;

namespace RestaurantSystemConsoleProject.Services;

public class DiningTableService
{
    private readonly RestaurantSystemDbContext _context;
    private readonly CreateDiningTableRequestDtoValidators _createValidators;
    public DiningTableService(RestaurantSystemDbContext context, CreateDiningTableRequestDtoValidators createValidators)
    {
        _context = context;
        _createValidators = createValidators;
    }

    public async Task AddDiningTableToRestaurant(CreateDiningTableRequestDto dto)
    {
        var validationResult = _createValidators.Validate(dto);
        if (!validationResult.IsValid)
        {
            foreach (var error in validationResult.Errors)
            {
                Console.WriteLine($"Validation Error: {error.ErrorMessage}");
            }
            return;
        }
        DiningTable diningTable = new DiningTable
        {
            RestaurantId = dto.RestaurantId,
            DiningTableNumber = dto.DiningTableNumber,
            Capacity = dto.Capacity,
            IsActive = dto.IsActive
        };

        try
        {
            await _context.DiningTables.AddAsync(diningTable);
            await _context.SaveChangesAsync();
            Console.WriteLine("Masa restorana əlavə edildi");
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
    }

    public async Task<ICollection<DiningTable>> ListDiningTablesbyRestaurant(int restaurantId)
    {
        var result = await _context.DiningTables
                .Include(dt => dt.Restaurant)                       
                .Where(dt => dt.RestaurantId == restaurantId)       
                .AsNoTrackingWithIdentityResolution()               
                .ToListAsync();


        if (!result.Any())
        {
            Console.WriteLine("Masa tapılmadı");
            return new List<DiningTable>();
        }
        return result;
    }
}
