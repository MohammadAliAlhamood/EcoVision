namespace EcoVisionWeb.ClassesModel
{
    public class Question
    {
        public int Id { get; set; } // المعرف الفريد للسؤال
        public string Text { get; set; } // نص السؤال
        public string QuestionType { get; set; } // نوع السؤال (مثل نص، رقم، اختيار من متعدد)

        // العلاقات
        public int SurveyId { get; set; } // ربط السؤال بالاستبيان
        public Survey Survey { get; set; } // الاستبيان الذي ينتمي إليه السؤال
    }
}
