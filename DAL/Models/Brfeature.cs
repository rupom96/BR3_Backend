using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

public class Brfeature
{
    public long FeatureId { get; set; }
    public string? ModuleName { get; set; }
    public string? Name { get; set; }
    public string? Caption { get; set; }
    public long? CompanyId { get; set; }
    public bool? IsAllowed { get; set; }

}
