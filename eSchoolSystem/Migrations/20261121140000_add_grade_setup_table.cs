using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace eSchoolSystem.Migrations
{
    public partial class add_grade_setup_table : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
IF OBJECT_ID(N'dbo.tbl_GradeSetup', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[tbl_GradeSetup]
    (
        [GradeSetupId] int NOT NULL IDENTITY(1,1),
        [GradeName] nvarchar(10) NOT NULL,
        [MinPercentage] decimal(18,2) NOT NULL,
        [MaxPercentage] decimal(18,2) NOT NULL,
        [IsPass] bit NOT NULL,
        [GradePoint] decimal(18,2) NULL,
        [IsActive] bit NOT NULL,
        CONSTRAINT [PK_tbl_GradeSetup] PRIMARY KEY ([GradeSetupId])
    );
END");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
        }
    }
}
