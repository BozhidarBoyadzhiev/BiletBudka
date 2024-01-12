using NUnit.Framework;
using TransportProject.BLL.Services;
using TransportProject.DAL.Models;
using System.Collections.Generic;

namespace NUnitTests
{
    public class TicketServiceTest
    {
        public TicketService ticketService;
        [SetUp]
        public void Setup()
        {
            ticketService = TicketService.GetInstance();
        }

        [Test]
        public void TestGetAllTickets()
        {
            // Arrange

            // Act
            List<Ticket> tickets = ticketService.GetAllTickets();

            // Assert
            Assert.That(tickets, Is.Not.Empty);
        }

        [Test]
        public void TestGetTicketById()
        {
            // Arrange
            int id = 1;

            // Act
            List<Ticket> tickets = ticketService.GetTicketById(id);

            // Assert
            Assert.That(tickets, Is.Not.Empty);
        }
    }
}
