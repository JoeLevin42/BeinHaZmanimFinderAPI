using Microsoft.AspNetCore.Mvc;
using BeinHaZmanimFinderAPI.Services;
using BeinHaZmanimFinderAPI.Models;


namespace BeinHaZmanimFinderAPI.Controllers;

[ApiController]
[Route("[controller]")]
public class ActivityPlacesController : ControllerBase
{
    private IActivitiesService _activitiesService;

    public ActivityPlacesController(IActivitiesService activitiesService)
    {
        _activitiesService = activitiesService;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<ActivityPlace>>> GetAllAsync()
    {
        var allAcc = await _activitiesService.GetAllAsync();

        return Ok(allAcc);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<ActivityPlace>> GetByIdAsync(int id)
    {
        var theAct = await _activitiesService.GetByIdAsync(id);

        if (theAct == null)
        {
            return NotFound();
        }
        return Ok(theAct);
    }

    [HttpPost]
    public async Task<ActionResult<ActivityPlace>> CreateAsync(ActivityPlace activity)
    {
        var createdAct = await _activitiesService.CreateAsync(activity);
        if (createdAct == null)
        {
            return BadRequest();
        }

        return CreatedAtAction("GetById", new { id = createdAct.Id }, createdAct);
    }


    [HttpPut]
    public async Task<IActionResult> UpdatedAsync(int id, ActivityPlace updatedActivity)
    {
        var isUpdated = await _activitiesService.UpdateAsync(id, updatedActivity);
        if (!isUpdated)
        {
            return NotFound();
        }
        return NoContent();
    }

    [HttpDelete]
    public async Task<IActionResult> DeleteAsync(int id)
    {
        var isDeleted = await _activitiesService.DeleteAsync(id);
        if (!isDeleted)
        {
            return NotFound();
        }
        return NoContent();
    }

    //LINQ

    [HttpGet("search")]
    public async Task<ActionResult<IEnumerable<ActivityPlace>>> SearchOptionalAsync([FromQuery] string? category,
                        [FromQuery] string? city, [FromQuery] decimal? maxPrice, [FromQuery] string? audience)
    {
        var result = await _activitiesService.SearchOptionalAsync(category, city, maxPrice, audience);

        return Ok(result);
    }


}




