using Domain.DidarDan;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure
{
    public class DidarDanDbContext : DbContext
    {
        public DidarDanDbContext(DbContextOptions<DidarDanDbContext> options) : base(options) { }

        public DbSet<Video> Videos { get; set; }
        public DbSet<Step> Steps { get; set; }
        public DbSet<AccUserBizDomainVideo> AccUserBizDomainVideos { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.HasDefaultSchema("DidarDan");
            modelBuilder.Entity<AccUserBizDomainVideo>(v =>
            {
                v.HasKey(v => v.VideoId);
            });
        }
    }
}
