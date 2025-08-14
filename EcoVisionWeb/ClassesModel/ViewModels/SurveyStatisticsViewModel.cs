namespace EcoVisionWeb.ClassesModel.ViewModels
{
    public class SurveyStatisticsViewModel
    {
        public int TotalRespondents { get; set; } // إجمالي عدد المجيبين
        public List<SurveyStat> SurveyStats { get; set; } // إحصائيات الاستبيانات
        public List<MarketTrend> MarketTrends { get; set; } // توجهات السوق
    }
}
