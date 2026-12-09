using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace AspCoreFirstApp.Data;

public class RentalDbContext : DbContext
{
    public RentalDbContext(DbContextOptions<RentalDbContext> options) : base(options) { }

    public DbSet<Customer> Customers => Set<Customer>();
    public DbSet<MembershipType> MembershipTypes => Set<MembershipType>();
    public DbSet<Rental> Rentals => Set<Rental>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<MembershipType>().HasData(
        new MembershipType { Id = 1, Name = "Standard", DiscountPercent = 0 },
        new MembershipType { Id = 2, Name = "Premium", DiscountPercent = 10 },
        new MembershipType { Id = 3, Name = "Gold", DiscountPercent = 20 });
        modelBuilder.Entity<Customer>().HasData(
        new Customer { Id = 1, Name = "Amal Ben Salah", Email = "amal@example.com", MembershipTypeId =2 },
        new Customer { Id = 2, Name = "Youssef Trabelsi", Email = "youssef@example.com", MembershipTypeId = 1 });

    }
    
}
public class MembershipType
{
public int Id { get; set; }
[Required, StringLength(50)]
public string Name { get; set; } = "";
public int DiscountPercent { get; set; }
    public int DurationInMonth { get; internal set; }
    public int SignUpFee { get; internal set; }
    public int DiscountRate { get; internal set; }
}
public class Customer
{
public int Id { get; set; }
[Required, StringLength(100)]
public string Name { get; set; } = "";
[EmailAddress]
public string? Email { get; set; }
public int MembershipTypeId { get; set; }
public MembershipType? MembershipType { get; set; }
public ICollection<Rental> Rentals { get; set; } = new List<Rental>();
}


public class Rental
{
public int Id { get; set; }
public int MovieId { get; set; } // référence LOGIQUE vers Movie (autre base) : pas de navigation
public int CustomerId { get; set; }
public Customer? Customer { get; set; }
public DateTime RentedAt { get; set; }
    public DateTime RentalDate { get; internal set; }
    public DateTime? ReturnDate { get; internal set; }
}