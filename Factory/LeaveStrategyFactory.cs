using LeaveBalenceFatoryPatternPOC.Interfaces;
using LeaveBalenceFatoryPatternPOC.Strategies;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LeaveBalenceFatoryPatternPOC.Factory
{
    public class LeaveStrategyFactory
    {
        private readonly IServiceProvider _provider;

        public LeaveStrategyFactory(IServiceProvider provider)
        {
            _provider = provider;
        }

        public ILeaveCalculationStrategy Resolve(string designation)
        {
            return designation switch
            {
                "Intern" => _provider.GetRequiredService<InternLeaveStrategy>(),
                "Engineer" => _provider.GetRequiredService<EngineerLeaveStrategy>(),
                "Manager" => _provider.GetRequiredService<ManagerLeaveStrategy>(),
                _ => throw new NotSupportedException()
            };
        }
    }
}
