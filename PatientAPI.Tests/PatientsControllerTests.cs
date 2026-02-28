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
            var patient = new PatientBuilder().WithId(1).Build();
            var loggerMock = new Mock<ILogger<PatientsController>>();

            var patientRepoMock = new Mock<IPatientRepository>();
            patientRepoMock.Setup(repo => repo.GetPatient(patient.Id)).Returns(patient);

            var controller = new PatientsController(loggerMock.Object, patientRepoMock.Object);

            var result = controller.GetPatient(patient.Id);

            result.Should().BeOfType<OkObjectResult>();

            var patientResult = (result as OkObjectResult)?.Value as Patient;

            patientResult.Should().NotBeNull();
            patientResult.Should().BeEquivalentTo(patient);
        }
    }
}
