using System.ComponentModel.DataAnnotations.Schema;
using infra_tools.Models.Enums;

namespace infra_tools.Models;

public class License
{
    public Guid Id { get; set; }
    public string Name { get; set; }
    public string? LicenseKey { get; set; }
    
    public int TotalSeats { get; set; }

    [NotMapped]
    public int AvailableSeats => TotalSeats - Seats.Count;
    
    public DateOnly PurchaseDate { get; set; }
    public DateOnly ExpirationDate { get; set; }
    
    public double Price { get; set; }
    
    public Recurrence Recurrence { get; set; }
    
    public string? Notes { get; set; }

    
    public Guid OrganizationId { get; set; }
    public Guid VendorId { get; set; }
    
    
    public virtual Organization Organization { get; set; }
    public virtual Vendor Vendor { get; set; }
    
    
    public virtual ICollection<Seat> Seats { get; set; } = new List<Seat>();
}