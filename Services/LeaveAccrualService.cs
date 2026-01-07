using LeaveBalenceFatoryPatternPOC.Factory;
using LeaveBalenceFatoryPatternPOC.Interfaces;
using LeaveBalenceFatoryPatternPOC.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LeaveBalenceFatoryPatternPOC.Services
{
    public class LeaveAccrualService
    {
        private readonly LeaveStrategyFactory _factory;
        private readonly ILeaveRuleRepository _ruleRepo;
        private readonly ILeaveBalanceRepository _balanceRepo;

        public LeaveAccrualService(
            LeaveStrategyFactory factory,
            ILeaveRuleRepository ruleRepo,
            ILeaveBalanceRepository balanceRepo)
        {
            _factory = factory;
            _ruleRepo = ruleRepo;
            _balanceRepo = balanceRepo;
        }

        public async Task ProcessAsync(EmployeeDto employee, bool isYearEnd)
        {
            var rule = await _ruleRepo.GetByDesignationAsync(employee.Designation);
            var balance = await _balanceRepo.GetAsync(employee.Id);

            var strategy = _factory.Resolve(employee.Designation);
            strategy.Apply(balance, rule, isYearEnd);

            await _balanceRepo.SaveAsync(balance);
        }
    }

}
