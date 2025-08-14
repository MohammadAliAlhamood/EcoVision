namespace EcoVisionWeb.ClassesModel
{
    public class SurveyResponse
    {
        public int Id { get; set; } // المعرف الفريد للاستجابة
        public int RespondentId { get; set; } // معرف المشارك الذي قام بالاستجابة
        public Respondent Respondent { get; set; } // المشارك

        public int SurveyId { get; set; } // معرف الاستبيان الذي تمت الإجابة عليه
        public Survey Survey { get; set; } // الاستبيان

        public DateTime ResponseDate { get; set; } // تاريخ تقديم الاستجابة
        public ICollection<Response> Responses { get; set; } // قائمة بالإجابات على الأسئلة في هذا الاستبيان
    }
}
