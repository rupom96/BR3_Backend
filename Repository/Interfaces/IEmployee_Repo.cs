using DAL.Models;
using DAL.VMModel;


namespace Repository.Interfaces
{
    public interface IEmployee_Repo
    {
        public IList<InputOptions_VM?> AllEmployeeCustModel(RequiredInputInfos_VM? Entty);
        public IList<InputOptions_VM?> EmployeeByDynamicField(RequiredInputInfos_VM? Entty);
    }
}
