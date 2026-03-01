using FluentAssertions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Moq;
using PatientAPI.Exceptions;
using PatientAPI.Patients;

namespace PatientAPI.Tests
{
    public class PatientsControllerTests
    {
        private readonly Mock<ILogger<PatientsController>> _loggerMock = new();
        private readonly Mock<IPatientRepository> _patientRepoMock = new();
        private readonly PatientFacade _patientFacade;

        public PatientsControllerTests()
        {
            _patientFacade = new PatientFacade(_patientRepoMock.Object);
        }

        [Fact]
        public async Task GetsPatientById()
        {
            var patient = new PatientBuilder().WithId(1).Build();

            _patientRepoMock.Setup(repo => repo.GetPatient(patient.Id)).Returns(patient);

            var controller = new PatientsController(_loggerMock.Object, _patientFacade);

            var result = await controller.GetPatient(patient.Id);

            result.Should().BeOfType<OkObjectResult>();

            var patientResult = (result as OkObjectResult)?.Value as Patient;

            patientResult.Should().NotBeNull();
            patientResult.Should().BeEquivalentTo(patient);
        }

        [Fact]
        public async Task PatientIdNotInDatabase()
        {
            var patientId = 2;

            _patientRepoMock.Setup(repo => repo.GetPatient(patientId)).Returns((Patient?)null);

            var controller = new PatientsController(_loggerMock.Object, _patientFacade);

            var result = await controller.GetPatient(patientId);

            result.Should().BeOfType<NotFoundObjectResult>();
        }

        [Fact]
        public async Task RetriesDatabaseOnError()
        {
            var patient = new PatientBuilder().WithId(1).Build();

            _patientRepoMock
                .SetupSequence(repo => repo.GetPatient(patient.Id))
                .Throws(new DatabaseException("Database down"))
                .Returns(patient);

            var controller = new PatientsController(_loggerMock.Object, _patientFacade);
            var result = await controller.GetPatient(patient.Id);

            result.Should().BeOfType<OkObjectResult>();
        }
    }
}
