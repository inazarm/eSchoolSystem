using eSchoolSystem.Areas.Admin.Models;
using eSchoolSystem.Data;
using eSchoolSystem.Models;
using eSchoolSystem.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace eSchoolSystem.Areas.Admin.Controllers
{
    [Authorize]
    [Area("Admin")]
    public class TeacherController : BaseController
    {
        private readonly SMSDBContext _dBContext = null;
        private readonly IWebHostEnvironment _webHostEnvironment = null;


        public TeacherController(SMSDBContext dBContext, IWebHostEnvironment hostEnvironment)
        {
            _dBContext = dBContext;
            _webHostEnvironment = hostEnvironment;
		}
        // GET: TeacherController
        public ActionResult Index()
        {
            var studentList = _dBContext.tbl_Teacher.ToList();
            IQueryable<Teacher> list = _dBContext.tbl_Teacher.Where(t=>t.Status==true && t.isDeleted==false);
            return View(list);
        }

        // GET: TeacherController/Details/5
        public ActionResult Details(int id)
        {
            return View();
        }

        // GET: TeacherController/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: TeacherController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Create(TeacherModel model)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    string uniqueFileName = UploadedFile(model);
                    Teacher newTeacher = new Teacher
                    {
                        FirstName = model.FirstName,
                        LastName = model.LastName,
                        FullName = model.FirstName + " " + model.LastName,
                        Qualification = model.Qualification,
                        Contact = model.Contact,
                        Email = model.Email,
                        CNIC = model.CNIC,
                        DOB = model.DOB,
                        Gender = model.Gender,
                        Subject = model.Subject,
                        JoiningDate = model.JoiningDate,
                        Salary = model.Salary,
                        ProfilePicture = uniqueFileName,
                        Status = true,
                        CreatedOn = DateTime.UtcNow,
                        CreatedBy = LoggedInUserId

				};
                    _dBContext.Add(newTeacher);
                    await _dBContext.SaveChangesAsync();
                    return RedirectToAction(nameof(Index));
                }
                return View();
            }
            catch
            {
                return View();
            }
        }

        // GET: TeacherController/Edit/5
        public async Task<ActionResult> Edit(int id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var Teacher = await _dBContext.tbl_Teacher.FindAsync(id);
            var TeacherModel = new TeacherModel()
            {
                iTeacherId=Teacher.iTeacherId,
                FirstName = Teacher.FirstName,
                LastName = Teacher.LastName,
                Qualification = Teacher.Qualification,
                Contact = Teacher.Contact,
                Email = Teacher.Email,
                CNIC = Teacher.CNIC,
                DOB = Teacher.DOB,
                Gender = Teacher.Gender,
                Subject = Teacher.Subject,
                JoiningDate = Teacher.JoiningDate,
                Salary = Teacher.Salary,
                ProfileImgURL = Teacher.ProfilePicture,
			};

            if (Teacher == null)
            {
                return NotFound();
            }
            return View(TeacherModel);
        }

        // POST: TeacherController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Edit(int id, TeacherModel model)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    var teacher = await _dBContext.tbl_Teacher.FindAsync(model.iTeacherId);
                    teacher.FirstName = model.FirstName;
                    teacher.LastName = model.LastName;
                    teacher.FullName = model.FirstName + " " + model.LastName;
                    teacher.Qualification = model.Qualification;
                    teacher.Contact = model.Contact;
                    teacher.Email = model.Email;
                    teacher.CNIC = model.CNIC;
                    teacher.DOB = model.DOB;
                    teacher.Gender = model.Gender;
                    teacher.Subject = model.Subject;
                    teacher.JoiningDate = model.JoiningDate;
                    teacher.Salary = model.Salary;
                    teacher.ModifiedBy = LoggedInUserId;
					teacher.ModifiedOn = DateTime.UtcNow;
                    if (model.ProfileImage != null)
                    {
                        if (model.ProfileImgURL != null)
                        {
                            string filePath = Path.Combine(_webHostEnvironment.WebRootPath,FileLocation.TchrProfileUploadFldr, model.ProfileImgURL);
                            System.IO.File.Delete(filePath);
                        }

                        teacher.ProfilePicture = UploadedFile(model);
                    }
                    _dBContext.Update(teacher);
                    await _dBContext.SaveChangesAsync();
                    return RedirectToAction(nameof(Index));
                }
                return View(model);
            }
            catch(Exception ex)
            {
                ModelState.AddModelError(null, "Exception : " + ex.Message);
                return View(model);
            }
        }

        // GET: TeacherController/Delete/5
        public ActionResult Delete(int id)
        {
			try
			{
                if (id == 0)
                {
					return RedirectToAction(nameof(Index));
				}
                var model = _dBContext.tbl_Teacher.Find(id);
                if (model == null)
                {
					return RedirectToAction(nameof(Index));
				}
                model.isDeleted = true;
                model.ModifiedBy = UserSessionHelper.GetUserId(HttpContext);
                model.ModifiedOn= DateTime.Now;
				_dBContext.SaveChanges();
				return RedirectToAction(nameof(Index));
			}
			catch
			{
				return View();
			}
        }

        // POST: TeacherController/Delete/5
        [HttpPost]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            if (_dBContext.tbl_Teacher == null)
            {
                return Problem("Teacher not found!");
            }
            var model = await _dBContext.tbl_Teacher.FindAsync(id);
            if (model != null)
            {
                model.isDeleted = true;
                model.ModifiedBy = UserSessionHelper.GetUserId(HttpContext);
                model.ModifiedOn = DateTime.Now;
                _dBContext.Update(model);
                await _dBContext.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }


        private string UploadedFile(TeacherModel model)
        {
            string uniqueFileName = null;
            if (model.ProfileImage != null)
            {
                string uploadsFolder = Path.Combine(_webHostEnvironment.WebRootPath, "images/TeacherProfile");
                var fileExt =
                uniqueFileName = Guid.NewGuid().ToString() + "_" + model.FirstName + Path.GetExtension(model.ProfileImage.FileName);
                string filePath = Path.Combine(uploadsFolder, uniqueFileName);
                using (var fileStream = new FileStream(filePath, FileMode.Create))
                {
                    model.ProfileImage.CopyTo(fileStream);
                }
            }
            return uniqueFileName;
        }
    }
}
