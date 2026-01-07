using LeaveBalenceFatoryPatternPOC.Interfaces;
using LeaveBalenceFatoryPatternPOC.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Json;
using System.Text;
using System.Threading.Tasks;

namespace LeaveBalenceFatoryPatternPOC.Services
{
    public class EmployeeApiClient : IEmployeeApiClient
    {
        private readonly HttpClient _http;

        public EmployeeApiClient(HttpClient http)
        {
            _http = http;
        }

        public async Task<IEnumerable<EmployeeDto>> GetEmployeesPagedAsync(int page, int size)
        {
            var response = await _http.PostAsJsonAsync(
                "/api/employee/paged",
                new { pageNumber = page, pageSize = size });

            var result = await response.Content.ReadFromJsonAsync<PagedResult<EmployeeDto>>();
            return result!.Items;
        }
    }

}
