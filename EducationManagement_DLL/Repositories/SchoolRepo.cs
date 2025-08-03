using EducationManagement_DLL.Infrastructure;
using EducationManagement_DLL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EducationManagement_DLL.Repositories
{
    public interface ISchool:IBaseRepo<School>
    {

    }
   public class SchoolRepo:BaseRepo<School>,ISchool
    {
        //private SchoolContext context;
        public SchoolRepo(SchoolContext context) : base(context)
        {
           // this.context = context;
        }
    }
}
