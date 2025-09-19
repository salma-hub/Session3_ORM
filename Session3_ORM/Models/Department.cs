using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Session3_ORM.Models
{
    public class Department
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int Serial { get; set; }
        public DateTime DateOfCreation { get; set; }
        //dep has many emp
        public virtual ICollection<Employee> Employees { get; set; }
    }
}
