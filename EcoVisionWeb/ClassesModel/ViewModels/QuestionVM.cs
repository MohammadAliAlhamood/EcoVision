using Microsoft.AspNetCore.Mvc.Rendering;

namespace EcoVisionWeb.ClassesModel.ViewModels
{
    public class QuestionVM
    {
        public Question Question { get; set; } // بيانات السؤال
        public IEnumerable<SelectListItem> SurveyList { get; set; } // قائمة بالاستبيانات للاختيار
    }
}
