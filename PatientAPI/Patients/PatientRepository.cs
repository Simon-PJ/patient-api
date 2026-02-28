namespace PatientAPI.Patients
{
    public class PatientRepository : IPatientRepository
    {
        private readonly Dictionary<int, Patient> patients = new Dictionary<int, Patient>
        {
            { 1, new Patient { Id = 1, NHSNumber = "111 111 1111", Name = "Alfred Smith", DateOfBirth = DateTime.Parse("1/1/40"), GPPractice = "Largechester" } },
            { 123456, new Patient { Id = 123456, NHSNumber = "012 345 6789", Name = "Elizabeth Williams", DateOfBirth = DateTime.Parse("5/7/67"), GPPractice = "Manquay" } },
            { 34534, new Patient { Id = 34534, NHSNumber = "987 654 321", Name = "Dave Brown", DateOfBirth = DateTime.Parse("21/4/88"), GPPractice = "Frimpton-on-Sea" } },
            { 857, new Patient { Id = 857, NHSNumber = "999 999 999", Name = "Lucy Taylor", DateOfBirth = DateTime.Parse("29/10/05"), GPPractice = "Croaking" } },
            { 99, new Patient { Id = 99, NHSNumber = "000 000 000", Name = "Craig Johnson", DateOfBirth = DateTime.Parse("17/12/91"), GPPractice = "Largechester" } },
        };

        public Patient? GetPatient(int patientId) => patients.ContainsKey(patientId) ? patients[patientId] : null;
    }
}
