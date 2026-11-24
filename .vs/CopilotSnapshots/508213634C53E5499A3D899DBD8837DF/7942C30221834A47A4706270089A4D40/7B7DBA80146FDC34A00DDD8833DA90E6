using eSchoolSystem.Areas.Admin.Models;
using Microsoft.EntityFrameworkCore;
using System;

namespace eSchoolSystem.Data
{
    public class SMSDBContext : DbContext
    {
        public SMSDBContext(DbContextOptions<SMSDBContext> options) : base(options)
        {

        }
        public DbSet<AppUser> tbl_AppUser { get; set; }
        public DbSet<AppMenu> tbl_AppMenu { get; set; }
        public DbSet<AppRole> tbl_AppRole { get; set; }
        public DbSet<RolePermission> tbl_RolePermission { get; set; }
        public DbSet<Student> tbl_Student { get; set; }
        public DbSet<Teacher> tbl_Teacher { get; set; }
        public DbSet<FeesPayment> tbl_FeesPayment { get; set; }
        public DbSet<FeeVoucher> tbl_FeeVoucher { get; set; }
        public DbSet<Admission> tbl_Admission { get; set; }
        public DbSet<Promotion> tbl_Promotion { get; set; }
        public DbSet<Guardian> tbl_Gaurdian { get; set; }
        public DbSet<ClassLevel> tbl_ClassLevel { get; set; }
        public DbSet<Course> tbl_Courses { get; set; }
        public DbSet<CoursesClass> tbl_CoursesClass { get; set; }
        public DbSet<Section> tbl_Section { get; set; }
        public DbSet<Country> tbl_Country { get; set; }
        public DbSet<User> tbl_User { get; set; }
        public DbSet<FeeType> tbl_FeeType { get; set; }
        public DbSet<StdStatus> tbl_StdStatus { get; set; }
        public DbSet<Attendance> tbl_Attendance { get; set; }
        public DbSet<AttendanceSession> tbl_AttendanceSession { get; set; }
        public DbSet<Attendance_m> tbl_Attendance_m { get; set; }
        public DbSet<Attendance_d> tbl_Attendance_d { get; set; }
        public DbSet<AttendanceStatus> tbl_AttendanceStatus { get; set; }
        public DbSet<Application> tbl_Application { get; set; }
        public DbSet<AcademicYear> tbl_AcademicYear { get; set; }
        public DbSet<Exam> tbl_Exam { get; set; }
        public DbSet<ExamResult> tbl_ExamResult { get; set; }
        public DbSet<ScheduleExam> tbl_ScheduleExam { get; set; }
        public DbSet<StudentAcademicHistory> tbl_StdAcademicHistory { get; set; }
        public DbSet<GradeSetup> tbl_GradeSetup { get; set; }
        public DbSet<ResultPublish> tbl_ResultPublish { get; set; }

        //protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        //{
        //    optionsBuilder.UseSqlServer("Server=.;DataBase=SchoolMS;User Id=sa; Password=sa123");
        //    base.OnConfiguring(optionsBuilder); 
        //}
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Student>()
                .HasIndex(s => s.StudentNo)
                .IsUnique();
            // Enrollment → Student (NO CASCADE)
            modelBuilder.Entity<Promotion>()
                .HasOne(e => e.Student)
                .WithMany(s => s.Promotions)
                .HasForeignKey(e => e.StudentId)
                .OnDelete(DeleteBehavior.Restrict);

            // Enrollment → Admission (CASCADE OK)
            modelBuilder.Entity<Promotion>()
                .HasOne(e => e.Admission)
                .WithMany()
                .HasForeignKey(e => e.AdmissionId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Promotion>()
               .HasIndex(p => new { p.StudentId, p.AcademicYearId })
               .IsUnique();

            modelBuilder.Entity<ScheduleExam>()
                .HasOne(schedule => schedule.ClassLevel)
                .WithMany()
                .HasForeignKey(schedule => schedule.ClassId)
                .OnDelete(DeleteBehavior.Restrict);

            base.OnModelCreating(modelBuilder);
            // Admission → Student (NO CASCADE)
            modelBuilder.Entity<Admission>()
                .HasOne(a => a.Student)
                .WithOne(s => s.Admission)
                .HasForeignKey<Admission>(a => a.StudentId)
                .OnDelete(DeleteBehavior.Restrict);

            // =========================
            // UNIQUE ADMISSION RULE
            // =========================
            modelBuilder.Entity<Admission>()
                .HasIndex(a => a.StudentId)
                .IsUnique();
            //Add Unique Constraint (Prevent Duplicate Menu)
            modelBuilder.Entity<AppMenu>()
                .HasIndex(m => new { m.Name, m.ParentId })
                .IsUnique();

            //Add Foreign Key Constraint for Menu Self-Reference
            modelBuilder.Entity<AppMenu>()
                .HasOne(m => m.Parent)
                .WithMany(m => m.Children)
                .HasForeignKey(m => m.ParentId)
                .OnDelete(DeleteBehavior.Restrict);
            //Add Index for Fast Permission Lookup
            modelBuilder.Entity<RolePermission>()
                .HasIndex(r => new { r.RoleId, r.MenuId })
                .IsUnique();
            modelBuilder.Entity<ExamResult>()
              .HasIndex(e => new { e.PromotionId, e.ExamId, e.CourseId })
              .IsUnique();
            modelBuilder.Entity<GradeSetup>(entity =>
            {
                entity.ToTable("tbl_GradeSetup", "dbo");
                entity.HasKey(e => e.GradeSetupId);

                entity.Property(e => e.GradeName)
                    .IsRequired()
                    .HasMaxLength(10);

                entity.Property(e => e.MinPercentage)
                    .HasColumnType("decimal(18,2)");

                entity.Property(e => e.MaxPercentage)
                    .HasColumnType("decimal(18,2)");

                entity.Property(e => e.GradePoint)
                    .HasColumnType("decimal(18,2)");
            });

            modelBuilder.Entity<ResultPublish>(entity =>
            {
                entity.ToTable("tbl_ResultPublish", "dbo");
                entity.HasKey(e => e.ResultPublishId);

                entity.Property(e => e.CreatedOn)
                    .HasDefaultValueSql("GETDATE()");
            });
            //"pass : super@admin.com" 
            modelBuilder.Entity<User>().HasData
                (
                    new User { iUserId = 1, tRoleId = 1, FullName = "Super Admin", UserName = "superadmin", Email = "super@admin.com", Password = "$2a$10$XYb5ccBn5x6F4nIKr7zyVOIMsVd1sIAIN7.std5w.hVyXughgWmEG", ContactNo = "super@admin.com", isActive = true, tUserStatus = true, Remarks = "This is super admin account.", CreatedOn = new DateTime(2026, 3, 14, 16, 48, 45, 106, DateTimeKind.Local).AddTicks(5806), CreatedBy = 1, ModifiedBy = 1, ModifiedDate = new DateTime(2026, 3, 14, 16, 48, 45, 106, DateTimeKind.Local).AddTicks(5818) }
                );
            modelBuilder.Entity<StdStatus>().HasData(
                new StdStatus { iStatusId = 1, StatusId = 1, StatusName = "Registered", StatusDesc = "Created but not admitted" },
                new StdStatus { iStatusId = 2, StatusId = 2, StatusName = "Enrolled", StatusDesc = "Admission completed" },
                new StdStatus { iStatusId = 3, StatusId = 3, StatusName = "Active", StatusDesc = "Currently studying" },
                new StdStatus { iStatusId = 4, StatusId = 4, StatusName = "Left", StatusDesc = "Left school" },
                new StdStatus { iStatusId = 5, StatusId = 5, StatusName = "Suspended", StatusDesc = "Temporarily blocked" },
                new StdStatus { iStatusId = 6, StatusId = 6, StatusName = "Expelled", StatusDesc = "Removed by management" },
                new StdStatus { iStatusId = 7, StatusId = 7, StatusName = "PassedOut", StatusDesc = "Completed final class" },
                new StdStatus { iStatusId = 8, StatusId = 8, StatusName = "Deleted", StatusDesc = "Soft deleted" }
            );
            modelBuilder.Entity<ClassLevel>().HasData(
               new ClassLevel { ClassId = 1, ClassNo = 9, ClassName = "IX", ClassDesc = "Ninth", ClassStatus = true, CreatedBy = 1, CreatedOn = new DateTime(2026, 3, 14, 16, 48, 45, 106, DateTimeKind.Local).AddTicks(6010), ModifiedDate = new DateTime(2026, 3, 14, 11, 48, 45, 106, DateTimeKind.Utc).AddTicks(6016), ModifiedBy = 1 },
               new ClassLevel { ClassId = 2, ClassNo = 10, ClassName = "X", ClassDesc = "Tenth", ClassStatus = true, CreatedBy = 1, CreatedOn = new DateTime(2026, 3, 14, 16, 48, 45, 106, DateTimeKind.Local).AddTicks(6021), ModifiedDate = new DateTime(2026, 3, 14, 11, 48, 45, 106, DateTimeKind.Utc).AddTicks(6022), ModifiedBy = 1 },
               new ClassLevel { ClassId = 3, ClassNo = 11, ClassName = "XI", ClassDesc = "Eleventh", ClassStatus = true, CreatedBy = 1, CreatedOn = new DateTime(2026, 3, 14, 16, 48, 45, 106, DateTimeKind.Local).AddTicks(6023), ModifiedDate = new DateTime(2026, 3, 14, 11, 48, 45, 106, DateTimeKind.Utc).AddTicks(6024), ModifiedBy = 1 },
               new ClassLevel { ClassId = 4, ClassNo = 12, ClassName = "XII", ClassDesc = "Twelfth", ClassStatus = true, CreatedBy = 1, CreatedOn = new DateTime(2026, 3, 14, 16, 48, 45, 106, DateTimeKind.Local).AddTicks(6025), ModifiedDate = new DateTime(2026, 3, 14, 11, 48, 45, 106, DateTimeKind.Utc).AddTicks(6026), ModifiedBy = 1 }
           );
            modelBuilder.Entity<Section>().HasData(
               new Section { iSectionId = 1, SectionNo = 1, SectionName = "A", SectionDesc = "Section A", SectionStatus = true, CreatedDate = new DateTime(2026, 3, 14, 11, 48, 45, 106, DateTimeKind.Utc).AddTicks(6061), CreatedBy = 1, ModifiedDate = new DateTime(2026, 3, 14, 11, 48, 45, 106, DateTimeKind.Utc).AddTicks(6062), ModifiedBy = 1 },
               new Section { iSectionId = 2, SectionNo = 2, SectionName = "B", SectionDesc = "Section B", SectionStatus = true, CreatedDate = new DateTime(2026, 3, 14, 11, 48, 45, 106, DateTimeKind.Utc).AddTicks(6064), CreatedBy = 1, ModifiedDate = new DateTime(2026, 3, 14, 11, 48, 45, 106, DateTimeKind.Utc).AddTicks(6064), ModifiedBy = 1 },
               new Section { iSectionId = 3, SectionNo = 3, SectionName = "C", SectionDesc = "Section C", SectionStatus = true, CreatedDate = new DateTime(2026, 3, 14, 11, 48, 45, 106, DateTimeKind.Utc).AddTicks(6066), CreatedBy = 1, ModifiedDate = new DateTime(2026, 3, 14, 11, 48, 45, 106, DateTimeKind.Utc).AddTicks(6066), ModifiedBy = 1 },
               new Section { iSectionId = 4, SectionNo = 4, SectionName = "D", SectionDesc = "Section D", SectionStatus = true, CreatedDate = new DateTime(2026, 3, 14, 11, 48, 45, 106, DateTimeKind.Utc).AddTicks(6067), CreatedBy = 1, ModifiedDate = new DateTime(2026, 3, 14, 11, 48, 45, 106, DateTimeKind.Utc).AddTicks(6068), ModifiedBy = 1 },
               new Section { iSectionId = 5, SectionNo = 5, SectionName = "E", SectionDesc = "Section E", SectionStatus = true, CreatedDate = new DateTime(2026, 3, 14, 11, 48, 45, 106, DateTimeKind.Utc).AddTicks(6070), CreatedBy = 1, ModifiedDate = new DateTime(2026, 3, 14, 11, 48, 45, 106, DateTimeKind.Utc).AddTicks(6071), ModifiedBy = 1 }

               );
            modelBuilder.Entity<AttendanceStatus>().HasData(
                new AttendanceStatus { AttendanceStatusId = 1, FullName = "Present", ShortName = 'P', Description = "Student is present", IsActive = true, CreatedOn = new DateTime(2026, 3, 14, 16, 48, 45, 106, DateTimeKind.Local).AddTicks(6111) },
                new AttendanceStatus { AttendanceStatusId = 2, FullName = "Absent", ShortName = 'A', Description = "Student is absent", IsActive = true, CreatedOn = new DateTime(2026, 3, 14, 16, 48, 45, 106, DateTimeKind.Local).AddTicks(6113) },
                new AttendanceStatus { AttendanceStatusId = 3, FullName = "Leave", ShortName = 'L', Description = "Student is on leave", IsActive = true, CreatedOn = new DateTime(2026, 3, 14, 16, 48, 45, 106, DateTimeKind.Local).AddTicks(6115) }
                );

            modelBuilder.Entity<Application>().HasData(
                new Application { AppID = 1, ShortName = "LA", FullName = "Learners Academy", TagName = "Future Begins here", IsActive = true, CreatedOn = new DateTime(2026, 3, 14, 16, 48, 45, 106, DateTimeKind.Local).AddTicks(6153), CreatedBy = 1 });
            modelBuilder.Entity<AcademicYear>().HasData(
                new AcademicYear
                {
                    AcademicYearId = 1, // Required when seeding
                    YearName = "2025-2026",
                    StartDate = new DateTime(2025, 3, 1),
                    EndDate = new DateTime(2026, 3, 31),
                    IsActive = true,
                    CreatedOn = new DateTime(2025, 3, 1),
                    CreateBy = 1
                });
            //modelBuilder.Entity<Exam>().HasData(
            //new Exam { ExamId = 1, ExamName = "Mid Term Exam", Description = "Mid term examination", IsActive = true },
            //new Exam { ExamId = 2, ExamName = "Final Exam", Description = "Final term examination", IsActive = true });

        }
    }
}
