using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using LeaveBalenceFatoryPatternPOC.Data;
using LeaveBalenceFatoryPatternPOC.Interfaces;
using LeaveBalenceFatoryPatternPOC.Models;
using Microsoft.EntityFrameworkCore;
namespace LeaveBalenceFatoryPatternPOC.Repositories
{
   

    public class LeaveBalanceRepository : ILeaveBalanceRepository
    {
        private readonly LeaveDbContext _context;

        public LeaveBalanceRepository(LeaveDbContext context)
        {
            _context = context;
        }

        public async Task<LeaveBalance> GetAsync(int employeeId)
        {
            var balance = await _context.LeaveBalances
                .FirstOrDefaultAsync(b => b.EmployeeId == employeeId);

            if (balance == null)
            {
                balance = new LeaveBalance
                {
                    EmployeeId = employeeId,
                    Acquired = 0,
                    Consumed = 0,
                    CarriedForward = 0
                };

                _context.LeaveBalances.Add(balance);
                await _context.SaveChangesAsync();
            }

            return balance;
        }

        public async Task SaveAsync(LeaveBalance balance)
        {
            _context.LeaveBalances.Update(balance);
            await _context.SaveChangesAsync();
        }
    }

}
