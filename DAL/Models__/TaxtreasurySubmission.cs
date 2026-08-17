using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("TAXTreasurySubmission")]
public partial class TaxtreasurySubmission
{
    [Key]
    [Column("TAXTreasurySubmissionId")]
    public long TaxtreasurySubmissionId { get; set; }

    public long? TaxId { get; set; }

    public double? Amount { get; set; }

    [StringLength(100)]
    public string? TreasuryType { get; set; }

    public long? CompanyId { get; set; }

    public long? EnteredBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? DateOfEntered { get; set; }

    public long? BankId { get; set; }

    [StringLength(70)]
    [Unicode(false)]
    public string? BranchName { get; set; }

    [StringLength(70)]
    [Unicode(false)]
    public string? ChallanNo { get; set; }

    [Column("GovtACCCode")]
    [StringLength(50)]
    [Unicode(false)]
    public string? GovtAcccode { get; set; }

    [ForeignKey("CompanyId")]
    [InverseProperty("TaxtreasurySubmissions")]
    public virtual Company? Company { get; set; }

    [ForeignKey("TaxId")]
    [InverseProperty("TaxtreasurySubmissions")]
    public virtual Tax? Tax { get; set; }
}
