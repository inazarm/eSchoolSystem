using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace eSchoolSystem.Migrations
{
    /// <inheritdoc />
    public partial class changesintoExamResultTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "PromotionId",
                table: "tbl_ExamResult",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.UpdateData(
                table: "tbl_Application",
                keyColumn: "AppID",
                keyValue: 1,
                column: "CreatedOn",
                value: new DateTime(2026, 3, 14, 16, 48, 45, 106, DateTimeKind.Local).AddTicks(6153));

            migrationBuilder.UpdateData(
                table: "tbl_AttendanceStatus",
                keyColumn: "AttendanceStatusId",
                keyValue: 1,
                column: "CreatedOn",
                value: new DateTime(2026, 3, 14, 16, 48, 45, 106, DateTimeKind.Local).AddTicks(6111));

            migrationBuilder.UpdateData(
                table: "tbl_AttendanceStatus",
                keyColumn: "AttendanceStatusId",
                keyValue: 2,
                column: "CreatedOn",
                value: new DateTime(2026, 3, 14, 16, 48, 45, 106, DateTimeKind.Local).AddTicks(6113));

            migrationBuilder.UpdateData(
                table: "tbl_AttendanceStatus",
                keyColumn: "AttendanceStatusId",
                keyValue: 3,
                column: "CreatedOn",
                value: new DateTime(2026, 3, 14, 16, 48, 45, 106, DateTimeKind.Local).AddTicks(6115));

            migrationBuilder.UpdateData(
                table: "tbl_ClassLevel",
                keyColumn: "ClassId",
                keyValue: 1,
                columns: new[] { "CreatedOn", "ModifiedDate" },
                values: new object[] { new DateTime(2026, 3, 14, 16, 48, 45, 106, DateTimeKind.Local).AddTicks(6010), new DateTime(2026, 3, 14, 11, 48, 45, 106, DateTimeKind.Utc).AddTicks(6016) });

            migrationBuilder.UpdateData(
                table: "tbl_ClassLevel",
                keyColumn: "ClassId",
                keyValue: 2,
                columns: new[] { "CreatedOn", "ModifiedDate" },
                values: new object[] { new DateTime(2026, 3, 14, 16, 48, 45, 106, DateTimeKind.Local).AddTicks(6021), new DateTime(2026, 3, 14, 11, 48, 45, 106, DateTimeKind.Utc).AddTicks(6022) });

            migrationBuilder.UpdateData(
                table: "tbl_ClassLevel",
                keyColumn: "ClassId",
                keyValue: 3,
                columns: new[] { "CreatedOn", "ModifiedDate" },
                values: new object[] { new DateTime(2026, 3, 14, 16, 48, 45, 106, DateTimeKind.Local).AddTicks(6023), new DateTime(2026, 3, 14, 11, 48, 45, 106, DateTimeKind.Utc).AddTicks(6024) });

            migrationBuilder.UpdateData(
                table: "tbl_ClassLevel",
                keyColumn: "ClassId",
                keyValue: 4,
                columns: new[] { "CreatedOn", "ModifiedDate" },
                values: new object[] { new DateTime(2026, 3, 14, 16, 48, 45, 106, DateTimeKind.Local).AddTicks(6025), new DateTime(2026, 3, 14, 11, 48, 45, 106, DateTimeKind.Utc).AddTicks(6026) });

            migrationBuilder.UpdateData(
                table: "tbl_Section",
                keyColumn: "iSectionId",
                keyValue: 1,
                columns: new[] { "CreatedDate", "ModifiedDate" },
                values: new object[] { new DateTime(2026, 3, 14, 11, 48, 45, 106, DateTimeKind.Utc).AddTicks(6061), new DateTime(2026, 3, 14, 11, 48, 45, 106, DateTimeKind.Utc).AddTicks(6062) });

            migrationBuilder.UpdateData(
                table: "tbl_Section",
                keyColumn: "iSectionId",
                keyValue: 2,
                columns: new[] { "CreatedDate", "ModifiedDate" },
                values: new object[] { new DateTime(2026, 3, 14, 11, 48, 45, 106, DateTimeKind.Utc).AddTicks(6064), new DateTime(2026, 3, 14, 11, 48, 45, 106, DateTimeKind.Utc).AddTicks(6064) });

            migrationBuilder.UpdateData(
                table: "tbl_Section",
                keyColumn: "iSectionId",
                keyValue: 3,
                columns: new[] { "CreatedDate", "ModifiedDate" },
                values: new object[] { new DateTime(2026, 3, 14, 11, 48, 45, 106, DateTimeKind.Utc).AddTicks(6066), new DateTime(2026, 3, 14, 11, 48, 45, 106, DateTimeKind.Utc).AddTicks(6066) });

            migrationBuilder.UpdateData(
                table: "tbl_Section",
                keyColumn: "iSectionId",
                keyValue: 4,
                columns: new[] { "CreatedDate", "ModifiedDate" },
                values: new object[] { new DateTime(2026, 3, 14, 11, 48, 45, 106, DateTimeKind.Utc).AddTicks(6067), new DateTime(2026, 3, 14, 11, 48, 45, 106, DateTimeKind.Utc).AddTicks(6068) });

            migrationBuilder.UpdateData(
                table: "tbl_Section",
                keyColumn: "iSectionId",
                keyValue: 5,
                columns: new[] { "CreatedDate", "ModifiedDate" },
                values: new object[] { new DateTime(2026, 3, 14, 11, 48, 45, 106, DateTimeKind.Utc).AddTicks(6070), new DateTime(2026, 3, 14, 11, 48, 45, 106, DateTimeKind.Utc).AddTicks(6071) });

            migrationBuilder.UpdateData(
                table: "tbl_User",
                keyColumn: "iUserId",
                keyValue: 1,
                columns: new[] { "CreatedOn", "ModifiedDate" },
                values: new object[] { new DateTime(2026, 3, 14, 16, 48, 45, 106, DateTimeKind.Local).AddTicks(5806), new DateTime(2026, 3, 14, 16, 48, 45, 106, DateTimeKind.Local).AddTicks(5818) });

            migrationBuilder.CreateIndex(
                name: "IX_tbl_ExamResult_PromotionId",
                table: "tbl_ExamResult",
                column: "PromotionId");

            migrationBuilder.AddForeignKey(
                name: "FK_tbl_ExamResult_tbl_Promotion_PromotionId",
                table: "tbl_ExamResult",
                column: "PromotionId",
                principalTable: "tbl_Promotion",
                principalColumn: "PromotionId",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_tbl_ExamResult_tbl_Promotion_PromotionId",
                table: "tbl_ExamResult");

            migrationBuilder.DropIndex(
                name: "IX_tbl_ExamResult_PromotionId",
                table: "tbl_ExamResult");

            migrationBuilder.DropColumn(
                name: "PromotionId",
                table: "tbl_ExamResult");

            migrationBuilder.UpdateData(
                table: "tbl_Application",
                keyColumn: "AppID",
                keyValue: 1,
                column: "CreatedOn",
                value: new DateTime(2026, 3, 7, 19, 23, 43, 688, DateTimeKind.Local).AddTicks(222));

            migrationBuilder.UpdateData(
                table: "tbl_AttendanceStatus",
                keyColumn: "AttendanceStatusId",
                keyValue: 1,
                column: "CreatedOn",
                value: new DateTime(2026, 3, 7, 19, 23, 43, 688, DateTimeKind.Local).AddTicks(182));

            migrationBuilder.UpdateData(
                table: "tbl_AttendanceStatus",
                keyColumn: "AttendanceStatusId",
                keyValue: 2,
                column: "CreatedOn",
                value: new DateTime(2026, 3, 7, 19, 23, 43, 688, DateTimeKind.Local).AddTicks(184));

            migrationBuilder.UpdateData(
                table: "tbl_AttendanceStatus",
                keyColumn: "AttendanceStatusId",
                keyValue: 3,
                column: "CreatedOn",
                value: new DateTime(2026, 3, 7, 19, 23, 43, 688, DateTimeKind.Local).AddTicks(186));

            migrationBuilder.UpdateData(
                table: "tbl_ClassLevel",
                keyColumn: "ClassId",
                keyValue: 1,
                columns: new[] { "CreatedOn", "ModifiedDate" },
                values: new object[] { new DateTime(2026, 3, 7, 19, 23, 43, 688, DateTimeKind.Local).AddTicks(69), new DateTime(2026, 3, 7, 14, 23, 43, 688, DateTimeKind.Utc).AddTicks(73) });

            migrationBuilder.UpdateData(
                table: "tbl_ClassLevel",
                keyColumn: "ClassId",
                keyValue: 2,
                columns: new[] { "CreatedOn", "ModifiedDate" },
                values: new object[] { new DateTime(2026, 3, 7, 19, 23, 43, 688, DateTimeKind.Local).AddTicks(79), new DateTime(2026, 3, 7, 14, 23, 43, 688, DateTimeKind.Utc).AddTicks(81) });

            migrationBuilder.UpdateData(
                table: "tbl_ClassLevel",
                keyColumn: "ClassId",
                keyValue: 3,
                columns: new[] { "CreatedOn", "ModifiedDate" },
                values: new object[] { new DateTime(2026, 3, 7, 19, 23, 43, 688, DateTimeKind.Local).AddTicks(82), new DateTime(2026, 3, 7, 14, 23, 43, 688, DateTimeKind.Utc).AddTicks(83) });

            migrationBuilder.UpdateData(
                table: "tbl_ClassLevel",
                keyColumn: "ClassId",
                keyValue: 4,
                columns: new[] { "CreatedOn", "ModifiedDate" },
                values: new object[] { new DateTime(2026, 3, 7, 19, 23, 43, 688, DateTimeKind.Local).AddTicks(84), new DateTime(2026, 3, 7, 14, 23, 43, 688, DateTimeKind.Utc).AddTicks(85) });

            migrationBuilder.UpdateData(
                table: "tbl_Section",
                keyColumn: "iSectionId",
                keyValue: 1,
                columns: new[] { "CreatedDate", "ModifiedDate" },
                values: new object[] { new DateTime(2026, 3, 7, 14, 23, 43, 688, DateTimeKind.Utc).AddTicks(126), new DateTime(2026, 3, 7, 14, 23, 43, 688, DateTimeKind.Utc).AddTicks(128) });

            migrationBuilder.UpdateData(
                table: "tbl_Section",
                keyColumn: "iSectionId",
                keyValue: 2,
                columns: new[] { "CreatedDate", "ModifiedDate" },
                values: new object[] { new DateTime(2026, 3, 7, 14, 23, 43, 688, DateTimeKind.Utc).AddTicks(130), new DateTime(2026, 3, 7, 14, 23, 43, 688, DateTimeKind.Utc).AddTicks(130) });

            migrationBuilder.UpdateData(
                table: "tbl_Section",
                keyColumn: "iSectionId",
                keyValue: 3,
                columns: new[] { "CreatedDate", "ModifiedDate" },
                values: new object[] { new DateTime(2026, 3, 7, 14, 23, 43, 688, DateTimeKind.Utc).AddTicks(132), new DateTime(2026, 3, 7, 14, 23, 43, 688, DateTimeKind.Utc).AddTicks(133) });

            migrationBuilder.UpdateData(
                table: "tbl_Section",
                keyColumn: "iSectionId",
                keyValue: 4,
                columns: new[] { "CreatedDate", "ModifiedDate" },
                values: new object[] { new DateTime(2026, 3, 7, 14, 23, 43, 688, DateTimeKind.Utc).AddTicks(134), new DateTime(2026, 3, 7, 14, 23, 43, 688, DateTimeKind.Utc).AddTicks(135) });

            migrationBuilder.UpdateData(
                table: "tbl_Section",
                keyColumn: "iSectionId",
                keyValue: 5,
                columns: new[] { "CreatedDate", "ModifiedDate" },
                values: new object[] { new DateTime(2026, 3, 7, 14, 23, 43, 688, DateTimeKind.Utc).AddTicks(136), new DateTime(2026, 3, 7, 14, 23, 43, 688, DateTimeKind.Utc).AddTicks(137) });

            migrationBuilder.UpdateData(
                table: "tbl_User",
                keyColumn: "iUserId",
                keyValue: 1,
                columns: new[] { "CreatedOn", "ModifiedDate" },
                values: new object[] { new DateTime(2026, 3, 7, 19, 23, 43, 687, DateTimeKind.Local).AddTicks(9864), new DateTime(2026, 3, 7, 19, 23, 43, 687, DateTimeKind.Local).AddTicks(9875) });
        }
    }
}
