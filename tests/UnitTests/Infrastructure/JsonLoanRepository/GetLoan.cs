using Library.ApplicationCore.Entities;
using Library.Infrastructure.Data;
using Microsoft.Extensions.Configuration;
using NSubstitute;
using System.Text.Json;
using Xunit;

namespace UnitTests.Infrastructure.JsonLoanRepository
{
    public class GetLoan
    {
        private readonly JsonData _jsonData;
        private readonly IConfiguration _configuration;

        public GetLoan()
        {
            // Setup configuration
            _configuration = Substitute.For<IConfiguration>();
            var configSection = Substitute.For<IConfigurationSection>();
            configSection["Loans"].Returns("TestLoans.json");
            _configuration.GetSection("JsonPaths").Returns(configSection);

            _jsonData = new JsonData(_configuration);
            _jsonData.Loans = new List<Loan>
            {
                new Loan
                {
                    Id = 1,
                    BookItemId = 1,
                    PatronId = 1,
                    LoanDate = new DateTime(2025, 10, 1),
                    DueDate = new DateTime(2025, 10, 15),
                    ReturnDate = null
                },
                new Loan
                {
                    Id = 2,
                    BookItemId = 2,
                    PatronId = 2,
                    LoanDate = new DateTime(2025, 9, 15),
                    DueDate = new DateTime(2025, 9, 29),
                    ReturnDate = new DateTime(2025, 9, 28)
                }
            };
        }

        [Fact]
        public async Task GetLoan_ExistingLoan_ReturnsLoan()
        {
            // Arrange
            var repository = new Library.Infrastructure.Data.JsonLoanRepository(_jsonData);

            // Act
            var result = await repository.GetLoan(1);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(1, result.Id);
            Assert.Equal(1, result.BookItemId);
            Assert.Equal(1, result.PatronId);
            Assert.Equal(new DateTime(2025, 10, 1), result.LoanDate);
            Assert.Equal(new DateTime(2025, 10, 15), result.DueDate);
            Assert.Null(result.ReturnDate);
        }

        [Fact]
        public async Task GetLoan_NonExistingLoan_ReturnsNull()
        {
            // Arrange
            var repository = new Library.Infrastructure.Data.JsonLoanRepository(_jsonData);

            // Act
            var result = await repository.GetLoan(999);

            // Assert
            Assert.Null(result);
        }

        [Fact]
        public async Task GetLoan_ReturnedLoan_HasReturnDate()
        {
            // Arrange
            var repository = new Library.Infrastructure.Data.JsonLoanRepository(_jsonData);

            // Act
            var result = await repository.GetLoan(2);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(2, result.Id);
            Assert.NotNull(result.ReturnDate);
            Assert.Equal(new DateTime(2025, 9, 28), result.ReturnDate);
        }
    }
}