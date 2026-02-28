using FluentAssertions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Moq;
using PatientAPI.Patients;

namespace PatientAPI.Tests
{
    public class PatientsControllerTests
    {
        private readonly Mock<ILogger<PatientsController>> loggerMock = new();
        private readonly Mock<IPatientRepository> patientRepoMock = new();

        [Fact]
        public void GetsPatientById()
        {
            var patient = new PatientBuilder().WithId(1).Build();

            patientRepoMock.Setup(repo => repo.GetPatient(patient.Id)).Returns(patient);

            var controller = new PatientsController(loggerMock.Object, patientRepoMock.Object);

            var result = controller.GetPatient(patient.Id);

            result.Should().BeOfType<OkObjectResult>();

            var patientResult = (result as OkObjectResult)?.Value as Patient;

            patientResult.Should().NotBeNull();
            patientResult.Should().BeEquivalentTo(patient);
        }

        [Fact]
        public void PatientIdNotInDatabase()
        {
            var patientId = 2;

            patientRepoMock.Setup(repo => repo.GetPatient(patientId)).Returns((Patient?)null);

            var controller = new PatientsController(loggerMock.Object, patientRepoMock.Object);

            var result = controller.GetPatient(patientId);

            result.Should().BeOfType<NotFoundObjectResult>();
        }
    }
}
