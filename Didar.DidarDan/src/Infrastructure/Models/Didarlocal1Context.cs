using System;
using System.Collections.Generic;
using Didar.Common.Infra.GenericRepository;
using Didar.Common.Infra.SqlServer.Context;
using Didar.Common.WebFramework.LifetimeInterfaces;
using Microsoft.EntityFrameworkCore;

namespace Melad.CleanArchitecture.Infrastructure.Models;

public partial class Didarlocal1Context : DbContext
{
    public Didarlocal1Context()
    {
    }

    public Didarlocal1Context(DbContextOptions<Didarlocal1Context> options)
        : base(options)
    {
    }

    public virtual DbSet<AccBilling> AccBillings { get; set; }

    public virtual DbSet<AccBillingLog> AccBillingLogs { get; set; }

    public virtual DbSet<AccBizDomain> AccBizDomains { get; set; }

    public virtual DbSet<AccBoughtCreditPackage> AccBoughtCreditPackages { get; set; }

    public virtual DbSet<AccCurrentPayment> AccCurrentPayments { get; set; }

    public virtual DbSet<AccGameAction> AccGameActions { get; set; }

    public virtual DbSet<AccGameUserAction> AccGameUserActions { get; set; }

    public virtual DbSet<AccGameUserBadge> AccGameUserBadges { get; set; }

    public virtual DbSet<AccLastUserSelection> AccLastUserSelections { get; set; }

    public virtual DbSet<AccSecurityRequest> AccSecurityRequests { get; set; }

    public virtual DbSet<AccUserBizDomain> AccUserBizDomains { get; set; }

    public virtual DbSet<AccWorkGroup> AccWorkGroups { get; set; }

    public virtual DbSet<AccWorkGroupUser> AccWorkGroupUsers { get; set; }

    public virtual DbSet<AccountingFieldMapping> AccountingFieldMappings { get; set; }

    public virtual DbSet<AdcConversionEntry> AdcConversionEntries { get; set; }

    public virtual DbSet<AdcGlossary> AdcGlossaries { get; set; }

    public virtual DbSet<AdcMilestone> AdcMilestones { get; set; }

    public virtual DbSet<AtcItem> AtcItems { get; set; }

    public virtual DbSet<AtcLocalizedItem> AtcLocalizedItems { get; set; }

    public virtual DbSet<BdtDataType> BdtDataTypes { get; set; }

    public virtual DbSet<BdtDataValue> BdtDataValues { get; set; }

    public virtual DbSet<BdtLocalizedDataType> BdtLocalizedDataTypes { get; set; }

    public virtual DbSet<BdtLocalizedDataValue> BdtLocalizedDataValues { get; set; }

    public virtual DbSet<BizDomainEventLog> BizDomainEventLogs { get; set; }

    public virtual DbSet<BizDomainInformation> BizDomainInformations { get; set; }

    public virtual DbSet<BizDomainLog> BizDomainLogs { get; set; }

    public virtual DbSet<BizdomainProvider> BizdomainProviders { get; set; }

    public virtual DbSet<BnkCurrencyItem> BnkCurrencyItems { get; set; }

    public virtual DbSet<BnkCurrencyRateHistory> BnkCurrencyRateHistories { get; set; }

    public virtual DbSet<BnkInterest> BnkInterests { get; set; }

    public virtual DbSet<BnkLoan> BnkLoans { get; set; }

    public virtual DbSet<BrcItem> BrcItems { get; set; }

    public virtual DbSet<BrcLocalizedItem> BrcLocalizedItems { get; set; }

    public virtual DbSet<Campaign> Campaigns { get; set; }

    public virtual DbSet<Category> Categories { get; set; }

    public virtual DbSet<CcmCacheConfiguration> CcmCacheConfigurations { get; set; }

    public virtual DbSet<CfgConfiguration> CfgConfigurations { get; set; }

    public virtual DbSet<CfgConfigurationKey> CfgConfigurationKeys { get; set; }

    public virtual DbSet<CfgLocalizedConfiguration> CfgLocalizedConfigurations { get; set; }

    public virtual DbSet<CfgLocalizedConfigurationValue> CfgLocalizedConfigurationValues { get; set; }

    public virtual DbSet<ChtSession> ChtSessions { get; set; }

    public virtual DbSet<ChtUserSetting> ChtUserSettings { get; set; }

    public virtual DbSet<CmtComment> CmtComments { get; set; }

    public virtual DbSet<CmtCommentItemSetting> CmtCommentItemSettings { get; set; }

    public virtual DbSet<CnmEmailCollector> CnmEmailCollectors { get; set; }

    public virtual DbSet<CnmStockIndex> CnmStockIndices { get; set; }

    public virtual DbSet<CnmSurvey> CnmSurveys { get; set; }

    public virtual DbSet<CnmSymbol> CnmSymbols { get; set; }

    public virtual DbSet<CntContact> CntContacts { get; set; }

    public virtual DbSet<CntContactStatus> CntContactStatuses { get; set; }

    public virtual DbSet<CntCustomView> CntCustomViews { get; set; }

    public virtual DbSet<CntImportJob> CntImportJobs { get; set; }

    public virtual DbSet<CntImportJobDatum> CntImportJobData { get; set; }

    public virtual DbSet<CntSource> CntSources { get; set; }

    public virtual DbSet<CntSourceCost> CntSourceCosts { get; set; }

    public virtual DbSet<CntSubscribeFormSetting> CntSubscribeFormSettings { get; set; }

    public virtual DbSet<ContactThirdPartyMapping> ContactThirdPartyMappings { get; set; }

    public virtual DbSet<CrmActivity> CrmActivities { get; set; }

    public virtual DbSet<CrmActivityAttachment> CrmActivityAttachments { get; set; }

    public virtual DbSet<CrmActivityComment> CrmActivityComments { get; set; }

    public virtual DbSet<CrmActivityContact> CrmActivityContacts { get; set; }

    public virtual DbSet<CrmActivityNotify> CrmActivityNotifies { get; set; }

    public virtual DbSet<CrmActivityTag> CrmActivityTags { get; set; }

    public virtual DbSet<CrmActivityType> CrmActivityTypes { get; set; }

    public virtual DbSet<CrmActivityUser> CrmActivityUsers { get; set; }

    public virtual DbSet<CrmAffiliatePartner> CrmAffiliatePartners { get; set; }

    public virtual DbSet<CrmAffiliatePayment> CrmAffiliatePayments { get; set; }

    public virtual DbSet<CrmAffiliatePaymentAttachment> CrmAffiliatePaymentAttachments { get; set; }

    public virtual DbSet<CrmBacklog> CrmBacklogs { get; set; }

    public virtual DbSet<CrmBacklogComment> CrmBacklogComments { get; set; }

    public virtual DbSet<CrmBacklogScore> CrmBacklogScores { get; set; }

    public virtual DbSet<CrmCallLog> CrmCallLogs { get; set; }

    public virtual DbSet<CrmCase> CrmCases { get; set; }

    public virtual DbSet<CrmCaseCategory> CrmCaseCategories { get; set; }

    public virtual DbSet<CrmCaseUser> CrmCaseUsers { get; set; }

    public virtual DbSet<CrmContactFilter> CrmContactFilters { get; set; }

    public virtual DbSet<CrmContactPoll> CrmContactPolls { get; set; }

    public virtual DbSet<CrmContactPollAnswer> CrmContactPollAnswers { get; set; }

    public virtual DbSet<CrmContactProduct> CrmContactProducts { get; set; }

    public virtual DbSet<CrmCurrency> CrmCurrencies { get; set; }

    public virtual DbSet<CrmCurrencyLog> CrmCurrencyLogs { get; set; }

    public virtual DbSet<CrmDeal> CrmDeals { get; set; }

    public virtual DbSet<CrmDealCategory> CrmDealCategories { get; set; }

    public virtual DbSet<CrmDealPipelineStageLog> CrmDealPipelineStageLogs { get; set; }

    public virtual DbSet<CrmDealProduct> CrmDealProducts { get; set; }

    public virtual DbSet<CrmDealRelated> CrmDealRelateds { get; set; }

    public virtual DbSet<CrmDiscount> CrmDiscounts { get; set; }

    public virtual DbSet<CrmEmailConfig> CrmEmailConfigs { get; set; }

    public virtual DbSet<CrmExport> CrmExports { get; set; }

    public virtual DbSet<CrmExportItem> CrmExportItems { get; set; }

    public virtual DbSet<CrmExternalSignup> CrmExternalSignups { get; set; }

    public virtual DbSet<CrmFeedBack> CrmFeedBacks { get; set; }

    public virtual DbSet<CrmFullContact> CrmFullContacts { get; set; }

    public virtual DbSet<CrmImport> CrmImports { get; set; }

    public virtual DbSet<CrmImportItem> CrmImportItems { get; set; }

    public virtual DbSet<CrmImportPricingInfo> CrmImportPricingInfos { get; set; }

    public virtual DbSet<CrmInvoice> CrmInvoices { get; set; }

    public virtual DbSet<CrmInvoiceImportJob> CrmInvoiceImportJobs { get; set; }

    public virtual DbSet<CrmInvoiceImportJobDatum> CrmInvoiceImportJobData { get; set; }

    public virtual DbSet<CrmInvoiceItem> CrmInvoiceItems { get; set; }

    public virtual DbSet<CrmKeepInTouchCapacity> CrmKeepInTouchCapacities { get; set; }

    public virtual DbSet<CrmKeepInTouchRule> CrmKeepInTouchRules { get; set; }

    public virtual DbSet<CrmLabel> CrmLabels { get; set; }

    public virtual DbSet<CrmLastViewed> CrmLastVieweds { get; set; }

    public virtual DbSet<CrmLog> CrmLogs { get; set; }

    public virtual DbSet<CrmLostReason> CrmLostReasons { get; set; }

    public virtual DbSet<CrmManagerQuote> CrmManagerQuotes { get; set; }

    public virtual DbSet<CrmManagerQuoteReceiver> CrmManagerQuoteReceivers { get; set; }

    public virtual DbSet<CrmNoteTag> CrmNoteTags { get; set; }

    public virtual DbSet<CrmNp> CrmNps { get; set; }

    public virtual DbSet<CrmPayment> CrmPayments { get; set; }

    public virtual DbSet<CrmPermission> CrmPermissions { get; set; }

    public virtual DbSet<CrmPipeline> CrmPipelines { get; set; }

    public virtual DbSet<CrmPipelineStage> CrmPipelineStages { get; set; }

    public virtual DbSet<CrmPoll> CrmPolls { get; set; }

    public virtual DbSet<CrmProduct> CrmProducts { get; set; }

    public virtual DbSet<CrmProductCategory> CrmProductCategories { get; set; }

    public virtual DbSet<CrmProductImportJob> CrmProductImportJobs { get; set; }

    public virtual DbSet<CrmProductImportJobDatum> CrmProductImportJobData { get; set; }

    public virtual DbSet<CrmProductPrice> CrmProductPrices { get; set; }

    public virtual DbSet<CrmProductVariant> CrmProductVariants { get; set; }

    public virtual DbSet<CrmPush> CrmPushes { get; set; }

    public virtual DbSet<CrmSaleTarget> CrmSaleTargets { get; set; }

    public virtual DbSet<CrmSegment> CrmSegments { get; set; }

    public virtual DbSet<CrmSourceType> CrmSourceTypes { get; set; }

    public virtual DbSet<CrmTag> CrmTags { get; set; }

    public virtual DbSet<CrmTeam> CrmTeams { get; set; }

    public virtual DbSet<CrmTeamMember> CrmTeamMembers { get; set; }

    public virtual DbSet<CrmTicket> CrmTickets { get; set; }

    public virtual DbSet<CrmTicketGroup> CrmTicketGroups { get; set; }

    public virtual DbSet<CrmUsedDiscount> CrmUsedDiscounts { get; set; }

    public virtual DbSet<CrmUserFeedBack> CrmUserFeedBacks { get; set; }

    public virtual DbSet<CrmVariantPrice> CrmVariantPrices { get; set; }

    public virtual DbSet<CrmVisibility> CrmVisibilities { get; set; }

    public virtual DbSet<CrmWebForm> CrmWebForms { get; set; }

    public virtual DbSet<CrmWebFormOwner> CrmWebFormOwners { get; set; }

    public virtual DbSet<CrmWiki> CrmWikis { get; set; }

    public virtual DbSet<CtCategory> CtCategories { get; set; }

    public virtual DbSet<CtCategoryMapping> CtCategoryMappings { get; set; }

    public virtual DbSet<CtLocalizedCategory> CtLocalizedCategories { get; set; }

    public virtual DbSet<CtObjectCategory> CtObjectCategories { get; set; }

    public virtual DbSet<CtfCustomField> CtfCustomFields { get; set; }

    public virtual DbSet<CtfCustomFieldValue> CtfCustomFieldValues { get; set; }

    public virtual DbSet<Deal> Deals { get; set; }

    public virtual DbSet<DidarFile> DidarFiles { get; set; }

    public virtual DbSet<DidarLog> DidarLogs { get; set; }

    public virtual DbSet<DplContent> DplContents { get; set; }

    public virtual DbSet<DplContentLocalization> DplContentLocalizations { get; set; }

    public virtual DbSet<DplContentSetting> DplContentSettings { get; set; }

    public virtual DbSet<DplSubsystem> DplSubsystems { get; set; }

    public virtual DbSet<DplSubsystemLocalization> DplSubsystemLocalizations { get; set; }

    public virtual DbSet<DplSubsystemSetting> DplSubsystemSettings { get; set; }

    public virtual DbSet<DynamicMessage> DynamicMessages { get; set; }

    public virtual DbSet<FaqItem> FaqItems { get; set; }

    public virtual DbSet<FaqLocalizedItem> FaqLocalizedItems { get; set; }

    public virtual DbSet<FusCommonUser> FusCommonUsers { get; set; }

    public virtual DbSet<FusGroup> FusGroups { get; set; }

    public virtual DbSet<GalAlbome> GalAlbomes { get; set; }

    public virtual DbSet<GalLocalizedAlbome> GalLocalizedAlbomes { get; set; }

    public virtual DbSet<GalLocalizedMedium> GalLocalizedMedia { get; set; }

    public virtual DbSet<GalMedium> GalMedia { get; set; }

    public virtual DbSet<Importsampletable> Importsampletables { get; set; }

    public virtual DbSet<Inbox> Inboxes { get; set; }

    public virtual DbSet<InvInvoice> InvInvoices { get; set; }

    public virtual DbSet<InvInvoiceItem> InvInvoiceItems { get; set; }

    public virtual DbSet<InvoiceRequest> InvoiceRequests { get; set; }

    public virtual DbSet<InvoiceSummary> InvoiceSummaries { get; set; }

    public virtual DbSet<ItmBusinessItem> ItmBusinessItems { get; set; }

    public virtual DbSet<ItmContentItem> ItmContentItems { get; set; }

    public virtual DbSet<ItmEditHistory> ItmEditHistories { get; set; }

    public virtual DbSet<ItmExtendedSubsystem> ItmExtendedSubsystems { get; set; }

    public virtual DbSet<ItmGeneralItem> ItmGeneralItems { get; set; }

    public virtual DbSet<ItmGeneralItemLocalized> ItmGeneralItemLocalizeds { get; set; }

    public virtual DbSet<ItmGiftItem> ItmGiftItems { get; set; }

    public virtual DbSet<ItmItemReferrerKeyword> ItmItemReferrerKeywords { get; set; }

    public virtual DbSet<ItmLastVisitedItem> ItmLastVisitedItems { get; set; }

    public virtual DbSet<ItmReferrerKeyword> ItmReferrerKeywords { get; set; }

    public virtual DbSet<ItmTypeMetaDatum> ItmTypeMetaData { get; set; }

    public virtual DbSet<LblLabel> LblLabels { get; set; }

    public virtual DbSet<LblLabelObject> LblLabelObjects { get; set; }

    public virtual DbSet<LblUserLabelSetting> LblUserLabelSettings { get; set; }

    public virtual DbSet<LckLock> LckLocks { get; set; }

    public virtual DbSet<LctCatalog> LctCatalogs { get; set; }

    public virtual DbSet<LlkLink> LlkLinks { get; set; }

    public virtual DbSet<LlkLinkEditList> LlkLinkEditLists { get; set; }

    public virtual DbSet<LlkLinkReport> LlkLinkReports { get; set; }

    public virtual DbSet<LmsBlockedNumbersOld> LmsBlockedNumbersOlds { get; set; }

    public virtual DbSet<LmsBounceMail> LmsBounceMails { get; set; }

    public virtual DbSet<LmsLog> LmsLogs { get; set; }

    public virtual DbSet<LmsMessage> LmsMessages { get; set; }

    public virtual DbSet<LmsReceiver> LmsReceivers { get; set; }

    public virtual DbSet<LocCustomField> LocCustomFields { get; set; }

    public virtual DbSet<LocCustomFieldValue> LocCustomFieldValues { get; set; }

    public virtual DbSet<LogEntry> LogEntries { get; set; }

    public virtual DbSet<MsgBasicXmldatum> MsgBasicXmldata { get; set; }

    public virtual DbSet<MsgContact> MsgContacts { get; set; }

    public virtual DbSet<MsgLabel> MsgLabels { get; set; }

    public virtual DbSet<MsgMessage> MsgMessages { get; set; }

    public virtual DbSet<MsgMessageDatum> MsgMessageData { get; set; }

    public virtual DbSet<MsgUserSetting> MsgUserSettings { get; set; }

    public virtual DbSet<NtfNotification> NtfNotifications { get; set; }

    public virtual DbSet<NtfNotificationType> NtfNotificationTypes { get; set; }

    public virtual DbSet<NtfUserNotificationSetting> NtfUserNotificationSettings { get; set; }

    public virtual DbSet<NtflocalizedNotificationType> NtflocalizedNotificationTypes { get; set; }

    public virtual DbSet<NwsItem> NwsItems { get; set; }

    public virtual DbSet<NwsLocalizedItem> NwsLocalizedItems { get; set; }

    public virtual DbSet<OcaActivity> OcaActivities { get; set; }

    public virtual DbSet<OcaAttachment> OcaAttachments { get; set; }

    public virtual DbSet<OcaContact> OcaContacts { get; set; }

    public virtual DbSet<OcaContactsComment> OcaContactsComments { get; set; }

    public virtual DbSet<OcaGroup> OcaGroups { get; set; }

    public virtual DbSet<OcaGroupMembership> OcaGroupMemberships { get; set; }

    public virtual DbSet<OcaLocalizedGroup> OcaLocalizedGroups { get; set; }

    public virtual DbSet<PayMerchant> PayMerchants { get; set; }

    public virtual DbSet<PayMerchantLocalize> PayMerchantLocalizes { get; set; }

    public virtual DbSet<PayPayment> PayPayments { get; set; }

    public virtual DbSet<PayPaymentGateway> PayPaymentGateways { get; set; }

    public virtual DbSet<PaymentInstallment> PaymentInstallments { get; set; }

    public virtual DbSet<PaymentInstallmentSchedule> PaymentInstallmentSchedules { get; set; }

    public virtual DbSet<PendingConfirmationLmsMessage> PendingConfirmationLmsMessages { get; set; }

    public virtual DbSet<PgwManualMerchantDatum> PgwManualMerchantData { get; set; }

    public virtual DbSet<PgwManualPayment> PgwManualPayments { get; set; }

    public virtual DbSet<PgwMellatMerchant> PgwMellatMerchants { get; set; }

    public virtual DbSet<PgwMellatPayment> PgwMellatPayments { get; set; }

    public virtual DbSet<PgwSamanMerchantDatum> PgwSamanMerchantData { get; set; }

    public virtual DbSet<PgwSamanPayment> PgwSamanPayments { get; set; }

    public virtual DbSet<PrmbasicXmlDatum> PrmbasicXmlData { get; set; }

    public virtual DbSet<PrmlocalizeProperty> PrmlocalizeProperties { get; set; }

    public virtual DbSet<Prmproperty> Prmproperties { get; set; }

    public virtual DbSet<PrmpropertyValue> PrmpropertyValues { get; set; }

    public virtual DbSet<Prmshortcut> Prmshortcuts { get; set; }

    public virtual DbSet<Prmuser> Prmusers { get; set; }

    public virtual DbSet<ProviderNumber> ProviderNumbers { get; set; }

    public virtual DbSet<QlQitem> QlQitems { get; set; }

    public virtual DbSet<QlQuickList> QlQuickLists { get; set; }

    public virtual DbSet<RltRelatedItem> RltRelatedItems { get; set; }

    public virtual DbSet<Rule> Rules { get; set; }

    public virtual DbSet<SalesDiscountType> SalesDiscountTypes { get; set; }

    public virtual DbSet<ScdScheduleInstance> ScdScheduleInstances { get; set; }

    public virtual DbSet<ScdScheduleLog> ScdScheduleLogs { get; set; }

    public virtual DbSet<ScdScheduleType> ScdScheduleTypes { get; set; }

    public virtual DbSet<ScmGroupRoleScope> ScmGroupRoleScopes { get; set; }

    public virtual DbSet<ScmRole> ScmRoles { get; set; }

    public virtual DbSet<ScmScope> ScmScopes { get; set; }

    public virtual DbSet<ScmUserRoleScope> ScmUserRoleScopes { get; set; }

    public virtual DbSet<SecAccessRight> SecAccessRights { get; set; }

    public virtual DbSet<SecAction> SecActions { get; set; }

    public virtual DbSet<SecApiKey> SecApiKeys { get; set; }

    public virtual DbSet<SecContext> SecContexts { get; set; }

    public virtual DbSet<SecObjectScope> SecObjectScopes { get; set; }

    public virtual DbSet<SecRole> SecRoles { get; set; }

    public virtual DbSet<SecScope> SecScopes { get; set; }

    public virtual DbSet<SecUserScopeRole> SecUserScopeRoles { get; set; }

    public virtual DbSet<SmArchivedConfiguration> SmArchivedConfigurations { get; set; }

    public virtual DbSet<SmsBlockedNumber> SmsBlockedNumbers { get; set; }

    public virtual DbSet<SmsLog> SmsLogs { get; set; }

    public virtual DbSet<SmsNumber> SmsNumbers { get; set; }

    public virtual DbSet<SmsQueue> SmsQueues { get; set; }

    public virtual DbSet<SmsQuote> SmsQuotes { get; set; }

    public virtual DbSet<SmsReceiver> SmsReceivers { get; set; }

    public virtual DbSet<SmsRule> SmsRules { get; set; }

    public virtual DbSet<SmsTestNumberHistory> SmsTestNumberHistories { get; set; }

    public virtual DbSet<SmsUrlResponse> SmsUrlResponses { get; set; }

    public virtual DbSet<SsoLog> SsoLogs { get; set; }

    public virtual DbSet<SsoSession> SsoSessions { get; set; }

    public virtual DbSet<StcLocalizedStaticContentField> StcLocalizedStaticContentFields { get; set; }

    public virtual DbSet<StcStaticContent> StcStaticContents { get; set; }

    public virtual DbSet<SvcPackage> SvcPackages { get; set; }

    public virtual DbSet<SvcPackageService> SvcPackageServices { get; set; }

    public virtual DbSet<SvcService> SvcServices { get; set; }

    public virtual DbSet<SvcUserBoughtService> SvcUserBoughtServices { get; set; }

    public virtual DbSet<SvtResult> SvtResults { get; set; }

    public virtual DbSet<SvtSelectedChoice> SvtSelectedChoices { get; set; }

    public virtual DbSet<SvtlocalizedChoice> SvtlocalizedChoices { get; set; }

    public virtual DbSet<SvtlocalizedVote> SvtlocalizedVotes { get; set; }

    public virtual DbSet<Svtvote> Svtvotes { get; set; }

    public virtual DbSet<TagItemsTag> TagItemsTags { get; set; }

    public virtual DbSet<TagTag> TagTags { get; set; }

    public virtual DbSet<Target> Targets { get; set; }

    public virtual DbSet<TempEmailsDailyWeekly> TempEmailsDailyWeeklies { get; set; }

    public virtual DbSet<Ticket> Tickets { get; set; }

    public virtual DbSet<Ticketing> Ticketings { get; set; }

    public virtual DbSet<TicketingAttachment> TicketingAttachments { get; set; }

    public virtual DbSet<TicketingLog> TicketingLogs { get; set; }

    public virtual DbSet<UimShortUrl> UimShortUrls { get; set; }

    public virtual DbSet<UimSiteMap> UimSiteMaps { get; set; }

    public virtual DbSet<UimUrl> UimUrls { get; set; }

    public virtual DbSet<Uimdomain> Uimdomains { get; set; }

    public virtual DbSet<UimdomainAlias> UimdomainAliases { get; set; }

    public virtual DbSet<UimmenuXml> UimmenuXmls { get; set; }

    public virtual DbSet<UimportalDataXml> UimportalDataXmls { get; set; }

    public virtual DbSet<Uimsite> Uimsites { get; set; }

    public virtual DbSet<UimuserMenu> UimuserMenus { get; set; }

    public virtual DbSet<UimuserMenuItem> UimuserMenuItems { get; set; }

    public virtual DbSet<UpmTemplate> UpmTemplates { get; set; }

    public virtual DbSet<UpmTemplateType> UpmTemplateTypes { get; set; }

    public virtual DbSet<Video> Videos { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Server=.\\MSSQLSERVER01;Database=didarlocal1;TrustServerCertificate=True;Integrated Security=true");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<AccBilling>(entity =>
        {
            entity.ToTable("accBilling");

            entity.HasIndex(e => new { e.BizDomainId, e.TimeStamp, e.PriceKey }, "IX_accBilling_BizDomainId_TimeStamp_PriceKey").HasFillFactor(80);

            entity.HasIndex(e => e.PriceUnitValue, "IX_accBilling_PriceUnitValue").HasFillFactor(80);

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.PriceKey).HasMaxLength(50);
            entity.Property(e => e.TotalValue).HasComputedColumnSql("([PriceUnitValue]*[Count])", true);

            entity.HasOne(d => d.BizDomain).WithMany(p => p.AccBillings)
                .HasForeignKey(d => d.BizDomainId)
                .HasConstraintName("FK_accBilling_BizDomain");
        });

        modelBuilder.Entity<AccBillingLog>(entity =>
        {
            entity.ToTable("accBillingLog");

            entity.Property(e => e.Id)
                .HasDefaultValueSql("(newid())")
                .HasColumnName("_Id");
            entity.Property(e => e.Id1).HasColumnName("Id");
            entity.Property(e => e.PriceKey).HasMaxLength(50);
            entity.Property(e => e.TimeStamp).HasColumnType("datetime");
        });

        modelBuilder.Entity<AccBizDomain>(entity =>
        {
            entity.ToTable("accBizDomain");

            entity.HasIndex(e => e.AffiliateId, "IX_accBizDomain_AffiliateId").HasFillFactor(80);

            entity.HasIndex(e => e.ApiKey, "IX_accBizDomain_ApiKey").HasFillFactor(80);

            entity.HasIndex(e => e.ArmitisOwnerId, "IX_accBizDomain_ArmitisOwnerId").HasFillFactor(80);

            entity.HasIndex(e => e.ExpirationDate, "IX_accBizDomain_ExpirationDate").HasFillFactor(80);

            entity.HasIndex(e => e.IsDisabled, "IX_accBizDomain_IsDisabled").HasFillFactor(80);

            entity.HasIndex(e => e.Name, "IX_accBizDomain_Name")
                .IsUnique()
                .HasFillFactor(80);

            entity.HasIndex(e => e.PaidPrice, "IX_accBizDomain_PaidPrice").HasFillFactor(80);

            entity.HasIndex(e => e.RegisterTime, "IX_accBizDomain_RegisterTime").HasFillFactor(80);

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.ApiKey).HasDefaultValueSql("(newid())");
            entity.Property(e => e.ArmitisComments)
                .HasMaxLength(3000)
                .HasDefaultValue("[]");
            entity.Property(e => e.ArmitisOwnerCsid).HasColumnName("ArmitisOwnerCSId");
            entity.Property(e => e.BlockMessage).HasMaxLength(100);
            entity.Property(e => e.Campaign)
                .HasMaxLength(300)
                .HasDefaultValue("");
            entity.Property(e => e.Channel)
                .HasMaxLength(300)
                .HasDefaultValue("");
            entity.Property(e => e.ContactPointId).HasDefaultValue(-1);
            entity.Property(e => e.Content)
                .HasMaxLength(300)
                .HasDefaultValue("");
            entity.Property(e => e.Csstatus).HasColumnName("CSStatus");
            entity.Property(e => e.Cta)
                .HasMaxLength(300)
                .HasDefaultValue("");
            entity.Property(e => e.CustomerType).HasDefaultValue((short)1);
            entity.Property(e => e.Description).HasMaxLength(500);
            entity.Property(e => e.DeviceTypeName).HasMaxLength(20);
            entity.Property(e => e.ExpirationDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.InvoiceInfo)
                .HasMaxLength(1000)
                .HasDefaultValue("{}");
            entity.Property(e => e.InvoiceInfoCanEdit).HasDefaultValue(true);
            entity.Property(e => e.IsDirectVisitor).HasComputedColumnSql("(case when [AffiliateId]='00000000-0000-0000-0000-000000000000' AND [Source]='' then (1) else (0) end)", true);
            entity.Property(e => e.LandUrl).HasMaxLength(150);
            entity.Property(e => e.LastAccessTime)
                .HasDefaultValue(new DateTime(2621, 3, 21, 0, 0, 0, 0, DateTimeKind.Unspecified))
                .HasColumnType("datetime");
            entity.Property(e => e.LastRenewalDays).HasDefaultValue(1);
            entity.Property(e => e.Logo).HasMaxLength(50);
            entity.Property(e => e.MaxUserCount).HasDefaultValue(1);
            entity.Property(e => e.Medium)
                .HasMaxLength(300)
                .HasDefaultValue("");
            entity.Property(e => e.Name).HasMaxLength(50);
            entity.Property(e => e.ReferrerSite)
                .HasMaxLength(300)
                .HasDefaultValue("");
            entity.Property(e => e.ReferrerUrl)
                .HasMaxLength(4000)
                .HasDefaultValue("");
            entity.Property(e => e.RegisterTime).HasColumnType("datetime");
            entity.Property(e => e.Rv)
                .IsRowVersion()
                .IsConcurrencyToken()
                .HasColumnName("rv");
            entity.Property(e => e.Settings)
                .HasMaxLength(4000)
                .HasDefaultValue("{}");
            entity.Property(e => e.SetupStatus)
                .HasDefaultValue("<SetupStatus/>")
                .HasColumnType("xml");
            entity.Property(e => e.Source)
                .HasMaxLength(300)
                .HasDefaultValue("");
            entity.Property(e => e.Subtitle).HasMaxLength(100);
            entity.Property(e => e.Term)
                .HasMaxLength(300)
                .HasDefaultValue("");
            entity.Property(e => e.Title).HasMaxLength(300);
            entity.Property(e => e.TranslationXml)
                .HasMaxLength(1000)
                .HasDefaultValue("");
        });

        modelBuilder.Entity<AccBoughtCreditPackage>(entity =>
        {
            entity.HasKey(e => e.PaymentId);

            entity.ToTable("accBoughtCreditPackage");

            entity.Property(e => e.PaymentId).ValueGeneratedNever();
            entity.Property(e => e.CreditPackageKey).HasMaxLength(50);
            entity.Property(e => e.RegisterTime).HasColumnType("datetime");

            entity.HasOne(d => d.BizDomain).WithMany(p => p.AccBoughtCreditPackages)
                .HasForeignKey(d => d.BizDomainId)
                .HasConstraintName("FK_accBoughtCreditPackage_accBizDomain");
        });

        modelBuilder.Entity<AccCurrentPayment>(entity =>
        {
            entity.HasKey(e => e.PaymentId);

            entity.ToTable("accCurrentPayment");

            entity.HasIndex(e => e.InvoiceNumber, "IX_accCurrentPayment").HasFillFactor(80);

            entity.HasIndex(e => new { e.BizDomainId, e.IsProcessed, e.IsDeleted, e.InvoiceNumber }, "IX_accCurrentPayment_BizDomainId_IsProcessed_IsDeleted_InvoiceNumber").HasFillFactor(80);

            entity.HasIndex(e => e.PaymentType, "IX_accCurrentPayment_PaymentType_PaymentId").HasFillFactor(80);

            entity.Property(e => e.PaymentId).ValueGeneratedNever();
            entity.Property(e => e.ExpirationDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.FiscalYear).HasComputedColumnSql("(case when [registerDate]>'2022-03-21' then [dbo].[udfPersianCalendarGetPersianYear]([registerDate])  end)", false);
            entity.Property(e => e.InvoiceDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.InvoiceInfo).HasDefaultValue("{}");
            entity.Property(e => e.PackageKey).HasMaxLength(50);
            entity.Property(e => e.PaymentInfo).HasDefaultValue("{}");
            entity.Property(e => e.PriceKey).HasMaxLength(50);
            entity.Property(e => e.RegisterDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
        });

        modelBuilder.Entity<AccGameAction>(entity =>
        {
            entity.HasKey(e => e.Key);

            entity.ToTable("accGameAction");

            entity.Property(e => e.Key).HasMaxLength(50);
            entity.Property(e => e.BadgeTitle).HasMaxLength(50);
            entity.Property(e => e.Title).HasMaxLength(50);
        });

        modelBuilder.Entity<AccGameUserAction>(entity =>
        {
            entity.ToTable("accGameUserAction");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.ActionKey).HasMaxLength(50);
            entity.Property(e => e.RegisterTime).HasColumnType("datetime");

            entity.HasOne(d => d.ActionKeyNavigation).WithMany(p => p.AccGameUserActions)
                .HasForeignKey(d => d.ActionKey)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__accGameUs__Actio__3A76EF31");
        });

        modelBuilder.Entity<AccGameUserBadge>(entity =>
        {
            entity.ToTable("accGameUserBadge");

            entity.HasIndex(e => new { e.BizDomainId, e.OwnerId, e.ActionKey, e.WorkgroupId }, "ixu_accGameUserBadge_WorkgroupId_BizDomainId_OwnerId_ActionKey")
                .IsUnique()
                .HasFillFactor(80);

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.ActionKey).HasMaxLength(50);

            entity.HasOne(d => d.ActionKeyNavigation).WithMany(p => p.AccGameUserBadges)
                .HasForeignKey(d => d.ActionKey)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__accGameUs__Actio__3C5F37A3");
        });

        modelBuilder.Entity<AccLastUserSelection>(entity =>
        {
            entity.HasKey(e => new { e.UserId, e.BizDomainId, e.Key });

            entity.ToTable("accLastUserSelection");

            entity.Property(e => e.Key).HasMaxLength(100);

            entity.HasOne(d => d.BizDomain).WithMany(p => p.AccLastUserSelections)
                .HasForeignKey(d => d.BizDomainId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_accLastUserSelection_accBizDomain");
        });

        modelBuilder.Entity<AccSecurityRequest>(entity =>
        {
            entity.HasKey(e => e.RequestId);

            entity.ToTable("accSecurityRequest");

            entity.Property(e => e.RequestId).ValueGeneratedNever();
            entity.Property(e => e.OldUserName).HasMaxLength(50);
            entity.Property(e => e.Parameter).HasMaxLength(50);
            entity.Property(e => e.RegisterTime).HasColumnType("datetime");

            entity.HasOne(d => d.User).WithMany(p => p.AccSecurityRequests)
                .HasForeignKey(d => d.UserId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__locSecuri__UserI__6FAA73D4");
        });

        modelBuilder.Entity<AccUserBizDomain>(entity =>
        {
            entity.ToTable("accUserBizDomain");

            entity.HasIndex(e => e.RegisterDate, "IX_accUserBizDomain_RegisterDate").HasFillFactor(80);

            entity.HasIndex(e => e.UserId, "IX_accUserBizDomain_UserId").HasFillFactor(80);

            entity.HasIndex(e => e.Rv, "IX_accUserBizDomain_rv");

            entity.HasIndex(e => new { e.BizDomainId, e.UserId }, "ix_accUserBizDomain_BizDomainId_UserId").HasFillFactor(80);

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.InvitationEmail)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasDefaultValue("");
            entity.Property(e => e.InvitationFirstname)
                .HasMaxLength(50)
                .HasDefaultValue("");
            entity.Property(e => e.InvitationLastname)
                .HasMaxLength(50)
                .HasDefaultValue("");
            entity.Property(e => e.InvitationMessage)
                .HasMaxLength(300)
                .HasDefaultValue("");
            entity.Property(e => e.LastAccessTime)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.LastUpdateDate).HasColumnType("datetime");
            entity.Property(e => e.RegisterDate).HasColumnType("datetime");
            entity.Property(e => e.Rv)
                .IsRowVersion()
                .IsConcurrencyToken()
                .HasColumnName("rv");
            entity.Property(e => e.Settings).HasDefaultValue("{}");

            entity.HasOne(d => d.BizDomain).WithMany(p => p.AccUserBizDomains)
                .HasForeignKey(d => d.BizDomainId)
                .HasConstraintName("FK__accUserBi__BizDo__3B818FAF");
        });

        modelBuilder.Entity<AccWorkGroup>(entity =>
        {
            entity.ToTable("accWorkGroup");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.Title).HasMaxLength(50);

            entity.HasOne(d => d.BizDomain).WithMany(p => p.AccWorkGroups)
                .HasForeignKey(d => d.BizDomainId)
                .HasConstraintName("FK__accWorkGr__BizDo__192C77AB");
        });

        modelBuilder.Entity<AccWorkGroupUser>(entity =>
        {
            entity.HasKey(e => new { e.GroupId, e.UserId }).HasName("pk_GroupId_UserId");

            entity.ToTable("accWorkGroupUser");

            entity.HasIndex(e => e.UserId, "IX_UserId").HasFillFactor(80);

            entity.Property(e => e.LastUpdateTime).HasColumnType("datetime");
            entity.Property(e => e.RegisterTime).HasColumnType("datetime");

            entity.HasOne(d => d.Group).WithMany(p => p.AccWorkGroupUsers)
                .HasForeignKey(d => d.GroupId)
                .HasConstraintName("FK__accWorkGr__Group__1900F0FC");
        });

        modelBuilder.Entity<AccountingFieldMapping>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Accounti__3214EC0752AFD400");

            entity.ToTable("AccountingFieldMapping", "Accounting");

            entity.Property(e => e.DidarFieldName).HasMaxLength(250);
            entity.Property(e => e.ThirdPartyFieldName).HasMaxLength(250);
        });

        modelBuilder.Entity<AdcConversionEntry>(entity =>
        {
            entity.ToTable("adcConversionEntry");

            entity.Property(e => e.Id)
                .ValueGeneratedNever()
                .HasColumnName("ID");
            entity.Property(e => e.Ip).HasColumnName("IP");
            entity.Property(e => e.TimeStamp).HasColumnType("datetime");
        });

        modelBuilder.Entity<AdcGlossary>(entity =>
        {
            entity.ToTable("adcGlossary");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.Description).HasColumnName("description");
            entity.Property(e => e.Name).HasColumnName("name");
            entity.Property(e => e.Value).HasColumnName("value");
        });

        modelBuilder.Entity<AdcMilestone>(entity =>
        {
            entity.ToTable("adcMilestone");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.EndDate).HasColumnType("datetime");
            entity.Property(e => e.StartDate).HasColumnType("datetime");
        });

        modelBuilder.Entity<AtcItem>(entity =>
        {
            entity.ToTable("atcItem");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.SourceUrl).HasColumnName("SourceURL");
        });

        modelBuilder.Entity<AtcLocalizedItem>(entity =>
        {
            entity.HasKey(e => new { e.ItemId, e.Language });

            entity.ToTable("atcLocalizedItem");

            entity.HasOne(d => d.Item).WithMany(p => p.AtcLocalizedItems)
                .HasForeignKey(d => d.ItemId)
                .HasConstraintName("FK_atcLocalizedItem_atcItem");
        });

        modelBuilder.Entity<BdtDataType>(entity =>
        {
            entity.ToTable("bdtDataType");

            entity.Property(e => e.Id)
                .ValueGeneratedNever()
                .HasColumnName("id");
            entity.Property(e => e.Key)
                .HasMaxLength(50)
                .IsUnicode(false);
        });

        modelBuilder.Entity<BdtDataValue>(entity =>
        {
            entity.ToTable("bdtDataValue");

            entity.Property(e => e.Id)
                .ValueGeneratedNever()
                .HasColumnName("id");

            entity.HasOne(d => d.DataType).WithMany(p => p.BdtDataValues)
                .HasForeignKey(d => d.DataTypeId)
                .HasConstraintName("FK_bdtDataValue_bdtDataType");
        });

        modelBuilder.Entity<BdtLocalizedDataType>(entity =>
        {
            entity.HasKey(e => new { e.Id, e.Language });

            entity.ToTable("bdtLocalizedDataType");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.LevelTitles).HasDefaultValue("");

            entity.HasOne(d => d.IdNavigation).WithMany(p => p.BdtLocalizedDataTypes)
                .HasForeignKey(d => d.Id)
                .HasConstraintName("FK_bdtLocalizedDataType_bdtDataType");
        });

        modelBuilder.Entity<BdtLocalizedDataValue>(entity =>
        {
            entity.HasKey(e => new { e.Id, e.Language });

            entity.ToTable("bdtLocalizedDataValue");

            entity.Property(e => e.Id).HasColumnName("id");

            entity.HasOne(d => d.IdNavigation).WithMany(p => p.BdtLocalizedDataValues)
                .HasForeignKey(d => d.Id)
                .HasConstraintName("FK_bdtLocalizedDataValue_bdtDataValue");
        });

        modelBuilder.Entity<BizDomainEventLog>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__BizDomai__3214EC07A2A39CE8");

            entity.ToTable("BizDomainEventLog", "CustomerSuccess");

            entity.HasIndex(e => new { e.BizDomainId, e.Date, e.Title }, "UK_BizDomainEventLog_BizDomain_Title_Date").IsUnique();

            entity.Property(e => e.Title).HasMaxLength(50);

            entity.HasOne(d => d.BizDomain).WithMany(p => p.BizDomainEventLogs)
                .HasForeignKey(d => d.BizDomainId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_BizDomainEventLog_BizDomain");

            entity.HasOne(d => d.Owner).WithMany(p => p.BizDomainEventLogs)
                .HasForeignKey(d => d.OwnerId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_BizDomainEventLog_PRMUser_CommonUserId");
        });

        modelBuilder.Entity<BizDomainInformation>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__BizDomai__3214EC07E92AAD0E");

            entity.ToTable("BizDomainInformation");

            entity.HasIndex(e => e.BizDomainId, "IX_BizDomainInformation_BizDomainId").IsUnique();

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.CeophoneNumber).HasColumnName("CEOPhoneNumber");
            entity.Property(e => e.CreatedOn)
                .HasColumnType("datetime")
                .HasColumnName("CreatedOn ");
            entity.Property(e => e.ModifiedOn).HasColumnType("datetime");
        });

        modelBuilder.Entity<BizDomainLog>(entity =>
        {
            entity.ToTable("BizDomainLog");

            entity.Property(e => e.ChangeDate).HasColumnType("datetime");
            entity.Property(e => e.Value).HasMaxLength(2000);
        });

        modelBuilder.Entity<BizdomainProvider>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_BizdomainProvider_BizdomainId");

            entity.ToTable("BizdomainProvider", "Accounting");

            entity.HasIndex(e => new { e.BizDomainId, e.ProviderType }, "IX_BizdomainProvider_BizdomainId_ProviderType").IsUnique();
        });

        modelBuilder.Entity<BnkCurrencyItem>(entity =>
        {
            entity.ToTable("bnkCurrencyItem");

            entity.HasIndex(e => e.Abbrevation, "IX_bnkCurrencyItem").IsUnique();

            entity.Property(e => e.Id)
                .ValueGeneratedNever()
                .HasColumnName("id");
            entity.Property(e => e.Abbrevation).HasMaxLength(50);
        });

        modelBuilder.Entity<BnkCurrencyRateHistory>(entity =>
        {
            entity.HasKey(e => new { e.CurrencyId, e.Date });

            entity.ToTable("bnkCurrencyRateHistory");

            entity.Property(e => e.Date).HasColumnType("smalldatetime");

            entity.HasOne(d => d.Currency).WithMany(p => p.BnkCurrencyRateHistories)
                .HasForeignKey(d => d.CurrencyId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_bnkCurrencyRateHistory_bnkCurrencyItem");
        });

        modelBuilder.Entity<BnkInterest>(entity =>
        {
            entity.ToTable("bnkInterest");

            entity.Property(e => e.Id)
                .ValueGeneratedNever()
                .HasColumnName("id");
        });

        modelBuilder.Entity<BnkLoan>(entity =>
        {
            entity.ToTable("bnkLoan");

            entity.Property(e => e.Id).ValueGeneratedNever();
        });

        modelBuilder.Entity<BrcItem>(entity =>
        {
            entity.ToTable("brcItem");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.CreationDate).HasColumnType("datetime");
        });

        modelBuilder.Entity<BrcLocalizedItem>(entity =>
        {
            entity.HasKey(e => new { e.ItemId, e.Language });

            entity.ToTable("brcLocalizedItem");

            entity.HasOne(d => d.Item).WithMany(p => p.BrcLocalizedItems)
                .HasForeignKey(d => d.ItemId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__brcLocali__ItemI__402FC887");
        });

        modelBuilder.Entity<Campaign>(entity =>
        {
            entity.ToTable("Campaign");

            entity.Property(e => e.CampaignCode).HasMaxLength(250);
            entity.Property(e => e.CampaignDate).HasColumnType("datetime");
            entity.Property(e => e.ClickToCallUpdateDate).HasColumnType("datetime");
            entity.Property(e => e.DiscountCode).HasMaxLength(250);
            entity.Property(e => e.EmailAddress).HasMaxLength(250);
            entity.Property(e => e.FirstName).HasMaxLength(250);
            entity.Property(e => e.LastName).HasMaxLength(250);
            entity.Property(e => e.LinkClickUpdateDate).HasColumnType("datetime");
            entity.Property(e => e.MobilePhone).HasMaxLength(150);
        });

        modelBuilder.Entity<Category>(entity =>
        {
            entity.ToTable("Category", "Ticketing");

            entity.Property(e => e.Title).HasMaxLength(100);
        });

        modelBuilder.Entity<CcmCacheConfiguration>(entity =>
        {
            entity.HasKey(e => new { e.SubsystemId, e.CacheType, e.Name });

            entity.ToTable("ccmCacheConfigurations");

            entity.Property(e => e.Name).HasMaxLength(200);
        });

        modelBuilder.Entity<CfgConfiguration>(entity =>
        {
            entity.HasKey(e => new { e.SubsystemId, e.Key });

            entity.ToTable("cfgConfigurations");

            entity.Property(e => e.Key).HasMaxLength(200);
            entity.Property(e => e.UniqueUserControlName).HasMaxLength(200);
        });

        modelBuilder.Entity<CfgConfigurationKey>(entity =>
        {
            entity.HasKey(e => new { e.SubsystemId, e.Key, e.Scope, e.SiteId, e.BizDomainId, e.UserId });

            entity.ToTable("cfgConfigurationKeys");

            entity.Property(e => e.Key).HasMaxLength(200);
        });

        modelBuilder.Entity<CfgLocalizedConfiguration>(entity =>
        {
            entity.HasKey(e => new { e.SubsystemId, e.Key, e.Language });

            entity.ToTable("cfgLocalizedConfigurations");

            entity.Property(e => e.Key).HasMaxLength(200);
            entity.Property(e => e.Title).HasMaxLength(200);

            entity.HasOne(d => d.CfgConfiguration).WithMany(p => p.CfgLocalizedConfigurations)
                .HasForeignKey(d => new { d.SubsystemId, d.Key })
                .HasConstraintName("FK_cfgLocalizedConfigurations_cfgConfigurations");
        });

        modelBuilder.Entity<CfgLocalizedConfigurationValue>(entity =>
        {
            entity.HasKey(e => new { e.SubsystemId, e.Key, e.Language, e.Order });

            entity.ToTable("cfgLocalizedConfigurationValues");

            entity.Property(e => e.Key).HasMaxLength(200);

            entity.HasOne(d => d.CfgConfiguration).WithMany(p => p.CfgLocalizedConfigurationValues)
                .HasForeignKey(d => new { d.SubsystemId, d.Key })
                .HasConstraintName("FK_cfgLocalizedConfigurationValues_cfgConfigurations");
        });

        modelBuilder.Entity<ChtSession>(entity =>
        {
            entity.ToTable("chtSession");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.ReplierDisplayName).HasMaxLength(300);
            entity.Property(e => e.ReplierIp)
                .HasMaxLength(300)
                .IsUnicode(false);
            entity.Property(e => e.RequesterDisplayName).HasMaxLength(300);
            entity.Property(e => e.RequesterIp)
                .HasMaxLength(300)
                .IsUnicode(false);
            entity.Property(e => e.StartTime).HasColumnType("datetime");
            entity.Property(e => e.Status).HasComment("Open=1, Closed=2, Archived=3");
        });

        modelBuilder.Entity<ChtUserSetting>(entity =>
        {
            entity.HasKey(e => e.UserId);

            entity.ToTable("chtUserSetting");

            entity.Property(e => e.UserId)
                .ValueGeneratedNever()
                .HasColumnName("userId");
            entity.Property(e => e.LastPresentTime).HasColumnType("datetime");
            entity.Property(e => e.OnlineStatus).HasComment("Offilne=0, Available=1, Away=2,Busy=3, Invisible=4");
        });

        modelBuilder.Entity<CmtComment>(entity =>
        {
            entity.ToTable("cmtComment");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.RegisterDateTime).HasColumnType("datetime");
            entity.Property(e => e.ReplyDateTime).HasColumnType("datetime");
        });

        modelBuilder.Entity<CmtCommentItemSetting>(entity =>
        {
            entity.HasKey(e => e.ItemId);

            entity.ToTable("cmtCommentItemSettings");

            entity.Property(e => e.ItemId).ValueGeneratedNever();
        });

        modelBuilder.Entity<CnmEmailCollector>(entity =>
        {
            entity.ToTable("cnmEmailCollector");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.Email).HasMaxLength(50);
            entity.Property(e => e.Firstname).HasMaxLength(50);
            entity.Property(e => e.IsVerified)
                .IsRequired()
                .HasDefaultValueSql("('0')");
            entity.Property(e => e.Lastname).HasMaxLength(50);
            entity.Property(e => e.Province).HasMaxLength(30);
            entity.Property(e => e.UtmMedium)
                .HasDefaultValue("")
                .HasColumnName("UTM_Medium");
        });

        modelBuilder.Entity<CnmStockIndex>(entity =>
        {
            entity.HasKey(e => new { e.Code, e.Time });

            entity.ToTable("cnmStockIndex");

            entity.Property(e => e.Time).HasColumnType("datetime");
        });

        modelBuilder.Entity<CnmSurvey>(entity =>
        {
            entity.ToTable("cnmSurveys");

            entity.HasIndex(e => e.Code, "UQ_cnmSurveys_Code").IsUnique();

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.DoYouKnowTakhfifan).HasMaxLength(5);
            entity.Property(e => e.Email).HasMaxLength(50);
            entity.Property(e => e.FirstName).HasMaxLength(50);
            entity.Property(e => e.FriendEmail1).HasMaxLength(50);
            entity.Property(e => e.FriendEmail2).HasMaxLength(50);
            entity.Property(e => e.FriendEmail3).HasMaxLength(50);
            entity.Property(e => e.FriendEmail4).HasMaxLength(50);
            entity.Property(e => e.FriendEmail5).HasMaxLength(50);
            entity.Property(e => e.LastName).HasMaxLength(50);
            entity.Property(e => e.Province).HasMaxLength(50);
            entity.Property(e => e.RegisterTime).HasColumnType("datetime");
        });

        modelBuilder.Entity<CnmSymbol>(entity =>
        {
            entity.HasKey(e => e.InsCode);

            entity.ToTable("cnmSymbol");

            entity.Property(e => e.InsCode).ValueGeneratedNever();
            entity.Property(e => e.LastUpdateTime).HasColumnType("datetime");
        });

        modelBuilder.Entity<CntContact>(entity =>
        {
            entity.ToTable("cntContact");

            entity.HasIndex(e => new { e.BizDomainId, e.IsDeleted }, "IX_Contact_Bizdomain_Isdeleted").HasFillFactor(80);

            entity.HasIndex(e => e.FormattedMobilePhone, "IX_Test").HasFillFactor(80);

            entity.HasIndex(e => new { e.BizDomainId, e.Code, e.IsDeleted }, "IX_cntContact_BizDomainId_Code_IsDeleted").HasFillFactor(80);

            entity.HasIndex(e => new { e.BizDomainId, e.Code, e.Type }, "IX_cntContact_BizDomainId_Code_Type").HasFillFactor(80);

            entity.HasIndex(e => new { e.BizDomainId, e.CompanyId, e.Type, e.IsDeleted }, "IX_cntContact_BizDomainId_CompanyId_Type_IsDeleted").HasFillFactor(80);

            entity.HasIndex(e => new { e.BizDomainId, e.CreatorId }, "IX_cntContact_BizDomainId_CreatorId").HasFillFactor(80);

            entity.HasIndex(e => new { e.BizDomainId, e.DidarId }, "IX_cntContact_BizDomainId_DidarId").HasFillFactor(80);

            entity.HasIndex(e => new { e.BizDomainId, e.FormattedMobilePhone }, "IX_cntContact_BizDomainId_FormattedMobilePhone").HasFillFactor(80);

            entity.HasIndex(e => new { e.BizDomainId, e.IsDeleted, e.IsBlocked }, "IX_cntContact_BizDomainId_IsDeleted_IsBlocked").HasFillFactor(80);

            entity.HasIndex(e => new { e.BizDomainId, e.IsDeleted, e.IsCustomer }, "IX_cntContact_BizDomainId_IsDeleted_IsCustomer_ChangeToCustomerTime").HasFillFactor(80);

            entity.HasIndex(e => new { e.BizDomainId, e.IsDeleted, e.IsCustomer, e.IsProspect, e.RegisterTime }, "IX_cntContact_BizDomainId_IsDeleted_IsCustomer_IsProspect_RegisterTime").HasFillFactor(80);

            entity.HasIndex(e => new { e.BizDomainId, e.IsDeleted, e.IsProspect }, "IX_cntContact_BizDomainId_IsDeleted_IsProspect_ChangeToProspectTime").HasFillFactor(80);

            entity.HasIndex(e => new { e.BizDomainId, e.IsDeleted, e.Title }, "IX_cntContact_BizDomainId_IsDeleted_Title").HasFillFactor(80);

            entity.HasIndex(e => new { e.BizDomainId, e.Type, e.Email, e.IsDeleted }, "IX_cntContact_BizDomainId_Type_Email_IsDeleted").HasFillFactor(80);

            entity.HasIndex(e => new { e.BizDomainId, e.Type, e.IsDeleted, e.IsCustomer }, "IX_cntContact_BizDomainId_Type_IsDeleted_IsCustomer_LastUpdateTime_OwnerId_VisibilityType").HasFillFactor(80);

            entity.HasIndex(e => new { e.BizDomainId, e.Type, e.MobilePhone, e.IsDeleted }, "IX_cntContact_BizDomainId_Type_MobilePhone_IsDeleted").HasFillFactor(80);

            entity.HasIndex(e => e.CompanyId, "IX_cntContact_CompanyId").HasFillFactor(80);

            entity.HasIndex(e => e.MobilePhone, "IX_cntContact_MobilePhone").HasFillFactor(80);

            entity.HasIndex(e => new { e.OwnerId, e.BizDomainId, e.Type, e.IsDeleted }, "IX_cntContact_OwnerId_BizDomainId_Type_IsDeleted__RegisterTime_LastUpdateTime").HasFillFactor(80);

            entity.HasIndex(e => e.RegisterTime, "IX_cntContact_RegisterTime").HasFillFactor(80);

            entity.HasIndex(e => e.Rv, "IX_cntContact_rv_Type_CompanyId").HasFillFactor(80);

            entity.HasIndex(e => new { e.BizDomainId, e.FirstName, e.Type, e.IsDeleted }, "ix_cntContact_BizDomainId_FirstName_Type_IsDeleted").HasFillFactor(80);

            entity.HasIndex(e => new { e.IsDeleted, e.ReferrerId }, "ix_cntContact_IsDeleted_ReferrerId").HasFillFactor(80);

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.Addresses).HasDefaultValue("");
            entity.Property(e => e.BackgroundInfo).HasDefaultValue("");
            entity.Property(e => e.BankAccounts).HasDefaultValue("");
            entity.Property(e => e.BirthDate).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.CodeSearch)
                .HasMaxLength(50)
                .HasComputedColumnSql("(CONVERT([nvarchar](50),[Code],(0)))", true);
            entity.Property(e => e.CustomerCode).HasDefaultValue("");
            entity.Property(e => e.DeleteReason).HasDefaultValue((short)-1);
            entity.Property(e => e.DidarId).ValueGeneratedOnAdd();
            entity.Property(e => e.EconomicIssue)
                .HasMaxLength(70)
                .HasDefaultValue("");
            entity.Property(e => e.Email)
                .HasMaxLength(300)
                .HasDefaultValue("");
            entity.Property(e => e.ExternalSearchData).HasDefaultValue("");
            entity.Property(e => e.Fax)
                .HasMaxLength(300)
                .HasDefaultValue("");
            entity.Property(e => e.Feedback).HasDefaultValue((short)60);
            entity.Property(e => e.Fields).HasDefaultValue("{}");
            entity.Property(e => e.FirstName).HasMaxLength(300);
            entity.Property(e => e.FormattedMobilePhone)
                .HasMaxLength(15)
                .IsUnicode(false);
            entity.Property(e => e.GlanceInfo)
                .HasMaxLength(300)
                .HasDefaultValue("");
            entity.Property(e => e.GoogleLatitude).HasDefaultValueSql("('0')");
            entity.Property(e => e.GoogleLongitude).HasDefaultValueSql("('0')");
            entity.Property(e => e.HandleInFuture)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.IsLead).HasComputedColumnSql("(case when ([LeadStatus]=(2) OR [LeadStatus]=(1) OR [LeadStatus]=(0)) AND [IsCustomer]=(0) AND [IsProspect]=(0) then (1) else (0) end)", true);
            entity.Property(e => e.IsVip).HasColumnName("IsVIP");
            entity.Property(e => e.LastName)
                .HasMaxLength(300)
                .HasDefaultValue("");
            entity.Property(e => e.LastNoteInfo).HasDefaultValue("{}");
            entity.Property(e => e.LastTrackingTime)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.LastUpdateTime)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.LeadActivationTime)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.LeadScore).HasDefaultValue((short)1);
            entity.Property(e => e.LeadStatus).HasDefaultValue((short)-1);
            entity.Property(e => e.MobilePhone)
                .HasMaxLength(300)
                .HasDefaultValue("");
            entity.Property(e => e.MobilePhoneSearch)
                .HasMaxLength(43)
                .IsUnicode(false)
                .HasComputedColumnSql("(case when [FormattedMobilePhone]='' then '' else (((((((substring([FormattedMobilePhone],(5),(3))+' ')+substring([FormattedMobilePhone],(9),(10)))+' ')+substring([FormattedMobilePhone],(5),(3)))+substring([FormattedMobilePhone],(9),(10)))+' 0')+substring([FormattedMobilePhone],(5),(3)))+substring([FormattedMobilePhone],(9),(10)) end)", false);
            entity.Property(e => e.NationalCode)
                .HasMaxLength(70)
                .HasDefaultValue("");
            entity.Property(e => e.NationalId)
                .HasMaxLength(70)
                .HasDefaultValue("")
                .HasColumnName("NationalID");
            entity.Property(e => e.Origination).HasDefaultValue((short)1);
            entity.Property(e => e.OtherEmails).HasDefaultValue("");
            entity.Property(e => e.OtherPhones).HasDefaultValue("");
            entity.Property(e => e.PictureUrl)
                .HasMaxLength(300)
                .HasDefaultValue("");
            entity.Property(e => e.Position)
                .HasMaxLength(300)
                .HasDefaultValue("");
            entity.Property(e => e.RegisterTime).HasColumnType("datetime");
            entity.Property(e => e.RegistrationNumber)
                .HasMaxLength(70)
                .HasDefaultValue("");
            entity.Property(e => e.ReportStatus).HasComputedColumnSql("(case when [IsCustomer]=(1) then (2) else case when [IsProspect]=(1) then (1) else case when [IsFailed]=(1) then (3) else case when [LeadStatus]<>(-1) then (0) else (-1) end end end end)", true);
            entity.Property(e => e.Rv)
                .IsRowVersion()
                .IsConcurrencyToken()
                .HasColumnName("rv");
            entity.Property(e => e.SourceTypeId).HasDefaultValue(1);
            entity.Property(e => e.Title)
                .HasMaxLength(300)
                .HasDefaultValue("");
            entity.Property(e => e.TrackingNoteCount).HasDefaultValue(0);
            entity.Property(e => e.VisibilityType).HasDefaultValue((byte)1);
            entity.Property(e => e.Websites).HasDefaultValue("");
            entity.Property(e => e.WorkPhone)
                .HasMaxLength(300)
                .HasDefaultValue("");
            entity.Property(e => e.WorkPhoneExtension)
                .HasMaxLength(300)
                .HasDefaultValue("");
            entity.Property(e => e.ZipCode)
                .HasMaxLength(70)
                .HasDefaultValue("");

            entity.HasOne(d => d.SourceType).WithMany(p => p.CntContacts)
                .HasForeignKey(d => d.SourceTypeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_cntContact_crmSourceTyp");

            entity.HasMany(d => d.Segments).WithMany(p => p.Contacts)
                .UsingEntity<Dictionary<string, object>>(
                    "CrmContactSegment",
                    r => r.HasOne<CrmSegment>().WithMany()
                        .HasForeignKey("SegmentId")
                        .HasConstraintName("FK_crmContactSegment_crmSegment"),
                    l => l.HasOne<CntContact>().WithMany()
                        .HasForeignKey("ContactId")
                        .HasConstraintName("FK_crmContactSegment_cntContact"),
                    j =>
                    {
                        j.HasKey("ContactId", "SegmentId");
                        j.ToTable("crmContactSegment");
                        j.HasIndex(new[] { "SegmentId" }, "ix_crmContactSegment_SegmentId").HasFillFactor(80);
                    });
        });

        modelBuilder.Entity<CntContactStatus>(entity =>
        {
            entity.ToTable("cntContactStatus");

            entity.HasIndex(e => new { e.UserId, e.BizDomainId }, "IX_cntContactStatus_UserId_BizDomainId").HasFillFactor(80);

            entity.HasIndex(e => new { e.UserId, e.ContactId }, "ix_cntContactStatus_UserId_ContactId_LastTrackingTime").HasFillFactor(80);

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.LastTrackingTime)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.MuteTrackingReason).HasDefaultValue("");
            entity.Property(e => e.MuteTrackingUntil)
                .HasDefaultValue(new DateTime(2551, 3, 21, 0, 0, 0, 0, DateTimeKind.Unspecified))
                .HasColumnType("datetime");
            entity.Property(e => e.NextTrackingTime)
                .HasDefaultValue(new DateTime(2551, 3, 21, 0, 0, 0, 0, DateTimeKind.Unspecified))
                .HasColumnType("datetime");
            entity.Property(e => e.StayInTouch).HasDefaultValue((short)-1);
            entity.Property(e => e.TrackingNoteCount).HasDefaultValue(0);

            entity.HasOne(d => d.Contact).WithMany(p => p.CntContactStatuses)
                .HasForeignKey(d => d.ContactId)
                .HasConstraintName("FK_cntContactPin_cntContact");
        });

        modelBuilder.Entity<CntCustomView>(entity =>
        {
            entity.ToTable("cntCustomView");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.LastUpdateTime).HasColumnType("datetime");
            entity.Property(e => e.RegisterTime).HasColumnType("datetime");
            entity.Property(e => e.Title).HasMaxLength(50);
        });

        modelBuilder.Entity<CntImportJob>(entity =>
        {
            entity.ToTable("cntImportJob");

            entity.Property(e => e.Id)
                .ValueGeneratedNever()
                .HasColumnName("id");
            entity.Property(e => e.IgnoreHeader).HasDefaultValue(true);
            entity.Property(e => e.LastUpdateTime).HasColumnType("datetime");
            entity.Property(e => e.LeadStatus).HasDefaultValue((short)-1);
            entity.Property(e => e.SegmentIds).HasDefaultValue("");
            entity.Property(e => e.SharingInfoXml)
                .HasDefaultValue("")
                .HasColumnType("xml");
            entity.Property(e => e.StartTime).HasColumnType("datetime");
            entity.Property(e => e.VisibilityType).HasDefaultValue((short)1);

            entity.HasOne(d => d.BizDomain).WithMany(p => p.CntImportJobs)
                .HasForeignKey(d => d.BizDomainId)
                .HasConstraintName("FK_cntImportJob_accBizDomain");
        });

        modelBuilder.Entity<CntImportJobDatum>(entity =>
        {
            entity.ToTable("cntImportJobData");

            entity.HasIndex(e => e.ImportJobId, "IX_cntImportJobData_ImportJobId_ImportTime").HasFillFactor(80);

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.ImportTime).HasColumnType("datetime");

            entity.HasOne(d => d.ImportJob).WithMany(p => p.CntImportJobData)
                .HasForeignKey(d => d.ImportJobId)
                .HasConstraintName("FK_cntImportJobData_cntImportJob");
        });

        modelBuilder.Entity<CntSource>(entity =>
        {
            entity.ToTable("cntSource");

            entity.HasIndex(e => e.BizDomainId, "IX_cntSource_BizDomainId").HasFillFactor(80);

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.IsOpen).HasDefaultValue(true);

            entity.HasOne(d => d.BizDomain).WithMany(p => p.CntSources)
                .HasForeignKey(d => d.BizDomainId)
                .HasConstraintName("FK__cntSource__BizDo__7BDE96ED");
        });

        modelBuilder.Entity<CntSourceCost>(entity =>
        {
            entity.ToTable("cntSourceCost");

            entity.HasIndex(e => e.RegisterTime, "IX_cntSourceCost_RegisterTime").HasFillFactor(80);

            entity.HasIndex(e => e.SourceId, "IX_cntSourceCost_SourceId_RegisterTime_Value").HasFillFactor(80);

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.RegisterTime).HasColumnType("datetime");

            entity.HasOne(d => d.Source).WithMany(p => p.CntSourceCosts)
                .HasForeignKey(d => d.SourceId)
                .HasConstraintName("FK_cntSourceCost_cntSource");
        });

        modelBuilder.Entity<CntSubscribeFormSetting>(entity =>
        {
            entity.ToTable("cntSubscribeFormSetting");

            entity.Property(e => e.Id).ValueGeneratedNever();
        });

        modelBuilder.Entity<ContactThirdPartyMapping>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__ContactT__3214EC07BCDE49CD");

            entity.ToTable("ContactThirdPartyMapping", "Accounting");

            entity.Property(e => e.ThirdPartyContactCode).HasMaxLength(250);
        });

        modelBuilder.Entity<CrmActivity>(entity =>
        {
            entity.ToTable("crmActivity");

            entity.HasIndex(e => new { e.BizdomainId, e.IsDeleted, e.ActivityTypeId }, "IX_crmActivity_BizdomainId_IsDeleted_ActivityTypeId__IsDone_OriginalDueDate_DoneDate_Duration_OwnerId").HasFillFactor(80);

            entity.HasIndex(e => new { e.BizdomainId, e.IsDeleted, e.DealId }, "IX_crmActivity_BizdomainId_IsDeleted_DealId").HasFillFactor(80);

            entity.HasIndex(e => new { e.BizdomainId, e.IsDeleted, e.OwnerId, e.DueDate }, "IX_crmActivity_BizdomainId_IsDeleted_OwnerId_DueDate_ActivityTypeId_IsDone_DoneDate_Duration_FeedbackType").HasFillFactor(80);

            entity.HasIndex(e => new { e.BizdomainId, e.IsDone, e.ActivityTypeId, e.DoneDate }, "IX_crmActivity_BizdomainId_IsDone_ActivityTypeId_DoneDate_OwnerId").HasFillFactor(80);

            entity.HasIndex(e => new { e.BizdomainId, e.IsDone, e.CaseId, e.ActivityTypeId }, "IX_crmActivity_BizdomainId_IsDone_CaseId_ActivityTypeId_OwnerId").HasFillFactor(80);

            entity.HasIndex(e => new { e.BizdomainId, e.IsDone, e.DealId, e.ActivityTypeId }, "IX_crmActivity_BizdomainId_IsDone_DealId_ActivityTypeId").HasFillFactor(80);

            entity.HasIndex(e => new { e.BizdomainId, e.IsDone, e.IsDeleted, e.ActivityTypeId, e.DoneDate }, "IX_crmActivity_BizdomainId_IsDone_IsDeleted_ActivityTypeId_DoneDate__DealId_CaseId_OwnerId").HasFillFactor(80);

            entity.HasIndex(e => new { e.BizdomainId, e.IsDone, e.IsDeleted, e.DueDate }, "IX_crmActivity_BizdomainId_IsDone_IsDeleted_DueDate_DoneDate_Duration_DealId_CaseId_CreatorId_OwnerId_FeedbackType").HasFillFactor(80);

            entity.HasIndex(e => new { e.BizdomainId, e.IsDone, e.IsDeleted, e.IsPinned, e.DueDate }, "IX_crmActivity_BizdomainId_IsDone_IsDeleted_IsPinned_DueDate_DoneDate_Duration_FeedbackType").HasFillFactor(80);

            entity.HasIndex(e => new { e.BizdomainId, e.IsDone, e.IsDeleted, e.OwnerId, e.DueDateType, e.DueDate }, "IX_crmActivity_BizdomainId_IsDone_IsDeleted_OwnerId_DueDateType_DueDate_DealId_FinishDate").HasFillFactor(80);

            entity.HasIndex(e => new { e.BizdomainId, e.IsDone, e.IsDeleted, e.OwnerId, e.DueDate }, "IX_crmActivity_BizdomainId_IsDone_IsDeleted_OwnerId_DueDate_DealId_FinishDate").HasFillFactor(80);

            entity.HasIndex(e => new { e.IsDeleted, e.CaseId }, "IX_crmActivity_IsDeleted_CaseId_LastUpdateTime").HasFillFactor(80);

            entity.HasIndex(e => new { e.IsDeleted, e.DealId }, "IX_crmActivity_IsDeleted_DealId_LastUpdateTime").HasFillFactor(80);

            entity.HasIndex(e => new { e.IsDone, e.IsDeleted, e.DealId }, "IX_crmActivity_IsDone_IsDeleted_DealId_DueDate").HasFillFactor(80);

            entity.HasIndex(e => new { e.IsDone, e.OwnerId, e.DueDate }, "IX_crmActivity_IsDone_OwnerId_DueDate_Id").HasFillFactor(80);

            entity.HasIndex(e => e.RegisterDate, "IX_crmActivity_RegisterDate").HasFillFactor(80);

            entity.HasIndex(e => e.Rv, "IX_crmActivity_rv").HasFillFactor(80);

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.DoneDate).HasColumnType("datetime");
            entity.Property(e => e.DueDate).HasColumnType("datetime");
            entity.Property(e => e.FinishDate)
                .HasComputedColumnSql("(dateadd(minute,[Duration],[DueDate]))", false)
                .HasColumnType("datetime");
            entity.Property(e => e.HasResultNote).HasComputedColumnSql("(CONVERT([bit],case when [ResultNote] IS NOT NULL AND [ResultNote]<>'' then (1) else (0) end))", true);
            entity.Property(e => e.IsOverdue).HasComputedColumnSql("(CONVERT([bit],case when dateadd(minute,[Duration],[DueDate])<case [IsDone] when (1) then [DoneDate] else getdate() end then (1) else (0) end,(0)))", false);
            entity.Property(e => e.LastPokeDate).HasColumnType("datetime");
            entity.Property(e => e.LastUpdateTime).HasColumnType("datetime");
            entity.Property(e => e.NextOccurrence)
                .HasComputedColumnSql("([dbo].[getNextOccurrence]([DueDate],[RecurrenceType],[RecurrenceData],(1)))", false)
                .HasColumnType("datetime");
            entity.Property(e => e.OriginalDueDate).HasColumnType("datetime");
            entity.Property(e => e.RecurrenceEndDate).HasColumnType("datetime");
            entity.Property(e => e.RegisterDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.Rv)
                .IsRowVersion()
                .IsConcurrencyToken()
                .HasColumnName("rv");
            entity.Property(e => e.SourceTypeId).HasDefaultValue(1);

            entity.HasOne(d => d.SourceType).WithMany(p => p.CrmActivities)
                .HasForeignKey(d => d.SourceTypeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_crmActivity_crmSourceTyp");
        });

        modelBuilder.Entity<CrmActivityAttachment>(entity =>
        {
            entity.ToTable("crmActivityAttachment");

            entity.HasIndex(e => e.ActivityId, "IX_crmActivityAttachment_ActivityId_Title").HasFillFactor(80);

            entity.HasIndex(e => e.Rv, "IX_crmActivityAttachment_rv");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.Rv)
                .IsRowVersion()
                .IsConcurrencyToken()
                .HasColumnName("rv");
        });

        modelBuilder.Entity<CrmActivityComment>(entity =>
        {
            entity.ToTable("crmActivityComment");

            entity.HasIndex(e => e.ActivityId, "IX_crmActivityComment_ActivityId_UserId_Body_RegisterDate").HasFillFactor(80);

            entity.HasIndex(e => e.UserId, "IX_crmActivityComment_UserId_ActivityId").HasFillFactor(80);

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.RegisterDate).HasColumnType("datetime");
            entity.Property(e => e.Rv)
                .IsRowVersion()
                .IsConcurrencyToken()
                .HasColumnName("rv");
        });

        modelBuilder.Entity<CrmActivityContact>(entity =>
        {
            entity.ToTable("crmActivityContact");

            entity.HasIndex(e => new { e.ActivityId, e.ContactId }, "IX_crmActivityContact_ActivityId_ContactId");

            entity.HasIndex(e => e.ContactId, "IX_crmActivityContact_ContactId");

            entity.Property(e => e.Id).HasDefaultValueSql("(newid())");
            entity.Property(e => e.LastUpdateTime).HasColumnType("datetime");
            entity.Property(e => e.RegisterTime).HasColumnType("datetime");
            entity.Property(e => e.Rv)
                .IsRowVersion()
                .IsConcurrencyToken()
                .HasColumnName("rv");
        });

        modelBuilder.Entity<CrmActivityNotify>(entity =>
        {
            entity.ToTable("crmActivityNotify");

            entity.HasIndex(e => e.ActivityId, "IX_crmActivityNotify_ActivityId_Type_Group_Data_NotifyOffset_SentDate").HasFillFactor(80);

            entity.HasIndex(e => e.SentDate, "crmActivityNotify_SentDate_ActivityId_Type_Group_Data_NotifyOffset_rv").HasFillFactor(80);

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.Rv)
                .IsRowVersion()
                .IsConcurrencyToken()
                .HasColumnName("rv");
            entity.Property(e => e.SentDate).HasColumnType("datetime");
        });

        modelBuilder.Entity<CrmActivityTag>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_crmActivityTags");

            entity.ToTable("crmActivityTag");

            entity.HasIndex(e => e.ActivityId, "IX_crmActivityTag_ActivityId_TagId").HasFillFactor(80);

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.Rv)
                .IsRowVersion()
                .IsConcurrencyToken()
                .HasColumnName("rv");

            entity.HasOne(d => d.Tag).WithMany(p => p.CrmActivityTags)
                .HasForeignKey(d => d.TagId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_crmActivityTags_crmTag");
        });

        modelBuilder.Entity<CrmActivityType>(entity =>
        {
            entity.ToTable("crmActivityType");

            entity.HasIndex(e => e.BizdomainId, "IX_crmActivityType_BizdomainId");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.Icon).HasDefaultValue("");
            entity.Property(e => e.RegisterDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.Rv)
                .IsRowVersion()
                .IsConcurrencyToken()
                .HasColumnName("rv");
        });

        modelBuilder.Entity<CrmActivityUser>(entity =>
        {
            entity.ToTable("crmActivityUser");

            entity.Property(e => e.Id).HasDefaultValueSql("(newid())");
            entity.Property(e => e.LastUpdateTime).HasColumnType("datetime");
            entity.Property(e => e.RegisterTime).HasColumnType("datetime");
            entity.Property(e => e.Rv)
                .IsRowVersion()
                .IsConcurrencyToken()
                .HasColumnName("rv");
        });

        modelBuilder.Entity<CrmAffiliatePartner>(entity =>
        {
            entity.HasKey(e => e.UserId);

            entity.ToTable("crmAffiliatePartner");

            entity.Property(e => e.UserId).ValueGeneratedNever();
            entity.Property(e => e.AccountName)
                .HasMaxLength(500)
                .HasDefaultValue("");
            entity.Property(e => e.BankAccount)
                .HasMaxLength(300)
                .HasDefaultValue("");
            entity.Property(e => e.Code).HasMaxLength(50);
            entity.Property(e => e.CustomerCount).HasComputedColumnSql("([dbo].[crmAffiliateCustomerCount]([UserId],(0)))", false);
            entity.Property(e => e.DefaultCommission).HasDefaultValue(10);
            entity.Property(e => e.PaidCustomerCount).HasComputedColumnSql("([dbo].[crmAffiliateCustomerCount]([UserId],(1)))", false);
            entity.Property(e => e.PartnerType).HasDefaultValue(1);
            entity.Property(e => e.RegisterNotify).HasDefaultValue(true);
        });

        modelBuilder.Entity<CrmAffiliatePayment>(entity =>
        {
            entity.ToTable("crmAffiliatePayment");

            entity.HasIndex(e => new { e.AffiliateId, e.IsDeleted, e.Action }, "IX_crmAffiliatePayment_AffiliateId_IsDeleted_Action").HasFillFactor(80);

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.Commission).HasComputedColumnSql("(([Amount]*[CommissionPercent])/(100))", false);
            entity.Property(e => e.Description)
                .HasMaxLength(300)
                .HasDefaultValue("");
            entity.Property(e => e.PayableDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.PaymentDate).HasColumnType("datetime");
        });

        modelBuilder.Entity<CrmAffiliatePaymentAttachment>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__CrmAffil__3214EC07041480BC");

            entity.ToTable("CrmAffiliatePaymentAttachment");

            entity.Property(e => e.Id).ValueGeneratedNever();
        });

        modelBuilder.Entity<CrmBacklog>(entity =>
        {
            entity.ToTable("crmBacklog");

            entity.HasIndex(e => new { e.IsDeleted, e.IsHidden, e.Status }, "IX_crmBacklog_IsDeleted_IsHidden_Status").HasFillFactor(80);

            entity.HasIndex(e => new { e.IsDeleted, e.Status, e.DoneDate }, "IX_crmBacklog_IsDeleted_Status_DoneDate").HasFillFactor(80);

            entity.HasIndex(e => new { e.UserId, e.IsDeleted, e.IsHidden }, "IX_crmBacklog_UserId_IsDeleted_IsHidden").HasFillFactor(80);

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.DoneDate).HasColumnType("datetime");
            entity.Property(e => e.Images).HasDefaultValue("[]");
            entity.Property(e => e.PublishImage).HasDefaultValue("");
            entity.Property(e => e.PublishNote).HasDefaultValue("");
            entity.Property(e => e.RegisterTime).HasColumnType("datetime");
            entity.Property(e => e.Version)
                .HasMaxLength(250)
                .HasDefaultValue("");
        });

        modelBuilder.Entity<CrmBacklogComment>(entity =>
        {
            entity.ToTable("crmBacklogComment");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.RegisterTime)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
        });

        modelBuilder.Entity<CrmBacklogScore>(entity =>
        {
            entity.ToTable("crmBacklogScore");

            entity.HasIndex(e => e.BacklogId, "IX_crmBacklogScore_BacklogId").HasFillFactor(80);

            entity.HasIndex(e => e.UserId, "IX_crmBacklogScore_UserId");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.RegisterTime).HasColumnType("datetime");
        });

        modelBuilder.Entity<CrmCallLog>(entity =>
        {
            entity.ToTable("crmCallLog");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.RegisterTime)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
        });

        modelBuilder.Entity<CrmCase>(entity =>
        {
            entity.ToTable("crmCase");

            entity.HasIndex(e => new { e.BizDomainId, e.Code }, "IX_crmCase_BizDomainId_Code").HasFillFactor(80);

            entity.HasIndex(e => new { e.BizDomainId, e.IsDeleted, e.PipelineId }, "IX_crmCase_BizDomainId_IsDeleted_PipelineId").HasFillFactor(80);

            entity.HasIndex(e => new { e.BizDomainId, e.OwnerId, e.IsDeleted, e.PipelineId }, "IX_crmCase_BizDomainId_OwnerId_IsDeleted_PipelineId").HasFillFactor(80);

            entity.HasIndex(e => new { e.BizDomainId, e.OwnerId, e.Status, e.IsDeleted, e.PipelineId }, "IX_crmCase_BizDomainId_OwnerId_Status_IsDeleted_PipelineId").HasFillFactor(80);

            entity.HasIndex(e => new { e.BizDomainId, e.Status, e.IsDeleted, e.CaseCategoryId }, "IX_crmCase_BizDomainId_Status_IsDeleted_CaseCategoryId").HasFillFactor(80);

            entity.HasIndex(e => new { e.BizDomainId, e.Status, e.IsDeleted, e.PipelineId }, "IX_crmCase_BizDomainId_Status_IsDeleted_PipelineId").HasFillFactor(80);

            entity.HasIndex(e => e.CompanyId, "IX_crmCase_CompanyId").HasFillFactor(80);

            entity.HasIndex(e => e.PersonId, "IX_crmCase_PersonId").HasFillFactor(80);

            entity.HasIndex(e => e.Rv, "IX_crmCase_rv").HasFillFactor(80);

            entity.HasIndex(e => e.Rv, "IX_crmCase_rv_DealId").HasFillFactor(80);

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.Color)
                .IsUnicode(false)
                .HasDefaultValue("");
            entity.Property(e => e.CreateTime).HasColumnType("datetime");
            entity.Property(e => e.DoneTime).HasColumnType("datetime");
            entity.Property(e => e.DueDate).HasColumnType("datetime");
            entity.Property(e => e.Fields).HasDefaultValue("{}");
            entity.Property(e => e.InProgressTime).HasColumnType("datetime");
            entity.Property(e => e.LastActivityUpdateTime).HasColumnType("datetime");
            entity.Property(e => e.LastUpdateTime)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.NextActivityDate).HasColumnType("datetime");
            entity.Property(e => e.Origination).HasDefaultValue((short)1);
            entity.Property(e => e.OtherContactIds)
                .IsUnicode(false)
                .HasDefaultValue("");
            entity.Property(e => e.PipelineChangeTime)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.ResultNote).HasDefaultValue("");
            entity.Property(e => e.Rv)
                .IsRowVersion()
                .IsConcurrencyToken()
                .HasColumnName("rv");
            entity.Property(e => e.SourceTypeId).HasDefaultValue(1);
            entity.Property(e => e.Title).HasMaxLength(50);
            entity.Property(e => e.VisibilityType).HasDefaultValue((byte)1);

            entity.HasOne(d => d.SourceType).WithMany(p => p.CrmCases)
                .HasForeignKey(d => d.SourceTypeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_crmCase_crmSourceTyp");
        });

        modelBuilder.Entity<CrmCaseCategory>(entity =>
        {
            entity.ToTable("crmCaseCategory");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.Color)
                .IsUnicode(false)
                .HasDefaultValue("");
            entity.Property(e => e.Title)
                .HasMaxLength(300)
                .HasDefaultValue("");
        });

        modelBuilder.Entity<CrmCaseUser>(entity =>
        {
            entity.ToTable("crmCaseUser");

            entity.HasIndex(e => new { e.CaseId, e.UserId }, "IX_crmCaseUser_CaseId_UserId");

            entity.Property(e => e.Id).HasDefaultValueSql("(newid())");
        });

        modelBuilder.Entity<CrmContactFilter>(entity =>
        {
            entity.ToTable("crmContactFilter");

            entity.HasIndex(e => e.BizDomainId, "IX_crmContactFilter_BizDomainId");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.LastUpdateTime).HasColumnType("datetime");
            entity.Property(e => e.RegisterTime).HasColumnType("datetime");
            entity.Property(e => e.Title).HasMaxLength(300);
        });

        modelBuilder.Entity<CrmContactPoll>(entity =>
        {
            entity.ToTable("crmContactPoll");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.RegisterTime).HasColumnType("datetime");

            entity.HasOne(d => d.Contact).WithMany(p => p.CrmContactPolls)
                .HasForeignKey(d => d.ContactId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__crmContac__Conta__50D1DF81");
        });

        modelBuilder.Entity<CrmContactPollAnswer>(entity =>
        {
            entity.ToTable("crmContactPollAnswers");

            entity.Property(e => e.Id).HasDefaultValueSql("(newid())");

            entity.HasOne(d => d.ContactPoll).WithMany(p => p.CrmContactPollAnswers)
                .HasForeignKey(d => d.ContactPollId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__crmContac__Conta__5596949E");
        });

        modelBuilder.Entity<CrmContactProduct>(entity =>
        {
            entity.HasKey(e => new { e.ContactId, e.ProductId }).HasName("PK_cntContactProducts");

            entity.ToTable("crmContactProducts");

            entity.Property(e => e.RegisterTime).HasColumnType("datetime");

            entity.HasOne(d => d.ProductCategory).WithMany(p => p.CrmContactProducts)
                .HasForeignKey(d => d.ProductCategoryId)
                .HasConstraintName("FK_crmContactProducts_crmProductCategory");
        });

        modelBuilder.Entity<CrmCurrency>(entity =>
        {
            entity.ToTable("crmCurrency");

            entity.HasIndex(e => e.BizDomainId, "IX_CrmCurrency_BizDomainId");

            entity.Property(e => e.Code)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.ConversionRate).HasColumnType("decimal(27, 7)");
        });

        modelBuilder.Entity<CrmCurrencyLog>(entity =>
        {
            entity.ToTable("crmCurrencyLog");

            entity.HasIndex(e => e.CurrencyId, "IX_CrmCurrencyLog_CurrencyId");

            entity.Property(e => e.ChangedToRate).HasColumnType("decimal(27, 7)");
            entity.Property(e => e.OccurrenceDate).HasColumnType("datetime");

            entity.HasOne(d => d.BizDomain).WithMany(p => p.CrmCurrencyLogs)
                .HasForeignKey(d => d.BizDomainId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_CrmCurrencyLog_AccBizDomain");

            entity.HasOne(d => d.Currency).WithMany(p => p.CrmCurrencyLogs)
                .HasForeignKey(d => d.CurrencyId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_CrmCurrencyLog_CrmCurrency");

            entity.HasOne(d => d.User).WithMany(p => p.CrmCurrencyLogs)
                .HasForeignKey(d => d.UserId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_CrmCurrencyLog_PrmUser");
        });

        modelBuilder.Entity<CrmDeal>(entity =>
        {
            entity.ToTable("crmDeal");

            entity.HasIndex(e => new { e.BizDomainId, e.IsDeleted, e.RegisterTime }, "IX_Deal_BizDomian_IsDeleted").HasFillFactor(80);

            entity.HasIndex(e => new { e.BizDomainId, e.Code }, "IX_crmDeal_BizDomainId_Code").HasFillFactor(80);

            entity.HasIndex(e => new { e.BizDomainId, e.IsDeleted, e.EffectiveTime }, "IX_crmDeal_BizDomainId_IsDeleted_EffectiveTime_OwnerId_CompanyId_Status_Price_VisibilityType").HasFillFactor(80);

            entity.HasIndex(e => new { e.BizDomainId, e.IsDeleted, e.EffectiveTime }, "IX_crmDeal_BizDomainId_IsDeleted_EffectiveTime_OwnerId_ContactId_Status_Price_VisibilityType").HasFillFactor(80);

            entity.HasIndex(e => new { e.BizDomainId, e.IsDeleted, e.PipelineId, e.NextTrackingTime }, "IX_crmDeal_BizDomainId_IsDeleted_PipelineId_NextTrackingTime_Price").HasFillFactor(80);

            entity.HasIndex(e => new { e.BizDomainId, e.IsDeleted, e.RegisterTime }, "IX_crmDeal_BizDomainId_IsDeleted_RegisterTime_OwnerId_Status_IsFirstWon_SourceId_PipelineStageId_PipelineId_VisibilityType").HasFillFactor(80);

            entity.HasIndex(e => new { e.BizDomainId, e.IsDeleted, e.Status, e.ChangeToWonTime }, "IX_crmDeal_BizDomainId_IsDeleted_Status_ChangeToWonTime_OwnerId_RegisterTime_IsFirstWon").HasFillFactor(80);

            entity.HasIndex(e => new { e.BizDomainId, e.IsDeleted, e.Status, e.IsFirstWon, e.ChangeToWonTime }, "IX_crmDeal_BizDomainId_IsDeleted_Status_IsFirstWon_ChangeToWonTim__OwnerId_Price").HasFillFactor(80);

            entity.HasIndex(e => new { e.BizDomainId, e.IsDeleted, e.Status, e.PipelineStageId, e.PipelineId, e.EffectiveTime, e.NextActivityDate }, "IX_crmDeal_BizDomainId_IsDeleted_Status_PipelineStageId_PipelineId_EffectiveTime_NextActivityDate").HasFillFactor(80);

            entity.HasIndex(e => new { e.BizDomainId, e.KeepInTouchBizdomainId }, "IX_crmDeal_BizDomainId_KeepInTouchBizdomainId").HasFillFactor(80);

            entity.HasIndex(e => new { e.BizDomainId, e.OwnerId, e.IsDeleted, e.EffectiveTime }, "IX_crmDeal_BizDomainId_OwnerId_IsDeleted_EffectiveTime_Price").HasFillFactor(80);

            entity.HasIndex(e => new { e.BizDomainId, e.OwnerId, e.IsDeleted, e.PipelineId, e.EffectiveTime }, "IX_crmDeal_BizDomainId_OwnerId_IsDeleted_PipelineId_EffectiveTime_Status_Price_VisibilityType").HasFillFactor(80);

            entity.HasIndex(e => new { e.BizDomainId, e.OwnerId, e.IsDeleted, e.PipelineId, e.NextTrackingTime }, "IX_crmDeal_BizDomainId_OwnerId_IsDeleted_PipelineId_NextTrackingTime_Price").HasFillFactor(80);

            entity.HasIndex(e => new { e.BizDomainId, e.OwnerId, e.IsDeleted, e.Status, e.EffectiveTime }, "IX_crmDeal_BizDomainId_OwnerId_IsDeleted_Status_EffectiveTime_RegisterTime").HasFillFactor(80);

            entity.HasIndex(e => new { e.BizDomainId, e.OwnerId, e.IsDeleted, e.Status, e.PipelineId, e.NextTrackingTime }, "IX_crmDeal_BizDomainId_OwnerId_IsDeleted_Status_PipelineId_NextTrackingTime_RegisterTime").HasFillFactor(80);

            entity.HasIndex(e => new { e.BizDomainId, e.OwnerId, e.IsDeleted, e.Status, e.PipelineStageId, e.PipelineId, e.EffectiveTime, e.NextActivityDate }, "IX_crmDeal_BizDomainId_OwnerId_IsDeleted_Status_PipelineStageId_PipelineId_EffectiveTime_NextActivityDate").HasFillFactor(80);

            entity.HasIndex(e => new { e.BizDomainId, e.PipelineId }, "IX_crmDeal_BizDomainId_PipelineId").HasFillFactor(80);

            entity.HasIndex(e => new { e.BizDomainId, e.RegisterTime }, "IX_crmDeal_BizDomainId_RegisterTime_Status_Price_ChangeToWonTime_ChangeToLossTime_EffectiveTime").HasFillFactor(80);

            entity.HasIndex(e => new { e.BizDomainId, e.Status }, "IX_crmDeal_BizDomainId_Status").HasFillFactor(80);

            entity.HasIndex(e => new { e.CompanyId, e.RegisterTime }, "IX_crmDeal_CompanyId_RegisterTime_Status_Price").HasFillFactor(80);

            entity.HasIndex(e => new { e.PersonId, e.RegisterTime }, "IX_crmDeal_ContactId_RegisterTime_Status_Price").HasFillFactor(80);

            entity.HasIndex(e => e.IsDeleted, "IX_crmDeal_IsDeleted_ContactId_RegisterTime").HasFillFactor(80);

            entity.HasIndex(e => e.IsPaid, "IX_crmDeal_IsPaid").HasFillFactor(80);

            entity.HasIndex(e => new { e.OwnerId, e.IsDeleted }, "IX_crmDeal_OwnerId_IsDeleted").HasFillFactor(80);

            entity.HasIndex(e => e.RegisterTime, "IX_crmDeal_RegisterTime").HasFillFactor(80);

            entity.HasIndex(e => e.Rv, "IX_crmDeal_rv").HasFillFactor(80);

            entity.HasIndex(e => e.Rv, "IX_crmDeal_rv_CompanyId").HasFillFactor(80);

            entity.HasIndex(e => e.Rv, "IX_crmDeal_rv_ContactId").HasFillFactor(80);

            entity.HasIndex(e => new { e.BizDomainId, e.IsDeleted, e.Status, e.EffectiveTime }, "crmDeal_BizDomainId_IsDeleted_Status_EffectiveTime").HasFillFactor(80);

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.Adjustment).HasColumnType("decimal(27, 7)");
            entity.Property(e => e.ChangeToLossTime)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.ChangeToWonTime)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.DidarId).ValueGeneratedOnAdd();
            entity.Property(e => e.EffectiveTime)
                .HasComputedColumnSql("(case when [Status]=(1) then [ChangeToWonTime] when [Status]=(2) then [ChangeToLossTime] else [RegisterTime] end)", false)
                .HasColumnType("datetime");
            entity.Property(e => e.EnterPipelineDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.EstimatedPrice).HasColumnType("decimal(27, 7)");
            entity.Property(e => e.ExpectedCloseDate)
                .HasDefaultValueSql("(NULL)")
                .HasColumnType("datetime");
            entity.Property(e => e.Feedback).HasDefaultValue((short)60);
            entity.Property(e => e.Fields).HasDefaultValue("{}");
            entity.Property(e => e.HandleInFuture)
                .HasDefaultValueSql("('')")
                .HasColumnType("datetime");
            entity.Property(e => e.KeepInTouchSetDate)
                .HasDefaultValue(new DateTime(2551, 3, 21, 0, 0, 0, 0, DateTimeKind.Unspecified))
                .HasColumnType("datetime");
            entity.Property(e => e.LastActivityUpdateTime).HasColumnType("datetime");
            entity.Property(e => e.LastTrackingTime)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.LastUpdateTime)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.LostReasonNote).HasDefaultValue("");
            entity.Property(e => e.LostReasonOther).HasDefaultValue("");
            entity.Property(e => e.NextActivityDate).HasColumnType("datetime");
            entity.Property(e => e.NextTrackingTime)
                .HasDefaultValue(new DateTime(2551, 3, 21, 0, 0, 0, 0, DateTimeKind.Unspecified))
                .HasColumnType("datetime");
            entity.Property(e => e.Origination).HasDefaultValue((short)1);
            entity.Property(e => e.OtherContactIds).HasDefaultValue("");
            entity.Property(e => e.Price).HasColumnType("decimal(27, 7)");
            entity.Property(e => e.RegisterTime).HasColumnType("datetime");
            entity.Property(e => e.Rv)
                .IsRowVersion()
                .IsConcurrencyToken()
                .HasColumnName("rv");
            entity.Property(e => e.SourceOther).HasDefaultValue("");
            entity.Property(e => e.SourceTypeId).HasDefaultValue(1);
            entity.Property(e => e.UnverifiedReason).HasDefaultValue("");
            entity.Property(e => e.VisibilityType).HasDefaultValue((byte)1);

            entity.HasOne(d => d.Currency).WithMany(p => p.CrmDeals)
                .HasForeignKey(d => d.CurrencyId)
                .HasConstraintName("FK_crmDeal_CrmCurrency");

            entity.HasOne(d => d.SourceType).WithMany(p => p.CrmDeals)
                .HasForeignKey(d => d.SourceTypeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_crmDeal_crmSourceType");
        });

        modelBuilder.Entity<CrmDealCategory>(entity =>
        {
            entity.ToTable("crmDealCategory");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.Color).HasMaxLength(50);
            entity.Property(e => e.RegisterTime).HasColumnType("datetime");
            entity.Property(e => e.Title).HasMaxLength(50);
        });

        modelBuilder.Entity<CrmDealPipelineStageLog>(entity =>
        {
            entity.ToTable("crmDealPipelineStageLog");

            entity.HasIndex(e => e.DealId, "IX_crmDealPipelineStageLog_DealId").HasFillFactor(80);

            entity.HasIndex(e => e.Rv, "IX_crmDealPipelineStageLog_rv").HasFillFactor(80);

            entity.Property(e => e.Id).HasDefaultValueSql("(newid())");
            entity.Property(e => e.RegisterDate).HasColumnType("datetime");
            entity.Property(e => e.Rv)
                .IsRowVersion()
                .IsConcurrencyToken()
                .HasColumnName("rv");
            entity.Property(e => e.SourceTypeId).HasDefaultValue(1);
        });

        modelBuilder.Entity<CrmDealProduct>(entity =>
        {
            entity.ToTable("crmDealProduct");

            entity.HasIndex(e => e.DealId, "IX_crmDealProduct_DealId_ProductId_UnitPrice_Quantity").HasFillFactor(80);

            entity.HasIndex(e => e.ProductId, "IX_crmDealProduct_ProductId_DealId_UnitPrice_Quantity_Discount").HasFillFactor(80);

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.Discount).HasColumnType("decimal(27, 7)");
            entity.Property(e => e.DiscountPercent).HasColumnType("decimal(5, 2)");
            entity.Property(e => e.FinalPrice).HasColumnType("decimal(27, 7)");
            entity.Property(e => e.ModifiedDate).HasColumnType("datetime");
            entity.Property(e => e.ProductCode).HasMaxLength(50);
            entity.Property(e => e.Quantity).HasColumnType("decimal(27, 7)");
            entity.Property(e => e.Rv)
                .IsRowVersion()
                .IsConcurrencyToken()
                .HasColumnName("rv");
            entity.Property(e => e.Title).HasMaxLength(300);
            entity.Property(e => e.Unit).HasMaxLength(50);
            entity.Property(e => e.UnitPrice).HasColumnType("decimal(27, 7)");
            entity.Property(e => e.VariantTitle).HasMaxLength(300);

            entity.HasOne(d => d.Deal).WithMany(p => p.CrmDealProducts)
                .HasForeignKey(d => d.DealId)
                .HasConstraintName("FK__crmDealProduct__Deal__2DF2B798");
        });

        modelBuilder.Entity<CrmDealRelated>(entity =>
        {
            entity.ToTable("crmDealRelated");

            entity.Property(e => e.Id).HasDefaultValueSql("(newid())");
        });

        modelBuilder.Entity<CrmDiscount>(entity =>
        {
            entity.ToTable("crmDiscount");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.AffiliatorCode).HasDefaultValue("");
            entity.Property(e => e.DiscountType).HasDefaultValue((short)1);
            entity.Property(e => e.ExpirationDate).HasColumnType("datetime");
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.RegisterTime)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.Statistics).HasDefaultValue("{}");
            entity.Property(e => e.UsagePerBizdomain).HasDefaultValue((short)1);
            entity.Property(e => e.UtmCampaign).HasDefaultValue("");
            entity.Property(e => e.UtmChannel).HasDefaultValue("");
            entity.Property(e => e.UtmMedium).HasDefaultValue("");
            entity.Property(e => e.UtmSource).HasDefaultValue("");
            entity.Property(e => e.ViewOptions).HasDefaultValue("{}");
        });

        modelBuilder.Entity<CrmEmailConfig>(entity =>
        {
            entity.ToTable("crmEmailConfig");

            entity.Property(e => e.Id).HasDefaultValueSql("(newid())");
            entity.Property(e => e.LastCheckedTime).HasColumnType("datetime");
            entity.Property(e => e.RegisterTime).HasColumnType("datetime");
        });

        modelBuilder.Entity<CrmExport>(entity =>
        {
            entity.ToTable("crmExports");

            entity.HasIndex(e => new { e.BizdomainId, e.RegisterDate }, "IX_crmExports_BizdomainId_RegisterDate").HasFillFactor(80);

            entity.HasIndex(e => e.RegisterDate, "IX_crmExports_RegisterDate").HasFillFactor(80);

            entity.HasIndex(e => e.Status, "IX_crmExports_Status").HasFillFactor(80);

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.CompletedDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.RegisterDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.Types)
                .HasMaxLength(300)
                .IsUnicode(false);
        });

        modelBuilder.Entity<CrmExportItem>(entity =>
        {
            entity.ToTable("crmExportItem");

            entity.HasIndex(e => new { e.ExportId, e.Status }, "IX_crmExportItem_ExportId_Status").HasFillFactor(80);

            entity.HasIndex(e => new { e.Status, e.Retry }, "IX_crmExportItem_Status_Retry").HasFillFactor(80);

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.RegisterDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.Retry).HasDefaultValue((short)3);
        });

        modelBuilder.Entity<CrmExternalSignup>(entity =>
        {
            entity.ToTable("crmExternalSignup");

            entity.HasIndex(e => new { e.BizDomainId, e.CreatorId }, "IX_crmExternalSignup_BizDomainId_CreatorId").HasFillFactor(80);

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.CreateTime).HasColumnType("datetime");
            entity.Property(e => e.Title).HasMaxLength(150);
        });

        modelBuilder.Entity<CrmFeedBack>(entity =>
        {
            entity.ToTable("crmFeedBack");

            entity.HasIndex(e => new { e.BizDomainId, e.IsRegisterd }, "IX_crmFeedBack_BizDomainId_IsRegisterd__OwnerId_RegisterTime_Type").HasFillFactor(80);

            entity.HasIndex(e => new { e.BizDomainId, e.OwnerId, e.IsRegisterd, e.FeedBackTime }, "IX_crmFeedBack_BizDomainId_OwnerId_IsRegisterd_FeedBackTime_Type").HasFillFactor(80);

            entity.HasIndex(e => new { e.BizDomainId, e.OwnerId, e.IsRegisterd, e.RegisterTime }, "IX_crmFeedBack_BizDomainId_OwnerId_IsRegisterd_RegisterTime_FeedBackTime_Type").HasFillFactor(80);

            entity.HasIndex(e => e.ContactId, "IX_crmFeedBack_ContactId_FeedBackTime_Type").HasFillFactor(80);

            entity.HasIndex(e => new { e.BizDomainId, e.Type, e.IsRegisterd, e.FeedBackTime }, "ix_crmFeedBack_BizDomainId_Type_IsRegisterd_FeedBackTime_OwnerId").HasFillFactor(80);

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.FeedBackTime).HasColumnType("datetime");
            entity.Property(e => e.RegisterTime).HasColumnType("datetime");
        });

        modelBuilder.Entity<CrmFullContact>(entity =>
        {
            entity.ToTable("crmFullContact");

            entity.HasIndex(e => e.Key, "IX_crmFullContact_Key").IsUnique();

            entity.Property(e => e.Id).HasDefaultValueSql("(newid())");
            entity.Property(e => e.Data).HasDefaultValue("");
            entity.Property(e => e.Key)
                .HasMaxLength(300)
                .HasDefaultValue("");
            entity.Property(e => e.ResultTime)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
        });

        modelBuilder.Entity<CrmImport>(entity =>
        {
            entity.ToTable("crmImport");

            entity.HasIndex(e => new { e.BizdomainId, e.RegisterDate }, "IX_crmImport_BizdomainId_RegisterDate").HasFillFactor(80);

            entity.HasIndex(e => e.RegisterDate, "IX_crmImport_RegisterDate").HasFillFactor(80);

            entity.HasIndex(e => e.Status, "IX_crmImport_Status").HasFillFactor(80);

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.CompletedDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.RegisterDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.Types)
                .HasMaxLength(300)
                .IsUnicode(false)
                .HasDefaultValue("");
        });

        modelBuilder.Entity<CrmImportItem>(entity =>
        {
            entity.ToTable("crmImportItem");

            entity.HasIndex(e => new { e.ImportId, e.Status }, "IX_crmImportItem_ImportId_Status_Query_RegisterDate").HasFillFactor(80);

            entity.HasIndex(e => e.Status, "IX_crmImportItem_Status").HasFillFactor(80);

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.RegisterDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
        });

        modelBuilder.Entity<CrmImportPricingInfo>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__CrmImpor__3214EC071C97347E");

            entity.ToTable("CrmImportPricingInfo");

            entity.Property(e => e.Id).ValueGeneratedNever();

            entity.HasOne(d => d.IdNavigation).WithOne(p => p.CrmImportPricingInfo)
                .HasForeignKey<CrmImportPricingInfo>(d => d.Id)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_CrmImportPricingInfo_CrmImport");
        });

        modelBuilder.Entity<CrmInvoice>(entity =>
        {
            entity.ToTable("crmInvoice");

            entity.HasIndex(e => new { e.BizDomainId, e.DeletedIntegerInvoiceCode }, "IX_crmInvoice_BizDomainId_DeletedIntegerInvoiceCode").HasFillFactor(80);

            entity.HasIndex(e => new { e.BizDomainId, e.DeletedIntegerQuoteCode }, "IX_crmInvoice_BizDomainId_DeletedIntegerQuoteCode").HasFillFactor(80);

            entity.HasIndex(e => new { e.BizDomainId, e.Type, e.Status }, "IX_crmInvoice_BizDomainId_Type_Status_DealId_QuoteIssueDate_InvoiceIssueDate").HasFillFactor(80);

            entity.HasIndex(e => new { e.DealId, e.Rv }, "IX_crmInvoice_DealId_rv").HasFillFactor(80);

            entity.HasIndex(e => e.Rv, "IX_crmInvoice_rv").HasFillFactor(80);

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.Adjustment).HasDefaultValue(0L);
            entity.Property(e => e.CustomInvoiceCode).HasMaxLength(50);
            entity.Property(e => e.DeletedIntegerInvoiceCode).HasComment("store the invoiceCode on deletion or change type to be used for next new invoice");
            entity.Property(e => e.InvoiceCode)
                .HasMaxLength(50)
                .HasDefaultValue("");
            entity.Property(e => e.InvoiceIssueDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.IsMoved).HasDefaultValue(false);
            entity.Property(e => e.QuoteCode)
                .HasMaxLength(50)
                .HasDefaultValue("");
            entity.Property(e => e.QuoteExpirationDays).HasDefaultValue(3);
            entity.Property(e => e.QuoteIssueDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.Rv)
                .IsRowVersion()
                .IsConcurrencyToken()
                .HasColumnName("rv");
            entity.Property(e => e.SourceTypeId).HasDefaultValue(1);
            entity.Property(e => e.Status).HasDefaultValue((short)-1);
            entity.Property(e => e.StoredFinalAdjustmentPrice).HasColumnType("decimal(27, 7)");
            entity.Property(e => e.UnverifiedReason).HasDefaultValue("");
            entity.Property(e => e.VoidInvoice).HasDefaultValue(false);
            entity.Property(e => e.Xmldata)
                .HasDefaultValue("")
                .HasColumnType("xml")
                .HasColumnName("XMLData");

            entity.HasOne(d => d.Deal).WithMany(p => p.CrmInvoices)
                .HasForeignKey(d => d.DealId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__crmInvoic__DealI__061AABB2");
        });

        modelBuilder.Entity<CrmInvoiceImportJob>(entity =>
        {
            entity.ToTable("crmInvoiceImportJob");

            entity.Property(e => e.Id)
                .ValueGeneratedNever()
                .HasColumnName("id");
            entity.Property(e => e.IgnoreHeader).HasDefaultValue(true);
            entity.Property(e => e.LastUpdateTime).HasColumnType("datetime");
            entity.Property(e => e.ProductCategoryId).HasColumnName("productCategoryId");
            entity.Property(e => e.StartTime).HasColumnType("datetime");

            entity.HasOne(d => d.BizDomain).WithMany(p => p.CrmInvoiceImportJobs)
                .HasForeignKey(d => d.BizDomainId)
                .HasConstraintName("FK_crmInvoiceImportJob_accBizDomain");
        });

        modelBuilder.Entity<CrmInvoiceImportJobDatum>(entity =>
        {
            entity.ToTable("crmInvoiceImportJobData");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.ImportTime).HasColumnType("datetime");

            entity.HasOne(d => d.ImportJob).WithMany(p => p.CrmInvoiceImportJobData)
                .HasForeignKey(d => d.ImportJobId)
                .HasConstraintName("FK_crmInvoiceImportJobData_crmInvoiceImportJob");
        });

        modelBuilder.Entity<CrmInvoiceItem>(entity =>
        {
            entity.ToTable("crmInvoiceItem", tb => tb.HasTrigger("trgCrmInvoiceItemDealPrice"));

            entity.HasIndex(e => e.InvoiceId, "IX_crmInvoiceItem_InvoiceId_ProductId_UnitPrice_Quantity").HasFillFactor(80);

            entity.HasIndex(e => e.ProductId, "IX_crmInvoiceItem_ProductId_InvoiceId_UnitPrice_Quantity_Discount").HasFillFactor(80);

            entity.HasIndex(e => e.Rv, "IX_crmInvoiceItem_rv").HasFillFactor(80);

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.Discount).HasColumnType("decimal(27, 7)");
            entity.Property(e => e.DiscountPercent).HasColumnType("decimal(5, 2)");
            entity.Property(e => e.ProductCode).HasMaxLength(50);
            entity.Property(e => e.Rv)
                .IsRowVersion()
                .IsConcurrencyToken()
                .HasColumnName("rv");
            entity.Property(e => e.SourceTypeId).HasDefaultValue(1);
            entity.Property(e => e.Title).HasMaxLength(300);
            entity.Property(e => e.TitleForInvoice).HasMaxLength(300);
            entity.Property(e => e.TotalPrice)
                .HasComputedColumnSql("([UnitPrice]*replace(rtrim(replace(replace(rtrim(replace(CONVERT([varchar](20),CONVERT([decimal](27,7),[Quantity])),'0',' ')),' ','0'),'.',' ')),' ','.')-[Discount])", false)
                .HasColumnType("decimal(38, 6)");
            entity.Property(e => e.Unit).HasMaxLength(50);
            entity.Property(e => e.UnitPrice).HasColumnType("decimal(27, 7)");
            entity.Property(e => e.VariantTitle).HasMaxLength(300);

            entity.HasOne(d => d.Invoice).WithMany(p => p.CrmInvoiceItems)
                .HasForeignKey(d => d.InvoiceId)
                .HasConstraintName("FK__crmInvoic__Invoi__2DF2B798");
        });

        modelBuilder.Entity<CrmKeepInTouchCapacity>(entity =>
        {
            entity.ToTable("CrmKeepInTouchCapacity");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.Email)
                .HasMaxLength(50)
                .HasDefaultValue("");
            entity.Property(e => e.IsCsmanager).HasColumnName("IsCSManager");
            entity.Property(e => e.UserType).HasDefaultValue((byte)1);
            entity.Property(e => e.WorkMobile).HasDefaultValue("");
            entity.Property(e => e.WorkPhone).HasDefaultValue("");
        });

        modelBuilder.Entity<CrmKeepInTouchRule>(entity =>
        {
            entity.ToTable("CrmKeepInTouchRule");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.LastInvokeTime).HasColumnType("datetime");
        });

        modelBuilder.Entity<CrmLabel>(entity =>
        {
            entity.ToTable("crmLabel");

            entity.HasIndex(e => e.BizdomainId, "IX_crmLabel_BizdomainId").HasFillFactor(80);

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.RegisterTime)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
        });

        modelBuilder.Entity<CrmLastViewed>(entity =>
        {
            entity.ToTable("crmLastViewed");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.TimeStamp).HasColumnType("datetime");
        });

        modelBuilder.Entity<CrmLog>(entity =>
        {
            entity.ToTable("crmLog");

            entity.HasIndex(e => new { e.BizdomainId, e.ContactId, e.DealId, e.CaseId, e.ActivityId, e.IsFailed, e.IsAppLog }, "IX_crmLog_BizdomainId_ContactId_DealId_CaseId_ActivityId_IsFailed_IsAppLog").HasFillFactor(80);

            entity.HasIndex(e => new { e.BizdomainId, e.UserId, e.IsAppLog, e.Type }, "IX_crmLog_IsAppLog_BizdomainId_RegisterTime").HasFillFactor(80);

            entity.HasIndex(e => e.RegisterTime, "IX_crmLog_RegisterTime").HasFillFactor(80);

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.Ip)
                .HasMaxLength(300)
                .IsUnicode(false)
                .HasColumnName("IP");
            entity.Property(e => e.Message).HasDefaultValue("");
            entity.Property(e => e.RegisterTime)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.Type)
                .HasMaxLength(300)
                .IsUnicode(false);
        });

        modelBuilder.Entity<CrmLostReason>(entity =>
        {
            entity.ToTable("crmLostReason");

            entity.HasIndex(e => e.BizDomainId, "IX_crmLostReason_BizDomainId");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.Color)
                .HasMaxLength(20)
                .HasDefaultValue("");
            entity.Property(e => e.RegisterTime)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
        });

        modelBuilder.Entity<CrmManagerQuote>(entity =>
        {
            entity.ToTable("crmManagerQuote");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.LastUpdateTime).HasColumnType("datetime");
            entity.Property(e => e.RegisterTime).HasColumnType("datetime");

            entity.HasOne(d => d.BizDomain).WithMany(p => p.CrmManagerQuotes)
                .HasForeignKey(d => d.BizDomainId)
                .HasConstraintName("FK__crmManage__BizDo__7EBB0398");
        });

        modelBuilder.Entity<CrmManagerQuoteReceiver>(entity =>
        {
            entity.HasKey(e => new { e.ReceiverId, e.ManagerQuoteId });

            entity.ToTable("crmManagerQuoteReceiver");

            entity.Property(e => e.ResponseTime).HasColumnType("datetime");

            entity.HasOne(d => d.ManagerQuote).WithMany(p => p.CrmManagerQuoteReceivers)
                .HasForeignKey(d => d.ManagerQuoteId)
                .HasConstraintName("FK__crmManage__Manag__4C959F6C");
        });

        modelBuilder.Entity<CrmNoteTag>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_crmNoteTags");

            entity.ToTable("crmNoteTag");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.RegisterTime).HasColumnType("datetime");
        });

        modelBuilder.Entity<CrmNp>(entity =>
        {
            entity.ToTable("crmNPS");

            entity.HasIndex(e => e.RegisterTime, "IX_crmNPS_RegisterTime").HasFillFactor(80);

            entity.HasIndex(e => new { e.UserId, e.RegisterTime }, "IX_crmNPS_UserId_RegisterTime").HasFillFactor(80);

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.Options).HasDefaultValue("{}");
            entity.Property(e => e.RegisterTime)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
        });

        modelBuilder.Entity<CrmPayment>(entity =>
        {
            entity.ToTable("crmPayment");

            entity.Property(e => e.Id).HasDefaultValueSql("(newid())");
            entity.Property(e => e.LastUpdateTime).HasColumnType("datetime");
            entity.Property(e => e.RegisterTime).HasColumnType("datetime");
        });

        modelBuilder.Entity<CrmPermission>(entity =>
        {
            entity.ToTable("crmPermission");

            entity.HasIndex(e => new { e.BizdomainId, e.IsRegular }, "IX_crmPermission_BizdomainId_IsRegular");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.Permissions)
                .IsUnicode(false)
                .HasDefaultValue("");
            entity.Property(e => e.Title).HasMaxLength(300);
        });

        modelBuilder.Entity<CrmPipeline>(entity =>
        {
            entity.ToTable("crmPipeline");

            entity.HasIndex(e => new { e.BizdomainId, e.IsDeleted }, "IX_crmPipeline_BizdomainId_IsDeleted").HasFillFactor(80);

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.Options).HasDefaultValue("{}");
            entity.Property(e => e.RegisterTime)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.RottenDay).HasDefaultValue(-1);
        });

        modelBuilder.Entity<CrmPipelineStage>(entity =>
        {
            entity.ToTable("crmPipelineStage");

            entity.HasIndex(e => e.PipelineId, "IX_crmPipelineStage_PipelineId_Title_Color_Index_IsDeleted").HasFillFactor(80);

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.Color).HasDefaultValue("");
            entity.Property(e => e.Probability).HasDefaultValue((byte)100);
        });

        modelBuilder.Entity<CrmPoll>(entity =>
        {
            entity.ToTable("crmPoll");

            entity.HasIndex(e => new { e.BizDomainId, e.IsDeleted }, "IX_crmPoll_BizDomainId_IsDeleted").HasFillFactor(80);

            entity.HasIndex(e => e.Code, "UQ_crmPoll_Code").IsUnique();

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.Code).ValueGeneratedOnAdd();
            entity.Property(e => e.RegisterTime).HasColumnType("datetime");
            entity.Property(e => e.Title).HasMaxLength(50);
        });

        modelBuilder.Entity<CrmProduct>(entity =>
        {
            entity.ToTable("crmProduct");

            entity.HasIndex(e => new { e.BizDomainId, e.Code }, "IX_crmProduct_BizDomainId_Code").HasFillFactor(80);

            entity.HasIndex(e => new { e.BizDomainId, e.IsDeleted }, "IX_crmProduct_BizDomainId_IsDeleted").HasFillFactor(80);

            entity.HasIndex(e => e.ProductCategoryId, "IX_crmProduct_ProductCategoryId").HasFillFactor(80);

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.Code).HasMaxLength(300);
            entity.Property(e => e.DidarId).ValueGeneratedOnAdd();
            entity.Property(e => e.Fields).HasDefaultValue("{}");
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.Title).HasMaxLength(300);
            entity.Property(e => e.TitleForInvoice)
                .HasMaxLength(300)
                .HasDefaultValue("");
            entity.Property(e => e.Unit).HasMaxLength(50);
            entity.Property(e => e.UnitPrice).HasColumnType("decimal(27, 7)");
            entity.Property(e => e.VisibilityType).HasDefaultValue((byte)1);
        });

        modelBuilder.Entity<CrmProductCategory>(entity =>
        {
            entity.ToTable("crmProductCategory");

            entity.HasIndex(e => new { e.BizdomainId, e.IsDeleted }, "IX_crmProductCategory_BizdomainId_IsDeleted").HasFillFactor(80);

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.Title)
                .HasMaxLength(300)
                .HasDefaultValue("");
        });

        modelBuilder.Entity<CrmProductImportJob>(entity =>
        {
            entity.ToTable("crmProductImportJob");

            entity.Property(e => e.Id)
                .ValueGeneratedNever()
                .HasColumnName("id");
            entity.Property(e => e.IgnoreHeader).HasDefaultValue(true);
            entity.Property(e => e.LastUpdateTime).HasColumnType("datetime");
            entity.Property(e => e.ProductCategoryId).HasColumnName("productCategoryId");
            entity.Property(e => e.StartTime).HasColumnType("datetime");

            entity.HasOne(d => d.BizDomain).WithMany(p => p.CrmProductImportJobs)
                .HasForeignKey(d => d.BizDomainId)
                .HasConstraintName("FK_crmProductImportJob_accBizDomain");
        });

        modelBuilder.Entity<CrmProductImportJobDatum>(entity =>
        {
            entity.ToTable("crmProductImportJobData");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.ImportTime).HasColumnType("datetime");

            entity.HasOne(d => d.ImportJob).WithMany(p => p.CrmProductImportJobData)
                .HasForeignKey(d => d.ImportJobId)
                .HasConstraintName("FK_crmProductImportJobData_crmProductImportJob");
        });

        modelBuilder.Entity<CrmProductPrice>(entity =>
        {
            entity.ToTable("crmProductPrice");

            entity.HasIndex(e => e.CurrencyId, "IX_ProductPrice_CurrencyId_Idx");

            entity.HasIndex(e => e.ProductId, "IX_ProductPrice_ProductId_Idx");

            entity.Property(e => e.Price).HasColumnType("decimal(27, 7)");

            entity.HasOne(d => d.Currency).WithMany(p => p.CrmProductPrices)
                .HasForeignKey(d => d.CurrencyId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_CrmProductPrice_CrmCurrency");

            entity.HasOne(d => d.Product).WithMany(p => p.CrmProductPrices)
                .HasForeignKey(d => d.ProductId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_CrmProductPrice_CrmProduct");
        });

        modelBuilder.Entity<CrmProductVariant>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__CrmProdu__3214EC076C372BE1");

            entity.ToTable("CrmProductVariant");

            entity.HasIndex(e => e.ProductId, "IX_CrmProductVariant_ProductId");

            entity.HasIndex(e => new { e.ProductId, e.VariantCode }, "IX_Unique_ProductId_VariantCode")
                .IsUnique()
                .HasFilter("([IsDeleted]=(0))");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.Title).HasMaxLength(300);
            entity.Property(e => e.TitleForInvoice).HasMaxLength(300);
            entity.Property(e => e.UnitPrice).HasColumnType("decimal(27, 7)");
            entity.Property(e => e.VariantDidarId).ValueGeneratedOnAdd();

            entity.HasOne(d => d.Product).WithMany(p => p.CrmProductVariants)
                .HasForeignKey(d => d.ProductId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_CrmProductVariant_CrmProduct");
        });

        modelBuilder.Entity<CrmPush>(entity =>
        {
            entity.ToTable("crmPush");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.ExpirationTime)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.RegisterTime)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
        });

        modelBuilder.Entity<CrmSaleTarget>(entity =>
        {
            entity.ToTable("crmSaleTarget");

            entity.HasIndex(e => new { e.BizDomainId, e.OwnerId, e.SimpleStartDate }, "UQ_crmSaleTarget_BizDomainId_OwnerId_SimpleStartDate")
                .IsUnique()
                .HasFillFactor(80);

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.ClosedValue)
                .HasComputedColumnSql("([dbo].[crmGetSaleTargetClosedValue]([BizDomainId],[OwnerId],[StartDate],[EndDate]))", false)
                .HasColumnType("decimal(27, 7)");
            entity.Property(e => e.EndDate).HasColumnType("datetime");
            entity.Property(e => e.SimpleStartDate).HasComputedColumnSql("(CONVERT([date],[StartDate],(0)))", false);
            entity.Property(e => e.StartDate).HasColumnType("datetime");
        });

        modelBuilder.Entity<CrmSegment>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_crmSegme");

            entity.ToTable("crmSegment");

            entity.HasIndex(e => e.BizDomainId, "IX_crmSegment_BizDomainId").HasFillFactor(80);

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.BackgroundColor)
                .HasMaxLength(10)
                .HasDefaultValue("000000");
            entity.Property(e => e.FontColor)
                .HasMaxLength(10)
                .HasDefaultValue("FFFFFF");
            entity.Property(e => e.Title).HasMaxLength(50);
        });

        modelBuilder.Entity<CrmSourceType>(entity =>
        {
            entity.HasKey(e => e.Id).IsClustered(false);

            entity.ToTable("crmSourceType");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.Title).HasMaxLength(200);
        });

        modelBuilder.Entity<CrmTag>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_crmTags");

            entity.ToTable("crmTag");

            entity.HasIndex(e => new { e.BizDomainId, e.IsDeleted }, "crmTag_BizDomainId_IsDeleted").HasFillFactor(80);

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.Color)
                .HasMaxLength(20)
                .HasDefaultValue("");
            entity.Property(e => e.RegisterTime).HasColumnType("datetime");
        });

        modelBuilder.Entity<CrmTeam>(entity =>
        {
            entity.ToTable("crmTeam");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.Description).HasDefaultValue("");
        });

        modelBuilder.Entity<CrmTeamMember>(entity =>
        {
            entity.ToTable("crmTeamMember");

            entity.HasIndex(e => new { e.TeamId, e.UserId }, "IX_crmTeamMember_TeamId_UserId").HasFillFactor(80);

            entity.Property(e => e.Id).HasDefaultValueSql("(newid())");
        });

        modelBuilder.Entity<CrmTicket>(entity =>
        {
            entity.ToTable("crmTicket");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.CompletedTime).HasColumnType("datetime");
            entity.Property(e => e.CreateTime).HasColumnType("datetime");
            entity.Property(e => e.Description).HasDefaultValue("");
            entity.Property(e => e.LastedUpdate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.SendSms).HasColumnName("SendSMS");
            entity.Property(e => e.TicketGroupId).HasDefaultValue(new Guid("00000000-0000-0000-0000-000000000000"));
        });

        modelBuilder.Entity<CrmTicketGroup>(entity =>
        {
            entity.ToTable("crmTicketGroup");

            entity.Property(e => e.Id).ValueGeneratedNever();
        });

        modelBuilder.Entity<CrmUsedDiscount>(entity =>
        {
            entity.ToTable("crmUsedDiscount");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.RegisterTime)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
        });

        modelBuilder.Entity<CrmUserFeedBack>(entity =>
        {
            entity.ToTable("crmUserFeedBack");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.RegisterTime).HasColumnType("datetime");
        });

        modelBuilder.Entity<CrmVariantPrice>(entity =>
        {
            entity.ToTable("CrmVariantPrice");

            entity.HasIndex(e => e.CurrencyId, "IX_VariantPrice_CurrencyId_Idx");

            entity.HasIndex(e => e.VariantId, "IX_VariantPrice_ProductId_Idx");

            entity.Property(e => e.Price).HasColumnType("decimal(27, 7)");

            entity.HasOne(d => d.Currency).WithMany(p => p.CrmVariantPrices)
                .HasForeignKey(d => d.CurrencyId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_VariantPrice_CrmCurrency");

            entity.HasOne(d => d.Variant).WithMany(p => p.CrmVariantPrices)
                .HasForeignKey(d => d.VariantId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_VariantPrice_CrmProductVariant");
        });

        modelBuilder.Entity<CrmVisibility>(entity =>
        {
            entity.ToTable("crmVisibility");

            entity.HasIndex(e => new { e.BizdomainId, e.IsDefault }, "IX_crmVisibility_BizdomainId_IsDefault");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.CardDefaultType).HasDefaultValue((byte)1);
            entity.Property(e => e.CompanyDefaultType).HasDefaultValue((byte)1);
            entity.Property(e => e.DealDefaultType).HasDefaultValue((byte)1);
            entity.Property(e => e.IsDefault).HasDefaultValue(false);
            entity.Property(e => e.PersonDefaultType).HasDefaultValue((byte)1);
            entity.Property(e => e.ProductDefaultType).HasDefaultValue((byte)1);
            entity.Property(e => e.Title).HasMaxLength(300);
        });

        modelBuilder.Entity<CrmWebForm>(entity =>
        {
            entity.ToTable("crmWebForm");

            entity.HasIndex(e => new { e.BizdomainId, e.IsDeleted }, "IX_crmWebForm_BizdomainId_IsDeleted").HasFillFactor(80);

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.EmailOwnerEnabled).HasDefaultValue(true);
            entity.Property(e => e.Fields).HasDefaultValue("[]");
            entity.Property(e => e.LastUpdateTime)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.RedirectUrl)
                .HasMaxLength(2000)
                .HasDefaultValue("");
            entity.Property(e => e.RegisterDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.Statistics).HasDefaultValue("{}");
            entity.Property(e => e.Title).HasMaxLength(150);
            entity.Property(e => e.TitlePrefix)
                .HasMaxLength(150)
                .HasDefaultValue("");
            entity.Property(e => e.ViewOptions).HasDefaultValue("{}");
        });

        modelBuilder.Entity<CrmWebFormOwner>(entity =>
        {
            entity.ToTable("crmWebFormOwner");

            entity.Property(e => e.Id).HasDefaultValueSql("(newid())");
            entity.Property(e => e.IsOwner).HasDefaultValue(true);
        });

        modelBuilder.Entity<CrmWiki>(entity =>
        {
            entity.ToTable("crmWiki");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.LastUpdateTime).HasColumnType("datetime");
            entity.Property(e => e.RegisterTime).HasColumnType("datetime");

            entity.HasOne(d => d.BizDomain).WithMany(p => p.CrmWikis)
                .HasForeignKey(d => d.BizDomainId)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("FK__crmWiki__BizDoma__743D7525");
        });

        modelBuilder.Entity<CtCategory>(entity =>
        {
            entity.HasKey(e => e.CategoryId);

            entity.ToTable("CtCategory");

            entity.Property(e => e.CategoryId).ValueGeneratedNever();
            entity.Property(e => e.CustomUrl)
                .HasMaxLength(300)
                .HasDefaultValue("");
            entity.Property(e => e.Key)
                .HasMaxLength(50)
                .HasDefaultValue("00000000-0000-0000-0000-000000000000");
            entity.Property(e => e.PictureUrl).HasDefaultValue("");
        });

        modelBuilder.Entity<CtCategoryMapping>(entity =>
        {
            entity.HasKey(e => new { e.OldCategoryId, e.NewCategoryId });

            entity.ToTable("CtCategoryMapping");
        });

        modelBuilder.Entity<CtLocalizedCategory>(entity =>
        {
            entity.HasKey(e => new { e.CategoryId, e.Language });

            entity.ToTable("CtLocalizedCategory");

            entity.Property(e => e.Language).HasMaxLength(10);
        });

        modelBuilder.Entity<CtObjectCategory>(entity =>
        {
            entity.HasKey(e => new { e.CategoryId, e.ItemId });

            entity.ToTable("CtObjectCategory");

            entity.HasIndex(e => new { e.ItemId, e.CategoryId }, "IX_CtObjectCategory_ItemId_CategoryId").HasFillFactor(80);

            entity.Property(e => e.TypeId).HasDefaultValue("");
        });

        modelBuilder.Entity<CtfCustomField>(entity =>
        {
            entity.ToTable("ctfCustomField");

            entity.HasIndex(e => new { e.Key, e.BizDomainId, e.Type }, "IX_Key_BizDomainId_Type").IsUnique();

            entity.HasIndex(e => e.BizDomainId, "IX_ctfCustomField_BizDomainId");

            entity.Property(e => e.Id).HasDefaultValueSql("(newid())");
            entity.Property(e => e.Key).HasMaxLength(50);
            entity.Property(e => e.Options).HasDefaultValue("[]");
            entity.Property(e => e.ViewOptions).HasDefaultValue("{}");

            entity.HasOne(d => d.BizDomain).WithMany(p => p.CtfCustomFields)
                .HasForeignKey(d => d.BizDomainId)
                .HasConstraintName("FK_ctfCustomField_accBizDomain");
        });

        modelBuilder.Entity<CtfCustomFieldValue>(entity =>
        {
            entity.ToTable("ctfCustomFieldValue");

            entity.HasIndex(e => new { e.BizDomainId, e.ObjectId }, "IX_ctfCustomFieldValue_BizDomainId_ObjectId_CustomFieldId_Value_IntValue").HasFillFactor(80);

            entity.HasIndex(e => new { e.CustomFieldId, e.ObjectId }, "iu_ctfCustomFieldValue_CustomFieldId_ObjectId")
                .IsUnique()
                .HasFillFactor(80);

            entity.Property(e => e.Id).HasDefaultValueSql("(newid())");
            entity.Property(e => e.IntValue).HasComputedColumnSql("(TRY_CAST([Value] AS [bigint]))", true);

            entity.HasOne(d => d.CustomField).WithMany(p => p.CtfCustomFieldValues)
                .HasForeignKey(d => d.CustomFieldId)
                .HasConstraintName("FK_ctfCustomFieldValue_ctfCustomField");
        });

        modelBuilder.Entity<Deal>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Deal__3214EC070A48F463");

            entity.ToTable("Deal", "KeepInTouch");

            entity.HasOne(d => d.DealNavigation).WithMany(p => p.Deals)
                .HasForeignKey(d => d.DealId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Deal_crmDeal");
        });

        modelBuilder.Entity<DidarFile>(entity =>
        {
            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.Extension).HasMaxLength(10);
            entity.Property(e => e.FileName).HasMaxLength(200);
        });

        modelBuilder.Entity<DidarLog>(entity =>
        {
            entity.ToTable("DidarLog");

            entity.HasIndex(e => e.BizdomainId, "IX_DidarLog_BizdomainId").HasFillFactor(80);

            entity.Property(e => e.RegisterDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
        });

        modelBuilder.Entity<DplContent>(entity =>
        {
            entity.ToTable("dplContent");

            entity.Property(e => e.Id)
                .ValueGeneratedNever()
                .HasColumnName("id");
            entity.Property(e => e.SubsystemId).HasColumnName("subsystemId");

            entity.HasOne(d => d.Subsystem).WithMany(p => p.DplContents)
                .HasForeignKey(d => d.SubsystemId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_dplContent_dplSubsystems");
        });

        modelBuilder.Entity<DplContentLocalization>(entity =>
        {
            entity.HasKey(e => new { e.ContentId, e.Language });

            entity.ToTable("dplContentLocalization");

            entity.HasOne(d => d.Content).WithMany(p => p.DplContentLocalizations)
                .HasForeignKey(d => d.ContentId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_dplContentLocalization_dplContent");
        });

        modelBuilder.Entity<DplContentSetting>(entity =>
        {
            entity.HasKey(e => new { e.ContentId, e.Name });

            entity.ToTable("dplContentSettings");

            entity.Property(e => e.Name).HasMaxLength(100);
        });

        modelBuilder.Entity<DplSubsystem>(entity =>
        {
            entity.HasKey(e => e.SubsystemId);

            entity.ToTable("dplSubsystems");

            entity.Property(e => e.SubsystemId).ValueGeneratedNever();
            entity.Property(e => e.Prefix).HasMaxLength(50);
        });

        modelBuilder.Entity<DplSubsystemLocalization>(entity =>
        {
            entity.HasKey(e => new { e.SubsystemId, e.Language });

            entity.ToTable("dplSubsystemLocalizations");

            entity.Property(e => e.Name).HasMaxLength(200);

            entity.HasOne(d => d.Subsystem).WithMany(p => p.DplSubsystemLocalizations)
                .HasForeignKey(d => d.SubsystemId)
                .HasConstraintName("FK_dplSubsystemLocalizations_dplSubsystems");
        });

        modelBuilder.Entity<DplSubsystemSetting>(entity =>
        {
            entity.HasKey(e => new { e.SubsystemId, e.Name });

            entity.ToTable("dplSubsystemSettings");

            entity.Property(e => e.Name).HasMaxLength(50);
        });

        modelBuilder.Entity<DynamicMessage>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("DynamicMessage", "sms");

            entity.Property(e => e.Id).ValueGeneratedOnAdd();
        });

        modelBuilder.Entity<FaqItem>(entity =>
        {
            entity.ToTable("FaqItem");

            entity.Property(e => e.Id).ValueGeneratedNever();
        });

        modelBuilder.Entity<FaqLocalizedItem>(entity =>
        {
            entity.HasKey(e => new { e.Id, e.Language });

            entity.ToTable("FaqLocalizedItem");

            entity.Property(e => e.Language).HasMaxLength(50);
        });

        modelBuilder.Entity<FusCommonUser>(entity =>
        {
            entity.ToTable("fusCommonUser");

            entity.HasIndex(e => new { e.UserName, e.Status }, "IX_fusCommonUser_UserName_Status");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.LastLogin).HasColumnType("smalldatetime");
            entity.Property(e => e.Md5hash)
                .HasDefaultValue("")
                .HasColumnName("MD5Hash");
            entity.Property(e => e.Password).HasMaxLength(50);
            entity.Property(e => e.RegisterDate).HasColumnType("smalldatetime");
            entity.Property(e => e.Status).HasDefaultValue(1);
            entity.Property(e => e.TokenData)
                .IsUnicode(false)
                .HasDefaultValue("");
            entity.Property(e => e.UserName).HasMaxLength(50);
        });

        modelBuilder.Entity<FusGroup>(entity =>
        {
            entity.ToTable("fusGroup");

            entity.Property(e => e.Id)
                .ValueGeneratedNever()
                .HasColumnName("id");
            entity.Property(e => e.Name).HasColumnName("name");

            entity.HasMany(d => d.Users).WithMany(p => p.Groups)
                .UsingEntity<Dictionary<string, object>>(
                    "FusGroupUser",
                    r => r.HasOne<FusCommonUser>().WithMany()
                        .HasForeignKey("UserId")
                        .HasConstraintName("FK_fusGroupUser_fusCommonUser"),
                    l => l.HasOne<FusGroup>().WithMany()
                        .HasForeignKey("GroupId")
                        .HasConstraintName("FK_fusGroupUser_fusGroup"),
                    j =>
                    {
                        j.HasKey("GroupId", "UserId");
                        j.ToTable("fusGroupUser");
                        j.IndexerProperty<Guid>("GroupId").HasColumnName("groupId");
                        j.IndexerProperty<Guid>("UserId").HasColumnName("userId");
                    });
        });

        modelBuilder.Entity<GalAlbome>(entity =>
        {
            entity.ToTable("galAlbome");

            entity.Property(e => e.Id).ValueGeneratedNever();
        });

        modelBuilder.Entity<GalLocalizedAlbome>(entity =>
        {
            entity.HasKey(e => new { e.Id, e.Language }).HasName("PK_galLocalizedAlbom");

            entity.ToTable("galLocalizedAlbome");

            entity.Property(e => e.Temp5).HasDefaultValue("");

            entity.HasOne(d => d.IdNavigation).WithMany(p => p.GalLocalizedAlbomes)
                .HasForeignKey(d => d.Id)
                .HasConstraintName("FK_galLocalizedAlbom_galAlbome");
        });

        modelBuilder.Entity<GalLocalizedMedium>(entity =>
        {
            entity.HasKey(e => new { e.Id, e.Language });

            entity.ToTable("galLocalizedMedia");

            entity.HasOne(d => d.IdNavigation).WithMany(p => p.GalLocalizedMedia)
                .HasForeignKey(d => d.Id)
                .HasConstraintName("FK_galLocalizedMedia_galMedia");
        });

        modelBuilder.Entity<GalMedium>(entity =>
        {
            entity.ToTable("galMedia");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.SourceUrl).HasColumnName("SourceURL");

            entity.HasOne(d => d.Albome).WithMany(p => p.GalMedia)
                .HasForeignKey(d => d.AlbomeId)
                .HasConstraintName("FK_galMedia_galAlbome");
        });

        modelBuilder.Entity<Importsampletable>(entity =>
        {
            entity.ToTable("importsampletable");

            entity.Property(e => e.Id).HasDefaultValueSql("(newid())");
            entity.Property(e => e.Code)
                .HasMaxLength(200)
                .HasColumnName("code");
            entity.Property(e => e.Title).HasMaxLength(200);
        });

        modelBuilder.Entity<Inbox>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("Inbox", "sms");

            entity.Property(e => e.Id).ValueGeneratedOnAdd();
            entity.Property(e => e.SenderNumber).HasMaxLength(15);
        });

        modelBuilder.Entity<InvInvoice>(entity =>
        {
            entity.ToTable("invInvoice");

            entity.Property(e => e.Id).HasDefaultValueSql("(newid())");
            entity.Property(e => e.Number).ValueGeneratedOnAdd();
            entity.Property(e => e.RegisterDate).HasColumnType("datetime");
        });

        modelBuilder.Entity<InvInvoiceItem>(entity =>
        {
            entity.ToTable("invInvoiceItem");

            entity.Property(e => e.Id).HasDefaultValueSql("(newid())");

            entity.HasOne(d => d.Invoice).WithMany(p => p.InvInvoiceItems)
                .HasForeignKey(d => d.InvoiceId)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("FK__invInvoic__Invoi__515A5489");
        });

        modelBuilder.Entity<InvoiceRequest>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_Acc_InvoiceRequest");

            entity.ToTable("InvoiceRequest", "Accounting");

            entity.HasIndex(e => new { e.BizdomainProviderId, e.FiscalYear, e.InvoiceType, e.InvoiceNumber }, "UK_Acc_InvoiceRequest");

            entity.Property(e => e.ErrorMessage).HasMaxLength(250);
            entity.Property(e => e.InvoiceNumber).HasMaxLength(100);
            entity.Property(e => e.QuoteNumber).HasMaxLength(100);
        });

        modelBuilder.Entity<InvoiceSummary>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_Acc_InvoiceSummary");

            entity.ToTable("InvoiceSummary", "Accounting");

            entity.HasIndex(e => new { e.BizDomainId, e.FiscalYear, e.InvoiceType }, "IX_Acc_InvoiceSummary_Biz_Fiscal_Type");

            entity.HasIndex(e => new { e.BizDomainId, e.DealId }, "IX_InvoiceSummary_BizDomainId_DealId");

            entity.HasIndex(e => new { e.BizdomainProviderId, e.ThirdPartyInvoiceId }, "UK_InvoiceSummary_BizdomainProviderId_InvoiceId").IsUnique();

            entity.Property(e => e.CreatedOn).HasColumnType("datetime");
            entity.Property(e => e.FinalAdjustmentPrice).HasColumnType("decimal(27, 7)");
            entity.Property(e => e.FinalPrice).HasColumnType("decimal(27, 7)");
            entity.Property(e => e.InvoiceFormattedNumber).HasMaxLength(50);
            entity.Property(e => e.InvoiceNumber).HasMaxLength(30);
            entity.Property(e => e.QuoteFormattedNumber).HasMaxLength(50);
            entity.Property(e => e.QuoteNumber).HasMaxLength(30);
            entity.Property(e => e.ThirdPartyInvoiceId).HasMaxLength(100);

            entity.HasOne(d => d.BizdomainProvider).WithMany(p => p.InvoiceSummaries)
                .HasForeignKey(d => d.BizdomainProviderId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_InvoiceSummary_BizdomainProvider");
        });

        modelBuilder.Entity<ItmBusinessItem>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_itmBizItem");

            entity.ToTable("itmBusinessItem");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.Email).HasDefaultValue("");
            entity.Property(e => e.EndDate).HasColumnType("smalldatetime");
            entity.Property(e => e.ProductType).HasMaxLength(200);
            entity.Property(e => e.StartDate).HasColumnType("smalldatetime");
            entity.Property(e => e.TrackingCode).HasDefaultValue(-1);
        });

        modelBuilder.Entity<ItmContentItem>(entity =>
        {
            entity.ToTable("itmContentItem");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.ExpirationDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("smalldatetime");
            entity.Property(e => e.PublishDate).HasColumnType("smalldatetime");

            entity.HasOne(d => d.IdNavigation).WithOne(p => p.ItmContentItem)
                .HasForeignKey<ItmContentItem>(d => d.Id)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_itmContentItem_itmGeneralItem");
        });

        modelBuilder.Entity<ItmEditHistory>(entity =>
        {
            entity.ToTable("itmEditHistory");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.UpdateTime).HasColumnType("datetime");
        });

        modelBuilder.Entity<ItmExtendedSubsystem>(entity =>
        {
            entity.HasKey(e => e.SubsystemId);

            entity.ToTable("itmExtendedSubsystem");

            entity.Property(e => e.SubsystemId).ValueGeneratedNever();
        });

        modelBuilder.Entity<ItmGeneralItem>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_gitmItem");

            entity.ToTable("itmGeneralItem");

            entity.HasIndex(e => e.Code, "IX_itmGeneralItem_Code").HasFillFactor(80);

            entity.Property(e => e.Id)
                .ValueGeneratedNever()
                .HasColumnName("id");
            entity.Property(e => e.CustomStatus).HasDefaultValue(4);
            entity.Property(e => e.CustomType).HasDefaultValue("");
            entity.Property(e => e.IsPublicVisible).HasDefaultValue(true);
            entity.Property(e => e.LastUpdateTime).HasColumnType("smalldatetime");
            entity.Property(e => e.Rank).HasColumnName("rank");
            entity.Property(e => e.RegisterTime).HasColumnType("smalldatetime");
        });

        modelBuilder.Entity<ItmGeneralItemLocalized>(entity =>
        {
            entity.HasKey(e => e.AutoId);

            entity.ToTable("itmGeneralItemLocalized");

            entity.HasIndex(e => e.Id, "IX_itmGeneralItemLocalized_Id").HasFillFactor(80);

            entity.HasIndex(e => new { e.Language, e.Id, e.AutoId }, "IX_itmGeneralItemLocalized_Language_Id_autoId").HasFillFactor(80);

            entity.Property(e => e.AutoId)
                .HasDefaultValueSql("(newid())")
                .HasColumnName("autoId");

            entity.HasOne(d => d.IdNavigation).WithMany(p => p.ItmGeneralItemLocalizeds)
                .HasForeignKey(d => d.Id)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_itmGeneralItemLocalized_itmGeneralItem");
        });

        modelBuilder.Entity<ItmGiftItem>(entity =>
        {
            entity.HasKey(e => e.ItemId);

            entity.ToTable("itmGiftItem");

            entity.Property(e => e.ItemId).ValueGeneratedNever();
        });

        modelBuilder.Entity<ItmItemReferrerKeyword>(entity =>
        {
            entity.HasKey(e => new { e.KeywordId, e.ItemId });

            entity.ToTable("itmItemReferrerKeyword");
        });

        modelBuilder.Entity<ItmLastVisitedItem>(entity =>
        {
            entity.HasKey(e => new { e.ItemId, e.OwnerId });

            entity.ToTable("itmLastVisitedItem");

            entity.Property(e => e.VisitTime).HasColumnType("datetime");
        });

        modelBuilder.Entity<ItmReferrerKeyword>(entity =>
        {
            entity.ToTable("itmReferrerKeyword");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.Keyword).HasMaxLength(400);
            entity.Property(e => e.LastReferTime).HasColumnType("datetime");
        });

        modelBuilder.Entity<ItmTypeMetaDatum>(entity =>
        {
            entity.HasKey(e => e.TypeId);

            entity.ToTable("itmTypeMetaData");

            entity.Property(e => e.TypeId).ValueGeneratedNever();
        });

        modelBuilder.Entity<LblLabel>(entity =>
        {
            entity.ToTable("lblLabel");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.BgColor).HasMaxLength(50);
            entity.Property(e => e.TextColor).HasMaxLength(50);
            entity.Property(e => e.Title).HasMaxLength(100);

            entity.HasOne(d => d.BizDomain).WithMany(p => p.LblLabels)
                .HasForeignKey(d => d.BizDomainId)
                .HasConstraintName("FK_lblLabel_accBizDomain");
        });

        modelBuilder.Entity<LblLabelObject>(entity =>
        {
            entity.HasKey(e => new { e.LabelId, e.ObjectId });

            entity.ToTable("lblLabelObject");

            entity.HasOne(d => d.Label).WithMany(p => p.LblLabelObjects)
                .HasForeignKey(d => d.LabelId)
                .HasConstraintName("FK_lblLabelObject_lblLabel");
        });

        modelBuilder.Entity<LblUserLabelSetting>(entity =>
        {
            entity.HasKey(e => new { e.LabelId, e.OwnerId });

            entity.ToTable("lblUserLabelSettings");

            entity.HasOne(d => d.Label).WithMany(p => p.LblUserLabelSettings)
                .HasForeignKey(d => d.LabelId)
                .HasConstraintName("FK_lblUserLabelSettings_lblLabel");
        });

        modelBuilder.Entity<LckLock>(entity =>
        {
            entity.HasKey(e => new { e.Key, e.SubsystemId });

            entity.ToTable("lckLocks");

            entity.Property(e => e.Key).HasMaxLength(300);
            entity.Property(e => e.LastVisit).HasColumnType("datetime");
        });

        modelBuilder.Entity<LctCatalog>(entity =>
        {
            entity.ToTable("lctCatalog");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.OffLineOrder).HasDefaultValue(-1);
            entity.Property(e => e.PagesXml).HasColumnName("PagesXML");
            entity.Property(e => e.Pdffile).HasColumnName("PDFFile");
        });

        modelBuilder.Entity<LlkLink>(entity =>
        {
            entity.HasKey(e => e.Code).HasName("PK_LadLink");

            entity.ToTable("LlkLink");

            entity.Property(e => e.Code).ValueGeneratedNever();
            entity.Property(e => e.RegisterDateTime).HasColumnType("datetime");
        });

        modelBuilder.Entity<LlkLinkEditList>(entity =>
        {
            entity.HasKey(e => new { e.RegisterDateTime, e.Id });

            entity.ToTable("LlkLinkEditList");

            entity.Property(e => e.RegisterDateTime).HasColumnType("datetime");
            entity.Property(e => e.Id).HasDefaultValueSql("(newid())");
        });

        modelBuilder.Entity<LlkLinkReport>(entity =>
        {
            entity.HasKey(e => new { e.RegisterDateTime, e.Id });

            entity.Property(e => e.RegisterDateTime).HasColumnType("datetime");
            entity.Property(e => e.Id).HasDefaultValueSql("(newid())");
        });

        modelBuilder.Entity<LmsBlockedNumbersOld>(entity =>
        {
            entity.HasKey(e => e.Number).HasName("PK_lmsBlockedNumbers");

            entity.ToTable("lmsBlockedNumbers_Old");

            entity.Property(e => e.Number)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.RegisterDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("smalldatetime");
        });

        modelBuilder.Entity<LmsBounceMail>(entity =>
        {
            entity.HasKey(e => e.Email);

            entity.ToTable("lmsBounceMail");

            entity.Property(e => e.Email).HasMaxLength(100);
            entity.Property(e => e.RegisterTime)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
        });

        modelBuilder.Entity<LmsLog>(entity =>
        {
            entity.ToTable("lmsLog");

            entity.HasIndex(e => e.Time, "IX_lmsLog_Time").HasFillFactor(80);

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.Time)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");

            entity.HasOne(d => d.Receiver).WithMany(p => p.LmsLogs)
                .HasForeignKey(d => d.ReceiverId)
                .HasConstraintName("FK_lmsLog_lmsReceiver");
        });

        modelBuilder.Entity<LmsMessage>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_lmsMessage_Id");

            entity.ToTable("lmsMessage");

            entity.HasIndex(e => new { e.BizDomainId, e.IsDeleted, e.IsGroupMessage, e.SendDate }, "IX_lmsMessage_BizDomainId_IsDeleted_IsGroupMessage_SendDate_IsRead_ExternalNumber");

            entity.HasIndex(e => new { e.BizDomainId, e.IsDeleted, e.SendDate }, "IX_lmsMessage_BizDomainId_IsDeleted_SendDate").HasFillFactor(80);

            entity.HasIndex(e => new { e.BizDomainId, e.Type, e.Folder, e.IsDeleted, e.SendDate }, "IX_lmsMessage_BizDomainId_Type_Folder_IsDeleted_SendDate").HasFillFactor(80);

            entity.HasIndex(e => new { e.BizDomainId, e.Type, e.Folder, e.SendDate }, "IX_lmsMessage_BizDomainId_Type_Folder_SendDate").HasFillFactor(80);

            entity.HasIndex(e => e.ExternalNumber, "IX_lmsMessage_ExternalNumber");

            entity.HasIndex(e => new { e.Type, e.Folder, e.IsDeleted, e.IsSendStarted, e.SendDate }, "IX_lmsMessage_Type_Folder_IsDeleted_IsSendStarted_SendDate");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.Bcc).HasColumnName("BCC");
            entity.Property(e => e.Cc).HasColumnName("CC");
            entity.Property(e => e.ExternalNumber)
                .HasMaxLength(100)
                .HasComputedColumnSql("(CONVERT([nvarchar](100),case when [Folder]=(1) then [From] else case when [IsGroupMessage]=(1) then CONVERT([nvarchar](50),[Id],0) else [To] end end,0))", true);
            entity.Property(e => e.InternalNumber).HasComputedColumnSql("(case when [Folder]=(1) then [To] else [From] end)", true);
            entity.Property(e => e.PriceKey)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.SendDate).HasColumnType("datetime");
            entity.Property(e => e.SendingParams).HasMaxLength(50);
        });

        modelBuilder.Entity<LmsReceiver>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_lmsReceiver_Id");

            entity.ToTable("lmsReceiver");

            entity.HasIndex(e => e.MessageId, "IX_lmsReceiver_MessageId").HasFillFactor(80);

            entity.HasIndex(e => e.MessageId, "IX_lmsReceiver_MessageId_SendingStatus").HasFillFactor(80);

            entity.HasIndex(e => e.Receiver, "IX_lmsReceiver_Receiver").HasFillFactor(80);

            entity.HasIndex(e => new { e.SendingStatus, e.SendDate }, "IX_lmsReceiver_SendingStatus_SendDate_MessageId").HasFillFactor(80);

            entity.HasIndex(e => e.TrackingCode, "ix_lmsReceiver_TrackingCode");

            entity.Property(e => e.ActualSendDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.DeliveryDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.Receiver).HasMaxLength(300);
            entity.Property(e => e.SendDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");

            entity.HasOne(d => d.Message).WithMany(p => p.LmsReceivers)
                .HasForeignKey(d => d.MessageId)
                .HasConstraintName("FK_lmsReceiver_lmsMessage1");
        });

        modelBuilder.Entity<LocCustomField>(entity =>
        {
            entity.ToTable("locCustomField");

            entity.Property(e => e.Id).ValueGeneratedNever();
        });

        modelBuilder.Entity<LocCustomFieldValue>(entity =>
        {
            entity.HasKey(e => new { e.ObjectId, e.CustomFieldId, e.TypeId });

            entity.ToTable("locCustomFieldValues");

            entity.Property(e => e.TimeValue).HasColumnType("datetime");

            entity.HasOne(d => d.CustomField).WithMany(p => p.LocCustomFieldValues)
                .HasForeignKey(d => d.CustomFieldId)
                .HasConstraintName("FK__locCustom__Custo__53429CFB");
        });

        modelBuilder.Entity<LogEntry>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_logItem");

            entity.ToTable("logEntry");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.Data)
                .HasMaxLength(50)
                .IsFixedLength();
            entity.Property(e => e.ExpirationTime).HasColumnType("datetime");
            entity.Property(e => e.Ip)
                .IsUnicode(false)
                .HasColumnName("IP");
            entity.Property(e => e.TimeStamp).HasColumnType("datetime");
        });

        modelBuilder.Entity<MsgBasicXmldatum>(entity =>
        {
            entity.HasKey(e => e.OwnerId);

            entity.ToTable("MsgBasicXMLData");

            entity.Property(e => e.OwnerId)
                .ValueGeneratedNever()
                .HasColumnName("OwnerID");
            entity.Property(e => e.CategoryXml).HasColumnName("CategoryXML");
        });

        modelBuilder.Entity<MsgContact>(entity =>
        {
            entity.HasKey(e => e.ContactId);

            entity.ToTable("MsgContact");

            entity.Property(e => e.ContactId)
                .ValueGeneratedNever()
                .HasColumnName("ContactID");
            entity.Property(e => e.BirthDate).HasColumnType("datetime");
            entity.Property(e => e.BusFax).HasColumnName("Bus-Fax");
            entity.Property(e => e.CategoryId).HasColumnName("CategoryID");
            entity.Property(e => e.Ipphone).HasColumnName("IPPhone");
            entity.Property(e => e.OwnerId).HasColumnName("OwnerID");
        });

        modelBuilder.Entity<MsgLabel>(entity =>
        {
            entity.HasKey(e => e.LabelId);

            entity.ToTable("MsgLabel");

            entity.Property(e => e.LabelId).ValueGeneratedNever();
            entity.Property(e => e.Name).HasMaxLength(50);
        });

        modelBuilder.Entity<MsgMessage>(entity =>
        {
            entity.HasKey(e => e.MessageId);

            entity.ToTable("MsgMessage");

            entity.Property(e => e.MessageId).ValueGeneratedNever();
            entity.Property(e => e.ExpireOrDeliverDate).HasColumnType("datetime");
            entity.Property(e => e.ReceiverData).HasMaxLength(4000);
            entity.Property(e => e.SendDate).HasColumnType("datetime");

            entity.HasOne(d => d.MessageData).WithMany(p => p.MsgMessages)
                .HasForeignKey(d => d.MessageDataId)
                .OnDelete(DeleteBehavior.ClientSetNull);

            entity.HasMany(d => d.Labels).WithMany(p => p.Messages)
                .UsingEntity<Dictionary<string, object>>(
                    "MsgMessageLabel",
                    r => r.HasOne<MsgLabel>().WithMany()
                        .HasForeignKey("LabelId")
                        .OnDelete(DeleteBehavior.ClientSetNull),
                    l => l.HasOne<MsgMessage>().WithMany()
                        .HasForeignKey("MessageId")
                        .OnDelete(DeleteBehavior.ClientSetNull),
                    j =>
                    {
                        j.HasKey("MessageId", "LabelId");
                        j.ToTable("MsgMessageLabel");
                    });
        });

        modelBuilder.Entity<MsgMessageDatum>(entity =>
        {
            entity.HasKey(e => e.MessageDataId);

            entity.Property(e => e.MessageDataId).ValueGeneratedNever();
            entity.Property(e => e.Body).HasColumnType("ntext");
            entity.Property(e => e.Cc)
                .HasMaxLength(4000)
                .HasColumnName("CC");
            entity.Property(e => e.From).HasMaxLength(4000);
            entity.Property(e => e.Subject).HasMaxLength(300);
            entity.Property(e => e.To).HasMaxLength(4000);
        });

        modelBuilder.Entity<MsgUserSetting>(entity =>
        {
            entity.HasKey(e => e.UserId);

            entity.Property(e => e.UserId).ValueGeneratedNever();
            entity.Property(e => e.ForwardEmail).HasMaxLength(300);
            entity.Property(e => e.Signature).HasMaxLength(50);
        });

        modelBuilder.Entity<NtfNotification>(entity =>
        {
            entity.ToTable("ntfNotification");

            entity.HasIndex(e => e.BizDomainId, "IX_ntfNotification_BizDomainId_NotificationTypeKey_ReceiverId_RelatedItemId").HasFillFactor(80);

            entity.HasIndex(e => new { e.ReceiverId, e.BizDomainId }, "IX_ntfNotification_ReceiverId_BizDomainId").HasFillFactor(80);

            entity.HasIndex(e => e.RegisterDateTime, "IX_ntfNotification_RegisterDateTime").HasFillFactor(80);

            entity.HasIndex(e => new { e.ReceiverId, e.IsRead, e.BizDomainId }, "ix_ntfNotification_ReceiverId_IsRead_BizDomainId").HasFillFactor(80);

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.DynamicData).HasDefaultValue("");
            entity.Property(e => e.NotificationTypeKey)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.RawMobileDescription).HasDefaultValue("");
            entity.Property(e => e.RawMobileTitle).HasDefaultValue("");
            entity.Property(e => e.RawPicture).HasDefaultValue("");
            entity.Property(e => e.RawTitle).HasMaxLength(300);
            entity.Property(e => e.RegisterDateTime).HasColumnType("datetime");
            entity.Property(e => e.SenderId).HasColumnName("SenderID");
        });

        modelBuilder.Entity<NtfNotificationType>(entity =>
        {
            entity.HasKey(e => e.Key);

            entity.ToTable("ntfNotificationType");

            entity.Property(e => e.Key)
                .HasMaxLength(100)
                .IsUnicode(false);
        });

        modelBuilder.Entity<NtfUserNotificationSetting>(entity =>
        {
            entity.HasKey(e => new { e.NotificationTypeKey, e.UserId });

            entity.ToTable("ntfUserNotificationSetting");

            entity.Property(e => e.NotificationTypeKey)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.ViaSms).HasColumnName("ViaSMS");
        });

        modelBuilder.Entity<NtflocalizedNotificationType>(entity =>
        {
            entity.HasKey(e => new { e.NotificationTypeKey, e.Language });

            entity.ToTable("NTFLocalizedNotificationType");

            entity.Property(e => e.NotificationTypeKey).HasMaxLength(100);
        });

        modelBuilder.Entity<NwsItem>(entity =>
        {
            entity.ToTable("nwsItem");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.SourceUrl).HasColumnName("SourceURL");
        });

        modelBuilder.Entity<NwsLocalizedItem>(entity =>
        {
            entity.HasKey(e => new { e.ItemId, e.Language });

            entity.ToTable("nwsLocalizedItem");

            entity.HasOne(d => d.Item).WithMany(p => p.NwsLocalizedItems)
                .HasForeignKey(d => d.ItemId)
                .HasConstraintName("FK_nwsLocalizedItem_nwsItem");
        });

        modelBuilder.Entity<OcaActivity>(entity =>
        {
            entity.ToTable("ocaActivity");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.CompletedDateTime).HasColumnType("datetime");
            entity.Property(e => e.DueDateTime).HasColumnType("datetime");
            entity.Property(e => e.LastUpdateDateTime).HasColumnType("datetime");
            entity.Property(e => e.SendDateTime).HasColumnType("datetime");
        });

        modelBuilder.Entity<OcaAttachment>(entity =>
        {
            entity.ToTable("ocaAttachments");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.RegisterDateTime).HasColumnType("datetime");
        });

        modelBuilder.Entity<OcaContact>(entity =>
        {
            entity.ToTable("ocaContact");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.BirthDate).HasColumnType("datetime");
            entity.Property(e => e.FinalResultRegisterDateTime).HasColumnType("datetime");
            entity.Property(e => e.RegisterDateTime).HasColumnType("datetime");
            entity.Property(e => e.Ssn).HasColumnName("SSN");
        });

        modelBuilder.Entity<OcaContactsComment>(entity =>
        {
            entity.ToTable("ocaContactsComment");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.LastModifyDateTime).HasColumnType("datetime");
            entity.Property(e => e.RegisterDateTime).HasColumnType("datetime");

            entity.HasOne(d => d.Contact).WithMany(p => p.OcaContactsComments)
                .HasForeignKey(d => d.ContactId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_ocaContactsComment_ocaContact");
        });

        modelBuilder.Entity<OcaGroup>(entity =>
        {
            entity.ToTable("ocaGroup");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.DefaultEmail).HasDefaultValue("");
        });

        modelBuilder.Entity<OcaGroupMembership>(entity =>
        {
            entity.HasKey(e => new { e.MemberId, e.GroupId }).HasName("PK_ocaGroupUsersAssignment_1");

            entity.ToTable("ocaGroupMembership");

            entity.HasOne(d => d.Group).WithMany(p => p.OcaGroupMemberships)
                .HasForeignKey(d => d.GroupId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_ocaGroupUsersAssignment_ocaGroup1");
        });

        modelBuilder.Entity<OcaLocalizedGroup>(entity =>
        {
            entity.HasKey(e => new { e.GroupId, e.Language });

            entity.ToTable("ocaLocalizedGroup");

            entity.HasOne(d => d.Group).WithMany(p => p.OcaLocalizedGroups)
                .HasForeignKey(d => d.GroupId)
                .HasConstraintName("FK_ocaLocalizedGroup_ocaGroup");
        });

        modelBuilder.Entity<PayMerchant>(entity =>
        {
            entity.ToTable("payMerchant");

            entity.HasIndex(e => e.UniqueName, "IX_payMerchant").IsUnique();

            entity.Property(e => e.Id)
                .ValueGeneratedNever()
                .HasColumnName("id");
            entity.Property(e => e.UniqueName).HasMaxLength(300);
        });

        modelBuilder.Entity<PayMerchantLocalize>(entity =>
        {
            entity.HasKey(e => new { e.MerchantId, e.Language });

            entity.ToTable("payMerchantLocalize");

            entity.Property(e => e.MerchantId).HasColumnName("merchantId");
            entity.Property(e => e.Language).HasColumnName("language");

            entity.HasOne(d => d.Merchant).WithMany(p => p.PayMerchantLocalizes)
                .HasForeignKey(d => d.MerchantId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_payMerchantLocalize_payMerchant");
        });

        modelBuilder.Entity<PayPayment>(entity =>
        {
            entity.ToTable("payPayment");

            entity.HasIndex(e => new { e.Status, e.CompletionTime }, "IX_payPayment_Status_CompletionTime__Title").HasFillFactor(80);

            entity.Property(e => e.Id)
                .ValueGeneratedNever()
                .HasColumnName("id");
            entity.Property(e => e.CompletionTime).HasColumnType("smalldatetime");
            entity.Property(e => e.InitialRequestTime).HasColumnType("smalldatetime");

            entity.HasOne(d => d.Merchant).WithMany(p => p.PayPayments)
                .HasForeignKey(d => d.MerchantId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_payPayment_payMerchant1");

            entity.HasOne(d => d.PaymentGateway).WithMany(p => p.PayPayments)
                .HasForeignKey(d => d.PaymentGatewayId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_payPayment_payBank");
        });

        modelBuilder.Entity<PayPaymentGateway>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_payBank");

            entity.ToTable("payPaymentGateway");

            entity.HasIndex(e => e.UniqueName, "IX_payPaymentGateway").IsUnique();

            entity.Property(e => e.Id)
                .ValueGeneratedNever()
                .HasColumnName("id");
            entity.Property(e => e.UniqueName).HasMaxLength(300);
        });

        modelBuilder.Entity<PaymentInstallment>(entity =>
        {
            entity.HasIndex(e => e.DealId, "IX_PaymentInstallments_DealId").HasFillFactor(80);

            entity.HasIndex(e => e.PaymentId, "IX_PaymentInstallments_PaymentId").HasFillFactor(80);

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.Amount).HasColumnType("decimal(27, 7)");
            entity.Property(e => e.PaymentId).HasComment("Bank paymentID , crmPayment.Id");
            entity.Property(e => e.Title).HasMaxLength(100);

            entity.HasOne(d => d.Deal).WithMany(p => p.PaymentInstallments)
                .HasForeignKey(d => d.DealId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_PaymentInstallments_Deal");

            entity.HasOne(d => d.Payment).WithMany(p => p.PaymentInstallments)
                .HasForeignKey(d => d.PaymentId)
                .HasConstraintName("FK_PaymentInstallments_CrmPayment");
        });

        modelBuilder.Entity<PaymentInstallmentSchedule>(entity =>
        {
            entity.HasIndex(e => e.PaymentInstallmentId, "IX_PaymentInstallmentSchedules_PaymentInstallmentId").HasFillFactor(80);

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.Type).HasComment("Type of schedule: Send sms, add activity and so on");

            entity.HasOne(d => d.PaymentInstallment).WithMany(p => p.PaymentInstallmentSchedules)
                .HasForeignKey(d => d.PaymentInstallmentId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_PaymentInstallmentSchedules_PaymentInstallment");
        });

        modelBuilder.Entity<PendingConfirmationLmsMessage>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__PendingC__3214EC07B23F4099");

            entity.ToTable("PendingConfirmationLmsMessage");

            entity.Property(e => e.Bcc).HasColumnName("BCC");
            entity.Property(e => e.Cc).HasColumnName("CC");
            entity.Property(e => e.ConfirmationCode)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.CreatedDate).HasColumnType("datetime");
            entity.Property(e => e.PriceKey)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.SendDate).HasColumnType("datetime");
            entity.Property(e => e.SendingParams).HasMaxLength(50);
        });

        modelBuilder.Entity<PgwManualMerchantDatum>(entity =>
        {
            entity.ToTable("pgwManualMerchantData");

            entity.Property(e => e.Id)
                .ValueGeneratedNever()
                .HasColumnName("id");
        });

        modelBuilder.Entity<PgwManualPayment>(entity =>
        {
            entity.ToTable("pgwManualPayment");

            entity.Property(e => e.Id)
                .ValueGeneratedNever()
                .HasColumnName("id");
            entity.Property(e => e.PaymentDate).HasColumnType("smalldatetime");
        });

        modelBuilder.Entity<PgwMellatMerchant>(entity =>
        {
            entity.ToTable("pgwMellatMerchant");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.Password).HasMaxLength(300);
            entity.Property(e => e.UserName).HasMaxLength(300);
        });

        modelBuilder.Entity<PgwMellatPayment>(entity =>
        {
            entity.ToTable("pgwMellatPayment");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.RefId).HasMaxLength(100);
        });

        modelBuilder.Entity<PgwSamanMerchantDatum>(entity =>
        {
            entity.ToTable("pgwSamanMerchantData");

            entity.Property(e => e.Id)
                .ValueGeneratedNever()
                .HasColumnName("id");
            entity.Property(e => e.PageBgcolor).HasColumnName("PageBGColor");
            entity.Property(e => e.TableBgcolor).HasColumnName("TableBGColor");
        });

        modelBuilder.Entity<PgwSamanPayment>(entity =>
        {
            entity.ToTable("pgwSamanPayment");

            entity.HasIndex(e => e.RefNum, "IX_pgwSamanPayment").IsUnique();

            entity.Property(e => e.Id)
                .ValueGeneratedNever()
                .HasColumnName("id");
            entity.Property(e => e.RefNum)
                .HasMaxLength(50)
                .IsUnicode(false);
        });

        modelBuilder.Entity<PrmbasicXmlDatum>(entity =>
        {
            entity.HasKey(e => e.UpdateTime).HasName("PK_PROMBasicXmlData");

            entity.ToTable("PRMBasicXmlData");

            entity.Property(e => e.UpdateTime).HasColumnType("smalldatetime");
        });

        modelBuilder.Entity<PrmlocalizeProperty>(entity =>
        {
            entity.HasKey(e => new { e.Lang, e.PropertyId });

            entity.ToTable("PRMLocalizeProperties");

            entity.Property(e => e.Lang).HasMaxLength(50);
            entity.Property(e => e.Title).HasMaxLength(1000);
            entity.Property(e => e.ValidationExpression).HasMaxLength(1000);
            entity.Property(e => e.Values).HasMaxLength(1000);

            entity.HasOne(d => d.Property).WithMany(p => p.PrmlocalizeProperties)
                .HasForeignKey(d => d.PropertyId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_PRMLocalizeProperties_PRMProperties");
        });

        modelBuilder.Entity<Prmproperty>(entity =>
        {
            entity.ToTable("PRMProperties");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.ControlType).HasMaxLength(200);
        });

        modelBuilder.Entity<PrmpropertyValue>(entity =>
        {
            entity.HasKey(e => new { e.UserId, e.PropertyId });

            entity.ToTable("PRMPropertyValue");

            entity.HasOne(d => d.User).WithMany(p => p.PrmpropertyValues)
                .HasForeignKey(d => d.UserId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_PRMPropertyValue_PRMUser");
        });

        modelBuilder.Entity<Prmshortcut>(entity =>
        {
            entity.HasKey(e => new { e.OwnerId, e.Id });

            entity.ToTable("PRMShortcut");

            entity.Property(e => e.LastUpdateTime).HasColumnType("datetime");
        });

        modelBuilder.Entity<Prmuser>(entity =>
        {
            entity.HasKey(e => e.CommonUserId);

            entity.ToTable("PRMUser");

            entity.Property(e => e.CommonUserId).ValueGeneratedNever();
            entity.Property(e => e.Address).HasMaxLength(1000);
            entity.Property(e => e.BirthDate).HasColumnType("smalldatetime");
            entity.Property(e => e.Code).HasDefaultValueSql("(abs(checksum(newid())%(10000000)))");
            entity.Property(e => e.ConfirmationCode).HasDefaultValueSql("(newid())");
            entity.Property(e => e.Email).HasMaxLength(1000);
            entity.Property(e => e.EmergencyPhone).HasMaxLength(200);
            entity.Property(e => e.FirstName).HasMaxLength(500);
            entity.Property(e => e.HomePhone).HasMaxLength(200);
            entity.Property(e => e.LastName).HasMaxLength(50);
            entity.Property(e => e.MobilePhone).HasMaxLength(200);
            entity.Property(e => e.OfficePhone).HasMaxLength(200);
            entity.Property(e => e.PictureFileName)
                .HasMaxLength(50)
                .HasDefaultValue("");
            entity.Property(e => e.PostalCode).HasMaxLength(200);
            entity.Property(e => e.RegisterDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("smalldatetime");
            entity.Property(e => e.Ssn)
                .HasMaxLength(50)
                .HasColumnName("SSN");
            entity.Property(e => e.VerifiedSentEmailDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.Website).HasMaxLength(1000);
        });

        modelBuilder.Entity<ProviderNumber>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("ProviderNumber", "sms");

            entity.Property(e => e.Id).ValueGeneratedOnAdd();
            entity.Property(e => e.PhoneNumber).HasMaxLength(20);
        });

        modelBuilder.Entity<QlQitem>(entity =>
        {
            entity.HasKey(e => new { e.Lang, e.ItemId, e.QuickListId });

            entity.ToTable("qlQItem");

            entity.Property(e => e.Lang).HasMaxLength(50);
            entity.Property(e => e.ItemId).HasColumnName("ItemID");
            entity.Property(e => e.QuickListId).HasColumnName("QuickListID");

            entity.HasOne(d => d.QuickList).WithMany(p => p.QlQitems)
                .HasForeignKey(d => d.QuickListId)
                .HasConstraintName("FK_qlQItem_qlQuickList");
        });

        modelBuilder.Entity<QlQuickList>(entity =>
        {
            entity.ToTable("qlQuickList");

            entity.Property(e => e.Id)
                .ValueGeneratedNever()
                .HasColumnName("ID");
            entity.Property(e => e.ContentId).HasColumnName("ContentID");
            entity.Property(e => e.Name).HasMaxLength(50);
            entity.Property(e => e.SubsystemId).HasColumnName("SubsystemID");
        });

        modelBuilder.Entity<RltRelatedItem>(entity =>
        {
            entity.HasKey(e => new { e.ItemId, e.RelatedItemId });

            entity.ToTable("rltRelatedItem");
        });

        modelBuilder.Entity<Rule>(entity =>
        {
            entity.ToTable("Rule", "KeepInTouch");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.LastInvokeTime).HasColumnType("datetime");
        });

        modelBuilder.Entity<SalesDiscountType>(entity =>
        {
            entity.ToTable("SalesDiscountType");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.IsVisible).HasDefaultValue(true);
            entity.Property(e => e.Title).HasMaxLength(100);
        });

        modelBuilder.Entity<ScdScheduleInstance>(entity =>
        {
            entity.ToTable("scdScheduleInstance");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.CreationTime).HasColumnType("smalldatetime");
            entity.Property(e => e.EndTime).HasColumnType("datetime");
            entity.Property(e => e.NextExecutionTime).HasColumnType("datetime");
            entity.Property(e => e.StartTime).HasColumnType("datetime");

            entity.HasOne(d => d.ScheduleType).WithMany(p => p.ScdScheduleInstances)
                .HasForeignKey(d => d.ScheduleTypeId)
                .HasConstraintName("FK_scdScheduleInstance_scdScheduleType");
        });

        modelBuilder.Entity<ScdScheduleLog>(entity =>
        {
            entity.ToTable("scdScheduleLog");

            entity.Property(e => e.Id)
                .ValueGeneratedNever()
                .HasColumnName("id");
            entity.Property(e => e.ExecutionTime).HasColumnType("datetime");

            entity.HasOne(d => d.ScheduleInstance).WithMany(p => p.ScdScheduleLogs)
                .HasForeignKey(d => d.ScheduleInstanceId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_scdScheduleLog_scdScheduleInstance");
        });

        modelBuilder.Entity<ScdScheduleType>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_scdScheduledItem");

            entity.ToTable("scdScheduleType");

            entity.Property(e => e.Id).ValueGeneratedNever();
        });

        modelBuilder.Entity<ScmGroupRoleScope>(entity =>
        {
            entity.HasKey(e => new { e.GroupId, e.RoleId, e.ScopeId });

            entity.ToTable("scmGroupRoleScope");

            entity.Property(e => e.GroupId).HasColumnName("groupId");
            entity.Property(e => e.RoleId).HasColumnName("roleId");
            entity.Property(e => e.ScopeId).HasColumnName("scopeId");

            entity.HasOne(d => d.Role).WithMany(p => p.ScmGroupRoleScopes)
                .HasForeignKey(d => d.RoleId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_scmGroupRoleScope_scmRole");

            entity.HasOne(d => d.Scope).WithMany(p => p.ScmGroupRoleScopes)
                .HasForeignKey(d => d.ScopeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_scmGroupRoleScope_scmScope");
        });

        modelBuilder.Entity<ScmRole>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_SCMRole");

            entity.ToTable("scmRole");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.Name).HasMaxLength(100);

            entity.HasMany(d => d.Actions).WithMany(p => p.Roles)
                .UsingEntity<Dictionary<string, object>>(
                    "ScmRoleAction",
                    r => r.HasOne<SecAction>().WithMany()
                        .HasForeignKey("ActionId")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FK_scmRoleAction_secAction"),
                    l => l.HasOne<ScmRole>().WithMany()
                        .HasForeignKey("RoleId")
                        .HasConstraintName("FK_SCMRoleAction_SCMRole"),
                    j =>
                    {
                        j.HasKey("RoleId", "ActionId").HasName("PK_SCMRoleAction");
                        j.ToTable("scmRoleAction");
                    });

            entity.HasMany(d => d.Parents).WithMany(p => p.Roles)
                .UsingEntity<Dictionary<string, object>>(
                    "ScmRoleInheritance",
                    r => r.HasOne<ScmRole>().WithMany()
                        .HasForeignKey("ParentId")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FK_SCMRoleInheritance_SCMRole1"),
                    l => l.HasOne<ScmRole>().WithMany()
                        .HasForeignKey("RoleId")
                        .HasConstraintName("FK_SCMRoleInheritance_SCMRole"),
                    j =>
                    {
                        j.HasKey("RoleId", "ParentId").HasName("PK_SCMRoleInheritance");
                        j.ToTable("scmRoleInheritance");
                    });

            entity.HasMany(d => d.Roles).WithMany(p => p.Parents)
                .UsingEntity<Dictionary<string, object>>(
                    "ScmRoleInheritance",
                    r => r.HasOne<ScmRole>().WithMany()
                        .HasForeignKey("RoleId")
                        .HasConstraintName("FK_SCMRoleInheritance_SCMRole"),
                    l => l.HasOne<ScmRole>().WithMany()
                        .HasForeignKey("ParentId")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FK_SCMRoleInheritance_SCMRole1"),
                    j =>
                    {
                        j.HasKey("RoleId", "ParentId").HasName("PK_SCMRoleInheritance");
                        j.ToTable("scmRoleInheritance");
                    });
        });

        modelBuilder.Entity<ScmScope>(entity =>
        {
            entity.ToTable("scmScope");

            entity.HasIndex(e => new { e.Name, e.ParentId }, "U_NameParentId").IsUnique();

            entity.Property(e => e.Id)
                .ValueGeneratedNever()
                .HasColumnName("id");
            entity.Property(e => e.Description).HasColumnName("description");
            entity.Property(e => e.HierarchyId).HasColumnName("hierarchyId");
            entity.Property(e => e.IsBuiltIn).HasColumnName("isBuiltIn");
            entity.Property(e => e.Name)
                .HasMaxLength(300)
                .HasColumnName("name");
            entity.Property(e => e.ParentId).HasColumnName("parentId");

            entity.HasOne(d => d.Parent).WithMany(p => p.InverseParent)
                .HasForeignKey(d => d.ParentId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_scmScope_scmScope");
        });

        modelBuilder.Entity<ScmUserRoleScope>(entity =>
        {
            entity.HasKey(e => new { e.UserId, e.RoleId, e.ScopeId });

            entity.ToTable("scmUserRoleScope");

            entity.Property(e => e.UserId).HasColumnName("userId");
            entity.Property(e => e.RoleId).HasColumnName("roleId");
            entity.Property(e => e.ScopeId).HasColumnName("scopeId");

            entity.HasOne(d => d.Role).WithMany(p => p.ScmUserRoleScopes)
                .HasForeignKey(d => d.RoleId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_scmUserRoleScope_scmRole");

            entity.HasOne(d => d.Scope).WithMany(p => p.ScmUserRoleScopes)
                .HasForeignKey(d => d.ScopeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_scmUserRoleScope_scmScope");
        });

        modelBuilder.Entity<SecAccessRight>(entity =>
        {
            entity.ToTable("secAccessRight");

            entity.Property(e => e.Id)
                .ValueGeneratedNever()
                .HasColumnName("id");
            entity.Property(e => e.DisplayName)
                .HasMaxLength(300)
                .HasColumnName("displayName");
            entity.Property(e => e.StoredProcedure).HasColumnName("storedProcedure");
            entity.Property(e => e.SubsystemId).HasColumnName("subsystemId");

            entity.HasMany(d => d.Actions).WithMany(p => p.AccessRights)
                .UsingEntity<Dictionary<string, object>>(
                    "SecActionAccessRight",
                    r => r.HasOne<SecAction>().WithMany()
                        .HasForeignKey("ActionId")
                        .HasConstraintName("FK_secActionAccessRight_secAction"),
                    l => l.HasOne<SecAccessRight>().WithMany()
                        .HasForeignKey("AccessRightId")
                        .HasConstraintName("FK_secActionAccessRight_secAccessRight"),
                    j =>
                    {
                        j.HasKey("AccessRightId", "ActionId");
                        j.ToTable("secActionAccessRight");
                        j.IndexerProperty<Guid>("AccessRightId").HasColumnName("accessRightId");
                        j.IndexerProperty<Guid>("ActionId").HasColumnName("actionId");
                    });
        });

        modelBuilder.Entity<SecAction>(entity =>
        {
            entity.ToTable("secAction");

            entity.Property(e => e.Id)
                .ValueGeneratedNever()
                .HasColumnName("id");
            entity.Property(e => e.Description)
                .HasDefaultValue("")
                .HasColumnName("description");
            entity.Property(e => e.Name)
                .HasMaxLength(300)
                .HasColumnName("name");
            entity.Property(e => e.SubsystemId).HasColumnName("subsystemId");
        });

        modelBuilder.Entity<SecApiKey>(entity =>
        {
            entity.ToTable("secApiKey");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.LastAccessTime)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.RegisterTime)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
        });

        modelBuilder.Entity<SecContext>(entity =>
        {
            entity.HasKey(e => e.SpId);

            entity.ToTable("secContext");

            entity.Property(e => e.SpId)
                .ValueGeneratedNever()
                .HasColumnName("spId");
            entity.Property(e => e.AccessRightId).HasColumnName("accessRightId");
            entity.Property(e => e.ActionIds)
                .IsUnicode(false)
                .HasColumnName("actionIds");
            entity.Property(e => e.UserId).HasColumnName("userId");
        });

        modelBuilder.Entity<SecObjectScope>(entity =>
        {
            entity.HasKey(e => new { e.ObjectId, e.ScopeId });

            entity.ToTable("secObjectScope");

            entity.Property(e => e.ObjectId).HasColumnName("objectId");
            entity.Property(e => e.ScopeId).HasColumnName("scopeId");

            entity.HasOne(d => d.Scope).WithMany(p => p.SecObjectScopes)
                .HasForeignKey(d => d.ScopeId)
                .HasConstraintName("FK_secObjectScope_secScope");
        });

        modelBuilder.Entity<SecRole>(entity =>
        {
            entity.ToTable("secRole");

            entity.Property(e => e.Id)
                .ValueGeneratedNever()
                .HasColumnName("id");

            entity.HasMany(d => d.Actions).WithMany(p => p.RolesNavigation)
                .UsingEntity<Dictionary<string, object>>(
                    "SecRoleAction",
                    r => r.HasOne<SecAction>().WithMany()
                        .HasForeignKey("ActionId")
                        .HasConstraintName("FK_secRoleAction_secAction"),
                    l => l.HasOne<SecRole>().WithMany()
                        .HasForeignKey("RoleId")
                        .HasConstraintName("FK_secRoleAction_secRole"),
                    j =>
                    {
                        j.HasKey("RoleId", "ActionId");
                        j.ToTable("secRoleAction");
                        j.IndexerProperty<Guid>("RoleId").HasColumnName("roleId");
                        j.IndexerProperty<Guid>("ActionId").HasColumnName("actionId");
                    });
        });

        modelBuilder.Entity<SecScope>(entity =>
        {
            entity.ToTable("secScope");

            entity.Property(e => e.Id)
                .ValueGeneratedNever()
                .HasColumnName("id");
        });

        modelBuilder.Entity<SecUserScopeRole>(entity =>
        {
            entity.HasKey(e => new { e.UserId, e.ScopeId, e.RoleId });

            entity.ToTable("secUserScopeRole");

            entity.Property(e => e.UserId).HasColumnName("userId");
            entity.Property(e => e.ScopeId).HasColumnName("scopeId");
            entity.Property(e => e.RoleId).HasColumnName("roleId");

            entity.HasOne(d => d.Role).WithMany(p => p.SecUserScopeRoles)
                .HasForeignKey(d => d.RoleId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_secUserScopeRole_secRole");

            entity.HasOne(d => d.Scope).WithMany(p => p.SecUserScopeRoles)
                .HasForeignKey(d => d.ScopeId)
                .HasConstraintName("FK_secUserScope_secScope");
        });

        modelBuilder.Entity<SmArchivedConfiguration>(entity =>
        {
            entity.ToTable("smArchivedConfigurations");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.Time).HasColumnType("datetime");
        });

        modelBuilder.Entity<SmsBlockedNumber>(entity =>
        {
            entity.HasKey(e => e.Number);

            entity.ToTable("smsBlockedNumber");

            entity.Property(e => e.Number)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.RegisterDate).HasColumnType("datetime");
        });

        modelBuilder.Entity<SmsLog>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("SmsLog", "sms");

            entity.Property(e => e.From).HasMaxLength(20);
            entity.Property(e => e.Id).ValueGeneratedOnAdd();
            entity.Property(e => e.To).HasMaxLength(15);
            entity.Property(e => e.TrackingNumber).HasMaxLength(32);
        });

        modelBuilder.Entity<SmsNumber>(entity =>
        {
            entity.HasKey(e => e.Number);

            entity.ToTable("smsNumber");

            entity.Property(e => e.Number).HasMaxLength(200);
            entity.Property(e => e.LastCheckForIncomingTime).HasColumnType("datetime");

            entity.HasOne(d => d.BizDomain).WithMany(p => p.SmsNumbers)
                .HasForeignKey(d => d.BizDomainId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_smsNumber_accBizDomain");
        });

        modelBuilder.Entity<SmsQueue>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("SmsQueue", "sms");

            entity.Property(e => e.Id).ValueGeneratedOnAdd();
        });

        modelBuilder.Entity<SmsQuote>(entity =>
        {
            entity.ToTable("smsQuote");

            entity.HasIndex(e => e.BizDomainId, "IX_smsQuote_BizDomainId");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.Category).HasMaxLength(50);
            entity.Property(e => e.EmailSubject).HasDefaultValue("");
            entity.Property(e => e.EmailText).HasDefaultValue("");
            entity.Property(e => e.Title).HasDefaultValue("");

            entity.HasOne(d => d.BizDomain).WithMany(p => p.SmsQuotes)
                .HasForeignKey(d => d.BizDomainId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_smsQuote_accBizDomain");
        });

        modelBuilder.Entity<SmsReceiver>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("SmsReceiver", "sms");

            entity.Property(e => e.Id).ValueGeneratedOnAdd();
            entity.Property(e => e.MobileNumber).HasMaxLength(15);
        });

        modelBuilder.Entity<SmsRule>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_smsRule_Id");

            entity.ToTable("smsRule");

            entity.HasIndex(e => e.BizDomainId, "IX_smsRule_BizDomainId");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.Actions).HasColumnType("xml");
            entity.Property(e => e.Conditions).HasColumnType("xml");
            entity.Property(e => e.RegisterTime)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.Title).HasMaxLength(200);

            entity.HasOne(d => d.BizDomain).WithMany(p => p.SmsRules)
                .HasForeignKey(d => d.BizDomainId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_smsRule_accBizDomain");
        });

        modelBuilder.Entity<SmsTestNumberHistory>(entity =>
        {
            entity.ToTable("smsTestNumberHistory");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.EndDate).HasColumnType("datetime");
            entity.Property(e => e.Number).HasMaxLength(50);
            entity.Property(e => e.StartDate).HasColumnType("datetime");
        });

        modelBuilder.Entity<SmsUrlResponse>(entity =>
        {
            entity.ToTable("smsUrlResponse");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.LastCall)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");

            entity.HasOne(d => d.Message).WithMany(p => p.SmsUrlResponses)
                .HasForeignKey(d => d.MessageId)
                .HasConstraintName("FK_smsUrlResponse_lmsMessage");
        });

        modelBuilder.Entity<SsoLog>(entity =>
        {
            entity.ToTable("ssoLog");

            entity.Property(e => e.Id)
                .ValueGeneratedNever()
                .HasColumnName("id");
            entity.Property(e => e.Ip).HasColumnName("IP");
            entity.Property(e => e.LogTime).HasColumnType("datetime");
            entity.Property(e => e.TokenResult).HasDefaultValue(-1);
        });

        modelBuilder.Entity<SsoSession>(entity =>
        {
            entity.ToTable("ssoSession");

            entity.HasIndex(e => new { e.CommonUserId, e.FireBaseMuteUntil }, "IX_ssoSession_commonUserId_FireBaseMuteUntil").HasFillFactor(80);

            entity.HasIndex(e => new { e.CommonUserId, e.IsPermanent }, "IX_ssoSession_commonUserId_isPermanent").HasFillFactor(80);

            entity.Property(e => e.Id)
                .ValueGeneratedNever()
                .HasColumnName("id");
            entity.Property(e => e.CommonUserId).HasColumnName("commonUserId");
            entity.Property(e => e.FireBaseMuteUntil)
                .HasDefaultValue(new DateTime(2374, 3, 21, 0, 0, 0, 0, DateTimeKind.Unspecified))
                .HasColumnType("datetime");
            entity.Property(e => e.FireBaseToken).HasDefaultValue("");
            entity.Property(e => e.Ip)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("IP");
            entity.Property(e => e.IsPermanent).HasColumnName("isPermanent");
            entity.Property(e => e.LastAccessTime).HasColumnType("smalldatetime");
            entity.Property(e => e.UserAgent).HasDefaultValue("");
        });

        modelBuilder.Entity<StcLocalizedStaticContentField>(entity =>
        {
            entity.HasKey(e => new { e.StaticContentId, e.Lang });

            entity.ToTable("stcLocalizedStaticContentFields");

            entity.Property(e => e.StaticContentId).HasColumnName("StaticContentID");
            entity.Property(e => e.Lang).HasMaxLength(50);
        });

        modelBuilder.Entity<StcStaticContent>(entity =>
        {
            entity.HasKey(e => e.StaticContentId);

            entity.ToTable("stcStaticContents");

            entity.Property(e => e.StaticContentId)
                .ValueGeneratedNever()
                .HasColumnName("StaticContentID");
        });

        modelBuilder.Entity<SvcPackage>(entity =>
        {
            entity.ToTable("svcPackage");

            entity.Property(e => e.Id).ValueGeneratedNever();
        });

        modelBuilder.Entity<SvcPackageService>(entity =>
        {
            entity.HasKey(e => new { e.PackageId, e.ServiceId }).HasName("PK_svcPackageServic");

            entity.ToTable("svcPackageService");

            entity.HasOne(d => d.Package).WithMany(p => p.SvcPackageServices)
                .HasForeignKey(d => d.PackageId)
                .HasConstraintName("FK__svcPackag__Packa__5CCC0735");

            entity.HasOne(d => d.Service).WithMany(p => p.SvcPackageServices)
                .HasForeignKey(d => d.ServiceId)
                .HasConstraintName("FK__svcPackag__Servi__3EDD1F47");
        });

        modelBuilder.Entity<SvcService>(entity =>
        {
            entity.ToTable("svcService");

            entity.Property(e => e.Id).ValueGeneratedNever();
        });

        modelBuilder.Entity<SvcUserBoughtService>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_svcUserBoughtSer");

            entity.ToTable("svcUserBoughtService");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.RegisterDate).HasColumnType("datetime");

            entity.HasOne(d => d.Service).WithMany(p => p.SvcUserBoughtServices)
                .HasForeignKey(d => d.ServiceId)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("FK__svcUserBo__Servi__1976906E");
        });

        modelBuilder.Entity<SvtResult>(entity =>
        {
            entity.ToTable("svtResult");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.Age)
                .HasMaxLength(200)
                .HasDefaultValue("");
            entity.Property(e => e.Email).HasMaxLength(200);
            entity.Property(e => e.FullName)
                .HasMaxLength(200)
                .HasDefaultValue("");
            entity.Property(e => e.Job)
                .HasMaxLength(200)
                .HasDefaultValue("");
            entity.Property(e => e.MobilePhone)
                .HasMaxLength(200)
                .HasDefaultValue("");
            entity.Property(e => e.Province)
                .HasMaxLength(200)
                .HasDefaultValue("");
            entity.Property(e => e.RegisterTime).HasColumnType("datetime");
            entity.Property(e => e.TrackingCode)
                .HasMaxLength(50)
                .HasDefaultValue("");
            entity.Property(e => e.UserIp).HasMaxLength(50);

            entity.HasOne(d => d.Vote).WithMany(p => p.SvtResults)
                .HasForeignKey(d => d.VoteId)
                .HasConstraintName("FK_svtResult_SVTVote");
        });

        modelBuilder.Entity<SvtSelectedChoice>(entity =>
        {
            entity.HasKey(e => new { e.ResultId, e.ChoiceId });

            entity.ToTable("svtSelectedChoice");
        });

        modelBuilder.Entity<SvtlocalizedChoice>(entity =>
        {
            entity.HasKey(e => new { e.ChoiceId, e.Language });

            entity.ToTable("SVTLocalizedChoice");

            entity.Property(e => e.ChoiceId).HasColumnName("ChoiceID");

            entity.HasOne(d => d.Vote).WithMany(p => p.SvtlocalizedChoices)
                .HasForeignKey(d => d.VoteId)
                .HasConstraintName("FK_SVTLocalizedChoice_SVTVote");
        });

        modelBuilder.Entity<SvtlocalizedVote>(entity =>
        {
            entity.HasKey(e => new { e.Language, e.VoteId }).HasName("PK_LocalizedVoteQuestion");

            entity.ToTable("SVTLocalizedVote");

            entity.Property(e => e.VoteId).HasColumnName("VoteID");

            entity.HasOne(d => d.Vote).WithMany(p => p.SvtlocalizedVotes)
                .HasForeignKey(d => d.VoteId)
                .HasConstraintName("FK_SVTLocalizedVote_SVTVote");
        });

        modelBuilder.Entity<Svtvote>(entity =>
        {
            entity.ToTable("SVTVote");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.EndDate).HasColumnType("datetime");
            entity.Property(e => e.StartDate).HasColumnType("datetime");
        });

        modelBuilder.Entity<TagItemsTag>(entity =>
        {
            entity.HasKey(e => new { e.ItemId, e.TagId }).HasName("PK_itmItemsTags");

            entity.ToTable("tagItemsTags");
        });

        modelBuilder.Entity<TagTag>(entity =>
        {
            entity.HasKey(e => e.TagId).HasName("PK_itmTags");

            entity.ToTable("tagTags");

            entity.Property(e => e.TagId).ValueGeneratedNever();
        });

        modelBuilder.Entity<Target>(entity =>
        {
            entity.ToTable("Target");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.Amount).HasColumnType("decimal(18, 0)");
            entity.Property(e => e.EndDate).HasColumnType("datetime");
            entity.Property(e => e.LastModificationTime).HasColumnType("datetime");
            entity.Property(e => e.RegisterTime).HasColumnType("datetime");
            entity.Property(e => e.StartDate).HasColumnType("datetime");

            entity.HasOne(d => d.BizDomain).WithMany(p => p.Targets)
                .HasForeignKey(d => d.BizDomainId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Target_accBizDomain");

            entity.HasOne(d => d.User).WithMany(p => p.Targets)
                .HasForeignKey(d => d.UserId)
                .HasConstraintName("FK_Target_PRMUser");
        });

        modelBuilder.Entity<TempEmailsDailyWeekly>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__temp_Ema__3214EC07FE392FD2");

            entity.ToTable("temp_EmailsDailyWeekly");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.SendDate).HasColumnType("datetime");
            entity.Property(e => e.Status).HasColumnName("Status ");
        });

        modelBuilder.Entity<Ticket>(entity =>
        {
            entity.ToTable("Tickets", "Ticketing");

            entity.HasIndex(e => e.ActivityId, "IX_Tickets_ActivityId").HasFillFactor(80);

            entity.HasIndex(e => e.BizdomainId, "IX_Tickets_BizdomainId").HasFillFactor(80);

            entity.HasIndex(e => e.CaseId, "IX_Tickets_CaseId").HasFillFactor(80);

            entity.HasIndex(e => new { e.UserId, e.ActivityId }, "IX_Tickets_UserId_ActivityId").HasFillFactor(80);

            entity.Property(e => e.RegisterDate).HasDefaultValueSql("(getdate())");
        });

        modelBuilder.Entity<Ticketing>(entity =>
        {
            entity.ToTable("Ticketing", "Ticketing");

            entity.Property(e => e.CategoryId).HasColumnName("_CategoryId");
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.OrderNo).HasDefaultValue((byte)1);

            entity.HasOne(d => d.Category).WithMany(p => p.Ticketings)
                .HasForeignKey(d => d.CategoryId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Ticketing_Category");
        });

        modelBuilder.Entity<TicketingAttachment>(entity =>
        {
            entity.ToTable("TicketingAttachment", "Ticketing");

            entity.HasIndex(e => e.CommentId, "IX_TicketingAttachment_CommentId");

            entity.Property(e => e.FileName).HasDefaultValue("");
            entity.Property(e => e.RegisterTime)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.Title).HasDefaultValue("");
        });

        modelBuilder.Entity<TicketingLog>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_Ticketing.Log");

            entity.ToTable("TicketingLog", "Ticketing");

            entity.Property(e => e.CreatedOn).HasDefaultValueSql("(getdate())");

            entity.HasOne(d => d.BizDomain).WithMany(p => p.TicketingLogs)
                .HasForeignKey(d => d.BizDomainId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Ticketing.Log_accBizDomain");

            entity.HasOne(d => d.Category).WithMany(p => p.TicketingLogs)
                .HasForeignKey(d => d.CategoryId)
                .HasConstraintName("FK_Ticketing.Log_Category");

            entity.HasOne(d => d.Item).WithMany(p => p.TicketingLogs)
                .HasForeignKey(d => d.ItemId)
                .HasConstraintName("FK_Ticketing.Log_Ticketing");

            entity.HasOne(d => d.Ticket).WithMany(p => p.TicketingLogs)
                .HasForeignKey(d => d.TicketId)
                .HasConstraintName("FK_TicketingLog_Tickets");

            entity.HasOne(d => d.User).WithMany(p => p.TicketingLogs)
                .HasForeignKey(d => d.UserId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Ticketing.Log_PRMUser");
        });

        modelBuilder.Entity<UimShortUrl>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_uimShort");

            entity.ToTable("uimShortUrl");

            entity.Property(e => e.Id).HasMaxLength(50);
            entity.Property(e => e.RegisterDate).HasColumnType("datetime");
        });

        modelBuilder.Entity<UimSiteMap>(entity =>
        {
            entity.HasKey(e => new { e.LocationHashCode, e.CreationTime });

            entity.ToTable("uimSiteMap");

            entity.Property(e => e.CreationTime).HasColumnType("smalldatetime");
        });

        modelBuilder.Entity<UimUrl>(entity =>
        {
            entity.ToTable("uimUrl");

            entity.HasIndex(e => e.HashCode, "IX_UimUrl_HashCode").HasFillFactor(80);

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.CreationTime).HasColumnType("smalldatetime");
            entity.Property(e => e.LastAccessTime).HasColumnType("smalldatetime");
        });

        modelBuilder.Entity<Uimdomain>(entity =>
        {
            entity.ToTable("UIMDomain");

            entity.Property(e => e.Id)
                .ValueGeneratedNever()
                .HasColumnName("id");
            entity.Property(e => e.Domain)
                .HasMaxLength(400)
                .HasColumnName("domain");
            entity.Property(e => e.SiteId).HasColumnName("siteId");

            entity.HasOne(d => d.Site).WithMany(p => p.Uimdomains)
                .HasForeignKey(d => d.SiteId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_UIMDomain_UIMSite");
        });

        modelBuilder.Entity<UimdomainAlias>(entity =>
        {
            entity.ToTable("UIMDomainAlias");

            entity.Property(e => e.Id)
                .ValueGeneratedNever()
                .HasColumnName("id");
            entity.Property(e => e.Alias)
                .HasMaxLength(400)
                .HasColumnName("alias");
            entity.Property(e => e.Domain)
                .HasMaxLength(400)
                .HasColumnName("domain");
        });

        modelBuilder.Entity<UimmenuXml>(entity =>
        {
            entity.HasKey(e => e.MenuId);

            entity.ToTable("UIMMenuXml");

            entity.Property(e => e.MenuId).ValueGeneratedNever();
            entity.Property(e => e.MenuName).HasMaxLength(500);
            entity.Property(e => e.SiteDomain).HasMaxLength(500);
        });

        modelBuilder.Entity<UimportalDataXml>(entity =>
        {
            entity.HasKey(e => e.SaveTime);

            entity.ToTable("UIMPortalDataXml");

            entity.Property(e => e.SaveTime).HasColumnType("datetime");
            entity.Property(e => e.UipacksXml).HasColumnName("UIPacksXml");
        });

        modelBuilder.Entity<Uimsite>(entity =>
        {
            entity.ToTable("UIMSite");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.BizDomainName)
                .HasMaxLength(50)
                .HasDefaultValue("");
            entity.Property(e => e.IsReadOnly).HasColumnName("isReadOnly");
            entity.Property(e => e.TranslationXml).HasDefaultValue("");
        });

        modelBuilder.Entity<UimuserMenu>(entity =>
        {
            entity.ToTable("UIMUserMenu");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.Name).HasMaxLength(200);
        });

        modelBuilder.Entity<UimuserMenuItem>(entity =>
        {
            entity.ToTable("UIMUserMenuItem");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.ParentItem).HasMaxLength(200);
            entity.Property(e => e.Section).HasMaxLength(100);
            entity.Property(e => e.Title).HasMaxLength(200);

            entity.HasOne(d => d.UserMenu).WithMany(p => p.UimuserMenuItems)
                .HasForeignKey(d => d.UserMenuId)
                .HasConstraintName("FK_UIMUserMenuItem_UIMUserMenu");
        });

        modelBuilder.Entity<UpmTemplate>(entity =>
        {
            entity.HasKey(e => new { e.TemplateId, e.Language });

            entity.ToTable("upmTemplates");

            entity.Property(e => e.TemplateId).HasColumnName("TemplateID");
            entity.Property(e => e.Language)
                .HasMaxLength(2)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.LastUpdateTime)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.RegisterTime)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.TemplateTypeId)
                .HasMaxLength(300)
                .HasColumnName("TemplateTypeID");

            entity.HasOne(d => d.TemplateType).WithMany(p => p.UpmTemplates)
                .HasForeignKey(d => d.TemplateTypeId)
                .HasConstraintName("FK_upmTemplates_upmTemplateTypes");
        });

        modelBuilder.Entity<UpmTemplateType>(entity =>
        {
            entity.ToTable("upmTemplateTypes");

            entity.Property(e => e.Id)
                .HasMaxLength(300)
                .HasComputedColumnSql("(CONVERT([nvarchar](300),(CONVERT([varchar](50),[ContentId],0)+'_')+[TemplateType],0))", true);
            entity.Property(e => e.ContentId).HasColumnName("ContentID");
            entity.Property(e => e.LastUpdateTime)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.RegisterTime)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.SubsystemId).HasColumnName("SubsystemID");
        });

        modelBuilder.Entity<Video>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Videos__3214EC07B236EA54");
            entity.Property(c => c.Id).ValueGeneratedOnAdd().UseIdentityColumn();
            entity.ToTable("Videos", "DidarDan");
            entity.Property(e => e.Url)
                .HasMaxLength(250)
                .HasColumnName("URL");

            // entity.HasMany(d => d.AccUserBizDomains).WithMany(p => p.Videos)
            //     .UsingEntity<Dictionary<string, object>>(
            //         "AccUserBizDomainVideo",
            //         r => r.HasOne<AccUserBizDomain>().WithMany()
            //             .HasForeignKey("AccUserBizDomainId")
            //             .OnDelete(DeleteBehavior.ClientSetNull)
            //             .HasConstraintName("FK_accUserBizDomainVideo_accUserBizDomain"),
            //         l => l.HasOne<Video>().WithMany()
            //             .HasForeignKey("VideoId")
            //             .OnDelete(DeleteBehavior.ClientSetNull)
            //             .HasConstraintName("FK_accUserBizDomainVideo_Videos"),
            //         j =>
            //         {
            //             j.HasKey("VideoId", "AccUserBizDomainId").HasName("VideoId_accUserBizDomainId");
            //             j.ToTable("accUserBizDomainVideo", "DidarDan");
            //             j.IndexerProperty<Guid>("AccUserBizDomainId").HasColumnName("accUserBizDomainId");
            //         });
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
