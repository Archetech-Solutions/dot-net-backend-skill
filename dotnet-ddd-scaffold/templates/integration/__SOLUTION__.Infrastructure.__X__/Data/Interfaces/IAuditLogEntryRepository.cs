using __SOLUTION__.Infrastructure.__X__.Data.Models.AuditLogEntry;

namespace __SOLUTION__.Infrastructure.__X__.Data.Interfaces;

public interface IAuditLogEntryRepository
{
    Task<List<AuditLogEntryFull>> GetAllAsync(CancellationToken cancellation);
    Task<List<AuditLogEntryFull>> GetByIdAsync(long id, CancellationToken cancellation);
    Task<List<AuditLogEntryFull>> GetByEntityNameAsync(string entityName, CancellationToken cancellation);
    Task<List<AuditLogEntryFull>> GetByActionTypeAsync(string actionType, CancellationToken cancellation);
    Task<List<AuditLogEntryFull>> GetByCorrelationIdAsync(string correlationId, CancellationToken cancellation);
    Task<List<AuditLogEntryFull>> GetByEntityIdAsync(string entityId, CancellationToken cancellation);
    Task<List<AuditLogEntryFull>> GetByKeyValuesAsync(string keyValues, CancellationToken cancellation);
    Task<List<AuditLogEntryFull>> GetByUsernameAsync(string username, CancellationToken cancellation);
    Task<List<AuditLogEntryFull>> GetByEntityNameAndEntityIdAsync(string entityName, string entityId, CancellationToken cancellation);
}
