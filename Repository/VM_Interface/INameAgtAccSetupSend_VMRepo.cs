using DAL.VMModel;
using DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Repository.VM_Interface
{
    public interface INameAgtAccSetupSend_VMRepo
    {
        public IList<NameAgtAccSetupSend_VM?> GetAllRowsByAccId(NameAgtAccSetupSend_VM? obj);

    }
}
