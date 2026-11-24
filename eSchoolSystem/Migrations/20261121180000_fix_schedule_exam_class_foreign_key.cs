using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace eSchoolSystem.Migrations
{
    public partial class fix_schedule_exam_class_foreign_key : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_tbl_ScheduleExam_tbl_ClassLevel_ClassLevelClassId",
                table: "tbl_ScheduleExam");

            migrationBuilder.DropIndex(
                name: "IX_tbl_ScheduleExam_ClassLevelClassId",
                table: "tbl_ScheduleExam");

            migrationBuilder.DropColumn(
                name: "ClassLevelClassId",
                table: "tbl_ScheduleExam");

            migrationBuilder.CreateIndex(
                name: "IX_tbl_ScheduleExam_ClassId",
                table: "tbl_ScheduleExam",
                column: "ClassId");

            migrationBuilder.AddForeignKey(
                name: "FK_tbl_ScheduleExam_tbl_ClassLevel_ClassId",
                table: "tbl_ScheduleExam",
                column: "ClassId",
                principalTable: "tbl_ClassLevel",
                principalColumn: "ClassId",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_tbl_ScheduleExam_tbl_ClassLevel_ClassId",
                table: "tbl_ScheduleExam");

            migrationBuilder.DropIndex(
                name: "IX_tbl_ScheduleExam_ClassId",
                table: "tbl_ScheduleExam");

            migrationBuilder.AddColumn<int>(
                name: "ClassLevelClassId",
                table: "tbl_ScheduleExam",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_tbl_ScheduleExam_ClassLevelClassId",
                table: "tbl_ScheduleExam",
                column: "ClassLevelClassId");

            migrationBuilder.AddForeignKey(
                name: "FK_tbl_ScheduleExam_tbl_ClassLevel_ClassLevelClassId",
                table: "tbl_ScheduleExam",
                column: "ClassLevelClassId",
                principalTable: "tbl_ClassLevel",
                principalColumn: "ClassId");
        }
    }
}
