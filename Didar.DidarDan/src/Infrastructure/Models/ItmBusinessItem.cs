using System;
using System.Collections.Generic;

namespace Melad.CleanArchitecture.Infrastructure.Models;

public partial class ItmBusinessItem
{
    public Guid Id { get; set; }

    public DateTime StartDate { get; set; }

    public DateTime EndDate { get; set; }

    public byte ServiceType { get; set; }

    public Guid ProvinceId { get; set; }

    public Guid CityId { get; set; }

    public Guid NeighbourhoodId { get; set; }

    public int MainPrice { get; set; }

    public int AlternatePrice { get; set; }

    public int DiscountPrice { get; set; }

    public Guid BrandId { get; set; }

    public string ProductType { get; set; } = null!;

    public byte Condition { get; set; }

    public bool IsLeasable { get; set; }

    public byte ShippingType { get; set; }

    public byte SaleType { get; set; }

    public string Model { get; set; } = null!;

    public string ContactInformation { get; set; } = null!;

    public int TrackingCode { get; set; }

    public string Email { get; set; } = null!;
}
