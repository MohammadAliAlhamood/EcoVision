using EcoVisionWeb.AI;
using EcoVisionWeb.RepositoryPattern.IRepositoryPattern;
using EcoVisionWeb.ClassesModel;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Linq;

namespace EcoVisionWeb.Areas.Employees.Controllers
{
    [Area("Employees")]
    public class SurveyAnalysisController : Controller
    {
        private readonly IAIAnalysisService _aiAnalysisService;
        private readonly IUnitOfWork _unitOfWork;

        public SurveyAnalysisController(IAIAnalysisService aiAnalysisService, IUnitOfWork unitOfWork)
        {
            _aiAnalysisService = aiAnalysisService;
            _unitOfWork = unitOfWork;
        }

        public IActionResult AnalyzeSurveyResponses()
        {
            // جلب الاستجابات مع العلاقات المطلوبة
            var responses = _unitOfWork.response
                .GetAll(includeProperties: "Respondent,Question") // جلب البيانات المتعلقة بالمشارك والسؤال
                .ToList();

            // تحليل الاستجابات باستخدام خدمة الذكاء الاصطناعي
            var analysisResults = _aiAnalysisService.AnalyzeSurveyResponses(responses);

            return View(analysisResults); // سيتم عرض نتائج التحليل في الـ View
        }
    }
}
