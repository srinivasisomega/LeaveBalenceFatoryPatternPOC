using System;
using LeaveBalenceFatoryPatternPOC.Interfaces;
using LeaveBalenceFatoryPatternPOC.Services;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Extensions.Logging;

namespace LeaveBalenceFatoryPatternPOC.Functions;

public class MonthlyLeaveAccrualFunction
{
    private readonly IEmployeeApiClient _employeeApi;
    private readonly LeaveAccrualService _service;

    public MonthlyLeaveAccrualFunction(
        IEmployeeApiClient employeeApi,
        LeaveAccrualService service)
    {
        _employeeApi = employeeApi;
        _service = service;
    }

    [Function("MonthlyLeaveAccrual")]
    public async Task Run([TimerTrigger("0 0/1 * * * *")] TimerInfo timer)
    {
        int page = 1;

        while (true)
        {
            var employees = await _employeeApi.GetEmployeesPagedAsync(page, 100);
            if (!employees.Any()) break;

            foreach (var emp in employees)
                await _service.ProcessAsync(emp, false);

            page++;
        }
    }
}
