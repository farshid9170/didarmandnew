using Didar.Common.Infra.GenericRepository;
using Didar.Common.WebFramework.LifetimeInterfaces;
using Melad.CleanArchitecture.Infrastructure.Models;
using Melad.Common.Infra.SqlServer.GenericRepository;

namespace Melad.CleanArchitecture.Application.Features.Videos.Repositories;

public interface IVideoRepository// : IRepository<Video>
{

}

public class VideoRepository //: Repository<Video>, IVideoRepository, IScopedDependency
{
  //  public VideoRepository(IDbContextCore dbContextCore) : base(dbContextCore)
   // {
   // }
}