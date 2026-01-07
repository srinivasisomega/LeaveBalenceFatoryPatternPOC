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
   
    public class LeaveRuleRepository : ILeaveRuleRepository
    {
        private readonly LeaveDbContext _context;

        public LeaveRuleRepository(LeaveDbContext context)
        {
            _context = context;
        }

        public async Task<LeaveRule> GetByDesignationAsync(string designation)
        {
            var rule = await _context.LeaveRules
                .AsNoTracking()
                .FirstOrDefaultAsync(r => r.Designation == designation);

            if (rule == null)
                throw new InvalidOperationException(
                    $"No leave rule configured for designation: {designation}");

            return rule;
        }
    }

}
