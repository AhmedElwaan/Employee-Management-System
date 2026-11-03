using Demo.DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Demo.BLL.Interfaces
{
    public interface IEmployeeRepository : IGenricRepository<Employee>
    {
       IQueryable<Employee> GetEmployeeByAddress(string  address);

       IQueryable<Employee> SearchEmployeeByName(string name);
    }
}
