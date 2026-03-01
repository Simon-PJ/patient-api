using Microsoft.Extensions.Caching.Memory;
using PatientAPI.Exceptions;
using Polly;
using Polly.Retry;

namespace PatientAPI.Patients
{
    public class PatientFacade
    {
        private const int CacheTtlmins = 5;

        private readonly AsyncRetryPolicy _retryPolicy;
        private readonly IPatientRepository _patientRepository;
        private readonly IMemoryCache _cache;

        public PatientFacade(IPatientRepository patientRepository, IMemoryCache cache)
        {
            _retryPolicy = Policy.Handle<DatabaseException>().RetryAsync(3);
            _patientRepository = patientRepository;
            _cache = cache;
        }

        public async Task<Patient?> GetPatient(int patientId)
        {
            // In an enterprise system we might look to offload this from memory anduse an external cache such as Redis. See readme
            return await _cache.GetOrCreateAsync($"patient_{patientId}", async entry =>
            {
                entry.AbsoluteExpirationRelativeToNow = TimeSpan.FromSeconds(CacheTtlmins);
                return  await GetPatientFromRepo(patientId);
            });
        }

        private async Task<Patient?> GetPatientFromRepo(int patientId)
        {
            return await _retryPolicy.ExecuteAsync(() => Task.FromResult(_patientRepository.GetPatient(patientId)));
        }
    }
}
