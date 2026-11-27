using AutoMapper;
using LR_3.DTOs;
using LR_3.Models;
using LR_3.Repositories;

namespace Lab_3_Mia.Services;

public class CarContractService : ICarContractService
{
    private readonly ICarContractRepository _contractRepository;
    private readonly ICarRepository _carRepository;
    private readonly IClientRepository _clientRepository;
    private readonly IMapper _mapper;

    public CarContractService(
        ICarContractRepository contractRepository,
        ICarRepository carRepository,
        IClientRepository clientRepository,
        IMapper mapper)
    {
        _contractRepository = contractRepository;
        _carRepository = carRepository;
        _clientRepository = clientRepository;
        _mapper = mapper;
    }

    // Бізнес-задача 1: Перевірка водійського цензу та укладання договору
    public async Task<CarContractResponseDto> RentCarAsync(RentRequestDto request)
    {
        if (request.Days < 1)
            throw new ArgumentException("Мінімальний термін оренди — 1 доба.");

        var client = await _clientRepository.GetByIdAsync(request.ClientId)
            ?? throw new KeyNotFoundException($"Клієнта з ID={request.ClientId} не знайдено.");

        var car = await _carRepository.GetByIdAsync(request.CarId)
            ?? throw new KeyNotFoundException($"Автомобіль з ID={request.CarId} не знайдено.");

        if (!car.IsAvailable)
            throw new InvalidOperationException("Автомобіль уже орендований або недоступний до видачі.");

        int minAge = car.Class switch
        {
            CarClass.Economy => 20,
            CarClass.Premium => 25,
            _ => 23 // Business або SUV
        };

        int minExperience = car.Class switch
        {
            CarClass.Economy => 1,
            CarClass.Premium => 5,
            _ => 3 // Business або SUV
        };

        if (client.Age < minAge)
            throw new InvalidOperationException($"Для класу {car.Class} мінімальний вік водія — {minAge} років.");

        if (client.DrivingExperienceYears < minExperience)
            throw new InvalidOperationException($"Для класу {car.Class} мінімальний стаж водія — {minExperience} років.");

        decimal deposit = car.Class == CarClass.Economy ? 10000m : 25000m;

        if (client.Balance < deposit)
            throw new InvalidOperationException($"Недостатньо коштів на балансі для застави (потрібно {deposit} грн).");

        client.Balance -= deposit;
        client.BlockedDeposit += deposit;
        await _clientRepository.ReplaceAsync(client.Id, client);

        car.IsAvailable = false;
        await _carRepository.ReplaceAsync(car.Id, car);

        // Замінюємо ручне копіювання полів запиту на AutoMapper
        var contract = _mapper.Map<CarContract>(request);
        contract.ClientId = client.Id;
        contract.CarId = car.Id;
        contract.Status = ContractStatus.Active;
        contract.StartDate = DateTime.UtcNow;
        contract.DepositAmount = deposit;
        contract.StartMileage = car.Mileage;

        CalculatePrice(contract, car);

        var created = await _contractRepository.CreateAsync(contract);
        return _mapper.Map<CarContractResponseDto>(created);
    }

    // Бізнес-задача 2: Розрахунок вартості оренди та страхового пакету
    public async Task<CarContractResponseDto> CalculateRentalCostAsync(string contractId)
    {
        var contract = await _contractRepository.GetByIdAsync(contractId)
            ?? throw new KeyNotFoundException($"Договір з ID={contractId} не знайдено.");

        if (contract.Status != ContractStatus.Active)
            throw new InvalidOperationException("Розрахунок вартості можливий лише для активного договору.");

        var car = await _carRepository.GetByIdAsync(contract.CarId)
            ?? throw new KeyNotFoundException($"Автомобіль з ID={contract.CarId} не знайдено.");

        CalculatePrice(contract, car);
        await _contractRepository.ReplaceAsync(contract.Id, contract);

        return _mapper.Map<CarContractResponseDto>(contract);
    }

    // Бізнес-задача 3: Повернення автомобіля та врегулювання застави
    public async Task<CarContractResponseDto> ReturnCarAsync(string contractId, ReturnRequestDto request)
    {
        var contract = await _contractRepository.GetByIdAsync(contractId)
            ?? throw new KeyNotFoundException($"Договір з ID={contractId} не знайдено.");

        if (contract.Status != ContractStatus.Active)
            throw new InvalidOperationException("Повернення можливе лише для договору у статусі Active.");

        var car = await _carRepository.GetByIdAsync(contract.CarId)
            ?? throw new KeyNotFoundException($"Автомобіль з ID={contract.CarId} не знайдено.");

        var client = await _clientRepository.GetByIdAsync(contract.ClientId)
            ?? throw new KeyNotFoundException($"Клієнта з ID={contract.ClientId} не знайдено.");

        if (request.EndMileage < contract.StartMileage)
            throw new ArgumentException($"Кінцевий пробіг не може бути меншим за початковий ({contract.StartMileage} км).");

        if (request.DamageAmount < 0)
            throw new ArgumentException("Сума збитку не може бути від'ємною.");

        int drivenKm = request.EndMileage - contract.StartMileage;
        int allowedKm = contract.Days * 350;
        int extraKm = drivenKm > allowedKm ? drivenKm - allowedKm : 0;
        decimal mileageFee = extraKm * 6m;

        decimal deposit = contract.DepositAmount;
        decimal refund = request.DamageAmount >= deposit ? 0 : deposit - request.DamageAmount;
        decimal damageOverDeposit = request.DamageAmount > deposit ? request.DamageAmount - deposit : 0;

        client.BlockedDeposit -= deposit;
        client.Balance += refund;
        client.Balance -= mileageFee + damageOverDeposit;

        // Переносимо поля повернення з ReturnRequestDto у договір через AutoMapper
        _mapper.Map(request, contract);
        contract.ExtraMileageFee = mileageFee;
        contract.DepositRefunded = refund;
        contract.Status = ContractStatus.Closed;

        car.Mileage = request.EndMileage;
        car.IsAvailable = true;

        await _clientRepository.ReplaceAsync(client.Id, client);
        await _carRepository.ReplaceAsync(car.Id, car);
        await _contractRepository.ReplaceAsync(contract.Id, contract);

        return _mapper.Map<CarContractResponseDto>(contract);
    }

    private static void CalculatePrice(CarContract contract, Car car)
    {
        contract.BasePrice = contract.Days * car.DailyRate;

        contract.DiscountPercent = contract.Days switch
        {
            >= 30 => 20,
            >= 7 => 10,
            _ => 0
        };

        decimal priceWithDiscount = contract.BasePrice - (contract.BasePrice * contract.DiscountPercent / 100m);
        contract.InsuranceCost = contract.Insurance == InsuranceType.FullCoverage ? 400m * contract.Days : 0m;
        contract.TotalPrice = priceWithDiscount + contract.InsuranceCost;
    }

    // Бізнес-задача 4: Агрегація активних договорів за допомогою LINQ 
    public async Task<(decimal TotalRevenue, decimal AveragePrice, int ActiveCount)> GetActiveContractsSummaryAsync()
    {
        var activeContracts = await _contractRepository.GetActiveContractsAsync();

        if (activeContracts == null || activeContracts.Count == 0)
            return (0m, 0m, 0);

        decimal totalRevenue = activeContracts.Sum(c => c.TotalPrice);
        decimal averagePrice = activeContracts.Average(c => c.TotalPrice);
        int activeCount = activeContracts.Count;

        return (totalRevenue, averagePrice, activeCount);
    }

    // Бізнес-задача 5: Пошук найдорожчого доступного автомобіля за допомогою LINQ 
    public async Task<Car?> GetMostExpensiveAvailableCarAsync()
    {
        var availableCars = await _carRepository.GetAvailableCarsAsync();

        if (availableCars == null || availableCars.Count == 0)
            return null;

        return availableCars.OrderByDescending(c => c.DailyRate).FirstOrDefault();
    }
}


