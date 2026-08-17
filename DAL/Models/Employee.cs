using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("Employee")]
[Index("Code", "Name", Name = "CN")]
public partial class Employee
{
    [Key]
    public long EmployeeId { get; set; }

    [StringLength(10)]
    [Unicode(false)]
    public string Code { get; set; } = null!;

    [StringLength(200)]
    [Unicode(false)]
    public string Name { get; set; } = null!;

    public long UserId { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string SalesPerson { get; set; } = null!;

    public long CompanyId { get; set; }

    public long LocationId { get; set; }

    public long DesignationId { get; set; }

    [Column("IMEINo")]
    [StringLength(30)]
    [Unicode(false)]
    public string? Imeino { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? Email { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string? DeliveryMan { get; set; }

    public long? DepartmentId { get; set; }

    public long? BuyerId { get; set; }

    public long? AccountsId { get; set; }

    public double? MonthlySalary { get; set; }

    public double? SalesCommPecentage { get; set; }

    [Required]
    public bool? Active { get; set; }

    public double? CostToCompany { get; set; }

    
}
