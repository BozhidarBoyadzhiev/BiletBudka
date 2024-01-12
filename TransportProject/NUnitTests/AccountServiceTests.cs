using NUnit.Framework;
using TransportProject.BLL.Services;
using TransportProject.DAL.Models;
using System.Collections.Generic;

namespace NUnitTests
{
    public class AccountServiceTests
    {
        public AccountService accountService;
        [SetUp]
        public void Setup()
        {
            accountService = AccountService.GetInstance();
        }

        [Test]
        public void TestGetAccounts()
        {
            // Arrange

            // Act
            List<Account> accounts = accountService.GetAccounts();

            // Assert
            Assert.That(accounts, Is.Not.Empty);
        }             
        
        [Test]
        public void TestGetAccountByExistingNameInDatabase()
        {
            // Arrange
            string username = "Bozhidar";

            // Act
            List<Account> accounts = accountService.GetAccountByName(username);

            // Assert
            Assert.That(accounts, Is.Not.Empty);
        }        
                     
        
        [Test]
        public void TestGetAccountByNonExistingNameInDatabase()
        {
            // Arrange
            string username = "useruseuser";

            // Act
            List<Account> accounts = accountService.GetAccountByName(username);

            // Assert
            Assert.That(accounts, Is.Empty);
        }
        
        [Test]
        public void TestIsDeletedWithDeletedUser()
        {
            // Arrange
            string username = "Mario";
            bool expectedResult = true;

            // Act
            bool actualResult = accountService.IsDeleted(username);

            // Assert
            Assert.That(expectedResult, Is.EqualTo(actualResult));
        }  

        [Test]
        public void TestIsDeletedWithNonDeletedUser()
        {
            // Arrange
            string username = "Bozhidar";
            bool expectedResult = false;

            // Act
            bool actualResult = accountService.IsDeleted(username);

            // Assert
            Assert.That(expectedResult, Is.EqualTo(actualResult));
        }   

        [Test]
        public void TestVerifyPasswordWithCorrectPassword()
        {
            // Arrange
            string username = "Plamen";
            string password = "1234";
            bool expectedResult = true;

            // Act
            bool actualResult = accountService.VerifyPassword(username, password);

            // Assert
            Assert.That(expectedResult, Is.EqualTo(actualResult));
        }

        [Test]
        public void TestVerifyPasswordWithWrongPassword()
        {
            // Arrange
            string username = "Plamen";
            string password = "12345";
            bool expectedResult = false;

            // Act
            bool actualResult = accountService.VerifyPassword(username, password);

            // Assert
            Assert.That(expectedResult, Is.EqualTo(actualResult));
        }

        [Test]
        public void TestIsEmptyWithEmptyInputs()
        {
            // Arrange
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
            string username = "username";
            string password = "password";

            bool expectedResult = false;
            bool actualResult;

            // Act
            actualResult = accountService.IsEmpty(username, password);

            // Assert
            Assert.That(expectedResult, Is.EqualTo(actualResult));
        }        
        
        [Test]
        public void TestIsEmptyWithUsernameEmpty()
        {
            // Arrange
            string username = "";
            string password = "password";

            bool expectedResult = true;
            bool actualResult;

            // Act
            actualResult = accountService.IsEmpty(username, password);

            // Assert
            Assert.That(expectedResult, Is.EqualTo(actualResult));
        }        
        
        [Test]
        public void TestIsEmptyWithPasswordEmpty()
        {
            // Arrange
            string username = "username";
            string password = "";

            bool expectedResult = true;
            bool actualResult;

            // Act
            actualResult = accountService.IsEmpty(username, password);

            // Assert
            Assert.That(expectedResult, Is.EqualTo(actualResult));
        }

        [Test]
        public void TestCheckUnderThreeSymbolsWithUserAnd1234()
        {
            // Arrange
            string username = "user";
            string password = "1234";

            bool expectedResult = true;
            bool actualResult;

            // Act
            actualResult = accountService.CheckUnderThreeSymbols(username, password);

            // Assert
            Assert.That(expectedResult, Is.EqualTo(actualResult));
        }

        [Test]
        public void TestCheckUnderThreeSymbolsWithAsdAnd123()
        {
            // Arrange
            string username = "asd";
            string password = "123";

            bool expectedResult = false;
            bool actualResult;

            // Act
            actualResult = accountService.CheckUnderThreeSymbols(username, password);

            // Assert
            Assert.That(expectedResult, Is.EqualTo(actualResult));
        }        
        
        [Test]
        public void TestCheckUnderThreeSymbolsWithUserAnd123()
        {
            // Arrange
            string username = "user";
            string password = "123";

            bool expectedResult = false;
            bool actualResult;

            // Act
            actualResult = accountService.CheckUnderThreeSymbols(username, password);

            // Assert
            Assert.That(expectedResult, Is.EqualTo(actualResult));
        }    
        
        [Test]
        public void TestCheckUnderThreeSymbolsWithAsdAnd1234()
        {
            // Arrange
            string username = "asd";
            string password = "1234";

            bool expectedResult = false;
            bool actualResult;

            // Act
            actualResult = accountService.CheckUnderThreeSymbols(username, password);

            // Assert
            Assert.That(expectedResult, Is.EqualTo(actualResult));
        }
    }
}