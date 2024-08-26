using Application.Features.Videos.Queries;
using Didar.Common.WebFramework;
using Domain.DidarDan.Dtos;
using Domain.DidarDan.Services;
using Microsoft.AspNetCore.Authorization;

namespace WebApi.Controllers.v1
{
    [ApiVersion("1"), AllowAnonymous]
    [Route("[controller]/[action]")]
    public class DidarDanController : BaseController
    {
        private readonly IDidarDanRepository _didarDanRepository;
        public DidarDanController(IMediator mediator, IDidarDanRepository didarDanRepository) : base(mediator)
        {
            _didarDanRepository = didarDanRepository;
        }

        [HttpGet("{accUserBizDomainId}")]
        public async Task<IActionResult> UserPassedSteps(Guid accUserBizDomainId)
        {
            return Ok(await _didarDanRepository.GetUserPassedStepsAsync(accUserBizDomainId));
        }

        [HttpGet("{accUserBizDomainId}/{stepId}")]
        public async Task<IActionResult> VideosBasedOnStepId(Guid accUserBizDomainId, Guid stepId)
        {
            return Ok(await _didarDanRepository.GetVideosBasedOnStepIdAsync(accUserBizDomainId, stepId));
        }

        [HttpGet("{accUserBizDomainId}/{bizDomainId}")]
        public async Task<IActionResult> UserRates(Guid accUserBizDomainId, Guid bizDomainId)
        {
            return Ok(await _didarDanRepository.GetUserRatesAsync(accUserBizDomainId, bizDomainId));
        }

        [HttpPost]
        public async Task<IActionResult> AddVideoAsWatchedVideo([FromBody] AddVideoAsWatchedVideoCommand command)
        {
            await _didarDanRepository.AddVideoAsWatchedVideoAsync(command);
            return Ok();
        }
    }
}
