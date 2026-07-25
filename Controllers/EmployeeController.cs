using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SkillHub.API.Repository;
using System.Threading.Tasks;

namespace SkillHub.API.Controllers
{
    [ApiController]
    [ApiVersion("1.0")]
    [ApiVersion("2.0")]
    [Route("api/v{version:apiVersion}/[controller]")]
    public class EmployeeController : ControllerBase
    {
        private readonly IEmployeeRepository _employeeRepository;
        private readonly ILogger<EmployeeController> _logger;
        string _employeeName;
        public EmployeeController(Repository.IEmployeeRepository employeeRepository, ILogger<EmployeeController> logger)
        {
            _employeeRepository = employeeRepository;
            _logger = logger;
        }
        [HttpGet]
        [MapToApiVersion("1.0")]
        public async Task<IActionResult> GetEmployees()
        {
            _logger.LogError("Test endpoint triggere");
            var employees = await _employeeRepository.GetAll();

            return Ok(employees);
        }

        [HttpPost]
        [MapToApiVersion("2.0")]
        public async Task<IActionResult> AddEmployee(Models.Employee emp)
        {
            await _employeeRepository.Add(emp);
            return Ok();
        }
        [HttpPut]
        public async Task<IActionResult> UpdateEmployee(Models.Employee emp)
        {
            await _employeeRepository.Update(emp);
            return RedirectToAction("GetEmployees");
        }
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteEmployee(int id)
        {
           await _employeeRepository.Delete(id);
            return Ok();
        }
    }
}
