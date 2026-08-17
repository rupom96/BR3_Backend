using DAL.Models;
using DAL.Repositories;
using DAL.VMModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Repository.Interfaces
{
    public interface IBiznessEventType_Repo
    {
        public IList<BiznessEventType?> AllBiznessEventType(BiznessEventType? Entty);
        public IList<InputOptions_VM?> AllBiznessEventTypeCustModel(RequiredInputInfos_VM? Entty);
        public IList<InputOptions_VM?> BiznessEventTypeByDynamicField(RequiredInputInfos_VM? Entty);

    }
}
