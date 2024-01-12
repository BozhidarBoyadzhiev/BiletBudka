using NUnit.Framework;
using TransportProject.BLL.Services;
using TransportProject.DAL.Models;
using System.Collections.Generic;

namespace NUnitTests
{
    public class BoughtTicketServiceTests
    {
        public BoughtTicketService boughtTicketService;
        [SetUp]
        public void Setup()
        {
            boughtTicketService = BoughtTicketService.GetInstance();
        }

        [Test]
        public void TestGetTicketById()
        {
            // Arrange
            int id = 1;

            // Act
            List<BoughtTicket> tickets = boughtTicketService.GetAllTicketsByUserId(id);

            // Assert
            Assert.That(tickets, Is.Not.Empty);
        }
    }
}
