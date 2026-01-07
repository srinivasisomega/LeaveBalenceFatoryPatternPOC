using LeaveBalenceFatoryPatternPOC.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LeaveBalenceFatoryPatternPOC.Interfaces
{
    public interface ILeaveCalculationStrategy
    {
        void Apply(LeaveBalance balance, LeaveRule rule, bool isYearEnd);
    }

}
