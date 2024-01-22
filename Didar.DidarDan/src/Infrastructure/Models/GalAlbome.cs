using System;
using System.Collections.Generic;

namespace Melad.CleanArchitecture.Infrastructure.Models;

public partial class GalAlbome
{
    public Guid Id { get; set; }

    public int CoverType { get; set; }

    public string Cover { get; set; } = null!;

    public virtual ICollection<GalLocalizedAlbome> GalLocalizedAlbomes { get; set; } = new List<GalLocalizedAlbome>();

    public virtual ICollection<GalMedium> GalMedia { get; set; } = new List<GalMedium>();
}
