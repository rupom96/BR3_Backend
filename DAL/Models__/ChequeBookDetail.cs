using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("ChequeBookDetail")]
public partial class ChequeBookDetail
{
    [Key]
    public long ChequeBookDetailId { get; set; }

    public long? ChequeBookId { get; set; }

    [StringLength(20)]
    [Unicode(false)]
    public string? ChequeLeafNo { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string? Used { get; set; }

    public long? VendorId { get; set; }

    [ForeignKey("ChequeBookId")]
    [InverseProperty("ChequeBookDetails")]
    public virtual ChequeBook? ChequeBook { get; set; }
}
