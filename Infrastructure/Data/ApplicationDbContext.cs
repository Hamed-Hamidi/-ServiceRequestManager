using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
           : base(options)
        {
        }

        public DbSet<User> Users { get; set; }
        public DbSet<Customer> Customers { get; set; }
        public DbSet<ServiceRequest> ServiceRequests { get; set; }
        public DbSet<Business> Businesses { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<Customer>()
                .HasOne(c => c.User)
                .WithMany(c => c.Customers)
                .HasForeignKey(c => c.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Business>()
                .HasOne(c => c.Owner)
                .WithMany(c => c.OwnedBusinesses)
                .HasForeignKey(c => c.OwnerId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<ServiceRequest>()
           .HasOne(sr => sr.Business)
           .WithMany(b => b.ServiceRequests)
           .HasForeignKey(sr => sr.BusinessId)
           .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<ServiceRequest>()
                .HasOne(sr => sr.CustomerRequester)
                .WithMany(c => c.CreatedServiceRequests)
                .HasForeignKey(sr => sr.CustomerRequesterId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<ServiceRequest>()
                .HasOne(sr => sr.BusinessOwner)
                .WithMany(c => c.BusinessServiceRequests)
                .HasForeignKey(sr => sr.BusinessOwnerId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
