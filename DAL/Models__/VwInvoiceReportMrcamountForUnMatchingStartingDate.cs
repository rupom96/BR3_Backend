using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Keyless]
public partial class VwInvoiceReportMrcamountForUnMatchingStartingDate
{
    public long ServiceUpgradeDowngradeId { get; set; }

    [Column("SalesOrder_ISPId")]
    public long SalesOrderIspid { get; set; }

    [Column("CRM_BuyerSurveyDetailId")]
    public long? CrmBuyerSurveyDetailId { get; set; }

    public long ProductId { get; set; }

    [Column("MRCAmount")]
    public double? Mrcamount { get; set; }
}
