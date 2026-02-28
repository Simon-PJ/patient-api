using FluentAssertions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Moq;
using PatientAPI.Patients;

namespace PatientAPI.Tests
{
    public class PatientsControllerTests
    {
        [Fact]
        public void GetsPatientById()
        {
            var patientId = 1;
            var loggerMock = new Mock<ILogger<PatientsController>>();

            var patientRepoMock = new Mock<IPatientRepository>();
            patientRepoMock.Setup(repo => repo.GetPatient(patientId)).Returns(new Patient { Id = patientId });

            var controller = new PatientsController(loggerMock.Object, patientRepoMock.Object);

            var result = controller.GetPatient(patientId);

            result.Should().BeOfType<OkObjectResult>();

            var patient = (result as OkObjectResult)?.Value as Patient;

            patient.Should().NotBeNull();
            patient.Id.Should().Be(patientId);
        }
    }
}
