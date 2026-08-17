using DAL.VMModel;
using DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Repository.VM_Interface
{
    public interface IV_AnalysisGroupByAccId_VMRepo
    {
        public IList<V_AnalysisGroupByAccId_VM> GetRowsByAccId(V_AnalysisGroupByAccId_VM? obj);
        public IList<V_AnalysisGroupByAccIdMoreInfo_VM>? GetSingleRowByAccHeadId(V_AnalysisGroupByAccIdMoreInfo_VM? obj);


    }
}
