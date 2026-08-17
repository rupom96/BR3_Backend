using DAL.VMModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Repository.VM_Interface
{
    public interface ICase2TablesAnalysis_VMRepo
    {
        public IList<AccAnalysisMod_VM>? GetRowsByAccId(AccAnalysisMod_VM? obj);
        public int? DeleteMatchedAllRows(AccAnalysisMod_VM? obj);
        public int? InsertRow(AccAnalysisMod_VM? obj);
        public int? DeleteRowsByAnalysisGroupIdAndAccId(AccAnalysisMod_VM? obj);

    }
}
