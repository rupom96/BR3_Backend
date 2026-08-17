using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("DataForSync")]
public partial class DataForSync
{
    [Key]
    public long DataForSyncId { get; set; }

    [StringLength(150)]
    [Unicode(false)]
    public string? TableName { get; set; }

    public long? TableRowId { get; set; }

    [StringLength(10)]
    public string? Status { get; set; }

    [Column(TypeName = "date")]
    public DateTime? DateOfEntry { get; set; }
}
