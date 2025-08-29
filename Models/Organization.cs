using System.ComponentModel.DataAnnotations.Schema;

namespace infra_tools.Models;

public class Organization
{
    
    public Guid Id { get; set; }
    public string Name { get; set; }
    
    public DateTime CreatedAt { get; set; }
    
    [NotMapped]
    public int EmployeeNumber => Employees.Count;
    
    
    public virtual ICollection<License> Licenses { get; set; } = new List<License>();
    public virtual ICollection<Employee> Employees { get; set; } = new List<Employee>();
    public virtual ICollection<CompanyAsset> CompanyAssets { get; set; } = new List<CompanyAsset>();
    public virtual ICollection<Team> Teams { get; set; } = new List<Team>();
    public virtual ICollection<Vendor> Vendors { get; set; } = new List<Vendor>();
}