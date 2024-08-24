using Domain.DidarDan.Dtos;

namespace Domain.DidarDan.Services
{
    public interface IDidarDanRepository
    {
        Task<Dictionary<Guid, int>> GetUserPassedStepsAsync(Guid accUserBizDomainId);
        Task<List<VideoDto>> GetVideosBasedOnStepIdAsync(Guid accUserBizDomainId, Guid stepId);
        Task AddVideoAsWatchedVideoAsync(AddVideoAsWatchedVideoCommand command);
        Task<UserRateDto> GetUserRatesAsync(Guid accUserBizDomainId, Guid bizDomainId);
    }
}
