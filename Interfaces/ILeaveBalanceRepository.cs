using LeaveBalenceFatoryPatternPOC.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LeaveBalenceFatoryPatternPOC.Interfaces
{

    public interface ILeaveBalanceRepository
    {
        Task<LeaveBalance> GetAsync(int employeeId);
        Task SaveAsync(LeaveBalance balance);
    }

}
