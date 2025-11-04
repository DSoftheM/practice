using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using TWeb.Common;
using TWeb.Models;
using TWeb.Storage;

namespace TWeb.Services;

public class DownloadsService(
    AppDbContext dbContext,
    UserService userService,
    DownloadsCounterService downloadsCounterService)
{
    public async Task<List<DownloadLog>> GetDownloads()
    {
        return await dbContext.DownloadLogs
            .Where(x => x.User.Id == userService.UserId)
            .ToListAsync();
    }

    public async Task<DownloadResult> Log(CreateDownloadLogDto dto)
    {
        var counter = await downloadsCounterService.GetCurrentCounter();
        var user = await userService.GetCurrentUser();
        var result = DownloadResult.Allowed;

        if (user.Role != UserRole.Admin)
        {
            if (counter.Count >= user.Subscription.DownloadsLimitMonth)
                result = DownloadResult.DeniedLimit;
            else
                counter.Count++;
        }

        var log = new DownloadLog()
        {
            FileSizeBytes = dto.FileSizeBytes,
            FileName = dto.FileName,
            Id = Guid.NewGuid(),
            MediaType = dto.MediaType,
            Source = dto.Source,
            TelegramDialog = dto.TelegramDialog,
            TelegramMessageId = dto.TelegramMessageId,
            TelegramPageUrl = dto.TelegramPageUrl,
            User = user,
            Result = result
        };

        dbContext.DownloadLogs.Add(log);
        await dbContext.SaveChangesAsync();
        return result;
    }
}

public class DownloadsCounterService(AppDbContext dbContext, UserService userService)
{
    public async Task<DownloadCounter> GetCurrentCounter()
    {
        var user = await userService.GetCurrentUser();

        var counter = await dbContext.DownloadCounters.Where(x => x.User.Id == userService.UserId)
            .Where(x => x.Month == SystemTime.UtcNow.Month)
            .Where(x => x.Year == SystemTime.UtcNow.Year).SingleOrDefaultAsync();

        if (counter == null)
        {
            counter = new DownloadCounter()
            {
                Id = Guid.NewGuid(),
                User = user,
                Year = SystemTime.UtcNow.Year,
                Month = SystemTime.UtcNow.Month,
                Count = 0,
            };
            dbContext.DownloadCounters.Add(counter);
        }

        return counter;
    }
}