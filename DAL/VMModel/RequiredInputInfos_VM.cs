using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.VMModel
{
    public class RequiredInputInfos_VM
    {
       public string? InputName { get; set; }
       public string? QueryTable { get; set; }
       public string? QueryField { get; set; }

        public long? QueryFieldVal { get; set; }

        public long? CompanyId { get; set; }
        public long? LocationId { get; set; }


        //queryTable: '', queryField: '', queryFieldVal

    }
}
