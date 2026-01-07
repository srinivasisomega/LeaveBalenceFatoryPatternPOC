using LeaveBalenceFatoryPatternPOC.Interfaces;
using LeaveBalenceFatoryPatternPOC.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LeaveBalenceFatoryPatternPOC.Strategies
{
    public class EngineerLeaveStrategy : ILeaveCalculationStrategy
    {
        public void Apply(LeaveBalance balance, LeaveRule rule, bool isYearEnd)
        {
            balance.Acquired += rule.MonthlyAccrual;

            if (isYearEnd)
            {
                balance.CarriedForward = Math.Min(
                    balance.Acquired - balance.Consumed,
                    rule.YearlyCarryForwardLimit);
            }
        }
    }

}
