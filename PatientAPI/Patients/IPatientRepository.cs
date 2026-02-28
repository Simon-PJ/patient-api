namespace PatientAPI.Patients
{
    public interface IPatientRepository
    {
        Patient? GetPatient(int patientId);
    }
}
