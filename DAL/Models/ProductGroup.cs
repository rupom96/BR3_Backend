using Microsoft.EntityFrameworkCore.Metadata.Internal;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Models
{
    public class ProductGroup
    {
        public long ProductGroupId { get; set; }
        public string Code { get; set; } = null!;
        public string Name { get; set; } = null!;
        public DateTime DateofEntry { get; set; }
        public double? CreditNoteAllowedDays { get; set; }
        public double? SalesReturnAllowedDays { get; set; }
        public long CompanyId { get; set; }
        public long? GroupManagerId { get; set; }
        public long EntryBy { get; set; }
        public double? MaxRequisitionCost { get; set; }
        public string? SpecificationParam { get; set; }
    }
}
