using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("ReportMasterDetail")]
public partial class ReportMasterDetail
{
    [Key]
    public long ReportMasterDetailId { get; set; }

    public long? ReportMasterId { get; set; }

    [Column("id")]
    [StringLength(150)]
    [Unicode(false)]
    public string? Id { get; set; }

    [StringLength(150)]
    [Unicode(false)]
    public string? FieldName { get; set; }

    [StringLength(150)]
    [Unicode(false)]
    public string? ReportHeaderCaption { get; set; }

    [StringLength(150)]
    [Unicode(false)]
    public string? ReportFormControlCaption { get; set; }

    public bool? IsReport { get; set; }

    public bool? IsReportGroup { get; set; }

    public bool? IsReportForm { get; set; }

    public bool? IsReportSummarized { get; set; }

    public int? ReportOrder { get; set; }

    public int? FormOrder { get; set; }

    public int? GroupOrder { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? Controlame { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? IsDependency { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? TiggerField { get; set; }

    public bool? IsSort { get; set; }

    [StringLength(4)]
    [Unicode(false)]
    public string? SortDirection { get; set; }

    public int? SortOrder { get; set; }
}
