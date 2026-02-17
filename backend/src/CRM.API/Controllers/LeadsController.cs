using CRM.Application.DTOs;
using CRM.Application.Interfaces;
using CRM.Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CRM.API.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class LeadsController : ControllerBase
{
    private readonly ILeadService _leadService;
    private readonly ILogger<LeadsController> _logger;

    public LeadsController(ILeadService leadService, ILogger<LeadsController> logger)
    {
        _leadService = leadService;
        _logger = logger;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<LeadListDto>>> GetAll([FromQuery] LeadStatus? status = null)
    {
        try
        {
            var leads = status.HasValue
                ? await _leadService.GetByStatusAsync(status.Value)
                : await _leadService.GetAllAsync();

            return Ok(leads);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting leads");
            return StatusCode(500, "Internal server error");
        }
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<LeadDto>> GetById(Guid id)
    {
        try
        {
            var lead = await _leadService.GetByIdAsync(id);
            return Ok(lead);
        }
        catch (KeyNotFoundException)
        {
            return NotFound($"Lead with ID {id} not found");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting lead {LeadId}", id);
            return StatusCode(500, "Internal server error");
        }
    }

    [HttpPost]
    public async Task<ActionResult<LeadDto>> Create([FromBody] CreateLeadRequest request)
    {
        try
        {
            var lead = await _leadService.CreateAsync(request);
            return CreatedAtAction(nameof(GetById), new { id = lead.Id }, lead);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating lead");
            return StatusCode(500, "Internal server error");
        }
    }

    [HttpPut("{id}")]
    public async Task<ActionResult<LeadDto>> Update(Guid id, [FromBody] UpdateLeadRequest request)
    {
        try
        {
            var lead = await _leadService.UpdateAsync(id, request);
            return Ok(lead);
        }
        catch (KeyNotFoundException)
        {
            return NotFound($"Lead with ID {id} not found");
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating lead {LeadId}", id);
            return StatusCode(500, "Internal server error");
        }
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult> Delete(Guid id)
    {
        try
        {
            await _leadService.DeleteAsync(id);
            return NoContent();
        }
        catch (KeyNotFoundException)
        {
            return NotFound($"Lead with ID {id} not found");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting lead {LeadId}", id);
            return StatusCode(500, "Internal server error");
        }
    }

    [HttpPost("{id}/convert")]
    public async Task<ActionResult<LeadDto>> ConvertToCustomer(Guid id)
    {
        try
        {
            var lead = await _leadService.ConvertToCustomerAsync(id);
            return Ok(lead);
        }
        catch (KeyNotFoundException)
        {
            return NotFound($"Lead with ID {id} not found");
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(ex.Message);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error converting lead {LeadId}", id);
            return StatusCode(500, "Internal server error");
        }
    }

    [HttpGet("user/{userId}")]
    public async Task<ActionResult<IEnumerable<LeadListDto>>> GetByUser(Guid userId)
    {
        try
        {
            var leads = await _leadService.GetByAssignedUserAsync(userId);
            return Ok(leads);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting leads for user {UserId}", userId);
            return StatusCode(500, "Internal server error");
        }
    }
}
