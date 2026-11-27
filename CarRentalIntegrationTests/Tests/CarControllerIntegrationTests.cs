using System.Collections.Generic;
using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading.Tasks;
using LR_3.DTOs;
using LR_3.Models;
using Microsoft.Extensions.DependencyInjection;
using MongoDB.Driver;
using Xunit;

namespace CarRentalIntegrationTests;

public class CarControllerIntegrationTests : BaseIntegrationTest
{
    private readonly JsonSerializerOptions _jsonOptions = new()
    {
        PropertyNameCaseInsensitive = true,
        Converters = { new JsonStringEnumConverter() }
    };

    public CarControllerIntegrationTests(CustomWebApplicationFactory factory) : base(factory) { }

    // 1. GET: api/Car
    [Fact]
    public async Task GetAllCars_ReturnsSeededCars_WithStatusCode200()
    {
        var response = await Client.GetAsync("/api/Car");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var cars = await response.Content.ReadFromJsonAsync<List<CarResponseDto>>(_jsonOptions);
        Assert.NotNull(cars);
        Assert.Equal(2, cars.Count);
        Assert.Contains(cars, c => c.LicensePlate == "BX1111AA");
    }

    // 2. GET: api/Car/{id}
    [Fact]
    public async Task GetCarById_ExistingId_ReturnsCorrectCar()
    {
        var response = await Client.GetAsync("/api/Car/6748a68293acd000228f0001");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var car = await response.Content.ReadFromJsonAsync<CarResponseDto>(_jsonOptions);
        Assert.NotNull(car);
        Assert.Equal("Toyota", car.Brand);
    }

    [Fact]
    public async Task GetCarById_NonExistingId_ReturnsNotFound404()
    {
        var response = await Client.GetAsync("/api/Car/6748a68293acd000228f9999");
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    // 3. POST: api/Car
    [Fact]
    public async Task CreateCar_ValidData_ReturnsCreated201_AndSavesToDatabase()
    {
        var newCar = new CreateCarDto
        {
            Brand = "Audi",
            Model = "A6",
            LicensePlate = "BX3333CC",
            Class = CarClass.Business,
            DailyRate = 1800m,
            Mileage = 10000,
            IsAvailable = true
        };

        var response = await Client.PostAsJsonAsync("/api/Car", newCar, _jsonOptions);

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var createdDto = await response.Content.ReadFromJsonAsync<CarResponseDto>(_jsonOptions);
        Assert.NotNull(createdDto);
        Assert.Equal("BX3333CC", createdDto.LicensePlate);

        // Перевірка в MongoDB
        using var scope = Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<IMongoDatabase>();
        var dbCar = await db.GetCollection<CarDocument>("cars")
                            .Find(c => c.LicensePlate == "BX3333CC")
                            .FirstOrDefaultAsync();

        Assert.NotNull(dbCar);
        Assert.Equal("Audi", dbCar.Brand);
    }

    [Fact]
    public async Task CreateCar_DuplicateLicensePlate_ReturnsConflict409()
    {
        var duplicateCar = new CreateCarDto
        {
            Brand = "Toyota",
            Model = "Corolla",
            LicensePlate = "BX1111AA",
            Class = CarClass.Economy,
            DailyRate = 800m,
            Mileage = 50000
        };

        var response = await Client.PostAsJsonAsync("/api/Car", duplicateCar, _jsonOptions);
        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
    }

    // 4. PUT: api/Car/{id}
    [Fact]
    public async Task UpdateCar_ExistingId_ReturnsNoContent204_AndUpdatesDatabase()
    {
        var updateDto = new CreateCarDto
        {
            Brand = "Toyota",
            Model = "Camry Restyle",
            LicensePlate = "BX1111AA",
            Class = CarClass.Business,
            DailyRate = 1400m,
            Mileage = 50000,
            IsAvailable = false
        };

        var response = await Client.PutAsJsonAsync("/api/Car/6748a68293acd000228f0001", updateDto, _jsonOptions);

        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);

        using var scope = Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<IMongoDatabase>();
        var dbCar = await db.GetCollection<CarDocument>("cars")
                            .Find(c => c.Id == "6748a68293acd000228f0001")
                            .FirstOrDefaultAsync();

        Assert.NotNull(dbCar);
        Assert.Equal("Camry Restyle", dbCar.Model);
    }

    // 5. DELETE: api/Car/{id}
    [Fact]
    public async Task DeleteCar_ExistingId_ReturnsNoContent204_AndRemovesFromDatabase()
    {
        var response = await Client.DeleteAsync("/api/Car/6748a68293acd000228f0001");

        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);

        using var scope = Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<IMongoDatabase>();
        var dbCar = await db.GetCollection<CarDocument>("cars")
                            .Find(c => c.Id == "6748a68293acd000228f0001")
                            .FirstOrDefaultAsync();

        Assert.Null(dbCar);
    }
}