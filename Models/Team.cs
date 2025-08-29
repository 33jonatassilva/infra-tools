namespace infra_tools.Models;

public class Team
{
    public Guid Id { get; set; }
    public string Name { get; set; }
    
    public Guid LeadId { get; set; }
    public Guid OrganizationId { get; set; }
    
    public virtual Employee Lead { get; set; }
    public virtual Organization Organization { get; set; }
    
    public virtual ICollection<Employee> Employees { get; set; } = new List<Employee>();
}