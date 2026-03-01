using PatientAPI.Exceptions;

namespace PatientAPI.Patients
{
    public class PatientRepository : IPatientRepository
    {
        private const bool ThrowException = false;

        private readonly Dictionary<int, Patient> patients = new Dictionary<int, Patient>
        {
            { 1, new Patient { Id = 1, NHSNumber = "111 111 1111", Name = "Alfred Smith", DateOfBirth = new DateTime(40, 1, 1), GPPractice = "Largechester" } },
            { 123456, new Patient { Id = 123456, NHSNumber = "012 345 6789", Name = "Elizabeth Williams", DateOfBirth = new DateTime(67, 7, 5), GPPractice = "Manquay" } },
            { 34534, new Patient { Id = 34534, NHSNumber = "987 654 321", Name = "Dave Brown", DateOfBirth = new DateTime(88, 4, 21), GPPractice = "Frimpton-on-Sea" } },
            { 857, new Patient { Id = 857, NHSNumber = "999 999 999", Name = "Lucy Taylor", DateOfBirth = new DateTime(05, 10, 29), GPPractice = "Croaking" } },
            { 99, new Patient { Id = 99, NHSNumber = "000 000 000", Name = "Craig Johnson", DateOfBirth = new DateTime(91, 12, 17), GPPractice = "Largechester" } },
        };

        public Patient? GetPatient(int patientId)
        {
            if (ThrowException)
            {
                throw new DatabaseException("Could not connect to database");
            }

            return patients.ContainsKey(patientId) ? patients[patientId] : null;
        }
    }
}
