using eSchoolSystem.Data;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace eSchoolSystem.Migrations
{
    [DbContext(typeof(SMSDBContext))]
    [Migration("20261122150000_add_role_access_menu")]
    public partial class add_role_access_menu : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
DECLARE @accessControlId int;

SELECT @accessControlId = Id
FROM dbo.tbl_AppMenu
WHERE Name = N'Access Control' AND ParentId IS NULL;

IF @accessControlId IS NULL
BEGIN
    INSERT INTO dbo.tbl_AppMenu
        (Name, Controller, Action, Area, Icon, ParentId, DisplayOrder, IsActive, CreatedBy, CreatedOn)
    VALUES
        (N'Access Control', NULL, NULL, N'Admin', N'fa fa-shield-alt', NULL, 90, 1, 1, SYSUTCDATETIME());
    SET @accessControlId = CONVERT(int, SCOPE_IDENTITY());
END;

IF NOT EXISTS (SELECT 1 FROM dbo.tbl_AppMenu WHERE Name = N'Roles' AND ParentId = @accessControlId)
BEGIN
    INSERT INTO dbo.tbl_AppMenu
        (Name, Controller, Action, Area, Icon, ParentId, DisplayOrder, IsActive, CreatedBy, CreatedOn)
    VALUES
        (N'Roles', N'Role', N'Index', N'Admin', N'fa fa-user-shield', @accessControlId, 1, 1, 1, SYSUTCDATETIME());
END;

IF NOT EXISTS (SELECT 1 FROM dbo.tbl_AppMenu WHERE Name = N'Role Permissions' AND ParentId = @accessControlId)
BEGIN
    INSERT INTO dbo.tbl_AppMenu
        (Name, Controller, Action, Area, Icon, ParentId, DisplayOrder, IsActive, CreatedBy, CreatedOn)
    VALUES
        (N'Role Permissions', N'Permission', N'Index', N'Admin', N'fa fa-key', @accessControlId, 2, 1, 1, SYSUTCDATETIME());
END;");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
DECLARE @accessControlId int;
SELECT @accessControlId = Id
FROM dbo.tbl_AppMenu
WHERE Name = N'Access Control' AND ParentId IS NULL;

DELETE permission
FROM dbo.tbl_RolePermission AS permission
INNER JOIN dbo.tbl_AppMenu AS menu ON menu.Id = permission.MenuId
WHERE menu.ParentId = @accessControlId
  AND menu.Name IN (N'Roles', N'Role Permissions');

DELETE FROM dbo.tbl_AppMenu
WHERE ParentId = @accessControlId
  AND Name IN (N'Roles', N'Role Permissions');

IF NOT EXISTS (SELECT 1 FROM dbo.tbl_AppMenu WHERE ParentId = @accessControlId)
    DELETE FROM dbo.tbl_AppMenu WHERE Id = @accessControlId;");
        }
    }
}
