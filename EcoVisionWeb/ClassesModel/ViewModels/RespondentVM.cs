using Microsoft.AspNetCore.Mvc.Rendering;

namespace EcoVisionWeb.ClassesModel.ViewModels
{
    public class RespondentVM
    {
        public Respondent Respondent { get; set; } // بيانات المشارك
        public IEnumerable<SelectListItem> CategoryList { get; set; } // قائمة بالفئات للاختيار منها
    }
}
