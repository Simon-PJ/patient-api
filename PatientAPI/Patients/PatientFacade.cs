using PatientAPI.Exceptions;
using Polly;
using Polly.Retry;

namespace PatientAPI.Patients
{
    public class PatientFacade
    {
        private readonly AsyncRetryPolicy _retryPolicy;
        private readonly IPatientRepository _patientRepository;

        public PatientFacade(IPatientRepository patientRepository)
        {
            _retryPolicy = Policy.Handle<DatabaseException>().RetryAsync(3);
            _patientRepository = patientRepository;
        }

        public async Task<Patient?> GetPatient(int patientId)
        {
            return await _retryPolicy.ExecuteAsync(() => Task.FromResult(_patientRepository.GetPatient(patientId)));
        }
    }
}
