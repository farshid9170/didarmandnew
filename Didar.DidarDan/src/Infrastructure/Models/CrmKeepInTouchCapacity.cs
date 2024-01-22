using System;
using System.Collections.Generic;

namespace Melad.CleanArchitecture.Infrastructure.Models;

public partial class CrmKeepInTouchCapacity
{
    public Guid Id { get; set; }

    public Guid BizdomainId { get; set; }

    public Guid UserId { get; set; }

    public int Capacity { get; set; }

    public bool IsSalesManager { get; set; }

    public string? Email { get; set; }

    public string WorkPhone { get; set; } = null!;

    public string WorkMobile { get; set; } = null!;

    public bool IsSupporter { get; set; }

    public byte UserType { get; set; }

    public bool IsCsmanager { get; set; }
}
