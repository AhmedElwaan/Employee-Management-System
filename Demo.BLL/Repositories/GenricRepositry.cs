using Demo.BLL.Interfaces;
using Demo.DAL.Context;
using Demo.DAL.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Demo.BLL.Repositories
{
    public class GenricRepositry<T> : IGenricRepository<T> where T : class
    {
        private protected readonly MVCDbcontext _Dbcontext;
        public GenricRepositry(MVCDbcontext dbcontext) // Ask for Object from Dbcontext
        {
            _Dbcontext = dbcontext;
        }
        public async Task Add(T module)
        {
            await _Dbcontext.Set<T>().AddAsync(module);
        }

        public void Delete(T module)
        {
            _Dbcontext.Set<T>().Remove(module);
        }

        public async Task<T> Get(int id)
        {
            return await _Dbcontext.Set<T>().FindAsync(id);
        }

        public async Task<IEnumerable<T>> GetAll()
        {
            if (typeof(T) == typeof(Employee))
                return (IEnumerable<T>) await _Dbcontext.Employees.Include(E => E.Department).ToListAsync();
            else
                return await _Dbcontext.Set<T>().ToListAsync();
            

        }

        public void update(T module)
        {
            _Dbcontext.Set<T>().Update(module);
        }
    }
}
