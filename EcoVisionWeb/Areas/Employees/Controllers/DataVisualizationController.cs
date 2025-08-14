using EcoVisionWeb.ClassesModel.ViewModels;
using EcoVisionWeb.RepositoryPattern.IRepositoryPattern;
using Microsoft.AspNetCore.Mvc;
using System.Linq;

namespace EcoVisionWeb.Areas.Employees.Controllers
{
    [Area("Employees")]
    public class DataVisualizationController : Controller
    {
        private readonly IUnitOfWork _unitOfWork;

        public DataVisualizationController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public IActionResult Index()
        {
            // الحصول على البيانات الإحصائية
            var stats = GetSurveyStatistics();

            return View(stats);
        }

        private SurveyStatisticsViewModel GetSurveyStatistics()
        {
            // حساب إجمالي عدد المجيبين
            int totalRespondents = _unitOfWork.respondent.GetAll().Count();

            // الحصول على البيانات ذات العلاقة للاستبيانات والاستجابات
            var surveyResponses = _unitOfWork.surveyResponse.GetAll(includeProperties: "Survey,Respondent");
            var surveys = _unitOfWork.survey.GetAll();

            // حساب الإحصائيات لكل استبيان
            var surveyStats = surveys.Select(s => new SurveyStat
            {
                SurveyTitle = s.Title,
                TotalRespondents = surveyResponses.Count(sr => sr.SurveyId == s.Id),
                SuccessRate = surveyResponses.Count(sr => sr.SurveyId == s.Id) >= 10 ? "Successful" : "Needs Improvement"
            }).ToList();

            // تحليل توجهات السوق بناءً على نوع التوظيف
            var employmentCategories = _unitOfWork.respondent
                .GetAll()
                .GroupBy(r => r.EmploymentType)
                .Select(g => new MarketTrend
                {
                    Category = g.Key,
                    RespondentCount = g.Count()
                }).ToList();

            // إعادة البيانات كنموذج عرض
            return new SurveyStatisticsViewModel
            {
                TotalRespondents = totalRespondents,
                SurveyStats = surveyStats,
                MarketTrends = employmentCategories
            };
        }
    }
}
