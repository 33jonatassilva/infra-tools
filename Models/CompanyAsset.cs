using infra_tools.Models.Enums;

namespace infra_tools.Models;

public class CompanyAsset
{
    public Guid Id { get; set; }
    public string Name { get; set; }

    public string? SerialNumber { get; set; }

    public AssetStatus Status { get; set; } = AssetStatus.available;
    
    public Guid OrganizationId { get; set; }
    public Guid? EmployeeId { get; set; }
    
    
    public virtual Organization Organization { get; set; }
    public virtual Employee? Employee { get; set; }
}