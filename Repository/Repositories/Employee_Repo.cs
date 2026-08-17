
using DAL.DBContext;
using DAL.Interfaces;
using DAL.Models;
using DAL.Repositories;
using DAL.VMModel;
using Repository.Interfaces;


namespace Repository.Repositories
{
    public class Employee_Repo : GenericRepository<Employee>, IEmployee_Repo
    {
        private new readonly DB_Context _context;
        private readonly IAppRead_WriteDbConn<Employee> AppRead_WriteDbConn;
        private readonly IAppRead_WriteDbConn<InputOptions_VM> AppRead_WriteDbConnInpOpt;



        public Employee_Repo(DB_Context context) : base(context)
        {
            _context = context;
            AppRead_WriteDbConn = new AppRead_WriteDbConn<Employee>(_context);
            AppRead_WriteDbConnInpOpt = new AppRead_WriteDbConn<InputOptions_VM>(_context);

        }

        public IEnumerable<Employee?> GetAllEmployee<T>(T? Entty)
        {
            string query = @"SELECT Name,EmployeeId FROM Employee";

            return AppRead_WriteDbConn.Query(query);
        }

        public IList<InputOptions_VM?> AllEmployeeCustModel(RequiredInputInfos_VM? Entty)
        {
            string query = @"SELECT CONCAT(Name, ' (Code: ', COALESCE(NULLIF(Code, ''), 'None'), ')') AS Name, '" + Entty!.InputName + "' as InputName, 'EmployeeId' as PropertyName,EmployeeId as Id FROM Employee where EmployeeId is not null and Name <> '' and CompanyId=@CompanyId ORDER BY Name;";

            return (IList<InputOptions_VM?>)AppRead_WriteDbConnInpOpt.Query(query, Entty!);
        }
        public IList<InputOptions_VM?> EmployeeByDynamicField(RequiredInputInfos_VM? Entty)
        {
            string query = @"SELECT Name, '" + Entty!.InputName + "' as InputName, 'EmployeeId' as PropertyName,EmployeeId as Id FROM Employee where " + Entty!.QueryField + "=@QueryFieldVal and EmployeeId is not null and Name <> '' and CompanyId=@CompanyId";

            return (IList<InputOptions_VM?>)AppRead_WriteDbConnInpOpt.Query(query, Entty);
        }


    }
}
