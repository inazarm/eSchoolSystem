using eSchoolSystem.Areas.Admin.Models;
using eSchoolSystem.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace eSchoolSystem.Areas.Admin.Controllers
{
    [Authorize]
    [Area("Admin")]
    public class ClassLevelController : BaseController
    {
        private readonly SMSDBContext _dBContext=null;
        public ClassLevelController(SMSDBContext dBContext)
        {
            _dBContext = dBContext;
        }
        public ActionResult Index()
        {
            var AllClass = _dBContext.tbl_ClassLevel.Where(cls=>cls.ClassStatus==true).
                Select(cls => new ClassLevelModel { 
                tclsId=cls.ClassId,
                clsNo=cls.ClassNo,
                clsName=cls.ClassName,
                clsDesc=cls.ClassDesc
                });
            return View(AllClass);
        }

        public ActionResult Details(int id)
        {
            return View();
        }
        public ActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(ClassLevelModel model)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    ClassLevel newClass = new ClassLevel()
                    {
                        ClassNo = model.clsNo,
                        ClassName = model.clsName,
                        ClassDesc = model.clsDesc,
                        CreatedBy=LoggedInUserId,
                    };
                    _dBContext.tbl_ClassLevel.Add(newClass);
                    _dBContext.SaveChanges();
                    return RedirectToAction(nameof(Index));
                }
                return View(model);
            }
            catch
            {
                return View(model);
            }
        }

        public ActionResult Edit(int? id)
        {
            if (id==null)
            {
                return RedirectToAction("Index");
            }
            var clsLevel = _dBContext.tbl_ClassLevel.Find(id);
            if (clsLevel==null)
            {
                return RedirectToAction("Index");
            }
            ClassLevelModel clsModel=new ClassLevelModel()
            {
                tclsId=clsLevel.ClassId,
                clsNo=clsLevel.ClassNo,
                clsName=clsLevel.ClassName,
                clsDesc=clsLevel.ClassDesc,
            };
            return View(clsModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Edit(int id, ClassLevelModel model)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    var cls=_dBContext.tbl_ClassLevel.Find(id);
                    if (cls == null)
                    {
                        return RedirectToAction("Index");
                    }
                    cls.ClassNo = model.clsNo;
                    cls.ClassDesc = model.clsDesc;
                    cls.ClassName = model.clsName;
                    cls.ModifiedBy = LoggedInUserId;
                    cls.ModifiedDate = DateTime.UtcNow;
                    await _dBContext.SaveChangesAsync();
                    return RedirectToAction(nameof(Index));
                }
                return View(model);
            }
            catch(Exception ex)
            {
                ModelState.AddModelError("", "Exception : " + ex.Message);
                return View(model);
            }
        }


        public ActionResult Delete(int id)
        {
            return View();
        }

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
