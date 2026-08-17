using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.VMModel
{
    public class PerInputInfo_VM
    {
        public string? InputName { get; set; }
        public IList<InputOptions_VM?> InputOptions { get; set; } = null!;
    }
}
