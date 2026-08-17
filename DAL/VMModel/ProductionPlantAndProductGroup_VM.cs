using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.VMModel
{
    public class ProductionPlantAndProductGroup_VM
    {
        public long? ProductionPlantAndProductGroupId { get; set; }
        public long? PlantId { get; set; }
        public string? PlantName { get; set; }
        public long? SubPlantId { get; set; }
        public string? SubPlantName { get; set; }
        public long? ProductGroupId { get; set; }
        public string? ProductGroupName { get; set; }
        public DateTime? DateOfEntry { get; set; }

    }
}
