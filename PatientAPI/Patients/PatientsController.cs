using Microsoft.AspNetCore.Mvc;

namespace PatientAPI.Patients
{
    [ApiController]
    [Route("[controller]")]
    public class PatientsController : ControllerBase
    {
        private readonly ILogger<PatientsController> _logger;
        private readonly IPatientRepository _patientRepository;

        public PatientsController(ILogger<PatientsController> logger, IPatientRepository patientRepository)
        {
            _logger = logger;
            _patientRepository = patientRepository;
        }

        [HttpGet("{patientId}")]
        public IActionResult GetPatient(int patientId)
        {
            var patient = _patientRepository.GetPatient(patientId);
            return Ok(patient);
        }
    }
}
