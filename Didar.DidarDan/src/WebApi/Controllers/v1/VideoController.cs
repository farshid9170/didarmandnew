using Application.Features.Videos.Commands;
using Application.Features.Videos.DTO;
using Application.Features.Videos.Queries;
using Didar.Common.WebFramework;
using Domain.DidarDan.Dtos;
using Domain.DidarDan.Services;
using Humanizer;
using Infrastructure;
using Microsoft.AspNetCore.Authorization;

namespace WebApi.Controllers.v1;

/// <summary>
/// </summary>
[ApiVersion("1"), AllowAnonymous]
public class DidarMandController : BaseController
{
    /// <summary>
    /// 
    /// </summary>
    /// <param name="mediator"></param>
    public DidarMandController(IMediator mediator) : base(mediator)
    {
    }

    /// <summary>
    /// اضافه کردن ویدئو جدید
    /// </summary>
    /// <param name="dto"></param>
    /// <returns></returns>
    [HttpPost]
    public async Task<IActionResult> Add(AddVideoDto dto)
    {
        return Ok(await _mediator.Send(
            new AddVideoCommand(dto.URL, dto.Rate, dto.Thumbnail, dto.Title, dto.Description)));
    }

    [HttpPost]
    public async Task<IActionResult> Update(UpdateVideoDto dto)
    {
        return Ok(await _mediator.Send(new UpdateVideoCommand(dto.Id, dto.URL, dto.Rate, dto.Thumbnail, dto.Title,
            dto.Description)));
    }

    [HttpDelete]
    public async Task<IActionResult> Delete(int id)
    {
        await _mediator.Send(new DeleteVideoCommand(id));
        return Ok();
    }

    [HttpPost]
    public async Task<IActionResult> SeeVideo(SeeVideoDto dto)
    {
        await _mediator.Send(new SeeVideoCommand(dto.VideoId, dto.TenantId, dto.UserId));
        return Ok();
    }

    [HttpPost]
    public async Task<IActionResult> GetVideos(GetVideoRequestDto dto)
    {
        return Ok(await _mediator.Send(new VideoQuery(dto.UserId)));
    }

    [HttpPost]
    public async Task<IActionResult> GetUserDetail(GetUserDetailRequestDto dto)
    {
        return Ok(await _mediator.Send(new UserDetailQuery(dto.UserId, dto.TenantId)));
    }

    [HttpPost]
    public async Task<IActionResult> GetUserRateByTenant(GetUserRateByTenantRequestDto dto)
    {
        return Ok(await _mediator.Send(new UserRateByTenantQuery(dto.TenantId)));
    }

    [HttpPost]
    public async Task<IActionResult> GetUserHelpSlider(GetVideoRequestDto dto)
    {
        return Ok(await _mediator.Send(new UserHelpSliderQuery(dto.UserId)));
    }

    [HttpPost]
    public async Task<IActionResult> AddWinners(AddWinnerRequestDto dto)
    {
        return Ok(await _mediator.Send(new AddWinnersCommand(dto.Winners, dto.WonDate, dto.VideoUrl)));
    }

    [HttpPost]
    public async Task<IActionResult> GetWinners(DateTime date)
    {
        return Ok(await _mediator.Send(new WinnerQuery(date)));
    }
}