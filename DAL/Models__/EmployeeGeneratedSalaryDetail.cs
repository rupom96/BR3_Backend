using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("EmployeeGeneratedSalaryDetail")]
public partial class EmployeeGeneratedSalaryDetail
{
    [Key]
    public int Id { get; set; }

    public long? GeneratedSalaryId { get; set; }

    public long? AllowanceId { get; set; }

    public double? Amount { get; set; }

    [ForeignKey("AllowanceId")]
    [InverseProperty("EmployeeGeneratedSalaryDetails")]
    public virtual SalaryAllowance? Allowance { get; set; }

    [ForeignKey("GeneratedSalaryId")]
    [InverseProperty("EmployeeGeneratedSalaryDetails")]
    public virtual EmployeeGeneratedSalary? GeneratedSalary { get; set; }
}
