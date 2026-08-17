using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("TempCQHistory")]
public partial class TempCqhistory
{
    [Key]
    public long Id { get; set; }

    [StringLength(50)]
    public string? ChequeNo { get; set; }

    public long? CustomerId { get; set; }

    [StringLength(500)]
    public string? CustomerName { get; set; }

    [StringLength(50)]
    public string? CurrentStatus { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? RecDate { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? ChequeDate { get; set; }

    public long? BankId { get; set; }

    [StringLength(500)]
    public string? BankName { get; set; }

    public string? RemarksForStatusB { get; set; }

    [StringLength(150)]
    public string? ChequeFullStatus { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? CollectionDate { get; set; }

    [Column(TypeName = "decimal(18, 2)")]
    public decimal? CollectionAmount { get; set; }

    public long? LocationId { get; set; }

    [StringLength(150)]
    public string? LocationName { get; set; }

    [Column(TypeName = "decimal(18, 2)")]
    public decimal? ChequeAmount { get; set; }

    [StringLength(50)]
    public string? UserName { get; set; }

    public long? UserId { get; set; }

    public long? CompanyId { get; set; }

    public long? Sequence { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? TreatmentDate { get; set; }

    [StringLength(50)]
    public string? LastStatus { get; set; }

    [StringLength(50)]
    public string? FromDate { get; set; }

    [StringLength(50)]
    public string? Todate { get; set; }
}
