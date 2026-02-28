using PatientAPI.Patients;

namespace PatientAPI.Tests
{
    public class PatientBuilder
    {
        private Patient _patient;

        public PatientBuilder()
        {
            _patient = new Patient()
            {
                Id = 0,
                NHSNumber = "000 000 0000",
                Name = "Name",
                DateOfBirth = DateTime.Now,
                GPPractice = "Practice"
            };
        }

        public PatientBuilder WithId(int id)
        {
            _patient.Id = id;
            return this;
        }

        public Patient Build() => _patient;
    }
}
