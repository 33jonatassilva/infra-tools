using infra_tools.Models;
using Microsoft.EntityFrameworkCore;
using License = System.ComponentModel.License;

namespace infra_tools.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {}
    
    public DbSet<License> Licenses { get; set; }
    public DbSet<Employee> Employees { get; set; }
    public DbSet<CompanyAsset> CompanyAssets { get; set; }
    public DbSet<Organization> Organizations { get; set; }
    public DbSet<Team> Teams { get; set; }
    public DbSet<Vendor> Vendors { get; set; }
    
}