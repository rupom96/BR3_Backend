using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("SalesDetail_AdditionalInformation")]
public partial class SalesDetailAdditionalInformation
{
    [Key]
    public Guid SalesDetailAdditionalInformationId { get; set; }

    public Guid? SalesDetailId { get; set; }

    public Guid? SalesOrderDetailId { get; set; }

    [StringLength(50)]
    public string? SecondaryCustomerName { get; set; }

    [StringLength(20)]
    public string? SecondaryCustomerType { get; set; }

    [StringLength(200)]
    public string? SecondaryCustomerAddress { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string? SecondaryCustomerSex { get; set; }

    [Column(TypeName = "date")]
    public DateTime? SecondaryCustomerDateOfBirth { get; set; }

    [StringLength(50)]
    public string? ContactNo { get; set; }

    [Column(TypeName = "date")]
    public DateTime? SecondarySalesDate { get; set; }

    public double? SecondarySalesAmount { get; set; }

    [StringLength(100)]
    public string? SecondaryCustomerFatherName { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? Nationality { get; set; }

    [ForeignKey("SalesDetailId")]
    [InverseProperty("SalesDetailAdditionalInformations")]
    public virtual SalesDetail? SalesDetail { get; set; }

    [ForeignKey("SalesOrderDetailId")]
    [InverseProperty("SalesDetailAdditionalInformations")]
    public virtual SalesOrderDetail? SalesOrderDetail { get; set; }
}
