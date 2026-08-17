using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("FormSettingDetail")]
public partial class FormSettingDetail
{
    [Key]
    public long FormSettingDetailId { get; set; }

    public long FormSettingId { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string Name { get; set; } = null!;

    public long UserId { get; set; }
}
