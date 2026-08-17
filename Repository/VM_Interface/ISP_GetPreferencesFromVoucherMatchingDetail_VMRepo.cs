using DAL.VMModel;
using DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Repository.VM_Interface
{
    public interface ISP_GetPreferencesFromVoucherMatchingDetail_VMRepo
    {
        public IList<SP_GetPreferencesFromVoucherMatchingDetail_VM> GetPreferences(SP_GetPreferencesFromVoucherMatchingDetail_VM? obj);

    }
}
