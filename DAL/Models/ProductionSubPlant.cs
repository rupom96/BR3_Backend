using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Models
{
    public class ProductionSubPlant
    {
        public long? SubPlantId { get; set; }
        public string? SubPlantName { get; set; }
        public long PlantId { get; set; }
        public DateTime DateOfEntry { get; set; }
    }
}
