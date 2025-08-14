using EcoVisionWeb.ClassesModel.ViewModels;
using EcoVisionWeb.RepositoryPattern.IRepositoryPattern;
using Microsoft.AspNetCore.Mvc; 
namespace EcoVisionWeb.Areas.Employees.Controllers
{
    [Area("Employees")]
    public class AdvancedDataVisualizationController : Controller
    {
        private readonly IUnitOfWork _unitOfWork;

        public AdvancedDataVisualizationController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public IActionResult Index()
        {
            var stats = GetAdvancedSurveyStatistics();
            return View(stats);
        }

        private AdvancedSurveyStatisticsViewModel GetAdvancedSurveyStatistics()
        {
            // إجمالي عدد المجيبين
            int totalRespondents = _unitOfWork.respondent.GetAll().Count();

            // الحصول على بيانات الاستبيانات
            var surveyResponses = _unitOfWork.surveyResponse.GetAll(includeProperties: "Survey,Responses,Respondent");
            var surveys = _unitOfWork.survey.GetAll();

            // إحصائيات إجابة كل استبيان
            var surveyStats = surveys.Select(s => new SurveyStat
            {
                SurveyTitle = s.Title,
                TotalRespondents = surveyResponses.Count(sr => sr.SurveyId == s.Id),
                SuccessRate = surveyResponses.Count(sr => sr.SurveyId == s.Id) >= 10 ? "Successful" : "Needs Improvement"
            }).ToList();

            // تحليل التوجهات حسب الجنس
            var genderTrends = _unitOfWork.respondent
                .GetAll()
                .GroupBy(r => r.Gender)
                .Select(g => new MarketTrend
                {
                    Category = g.Key,
                    RespondentCount = g.Count()
                }).ToList();

            // تحليل التوجهات حسب الفئة العمرية
            var ageTrends = _unitOfWork.respondent
                .GetAll()
                .GroupBy(r => r.Age / 10 * 10) // تقسيم الفئة العمرية
                .Select(g => new MarketTrend
                {
                    Category = $"{g.Key}-{g.Key + 9} years",
                    RespondentCount = g.Count()
                }).ToList();

            // تحليل التوجهات حسب نوع التوظيف
            var employmentTrends = _unitOfWork.respondent
                .GetAll()
                .GroupBy(r => r.EmploymentType)
                .Select(g => new MarketTrend
                {
                    Category = g.Key,
                    RespondentCount = g.Count()
                }).ToList();

            // تحليل التوزيع الإجابي للأسئلة
            var questionAnswerDistribution = _unitOfWork.survey
                .GetAll()
                .Where(s => s.Questions != null && s.Questions.Any())  // التأكد من أن الأسئلة ليست null أو فارغة
                .SelectMany(s => s.Questions)
                .Select(q => new QuestionAnswerDistribution
                {
                    QuestionText = q.Text,
                    YesCount = surveyResponses.Count(sr => sr.Responses.Any(r => r.QuestionId == q.Id && r.Answer == true)),
                    NoCount = surveyResponses.Count(sr => sr.Responses.Any(r => r.QuestionId == q.Id && r.Answer == false))
                }).ToList();

            // إعادة الإحصائيات التفصيلية
            return new AdvancedSurveyStatisticsViewModel
            {
                TotalRespondents = totalRespondents,
                SurveyStats = surveyStats,
                GenderTrends = genderTrends,
                AgeTrends = ageTrends,
                EmploymentTrends = employmentTrends,
                QuestionAnswerDistribution = questionAnswerDistribution
            };
        }
    }
}
