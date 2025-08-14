using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using EcoVisionWeb.RepositoryPattern.IRepositoryPattern;
using EcoVision.Utility;
using EcoVisionWeb.ClassesModel;
namespace EcoVisionWeb.Areas.ADMIN.Controllers
{
    [Area("ADMIN")]
    //[Authorize(Roles = SD.Role_Admin)]
    public class SurveyController : Controller
    {
        private readonly IUnitOfWork _unitOfWork;

        public SurveyController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public IActionResult Index()
        {
            var surveyList = _unitOfWork.survey.GetAll(includeProperties: "Questions").ToList();
            return View(surveyList);
        }

        public IActionResult Upsert(int? id)
        {
            Survey survey = id == null ? new Survey() : _unitOfWork.survey.Get(s => s.Id == id);

            if (id != null && survey == null)
            {
                return NotFound();
            }

            return View(survey);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Upsert(Survey survey)
        {
            try
            {
                if (survey.Id == 0)
                {
                    _unitOfWork.survey.Add(survey);
                    TempData["success"] = "Survey created successfully";
                }
                else
                {
                    _unitOfWork.survey.Update(survey);
                    TempData["success"] = "Survey updated successfully";
                }

                _unitOfWork.Save();
                return RedirectToAction(nameof(Index));
            }
            catch (Exception)
            {

                return View(survey);
            }



          
        }

        public IActionResult Delete(int? id)
        {
            if (id == null)
            {
                TempData["error"] = "Invalid survey ID";
                return RedirectToAction(nameof(Index));
            }

            var surveyToBeDeleted = _unitOfWork.survey.Get(s => s.Id == id);
            if (surveyToBeDeleted == null)
            {
                TempData["error"] = "Survey not found";
                return RedirectToAction(nameof(Index));
            }

            _unitOfWork.survey.Remove(surveyToBeDeleted);
            _unitOfWork.Save();

            TempData["success"] = "Survey deleted successfully";
            return RedirectToAction(nameof(Index));
        }
    }
}
