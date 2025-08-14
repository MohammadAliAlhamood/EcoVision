using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using EcoVisionWeb.ClassesModel.ViewModels;
using EcoVisionWeb.RepositoryPattern.IRepositoryPattern;
using Microsoft.AspNetCore.Mvc.Rendering;
using EcoVision.Utility;
namespace EcoVisionWeb.Areas.ADMIN.Controllers
{
    [Area("ADMIN")]
    //[Authorize(Roles = SD.Role_Admin)]
    public class ResponseController : Controller
    {
        private readonly IUnitOfWork _unitOfWork;

        public ResponseController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public IActionResult Index()
        {
            var responseList = _unitOfWork.response.GetAll(includeProperties: "Question,Respondent").ToList();
            return View(responseList);
        }

        public IActionResult Upsert(int? id)
        {
            var responseVM = new ResponseVM
            {
                Response = id == null ? new ClassesModel.Response() : _unitOfWork.response.Get(r => r.Id == id),
                QuestionList = _unitOfWork.question.GetAll().Select(q => new SelectListItem
                {
                    Text = q.Text,
                    Value = q.Id.ToString()
                }),
                RespondentList = _unitOfWork.respondent.GetAll().Select(r => new SelectListItem
                {
                    Text = r.FullName,
                    Value = r.Id.ToString()
                })
            };

            if (id != null && responseVM.Response == null)
            {
                return NotFound();
            }
            return View(responseVM);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Upsert(ResponseVM responseVM)
        {
            try
            {
                if (responseVM.Response.Id == 0)
                {
                    _unitOfWork.response.Add(responseVM.Response);
                    TempData["success"] = "Response created successfully";
                }
                else
                {
                    _unitOfWork.response.Update(responseVM.Response);
                    TempData["success"] = "Response updated successfully";
                }
                _unitOfWork.Save();
                return RedirectToAction(nameof(Index));
            }
            catch (Exception)
            {

                responseVM.QuestionList = _unitOfWork.question.GetAll().Select(q => new SelectListItem
                {
                    Text = q.Text,
                    Value = q.Id.ToString()
                });
                responseVM.RespondentList = _unitOfWork.respondent.GetAll().Select(r => new SelectListItem
                {
                    Text = r.FullName,
                    Value = r.Id.ToString()
                });
                return View(responseVM);
            }
        }

        public IActionResult Delete(int? id)
        {
            if (id == null)
            {
                TempData["error"] = "Invalid response ID";
                return RedirectToAction(nameof(Index));
            }

            var responseToBeDeleted = _unitOfWork.response.Get(r => r.Id == id);
            if (responseToBeDeleted == null)
            {
                TempData["error"] = "Response not found";
                return RedirectToAction(nameof(Index));
            }

            _unitOfWork.response.Remove(responseToBeDeleted);
            _unitOfWork.Save();

            TempData["success"] = "Response deleted successfully";
            return RedirectToAction(nameof(Index));
        }
    }
}
