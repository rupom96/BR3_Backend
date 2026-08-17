using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("FormSetting")]
public partial class FormSetting
{
    [Key]
    public long FormSettingId { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? Name { get; set; }
}
