namespace infra_tools.Models.Enums;

public enum LicenseStatus
{
    Active,
    Expired,
    Archived, // Mantida para histórico, mas não em uso
    Pending   // Compra pendente de ativação
}