CREATE VIEW [User_IncludeRole]

AS

SELECT	Id = a.Id,
          DisplayName = a.DisplayName,
          EmailAddress = a.EmailAddress,
          ExternalId = a.ExternalId,
          IsActive = a.IsActive,
          CreatedBy = a.CreatedBy,
          CreatedOn = a.CreatedOn,
          ModifiedBy = a.ModifiedBy,
          ModifiedOn = a.ModifiedOn,
          RoleId = c.Id ,
          RoleName = c.Name,
          RoleValue = c.Value
FROM	[dbo].[Users] a
    LEFT OUTER JOIN UserRoles b
ON a.Id = b.UserId
    LEFT OUTER JOIN Roles c
    ON c.Id = b.RoleId