using System;
using System.Collections.Generic;

namespace Melad.CleanArchitecture.Infrastructure.Models;

public partial class FusCommonUser
{
    public Guid Id { get; set; }

    public string UserName { get; set; } = null!;

    public string Password { get; set; } = null!;

    public DateTime RegisterDate { get; set; }

    public DateTime LastLogin { get; set; }

    public int Status { get; set; }

    public string TokenData { get; set; } = null!;

    public string Md5hash { get; set; } = null!;

    public virtual ICollection<FusGroup> Groups { get; set; } = new List<FusGroup>();
}
