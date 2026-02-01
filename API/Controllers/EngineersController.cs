using API.DTOs;
using API.Helpers;
using API.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers;

public class EngineersController : BaseApiController
{
    private readonly IEngineerService _engineerService;

    public EngineersController(IEngineerService engineerService)
    {
        _engineerService = engineerService;
    }

    [HttpPost]
    public async Task<ActionResult<EngineerDto>> CreateEngineer(CreateEngineerDto createDto)
    {
        var (success, engineer, errorMessage) = await _engineerService.CreateEngineerAsync(createDto);

        if (!success)
        {
            return BadRequest(errorMessage);
        }

        return CreatedAtAction(nameof(GetEngineer), new { id = engineer!.Id }, engineer);
    }

    [HttpGet]
    public async Task<ActionResult<PaginatedResult<EngineerDto>>> GetEngineers([FromQuery] PagingParams pagingParams)
    {
        var result = await _engineerService.GetEngineersAsync(pagingParams);
        return Ok(result);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<EngineerDto>> GetEngineer(int id)
    {
        var engineer = await _engineerService.GetEngineerByIdAsync(id);

        if (engineer == null)
        {
            return NotFound();
        }

        return Ok(engineer);
    }

    [HttpPut("{id}")]
    public async Task<ActionResult<EngineerDto>> UpdateEngineer(int id, CreateEngineerDto updateDto)
    {
        var (success, engineer, errorMessage) = await _engineerService.UpdateEngineerAsync(id, updateDto);

        if (!success)
        {
            return errorMessage == "Engineer not found" ? NotFound() : BadRequest(errorMessage);
        }

        return Ok(engineer);
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult> DeleteEngineer(int id)
    {
        var success = await _engineerService.DeleteEngineerAsync(id);

        if (!success)
        {
            return NotFound();
        }

        return NoContent();
    }
}
