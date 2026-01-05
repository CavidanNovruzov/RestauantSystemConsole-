using RestaurantSystemConsoleProject.DAL.EFCore;
using RestaurantSystemConsoleProject.Entities.DTOs.DiningTableDTOs;
using RestaurantSystemConsoleProject.Entities.DTOs.ReservationDTOs;
using RestaurantSystemConsoleProject.Entities.DTOs.Restaurant;
using RestaurantSystemConsoleProject.Services;
using RestaurantSystemConsoleProject.Validators.DiningTable;
using RestaurantSystemConsoleProject.Validators.Reservation;
using RestaurantSystemConsoleProject.Validators.Restaurant;

internal class Program
{
    // Global DbContext və Servislər
    private static RestaurantSystemDbContext _context;
    private static RestaurantService _restaurantService;
    private static DiningTableService _diningTableService;
    private static ReservationService _reservationService;

    public static async Task Main(string[] args)
    {
        _context = new RestaurantSystemDbContext();

        var restaurantValidator = new CreateRestaurantRequestDtoValidators();
        var diningTableValidator = new CreateDiningTableRequestDtoValidators();
        var reservationCreateValidator = new CreateReservationRequestDtoValidators();
        var reservationUpdateValidator = new UpdateReservationRequestDtoValidators();

        _restaurantService = new RestaurantService(_context, restaurantValidator);
        _diningTableService = new DiningTableService(_context, diningTableValidator);
        _reservationService = new ReservationService(_context, reservationCreateValidator, reservationUpdateValidator);

        Console.OutputEncoding = System.Text.Encoding.UTF8;
        Console.InputEncoding = System.Text.Encoding.UTF8;

        Console.WriteLine("====Restoran Sistemi Menu====\n");

        while (true)
        {
            Console.WriteLine("1. Restoran Menyusu");
            Console.WriteLine("2. Yemək Masası Menyusu");
            Console.WriteLine("3. Rezervasiya Menyusu");
            Console.WriteLine("0. Çıxış");
            Console.Write("Seçim: ");
            string input = Console.ReadLine();
            Console.WriteLine();

            switch (input)
            {
                case "1":
                    await RestaurantMenu();
                    break;
                case "2":
                    await DiningTableMenu();
                    break;
                case "3":
                    await ReservationMenu();
                    break;
                case "0":
                    Console.WriteLine("Proqramdan çıxış edildi...");
                    return;
                default:
                    Console.WriteLine("Yanlış seçim. Yalnız 0-3 arasında seçim edə bilərsiniz.\n");
                    break;
            }
        }
    }

    // ===== Restoran Menyusu =====
    public static async Task RestaurantMenu()
    {
        while (true)
        {
            Console.WriteLine("Restoran Menyusu:");
            Console.WriteLine("1. Restoran əlavə et");
            Console.WriteLine("2. Restoranları göstər");
            Console.WriteLine("3. Restoran sil");
            Console.WriteLine("0. Geri qayıt");
            Console.Write("Seçim: ");

            string input = Console.ReadLine();
            Console.WriteLine();

            switch (input)
            {
                case "1":
                    try
                    {
                        var dto = new CreateRestaurantRequestDto();
                        Console.Write("Restoran adı: ");
                        dto.Name = Console.ReadLine();
                        Console.Write("Şəhər: ");
                        dto.City = Console.ReadLine();

                        await _restaurantService.AddRestaurant(dto);
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Xəta: {ex.Message}\n");
                    }
                    break;

                case "2":
                    try
                    {
                        var restaurants = await _restaurantService.ListRestaurants();

                        foreach (var r in restaurants)
                        {
                            Console.WriteLine($"ID:{r.Id} | Ad:{r.Name} | Şəhər:{r.City}");
                        }
                        Console.WriteLine();
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Xəta: {ex.Message}\n");
                    }
                    break;

                case "3":
                    try
                    {
                        Console.Write("Silinəcək restoran ID: ");
                        if (!int.TryParse(Console.ReadLine(), out int id))
                            throw new Exception("ID düzgün deyil.");

                        await _restaurantService.DeleteRestaurant(id);
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Xəta: {ex.Message}\n");
                    }
                    break;

                case "0":
                    return;

                default:
                    Console.WriteLine("Yanlış seçim.\n");
                    break;
            }
        }
    }

    // ===== Yemək Masası Menyusu =====
    public static async Task DiningTableMenu()
    {
        while (true)
        {
            Console.WriteLine("Yemək Masası Menyusu:");
            Console.WriteLine("1. Yemək masası əlavə et");
            Console.WriteLine("2. Restoran üzrə masaları göstər");
            Console.WriteLine("0. Geri qayıt");
            Console.Write("Seçim: ");

            string input = Console.ReadLine();
            Console.WriteLine();

            switch (input)
            {
                case "1":
                    try
                    {
                        var dto = new CreateDiningTableRequestDto();

                        Console.Write("Restoran ID: ");
                        if (!int.TryParse(Console.ReadLine(), out int restaurantId))
                            throw new Exception("Restoran ID düzgün deyil.");

                        Console.Write("Masa nömrəsi: ");
                        if (!int.TryParse(Console.ReadLine(), out int tableNumber))
                            throw new Exception("Masa nömrəsi düzgün deyil.");

                        Console.Write("Masanın tutumu: ");
                        if (!int.TryParse(Console.ReadLine(), out int capacity))
                            throw new Exception("Tutum düzgün deyil.");

                        dto.RestaurantId = restaurantId;
                        dto.DiningTableNumber = tableNumber;
                        dto.Capacity = capacity;

                        await _diningTableService.AddDiningTableToRestaurant(dto);
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Xəta: {ex.Message}\n");
                    }
                    break;

                case "2":
                    try
                    {
                        Console.Write("Restoran ID: ");
                        if (!int.TryParse(Console.ReadLine(), out int restId))
                            throw new Exception("Restoran ID düzgün deyil.");

                        var tables = await _diningTableService.ListDiningTablesbyRestaurant(restId);

                        foreach (var t in tables)
                        {
                            Console.WriteLine($"ID:{t.Id} | Masa:{t.DiningTableNumber} | Tutum:{t.Capacity} | Aktiv:{t.IsActive}");
                        }
                        Console.WriteLine();
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Xəta: {ex.Message}\n");
                    }
                    break;

                case "0":
                    return;

                default:
                    Console.WriteLine("Yanlış seçim.\n");
                    break;
            }
        }
    }

    // ===== Rezervasiya Menyusu =====
    public static async Task ReservationMenu()
    {
        while (true)
        {
            Console.WriteLine("Rezervasiya Menyusu:");
            Console.WriteLine("1. Rezervasiya yarat");
            Console.WriteLine("2. Restoran üzrə rezervasiyaları göstər");
            Console.WriteLine("3. Rezervasiyanı yenilə");
            Console.WriteLine("4. Rezervasiyanı ləğv et");
            Console.WriteLine("0. Geri qayıt");
            Console.Write("Seçim: ");

            string input = Console.ReadLine();
            Console.WriteLine();

            switch (input)
            {
                case "1":
                    try
                    {
                        var dto = new CreateReservationRequestDto();

                        Console.Write("Restoran ID: ");
                        if (!int.TryParse(Console.ReadLine(), out int restaurantId))
                            throw new Exception("Restoran ID düzgün deyil.");

                        Console.Write("Masa ID: ");
                        if (!int.TryParse(Console.ReadLine(), out int tableId))
                            throw new Exception("Masa ID düzgün deyil.");

                        Console.Write("Müştəri adı: ");
                        dto.CustomerName = Console.ReadLine();

                        Console.Write("Qonaq sayı: ");
                        if (!int.TryParse(Console.ReadLine(), out int guestCount))
                            throw new Exception("Qonaq sayı düzgün deyil.");

                        Console.Write("Tarix (yyyy-MM-dd HH:mm): ");
                        if (!DateTime.TryParse(Console.ReadLine(), out DateTime date))
                            throw new Exception("Tarix formatı yanlışdır.");

                        dto.RestaurantId = restaurantId;
                        dto.DiningTableId = tableId;
                        dto.GuestCount = guestCount;
                        dto.ReservationDate = date;

                        await _reservationService.CreateReservation(dto);
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Xəta: {ex.Message}\n");
                    }
                    break;

                case "2":
                    try
                    {
                        Console.Write("Restoran ID: ");
                        if (!int.TryParse(Console.ReadLine(), out int restId))
                            throw new Exception("Restoran ID düzgün deyil.");

                        var reservations = await _reservationService.ListReservationsByRestaurant(restId);

                        foreach (var r in reservations)
                        {
                            Console.WriteLine($"ID:{r.Id} | Müştəri:{r.CustomerName} | Qonaq:{r.GuestCount} | Tarix:{r.ReservationDate}");
                        }
                        Console.WriteLine();
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Xəta: {ex.Message}\n");
                    }
                    break;

                case "3":
                    try
                    {
                        var dto = new UpdateReservationRequestDto();

                        Console.Write("Rezervasiya ID: ");
                        if (!int.TryParse(Console.ReadLine(), out int id))
                            throw new Exception("Rezervasiya ID düzgün deyil.");

                        Console.Write("Yeni qonaq sayı: ");
                        if (!int.TryParse(Console.ReadLine(), out int newGuestCount))
                            throw new Exception("Qonaq sayı düzgün deyil.");

                        Console.Write("Yeni tarix (yyyy-MM-dd HH:mm): ");
                        if (!DateTime.TryParse(Console.ReadLine(), out DateTime newDate))
                            throw new Exception("Tarix formatı yanlışdır.");

                        dto.GuestCount = newGuestCount;
                        dto.ReservationDate = newDate;

                        await _reservationService.UpdateReservation(id, dto);
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Xəta: {ex.Message}\n");
                    }
                    break;

                case "4":
                    try
                    {
                        Console.Write("Rezervasiya ID: ");
                        if (!int.TryParse(Console.ReadLine(), out int cancelId))
                            throw new Exception("Rezervasiya ID düzgün deyil.");

                        await _reservationService.CancelReservation(cancelId);
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Xəta: {ex.Message}\n");
                    }
                    break;

                case "0":
                    return;

                default:
                    Console.WriteLine("Yanlış seçim.\n");
                    break;
            }
        }
    }
}
