namespace EcoVisionWeb.ClassesModel.ViewModels
{
    public class SurveyStat
    {
        public string SurveyTitle { get; set; } // عنوان الاستبيان
        public int TotalRespondents { get; set; } // عدد المجيبين
        public string SuccessRate { get; set; } // نسبة النجاح
    }
}
