using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using AutoMapper;
using Lab_3_Mia.Services;
using LR_3.DTOs;
using LR_3.Models;
using LR_3.Repositories;
using Moq;
using Xunit;

namespace CarRentalTests.Tests
{
    public class CarContractServiceTests
    {
        private readonly Mock<ICarContractRepository> _mockContractRepo;
        private readonly Mock<ICarRepository> _mockCarRepo;
        private readonly Mock<IClientRepository> _mockClientRepo;
        private readonly Mock<IMapper> _mockMapper;
        private readonly CarContractService _service;

        public CarContractServiceTests()
        {
            _mockContractRepo = new Mock<ICarContractRepository>();
            _mockCarRepo = new Mock<ICarRepository>();
            _mockClientRepo = new Mock<IClientRepository>();
            _mockMapper = new Mock<IMapper>();

            _service = new CarContractService(
                _mockContractRepo.Object,
                _mockCarRepo.Object,
                _mockClientRepo.Object,
                _mockMapper.Object
            );
        }

        // --- 1. Успішне укладання договору та валідація віку/стажу ---
        [Fact]
        public async Task RentCarAsync_ValidRequest_CalculatesDepositAndCreatesContract()
        {
            // Arrange (Підготовка)
            var request = new RentRequestDto { ClientId = "client-1", CarId = "car-1", Days = 5 };
            var client = new Client { Id = "client-1", Age = 26, DrivingExperienceYears = 6, Balance = 50000m };
            var car = new Car { Id = "car-1", Brand = "BMW", Model = "X5", Class = CarClass.Premium, DailyRate = 2000m, IsAvailable = true };
            var mappedContract = new CarContract();
            var createdContract = new CarContract { Id = "contract-100", TotalPrice = 10000m };
            var expectedResponse = new CarContractResponseDto { Id = "contract-100", TotalPrice = 10000m };

            _mockClientRepo.Setup(r => r.GetByIdAsync("client-1")).ReturnsAsync(client);
            _mockCarRepo.Setup(r => r.GetByIdAsync("car-1")).ReturnsAsync(car);
            _mockMapper.Setup(m => m.Map<CarContract>(request)).Returns(mappedContract);
            _mockContractRepo.Setup(r => r.CreateAsync(It.IsAny<CarContract>())).ReturnsAsync(createdContract);
            _mockMapper.Setup(m => m.Map<CarContractResponseDto>(createdContract)).Returns(expectedResponse);

            // Act (Дія)
            var result = await _service.RentCarAsync(request);

            // Assert (Перевірка результатів та бізнес-правил)
            Assert.NotNull(result);
            // Assert.Equal("contract-100", result.Id);
            Assert.Equal("FAIL_TEST_ID", result.Id);
            Assert.Equal(25000m, client.BlockedDeposit); // 25000 застава для Premium
            Assert.Equal(25000m, client.Balance);        // 50000 - 25000
            Assert.False(car.IsAvailable);

            // Verification (Верифікація викликів Moq)
            _mockClientRepo.Verify(r => r.ReplaceAsync(client.Id, client), Times.Once);
            _mockCarRepo.Verify(r => r.ReplaceAsync(car.Id, car), Times.Once);
            _mockContractRepo.Verify(r => r.CreateAsync(It.IsAny<CarContract>()), Times.Once);
        }

        // --- 2. Перевірка винятку: Недостатній вік водія для Premium класу ---
        [Fact]
        public async Task RentCarAsync_ClientUnderAge_ThrowsInvalidOperationException()
        {
            // Arrange
            var request = new RentRequestDto { ClientId = "young-client", CarId = "premium-car", Days = 3 };
            var youngClient = new Client { Id = "young-client", Age = 21, DrivingExperienceYears = 3, Balance = 100000m };
            var premiumCar = new Car { Id = "premium-car", Class = CarClass.Premium, IsAvailable = true };

            _mockClientRepo.Setup(r => r.GetByIdAsync("young-client")).ReturnsAsync(youngClient);
            _mockCarRepo.Setup(r => r.GetByIdAsync("premium-car")).ReturnsAsync(premiumCar);

            // Act & Assert (Перевірка генерації винятку)
            var exception = await Assert.ThrowsAsync<InvalidOperationException>(() => _service.RentCarAsync(request));
            Assert.Contains("мінімальний вік водія — 25", exception.Message);

            // Верифікація: договір НЕ створюється при помилці
            _mockContractRepo.Verify(r => r.CreateAsync(It.IsAny<CarContract>()), Times.Never);
        }

        // --- 3. Перевірка винятку: Загальний пробіг менший за початковий ---
        [Fact]
        public async Task ReturnCarAsync_EndMileageLessThanStart_ThrowsArgumentException()
        {
            // Arrange
            var request = new ReturnRequestDto { EndMileage = 5000, DamageAmount = 0 };
            var contract = new CarContract { Id = "contract-1", Status = ContractStatus.Active, StartMileage = 10000, CarId = "car-1", ClientId = "client-1" };
            var car = new Car { Id = "car-1" };
            var client = new Client { Id = "client-1" };

            _mockContractRepo.Setup(r => r.GetByIdAsync("contract-1")).ReturnsAsync(contract);
            _mockCarRepo.Setup(r => r.GetByIdAsync("car-1")).ReturnsAsync(car);
            _mockClientRepo.Setup(r => r.GetByIdAsync("client-1")).ReturnsAsync(client);

            // Act & Assert
            await Assert.ThrowsAsync<ArgumentException>(() => _service.ReturnCarAsync("contract-1", request));

            // Верифікація: договір НЕ оновлюється в базі
            _mockContractRepo.Verify(r => r.ReplaceAsync(It.IsAny<string>(), It.IsAny<CarContract>()), Times.Never);
        }

        // --- 4. LINQ-обчислення: Статистика активних договорів ---
        [Fact]
        public async Task GetActiveContractsSummaryAsync_ValidContracts_ReturnsCorrectLINQCalculations()
        {
            // Arrange
            var activeContracts = new List<CarContract>
            {
                new CarContract { TotalPrice = 10000m },
                new CarContract { TotalPrice = 20000m },
                new CarContract { TotalPrice = 30000m }
            };

            _mockContractRepo.Setup(r => r.GetActiveContractsAsync()).ReturnsAsync(activeContracts);

            // Act
            var summary = await _service.GetActiveContractsSummaryAsync();

            // Assert (Перевірка LINQ-обчислень Sum, Average, Count)
            Assert.Equal(60000m, summary.TotalRevenue);
            Assert.Equal(20000m, summary.AveragePrice);
            Assert.Equal(3, summary.ActiveCount);

            _mockContractRepo.Verify(r => r.GetActiveContractsAsync(), Times.Once);
        }

        // --- 5. Порожня колекція: Обробка відсутності активних договорів ---
        [Fact]
        public async Task GetActiveContractsSummaryAsync_EmptyList_ReturnsZeros()
        {
            // Arrange
            _mockContractRepo.Setup(r => r.GetActiveContractsAsync()).ReturnsAsync(new List<CarContract>());

            // Act
            var summary = await _service.GetActiveContractsSummaryAsync();

            // Assert
            Assert.Equal(0m, summary.TotalRevenue);
            Assert.Equal(0m, summary.AveragePrice);
            Assert.Equal(0, summary.ActiveCount);
        }

        // --- 6. LINQ-пошук: Найдорожчий доступний автомобіль ---
        [Fact]
        public async Task GetMostExpensiveAvailableCarAsync_ReturnsCarWithMaxDailyRate()
        {
            // Arrange
            var cars = new List<Car>
            {
                new Car { Model = "Renault Logan", DailyRate = 800m },
                new Car { Model = "BMW X5", DailyRate = 3500m },
                new Car { Model = "Toyota Camry", DailyRate = 1800m }
            };

            _mockCarRepo.Setup(r => r.GetAvailableCarsAsync()).ReturnsAsync(cars);

            // Act
            var mostExpensive = await _service.GetMostExpensiveAvailableCarAsync();

            // Assert
            Assert.NotNull(mostExpensive);
            Assert.Equal("BMW X5", mostExpensive.Model);
            Assert.Equal(3500m, mostExpensive.DailyRate);

            _mockCarRepo.Verify(r => r.GetAvailableCarsAsync(), Times.Once);
        }
    }
}