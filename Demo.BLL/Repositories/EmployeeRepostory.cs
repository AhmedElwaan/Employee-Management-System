using Demo.BLL.Interfaces;
using Demo.DAL.Context;
using Demo.DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Demo.BLL.Repositories
{
    public class EmployeeRepostory : GenricRepositry<Employee> , IEmployeeRepository
    {
        
        public EmployeeRepostory(MVCDbcontext dpcontext) : base(dpcontext)
        {
            
        }

        public IQueryable<Employee> GetEmployeeByAddress(string address)
        {
            throw new NotImplementedException();
        }

        public IQueryable<Employee> SearchEmployeeByName(string name)
            => _Dbcontext.Employees.Where(E => E.Name.ToLower().Contains(name.ToLower()));
    }
}
