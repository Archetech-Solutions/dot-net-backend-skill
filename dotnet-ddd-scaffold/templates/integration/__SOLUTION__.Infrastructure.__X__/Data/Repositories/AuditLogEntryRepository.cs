using Microsoft.EntityFrameworkCore;
using __SOLUTION__.Infrastructure.__X__.Data.Interfaces;
using __SOLUTION__.Infrastructure.__X__.Data.Models.AuditLogEntry;

namespace __SOLUTION__.Infrastructure.__X__.Data.Repositories;

public class AuditLogEntryRepository(__XID__DbContext dbContext) : IAuditLogEntryRepository
{
    private readonly __XID__DbContext _dbContext = dbContext;
    public async Task<List<AuditLogEntryFull>> GetAllAsync(CancellationToken cancellation)
    => await _dbContext.AuditLogEntryFull.ToListAsync(cancellation);

    public async Task<List<AuditLogEntryFull>> GetByIdAsync(long id, CancellationToken cancellation)
        => await _dbContext.AuditLogEntryFull.Where(x => x.Id == id)
            .ToListAsync(cancellation);

    public async Task<List<AuditLogEntryFull>> GetByEntityNameAsync(string entityName, CancellationToken cancellation)
        => await _dbContext.AuditLogEntryFull.Where(x => x.EntityName.ToLower().Trim() == entityName.ToLower().Trim())
            .ToListAsync(cancellation);

    public async Task<List<AuditLogEntryFull>> GetByActionTypeAsync(string actionType, CancellationToken cancellation)
    => await _dbContext.AuditLogEntryFull.Where(x => x.ActionType.ToLower().Trim() == actionType.ToLower().Trim())
        .ToListAsync(cancellation);

    public async Task<List<AuditLogEntryFull>> GetByCorrelationIdAsync(string correlationId, CancellationToken cancellation)
    => await _dbContext.AuditLogEntryFull.Where(x => x.CorrelationId.ToLower().Trim() == correlationId.ToLower().Trim())
        .ToListAsync(cancellation);

    public async Task<List<AuditLogEntryFull>> GetByEntityIdAsync(string entityId, CancellationToken cancellation)
        => await _dbContext.AuditLogEntryFull.Where(x => x.EntityId.ToLower().Trim() == entityId.ToLower().Trim())
            .ToListAsync(cancellation);

    public async Task<List<AuditLogEntryFull>> GetByKeyValuesAsync(string keyValues, CancellationToken cancellation)
        => await _dbContext.AuditLogEntryFull.Where(x => x.KeyValues.ToLower().Trim() == keyValues.ToLower().Trim())
            .ToListAsync(cancellation);

    public async Task<List<AuditLogEntryFull>> GetByUsernameAsync(string username, CancellationToken cancellation)
    => await _dbContext.AuditLogEntryFull.Where(x => x.Username.ToLower().Trim() == username.ToLower().Trim())
        .ToListAsync(cancellation);

    public async Task<List<AuditLogEntryFull>> GetByEntityNameAndEntityIdAsync(string entityName, string entityId, CancellationToken cancellation)
    => await _dbContext.AuditLogEntryFull
        .Where(x => x.EntityName.ToLower().Trim() == entityName.ToLower().Trim() && x.EntityId.ToLower().Trim() == entityId.ToLower().Trim())
        .ToListAsync(cancellation);
}
