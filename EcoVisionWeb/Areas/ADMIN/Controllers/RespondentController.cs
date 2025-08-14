using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using EcoVisionWeb.ClassesModel;
using EcoVisionWeb.RepositoryPattern.IRepositoryPattern;
using System.Linq;
using EcoVision.Utility;

namespace EcoVisionWeb.Areas.ADMIN.Controllers
{
    [Area("ADMIN")]
    //[Authorize(Roles = SD.Role_Admin)]
    public class RespondentController : Controller
    {
        private readonly IUnitOfWork _unitOfWork;

        public RespondentController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public IActionResult Index()
        {
            var respondentList = _unitOfWork.respondent.GetAll().ToList();
            return View(respondentList);
        }

        public IActionResult Upsert(int? id)
        {
            Respondent respondent = id == null ? new Respondent() : _unitOfWork.respondent.Get(r => r.Id == id);

            if (id != null && respondent == null)
            {
                return NotFound();
            }

            return View(respondent);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Upsert(Respondent respondent)
        {

            try
            {

                if (respondent.Id == 0)
                {
                    _unitOfWork.respondent.Add(respondent);
                    TempData["success"] = "Respondent created successfully";
                }
                else
                {
                    _unitOfWork.respondent.Update(respondent);
                    TempData["success"] = "Respondent updated successfully";
                }
                _unitOfWork.Save();
                return RedirectToAction(nameof(Index));
            }
            catch (Exception)
            {

                return View(respondent);
            }

        }

        public IActionResult Delete(int? id)
        {
            if (id == null)
            {
                TempData["error"] = "Invalid respondent ID";
                return RedirectToAction(nameof(Index));
            }

            var respondentToBeDeleted = _unitOfWork.respondent.Get(r => r.Id == id);
            if (respondentToBeDeleted == null)
            {
                TempData["error"] = "Respondent not found";
                return RedirectToAction(nameof(Index));
            }

            _unitOfWork.respondent.Remove(respondentToBeDeleted);
            _unitOfWork.Save();

            TempData["success"] = "Respondent deleted successfully";
            return RedirectToAction(nameof(Index));
        }
    }
}
