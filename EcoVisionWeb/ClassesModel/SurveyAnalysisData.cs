using EcoVisionWeb.ClassesModel.ViewModels;

namespace EcoVisionWeb.ClassesModel
{
    public class SurveyAnalysisData
    {
        public int TotalRespondents { get; set; }
        public List<SurveyStat> SurveyStats { get; set; }
        public List<MarketTrend> GenderTrends { get; set; }
        public List<MarketTrend> AgeTrends { get; set; }
        public List<MarketTrend> EmploymentTrends { get; set; }
        public List<QuestionAnswerDistribution> QuestionAnswerDistribution { get; set; }
    }

}
