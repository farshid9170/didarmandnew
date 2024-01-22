using System;
using System.Collections.Generic;

namespace Melad.CleanArchitecture.Infrastructure.Models;

public partial class SmsUrlResponse
{
    public Guid Id { get; set; }

    public Guid MessageId { get; set; }

    public string Url { get; set; } = null!;

    public byte MaxTryCount { get; set; }

    public byte CurrentTryCount { get; set; }

    public int ResponseStatus { get; set; }

    public string Response { get; set; } = null!;

    public DateTime LastCall { get; set; }

    public bool ReplyResponse { get; set; }

    public virtual LmsMessage Message { get; set; } = null!;
}
