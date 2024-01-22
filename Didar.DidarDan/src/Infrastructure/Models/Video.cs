using Didar.Common.Infra.Domains;
using System;
using System.Collections.Generic;

namespace Melad.CleanArchitecture.Infrastructure.Models;

public partial class Video
{
    public int Id { get; set; }
    public string Url { get; set; } = null!;
    public int Rate { get; set; }
    // public virtual ICollection<AccUserBizDomain> AccUserBizDomains { get; set; } = new List<AccUserBizDomain>();
}
