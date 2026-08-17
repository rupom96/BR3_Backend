using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models
{
    [Table("VoucherNo")]
    [Index("VoucherNo1", "LocationId", "CompanyId", Name = "Ind")]
    [Index("VoucherNoId", "VoucherNo1", "Year", "LocationId", "CompanyId", Name = "NonClusteredIndex-20150531-141327")]
    public partial class VoucherNo
    {
        [Key]
        public long VoucherNoId { get; set; }

        [Column("VoucherNo")]
        [StringLength(50)]
        public string? VoucherNo1 { get; set; } = null!;

        [StringLength(4)]
        public string? Year { get; set; } = null!;

        [StringLength(3)]
        [Unicode(false)]
        public string? Initial { get; set; } = null!;

        public long LocationId { get; set; }

        public long CompanyId { get; set; }
    }
}