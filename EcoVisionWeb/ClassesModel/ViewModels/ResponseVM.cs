using Microsoft.AspNetCore.Mvc.Rendering;

namespace EcoVisionWeb.ClassesModel.ViewModels
{
    public class ResponseVM
    {
        public Response Response { get; set; }
        public IEnumerable<SelectListItem> QuestionList { get; set; }
        public IEnumerable<SelectListItem> RespondentList { get; set; }
    }
}
