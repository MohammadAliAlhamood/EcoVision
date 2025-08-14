namespace EcoVisionWeb.ClassesModel
{
    public class Respondent
    {
        public int Id { get; set; } // المعرف الفريد للمشارك
        public string FullName { get; set; } // الاسم الكامل للمشارك
        public string Category { get; set; } // الفئة، مثل "موظف حكومي" أو "مدير تنفيذي"
        public int Age { get; set; } // العمر
        public string Gender { get; set; } // النوع (ذكر/أنثى)
        public string EmploymentType { get; set; } // نوع الوظيفة، مثل "عمل حر" أو "قطاع خاص"

        // العلاقات
        public ICollection<SurveyResponse> SurveyResponses { get; set; } // الاستجابات التي قدمها المشارك
    }
}
