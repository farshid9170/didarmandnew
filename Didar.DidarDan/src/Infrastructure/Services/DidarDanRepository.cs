using Dapper;
using Domain.DidarDan.Dtos;
using Domain.DidarDan.Services;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;

namespace Infrastructure.Services
{
    public class DidarDanRepository : IDidarDanRepository
    {
        private readonly DidarDanDbContext _didarDanContext;

        private SqlConnection _connection;

        public DidarDanRepository(DidarDanDbContext context, IConfiguration configuration)
        {
            _didarDanContext = context;
            _connection = new SqlConnection(configuration.GetConnectionString("Didar"));
        }

        public async Task AddVideoAsWatchedVideoAsync(AddVideoAsWatchedVideoCommand command)
        {
            //todo: can validate video and user id
            var IsWatched = await _didarDanContext.AccUserBizDomainVideos.AnyAsync(v => v.VideoId == command.VideoId && v.AccUserBizDomainId == command.AccUserBizDomainId);
            var baseScore = 1;
            var userWithNoScore = 0;

            if (!IsWatched)
            {
                var userRecentScore = await _didarDanContext.AccUserBizDomainVideos.Where(a => a.AccUserBizDomainId == command.AccUserBizDomainId)
                                                           .OrderByDescending(a => a.CreateDateTime)
                                                           .Select(a => a.RecentScore)
                                                           .FirstOrDefaultAsync();

                if (userRecentScore != userWithNoScore)
                {
                    var currentStepId = await _didarDanContext.Videos.Where(v => v.Id == command.VideoId).Select(v => v.StepId).FirstOrDefaultAsync();
                    var allCurrentStepVideoIds = await _didarDanContext.Videos.Where(v => v.StepId == currentStepId).Select(v => v.Id).ToListAsync();
                    var isUserWatchAllVideosOfCurrentStep = await _didarDanContext.AccUserBizDomainVideos.AllAsync(v => allCurrentStepVideoIds.Contains(v.VideoId) && v.AccUserBizDomainId == command.AccUserBizDomainId);
                    if (isUserWatchAllVideosOfCurrentStep)
                    {
                        var currentStepConstValue = await _didarDanContext.Steps.Where(s => s.Id == currentStepId).Select(v => v.ConstValue).FirstOrDefaultAsync();
                        userRecentScore = currentStepConstValue;
                    }
                }

                else
                {
                    userRecentScore = baseScore;
                }

                var accUserBizDomainVideo = new Domain.DidarDan.AccUserBizDomainVideo
                {
                    VideoId = command.VideoId,
                    AccUserBizDomainId = command.AccUserBizDomainId,
                    CreateDateTime = DateTime.Now,
                    RecentScore = userRecentScore
                };

                await _didarDanContext.AccUserBizDomainVideos.AddAsync(accUserBizDomainVideo);
                await _didarDanContext.SaveChangesAsync();
            }
        }

        public async Task<Dictionary<Guid, int>> GetUserPassedStepsAsync(Guid accUserBizDomainId)
        {
            //todo: can validate user id
            var userSteps = new Dictionary<Guid, int>();
            var lastWatchedVideoId = await _didarDanContext.AccUserBizDomainVideos.Where(a => a.AccUserBizDomainId == accUserBizDomainId)
                                                                       .OrderByDescending(a => a.CreateDateTime)
                                                                       .Select(a => a.VideoId)
                                                                       .FirstOrDefaultAsync();
            if (lastWatchedVideoId != Guid.Empty)
            {
                var videoStepId = await _didarDanContext.Videos.Where(v => v.Id == lastWatchedVideoId).Select(v => v.StepId).FirstOrDefaultAsync();
                var currentStepCode = await _didarDanContext.Steps.Where(s => s.Id == videoStepId).Select(s => s.Code).FirstOrDefaultAsync();
                return await _didarDanContext.Steps.Where(s => s.Code <= currentStepCode).OrderBy(s => s.Code).ToDictionaryAsync(v => v.Id, v => v.Code);
            }

            else
            {
                var firstStepCode = 1;
                return await _didarDanContext.Steps.Where(s => s.Code == firstStepCode).ToDictionaryAsync(v => v.Id, v => v.Code);
            }
        }

        private double CalculateTotalRateForUsersNotWatchedVideos(List<GetAllUserRateDto> allusersNotWatchedVideosallUsers, int baseScore)
        {
            return (from didarDanUsers in allusersNotWatchedVideosallUsers
                    select didarDanUsers.UserRate * baseScore).Sum();
        }

        private double CalculateTotalRateForAllUsersWatchedVideos(Dictionary<Guid, double> usersRecentScore,
            List<GetAllUserRateDto> usersWatchedVideos)
        {
            return (from didarDanUsers in usersWatchedVideos
                    join users in usersRecentScore on didarDanUsers.AccUserBizDomainId equals users.Key
                    select didarDanUsers.UserRate * users.Value).Sum();
        }

        private double CalculateTotalRateForCurrentUserCoworkers(Dictionary<Guid, double> usersRecentScore,
            List<GetUserRateByTenantWithRateDto> usersWatchedVideos)
        {
            return (from didarDanUsers in usersWatchedVideos
                    join users in usersRecentScore on didarDanUsers.UserId equals users.Key
                    select didarDanUsers.UserRate * users.Value).Sum();
        }

        private double CalculateTotalRateForUsersNotWatchedVideosInDidarDan(List<GetUserRateByTenantWithRateDto> usersNotWatchedVideos, int baseScore)
        {
            return (from didarDanUsers in usersNotWatchedVideos
                    select didarDanUsers.UserRate * baseScore).Sum();
        }

        public record UserRateByTenantQuery(Guid TenantId);

        public record UseId(Guid UserId);

        private Dictionary<Guid, double> GetUsersRecentScore(IEnumerable<Guid> usersWatchedVideos,
            List<Domain.DidarDan.AccUserBizDomainVideo> didarDanUsers)
        {
            return didarDanUsers.Where(u => usersWatchedVideos.Contains(u.AccUserBizDomainId))
                                .ToDictionary(a => a.AccUserBizDomainId, a => a.RecentScore);
        }

        public async Task<List<VideoDto>> GetVideosBasedOnStepIdAsync(Guid accUserBizDomainId, Guid stepId)
        {
            //todo: can validate user id
            var videoDto = new List<VideoDto>();
            var isStepExist = await IsStepIdExist(stepId);
            if (!isStepExist)
            {
                throw new Exception("دان معتبر نمیباشد.");
            }

            var lastWatchedVideoId = await _didarDanContext.AccUserBizDomainVideos
                                                             .Where(a => a.AccUserBizDomainId == accUserBizDomainId)
                                                             .OrderByDescending(a => a.CreateDateTime)
                                                             .Select(a => a.VideoId)
                                                             .FirstOrDefaultAsync();

            if (lastWatchedVideoId != Guid.Empty)
            {
                var videoStepId = await _didarDanContext.Videos.Where(v => v.Id == lastWatchedVideoId).Select(v => v.StepId).FirstOrDefaultAsync();
                var currentStepCode = await _didarDanContext.Steps.Where(s => s.Id == videoStepId).Select(v => v.Code).FirstOrDefaultAsync();
                var userRequestedStepCode = await _didarDanContext.Steps.Where(s => s.Id == stepId).Select(v => v.Code).FirstOrDefaultAsync();

                if (userRequestedStepCode > currentStepCode)
                {
                    throw new Exception($"شما تنها امکان دسترسی به ویدیو های دان {currentStepCode} و ما قبل از آن را دارید");
                }
            }


            var videos = await _didarDanContext.Videos.Where(video => video.StepId == stepId && video.IsVisable == true).ToListAsync();
            foreach (var item in videos)
            {
                var video = new VideoDto
                {
                    Id = item.Id,
                    Title = item.Title,
                    IsVisable = item.IsVisable,
                    Url = item.Url,
                    Description = item.Description
                };

                videoDto.Add(video);
            }

            return videoDto;
        }

        private async Task<bool> IsStepIdExist(Guid stepId)
        {
            return await _didarDanContext.Steps.AnyAsync(s => s.Id == stepId);
        }

        public class UserWithUserIdDbDto
        {
            public UserWithUserIdDbDto(int UserRate, Guid UserId, Guid BizDomainId, Guid AccUserBizDomainId)
            {
                this.UserRate = UserRate;
                this.UserId = UserId;
                this.BizDomainId = BizDomainId;
                this.AccUserBizDomainId = AccUserBizDomainId;
            }
            public int UserRate { get; set; }
            public Guid UserId { get; set; }
            public Guid BizDomainId { get; set; }
            public Guid AccUserBizDomainId { get; set; }
        };

        public record GetUserRateByTenantWithRateDto(int UserRate, Guid UserId, Guid BizDomainId, Guid AccUserBizDomainId);

        public record GetAllUserRateDto(int UserRate, Guid UserId, Guid BizDomainId, Guid AccUserBizDomainId);

        public record GetCurrentUserRate(int UserRate, Guid UserId, Guid BizDomainId, Guid AccUserBizDomainId);
    }
}
