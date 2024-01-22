using Didar.Common.WebFramework;
using Mapster;
using Melad.CleanArchitecture.Application.Features.Videos.Commands;
using Melad.CleanArchitecture.Application.Features.Videos.DTO;
using Microsoft.AspNetCore.Authorization;

namespace Melad.CleanArchitecture.WebApi.Controllers.v1;

/// <summary>
/// </summary>
[ApiVersion("1"),AllowAnonymous]
public class HomeController : BaseController
{

    /// <summary>
    /// 
    /// </summary>
    /// <param name="mediator"></param>
    public HomeController(IMediator mediator) : base(mediator)
    {
    }
    /// <summary>
    /// اضافه کردن ویدئو جدید
    /// </summary>
    /// <param name="dto"></param>
    /// <returns></returns>
    [HttpPost]
    public async  Task<IActionResult> Add(AddVideoDTO dto)
    {
        return Ok(await _mediator.Send(new AddVideoCommand(dto.URL,dto.Rate)));
    }
}