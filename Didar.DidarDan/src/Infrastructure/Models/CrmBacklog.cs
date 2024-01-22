using System;
using System.Collections.Generic;

namespace Melad.CleanArchitecture.Infrastructure.Models;

public partial class CrmBacklog
{
    public Guid Id { get; set; }

    public Guid BizDomainId { get; set; }

    public Guid UserId { get; set; }

    public string Title { get; set; } = null!;

    public string Description { get; set; } = null!;

    public bool IsDeleted { get; set; }

    public bool IsHidden { get; set; }

    public bool IsUserVisible { get; set; }

    public int Sprint { get; set; }

    public short Status { get; set; }

    public DateTime RegisterTime { get; set; }

    public DateTime DoneDate { get; set; }

    public short Type { get; set; }

    public string Images { get; set; } = null!;

    public string PublishImage { get; set; } = null!;

    public string PublishNote { get; set; } = null!;

    public string Version { get; set; } = null!;

    public string? RejectionNote { get; set; }
}
