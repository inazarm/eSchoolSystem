using eSchoolSystem.Areas.Admin.Models;
using eSchoolSystem.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;

namespace eSchoolSystem.Areas.Admin.Controllers
{
    [Authorize]
    [Area("Admin")]
    public class AttendanceController : BaseController
    {
        private readonly SMSDBContext _dBContext = null;
        public AttendanceController(SMSDBContext dBContext)
        {
            _dBContext = dBContext;
        }
        // GET: AttendanceController
        public ActionResult Index()
        {
            return View();
        }

        [HttpGet("classes")]
        public IActionResult GetClasses()
        {
            var classes = _dBContext.tbl_ClassLevel
                .Where(x => x.ClassStatus)
                .Select(x => new
                {
                    x.ClassId,
                    x.ClassName
                })
                .OrderBy(x => x.ClassName)
                .ToList();

            return Json(classes);
        }
        [HttpGet]
        public IActionResult GetSections(int classId)
        {
            var sections = _dBContext.tbl_Section
                .Where(x => x.SectionStatus)
                .Select(x => new
                {
                    x.iSectionId,
                    x.SectionNo,
                    x.SectionName
                })
                .OrderBy(x =>x.SectionNo)
                .ToList();

            return Json(sections);
        }

        [HttpGet]
        public IActionResult GetSubjectsByClass(int classId)
        {
            var subjects = _dBContext.tbl_CoursesClass
                .Where(x => x.ClassId == classId && x.Status && !x.IsDeleted)
                .Select(x => new
                {
                    x.Course.CourseId,
                    x.Course.CourseName,
                    x.Course.CourseCode
                })
                .OrderBy(x => x.CourseName)
                .ToList();

            return Json(subjects);
        }

        public IActionResult GetStudentsWithSecions(int classId, int sectionId)
        {
            var students = (
                from e in _dBContext.tbl_Promotion
                join s in _dBContext.tbl_Student on e.StudentId equals s.StudentId
                where e.ClassId == classId
                      && e.SectionId == sectionId
                      && e.IsActive
                select new
                {
                    s.StudentId,
                    s.StudentNo,
                    s.FullName,
                    AttendanceStatusId = 1 // default Present
                }
            ).OrderBy(x => x.FullName).ToList();

            return Json(students);
        }
        public IActionResult GetStudents(int classId)
        {
            var students = (
                from e in _dBContext.tbl_Promotion
                join a in _dBContext.tbl_Admission on e.AdmissionId equals a.AdmissionId
                join s in _dBContext.tbl_Student on e.StudentId equals s.StudentId
                where e.ClassId == classId && e.IsActive
                select new
                {
                    e.PromotionId,
                    e.AdmissionId,
                    e.ClassId,
                    e.SectionId,                    
                    s.StudentId,
                    s.FullName,
                    s.StudentNo
                }
            ).OrderBy(x => x.FullName).ToList();

            return Json(students);
        }

        public IActionResult GetStudentsInClass(int classId)
        {
            var students = (
                from e in _dBContext.tbl_Promotion
                join a in _dBContext.tbl_Admission on e.AdmissionId equals a.AdmissionId
                join s in _dBContext.tbl_Student on e.StudentId equals s.StudentId
                where e.ClassId == classId && e.IsActive
                select new
                {
                    e.PromotionId,
                    e.AdmissionId,
                    e.ClassId,
                    e.SectionId,
                    s.StudentId,
                    s.FullName,
                    a.GRNumber
                }
            ).OrderBy(x => x.FullName).ToList();

            return Json(students);
        }
        // GET: AttendanceController/Details/5
        public ActionResult Details(int id)
        {
            return View();
        }

        // GET: AttendanceController/Create
        public ActionResult Create()
        {
            ViewBag.Classes = _dBContext.tbl_ClassLevel.Where(x=>x.ClassStatus == true).ToList();
            ViewBag.Sections = _dBContext.tbl_Section.Where(s=>s.SectionStatus == true).ToList();
            return View();
        }
        [HttpPost]
        public IActionResult Create([FromBody] AttendanceMarkModel model)
        {
            if (model == null || model.Students == null || !model.Students.Any())
                return BadRequest("Invalid attendance data");

            //DUPLICATE CHECK
            bool alreadyMarked = _dBContext.tbl_Attendance_m.Any(x =>
                x.ClassId == model.ClassId &&
                x.AttendDate.Date == model.AttendanceDate.Date &&
                x.IsActive
            );

            if (alreadyMarked)
            {
                return Conflict(new
                {
                    message = "Attendance already marked for select class and date."
                });
            }
            using var transaction = _dBContext.Database.BeginTransaction();
            try
            {
                // 1️⃣ SAVE MASTER
                var master = new Attendance_m
                {
                    ClassId = model.ClassId,
                    AttendDate = model.AttendanceDate,
                    IsActive = true,
                    CreatedOn = DateTime.Now,
                    CreatedBy = LoggedInUserId // get from session
                };

                _dBContext.tbl_Attendance_m.Add(master);
                _dBContext.SaveChanges(); // generates AttendanceId

                // 2️⃣ SAVE DETAILS
                var details = model.Students.Select(s => new Attendance_d
                {
                    AttendanceId = master.AttendanceId,
                    EnrollmentId = s.EnrollmentId,
                    AttendanceStatusId = s.AttendanceStatusId,
                    IsActive = true,
                    CreatedOn = DateTime.Now
                }).ToList();

                _dBContext.tbl_Attendance_d.AddRange(details);
                _dBContext.SaveChanges();

                transaction.Commit();
                return Ok();
            }
            catch
            {
                transaction.Rollback();
                return StatusCode(500, "Error saving attendance");
            }
        }


        // GET: AttendanceController/Create
        public ActionResult StudentAttendance()
        {
            ViewBag.Classes = _dBContext.tbl_ClassLevel.Where(x => x.ClassStatus == true).ToList();
            return View();
        }
        [HttpPost]
        public IActionResult StudentAttendance([FromBody] StudetnWiseAttendanceModel model)
        {
            if (model == null)
                return BadRequest("Invalid data");

            try
            {
                // Find existing attendance for SAME student + SAME date
                var existingDetail = (
                    from d in _dBContext.tbl_Attendance_d
                    join m in _dBContext.tbl_Attendance_m
                        on d.AttendanceId equals m.AttendanceId
                    where d.EnrollmentId == model.EnrollmentId
                          && m.AttendDate.Date == model.AttendanceDate.Date
                          && m.ClassId == model.ClassId
                    select new { d, m }
                ).FirstOrDefault();

                // Attendance not found → STOP
                if (existingDetail == null)
                {
                    return Conflict(new
                    {
                        message = "Attendance not found for selected student and date. Please mark attendance from class attendance screen."
                    });
                }

                // UPDATE ONLY
                existingDetail.d.AttendanceStatusId = model.StatusId;
                existingDetail.d.ModifiedOn = DateTime.Now;

                existingDetail.m.ModifiedOn = DateTime.Now;
                existingDetail.m.ModifiedBy = LoggedInUserId; // session user

                _dBContext.SaveChanges();

                return Ok(new
                {
                    message = "Attendance updated successfully"
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        // GET: AttendanceController/Edit/5
        public ActionResult Edit(int id)
        {
            return View();
        }

        // POST: AttendanceController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(int id, IFormCollection collection)
        {
            try
            {
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }

        // GET: AttendanceController/Delete/5
        public ActionResult Delete(int id)
        {
            return View();
        }

        // POST: AttendanceController/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(int id, IFormCollection collection)
        {
            try
            {
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }
    }
}
