using System;
using System.Collections.Generic;

namespace Melad.CleanArchitecture.Infrastructure.Models;

public partial class PayPayment
{
    public Guid Id { get; set; }

    public int Amount { get; set; }

    public string Title { get; set; } = null!;

    public string Description { get; set; } = null!;

    public DateTime InitialRequestTime { get; set; }

    public DateTime CompletionTime { get; set; }

    public string RequesterApplication { get; set; } = null!;

    public string RedirectUrl { get; set; } = null!;

    public Guid MerchantId { get; set; }

    public string TrackingCode { get; set; } = null!;

    public short Status { get; set; }

    public Guid PaymentGatewayId { get; set; }

    public Guid PayerId { get; set; }

    public bool UsePayerProfileData { get; set; }

    public string PayerFullName { get; set; } = null!;

    public string PayerEmergencyPhone { get; set; } = null!;

    public string PayerEmail { get; set; } = null!;

    public string PayerAddress { get; set; } = null!;

    public string ApplicationData { get; set; } = null!;

    public bool AutoRedirect { get; set; }

    public virtual PayMerchant Merchant { get; set; } = null!;

    public virtual PayPaymentGateway PaymentGateway { get; set; } = null!;
}
