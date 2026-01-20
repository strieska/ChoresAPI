namespace HA.Controllers;

using Microsoft.AspNetCore.Mvc;
using Models;
using Services;

[ApiController]
[Route("api/chores")]
public class ChoresController(ChoreAssignmentService assignmentService) : ControllerBase
{
    [HttpGet("{choreId:int}/next-user")]
    public async Task<IActionResult> GetNextUser(int choreId)
    {
        var user = await assignmentService.GetNextUserForChoreAsync(choreId);

        if (user is null)
            return NotFound("No active users available");

        return Ok(user.Name);
    }

    [HttpPost("{choreId:int}/{userId:int}")]
    public async Task<IActionResult> LogChore([FromBody] LogChoreRequest request)
    {
        var result = await assignmentService.LogChoreDoneAsync(request);
        return Ok();
    }
}