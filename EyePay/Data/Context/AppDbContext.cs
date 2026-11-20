using EyePay.Data.Entities;
using Microsoft.EntityFrameworkCore;
using System.Reflection;

namespace EyePay.Data.Context
{
    public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
    {
        public DbSet<Customer> Customers { get; set; }
        public DbSet<FaceScan> FaceScans { get; set; }
        public DbSet<Account> Accounts { get; set; }
        public DbSet<Merchant> Merchants { get; set;}
        public DbSet<MerchantCategory> MerchantCategories { get; set; }
        public DbSet<POS> POSs { get; set; }
        public DbSet<Transaction> Transactions { get; set; }



        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
        }

    }
}
