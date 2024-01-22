using System;
using System.Collections.Generic;

namespace Melad.CleanArchitecture.Infrastructure.Models;

public partial class CrmEmailConfig
{
    public Guid Id { get; set; }

    public Guid? BizDomainId { get; set; }

    public Guid? OwnerId { get; set; }

    public string? SenderName { get; set; }

    public DateTime? RegisterTime { get; set; }

    public DateTime? LastCheckedTime { get; set; }

    public bool? IsEnabled { get; set; }

    public string? Settings { get; set; }

    public string? Email { get; set; }

    public string? Password { get; set; }
}
