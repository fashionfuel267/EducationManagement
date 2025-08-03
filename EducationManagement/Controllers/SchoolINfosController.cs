using EducationManagement_DLL.Infrastructure;
using EducationManagement_DLL.Models;
using EducationManagement_DLL.Utility;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace EducationManagement.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SchoolINfosController : ControllerBase
    {
        IUnitOfWork _unitOfWork;
        Modelmessage message;
        public SchoolINfosController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;//loosly couple or cohesion
            message = new Modelmessage();//tightly coupled or cohesion

        }
        [HttpGet]
        public Task<IEnumerable< School>> Get()
        {
            var model = _unitOfWork.SchoolRepo.GetAll();
            return model;
        }
        [HttpPost]
        public IActionResult Post(School entity)
        {
            _unitOfWork.SchoolRepo.Add(entity);
          message=  _unitOfWork.Save();
            if(message.IsSucces)
            {
                return Created("",entity);
            }
            else
            {
                return Problem(message.Message);
            }
           
        }
        //public Task<IEnumerable<School>> Get()
        //{
        //    return _unitOfWork.SchoolRepo.GetAll();
        //}
    }
}
