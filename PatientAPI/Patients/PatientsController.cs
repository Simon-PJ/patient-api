using Microsoft.AspNetCore.Mvc;

namespace PatientAPI.Patients
{
    [ApiController]
    [Route("[controller]")]
    public class PatientsController : ControllerBase
    {
        private readonly ILogger<PatientsController> _logger;
        private readonly PatientFacade _patientFacade;

        public PatientsController(ILogger<PatientsController> logger, PatientFacade patientFacade)
        {
            _logger = logger;
            _patientFacade = patientFacade;
        }

        // If public we will want to do some sort of auth. See readme
        [HttpGet("{patientId}")]
        public async Task<IActionResult> GetPatient(int patientId)
        {
            _logger.LogInformation($"Request received for patient info for id {patientId}");

            var patient = await _patientFacade.GetPatient(patientId);

            if (patient == null)
            {
                _logger.LogInformation($"No patient was found for the id {patientId}");
                return NotFound($"No patient was found for the id {patientId}");
            }

            // We don't want to log the full patient because we don't want personal info in the logs
            _logger.LogInformation($"Successful retrieval of patient info for id {patientId}");

            return Ok(patient);
        }
    }
}
