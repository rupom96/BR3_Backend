using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("Employee_GeneratedSalary")]
public partial class EmployeeGeneratedSalary
{
    [Key]
    public long GeneratedSalaryId { get; set; }

    public long EmployeeId { get; set; }

    public long GeneratedMonth { get; set; }

    public long GeneratedYear { get; set; }

    [Column(TypeName = "numeric(18, 4)")]
    public decimal SalaryAmount { get; set; }

    [Column(TypeName = "numeric(18, 4)")]
    public decimal Addition { get; set; }

    [Column(TypeName = "numeric(18, 4)")]
    public decimal Deduction { get; set; }

    [Column(TypeName = "numeric(18, 4)")]
    public decimal NetPayable { get; set; }

    [Column(TypeName = "numeric(18, 4)")]
    public decimal TotalPaid { get; set; }

    [StringLength(500)]
    [Unicode(false)]
    public string? Remarks { get; set; }

    public Guid? VoucherId { get; set; }

    public long CompanyId { get; set; }

    public long EntryBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime EntryDate { get; set; }

    [ForeignKey("CompanyId")]
    [InverseProperty("EmployeeGeneratedSalaries")]
    public virtual Company Company { get; set; } = null!;

    [ForeignKey("EmployeeId")]
    [InverseProperty("EmployeeGeneratedSalaries")]
    public virtual Employee Employee { get; set; } = null!;

    [InverseProperty("GeneratedSalary")]
    public virtual ICollection<EmployeeGeneratedSalaryDetail> EmployeeGeneratedSalaryDetails { get; } = new List<EmployeeGeneratedSalaryDetail>();

    [InverseProperty("GeneratedSalary")]
    public virtual ICollection<EmployeeGeneratedSalaryPayment> EmployeeGeneratedSalaryPayments { get; } = new List<EmployeeGeneratedSalaryPayment>();

    [ForeignKey("EntryBy")]
    [InverseProperty("EmployeeGeneratedSalaries")]
    public virtual SecurityUser EntryByNavigation { get; set; } = null!;

    [ForeignKey("VoucherId")]
    [InverseProperty("EmployeeGeneratedSalaries")]
    public virtual Voucher? Voucher { get; set; }
}
