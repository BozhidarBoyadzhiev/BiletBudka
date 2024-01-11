using NUnit.Framework;
using TransportProject.BLL.Services;

namespace NUnitTests
{
    public class Tests
    {
        [SetUp]
        public void Setup()
        {
        }

        [Test]
        public void TestIsEmptyWithEmptyInputs()
        {
            // Arrange
            AccountService accountService = AccountService.GetInstance();

            string username = "";
            string password = "";

            bool expectedResult = true;
            bool actualResult;

            // Act
            actualResult = accountService.IsEmpty(username, password);

            // Assert
            Assert.That(expectedResult, Is.EqualTo(actualResult));
        }

        [Test]
        public void TestIsEmptyWithInputs()
        {
            // Arrange
            AccountService accountService = AccountService.GetInstance();

            string username = "username";
            string password = "password";

            bool expectedResult = false;
            bool actualResult;

            // Act
            actualResult = accountService.IsEmpty(username, password);

            // Assert
            Assert.That(expectedResult, Is.EqualTo(actualResult));
        }
    }
}