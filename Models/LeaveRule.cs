using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LeaveBalenceFatoryPatternPOC.Models
{
    public class LeaveRule
    {
        public int Id { get; set; }
        public string Designation { get; set; } = default!;
        public decimal MonthlyAccrual { get; set; }
        public decimal YearlyCarryForwardLimit { get; set; }
    }

}
