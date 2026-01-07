using LeaveBalenceFatoryPatternPOC.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LeaveBalenceFatoryPatternPOC.Interfaces
{
    public interface IEmployeeApiClient
    {
        Task<IEnumerable<EmployeeDto>> GetEmployeesPagedAsync(int page, int size);
    }
}
