namespace HA.Services;

using Domain;
using Infrastructure;
using Microsoft.EntityFrameworkCore;
using Models;

public class ChoreAssignmentService(HaDbContext db)
{
    public async Task<UserResult> GetNextUserForChoreAsync(int choreId)
    {
        var activeUsers = await db.Users
            .Where(u => u.IsActive)
            .Select(u => u.Id)
            .ToListAsync();

        if (activeUsers.Count == 0)
            throw new InvalidOperationException("No active users available");

        var lastLog = await GetLastLogForChoreAsync(choreId);

        var nextUserId = lastLog.UserId++ % activeUsers.Count;
        var nextUser = await db.Users.FindAsync(nextUserId);
        return nextUser is null ? throw new InvalidOperationException("Next user not found") : new UserResult { Id = nextUserId, Name = nextUser.Name };
    }

    public async Task<ChoreLog> LogChoreDoneAsync(
        int choreId,
        int userId,
        DateTimeOffset? doneAt = null,
        string? notes = null)
    {
        var choreExists = await db.Chores.AnyAsync(c => c.Id == choreId && c.IsActive);
        if (!choreExists)
            throw new InvalidOperationException("Chore does not exist or is inactive");

        var userExists = await db.Users.AnyAsync(u => u.Id == userId && u.IsActive);
        if (!userExists)
            throw new InvalidOperationException("User does not exist or is inactive");

        var log = new ChoreLog
        {
            ChoreId = choreId,
            UserId = userId,
            DoneAt = doneAt ?? DateTimeOffset.UtcNow,
            Notes = notes
        };

        db.ChoreLogs.Add(log);
        await db.SaveChangesAsync();

        return log;
    }
    
    private async Task<ChoreLog> GetLastLogForChoreAsync(int choreId)
    {
        return await db.ChoreLogs
            .Where(l => l.ChoreId == choreId)
            .OrderByDescending(l => l.DoneAt)
            .FirstOrDefaultAsync();
    }
}