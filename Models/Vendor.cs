namespace infra_tools.Models;

public class Vendor
{
    public Guid Id { get; init; } 
    
    public string Name { get; set; }
    
    
    public Guid OrganizationId { get; set; }
    
    public virtual Organization Organization { get; init; }
    public virtual ICollection<License> Licenses { get; init; }
}