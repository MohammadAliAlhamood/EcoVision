using Microsoft.AspNetCore.Mvc;
using EcoVisionWeb.RepositoryPattern.IRepositoryPattern;
using EcoVisionWeb.ClassesModel;
using Microsoft.AspNetCore.Mvc.Rendering;
namespace EcoVisionWeb.Areas.ADMIN.Controllers
{
    [Area("ADMIN")]
    //[Authorize(Roles = SD.Role_Admin)]
    public class SurveyResponseController : Controller
    {
        private readonly IUnitOfWork _unitOfWork;

        public SurveyResponseController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        // عرض جميع استجابات الاستبيانات
        public IActionResult Index()
        {
            var surveyResponseList = _unitOfWork.surveyResponse.GetAll(includeProperties: "Survey,Respondent").ToList();
            return View(surveyResponseList);
        }

        // عرض نموذج إضافة/تعديل استجابة استبيان
        public IActionResult Upsert(int? id)
        {
            var surveyResponse = id == null ? new SurveyResponse() : _unitOfWork.surveyResponse.Get(sr => sr.Id == id, includeProperties: "Responses");

            if (id != null && surveyResponse == null)
            {
                return NotFound();
            }

            ViewBag.SurveyList = _unitOfWork.survey.GetAll().Select(s => new SelectListItem
            {
                Text = s.Title,
                Value = s.Id.ToString()
            });

            ViewBag.RespondentList = _unitOfWork.respondent.GetAll().Select(r => new SelectListItem
            {
                Text = r.FullName,
                Value = r.Id.ToString()
            });

            return View(surveyResponse);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Upsert(SurveyResponse surveyResponse)
        {
            try
            {

                if (surveyResponse.Id == 0)
                {
                    _unitOfWork.surveyResponse.Add(surveyResponse);
                    TempData["success"] = "Survey response created successfully";
                }
                else
                {
                    _unitOfWork.surveyResponse.Update(surveyResponse);
                    TempData["success"] = "Survey response updated successfully";
                }

                _unitOfWork.Save();
                return RedirectToAction(nameof(Index));
            }
            catch (Exception)
            {


                ViewBag.SurveyList = _unitOfWork.survey.GetAll().Select(s => new SelectListItem
                {
                    Text = s.Title,
                    Value = s.Id.ToString()
                });

                ViewBag.RespondentList = _unitOfWork.respondent.GetAll().Select(r => new SelectListItem
                {
                    Text = r.FullName,
                    Value = r.Id.ToString()
                });

                return View(surveyResponse);
            }




        }

        // عرض تفاصيل استجابة محددة
        public IActionResult Details(int? id)
        {
            if (id == null)
            {
                TempData["error"] = "Invalid survey response ID";
                return RedirectToAction(nameof(Index));
            }

            var surveyResponse = _unitOfWork.surveyResponse.Get(sr => sr.Id == id, includeProperties: "Survey,Respondent,Responses.Question");
            if (surveyResponse == null)
            {
                TempData["error"] = "Survey response not found";
                return RedirectToAction(nameof(Index));
            }

            return View(surveyResponse);
        }

        // حذف استجابة استبيان
        public IActionResult Delete(int? id)
        {
            if (id == null)
            {
                TempData["error"] = "Invalid survey response ID";
                return RedirectToAction(nameof(Index));
            }

            var surveyResponseToBeDeleted = _unitOfWork.surveyResponse.Get(sr => sr.Id == id);
            if (surveyResponseToBeDeleted == null)
            {
                TempData["error"] = "Survey response not found";
                return RedirectToAction(nameof(Index));
            }

            _unitOfWork.surveyResponse.Remove(surveyResponseToBeDeleted);
            _unitOfWork.Save();

            TempData["success"] = "Survey response deleted successfully";
            return RedirectToAction(nameof(Index));
        }
    }
}
