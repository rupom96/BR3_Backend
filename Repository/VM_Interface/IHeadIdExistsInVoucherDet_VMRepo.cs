using DAL.VMModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Repository.VM_Interface
{
    public interface IHeadIdExistsInVoucherDet_VMRepo
    {
        public IList<HeadIdExistsInVoucherDet_VM>? GetRowsByGroupId(HeadIdExistsInVoucherDet_VM? obj);
    }
}
