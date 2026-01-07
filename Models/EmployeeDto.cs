using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LeaveBalenceFatoryPatternPOC.Models
{
    public class EmployeeDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = default!;
        public string Designation { get; set; } = default!;
    }

}
