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
    public interface IDepartment_Repo
    {
        public IList<Department?> AllDepartment(Department? Entty);
        public IList<InputOptions_VM?> AllDepartmentCustModel(RequiredInputInfos_VM? Entty);
        public IList<InputOptions_VM?> DepartmentByDynamicField(RequiredInputInfos_VM? Entty);

    }
}
