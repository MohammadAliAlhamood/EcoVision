 using Microsoft.AspNetCore.Mvc;
using EcoVisionWeb.ClassesModel.ViewModels;
using EcoVisionWeb.RepositoryPattern.IRepositoryPattern; // Assuming you have a repository interface
 
using EcoVisionWeb.ClassesModel;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace EcoVisionWeb.Areas.ADMIN.Controllers
{
    [Area("ADMIN")]
    //[Authorize(Roles = SD.Role_Admin)]
    public class QuestionController : Controller
    {
        private readonly IUnitOfWork _unitOfWork;

        public QuestionController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public IActionResult Index()
        {
            var questionList = _unitOfWork.question.GetAll(includeProperties: "Survey").ToList();
            return View(questionList);
        }

        public IActionResult Upsert(int? id)
        {
            var questionVM = new QuestionVM
            {
                Question = id == null ? new Question() : _unitOfWork.question.Get(q => q.Id == id),
                SurveyList = _unitOfWork.survey.GetAll().Select(s => new SelectListItem
                {
                    Text = s.Title,
                    Value = s.Id.ToString()
                })
            };

            if (id != null && questionVM.Question == null)
            {
                return NotFound();
            }
            return View(questionVM);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Upsert(QuestionVM questionVM)
        {
            try
            {
                if (questionVM.Question.Id == 0)
                {
                    _unitOfWork.question.Add(questionVM.Question);
                    TempData["success"] = "Question created successfully";
                }
                else
                {
                    _unitOfWork.question.Update(questionVM.Question);
                    TempData["success"] = "Question updated successfully";
                }

                _unitOfWork.Save();
                return RedirectToAction(nameof(Index));
            }
            catch (Exception)
            {

                questionVM.SurveyList = _unitOfWork.survey.GetAll().Select(s => new SelectListItem
                {
                    Text = s.Title,
                    Value = s.Id.ToString()
                });
                return View(questionVM); ;
            }
        }

        public IActionResult Delete(int? id)
        {
            if (id == null)
            {
                TempData["error"] = "Invalid question ID";
                return RedirectToAction(nameof(Index));
            }

            var questionToBeDeleted = _unitOfWork.question.Get(q => q.Id == id);
            if (questionToBeDeleted == null)
            {
                TempData["error"] = "Question not found";
                return RedirectToAction(nameof(Index));
            }

            _unitOfWork.question.Remove(questionToBeDeleted);
            _unitOfWork.Save();

            TempData["success"] = "Question deleted successfully";
            return RedirectToAction(nameof(Index));
        }
    }
}
