using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace eSchoolSystem.Migrations
{
    /// <inheritdoc />
    public partial class superUserCreated : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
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

            migrationBuilder.InsertData(
                table: "tbl_User",
                columns: new[] { "iUserId", "ContactNo", "CreatedBy", "CreatedOn", "Email", "FullName", "ModifiedBy", "ModifiedDate", "Password", "Remarks", "UserName", "isActive", "tRoleId", "tUserStatus" },
                values: new object[] { 1, "super@admin.com", 1, new DateTime(2026, 3, 7, 18, 18, 3, 749, DateTimeKind.Local).AddTicks(7739), "super@admin.com", "Super Admin", 1, new DateTime(2026, 3, 7, 18, 18, 3, 749, DateTimeKind.Local).AddTicks(7751), "$2a$10$XYb5ccBn5x6F4nIKr7zyVOIMsVd1sIAIN7.std5w.hVyXughgWmEG", "This is super admin account.", "superadmin", true, 1, true });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "tbl_User",
                keyColumn: "iUserId",
                keyValue: 1);

            migrationBuilder.UpdateData(
                table: "tbl_Application",
                keyColumn: "AppID",
                keyValue: 1,
                column: "CreatedOn",
                value: new DateTime(2026, 3, 7, 18, 13, 7, 666, DateTimeKind.Local).AddTicks(9001));

            migrationBuilder.UpdateData(
                table: "tbl_AttendanceStatus",
                keyColumn: "AttendanceStatusId",
                keyValue: 1,
                column: "CreatedOn",
                value: new DateTime(2026, 3, 7, 18, 13, 7, 666, DateTimeKind.Local).AddTicks(8963));

            migrationBuilder.UpdateData(
                table: "tbl_AttendanceStatus",
                keyColumn: "AttendanceStatusId",
                keyValue: 2,
                column: "CreatedOn",
                value: new DateTime(2026, 3, 7, 18, 13, 7, 666, DateTimeKind.Local).AddTicks(8965));

            migrationBuilder.UpdateData(
                table: "tbl_AttendanceStatus",
                keyColumn: "AttendanceStatusId",
                keyValue: 3,
                column: "CreatedOn",
                value: new DateTime(2026, 3, 7, 18, 13, 7, 666, DateTimeKind.Local).AddTicks(8967));

            migrationBuilder.UpdateData(
                table: "tbl_ClassLevel",
                keyColumn: "ClassId",
                keyValue: 1,
                columns: new[] { "CreatedOn", "ModifiedDate" },
                values: new object[] { new DateTime(2026, 3, 7, 18, 13, 7, 666, DateTimeKind.Local).AddTicks(8843), new DateTime(2026, 3, 7, 13, 13, 7, 666, DateTimeKind.Utc).AddTicks(8861) });

            migrationBuilder.UpdateData(
                table: "tbl_ClassLevel",
                keyColumn: "ClassId",
                keyValue: 2,
                columns: new[] { "CreatedOn", "ModifiedDate" },
                values: new object[] { new DateTime(2026, 3, 7, 18, 13, 7, 666, DateTimeKind.Local).AddTicks(8868), new DateTime(2026, 3, 7, 13, 13, 7, 666, DateTimeKind.Utc).AddTicks(8869) });

            migrationBuilder.UpdateData(
                table: "tbl_ClassLevel",
                keyColumn: "ClassId",
                keyValue: 3,
                columns: new[] { "CreatedOn", "ModifiedDate" },
                values: new object[] { new DateTime(2026, 3, 7, 18, 13, 7, 666, DateTimeKind.Local).AddTicks(8870), new DateTime(2026, 3, 7, 13, 13, 7, 666, DateTimeKind.Utc).AddTicks(8871) });

            migrationBuilder.UpdateData(
                table: "tbl_ClassLevel",
                keyColumn: "ClassId",
                keyValue: 4,
                columns: new[] { "CreatedOn", "ModifiedDate" },
                values: new object[] { new DateTime(2026, 3, 7, 18, 13, 7, 666, DateTimeKind.Local).AddTicks(8872), new DateTime(2026, 3, 7, 13, 13, 7, 666, DateTimeKind.Utc).AddTicks(8873) });

            migrationBuilder.UpdateData(
                table: "tbl_Section",
                keyColumn: "iSectionId",
                keyValue: 1,
                columns: new[] { "CreatedDate", "ModifiedDate" },
                values: new object[] { new DateTime(2026, 3, 7, 13, 13, 7, 666, DateTimeKind.Utc).AddTicks(8911), new DateTime(2026, 3, 7, 13, 13, 7, 666, DateTimeKind.Utc).AddTicks(8913) });

            migrationBuilder.UpdateData(
                table: "tbl_Section",
                keyColumn: "iSectionId",
                keyValue: 2,
                columns: new[] { "CreatedDate", "ModifiedDate" },
                values: new object[] { new DateTime(2026, 3, 7, 13, 13, 7, 666, DateTimeKind.Utc).AddTicks(8914), new DateTime(2026, 3, 7, 13, 13, 7, 666, DateTimeKind.Utc).AddTicks(8915) });

            migrationBuilder.UpdateData(
                table: "tbl_Section",
                keyColumn: "iSectionId",
                keyValue: 3,
                columns: new[] { "CreatedDate", "ModifiedDate" },
                values: new object[] { new DateTime(2026, 3, 7, 13, 13, 7, 666, DateTimeKind.Utc).AddTicks(8916), new DateTime(2026, 3, 7, 13, 13, 7, 666, DateTimeKind.Utc).AddTicks(8917) });

            migrationBuilder.UpdateData(
                table: "tbl_Section",
                keyColumn: "iSectionId",
                keyValue: 4,
                columns: new[] { "CreatedDate", "ModifiedDate" },
                values: new object[] { new DateTime(2026, 3, 7, 13, 13, 7, 666, DateTimeKind.Utc).AddTicks(8918), new DateTime(2026, 3, 7, 13, 13, 7, 666, DateTimeKind.Utc).AddTicks(8919) });

            migrationBuilder.UpdateData(
                table: "tbl_Section",
                keyColumn: "iSectionId",
                keyValue: 5,
                columns: new[] { "CreatedDate", "ModifiedDate" },
                values: new object[] { new DateTime(2026, 3, 7, 13, 13, 7, 666, DateTimeKind.Utc).AddTicks(8922), new DateTime(2026, 3, 7, 13, 13, 7, 666, DateTimeKind.Utc).AddTicks(8922) });
        }
    }
}
