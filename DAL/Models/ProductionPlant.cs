using Microsoft.EntityFrameworkCore.Metadata.Internal;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Models
{
    public class ProductionPlant
    {
        public long? PlantId { get; set; }
        public string? PlantName { get; set; }
        public DateTime DateOfEntry { get; set; }
    }
}
