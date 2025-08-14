namespace EcoVisionWeb.ClassesModel
{
    public class Survey
    {
        public int Id { get; set; } // المعرف الفريد للاستبيان
        public string Title { get; set; } // عنوان الاستبيان
        public DateTime CreatedDate { get; set; } // تاريخ إنشاء الاستبيان

        // العلاقات
        public ICollection<Question> Questions { get; set; } // الأسئلة التي يتضمنها الاستبيان
        public ICollection<SurveyResponse> SurveyResponses { get; set; } // استجابات المشاركين لهذا الاستبيان
    }
}
