using EducationManagement_DLL.Models;
using EducationManagement_DLL.Repositories;
using EducationManagement_DLL.Utility;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EducationManagement_DLL.Infrastructure
{
  public  interface IUnitOfWork:IDisposable
    {
        public ISchool? SchoolRepo { get; }
        public Modelmessage Save();

    }
    public class UnitOfWork : IUnitOfWork
    {
        private SchoolContext context;
       
        public UnitOfWork(SchoolContext db)
        {
            context = db;
        }
        public ISchool school;
        public ISchool SchoolRepo
        {
            get
            {
                if (school==null)
                {
                    school = new SchoolRepo(context);
                }
                return school;
            }
           
        }
        public Modelmessage Save()
        {
            Modelmessage modelMessage = new Modelmessage();
            try
            {
                if (context.SaveChanges() > 0)
                {
                    modelMessage.Message = $"Operation successful";
                    modelMessage.IsSucces = true;
                }
                else
                {
                    modelMessage.Message = $"Operation Failled ";
                    modelMessage.IsSucces = false;
                }
            }
            catch (Exception ex)
            {
                if (ex.InnerException != null)
                {
                    modelMessage.Message = ex.InnerException.Message;
                    modelMessage.IsSucces = false;
                }
                else
                {
                    modelMessage.Message = ex.Message;
                    modelMessage.IsSucces = false;
                }
            }
            return modelMessage;
        }
        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }

        protected virtual void Dispose(bool disposing)
        {
            if (disposing)
            {
                context.Dispose();
            }
        }

    }
}
