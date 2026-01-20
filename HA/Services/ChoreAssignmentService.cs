namespace HA.Services;

using Domain;
using Infrastructure;
using Microsoft.EntityFrameworkCore;
using Models;

public class ChoreAssignmentService(HaDbContext db)
{
    public async Task<User?> GetNextUserForChoreAsync(int choreId)
    {
        var activeUsers = await db.Users
            .Where(u => u.IsActive)
            .Select(u => u.Id)
            .ToListAsync();

        if (activeUsers.Count == 0)
            return null;

        var lastLog = await db.ChoreLogs
            .Where(l => l.ChoreId == choreId)
            .OrderByDescending(l => l.DoneAt)
            .FirstAsync();

        var nextUser = lastLog.UserId++ % activeUsers.Count;

        return await db.Users.FindAsync(nextUser);
    }

    public async Task<ChoreLog> LogChoreDoneAsync(
        LogChoreRequest request,
        DateTimeOffset? doneAt = null,
        string? notes = null)
    {
        var choreExists = await db.Chores.AnyAsync(c => c.Id == request.ChoreId && c.IsActive);
        if (!choreExists)
            throw new InvalidOperationException("Chore does not exist or is inactive");

        var userExists = await db.Users.AnyAsync(u => u.Id == request.UserId && u.IsActive);
        if (!userExists)
            throw new InvalidOperationException("User does not exist or is inactive");

        var log = new ChoreLog
        {
            ChoreId = request.ChoreId,
            UserId = request.UserId,
            DoneAt = doneAt ?? DateTimeOffset.UtcNow,
            Notes = notes
        };

        db.ChoreLogs.Add(log);
        await db.SaveChangesAsync();

        return log;
    }
}