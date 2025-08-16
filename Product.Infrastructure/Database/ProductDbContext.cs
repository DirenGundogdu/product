using System;
using System.Reflection;
using Microsoft.EntityFrameworkCore;
using Product.Domain.Entities;

namespace Product.Infrastructure.Database;

public class ProductDbContext(DbContextOptions options) : DbContext(options)
{
    public DbSet<Domain.Entities.Product> products { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
    }
}