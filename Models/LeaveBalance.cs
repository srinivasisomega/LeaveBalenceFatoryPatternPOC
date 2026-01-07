using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
namespace LeaveBalenceFatoryPatternPOC.Models
{
    public class LeaveBalance
    {
        [Key] // ✅ Explicit PK
        public int EmployeeId { get; set; }

        public decimal Acquired { get; set; }
        public decimal Consumed { get; set; }
        public decimal CarriedForward { get; set; }
    }


}
