namespace EcoVisionWeb.ClassesModel
{
    public class Response
    {
        public int Id { get; set; } // المعرف الفريد للإجابة
        public bool Answer { get; set; } // قيمة الإجابة (صح أو خطأ)

        // العلاقات
        public int QuestionId { get; set; } // السؤال الذي يتعلق به هذه الإجابة
        public Question Question { get; set; } // السؤال المرتبط بهذه الإجابة

        public int RespondentId { get; set; } // ربط الإجابة بالمشارك
        public Respondent Respondent { get; set; } // المشارك الذي قدم الإجابة
    }
}
