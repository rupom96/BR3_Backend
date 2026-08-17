using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Keyless]
public partial class VwChequePrintHistoryLastPrintedId
{
    public long? ChequePrintHistoryId { get; set; }
}
