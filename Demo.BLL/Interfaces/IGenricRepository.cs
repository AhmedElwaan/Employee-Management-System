using Demo.DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Demo.BLL.Interfaces
{
    public interface IGenricRepository<T> 
    {
        Task<IEnumerable<T>> GetAll();
        Task<T> Get(int id);
        Task Add(T module);
        void update(T module);
        void Delete(T module);
    }
}
