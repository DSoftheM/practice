using Microsoft.AspNetCore.Mvc;
using TWeb.Blazor.Dtos;
using TWeb.Models;
using TWeb.Services;

namespace TWeb.Blazor.Controllers;

public class DownloadsController(DownloadsService downloadsService) : BaseApiController
{
    [Route("log")]
    [HttpPost]
    public async Task Log(CreateDownloadLogDto dto)
    {
        await downloadsService.Log(dto);
    }

    [Route("")]
    [HttpGet]
    public async Task<List<DownloadLog>> GetLogs()
    {
        return await downloadsService.GetDownloads();
    }
}
