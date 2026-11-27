using AutoMapper;
using LR_3.DTOs;
using LR_3.Models;
using LR_3.Repositories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LR_3.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class CarController : ControllerBase
{
    private readonly ICarRepository _carRepository;
    private readonly ICarContractRepository _contractRepository;
    private readonly IMapper _mapper;

    public CarController(
        ICarRepository carRepository,
        ICarContractRepository contractRepository,
        IMapper mapper)
    {
        _carRepository = carRepository;
        _contractRepository = contractRepository;
        _mapper = mapper;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<CarResponseDto>>> GetAll()
    {
        var cars = await _carRepository.GetAllAsync();
        return Ok(_mapper.Map<IEnumerable<CarResponseDto>>(cars));
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<CarResponseDto>> GetById(string id)
    {
        var car = await _carRepository.GetByIdAsync(id);
        if (car == null)
            return NotFound($"Автомобіль з ID={id} не знайдено.");

        return Ok(_mapper.Map<CarResponseDto>(car));
    }

    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<CarResponseDto>> Create([FromBody] CreateCarDto newCarDto)
    {
        var allCars = await _carRepository.GetAllAsync();
        if (allCars.Any(c => c.LicensePlate == newCarDto.LicensePlate))
            return Conflict($"Автомобіль з номером {newCarDto.LicensePlate} уже існує.");

        var newCar = _mapper.Map<Car>(newCarDto);
        var createdCar = await _carRepository.CreateAsync(newCar);
        var response = _mapper.Map<CarResponseDto>(createdCar);

        return CreatedAtAction(nameof(GetById), new { id = response.Id }, response);
    }

    [HttpPut("{id}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Update(string id, [FromBody] CreateCarDto updCarDto)
    {
        var existing = await _carRepository.GetByIdAsync(id);
        if (existing == null)
            return NotFound($"Автомобіль з ID={id} не знайдено.");

        var updCar = _mapper.Map<Car>(updCarDto);
        var success = await _carRepository.ReplaceAsync(id, updCar);
        if (!success)
            return NotFound($"Автомобіль з ID={id} не знайдено.");

        return NoContent();
    }

    [HttpPatch("{id}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Patch(string id, [FromBody] UpdateCarDto patchDto)
    {
        var existing = await _carRepository.GetByIdAsync(id);
        if (existing == null)
            return NotFound($"Автомобіль з ID={id} не знайдено.");

        _mapper.Map(patchDto, existing);
        var success = await _carRepository.ReplaceAsync(id, existing);
        if (!success)
            return NotFound($"Автомобіль з ID={id} не знайдено.");

        return NoContent();
    }

    [HttpDelete("{id}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(string id)
    {
        var car = await _carRepository.GetByIdAsync(id);
        if (car == null)
            return NotFound($"Автомобіль з ID={id} не знайдено.");

        var activeContracts = await _contractRepository.GetActiveContractsAsync();
        if (activeContracts.Any(c => c.CarId == id && c.Status == ContractStatus.Active))
            return Conflict("Неможливо видалити автомобіль з активним договором оренди.");

        var success = await _carRepository.DeleteAsync(id);
        if (!success)
            return NotFound($"Автомобіль з ID={id} не знайдено.");

        return NoContent();
    }
}