using DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Repository.Interfaces
{
    public interface IBrfeature_Repo
    {
        //public Brfeature GetAccAnalysisBrFeat(Brfeature? obj);
        public IList<Brfeature> GetBrFeatures(Brfeature? obj);

    }
}
