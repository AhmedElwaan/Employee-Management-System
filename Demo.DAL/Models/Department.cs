using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Demo.DAL.Models
{
    public class Department
    {
        public int ID { get; set; }

        [Required(ErrorMessage = "Code is required")]
        public int Code { get; set; }

        [Required(ErrorMessage = "Name is required")]
        public string Name { get; set; }
        public DateTime DateOfCreation { get; set; }
        public ICollection<Employee> Employees { get; set; } = new HashSet<Employee>(); 
    }
}
