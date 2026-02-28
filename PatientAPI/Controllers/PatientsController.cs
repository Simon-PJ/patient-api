using Microsoft.AspNetCore.Mvc;

namespace PatientAPI.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class PatientsController : ControllerBase
    {
        private readonly ILogger<PatientsController> _logger;

        public PatientsController(ILogger<PatientsController> logger)
        {
            _logger = logger;
        }

        [HttpGet("{patientId}")]
        public IActionResult GetPatient(int patientId)
        {
            return Ok();
        }
    }
}
