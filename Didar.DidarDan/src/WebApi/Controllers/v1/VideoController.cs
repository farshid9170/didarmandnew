using Melad.CleanArchitecture.Application.Features.Videos.Commands;
using Melad.CleanArchitecture.Application.Features.Videos.DTO;
using Melad.CleanArchitecture.Application.Features.Videos.Queries;
using Melad.Common.WebFramework;
using Microsoft.AspNetCore.Authorization;

namespace Melad.CleanArchitecture.WebApi.Controllers.v1;

/// <summary>
/// </summary>
[ApiVersion("1"), AllowAnonymous]
public class DidarDanController : BaseController
{
    /// <summary>
    /// 
    /// </summary>
    /// <param name="mediator"></param>
    public DidarDanController(IMediator mediator) : base(mediator)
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
        return Ok(await _mediator.Send(new AddVideoCommand(dto.URL, dto.Rate, dto.Thumbnail)));
    }


    [HttpPost]
    public async Task<IActionResult> Update(UpdateVideoDto dto)
    {
        return Ok(await _mediator.Send(new UpdateVideoCommand(dto.Id, dto.URL, dto.Rate, dto.Thumbnail)));
    }

    [HttpDelete]
    public async Task<IActionResult> Delete(int id)
    {
        await _mediator.Send(new DeleteVideoCommand(id));
        return Ok();
    }


    [HttpPost]
    public async Task<IActionResult> See(SeeVideoDto dto)
    {
        await _mediator.Send(new SeeVideoCommand(dto.VideoId, dto.accUserBizDomainId));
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
        return Ok(await _mediator.Send(new UserDetailQuery(dto.UserId,dto.TenantId)));
    }
    
    [HttpPost]
    public async Task<IActionResult> GetUserRateByTenant(GetUserrateByTenantRequestDto dto)
    {
        return Ok(await _mediator.Send(new UserRateByTenantQuery(dto.TenantId)));
    }
}