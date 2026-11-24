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
    public class SectionController : BaseController
    {
        private readonly SMSDBContext _dBContext = null;
        public SectionController(SMSDBContext dBContext)
        {
            _dBContext = dBContext;
        }
        // GET: SectionController
        public ActionResult Index()
        {
            var sections = _dBContext.tbl_Section.Where(sec =>sec.SectionStatus == true).
                Select(sec => new ClassSectionModel
                {
                    iSectionId = sec.iSectionId,
                    SectionNo = sec.SectionNo,
                    SectionName = sec.SectionName,
                    SectionDesc = sec.SectionDesc
                });
            return View(sections);
        }

        // GET: SectionController/Details/5
        public ActionResult Details(int id)
        {
            return View();
        }

        // GET: SectionController/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: SectionController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Create(ClassSectionModel model)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    Section addNew = new Section()
                    {
                        SectionNo = model.SectionNo,
                        SectionName = model.SectionName,
                        SectionDesc = model.SectionDesc,
                        SectionStatus = true,
                        CreatedBy= LoggedInUserId,
                        CreatedDate = DateTime.UtcNow
                    };
                    await _dBContext.tbl_Section.AddAsync(addNew);
                    _dBContext.SaveChanges();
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

        // GET: SectionController/Edit/5
        public ActionResult Edit(int id)
        {
            if (id == null)
            {
                return RedirectToAction("Index");
            }
            var sections = _dBContext.tbl_Section.Find(id);
            if (sections == null)
            {
                return RedirectToAction("Index");
            }
            ClassSectionModel secModel = new ClassSectionModel()
            {
                iSectionId = sections.iSectionId,
                SectionNo = sections.SectionNo,
                SectionName = sections.SectionName,
                SectionDesc = sections.SectionDesc,
            };
            return View(secModel);
        }

        // POST: SectionController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Edit(int id, ClassSectionModel model)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    var section = _dBContext.tbl_Section.Find(id);
                    if (section == null)
                    {
                        return RedirectToAction("Index");
                    }
                    section.SectionNo = model.SectionNo;
                    section.SectionName = model.SectionName;
                    section.SectionDesc = model.SectionDesc;
                    section.ModifiedBy = LoggedInUserId;
                    section.ModifiedDate = DateTime.UtcNow;
                    await _dBContext.SaveChangesAsync();
                    return RedirectToAction(nameof(Index));
                }
                return View(model);
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", "Exception : " + ex.Message);
                return View(model);
            }
        }

        // GET: SectionController/Delete/5
        public ActionResult Delete(int id)
        {
            return View();
        }

        // POST: SectionController/Delete/5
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
