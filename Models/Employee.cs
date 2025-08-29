using System.ComponentModel.DataAnnotations.Schema;

namespace infra_tools.Models;

public class Employee
{
    public Guid Id { get; set; }
    public string FirstName { get; set; }
    public string LastName { get; set; }
    public string Email { get; set; }
    public string? PhoneNumber { get; set; }

    
    public Guid TeamId { get; set; }
    public Guid OrganizationId { get; set; }
    
    public virtual Team Team { get; set; }
    public virtual Organization Organization { get; set; }
    
    public virtual ICollection<Seat> AssignedSeats { get; set; } = new List<Seat>();
    public virtual ICollection<CompanyAsset> CompanyAssets { get; set; } = new List<CompanyAsset>();
}