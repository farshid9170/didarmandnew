using System;
using System.Collections.Generic;

namespace Melad.CleanArchitecture.Infrastructure.Models;

public partial class LmsBounceMail
{
    public string Email { get; set; } = null!;

    public int OccurrenceCount { get; set; }

    public byte Type { get; set; }

    public DateTime RegisterTime { get; set; }
}
