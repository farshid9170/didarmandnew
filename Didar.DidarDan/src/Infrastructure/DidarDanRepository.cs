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
            //todo: think more about this part userLastWatchedRecentScore
            var IsWatched = await _didarDanContext.AccUserBizDomainVideos.AnyAsync(v => v.VideoId == command.VideoId && v.AccUserBizDomainId == command.AccUserBizDomainId);

            if (!IsWatched)
            {
                var userLastWatchedRecentScore = await _didarDanContext.AccUserBizDomainVideos.Where(a => a.AccUserBizDomainId == command.AccUserBizDomainId)
                                                           .OrderByDescending(a => a.CreateDateTime)
                                                           .Select(a => a.RecentScore)
                                                           .FirstOrDefaultAsync();

                var currentStepId = await _didarDanContext.Videos.Where(v => v.Id == command.VideoId).Select(v => v.StepId).FirstOrDefaultAsync();
                var allCurrentStepVideoIds = await _didarDanContext.Videos.Where(v => v.StepId == currentStepId).Select(v => v.Id).ToListAsync();
                var isUserWatchAllVideosOfCurrentStep = await _didarDanContext.AccUserBizDomainVideos.AllAsync(v => allCurrentStepVideoIds.Contains(v.VideoId) && v.AccUserBizDomainId == command.AccUserBizDomainId);
                if (isUserWatchAllVideosOfCurrentStep)
                {
                    var currentStepConstValue = await _didarDanContext.Steps.Where(s => s.Id == currentStepId).Select(v => v.ConstValue).FirstOrDefaultAsync();
                    userLastWatchedRecentScore = currentStepConstValue;
                }

                var accUserBizDomainVideo = new Domain.DidarDan.AccUserBizDomainVideo
                {
                    VideoId = command.VideoId,
                    AccUserBizDomainId = command.AccUserBizDomainId,
                    CreateDateTime = DateTime.Now,
                    RecentScore = userLastWatchedRecentScore
                };

                await _didarDanContext.AccUserBizDomainVideos.AddAsync(accUserBizDomainVideo);
                await _didarDanContext.SaveChangesAsync();
            }
        }

        public async Task<Dictionary<Guid, int>> GetUserPassedStepsAsync(Guid accUserBizDomainId)
        {
            var userSteps = new Dictionary<Guid, int>();
            var lastWatchedVideoId = await _didarDanContext.AccUserBizDomainVideos.Where(a => a.AccUserBizDomainId == accUserBizDomainId)
                                                                       .OrderByDescending(a => a.CreateDateTime)
                                                                       .Select(a => a.VideoId)
                                                                       .FirstOrDefaultAsync();
            if (lastWatchedVideoId != Guid.Empty)
            {
                var videoStepId = await _didarDanContext.Videos.Where(v => v.Id == lastWatchedVideoId).Select(v => v.StepId).FirstOrDefaultAsync();
                var currentStepCode = await _didarDanContext.Steps.Where(s => s.Id == videoStepId).Select(s => s.Code).FirstOrDefaultAsync();
                var steps = await _didarDanContext.Steps.Where(s => s.Code <= currentStepCode).OrderBy(s => s.Code).ToDictionaryAsync(v => v.Id, v => v.Code);
                foreach (var step in steps)
                {
                    userSteps.Add(step.Key, step.Value);
                }

                return userSteps;
            }

            else
            {
                var firstStepCode = 1;
                var step = await _didarDanContext.Steps.Where(s => s.Code == firstStepCode).FirstOrDefaultAsync();
                userSteps.Add(step!.Id, step.Code);
                return userSteps;
            }
        }

        public async Task<UserRateDto> GetUserRatesAsync(Guid accUserBizDomainId, Guid bizDomainId)
        {
            var usersRank = await GetRanks(accUserBizDomainId, bizDomainId);
            var zeroRate = 0;

            if (usersRank.currentUserRank == null)
            {
                return new UserRateDto { UserRate = zeroRate, UserRateAmongAllDidarUsers = zeroRate, UserRateAmongCoWorker = zeroRate };
            }

            else
            {
                var didarDanUsers = await _didarDanContext.AccUserBizDomainVideos.ToListAsync();

                if (!didarDanUsers.Any())
                {
                    var baseScore = 1;
                    var currentUserRate = usersRank.currentUserRank.UserRate * baseScore;
                    var currentUserRateAmongCoWorkers = (from users in usersRank.usersWithinTenantRanks
                                                         select users.UserRate * baseScore).Sum();

                    var currentUserRateAmongAllUsers = (from users in usersRank.allUsersRanks
                                                        select users.UserRate * baseScore).Sum();

                    return new UserRateDto { UserRate = currentUserRate, UserRateAmongCoWorker = currentUserRateAmongCoWorkers, UserRateAmongAllDidarUsers = currentUserRateAmongAllUsers };
                }

                else
                {
                    var currentUserRate = CalculateCurrentUserRate(didarDanUsers, usersRank.currentUserRank);
                    var currentUserRateAmongCoWorkers = CalculateCurrentUserRateAmongCoWorkers(didarDanUsers, usersRank.usersWithinTenantRanks, currentUserRate);
                    var currentUserRateAmongAllUsers = CalculateCurrentUserRateAmongAllUsers(didarDanUsers, usersRank.allUsersRanks, currentUserRate);

                    return new UserRateDto { UserRate = currentUserRate, UserRateAmongCoWorker = currentUserRateAmongCoWorkers, UserRateAmongAllDidarUsers = currentUserRateAmongAllUsers };
                }
            }
        }

        private double CalculateCurrentUserRateAmongAllUsers(List<Domain.DidarDan.AccUserBizDomainVideo> didarDanUsers,
            List<GetAllUserRateByTenantWithRankDto> allUsersRanks, double currentUserRate)
        {
            var baseScore = 1;

            // user that watched videos
            var usersWatchedVideosIds = didarDanUsers.Select(user => user.AccUserBizDomainId)
                                                     .Intersect(allUsersRanks.Select(user => user.UserId)).ToList();

            var usersRecentScore = GetUsersRecentScore(usersWatchedVideosIds, didarDanUsers);
            var usersWatchedVideos = allUsersRanks.Where(user => usersWatchedVideosIds.Contains(user.UserId)).ToList();
            var totalRateForAllUsersWatchedVideos = CalculateTotalRateForAllUsersWatchedVideos(usersRecentScore, usersWatchedVideos);

            // user that not watched videos
            var usersNotWatchedVideoIds = allUsersRanks.Select(user => user.UserId)
                                                       .Union(didarDanUsers.Select(user => user.AccUserBizDomainId)).ToList();

            var usersNotWatchedVideos = allUsersRanks.Where(v => usersNotWatchedVideoIds.Contains(v.UserId)).ToList();
            var totalRateForAllUsersNotWatchedVideos = CalculateTotalRateForUsersNotWatchedVideos(usersNotWatchedVideos, baseScore);

            return totalRateForAllUsersWatchedVideos + totalRateForAllUsersNotWatchedVideos / currentUserRate;
        }

        private double CalculateCurrentUserRateAmongCoWorkers(List<Domain.DidarDan.AccUserBizDomainVideo> didarDanUsers,
            List<GetUserRateByTenantWithRankDto> usersWithinTenantRanks, double currentUserRate)
        {
            var baseScore = 1;

            // user that watched videos
            var usersWatchedVideosIds = didarDanUsers.Select(user => user.AccUserBizDomainId)
                                                     .Intersect(usersWithinTenantRanks.Select(user => user.UserId)).ToList();

            var usersRecentScore = GetUsersRecentScore(usersWatchedVideosIds, didarDanUsers);
            var usersWatchedVideos = usersWithinTenantRanks.Where(user => usersWatchedVideosIds.Contains(user.UserId)).ToList();
            var totalRateForCurrentUserCoworkersThatWatchedVideos = CalculateTotalRateForCurrentUserCoworkers(usersRecentScore, usersWatchedVideos);

            // user that not watched videos
            var usersNotWatchedVideoIds = usersWithinTenantRanks.Select(user => user.UserId)
                                                                .Union(didarDanUsers.Select(user => user.AccUserBizDomainId)).ToList();

            var usersNotWatchedVideos = usersWithinTenantRanks.Where(user => usersNotWatchedVideoIds.Contains(user.UserId)).ToList();
            var totalRateForCurrentUserCoworkersThatNotWatchedVideos = CalculateTotalRateForUsersNotWatchedVideosInDidarDan(usersNotWatchedVideos, baseScore);

            return totalRateForCurrentUserCoworkersThatWatchedVideos + totalRateForCurrentUserCoworkersThatNotWatchedVideos / currentUserRate;
        }

        private double CalculateCurrentUserRate(List<Domain.DidarDan.AccUserBizDomainVideo> didarDanUsers, GetCurrentUserRank currentUserRank)
        {
            var baseScore = 1;
            var currentUserRecentScore = didarDanUsers.Where(a => a.AccUserBizDomainId == currentUserRank.UserId)
                                       .OrderByDescending(a => a.CreateDateTime)
                                       .FirstOrDefault();

            if (currentUserRecentScore != null)
            {
                var score = currentUserRecentScore.RecentScore;
                var rate = currentUserRank.UserRate;
                return score * rate;
            }

            else
            {
                var rate = currentUserRank.UserRate;
                return rate * baseScore;
            }
        }

        private double CalculateTotalRateForUsersNotWatchedVideos(List<GetAllUserRateByTenantWithRankDto> allusersNotWatchedVideosallUsers, int baseScore)
        {
            return (from didarDanUsers in allusersNotWatchedVideosallUsers
                    select didarDanUsers.UserRate * baseScore).Sum();
        }

        private double CalculateTotalRateForAllUsersWatchedVideos(Dictionary<Guid, double> usersRecentScore,
            List<GetAllUserRateByTenantWithRankDto> usersWatchedVideos)
        {
            return (from didarDanUsers in usersWatchedVideos
                    join users in usersRecentScore on didarDanUsers.UserId equals users.Key
                    select didarDanUsers.UserRate * users.Value).Sum();
        }

        private double CalculateTotalRateForCurrentUserCoworkers(Dictionary<Guid, double> usersRecentScore,
            List<GetUserRateByTenantWithRankDto> usersWatchedVideos)
        {
            return (from didarDanUsers in usersWatchedVideos
                    join users in usersRecentScore on didarDanUsers.UserId equals users.Key
                    select didarDanUsers.UserRate * users.Value).Sum();
        }

        private double CalculateTotalRateForUsersNotWatchedVideosInDidarDan(List<GetUserRateByTenantWithRankDto> usersNotWatchedVideos, int baseScore)
        {
            return (from didarDanUsers in usersNotWatchedVideos
                    select didarDanUsers.UserRate * baseScore).Sum();
        }


        private async Task<(GetCurrentUserRank currentUserRank, List<GetUserRateByTenantWithRankDto> usersWithinTenantRanks,
            List<GetAllUserRateByTenantWithRankDto> allUsersRanks)> GetRanks(Guid accUserBizDomainId, Guid tenantId)
        {
            var zeroRate = 0;
            var request = new UserRateByTenantQuery(tenantId);
            const string getUserAndRate =
            @"SELECT
              COALESCE(SUM(videos.Rate), 0)                    AS UserRate,
              PRMUser.CommonUserId                             as UserId,
              accUserBizDomain.BizDomainId 
              FROM [DidarMand].[Videos] videos
                       RIGHT JOIN [DidarMand].[accUserBizDomainVideo] accDomainVideo ON videos.Id = accDomainVideo.VideoId
                       RIGHT JOIN
                   accUserBizDomain ON accDomainVideo.accUserBizDomainId = accUserBizDomain.Id
                       RIGHT JOIN PRMUser ON accUserBizDomain.UserId =
                                             PRMUser.CommonUserId
              WHERE
                  IsDisabled = 0 and videos.Rate != 0
              GROUP BY PRMUser.CommonUserId , accUserBizDomain.BizDomainId
              ORDER BY UserRate DESC;";

            var getRanksql =
                @"WITH UserRates as  (SELECT accUserBizDomain.UserId, RANK() OVER (ORDER BY SUM(videos.Rate) DESC)
              AS Rank FROM [DidarMand].[Videos] videos JOIN [DidarMand].[accUserBizDomainVideo] accDomainVideo
              ON videos.Id = accDomainVideo.VideoId JOIN accUserBizDomain ON accDomainVideo.accUserBizDomainId
              = accUserBizDomain.Id WHERE accUserBizDomain.BizDomainId = @TenantId
              and accUserBizDomain.IsDisabled = 0
              GROUP BY accUserBizDomain.UserId)
              SELECT Rank,UserId FROM UserRates";

            // if current user have rank zero exit and dont continue
            // remove all user with rank zero

            var sql = string.Concat(getUserAndRate, getRanksql);
            await using var multi = await _connection.QueryMultipleAsync(sql, request);
            var getUserDetailAndRate = (await multi.ReadAsync<UserWithUserIdDbDto>()).ToList();
            var getUserTenantRate = (await multi.ReadAsync<GetUserRateByTenantDbDto>());

            var allUsersResult = (from item in getUserDetailAndRate
                                  let userRate = getUserDetailAndRate.Where(q => q.UserId == item.UserId).Sum(q => q.UserRate)
                                  let rank =
                                  (getUserTenantRate.FirstOrDefault(q => q.UserId == item.UserId))?.Rank ?? int.MaxValue
                                  select new GetAllUserRateByTenantWithRankDto(userRate, rank, item.UserId, item.BizDomainId)).ToList();

            var currentTenantResult = (from item in getUserDetailAndRate.Where(q => q.BizDomainId == request.TenantId)
                                       let userRate = getUserDetailAndRate.Where(q => q.UserId == item.UserId).Sum(q => q.UserRate)
                                       let rank =
                                       (getUserTenantRate.FirstOrDefault(q => q.UserId == item.UserId))?.Rank ?? int.MaxValue
                                       select new GetUserRateByTenantWithRankDto(userRate, rank, item.UserId, item.BizDomainId)).ToList();

            var currentUserResult = (from item in getUserDetailAndRate.Where(q => q.BizDomainId == request.TenantId
                                     && q.UserId == accUserBizDomainId)
                                     let userRate = getUserDetailAndRate.Where(q => q.UserId == item.UserId).Sum(q => q.UserRate)
                                     let rank =
                                     (getUserTenantRate.FirstOrDefault(q => q.UserId == item.UserId))?.Rank ?? int.MaxValue
                                     select new GetCurrentUserRank(userRate, rank, item.UserId, item.BizDomainId)).FirstOrDefault();

            await _connection.CloseAsync();

            return (currentUserResult, currentTenantResult, allUsersResult);
        }

        public record UserRateByTenantQuery(Guid TenantId);

        private Dictionary<Guid, double> GetUsersRecentScore(IEnumerable<Guid> usersWatchedVideos,
            List<Domain.DidarDan.AccUserBizDomainVideo> didarDanUsers)
        {
            return didarDanUsers.Where(u => usersWatchedVideos.Contains(u.AccUserBizDomainId))
                                .ToDictionary(a => a.AccUserBizDomainId, a => a.RecentScore);
        }

        public async Task<List<VideoDto>> GetVideosBasedOnStepIdAsync(Guid accUserBizDomainId, Guid stepId)
        {
            // todo we have accUserBizDomainId exist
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

            if (lastWatchedVideoId == Guid.Empty)
            {
                var firstStepCode = 1;
                throw new Exception($"شما تنها امکان دسترسی به ویدیو های دان {firstStepCode} را دارید");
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
            public UserWithUserIdDbDto(int UserRate, Guid UserId, Guid BizDomainId)
            {
                this.UserRate = UserRate;
                this.UserId = UserId;
                this.BizDomainId = BizDomainId;
            }
            public int UserRate { get; set; }
            public Guid UserId { get; set; }
            public Guid BizDomainId { get; set; }
        };

        public class AllUsersRank
        {
            public AllUsersRank(int UserRate, Guid UserId, Guid BizDomainId)
            {
                this.UserRate = UserRate;
                this.UserId = UserId;
                this.BizDomainId = BizDomainId;
            }
            public int UserRate { get; set; }
            public Guid UserId { get; set; }
            public Guid BizDomainId { get; set; }
        };

        public class UsersWithinTenantRank
        {
            public UsersWithinTenantRank(int UserRate, Guid UserId, Guid BizDomainId)
            {
                this.UserRate = UserRate;
                this.UserId = UserId;
                this.BizDomainId = BizDomainId;
            }
            public int UserRate { get; set; }
            public Guid UserId { get; set; }
            public Guid BizDomainId { get; set; }
        };

        public record GetUserRateByTenantDbDto(long Rank, Guid UserId);

        public record GetUserRateByTenantWithRankDto(int UserRate, long Rank, Guid UserId, Guid BizDomainId);

        public record GetAllUserRateByTenantWithRankDto(int UserRate, long Rank, Guid UserId, Guid BizDomainId);

        public record GetCurrentUserRank(int UserRate, long Rank, Guid UserId, Guid BizDomainId);
    }
}
