using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("tempCreditRealizationMatrix_Left")]
public partial class TempCreditRealizationMatrixLeft
{
    [Key]
    public long Id { get; set; }

    [StringLength(2)]
    [Unicode(false)]
    public string Type { get; set; } = null!;

    [StringLength(50)]
    [Unicode(false)]
    public string IdNo { get; set; } = null!;

    [Column(TypeName = "datetime")]
    public DateTime Date { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? PromiseDate { get; set; }

    public double Amount { get; set; }

    public double Settled { get; set; }

    public double Due { get; set; }

    public long BuyerId { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime DateOfEntry { get; set; }

    [ForeignKey("BuyerId")]
    [InverseProperty("TempCreditRealizationMatrixLefts")]
    public virtual Buyer Buyer { get; set; } = null!;

    [InverseProperty("Left")]
    public virtual ICollection<TempCreditRealizationMatrixRight> TempCreditRealizationMatrixRights { get; } = new List<TempCreditRealizationMatrixRight>();
}
