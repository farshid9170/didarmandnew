using System;
using System.Collections.Generic;

namespace Melad.CleanArchitecture.Infrastructure.Models;

public partial class TempEmailsDailyWeekly
{
    public Guid Id { get; set; }

    public string? TypeName { get; set; }

    public bool Success { get; set; }

    public string? Message { get; set; }

    public int Status { get; set; }

    public string? ReceiverEmailAddress { get; set; }

    public DateTime SendDate { get; set; }
}
