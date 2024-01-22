using System;
using System.Collections.Generic;

namespace Melad.CleanArchitecture.Infrastructure.Models;

public partial class BrcItem
{
    public Guid Id { get; set; }

    public string? PostalCode { get; set; }

    public string? AreaCode { get; set; }

    public Guid? ProvinceId { get; set; }

    public Guid? CityId { get; set; }

    public string? GeneralField1 { get; set; }

    public string? GeneralField2 { get; set; }

    public Guid? NeighbourhoodId { get; set; }

    public DateTime? CreationDate { get; set; }

    public string? ExtraPicture { get; set; }

    public float? Longitude { get; set; }

    public float? Latitude { get; set; }

    public Guid? BranchTypeId { get; set; }

    public bool? ShowOnMap { get; set; }

    public int? MinZoomLevelVisibility { get; set; }

    public virtual ICollection<BrcLocalizedItem> BrcLocalizedItems { get; set; } = new List<BrcLocalizedItem>();
}
