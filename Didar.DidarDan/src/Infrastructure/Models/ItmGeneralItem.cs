using System;
using System.Collections.Generic;

namespace Melad.CleanArchitecture.Infrastructure.Models;

public partial class ItmGeneralItem
{
    public Guid Id { get; set; }

    public long Code { get; set; }

    public Guid SubsystemId { get; set; }

    public Guid TypeId { get; set; }

    public DateTime RegisterTime { get; set; }

    public DateTime LastUpdateTime { get; set; }

    public string PictureUrl { get; set; } = null!;

    public bool HasPicture { get; set; }

    public bool IsSearchable { get; set; }

    public string Parameters { get; set; } = null!;

    public int ListViewCount { get; set; }

    public int DetailViewCount { get; set; }

    public Guid OwnerId { get; set; }

    public float Rank { get; set; }

    public bool IsPublicVisible { get; set; }

    public string CustomType { get; set; } = null!;

    public bool IsDeleted { get; set; }

    public int CustomStatus { get; set; }

    public Guid UpdaterId { get; set; }

    public virtual ItmContentItem? ItmContentItem { get; set; }

    public virtual ICollection<ItmGeneralItemLocalized> ItmGeneralItemLocalizeds { get; set; } = new List<ItmGeneralItemLocalized>();
}
