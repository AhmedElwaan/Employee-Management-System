using Demo.BLL.Interfaces;
using Demo.DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Demo.BLL.Mock_Repository
{
    public class MockDepartmentRepository : IDepartmentRepository
    {
        public Task Add(Department module)
        {
            throw new NotImplementedException();
        }

        public void Delete(Department module)
        {
            throw new NotImplementedException();
        }

        public Task<Department> Get(int id)
        {
            throw new NotImplementedException();
        }

        public Task<IEnumerable<Department>> GetAll()
        {
            throw new NotImplementedException();
        }

        public void update(Department module)
        {
            throw new NotImplementedException();
        }
    }
}
