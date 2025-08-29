namespace infra_tools.Models.Enums;

public enum LicenseType
{
    PerSeat,      // Licença por usuário/assento nomeado
    Concurrent,   // Por número de usuários simultâneos
    PerDevice,    // Licença por dispositivo
    CoreBased,    // Baseada em núcleos de CPU (ex: SQL Server)
    Perpetual     // Perpétua, sem expiração
}