using Microsoft.EntityFrameworkCore;
using RestaurantSystemConsoleProject.DAL.EFCore;
using RestaurantSystemConsoleProject.Entities;
using RestaurantSystemConsoleProject.Entities.DTOs.ReservationDTOs;
using RestaurantSystemConsoleProject.Validators.Reservation;

namespace RestaurantSystemConsoleProject.Services;

public class ReservationService
{
    private readonly RestaurantSystemDbContext _context;
    private readonly CreateReservationRequestDtoValidators _createValidator;
    private readonly UpdateReservationRequestDtoValidators _updateValidator;
    public ReservationService(RestaurantSystemDbContext context, CreateReservationRequestDtoValidators createValidator, UpdateReservationRequestDtoValidators updateValidator)
    {
        _context = context;
        _createValidator = createValidator;
        _updateValidator = updateValidator;
    }

    public async Task CreateReservation(CreateReservationRequestDto dto)
    {
        var result = await _createValidator.ValidateAsync(dto);

        if (!result.IsValid)
        {
            foreach (var error in result.Errors)
                Console.WriteLine($"Validation error: {error.ErrorMessage}");
            return;
        }

        Reservation reservation = new Reservation()
        {
            RestaurantId = dto.RestaurantId,
            DiningTableId = dto.DiningTableId,
            CustomerName = dto.CustomerName,
            GuestCount = dto.GuestCount,
            ReservationDate = dto.ReservationDate
        };

        try
        {
            await _context.Reservations.AddAsync(reservation);
            await _context.SaveChangesAsync();
            Console.WriteLine("Rezervasiya əlavə edildi!");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }

    public async Task<ICollection<Reservation>> ListReservationsByRestaurant(int restaurantId)
    { 
        var result = await _context.Reservations
                .Include(r => r.Restaurant)
                .Include(r => r.DiningTable)
                .Where(r => r.RestaurantId == restaurantId)
                .AsNoTrackingWithIdentityResolution()
                .ToListAsync();

        if (!result.Any())
        {
            Console.WriteLine("Rezervasiya tapılmadı");
            return new List<Reservation>();
        }

        return result;
    }

    public async Task UpdateReservation(int id, UpdateReservationRequestDto dto)
    {
        var result = await _updateValidator.ValidateAsync(dto);

        if (!result.IsValid)
        {
            foreach (var error in result.Errors)
                Console.WriteLine($"Validation error: {error.ErrorMessage}");
            return;
        }

        var existingReservation = await _context.Reservations.FindAsync(id);

        if (existingReservation == null)
        {
            Console.WriteLine("Rezervasiya tapılmadı!");
            return;
        }

        existingReservation.GuestCount = dto.GuestCount;
        existingReservation.ReservationDate = dto.ReservationDate;

        try
        {
            await _context.SaveChangesAsync();
            Console.WriteLine("Rezervasiya məlumatları yeniləndi!");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }

    public async Task CancelReservation(int id)
    {
        var reservation = await _context.Reservations.FindAsync(id);

        if (reservation != null)
        {
            _context.Reservations.Remove(reservation);
            await _context.SaveChangesAsync();
            Console.WriteLine("Rezervasiya silindi!");
        }
        else
            Console.WriteLine("Rezervasiya tapılmadı.");
    }
}
