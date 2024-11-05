using Domain.DidarDan;
using Infrastructure;
using Newtonsoft.Json;

namespace WebApi.Tools
{
    public class DataSeeder
    {
        private readonly DidarDanDbContext _context;

        public DataSeeder(DidarDanDbContext context)
        {
            _context = context;
        }


        public async Task SeedAsync()
        {
            await SeedStepsAsync();
            await SeedٰVideosAsync();
        }
        private async Task SeedStepsAsync()
        {
            if (!_context.Steps.Any())
            {
                using var streamReader = new StreamReader("./Files/steps.json");
                var json = await streamReader.ReadToEndAsync();
                var steps = JsonConvert.DeserializeObject<List<Step>>(json);
                _context.Steps.AddRange(steps);
                await _context.SaveChangesAsync();
            }
        }

        private async Task SeedٰVideosAsync()
        {
            if (!_context.Videos.Any())
            {
                using var streamReader = new StreamReader("./Files/videos.json");
                var json = await streamReader.ReadToEndAsync();
                var videos = JsonConvert.DeserializeObject<List<Video>>(json);
                _context.Videos.AddRange(videos);
                await _context.SaveChangesAsync();
            }
        }
    }
}
