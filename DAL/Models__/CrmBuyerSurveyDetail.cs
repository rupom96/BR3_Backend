using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("CRM_BuyerSurveyDetail")]
public partial class CrmBuyerSurveyDetail
{
    [Key]
    [Column("CRM_BuyerSurveyDetailId")]
    public long CrmBuyerSurveyDetailId { get; set; }

    public long BuyerId { get; set; }

    public long EmployeeId { get; set; }

    [Column("ISPName")]
    [StringLength(150)]
    [Unicode(false)]
    public string? Ispname { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? ConnectionType { get; set; }

    [Column("DataBW")]
    [StringLength(20)]
    [Unicode(false)]
    public string? DataBw { get; set; }

    public int? NoOfDevice { get; set; }

    [StringLength(250)]
    [Unicode(false)]
    public string? UsageSoftware { get; set; }

    public long? ProductId { get; set; }

    [StringLength(20)]
    [Unicode(false)]
    public string? Priority { get; set; }

    [Column("CPE")]
    public bool? Cpe { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? SurveyDeadLine { get; set; }

    [StringLength(500)]
    [Unicode(false)]
    public string? Remarks { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string? BillingApprovalStatus { get; set; }

    [StringLength(20)]
    [Unicode(false)]
    public string? PackageType { get; set; }

    public long? ConnectivityType { get; set; }

    public int? WorkStation { get; set; }

    [Column("CurrentlyConnectedISP")]
    public bool? CurrentlyConnectedIsp { get; set; }

    public Guid? SalesOrderId { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? LastBillGeneratedDate { get; set; }

    [StringLength(500)]
    [Unicode(false)]
    public string? BillingAddress { get; set; }

    [StringLength(500)]
    [Unicode(false)]
    public string? InstallationAddress { get; set; }

    public long? AssignedEngineer { get; set; }

    public long? PopId { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? Longitude { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? Latitude { get; set; }

    [Column("IPAddress")]
    [StringLength(20)]
    [Unicode(false)]
    public string? Ipaddress { get; set; }

    [Column("MRCType")]
    [StringLength(20)]
    [Unicode(false)]
    public string? Mrctype { get; set; }

    [Column("OTCType")]
    [StringLength(20)]
    [Unicode(false)]
    public string? Otctype { get; set; }

    [Column("MRCAmount")]
    public double? Mrcamount { get; set; }

    [Column("OTCAmount")]
    public double? Otcamount { get; set; }

    public int? BillingCycleDays { get; set; }

    [Column("FirstMRCBillingDate", TypeName = "datetime")]
    public DateTime? FirstMrcbillingDate { get; set; }

    public double? RequiredAmount { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string? PreSalesRequired { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string? IsUpdate { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? SurveyDate { get; set; }

    [Column("OtherPOP")]
    [StringLength(50)]
    [Unicode(false)]
    public string? OtherPop { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? BoxName { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string? PowerArrangement { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? UpdatedDate { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? EntryDate { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? StatusChangeDate { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string? ServiceStatus { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? FinalInstallationDate { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string? CustomerStatus { get; set; }

    public long? BillCollectorId { get; set; }

    public short? GracePeriod { get; set; }

    [StringLength(150)]
    [Unicode(false)]
    public string? PropertyOwner { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? TowerHeight { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? TowerType { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? TowerGrounding { get; set; }

    public long? RadioType { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? TowerSetup { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? SurveyType { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? ConnectivityMode { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? RadioQty { get; set; }

    [StringLength(500)]
    [Unicode(false)]
    public string? TechnicalRemarks { get; set; }

    [StringLength(500)]
    [Unicode(false)]
    public string? HardwareRemarks { get; set; }

    [StringLength(500)]
    [Unicode(false)]
    public string? BandWidth { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? SiteSurveyNo { get; set; }

    [StringLength(500)]
    [Unicode(false)]
    public string? RouterInfo { get; set; }

    [Column("POPEndRouterIP")]
    [StringLength(100)]
    [Unicode(false)]
    public string? PopendRouterIp { get; set; }

    [Column("POPEndSwitchIP")]
    [StringLength(100)]
    [Unicode(false)]
    public string? PopendSwitchIp { get; set; }

    [Column("VLANID")]
    [StringLength(50)]
    [Unicode(false)]
    public string? Vlanid { get; set; }

    [Column("SW")]
    [StringLength(50)]
    [Unicode(false)]
    public string? Sw { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? Port { get; set; }

    public long? ConnectedPopId { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string? FiberCode { get; set; }

    [StringLength(500)]
    [Unicode(false)]
    public string? ConnectivityDetails { get; set; }

    [StringLength(200)]
    [Unicode(false)]
    public string? ConnectivityTypeName { get; set; }

    [StringLength(500)]
    [Unicode(false)]
    public string? TechnicalNote { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string? SubnetMusk { get; set; }

    [Column("GatewayIP")]
    [StringLength(100)]
    [Unicode(false)]
    public string? GatewayIp { get; set; }

    [Column("MRTGUserID")]
    [StringLength(100)]
    [Unicode(false)]
    public string? MrtguserId { get; set; }

    [Column("MRTGPassword")]
    [StringLength(200)]
    [Unicode(false)]
    public string? Mrtgpassword { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? InstallationStatus { get; set; }

    [Column("NTTN")]
    [StringLength(1)]
    [Unicode(false)]
    public string? Nttn { get; set; }

    [Column("NTTNProvider")]
    [StringLength(150)]
    [Unicode(false)]
    public string? Nttnprovider { get; set; }

    [Column("NTTNDetails")]
    [StringLength(500)]
    [Unicode(false)]
    public string? Nttndetails { get; set; }

    [Column("ScridAndPOC")]
    [StringLength(200)]
    [Unicode(false)]
    public string? ScridAndPoc { get; set; }

    [StringLength(200)]
    [Unicode(false)]
    public string? ColorCode { get; set; }

    [StringLength(500)]
    [Unicode(false)]
    public string? InstallationStatusRemarks { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string? SurveyLocation { get; set; }

    [StringLength(500)]
    [Unicode(false)]
    public string? SurveyAddress { get; set; }

    [StringLength(10)]
    [Unicode(false)]
    public string? BillGroup { get; set; }

    public long? StatusId { get; set; }

    [StringLength(500)]
    [Unicode(false)]
    public string? ServiceDetail { get; set; }

    [StringLength(200)]
    [Unicode(false)]
    public string? DomainName { get; set; }

    [ForeignKey("AssignedEngineer")]
    [InverseProperty("CrmBuyerSurveyDetailAssignedEngineerNavigations")]
    public virtual Employee? AssignedEngineerNavigation { get; set; }

    [ForeignKey("BillCollectorId")]
    [InverseProperty("CrmBuyerSurveyDetailBillCollectors")]
    public virtual Employee? BillCollector { get; set; }

    [ForeignKey("BuyerId")]
    [InverseProperty("CrmBuyerSurveyDetails")]
    public virtual Buyer Buyer { get; set; } = null!;

    [ForeignKey("ConnectedPopId")]
    [InverseProperty("CrmBuyerSurveyDetailConnectedPops")]
    public virtual Pop? ConnectedPop { get; set; }

    [ForeignKey("ConnectivityType")]
    [InverseProperty("CrmBuyerSurveyDetails")]
    public virtual ConnectivityType? ConnectivityTypeNavigation { get; set; }

    [InverseProperty("CrmBuyerSurveyDetail")]
    public virtual ICollection<CrmBuyerSurveyDetailProduct> CrmBuyerSurveyDetailProducts { get; } = new List<CrmBuyerSurveyDetailProduct>();

    [ForeignKey("EmployeeId")]
    [InverseProperty("CrmBuyerSurveyDetailEmployees")]
    public virtual Employee Employee { get; set; } = null!;

    [ForeignKey("PopId")]
    [InverseProperty("CrmBuyerSurveyDetailPops")]
    public virtual Pop? Pop { get; set; }

    [InverseProperty("CrmBuyerSurveyDetail")]
    public virtual ICollection<ProcurementRequisitionDetail> ProcurementRequisitionDetails { get; } = new List<ProcurementRequisitionDetail>();

    [ForeignKey("ProductId")]
    [InverseProperty("CrmBuyerSurveyDetailProducts")]
    public virtual Product? Product { get; set; }

    [ForeignKey("RadioType")]
    [InverseProperty("CrmBuyerSurveyDetailRadioTypeNavigations")]
    public virtual Product? RadioTypeNavigation { get; set; }

    [ForeignKey("SalesOrderId")]
    [InverseProperty("CrmBuyerSurveyDetails")]
    public virtual SalesOrder? SalesOrder { get; set; }

    [InverseProperty("CrmBuyerSurveyDetail")]
    public virtual ICollection<SalesOrderDetail> SalesOrderDetails { get; } = new List<SalesOrderDetail>();

    [InverseProperty("CrmBuyerSurveyDetail")]
    public virtual ICollection<SalesOrderDownTime> SalesOrderDownTimes { get; } = new List<SalesOrderDownTime>();

    [InverseProperty("CrmBuyerSurveyDetail")]
    public virtual ICollection<ServiceUpgradeDowngrade> ServiceUpgradeDowngrades { get; } = new List<ServiceUpgradeDowngrade>();

    [InverseProperty("CrmBuyerSurveyDetail")]
    public virtual ICollection<Sla> Slas { get; } = new List<Sla>();

    [ForeignKey("StatusId")]
    [InverseProperty("CrmBuyerSurveyDetails")]
    public virtual CrmBuyerStatus? Status { get; set; }
}
