using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("Com_ComProcessDetail")]
public partial class ComComProcessDetail
{
    [Key]
    [Column("ID")]
    public long Id { get; set; }

    [Column("NotID")]
    public long? NotId { get; set; }

    [InverseProperty("Not")]
    public virtual ICollection<ComComProcessDetail> InverseNot { get; } = new List<ComComProcessDetail>();

    [ForeignKey("NotId")]
    [InverseProperty("InverseNot")]
    public virtual ComComProcessDetail? Not { get; set; }
}
