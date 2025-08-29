namespace infra_tools.Models;

public class Seat
{

    public Guid Id { get; set; }
    public Guid LicenseId { get; set; }
    public Guid? EmployeeId { get; set; }
    
    public DateTime? ExpirationDate { get; set; }
    
    public string? SeatCode { get; set; }
    public DateTime? AssignmentDate { get; set; }
    
    
    public virtual License License { get; set; } = null!;
    public virtual Employee Employee { get; set; } = null!;

}