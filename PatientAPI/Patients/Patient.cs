namespace PatientAPI.Patients
{
    public class Patient
    {
        // Concerns about using int for id. See readme
        public int Id { get; set; }
        public string NHSNumber { get; set; }
        public string Name { get; set; }
        public DateTime DateOfBirth { get; set; }
        public string GPPractice { get; set; }
    }
}
