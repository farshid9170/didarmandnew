using System;
using System.Collections.Generic;

namespace Melad.CleanArchitecture.Infrastructure.Models;

public partial class LmsLog
{
    public Guid Id { get; set; }

    public DateTime Time { get; set; }

    public long ReceiverId { get; set; }

    public int SendingStatus { get; set; }

    public string MetaData { get; set; } = null!;

    public virtual LmsReceiver Receiver { get; set; } = null!;
}
