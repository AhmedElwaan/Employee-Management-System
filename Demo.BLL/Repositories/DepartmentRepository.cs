using Demo.BLL.Interfaces;
using Demo.DAL.Context;
using Demo.DAL.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Demo.BLL.Repositories
{
    public class DepartmentRepository : GenricRepositry<Department> , IDepartmentRepository
    {
        public DepartmentRepository(MVCDbcontext dpcontext) : base(dpcontext)
        {
            
        }
    }
}
