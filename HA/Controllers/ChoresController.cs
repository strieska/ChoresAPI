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

    /// <summary>
    /// Records a completed chore in the system.
    /// </summary>
    /// <param name="choreId"></param>
    /// <param name="userId"></param>
    /// <returns>An <see cref="IActionResult"/> indicating the result of the operation, including success or failure information.</returns>
    [HttpPost("{choreId:int}/{userId:int}")]
    public async Task<IActionResult> LogChore(int choreId, int userId)
    {
        var currentAssignee = await assignmentService.GetNextUserForChoreAsync(choreId);
        if (currentAssignee.Id != userId)
            return BadRequest("User is not currently assigned to this chore");
        
        var result = await assignmentService.LogChoreDoneAsync(choreId, userId);
        var newAssignee = await assignmentService.GetNextUserForChoreAsync(choreId);
        if (currentAssignee == newAssignee)
            return Conflict("Failed to assign new user");
        return Ok(newAssignee);
    }
}