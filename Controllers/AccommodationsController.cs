using Microsoft.AspNetCore.Mvc;
using BeinHaZmanimFinderAPI.Services;
using BeinHaZmanimFinderAPI.Models;


namespace BeinHaZmanimFinderAPI.Controllers;

[ApiController]
[Route("[controller]")]
public class AccommodationsController : ControllerBase
{
    private IAccommodationsService _accommodationsService;

    public AccommodationsController(IAccommodationsService accommodationsService)
    {
        _accommodationsService = accommodationsService;
    }


    [HttpGet]
    public async Task<ActionResult<IEnumerable<Accommodation>>> GetAllAsync()
    {
        var allAcc = await _accommodationsService.GetAllAsync();

        return Ok(allAcc);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<Accommodation>> GetByIdAsync(int id)
    {
        var theAcc = await _accommodationsService.GetByIdAsync(id);

        if (theAcc == null)
        {
            return NotFound();
        }
        return Ok(theAcc);
    }

    [HttpPost]
    public async Task<ActionResult<Accommodation>> CreateAsync(Accommodation accommodation)
    {
        var createdAcc = await _accommodationsService.CreateAsync(accommodation);
        if (createdAcc == null)
        {
            return BadRequest();
        }

        return CreatedAtAction("GetById", new { id = createdAcc.Id }, createdAcc);
    }

    [HttpPut]
    public async Task<IActionResult> UpdatedAsync(int id , Accommodation updatedAcc)
    {
        var isUpdated = await _accommodationsService.UpdateAsync(id, updatedAcc);
        if (!isUpdated)
        {
            return NotFound();
        }
        return NoContent();
    }

    [HttpDelete]
    public async Task<IActionResult> DeleteAsync(int id)
    {
        var isDeleted = await _accommodationsService.DeleteAsync(id);
        if (!isDeleted)
        {
            return NotFound();
        }
        return NoContent();
    }

    //LINQ

    [HttpGet("search")]
    public async Task<ActionResult<IEnumerable<Accommodation>>> SearchOptionalAsync([FromQuery] string? city,
                                                      [FromQuery] decimal? maxPrice, [FromQuery] bool? accessible)
    {
        var result = await _accommodationsService.SearchOptionalAsync(city, maxPrice, accessible);

        return Ok(result);

    }

    [HttpGet("types")]
    public async Task<ActionResult<IEnumerable<Accommodation>>> GetAllAccTypesAsync()
    {
        var allTypes = await _accommodationsService.GetAllAccTypesAsync();
        return Ok(allTypes);
    }

}