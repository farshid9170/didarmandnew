using System;
using System.Collections.Generic;

namespace Melad.CleanArchitecture.Infrastructure.Models;

public partial class CrmKeepInTouchRule
{
    public Guid Id { get; set; }

    public byte Criteria { get; set; }

    public int Delay { get; set; }

    public int Time { get; set; }

    public byte Action { get; set; }

    public string Data { get; set; } = null!;

    public DateTime LastInvokeTime { get; set; }

    public bool IsDisabled { get; set; }
}
