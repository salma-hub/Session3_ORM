using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InhertanceMapping.Models
{
    public class PartTimeEmp:Employee
    {
        public decimal HourlyRate { get; set; }
        public     int hourWorks { get; set; }
       
    }
}
