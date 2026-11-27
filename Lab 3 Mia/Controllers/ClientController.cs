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
public class ClientController : ControllerBase
{
    private readonly IClientRepository _clientRepository;
    private readonly ICarContractRepository _contractRepository;
    private readonly IMapper _mapper;

    public ClientController(
        IClientRepository clientRepository,
        ICarContractRepository contractRepository,
        IMapper mapper)
    {
        _clientRepository = clientRepository;
        _contractRepository = contractRepository;
        _mapper = mapper;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<ClientResponseDto>>> GetAll()
    {
        var clients = await _clientRepository.GetAllAsync();
        return Ok(_mapper.Map<IEnumerable<ClientResponseDto>>(clients));
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<ClientResponseDto>> GetById(string id)
    {
        var client = await _clientRepository.GetByIdAsync(id);
        if (client == null)
            return NotFound($"Клієнта з ID={id} не знайдено.");

        return Ok(_mapper.Map<ClientResponseDto>(client));
    }

    [HttpPost]
    public async Task<ActionResult<ClientResponseDto>> Create([FromBody] CreateClientDto newClientDto)
    {
        var newClient = _mapper.Map<Client>(newClientDto);
        newClient.BlockedDeposit = 0;

        var createdClient = await _clientRepository.CreateAsync(newClient);
        var response = _mapper.Map<ClientResponseDto>(createdClient);

        return CreatedAtAction(nameof(GetById), new { id = response.Id }, response);
    }

    [HttpPut("{id}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Update(string id, [FromBody] CreateClientDto updClientDto)
    {
        var existing = await _clientRepository.GetByIdAsync(id);
        if (existing == null)
            return NotFound($"Клієнта з ID={id} не знайдено.");

        var updClient = _mapper.Map<Client>(updClientDto);
        updClient.BlockedDeposit = existing.BlockedDeposit;

        var success = await _clientRepository.ReplaceAsync(id, updClient);
        if (!success)
            return NotFound($"Клієнта з ID={id} не знайдено.");

        return NoContent();
    }

    [HttpPatch("{id}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Patch(string id, [FromBody] UpdateClientDto patchDto)
    {
        var existing = await _clientRepository.GetByIdAsync(id);
        if (existing == null)
            return NotFound($"Клієнта з ID={id} не знайдено.");

        _mapper.Map(patchDto, existing);
        var success = await _clientRepository.ReplaceAsync(id, existing);
        if (!success)
            return NotFound($"Клієнта з ID={id} не знайдено.");

        return NoContent();
    }

    [HttpDelete("{id}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(string id)
    {
        var client = await _clientRepository.GetByIdAsync(id);
        if (client == null)
            return NotFound($"Клієнта з ID={id} не знайдено.");

        var activeContracts = await _contractRepository.GetActiveContractsAsync();
        if (activeContracts.Any(c => c.ClientId == id && c.Status == ContractStatus.Active))
            return Conflict("Неможливо видалити клієнта з активним договором оренди.");

        var success = await _clientRepository.DeleteAsync(id);
        if (!success)
            return NotFound($"Клієнта з ID={id} не знайдено.");

        return NoContent();
    }
}