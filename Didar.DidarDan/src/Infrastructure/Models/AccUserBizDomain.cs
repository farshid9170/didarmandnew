using System;
using System.Collections.Generic;

namespace Melad.CleanArchitecture.Infrastructure.Models;

public partial class AccUserBizDomain
{
    public Guid Id { get; set; }

    public Guid UserId { get; set; }

    public Guid BizDomainId { get; set; }

    public string Actions { get; set; } = null!;

    public DateTime RegisterDate { get; set; }

    public DateTime LastUpdateDate { get; set; }

    public string InvitationEmail { get; set; } = null!;

    public string InvitationFirstname { get; set; } = null!;

    public string InvitationLastname { get; set; } = null!;

    public string InvitationMessage { get; set; } = null!;

    public int EarnedCoin { get; set; }

    public int UsedCoin { get; set; }

    public bool IsBusy { get; set; }

    public int Code { get; set; }

    public bool IsDisabled { get; set; }

    public string Settings { get; set; } = null!;

    public DateTime LastAccessTime { get; set; }

    public Guid PermissionId { get; set; }

    public Guid VisibilityId { get; set; }

    public byte[] Rv { get; set; } = null!;

    public virtual AccBizDomain BizDomain { get; set; } = null!;

    public virtual ICollection<Video> Videos { get; set; } = new List<Video>();
}
