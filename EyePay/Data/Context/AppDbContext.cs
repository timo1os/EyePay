using EyePay.Data.Entities;
using Microsoft.EntityFrameworkCore;

namespace EyePay.Data.Context
{
    public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
    {
        public DbSet<Customer> Customers { get; set; }
    }
}
