using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace eSchoolSystem.Migrations
{
    /// <inheritdoc />
    public partial class recreatedDatabase : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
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

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "tbl_Application",
                keyColumn: "AppID",
                keyValue: 1,
                column: "CreatedOn",
                value: new DateTime(2026, 3, 7, 18, 18, 3, 749, DateTimeKind.Local).AddTicks(8086));

            migrationBuilder.UpdateData(
                table: "tbl_AttendanceStatus",
                keyColumn: "AttendanceStatusId",
                keyValue: 1,
                column: "CreatedOn",
                value: new DateTime(2026, 3, 7, 18, 18, 3, 749, DateTimeKind.Local).AddTicks(8038));

            migrationBuilder.UpdateData(
                table: "tbl_AttendanceStatus",
                keyColumn: "AttendanceStatusId",
                keyValue: 2,
                column: "CreatedOn",
                value: new DateTime(2026, 3, 7, 18, 18, 3, 749, DateTimeKind.Local).AddTicks(8040));

            migrationBuilder.UpdateData(
                table: "tbl_AttendanceStatus",
                keyColumn: "AttendanceStatusId",
                keyValue: 3,
                column: "CreatedOn",
                value: new DateTime(2026, 3, 7, 18, 18, 3, 749, DateTimeKind.Local).AddTicks(8051));

            migrationBuilder.UpdateData(
                table: "tbl_ClassLevel",
                keyColumn: "ClassId",
                keyValue: 1,
                columns: new[] { "CreatedOn", "ModifiedDate" },
                values: new object[] { new DateTime(2026, 3, 7, 18, 18, 3, 749, DateTimeKind.Local).AddTicks(7940), new DateTime(2026, 3, 7, 13, 18, 3, 749, DateTimeKind.Utc).AddTicks(7944) });

            migrationBuilder.UpdateData(
                table: "tbl_ClassLevel",
                keyColumn: "ClassId",
                keyValue: 2,
                columns: new[] { "CreatedOn", "ModifiedDate" },
                values: new object[] { new DateTime(2026, 3, 7, 18, 18, 3, 749, DateTimeKind.Local).AddTicks(7948), new DateTime(2026, 3, 7, 13, 18, 3, 749, DateTimeKind.Utc).AddTicks(7949) });

            migrationBuilder.UpdateData(
                table: "tbl_ClassLevel",
                keyColumn: "ClassId",
                keyValue: 3,
                columns: new[] { "CreatedOn", "ModifiedDate" },
                values: new object[] { new DateTime(2026, 3, 7, 18, 18, 3, 749, DateTimeKind.Local).AddTicks(7950), new DateTime(2026, 3, 7, 13, 18, 3, 749, DateTimeKind.Utc).AddTicks(7951) });

            migrationBuilder.UpdateData(
                table: "tbl_ClassLevel",
                keyColumn: "ClassId",
                keyValue: 4,
                columns: new[] { "CreatedOn", "ModifiedDate" },
                values: new object[] { new DateTime(2026, 3, 7, 18, 18, 3, 749, DateTimeKind.Local).AddTicks(7952), new DateTime(2026, 3, 7, 13, 18, 3, 749, DateTimeKind.Utc).AddTicks(7953) });

            migrationBuilder.UpdateData(
                table: "tbl_Section",
                keyColumn: "iSectionId",
                keyValue: 1,
                columns: new[] { "CreatedDate", "ModifiedDate" },
                values: new object[] { new DateTime(2026, 3, 7, 13, 18, 3, 749, DateTimeKind.Utc).AddTicks(7987), new DateTime(2026, 3, 7, 13, 18, 3, 749, DateTimeKind.Utc).AddTicks(7988) });

            migrationBuilder.UpdateData(
                table: "tbl_Section",
                keyColumn: "iSectionId",
                keyValue: 2,
                columns: new[] { "CreatedDate", "ModifiedDate" },
                values: new object[] { new DateTime(2026, 3, 7, 13, 18, 3, 749, DateTimeKind.Utc).AddTicks(7990), new DateTime(2026, 3, 7, 13, 18, 3, 749, DateTimeKind.Utc).AddTicks(7991) });

            migrationBuilder.UpdateData(
                table: "tbl_Section",
                keyColumn: "iSectionId",
                keyValue: 3,
                columns: new[] { "CreatedDate", "ModifiedDate" },
                values: new object[] { new DateTime(2026, 3, 7, 13, 18, 3, 749, DateTimeKind.Utc).AddTicks(7992), new DateTime(2026, 3, 7, 13, 18, 3, 749, DateTimeKind.Utc).AddTicks(7993) });

            migrationBuilder.UpdateData(
                table: "tbl_Section",
                keyColumn: "iSectionId",
                keyValue: 4,
                columns: new[] { "CreatedDate", "ModifiedDate" },
                values: new object[] { new DateTime(2026, 3, 7, 13, 18, 3, 749, DateTimeKind.Utc).AddTicks(7994), new DateTime(2026, 3, 7, 13, 18, 3, 749, DateTimeKind.Utc).AddTicks(7994) });

            migrationBuilder.UpdateData(
                table: "tbl_Section",
                keyColumn: "iSectionId",
                keyValue: 5,
                columns: new[] { "CreatedDate", "ModifiedDate" },
                values: new object[] { new DateTime(2026, 3, 7, 13, 18, 3, 749, DateTimeKind.Utc).AddTicks(7996), new DateTime(2026, 3, 7, 13, 18, 3, 749, DateTimeKind.Utc).AddTicks(7996) });

            migrationBuilder.UpdateData(
                table: "tbl_User",
                keyColumn: "iUserId",
                keyValue: 1,
                columns: new[] { "CreatedOn", "ModifiedDate" },
                values: new object[] { new DateTime(2026, 3, 7, 18, 18, 3, 749, DateTimeKind.Local).AddTicks(7739), new DateTime(2026, 3, 7, 18, 18, 3, 749, DateTimeKind.Local).AddTicks(7751) });
        }
    }
}
