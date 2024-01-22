using System;
using System.Collections.Generic;

namespace Melad.CleanArchitecture.Infrastructure.Models;

public partial class MsgUserSetting
{
    public Guid UserId { get; set; }

    public string Signature { get; set; } = null!;

    public int PageSize { get; set; }

    public string ForwardEmail { get; set; } = null!;

    public byte ForwardMethod { get; set; }
}
