using Microsoft.AspNetCore.Mvc;
using TWeb.Blazor.Dtos;
using TWeb.Models;
using TWeb.Services;

namespace TWeb.Blazor.Controllers;


public class DownloadsController(DownloadsService downloadsService) : BaseApiController
{
    [Route("log")]
    [HttpPost]
    public async Task<object> Log(CreateDownloadLogDto dto)
    {
        var result = await downloadsService.Log(dto);
        return new { Result = result };
    }

    [Route("")]
    [HttpGet]
    public async Task<List<DownloadLog>> GetLogs()
    {
        return await downloadsService.GetDownloads();
    }
}