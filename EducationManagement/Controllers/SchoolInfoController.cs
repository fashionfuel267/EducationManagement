using EducationManagement_DLL.Infrastructure;
using EducationManagement_DLL.Models;
using EducationManagement_DLL.Utility;
using Microsoft.AspNetCore.Mvc;

namespace EducationManagement.Controllers
{
    public class SchoolInfoController : Controller
    {
        IUnitOfWork _unitOfWork;
        Modelmessage message;
        public SchoolInfoController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;//loosly couple or cohesion
            message = new Modelmessage();//tightly coupled or cohesion
        }
        public IActionResult Index()
        {
         var model=   _unitOfWork.SchoolRepo.GetAll();
            return View(model);
        }
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }
        [HttpPost]
        public IActionResult Create(School entity)
        {
            _unitOfWork.SchoolRepo.Add(entity);
            message= _unitOfWork.Save();
            if(message.IsSucces)
            {
                return RedirectToAction("Index");
            }
            ModelState.AddModelError("", message.Message);
            return View(entity);
        }
    }
}
