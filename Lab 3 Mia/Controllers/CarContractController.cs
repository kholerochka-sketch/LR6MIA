using AutoMapper;
using Lab_3_Mia.Services;
using LR_3.DTOs;
using LR_3.Models;
using LR_3.Repositories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LR_3.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class CarContractController : ControllerBase
{
    private readonly ICarContractRepository _contractRepository;
    private readonly ICarRepository _carRepository;
    private readonly IClientRepository _clientRepository;
    private readonly ICarContractService _contractService;
    private readonly IMapper _mapper;

    public CarContractController(
        ICarContractRepository contractRepository,
        ICarRepository carRepository,
        IClientRepository clientRepository,
        ICarContractService contractService,
        IMapper mapper)
    {
        _contractRepository = contractRepository;
        _carRepository = carRepository;
        _clientRepository = clientRepository;
        _contractService = contractService;
        _mapper = mapper;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<CarContractResponseDto>>> GetAll()
    {
        var contracts = await _contractRepository.GetAllAsync();
        return Ok(_mapper.Map<IEnumerable<CarContractResponseDto>>(contracts));
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<CarContractResponseDto>> GetById(string id)
    {
        var contract = await _contractRepository.GetByIdAsync(id);
        if (contract == null)
            return NotFound($"Договір з ID={id} не знайдено.");

        return Ok(_mapper.Map<CarContractResponseDto>(contract));
    }

    [HttpPost]
    public async Task<ActionResult<CarContractResponseDto>> Create([FromBody] CreateCarContractDto newContractDto)
    {
        var client = await _clientRepository.GetByIdAsync(newContractDto.ClientId);
        if (client == null)
            return NotFound($"Клієнта з ID={newContractDto.ClientId} не знайдено.");

        var car = await _carRepository.GetByIdAsync(newContractDto.CarId);
        if (car == null)
            return NotFound($"Автомобіль з ID={newContractDto.CarId} не знайдено.");

        var newContract = _mapper.Map<CarContract>(newContractDto);
        newContract.StartDate = DateTime.UtcNow;

        var created = await _contractRepository.CreateAsync(newContract);
        var response = _mapper.Map<CarContractResponseDto>(created);

        return CreatedAtAction(nameof(GetById), new { id = response.Id }, response);
    }

    [HttpPut("{id}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Update(string id, [FromBody] CarContract updContract)
    {
        var client = await _clientRepository.GetByIdAsync(updContract.ClientId);
        if (client == null)
            return NotFound($"Клієнта з ID={updContract.ClientId} не знайдено.");

        var car = await _carRepository.GetByIdAsync(updContract.CarId);
        if (car == null)
            return NotFound($"Автомобіль з ID={updContract.CarId} не знайдено.");

        var success = await _contractRepository.ReplaceAsync(id, updContract);
        if (!success)
            return NotFound($"Договір з ID={id} не знайдено.");

        return NoContent();
    }

    [HttpPatch("{id}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Patch(string id, [FromBody] UpdateCarContractDto patchDto)
    {
        if (patchDto.Days.HasValue && (patchDto.Days.Value < 1 || patchDto.Days.Value > 365))
            return BadRequest("Термін оренди — від 1 до 365 діб.");

        var existing = await _contractRepository.GetByIdAsync(id);
        if (existing == null)
            return NotFound($"Договір з ID={id} не знайдено.");

        _mapper.Map(patchDto, existing);
        var success = await _contractRepository.ReplaceAsync(id, existing);
        if (!success)
            return NotFound($"Договір з ID={id} не знайдено.");

        return NoContent();
    }

    [HttpDelete("{id}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(string id)
    {
        var contract = await _contractRepository.GetByIdAsync(id);
        if (contract == null)
            return NotFound($"Договір з ID={id} не знайдено.");

        if (contract.Status == ContractStatus.Active)
            return Conflict("Активний договір видалити не можна. Спочатку поверніть автомобіль.");

        await _contractRepository.DeleteAsync(id);
        return NoContent();
    }

    [HttpPost("rent")]
    public async Task<ActionResult<CarContractResponseDto>> Rent([FromBody] RentRequestDto request)
    {
        try
        {
            var created = await _contractService.RentCarAsync(request);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(ex.Message);
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(ex.Message);
        }
    }

    [HttpPost("{id}/calculate")]
    public async Task<ActionResult<CarContractResponseDto>> Calculate(string id)
    {
        try
        {
            var updated = await _contractService.CalculateRentalCostAsync(id);
            return Ok(updated);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(ex.Message);
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(ex.Message);
        }
    }

    [HttpPost("{id}/return")]
    public async Task<ActionResult<CarContractResponseDto>> Return(string id, [FromBody] ReturnRequestDto request)
    {
        try
        {
            var closed = await _contractService.ReturnCarAsync(id, request);
            return Ok(closed);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(ex.Message);
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(ex.Message);
        }
    }
}