using NUnit.Framework;
using TransportProject.BLL.Services;
using TransportProject.DAL.Models;
using System.Collections.Generic;

namespace NUnitTests
{
    public class GetActivityLogTests
    {
        public ActivityLogService activitLogService;
        [SetUp]
        public void Setup()
        {
            activitLogService = ActivityLogService.GetInstance();
        }

        [Test]
        public void TestGetTicketById()
        {
            // Arrange

            // Act
            List<ActivityLog> tickets = activitLogService.GetActivityLogs();

            // Assert
            Assert.That(tickets, Is.Not.Empty);
        }
    }
}
