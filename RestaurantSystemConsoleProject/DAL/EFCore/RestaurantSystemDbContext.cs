using Microsoft.EntityFrameworkCore;
using RestaurantSystemConsoleProject.Entities;

namespace RestaurantSystemConsoleProject.DAL.EFCore
{
    public class RestaurantSystemDbContext : DbContext
    {
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Server=MSI\\SQLEXPRESS;Database=RestaurantSystemDB;Trusted_Connection=True;TrustServerCertificate=True;");
        }
        public DbSet<Restaurant> Restaurants { get; set; }
        public DbSet<DiningTable> DiningTables { get; set; }
        public DbSet<Reservation> Reservations { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            //Restoran silindikdə Reservation və DiningTable-ların davranışı

            //Tarixlə bağlı dataların qorunması üçün restrict istifadə olunur
            modelBuilder.Entity<Reservation>()
                .HasOne(reserv => reserv.Restaurant)
                .WithMany(rest => rest.Reservations)
                .HasForeignKey(reserv => reserv.RestaurantId)
                .OnDelete(DeleteBehavior.Restrict);

            //Masa rezervasiya olunduqda həmin masanın silinsədə restrict istifadə olunur niyə ona görə ki rezervasiya məlumatları saxlanıl
            modelBuilder.Entity<Reservation>()
                .HasOne(reserv => reserv.DiningTable)
                .WithMany(dt => dt.Reservations)
                .HasForeignKey(reserv => reserv.DiningTableId)
                .OnDelete(DeleteBehavior.Restrict);

            //Restoran olmadan masa ola bilməz deyə cascade istifadə olunur
            modelBuilder.Entity<DiningTable>()
                .HasOne(dt => dt.Restaurant)
                .WithMany(rest => rest.DiningTables)
                .HasForeignKey(dt => dt.RestaurantId)
                .OnDelete(DeleteBehavior.Cascade);

            //Constraints və digər konfiqurasiyalar
            modelBuilder.Entity<Restaurant>(entity =>
            {
                //Name üçün boş ola bilməz və max 100
                entity.Property(r => r.Name)
                    .IsRequired()
                    .HasMaxLength(100);

                //CreatedAt üçün default dəyər DB tərəfindən avtomatik yazılmalıdır
                entity.Property(r => r.CreatedAt)
                    .HasDefaultValueSql("GETDATE()");
            });


            modelBuilder.Entity<DiningTable>(entity =>
            {
                //Capacity üçün check constraint 1-dən boyük olmalıdır
                entity.ToTable(table =>
                    table.HasCheckConstraint("CK_DiningTable_Capacity", "[Capacity] >= 1")
                );
                //İsActive üçün default dəyər true
                entity.Property(dt => dt.IsActive)
                    .HasDefaultValue(true);

                //Eyni restoran daxilində DiningTableNumber unikal olmalıdır
                entity.HasIndex(dt => new { dt.RestaurantId, dt.DiningTableNumber })
                    .IsUnique()
                    .HasDatabaseName("IX_Restaurant_DiningTableNumber");

                // Alternativ açar olaraq da təyin edilə bilər
                //entity.HasAlternateKey(dt => new { dt.RestaurantId, dt.DiningTableNumber })
                //    .HasName("AK_Restaurant_DiningTableNumber");    

     
            });

            modelBuilder.Entity<Reservation>(entity =>
            {
                //GuestCount üçün check constraint 1-dən böyük olmalıdır
                //ReservationDate üçün check constraint keçmiş tarix ola bilməz
                entity.ToTable(table =>
                {
                    table.HasCheckConstraint("CK_Reservation_GuestCount", "[GuestCount] >= 1");
                    table.HasCheckConstraint("CK_Reservation_ReservationDate", "[ReservationDate] >= CAST(GETDATE() AS DATE)");
                });

                //CreatedAt üçün default dəyər DB tərəfindən avtomatik yazılmalıdır
                entity.Property(r => r.CreatedAt)
                    .HasDefaultValueSql("GETDATE()");
            });


        }
    }
}
