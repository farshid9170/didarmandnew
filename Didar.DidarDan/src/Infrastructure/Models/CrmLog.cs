using System;
using System.Collections.Generic;

namespace Melad.CleanArchitecture.Infrastructure.Models;

public partial class CrmLog
{
    public Guid Id { get; set; }

    public Guid BizdomainId { get; set; }

    public DateTime RegisterTime { get; set; }

    public string Type { get; set; } = null!;

    public string Title { get; set; } = null!;

    public string Body { get; set; } = null!;

    public Guid SessionId { get; set; }

    public Guid UserId { get; set; }

    public Guid ApiKeyId { get; set; }

    public Guid ContactId { get; set; }

    public Guid DealId { get; set; }

    public Guid CaseId { get; set; }

    public Guid ActivityId { get; set; }

    public string Ip { get; set; } = null!;

    public string UserAgent { get; set; } = null!;

    public bool IsFailed { get; set; }

    public string Message { get; set; } = null!;

    public Guid CompanyId { get; set; }

    public bool IsAppLog { get; set; }
}
