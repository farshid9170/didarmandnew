using Dapper;
using Domain.DidarDan.Dtos;
using Domain.DidarDan.Services;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;

namespace Infrastructure
{
    public class DidarDanRepository : IDidarDanRepository
    {
        //todo: refactor this
        private readonly DidarDanDbContext _didarDanContext;
        private SqlConnection _connection = new SqlConnection("Server=192.168.120.76;Database=Didar.me;user id=sa;password=didar@123456;TrustServerCertificate=True;MultipleActiveResultSets=true");

        public DidarDanRepository(DidarDanDbContext context, IConfiguration configuration)
        {
            _didarDanContext = context;
            //_connection = new SqlConnection(configuration.GetConnectionString(connection));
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

        public async Task<UserRateDto> GetUserRatesAsync(Guid accUserBizDomainId, Guid bizDomainId)
        {
            var zeroRate = 0;
            var isAnyRateForCurrentUser = await IsUserHaveAnyRate(accUserBizDomainId);

            if (isAnyRateForCurrentUser)
            {
                var userRate = await GetRates(accUserBizDomainId, bizDomainId);
                var didarDanUsers = await _didarDanContext.AccUserBizDomainVideos.ToListAsync();

                if (!didarDanUsers.Any())
                {
                    var baseScore = 1;
                    var currentUserRate = userRate.currentUserRate.UserRate * baseScore;
                    var currentUserRateAmongCoWorkers = (from users in userRate.usersWithinTenantRates
                                                         select users.UserRate * baseScore).Sum();

                    var currentUserRateAmongAllUsers = (from users in userRate.allUsersRates
                                                        select users.UserRate * baseScore).Sum();

                    return UserRatesWith1Digit(currentUserRate, currentUserRateAmongCoWorkers, currentUserRateAmongAllUsers);
                }

                else
                {
                    var currentUserRate = CalculateCurrentUserRate(didarDanUsers, userRate.currentUserRate);
                    var currentUserRateAmongCoWorkers = CalculateCurrentUserRateAmongCoWorkers(didarDanUsers, userRate.usersWithinTenantRates, currentUserRate);
                    var currentUserRateAmongAllUsers = CalculateCurrentUserRateAmongAllUsers(didarDanUsers, userRate.allUsersRates, currentUserRate);

                    return UserRatesWith1Digit(currentUserRate, currentUserRateAmongCoWorkers, currentUserRateAmongAllUsers);
                }
            }

            else
            {
                return UserRatesWith1Digit(zeroRate, zeroRate, zeroRate);
            }

        }

        private UserRateDto UserRatesWith1Digit(double userRate, double userRateAmongCoWorker, double userRateAmongAllDidarUsers)
        {
            var userRateDto = new UserRateDto
            {
                UserRate = userRate.ToString("0.0"),
                UserRateAmongCoWorker = userRateAmongCoWorker.ToString("0.0"),
                UserRateAmongAllDidarUsers = userRateAmongAllDidarUsers.ToString("0.0")
            };

            return userRateDto;
        }

        private async Task<bool> IsUserHaveAnyRate(Guid accUserBizDomainId)
        {
            var user = new UseId(accUserBizDomainId);
            var currentUserRate =
            @"SELECT COUNT(*) AS UserRateCount
               FROM [DidarMand].[Videos] videos
                        RIGHT JOIN [DidarMand].[accUserBizDomainVideo] accDomainVideo ON videos.Id = accDomainVideo.VideoId
                        RIGHT JOIN
                    accUserBizDomain ON accDomainVideo.accUserBizDomainId = accUserBizDomain.Id
                        RIGHT JOIN PRMUser ON accUserBizDomain.UserId =
                                              PRMUser.CommonUserId
               WHERE
                   IsDisabled = 0 and videos.Rate != 0 and 
	            	  accDomainVideo.accUserBizDomainId = @UserId
               GROUP BY PRMUser.CommonUserId , accUserBizDomain.BizDomainId;";

            using var checkUserRate = await _connection.QueryMultipleAsync(currentUserRate, user);
            var userRate = await checkUserRate.ReadAsync();
            if (userRate.Any())
            {
                return true;
            }

            else return false;
        }

        private double CalculateCurrentUserRateAmongAllUsers(List<Domain.DidarDan.AccUserBizDomainVideo> didarDanUsers,
            List<GetAllUserRateDto> allUsersRate, double currentUserRate)
        {
            var baseScore = 1;

            // user that watched videos
            var usersWatchedVideosIds = didarDanUsers.Select(user => user.AccUserBizDomainId)
                                                     .Intersect(allUsersRate.Select(user => user.AccUserBizDomainId)).ToList();

            var usersRecentScore = GetUsersRecentScore(usersWatchedVideosIds, didarDanUsers);
            var usersWatchedVideos = allUsersRate.Where(user => usersWatchedVideosIds.Contains(user.AccUserBizDomainId)).ToList();
            var totalRateForAllUsersWatchedVideos = CalculateTotalRateForAllUsersWatchedVideos(usersRecentScore, usersWatchedVideos);

            // user that not watched videos
            var usersNotWatchedVideoIds = allUsersRate.Select(user => user.UserId)
                                                       .Union(didarDanUsers.Select(user => user.AccUserBizDomainId)).ToList();

            var usersNotWatchedVideos = allUsersRate.Where(v => usersNotWatchedVideoIds.Contains(v.UserId)).ToList();
            var totalRateForAllUsersNotWatchedVideos = CalculateTotalRateForUsersNotWatchedVideos(usersNotWatchedVideos, baseScore);

            return totalRateForAllUsersWatchedVideos + totalRateForAllUsersNotWatchedVideos / currentUserRate;
        }

        private double CalculateCurrentUserRateAmongCoWorkers(List<Domain.DidarDan.AccUserBizDomainVideo> didarDanUsers,
            List<GetUserRateByTenantWithRateDto> usersWithinTenantRates, double currentUserRate)
        {
            var baseScore = 1;

            // user that watched videos
            var usersWatchedVideosIds = didarDanUsers.Select(user => user.AccUserBizDomainId)
                                                     .Intersect(usersWithinTenantRates.Select(user => user.AccUserBizDomainId)).ToList();

            var usersRecentScore = GetUsersRecentScore(usersWatchedVideosIds, didarDanUsers);
            var usersWatchedVideos = usersWithinTenantRates.Where(user => usersWatchedVideosIds.Contains(user.AccUserBizDomainId)).ToList();
            var totalRateForCurrentUserCoworkersThatWatchedVideos = CalculateTotalRateForCurrentUserCoworkers(usersRecentScore, usersWatchedVideos);

            // user that not watched videos
            var usersNotWatchedVideoIds = usersWithinTenantRates.Select(user => user.AccUserBizDomainId)
                                                                .Union(didarDanUsers.Select(user => user.AccUserBizDomainId)).ToList();

            var usersNotWatchedVideos = usersWithinTenantRates.Where(user => usersNotWatchedVideoIds.Contains(user.AccUserBizDomainId)).ToList();
            var totalRateForCurrentUserCoworkersThatNotWatchedVideos = CalculateTotalRateForUsersNotWatchedVideosInDidarDan(usersNotWatchedVideos, baseScore);

            return totalRateForCurrentUserCoworkersThatWatchedVideos + totalRateForCurrentUserCoworkersThatNotWatchedVideos / currentUserRate;
        }

        private double CalculateCurrentUserRate(List<Domain.DidarDan.AccUserBizDomainVideo> didarDanUsers, GetCurrentUserRate currentUserRate)
        {
            var baseScore = 1;
            var currentUserRecentScore = didarDanUsers.Where(a => a.AccUserBizDomainId == currentUserRate.AccUserBizDomainId)
                                                      .OrderByDescending(a => a.CreateDateTime)
                                                      .FirstOrDefault();

            if (currentUserRecentScore != null)
            {
                var score = currentUserRecentScore.RecentScore;
                var rate = currentUserRate.UserRate;
                return score * rate;
            }

            else
            {
                var rate = currentUserRate.UserRate;
                return rate * baseScore;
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


        private async Task<(GetCurrentUserRate currentUserRate, List<GetUserRateByTenantWithRateDto> usersWithinTenantRates,
            List<GetAllUserRateDto> allUsersRates)> GetRates(Guid accUserBizDomainId, Guid tenantId)
        {
            var request = new UserRateByTenantQuery(tenantId);
            const string getUsersRate =
            @"SELECT
              COALESCE(SUM(videos.Rate), 0)                    AS UserRate,
              PRMUser.CommonUserId                             as UserId,
              accUserBizDomain.BizDomainId                     as BizDomainId,
			  accUserBizDomain.Id							   as AccUserBizDomainId
              FROM [DidarMand].[Videos] videos
                       RIGHT JOIN [DidarMand].[accUserBizDomainVideo] accDomainVideo ON videos.Id = accDomainVideo.VideoId
                       RIGHT JOIN
                   accUserBizDomain ON accDomainVideo.accUserBizDomainId = accUserBizDomain.Id
                       RIGHT JOIN PRMUser ON accUserBizDomain.UserId =
                                             PRMUser.CommonUserId
              WHERE
                  IsDisabled = 0 and videos.Rate != 0
              GROUP BY PRMUser.CommonUserId , accUserBizDomain.BizDomainId, accUserBizDomain.Id 
              ORDER BY UserRate DESC;";

            await using var multi = await _connection.QueryMultipleAsync(getUsersRate);
            var getUserDetailAndRate = (await multi.ReadAsync<UserWithUserIdDbDto>()).ToList();

            var allUsersResult = (from item in getUserDetailAndRate
                                  let userRate = getUserDetailAndRate.Where(q => q.UserId == item.UserId).Sum(q => q.UserRate)
                                  select new GetAllUserRateDto(userRate, item.UserId, item.BizDomainId, item.AccUserBizDomainId)).ToList();

            var currentTenantResult = (from item in getUserDetailAndRate.Where(q => q.BizDomainId == request.TenantId)
                                       let userRate = getUserDetailAndRate.Where(q => q.UserId == item.UserId).Sum(q => q.UserRate)
                                       select new GetUserRateByTenantWithRateDto(userRate, item.UserId, item.BizDomainId, item.AccUserBizDomainId)).ToList();

            var currentUserResult = (from item in getUserDetailAndRate.Where(q => q.AccUserBizDomainId == accUserBizDomainId)
                                     let userRate = getUserDetailAndRate.Where(q => q.UserId == item.UserId).Sum(q => q.UserRate)
                                     select new GetCurrentUserRate(userRate, item.UserId, item.BizDomainId, item.AccUserBizDomainId)).FirstOrDefault();

            await _connection.CloseAsync();

            return (currentUserResult, currentTenantResult, allUsersResult);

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
                    Url = item.Url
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

        public record GetUserRateByTenantDbDto(int UserRate, Guid UserId);

        public record GetUserRateByTenantWithRateDto(int UserRate, Guid UserId, Guid BizDomainId, Guid AccUserBizDomainId);

        public record GetAllUserRateDto(int UserRate, Guid UserId, Guid BizDomainId, Guid AccUserBizDomainId);

        public record GetCurrentUserRate(int UserRate, Guid UserId, Guid BizDomainId, Guid AccUserBizDomainId);
    }
}
