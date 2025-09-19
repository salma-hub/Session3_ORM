using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Session3_ORM.Models
{
    public class Employee
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int Age { get; set; }
        public string email { get; set; }
        // one emp for one dep
        public int dept_Id { get; set; }
        public virtual Department department { get; set; }

    }
}
