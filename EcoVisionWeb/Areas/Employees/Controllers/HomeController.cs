using Microsoft.AspNetCore.Mvc;
using EcoVisionWeb.ClassesModel;
using EcoVisionWeb.ClassesModel.ViewModels; // سنحتاج لإنشاء ViewModel لهذه العملية
using EcoVisionWeb.RepositoryPattern.IRepositoryPattern;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Linq;

namespace EcoVision.Areas.Customer.Controllers
{
    [Area("Employees")]
    public class HomeController : Controller
    {
        private readonly IUnitOfWork _unitOfWork;

        public HomeController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        // عرض صفحة البداية التي تحتوي على عناوين الاستبيانات
        public IActionResult Index()
        {
            var surveys = _unitOfWork.survey.GetAll().ToList();
            return View(surveys); // سيتم عرض الاستبيانات في صفحة قائمة
        }

        // عرض النموذج الخاص بالمشارك والاستبيان المختار
        public IActionResult SurveyForm(int surveyId)
        {
            var survey = _unitOfWork.survey.Get(s => s.Id == surveyId, includeProperties: "Questions");
            if (survey == null)
            {
                TempData["error"] = "Survey not found";
                return RedirectToAction(nameof(Index));
            }

            var surveyFormVM = new SurveyFormVM
            {
                Survey = survey,
                Respondent = new Respondent() // لملء بيانات المشارك لاحقًا
            };

            return View(surveyFormVM);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult SurveyForm(SurveyFormVM surveyFormVM)
        {
     

            try
            {
                 // حفظ بيانات المشارك
                _unitOfWork.respondent.Add(surveyFormVM.Respondent);

                _unitOfWork.Save();

                // إعداد الاستجابة للاستبيان
                var surveyResponse = new SurveyResponse
                {
                    RespondentId = surveyFormVM.Respondent.Id,
                    SurveyId = surveyFormVM.Survey.Id,
                    ResponseDate = DateTime.Now
                };

                _unitOfWork.surveyResponse.Add(surveyResponse);
                _unitOfWork.Save();

                TempData["success"] = "Survey form submitted successfully!";
                return RedirectToAction(nameof(SurveyQuestions), new { surveyResponseId = surveyResponse.Id });
            }
            catch
            {
                var survey = _unitOfWork.survey.Get(s => s.Id == surveyFormVM.Survey.Id, includeProperties: "Questions");
                surveyFormVM.Survey = survey;
                TempData["error"] = "An error occurred while submitting the form.";
                return View(surveyFormVM);
            }
        }

        // عرض الأسئلة المرتبطة بالاستبيان
        public IActionResult SurveyQuestions(int surveyResponseId)
        {
            var surveyResponse = _unitOfWork.surveyResponse.Get(
                sr => sr.Id == surveyResponseId,
                includeProperties: "Survey.Questions"
            );

            if (surveyResponse == null)
            {
                TempData["error"] = "Survey response not found";
                return RedirectToAction(nameof(Index));
            }

            return View(surveyResponse); // سيتم عرض الأسئلة بناءً على الاستبيان
        }
    }
}
