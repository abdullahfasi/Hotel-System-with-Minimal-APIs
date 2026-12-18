using HMSApi.app.models.Entities;
using Microsoft.EntityFrameworkCore;

namespace HMSApi.Data;

public class HotelDbContext(DbContextOptions<HotelDbContext> options)
    : DbContext(options)
{
    public DbSet<Room> Rooms => Set<Room>();
    public DbSet<Guest> Guests => Set<Guest>();
    public DbSet<Payment> Payments => Set<Payment>();
    public DbSet<Reservation> Reservations => Set<Reservation>();
}