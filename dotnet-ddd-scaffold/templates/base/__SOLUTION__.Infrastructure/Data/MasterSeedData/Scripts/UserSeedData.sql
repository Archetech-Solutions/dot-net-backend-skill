IF NOT EXISTS (SELECT 1 FROM Users)
BEGIN
	SET IDENTITY_INSERT Users ON
		INSERT INTO Users(Id, DisplayName, EmailAddress, ExternalId, IsActive, CreatedOn, CreatedBy, ModifiedOn, ModifiedBy) 
			VALUES (1, 'System Administrator', '__ADMIN_EMAIL__', '00000000-0000-0000-0000-000000000000', 1 , GETDATE(), 'Seed Data', GETDATE(), 'Seed Data')
	SET IDENTITY_INSERT Users OFF

	SET IDENTITY_INSERT UserRoles ON
		INSERT INTO UserRoles(Id, UserId, RoleId, CreatedOn, CreatedBy, ModifiedOn, ModifiedBy) 
			VALUES (1, 1, 1, GETDATE(), 'Seed Data', GETDATE(), 'Seed Data')
		INSERT INTO UserRoles(Id, UserId, RoleId, CreatedOn, CreatedBy, ModifiedOn, ModifiedBy) 
			VALUES (2, 1, 2, GETDATE(), 'Seed Data', GETDATE(), 'Seed Data')
	SET IDENTITY_INSERT UserRoles OFF
END
