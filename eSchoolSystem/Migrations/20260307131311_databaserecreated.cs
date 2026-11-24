using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace eSchoolSystem.Migrations
{
    /// <inheritdoc />
    public partial class databaserecreated : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "tbl_AcademicYear",
                columns: table => new
                {
                    AcademicYearId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    YearName = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    ShortName = table.Column<int>(type: "int", nullable: false),
                    StartDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    EndDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreateBy = table.Column<int>(type: "int", nullable: false),
                    ModifiedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedBy = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tbl_AcademicYear", x => x.AcademicYearId);
                });

            migrationBuilder.CreateTable(
                name: "tbl_Application",
                columns: table => new
                {
                    AppID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ShortName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    FullName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TagName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedBy = table.Column<int>(type: "int", nullable: false),
                    ModifiedBy = table.Column<int>(type: "int", nullable: true),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tbl_Application", x => x.AppID);
                });

            migrationBuilder.CreateTable(
                name: "tbl_AppMenu",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    Controller = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Action = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Area = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Icon = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ParentId = table.Column<int>(type: "int", nullable: true),
                    DisplayOrder = table.Column<int>(type: "int", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    CreatedBy = table.Column<int>(type: "int", nullable: false),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedBy = table.Column<int>(type: "int", nullable: true),
                    ModifiedOn = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tbl_AppMenu", x => x.Id);
                    table.ForeignKey(
                        name: "FK_tbl_AppMenu_tbl_AppMenu_ParentId",
                        column: x => x.ParentId,
                        principalTable: "tbl_AppMenu",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "tbl_AppRole",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RoleName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    RoleDescription = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    CreatedBy = table.Column<int>(type: "int", nullable: false),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedBy = table.Column<int>(type: "int", nullable: true),
                    ModifiedOn = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tbl_AppRole", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "tbl_Attendance_m",
                columns: table => new
                {
                    AttendanceId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ClassId = table.Column<int>(type: "int", nullable: false),
                    SectionId = table.Column<int>(type: "int", nullable: false),
                    SubjectId = table.Column<int>(type: "int", nullable: true),
                    AttendDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<int>(type: "int", nullable: false),
                    ModifiedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedBy = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tbl_Attendance_m", x => x.AttendanceId);
                });

            migrationBuilder.CreateTable(
                name: "tbl_AttendanceSession",
                columns: table => new
                {
                    SessionId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    EnrolId = table.Column<int>(type: "int", nullable: false),
                    AttendanceDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    IsFinalized = table.Column<bool>(type: "bit", nullable: false),
                    CreatedBy = table.Column<int>(type: "int", nullable: true),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedBy = table.Column<int>(type: "int", nullable: true),
                    UpdatedOn = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tbl_AttendanceSession", x => x.SessionId);
                });

            migrationBuilder.CreateTable(
                name: "tbl_AttendanceStatus",
                columns: table => new
                {
                    AttendanceStatusId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FullName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    ShortName = table.Column<string>(type: "nvarchar(1)", maxLength: 1, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tbl_AttendanceStatus", x => x.AttendanceStatusId);
                });

            migrationBuilder.CreateTable(
                name: "tbl_ClassLevel",
                columns: table => new
                {
                    ClassId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ClassNo = table.Column<int>(type: "int", nullable: false),
                    ClassName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ClassDesc = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ClassStatus = table.Column<bool>(type: "bit", nullable: false),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<int>(type: "int", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedBy = table.Column<int>(type: "int", nullable: true),
                    SystemIp = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tbl_ClassLevel", x => x.ClassId);
                });

            migrationBuilder.CreateTable(
                name: "tbl_Country",
                columns: table => new
                {
                    iCountryId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CountryName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    isActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tbl_Country", x => x.iCountryId);
                });

            migrationBuilder.CreateTable(
                name: "tbl_Courses",
                columns: table => new
                {
                    CourseId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CourseCode = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CourseName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CourseDecscription = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CourseStatus = table.Column<bool>(type: "bit", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedBy = table.Column<int>(type: "int", nullable: false),
                    ModifiedBy = table.Column<int>(type: "int", nullable: true),
                    SystemIp = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tbl_Courses", x => x.CourseId);
                });

            migrationBuilder.CreateTable(
                name: "tbl_Exam",
                columns: table => new
                {
                    ExamId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ExamName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<int>(type: "int", nullable: false),
                    ModifiedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedBy = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tbl_Exam", x => x.ExamId);
                });

            migrationBuilder.CreateTable(
                name: "tbl_FeeType",
                columns: table => new
                {
                    iFeeTypeId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TypeName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TypeDesc = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    FeeTypeStatus = table.Column<bool>(type: "bit", nullable: false),
                    CreateOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreateBy = table.Column<int>(type: "int", nullable: false),
                    ModifiedBy = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tbl_FeeType", x => x.iFeeTypeId);
                });

            migrationBuilder.CreateTable(
                name: "tbl_FeeVoucher",
                columns: table => new
                {
                    VoucherId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    StudentId = table.Column<int>(type: "int", nullable: false),
                    EntrollmentId = table.Column<int>(type: "int", nullable: false),
                    StudentName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    GRNo = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Admission = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Annual = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    AdmissionTest = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Monthly = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Discount = table.Column<byte>(type: "tinyint", nullable: false),
                    Arrears = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Penalty = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Exam = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    BookStationary = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Other = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Total = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    LateFee = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    GrandTotal = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    DueDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    FeesMonth = table.Column<DateTime>(type: "datetime2", nullable: false),
                    FeeType = table.Column<int>(type: "int", nullable: false),
                    IsPaid = table.Column<bool>(type: "bit", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<int>(type: "int", nullable: false),
                    ModifiedBy = table.Column<int>(type: "int", nullable: false),
                    SystemIP = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Status = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Remarks = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tbl_FeeVoucher", x => x.VoucherId);
                });

            migrationBuilder.CreateTable(
                name: "tbl_Gaurdian",
                columns: table => new
                {
                    iGuardianId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    GuardianName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    RelationWithStudent = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ContactNo = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CNICNo = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Email = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    WhatsApp = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Qualification = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    MotherQualifiction = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Occupation = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    MotherOccupation = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    OfficeAddress = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    OfficeContact = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedBy = table.Column<int>(type: "int", nullable: false),
                    ModifiedBy = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tbl_Gaurdian", x => x.iGuardianId);
                });

            migrationBuilder.CreateTable(
                name: "tbl_Section",
                columns: table => new
                {
                    iSectionId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SectionNo = table.Column<int>(type: "int", nullable: false),
                    SectionName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SectionDesc = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SectionStatus = table.Column<bool>(type: "bit", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<int>(type: "int", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedBy = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tbl_Section", x => x.iSectionId);
                });

            migrationBuilder.CreateTable(
                name: "tbl_StdStatus",
                columns: table => new
                {
                    iStatusId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    StatusId = table.Column<int>(type: "int", nullable: false),
                    StatusName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    StatusDesc = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tbl_StdStatus", x => x.iStatusId);
                });

            migrationBuilder.CreateTable(
                name: "tbl_Teacher",
                columns: table => new
                {
                    iTeacherId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FirstName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    LastName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    FullName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Contact = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Email = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CNIC = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DOB = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Gender = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Qualification = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Subject = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    JoiningDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Salary = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    ProfilePicture = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Status = table.Column<bool>(type: "bit", nullable: false),
                    isDeleted = table.Column<bool>(type: "bit", nullable: false),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<int>(type: "int", nullable: false),
                    ModifiedBy = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tbl_Teacher", x => x.iTeacherId);
                });

            migrationBuilder.CreateTable(
                name: "tbl_User",
                columns: table => new
                {
                    iUserId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    tRoleId = table.Column<int>(type: "int", nullable: false),
                    FullName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UserName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Email = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Password = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ContactNo = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    isActive = table.Column<bool>(type: "bit", nullable: false),
                    tUserStatus = table.Column<bool>(type: "bit", nullable: false),
                    Remarks = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<int>(type: "int", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedBy = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tbl_User", x => x.iUserId);
                });

            migrationBuilder.CreateTable(
                name: "tbl_AppUser",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Username = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PasswordHash = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    StatusId = table.Column<int>(type: "int", nullable: false),
                    Status = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    RoleId = table.Column<int>(type: "int", nullable: false),
                    CreatedBy = table.Column<int>(type: "int", nullable: false),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedBy = table.Column<int>(type: "int", nullable: true),
                    ModifiedOn = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tbl_AppUser", x => x.Id);
                    table.ForeignKey(
                        name: "FK_tbl_AppUser_tbl_AppRole_RoleId",
                        column: x => x.RoleId,
                        principalTable: "tbl_AppRole",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "tbl_RolePermission",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RoleId = table.Column<int>(type: "int", nullable: false),
                    MenuId = table.Column<int>(type: "int", nullable: false),
                    CanView = table.Column<bool>(type: "bit", nullable: false),
                    CanInsert = table.Column<bool>(type: "bit", nullable: false),
                    CanUpdate = table.Column<bool>(type: "bit", nullable: false),
                    CanDelete = table.Column<bool>(type: "bit", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    CreatedBy = table.Column<int>(type: "int", nullable: false),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedBy = table.Column<int>(type: "int", nullable: true),
                    ModifiedOn = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tbl_RolePermission", x => x.Id);
                    table.ForeignKey(
                        name: "FK_tbl_RolePermission_tbl_AppMenu_MenuId",
                        column: x => x.MenuId,
                        principalTable: "tbl_AppMenu",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_tbl_RolePermission_tbl_AppRole_RoleId",
                        column: x => x.RoleId,
                        principalTable: "tbl_AppRole",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "tbl_Attendance",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SessionId = table.Column<int>(type: "int", nullable: false),
                    StdId = table.Column<int>(type: "int", nullable: false),
                    EnrolId = table.Column<int>(type: "int", nullable: false),
                    AttendanceDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    AttendaceStatus = table.Column<string>(type: "char(1)", nullable: false),
                    IsPresent = table.Column<bool>(type: "bit", nullable: false),
                    Status = table.Column<bool>(type: "bit", nullable: false),
                    CreatedBy = table.Column<int>(type: "int", nullable: false),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedBy = table.Column<int>(type: "int", nullable: false),
                    UpdatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    AttendanceSessionSessionId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tbl_Attendance", x => x.Id);
                    table.ForeignKey(
                        name: "FK_tbl_Attendance_tbl_AttendanceSession_AttendanceSessionSessionId",
                        column: x => x.AttendanceSessionSessionId,
                        principalTable: "tbl_AttendanceSession",
                        principalColumn: "SessionId");
                });

            migrationBuilder.CreateTable(
                name: "tbl_CoursesClass",
                columns: table => new
                {
                    ClassCourseId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ClassId = table.Column<int>(type: "int", nullable: false),
                    CourseId = table.Column<int>(type: "int", nullable: false),
                    Status = table.Column<bool>(type: "bit", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<int>(type: "int", nullable: false),
                    ClassLevelClassId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tbl_CoursesClass", x => x.ClassCourseId);
                    table.ForeignKey(
                        name: "FK_tbl_CoursesClass_tbl_ClassLevel_ClassLevelClassId",
                        column: x => x.ClassLevelClassId,
                        principalTable: "tbl_ClassLevel",
                        principalColumn: "ClassId");
                    table.ForeignKey(
                        name: "FK_tbl_CoursesClass_tbl_Courses_CourseId",
                        column: x => x.CourseId,
                        principalTable: "tbl_Courses",
                        principalColumn: "CourseId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "tbl_ScheduleExam",
                columns: table => new
                {
                    ScheduleExamId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ExamId = table.Column<int>(type: "int", nullable: false),
                    ClassId = table.Column<int>(type: "int", nullable: false),
                    ClassLevelClassId = table.Column<int>(type: "int", nullable: true),
                    AcademicYearId = table.Column<int>(type: "int", nullable: false),
                    ExamStartDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ExamEndDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    IsPublished = table.Column<bool>(type: "bit", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<int>(type: "int", nullable: false),
                    ModifiedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedBy = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tbl_ScheduleExam", x => x.ScheduleExamId);
                    table.ForeignKey(
                        name: "FK_tbl_ScheduleExam_tbl_AcademicYear_AcademicYearId",
                        column: x => x.AcademicYearId,
                        principalTable: "tbl_AcademicYear",
                        principalColumn: "AcademicYearId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_tbl_ScheduleExam_tbl_ClassLevel_ClassLevelClassId",
                        column: x => x.ClassLevelClassId,
                        principalTable: "tbl_ClassLevel",
                        principalColumn: "ClassId");
                    table.ForeignKey(
                        name: "FK_tbl_ScheduleExam_tbl_Exam_ExamId",
                        column: x => x.ExamId,
                        principalTable: "tbl_Exam",
                        principalColumn: "ExamId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "tbl_FeesPayment",
                columns: table => new
                {
                    FeePaymentId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    VoucherId = table.Column<int>(type: "int", nullable: false),
                    StudentId = table.Column<int>(type: "int", nullable: false),
                    EnrollmentId = table.Column<int>(type: "int", nullable: false),
                    PaymentDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    PaymentReceived = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Arrears = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    CaryForword = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    PaymentRemarks = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedBy = table.Column<int>(type: "int", nullable: true),
                    ModifiedBy = table.Column<int>(type: "int", nullable: true),
                    Status = table.Column<bool>(type: "bit", nullable: false),
                    tVoucherId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tbl_FeesPayment", x => x.FeePaymentId);
                    table.ForeignKey(
                        name: "FK_tbl_FeesPayment_tbl_FeeVoucher_tVoucherId",
                        column: x => x.tVoucherId,
                        principalTable: "tbl_FeeVoucher",
                        principalColumn: "VoucherId");
                });

            migrationBuilder.CreateTable(
                name: "tbl_Student",
                columns: table => new
                {
                    StudentId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    StudentNo = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    PhotoUrl = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    FullName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DOB = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Age = table.Column<short>(type: "smallint", nullable: false),
                    Gender = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Religion = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Caste = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PlaceOfBirth = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CountryId = table.Column<int>(type: "int", nullable: false),
                    CountryName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CurrentAddress = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PermanentAddress = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ContactNo1 = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ContactNo2 = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Email = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    WhatsApp = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    MedicalIssue = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    BloodGroup = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    LastSchool = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    LastClass = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    LastSchoolYear = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    LastClassGrade = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    LastClassPercentage = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    StatusID = table.Column<int>(type: "int", nullable: false),
                    StatusName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedBy = table.Column<int>(type: "int", nullable: false),
                    ModifiedBy = table.Column<int>(type: "int", nullable: true),
                    DeletedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedBy = table.Column<int>(type: "int", nullable: true),
                    tGuardianId = table.Column<int>(type: "int", nullable: false),
                    guardianiGuardianId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tbl_Student", x => x.StudentId);
                    table.ForeignKey(
                        name: "FK_tbl_Student_tbl_Gaurdian_guardianiGuardianId",
                        column: x => x.guardianiGuardianId,
                        principalTable: "tbl_Gaurdian",
                        principalColumn: "iGuardianId");
                });

            migrationBuilder.CreateTable(
                name: "tbl_Admission",
                columns: table => new
                {
                    AdmissionId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    StudentId = table.Column<int>(type: "int", nullable: false),
                    ClassId = table.Column<int>(type: "int", nullable: false),
                    SectionId = table.Column<int>(type: "int", nullable: false),
                    GRNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ReceiptNo = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Remarks = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    AdmissionDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    MonthlyFee = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    IsApproved = table.Column<bool>(type: "bit", nullable: false),
                    CurrentStatus = table.Column<byte>(type: "tinyint", nullable: false),
                    FinalRemark = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreateBy = table.Column<int>(type: "int", nullable: false),
                    ModifiedBy = table.Column<int>(type: "int", nullable: true),
                    Ip_Address = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tbl_Admission", x => x.AdmissionId);
                    table.ForeignKey(
                        name: "FK_tbl_Admission_tbl_Student_StudentId",
                        column: x => x.StudentId,
                        principalTable: "tbl_Student",
                        principalColumn: "StudentId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "tbl_ExamResult",
                columns: table => new
                {
                    ExamResultId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ExamId = table.Column<int>(type: "int", nullable: false),
                    StudentId = table.Column<int>(type: "int", nullable: false),
                    CourseId = table.Column<int>(type: "int", nullable: false),
                    MarksObtained = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    TotalMarks = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Percentage = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    Grade = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsPassed = table.Column<bool>(type: "bit", nullable: false),
                    Remarks = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsAbsent = table.Column<bool>(type: "bit", nullable: false),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<int>(type: "int", nullable: false),
                    ModifiedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedBy = table.Column<int>(type: "int", nullable: true),
                    ScheduleExamId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tbl_ExamResult", x => x.ExamResultId);
                    table.ForeignKey(
                        name: "FK_tbl_ExamResult_tbl_Courses_CourseId",
                        column: x => x.CourseId,
                        principalTable: "tbl_Courses",
                        principalColumn: "CourseId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_tbl_ExamResult_tbl_Exam_ExamId",
                        column: x => x.ExamId,
                        principalTable: "tbl_Exam",
                        principalColumn: "ExamId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_tbl_ExamResult_tbl_ScheduleExam_ScheduleExamId",
                        column: x => x.ScheduleExamId,
                        principalTable: "tbl_ScheduleExam",
                        principalColumn: "ScheduleExamId");
                    table.ForeignKey(
                        name: "FK_tbl_ExamResult_tbl_Student_StudentId",
                        column: x => x.StudentId,
                        principalTable: "tbl_Student",
                        principalColumn: "StudentId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "tbl_StdAcademicHistory",
                columns: table => new
                {
                    HistoryId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    StudentId = table.Column<int>(type: "int", nullable: false),
                    ClassId = table.Column<int>(type: "int", nullable: false),
                    ClassLevelClassId = table.Column<int>(type: "int", nullable: true),
                    AcademicYearId = table.Column<int>(type: "int", nullable: false),
                    TotalMarks = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    Percentage = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    FinalGrade = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsPromoted = table.Column<bool>(type: "bit", nullable: false),
                    IsFailed = table.Column<bool>(type: "bit", nullable: false),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tbl_StdAcademicHistory", x => x.HistoryId);
                    table.ForeignKey(
                        name: "FK_tbl_StdAcademicHistory_tbl_AcademicYear_AcademicYearId",
                        column: x => x.AcademicYearId,
                        principalTable: "tbl_AcademicYear",
                        principalColumn: "AcademicYearId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_tbl_StdAcademicHistory_tbl_ClassLevel_ClassLevelClassId",
                        column: x => x.ClassLevelClassId,
                        principalTable: "tbl_ClassLevel",
                        principalColumn: "ClassId");
                    table.ForeignKey(
                        name: "FK_tbl_StdAcademicHistory_tbl_Student_StudentId",
                        column: x => x.StudentId,
                        principalTable: "tbl_Student",
                        principalColumn: "StudentId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "tbl_Promotion",
                columns: table => new
                {
                    PromotionId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    StudentId = table.Column<int>(type: "int", nullable: false),
                    AcademicYearId = table.Column<int>(type: "int", nullable: false),
                    ClassId = table.Column<int>(type: "int", nullable: false),
                    SectionId = table.Column<int>(type: "int", nullable: false),
                    AdmissionId = table.Column<int>(type: "int", nullable: false),
                    RollNo = table.Column<int>(type: "int", nullable: false),
                    EnrollmentDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    PromotionDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    EnrollmentRemark = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedBy = table.Column<int>(type: "int", nullable: false),
                    ModifiedBy = table.Column<int>(type: "int", nullable: true),
                    IpAddress = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ExitDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ExitReason = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ExitTypeId = table.Column<int>(type: "int", nullable: true),
                    IsPromoted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tbl_Promotion", x => x.PromotionId);
                    table.ForeignKey(
                        name: "FK_tbl_Promotion_tbl_AcademicYear_AcademicYearId",
                        column: x => x.AcademicYearId,
                        principalTable: "tbl_AcademicYear",
                        principalColumn: "AcademicYearId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_tbl_Promotion_tbl_Admission_AdmissionId",
                        column: x => x.AdmissionId,
                        principalTable: "tbl_Admission",
                        principalColumn: "AdmissionId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_tbl_Promotion_tbl_ClassLevel_ClassId",
                        column: x => x.ClassId,
                        principalTable: "tbl_ClassLevel",
                        principalColumn: "ClassId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_tbl_Promotion_tbl_Section_SectionId",
                        column: x => x.SectionId,
                        principalTable: "tbl_Section",
                        principalColumn: "iSectionId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_tbl_Promotion_tbl_Student_StudentId",
                        column: x => x.StudentId,
                        principalTable: "tbl_Student",
                        principalColumn: "StudentId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "tbl_Attendance_d",
                columns: table => new
                {
                    AttendDetailId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    AttendanceId = table.Column<int>(type: "int", nullable: false),
                    EnrollmentId = table.Column<int>(type: "int", nullable: false),
                    AttendanceStatusId = table.Column<int>(type: "int", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    AttendanceMasterAttendanceId = table.Column<int>(type: "int", nullable: true),
                    PromotionId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tbl_Attendance_d", x => x.AttendDetailId);
                    table.ForeignKey(
                        name: "FK_tbl_Attendance_d_tbl_AttendanceStatus_AttendanceStatusId",
                        column: x => x.AttendanceStatusId,
                        principalTable: "tbl_AttendanceStatus",
                        principalColumn: "AttendanceStatusId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_tbl_Attendance_d_tbl_Attendance_m_AttendanceMasterAttendanceId",
                        column: x => x.AttendanceMasterAttendanceId,
                        principalTable: "tbl_Attendance_m",
                        principalColumn: "AttendanceId");
                    table.ForeignKey(
                        name: "FK_tbl_Attendance_d_tbl_Promotion_PromotionId",
                        column: x => x.PromotionId,
                        principalTable: "tbl_Promotion",
                        principalColumn: "PromotionId");
                });

            migrationBuilder.InsertData(
                table: "tbl_AcademicYear",
                columns: new[] { "AcademicYearId", "CreateBy", "CreatedOn", "EndDate", "IsActive", "ModifiedBy", "ModifiedOn", "ShortName", "StartDate", "YearName" },
                values: new object[] { 1, 1, new DateTime(2025, 3, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 3, 31, 0, 0, 0, 0, DateTimeKind.Unspecified), true, null, null, 0, new DateTime(2025, 3, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "2025-2026" });

            migrationBuilder.InsertData(
                table: "tbl_Application",
                columns: new[] { "AppID", "CreatedBy", "CreatedOn", "FullName", "IsActive", "ModifiedBy", "ModifiedOn", "ShortName", "TagName" },
                values: new object[] { 1, 1, new DateTime(2026, 3, 7, 18, 13, 7, 666, DateTimeKind.Local).AddTicks(9001), "Learners Academy", true, null, null, "LA", "Future Begins here" });

            migrationBuilder.InsertData(
                table: "tbl_AttendanceStatus",
                columns: new[] { "AttendanceStatusId", "CreatedOn", "Description", "FullName", "IsActive", "ShortName" },
                values: new object[,]
                {
                    { 1, new DateTime(2026, 3, 7, 18, 13, 7, 666, DateTimeKind.Local).AddTicks(8963), "Student is present", "Present", true, "P" },
                    { 2, new DateTime(2026, 3, 7, 18, 13, 7, 666, DateTimeKind.Local).AddTicks(8965), "Student is absent", "Absent", true, "A" },
                    { 3, new DateTime(2026, 3, 7, 18, 13, 7, 666, DateTimeKind.Local).AddTicks(8967), "Student is on leave", "Leave", true, "L" }
                });

            migrationBuilder.InsertData(
                table: "tbl_ClassLevel",
                columns: new[] { "ClassId", "ClassDesc", "ClassName", "ClassNo", "ClassStatus", "CreatedBy", "CreatedOn", "ModifiedBy", "ModifiedDate", "SystemIp" },
                values: new object[,]
                {
                    { 1, "Ninth", "IX", 9, true, 1, new DateTime(2026, 3, 7, 18, 13, 7, 666, DateTimeKind.Local).AddTicks(8843), 1, new DateTime(2026, 3, 7, 13, 13, 7, 666, DateTimeKind.Utc).AddTicks(8861), null },
                    { 2, "Tenth", "X", 10, true, 1, new DateTime(2026, 3, 7, 18, 13, 7, 666, DateTimeKind.Local).AddTicks(8868), 1, new DateTime(2026, 3, 7, 13, 13, 7, 666, DateTimeKind.Utc).AddTicks(8869), null },
                    { 3, "Eleventh", "XI", 11, true, 1, new DateTime(2026, 3, 7, 18, 13, 7, 666, DateTimeKind.Local).AddTicks(8870), 1, new DateTime(2026, 3, 7, 13, 13, 7, 666, DateTimeKind.Utc).AddTicks(8871), null },
                    { 4, "Twelfth", "XII", 12, true, 1, new DateTime(2026, 3, 7, 18, 13, 7, 666, DateTimeKind.Local).AddTicks(8872), 1, new DateTime(2026, 3, 7, 13, 13, 7, 666, DateTimeKind.Utc).AddTicks(8873), null }
                });

            migrationBuilder.InsertData(
                table: "tbl_Section",
                columns: new[] { "iSectionId", "CreatedBy", "CreatedDate", "ModifiedBy", "ModifiedDate", "SectionDesc", "SectionName", "SectionNo", "SectionStatus" },
                values: new object[,]
                {
                    { 1, 1, new DateTime(2026, 3, 7, 13, 13, 7, 666, DateTimeKind.Utc).AddTicks(8911), 1, new DateTime(2026, 3, 7, 13, 13, 7, 666, DateTimeKind.Utc).AddTicks(8913), "Section A", "A", 1, true },
                    { 2, 1, new DateTime(2026, 3, 7, 13, 13, 7, 666, DateTimeKind.Utc).AddTicks(8914), 1, new DateTime(2026, 3, 7, 13, 13, 7, 666, DateTimeKind.Utc).AddTicks(8915), "Section B", "B", 2, true },
                    { 3, 1, new DateTime(2026, 3, 7, 13, 13, 7, 666, DateTimeKind.Utc).AddTicks(8916), 1, new DateTime(2026, 3, 7, 13, 13, 7, 666, DateTimeKind.Utc).AddTicks(8917), "Section C", "C", 3, true },
                    { 4, 1, new DateTime(2026, 3, 7, 13, 13, 7, 666, DateTimeKind.Utc).AddTicks(8918), 1, new DateTime(2026, 3, 7, 13, 13, 7, 666, DateTimeKind.Utc).AddTicks(8919), "Section D", "D", 4, true },
                    { 5, 1, new DateTime(2026, 3, 7, 13, 13, 7, 666, DateTimeKind.Utc).AddTicks(8922), 1, new DateTime(2026, 3, 7, 13, 13, 7, 666, DateTimeKind.Utc).AddTicks(8922), "Section E", "E", 5, true }
                });

            migrationBuilder.InsertData(
                table: "tbl_StdStatus",
                columns: new[] { "iStatusId", "StatusDesc", "StatusId", "StatusName" },
                values: new object[,]
                {
                    { 1, "Created but not admitted", 1, "Registered" },
                    { 2, "Admission completed", 2, "Enrolled" },
                    { 3, "Currently studying", 3, "Active" },
                    { 4, "Left school", 4, "Left" },
                    { 5, "Temporarily blocked", 5, "Suspended" },
                    { 6, "Removed by management", 6, "Expelled" },
                    { 7, "Completed final class", 7, "PassedOut" },
                    { 8, "Soft deleted", 8, "Deleted" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_tbl_Admission_StudentId",
                table: "tbl_Admission",
                column: "StudentId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_tbl_AppMenu_Name_ParentId",
                table: "tbl_AppMenu",
                columns: new[] { "Name", "ParentId" },
                unique: true,
                filter: "[Name] IS NOT NULL AND [ParentId] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_tbl_AppMenu_ParentId",
                table: "tbl_AppMenu",
                column: "ParentId");

            migrationBuilder.CreateIndex(
                name: "IX_tbl_AppUser_RoleId",
                table: "tbl_AppUser",
                column: "RoleId");

            migrationBuilder.CreateIndex(
                name: "IX_tbl_Attendance_AttendanceSessionSessionId",
                table: "tbl_Attendance",
                column: "AttendanceSessionSessionId");

            migrationBuilder.CreateIndex(
                name: "IX_tbl_Attendance_d_AttendanceMasterAttendanceId",
                table: "tbl_Attendance_d",
                column: "AttendanceMasterAttendanceId");

            migrationBuilder.CreateIndex(
                name: "IX_tbl_Attendance_d_AttendanceStatusId",
                table: "tbl_Attendance_d",
                column: "AttendanceStatusId");

            migrationBuilder.CreateIndex(
                name: "IX_tbl_Attendance_d_PromotionId",
                table: "tbl_Attendance_d",
                column: "PromotionId");

            migrationBuilder.CreateIndex(
                name: "IX_tbl_CoursesClass_ClassLevelClassId",
                table: "tbl_CoursesClass",
                column: "ClassLevelClassId");

            migrationBuilder.CreateIndex(
                name: "IX_tbl_CoursesClass_CourseId",
                table: "tbl_CoursesClass",
                column: "CourseId");

            migrationBuilder.CreateIndex(
                name: "IX_tbl_ExamResult_CourseId",
                table: "tbl_ExamResult",
                column: "CourseId");

            migrationBuilder.CreateIndex(
                name: "IX_tbl_ExamResult_ExamId",
                table: "tbl_ExamResult",
                column: "ExamId");

            migrationBuilder.CreateIndex(
                name: "IX_tbl_ExamResult_ScheduleExamId",
                table: "tbl_ExamResult",
                column: "ScheduleExamId");

            migrationBuilder.CreateIndex(
                name: "IX_tbl_ExamResult_StudentId_ExamId_CourseId",
                table: "tbl_ExamResult",
                columns: new[] { "StudentId", "ExamId", "CourseId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_tbl_FeesPayment_tVoucherId",
                table: "tbl_FeesPayment",
                column: "tVoucherId",
                unique: true,
                filter: "[tVoucherId] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_tbl_Promotion_AcademicYearId",
                table: "tbl_Promotion",
                column: "AcademicYearId");

            migrationBuilder.CreateIndex(
                name: "IX_tbl_Promotion_AdmissionId",
                table: "tbl_Promotion",
                column: "AdmissionId");

            migrationBuilder.CreateIndex(
                name: "IX_tbl_Promotion_ClassId",
                table: "tbl_Promotion",
                column: "ClassId");

            migrationBuilder.CreateIndex(
                name: "IX_tbl_Promotion_SectionId",
                table: "tbl_Promotion",
                column: "SectionId");

            migrationBuilder.CreateIndex(
                name: "IX_tbl_Promotion_StudentId_AcademicYearId",
                table: "tbl_Promotion",
                columns: new[] { "StudentId", "AcademicYearId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_tbl_RolePermission_MenuId",
                table: "tbl_RolePermission",
                column: "MenuId");

            migrationBuilder.CreateIndex(
                name: "IX_tbl_RolePermission_RoleId_MenuId",
                table: "tbl_RolePermission",
                columns: new[] { "RoleId", "MenuId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_tbl_ScheduleExam_AcademicYearId",
                table: "tbl_ScheduleExam",
                column: "AcademicYearId");

            migrationBuilder.CreateIndex(
                name: "IX_tbl_ScheduleExam_ClassLevelClassId",
                table: "tbl_ScheduleExam",
                column: "ClassLevelClassId");

            migrationBuilder.CreateIndex(
                name: "IX_tbl_ScheduleExam_ExamId",
                table: "tbl_ScheduleExam",
                column: "ExamId");

            migrationBuilder.CreateIndex(
                name: "IX_tbl_StdAcademicHistory_AcademicYearId",
                table: "tbl_StdAcademicHistory",
                column: "AcademicYearId");

            migrationBuilder.CreateIndex(
                name: "IX_tbl_StdAcademicHistory_ClassLevelClassId",
                table: "tbl_StdAcademicHistory",
                column: "ClassLevelClassId");

            migrationBuilder.CreateIndex(
                name: "IX_tbl_StdAcademicHistory_StudentId",
                table: "tbl_StdAcademicHistory",
                column: "StudentId");

            migrationBuilder.CreateIndex(
                name: "IX_tbl_Student_guardianiGuardianId",
                table: "tbl_Student",
                column: "guardianiGuardianId");

            migrationBuilder.CreateIndex(
                name: "IX_tbl_Student_StudentNo",
                table: "tbl_Student",
                column: "StudentNo",
                unique: true,
                filter: "[StudentNo] IS NOT NULL");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "tbl_Application");

            migrationBuilder.DropTable(
                name: "tbl_AppUser");

            migrationBuilder.DropTable(
                name: "tbl_Attendance");

            migrationBuilder.DropTable(
                name: "tbl_Attendance_d");

            migrationBuilder.DropTable(
                name: "tbl_Country");

            migrationBuilder.DropTable(
                name: "tbl_CoursesClass");

            migrationBuilder.DropTable(
                name: "tbl_ExamResult");

            migrationBuilder.DropTable(
                name: "tbl_FeesPayment");

            migrationBuilder.DropTable(
                name: "tbl_FeeType");

            migrationBuilder.DropTable(
                name: "tbl_RolePermission");

            migrationBuilder.DropTable(
                name: "tbl_StdAcademicHistory");

            migrationBuilder.DropTable(
                name: "tbl_StdStatus");

            migrationBuilder.DropTable(
                name: "tbl_Teacher");

            migrationBuilder.DropTable(
                name: "tbl_User");

            migrationBuilder.DropTable(
                name: "tbl_AttendanceSession");

            migrationBuilder.DropTable(
                name: "tbl_AttendanceStatus");

            migrationBuilder.DropTable(
                name: "tbl_Attendance_m");

            migrationBuilder.DropTable(
                name: "tbl_Promotion");

            migrationBuilder.DropTable(
                name: "tbl_Courses");

            migrationBuilder.DropTable(
                name: "tbl_ScheduleExam");

            migrationBuilder.DropTable(
                name: "tbl_FeeVoucher");

            migrationBuilder.DropTable(
                name: "tbl_AppMenu");

            migrationBuilder.DropTable(
                name: "tbl_AppRole");

            migrationBuilder.DropTable(
                name: "tbl_Admission");

            migrationBuilder.DropTable(
                name: "tbl_Section");

            migrationBuilder.DropTable(
                name: "tbl_AcademicYear");

            migrationBuilder.DropTable(
                name: "tbl_ClassLevel");

            migrationBuilder.DropTable(
                name: "tbl_Exam");

            migrationBuilder.DropTable(
                name: "tbl_Student");

            migrationBuilder.DropTable(
                name: "tbl_Gaurdian");
        }
    }
}
