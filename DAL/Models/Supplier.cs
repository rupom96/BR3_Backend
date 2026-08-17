using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("Supplier")]
[Index("SupplierId", "GroupId", "Name", "LocationId", "CompanyId", "Active", Name = "NonClusteredIndex-20150531-140905")]
[Index("SupplierId", "GroupId", "Name", "CompanyName", Name = "NonClusteredIndex-20150531-140924")]
public partial class Supplier
{
    [Key]
    public long SupplierId { get; set; }

    public long GroupId { get; set; }

    [StringLength(30)]
    [Unicode(false)]
    public string Code { get; set; } = null!;

    [StringLength(5)]
    [Unicode(false)]
    public string Initial { get; set; } = null!;

    [StringLength(500)]
    [Unicode(false)]
    public string Name { get; set; } = null!;

    [StringLength(500)]
    [Unicode(false)]
    public string? ContactPerson { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string? CompanyName { get; set; }

    [StringLength(30)]
    [Unicode(false)]
    public string? Designation { get; set; }

    public long? ProfessionId { get; set; }

    [StringLength(1000)]
    [Unicode(false)]
    public string? Address { get; set; }

    [StringLength(250)]
    [Unicode(false)]
    public string? BusinessAddress1 { get; set; }

    [StringLength(250)]
    [Unicode(false)]
    public string? BusinessAddress2 { get; set; }

    [StringLength(250)]
    [Unicode(false)]
    public string? PersonalAddress1 { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? PersonalAddress2 { get; set; }

    public long CountryId { get; set; }

    [StringLength(20)]
    [Unicode(false)]
    public string? Fax { get; set; }

    [StringLength(70)]
    [Unicode(false)]
    public string? Phone { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? Email { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime DateofEntry { get; set; }

    [StringLength(10)]
    [Unicode(false)]
    public string? BusinessZip { get; set; }

    [StringLength(10)]
    [Unicode(false)]
    public string? PersonalZip { get; set; }

    [StringLength(20)]
    [Unicode(false)]
    public string? PersonalFax { get; set; }

    [StringLength(70)]
    [Unicode(false)]
    public string? PersonalPhone { get; set; }

    [StringLength(40)]
    [Unicode(false)]
    public string? PersonalEmail { get; set; }

    [StringLength(30)]
    [Unicode(false)]
    public string? BusinessMobile1 { get; set; }

    [StringLength(30)]
    [Unicode(false)]
    public string? BusinessMobile2 { get; set; }

    [StringLength(30)]
    [Unicode(false)]
    public string? BusinessMobile3 { get; set; }

    [StringLength(30)]
    [Unicode(false)]
    public string? PersonalMobile { get; set; }

    public long? PersonalCountryId { get; set; }

    [StringLength(500)]
    [Unicode(false)]
    public string? Notes { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? OpeningDate { get; set; }

    public double? OpeningBalance { get; set; }

    public long LocationId { get; set; }

    public long CompanyId { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string? Active { get; set; }

    public long EntryBy { get; set; }

    public long? AsCompanyId { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? VatRegNo { get; set; }

    [Column("TIN")]
    [StringLength(50)]
    [Unicode(false)]
    public string? Tin { get; set; }

    public long? ReferenceId { get; set; }

    public long? EmployeeId { get; set; }

    
}
