using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("BiznessEvent")]
[Index("BiznessEventId", "Name", "MenuId", "StockInvolved", "Approval", Name = "NonClusteredIndex-20190212-111611")]
public partial class BiznessEvent
{
    [Key]
    public long BiznessEventId { get; set; }

    [StringLength(30)]
    [Unicode(false)]
    public string Name { get; set; } = null!;

    public long MenuId { get; set; }

    public bool StockInvolved { get; set; }

    public bool? AccVoucherInvolved { get; set; }

    public bool? Approval { get; set; }

    public bool? DataImport { get; set; }

    [StringLength(200)]
    [Unicode(false)]
    public string? DataImportTableString { get; set; }

    [StringLength(200)]
    [Unicode(false)]
    public string? DataImportFieldConversionString { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime DateOfEntry { get; set; }

    public bool? ActionSpecificEvent { get; set; }

    [InverseProperty("AssetEvent")]
    public virtual ICollection<AssetStatusChange> AssetStatusChangeAssetEvents { get; } = new List<AssetStatusChange>();

    [InverseProperty("PreviousStatusNavigation")]
    public virtual ICollection<AssetStatusChange> AssetStatusChangePreviousStatusNavigations { get; } = new List<AssetStatusChange>();

    [InverseProperty("RequiredStatusNavigation")]
    public virtual ICollection<AssetStatusChange> AssetStatusChangeRequiredStatusNavigations { get; } = new List<AssetStatusChange>();

    [InverseProperty("BiznessEvent")]
    public virtual ICollection<BiznessEventActionRole> BiznessEventActionRoles { get; } = new List<BiznessEventActionRole>();

    [InverseProperty("BiznessEvent")]
    public virtual ICollection<BiznessEventActionUser> BiznessEventActionUsers { get; } = new List<BiznessEventActionUser>();

    [InverseProperty("BiznessEvent")]
    public virtual ICollection<BiznessEventDetailSubEvent> BiznessEventDetailSubEvents { get; } = new List<BiznessEventDetailSubEvent>();

    [InverseProperty("BiznessEvent")]
    public virtual ICollection<BiznessEventDetail> BiznessEventDetails { get; } = new List<BiznessEventDetail>();

    [InverseProperty("BiznessEvent")]
    public virtual ICollection<BiznessEventTypeDetail> BiznessEventTypeDetails { get; } = new List<BiznessEventTypeDetail>();

    [InverseProperty("BiznessEvent")]
    public virtual ICollection<EventTaskListMonitoring> EventTaskListMonitorings { get; } = new List<EventTaskListMonitoring>();

    [InverseProperty("BiznessEvent")]
    public virtual ICollection<EventTask> EventTasks { get; } = new List<EventTask>();

    [InverseProperty("BiznessEvent")]
    public virtual ICollection<HelpTextFile> HelpTextFiles { get; } = new List<HelpTextFile>();

    [InverseProperty("BiznessEvent")]
    public virtual ICollection<MultiLevelApprovalMatrix> MultiLevelApprovalMatrices { get; } = new List<MultiLevelApprovalMatrix>();

    [InverseProperty("BiznessEvent")]
    public virtual ICollection<MultiLevelApproval> MultiLevelApprovals { get; } = new List<MultiLevelApproval>();

    [InverseProperty("BiznessEvent")]
    public virtual ICollection<PostedTransaction> PostedTransactions { get; } = new List<PostedTransaction>();

    [InverseProperty("BiznessEvent")]
    public virtual ICollection<ProductTaxVm> ProductTaxVms { get; } = new List<ProductTaxVm>();

    [InverseProperty("BiznessEvent")]
    public virtual ICollection<Reason> Reasons { get; } = new List<Reason>();

    [InverseProperty("BiznessEventForVoucherNavigation")]
    public virtual ICollection<SalesOrder> SalesOrders { get; } = new List<SalesOrder>();

    [InverseProperty("BiznessEvent")]
    public virtual ICollection<SecurityActivityUserBuyerBe> SecurityActivityUserBuyerBes { get; } = new List<SecurityActivityUserBuyerBe>();

    [InverseProperty("BiznessEvent")]
    public virtual ICollection<SecurityMenuAudit> SecurityMenuAudits { get; } = new List<SecurityMenuAudit>();

    [InverseProperty("BiznessEvent")]
    public virtual ICollection<SecurityMenuBiznessEvent> SecurityMenuBiznessEvents { get; } = new List<SecurityMenuBiznessEvent>();

    [InverseProperty("BiznessEvent")]
    public virtual ICollection<SecurityMenu> SecurityMenus { get; } = new List<SecurityMenu>();

    [InverseProperty("BiznessEvent")]
    public virtual ICollection<TemplateInformation> TemplateInformations { get; } = new List<TemplateInformation>();

    [InverseProperty("BiznessEvent")]
    public virtual ICollection<VoucherDetail> VoucherDetails { get; } = new List<VoucherDetail>();
}
