using System;
using System.Collections.Generic;

namespace Melad.CleanArchitecture.Infrastructure.Models;

public partial class CrmPoll
{
    public Guid Id { get; set; }

    public Guid BizDomainId { get; set; }

    public string Title { get; set; } = null!;

    public string Description { get; set; } = null!;

    public Guid OwnerId { get; set; }

    public DateTime RegisterTime { get; set; }

    public string Questions { get; set; } = null!;

    public bool IsActive { get; set; }

    public bool IsDeleted { get; set; }

    public int Code { get; set; }

    public bool SendAllNotification { get; set; }

    public bool SendMaxScoreNotification { get; set; }

    public bool SendMinScoreNotification { get; set; }

    public int MaxScore { get; set; }

    public int MinScore { get; set; }
}
