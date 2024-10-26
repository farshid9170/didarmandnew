using Dapper;
using Domain.DidarDan.Dtos;
using Domain.DidarDan.Services;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using NetTopologySuite.Index.HPRtree;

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
            //todo: refactor for sure required
            var IsWatched = await _didarDanContext.AccUserBizDomainVideos.AnyAsync(v =>
                                                                         v.VideoId == command.VideoId &&
                                                                         v.AccUserBizDomainId == command.AccUserBizDomainId);
            var baseScore = 1;
            var userWithNoScore = 0;

            if (!IsWatched)
            {
                var userRecentScore = await _didarDanContext.AccUserBizDomainVideos.Where(a =>
                                                             a.AccUserBizDomainId == command.AccUserBizDomainId)
                                                            .OrderByDescending(a => a.CreateDateTime)
                                                            .Select(a => a.RecentScore)
                                                            .FirstOrDefaultAsync();

                var accUserBizDomainVideo = new Domain.DidarDan.AccUserBizDomainVideo
                {
                    VideoId = command.VideoId,
                    AccUserBizDomainId = command.AccUserBizDomainId,
                    CreateDateTime = DateTime.Now,
                    RecentScore = userRecentScore
                };

                await _didarDanContext.AccUserBizDomainVideos.AddAsync(accUserBizDomainVideo);
                await _didarDanContext.SaveChangesAsync();

                if (userRecentScore != userWithNoScore)
                {
                    var currentStepId = await _didarDanContext.Videos.Where(v => v.Id == command.VideoId).Select(v => v.StepId).FirstOrDefaultAsync();
                    var allCurrentStepVideoIds = await _didarDanContext.Videos.Where(v => v.StepId == currentStepId).Select(v => v.Id).ToListAsync();
                    var allWatchedVideos = await _didarDanContext.AccUserBizDomainVideos.Where(v => v.AccUserBizDomainId == command.AccUserBizDomainId).ToListAsync();

                    var isUserWatchAllVideosOfCurrentStep = allCurrentStepVideoIds.All(videoIds => allWatchedVideos.Select(a => a.VideoId).Contains(videoIds));

                    if (isUserWatchAllVideosOfCurrentStep)
                    {
                        var currentStepConstValue = await _didarDanContext.Steps.Where(s => s.Id == currentStepId).Select(v => v.ConstValue).FirstOrDefaultAsync();
                        var getLastWatchedVideo = await _didarDanContext.AccUserBizDomainVideos.FirstOrDefaultAsync(v => v.VideoId == command.VideoId && v.AccUserBizDomainId == command.AccUserBizDomainId);
                        getLastWatchedVideo!.RecentScore = currentStepConstValue;
                    }

                    else
                    {
                        var getLastWatchedVideo = await _didarDanContext.AccUserBizDomainVideos.FirstOrDefaultAsync(v => v.VideoId == command.VideoId && v.AccUserBizDomainId == command.AccUserBizDomainId);
                        getLastWatchedVideo!.RecentScore = userRecentScore;
                    }
                }

                if (userRecentScore == userWithNoScore)
                {
                    var currentStepId = await _didarDanContext.Videos.Where(v => v.Id == command.VideoId).Select(v => v.StepId).FirstOrDefaultAsync();
                    var allCurrentStepVideoIds = await _didarDanContext.Videos.Where(v => v.StepId == currentStepId).Select(v => v.Id).ToListAsync();
                    var allWatchedVideos = await _didarDanContext.AccUserBizDomainVideos.Where(v => v.AccUserBizDomainId == command.AccUserBizDomainId).ToListAsync();

                    var isUserWatchAllVideosOfCurrentStep = allCurrentStepVideoIds.All(videoIds => allWatchedVideos.Select(a => a.VideoId).Contains(videoIds));

                    if (isUserWatchAllVideosOfCurrentStep)
                    {
                        var currentStepConstValue = await _didarDanContext.Steps.Where(s => s.Id == currentStepId).Select(v => v.ConstValue).FirstOrDefaultAsync();
                        var getLastWatchedVideo = await _didarDanContext.AccUserBizDomainVideos.FirstOrDefaultAsync(v => v.VideoId == command.VideoId && v.AccUserBizDomainId == command.AccUserBizDomainId);
                        getLastWatchedVideo!.RecentScore = currentStepConstValue;
                    }

                    else
                    {
                        var getLastWatchedVideo = await _didarDanContext.AccUserBizDomainVideos.FirstOrDefaultAsync(v =>
                        v.VideoId == command.VideoId && v.AccUserBizDomainId == command.AccUserBizDomainId);

                        getLastWatchedVideo!.RecentScore = baseScore;
                    }
                }

                await _didarDanContext.SaveChangesAsync();
            }
        }

        public async Task<Dictionary<Guid, int>> GetUserPassedStepsAsync(Guid accUserBizDomainId)
        {
            //todo: can validate user id
            var userSteps = new Dictionary<Guid, int>();
            var userWatchedVideoIds = await _didarDanContext.AccUserBizDomainVideos.Where(a => a.AccUserBizDomainId == accUserBizDomainId)
                                                                       .OrderByDescending(a => a.CreateDateTime)
                                                                       .Select(a => a.VideoId)
                                                                       .ToListAsync();

            var allSteps = await _didarDanContext.Steps.ToListAsync();

            if (userWatchedVideoIds.FirstOrDefault() != Guid.Empty)
            {
                var videoStepId = await _didarDanContext.Videos.Where(v => v.Id == userWatchedVideoIds.FirstOrDefault()).Select(v => v.StepId).FirstOrDefaultAsync();
                var currentStepCode = allSteps.Where(s => s.Id == videoStepId).Select(s => s.Code).FirstOrDefault();
                var userValidSteps = allSteps.Where(s => s.Code <= currentStepCode).Select(s => new
                {
                    s.Id,
                    s.Code,
                }).ToList();

                foreach (var item in userValidSteps)
                {
                    userSteps.Add(item.Id, item.Code);
                }

                var currntStepVideoIds = await _didarDanContext.Videos.Where(v => v.StepId == videoStepId).Select(v => v.Id).ToListAsync();
                var isUserWatchedAllCurrentStapVideos = currntStepVideoIds.All(videoIds => userWatchedVideoIds.Contains(videoIds));

                if (isUserWatchedAllCurrentStapVideos)
                {
                    var lastStep = 7;
                    if (currentStepCode != lastStep)
                    {
                        currentStepCode++;
                        var userNextStep = allSteps.Where(s => s.Code == currentStepCode).Select(s => new
                        {
                            s.Id,
                            s.Code,
                        }).FirstOrDefault();

                        userSteps.Add(userNextStep!.Id, userNextStep.Code);
                    }
                }

                return userSteps.OrderBy(s => s.Value).ToDictionary();
            }

            else
            {
                var firstStepCode = 1;
                return allSteps.Where(s => s.Code == firstStepCode).ToDictionary(v => v.Id, v => v.Code);
            }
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

                var currntStepVideoIds = await _didarDanContext.Videos.Where(v => v.StepId == videoStepId).Select(v => v.Id).ToListAsync();
                var allWatchedVideos = await _didarDanContext.AccUserBizDomainVideos.Where(a => a.AccUserBizDomainId == accUserBizDomainId).Select(v => v.VideoId).ToListAsync();

                var isUserWatchedAllCurrentStapVideos = allWatchedVideos.All(videoIds => currntStepVideoIds.Contains(videoIds));

                if (!isUserWatchedAllCurrentStapVideos)
                {
                    throw new Exception($"شما تنها امکان دسترسی به ویدیو های دان {currentStepCode} و ما قبل از آن را دارید");
                }

                if (isUserWatchedAllCurrentStapVideos && currentStepCode + 1 < userRequestedStepCode)
                {
                    throw new Exception($"شما تنها امکان دسترسی به ویدیو های دان {currentStepCode + 1} و ما قبل از آن را دارید");
                }
            }


            var videos = await _didarDanContext.Videos.Where(video => video.StepId == stepId && video.IsVisable == true).ToListAsync();
            var watchedVideos = _didarDanContext.AccUserBizDomainVideos
                                                .Where(v => v.AccUserBizDomainId == accUserBizDomainId)
                                                .Select(v => v.VideoId).Intersect(videos.Select(v => v.Id)).ToList();
            foreach (var item in videos)
            {
                var video = new VideoDto
                {
                    Id = item.Id,
                    Title = item.Title,
                    IsPlayed = IsVideoPlayed(item.Id, watchedVideos),
                    Url = item.Url,
                    Thumbnail = item.Thumbnail,
                    Description = item.Description
                };

                videoDto.Add(video);
            }

            return videoDto;
        }

        private bool IsVideoPlayed(Guid videoId, List<Guid> watchedVideos)
        {
            if (watchedVideos.Any())
            {
                return watchedVideos.Any(v => v == videoId);
            }

            else return false;
        }

        private async Task<bool> IsStepIdExist(Guid stepId)
        {
            return await _didarDanContext.Steps.AnyAsync(s => s.Id == stepId);
        }
    }
}
