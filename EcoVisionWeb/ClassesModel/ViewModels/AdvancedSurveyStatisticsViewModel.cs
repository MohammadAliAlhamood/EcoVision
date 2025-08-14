namespace EcoVisionWeb.ClassesModel.ViewModels
{
    public class AdvancedSurveyStatisticsViewModel
    {
        public int TotalRespondents { get; set; } // إجمالي عدد المجيبين
        public List<SurveyStat> SurveyStats { get; set; } // إحصائيات الاستبيانات
        public List<MarketTrend> GenderTrends { get; set; } // التوجهات حسب الجنس
        public List<MarketTrend> AgeTrends { get; set; } // التوجهات حسب الفئة العمرية
        public List<MarketTrend> EmploymentTrends { get; set; } // التوجهات حسب نوع التوظيف
        public List<QuestionAnswerDistribution> QuestionAnswerDistribution { get; set; } // توزيع الإجابات على الأسئلة
    }
}
