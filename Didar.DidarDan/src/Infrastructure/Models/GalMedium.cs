using System;
using System.Collections.Generic;

namespace Melad.CleanArchitecture.Infrastructure.Models;

public partial class GalMedium
{
    public Guid Id { get; set; }

    public Guid AlbomeId { get; set; }

    public byte MediaType { get; set; }

    public string SourceUrl { get; set; } = null!;

    public string FileName { get; set; } = null!;

    public virtual GalAlbome Albome { get; set; } = null!;

    public virtual ICollection<GalLocalizedMedium> GalLocalizedMedia { get; set; } = new List<GalLocalizedMedium>();
}
