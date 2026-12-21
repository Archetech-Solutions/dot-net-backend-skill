CREATE VIEW dbo.Audit_Log_Entry_Full
AS
SELECT
    A.Id,
    A.EntityName,
    A.ActionType,
    A.Username,
    A.CorrelationId,
    A.EntityId,
    A.KeyValues,
    A.Changes,
    A.TimeStamp,
    A.NewValues,
    A.OldValues

FROM dbo.Audit A;