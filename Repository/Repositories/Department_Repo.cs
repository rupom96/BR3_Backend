using DAL.DBContext;
using DAL.Interfaces;
using DAL.Models;
using DAL.Repositories;
using DAL.VMModel;
using Repository.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Repository.Repositories
{
    public class Department_Repo : GenericRepository<Department>, IDepartment_Repo
    {

        private new readonly DB_Context _context;
        private readonly IAppRead_WriteDbConn<Department> AppRead_WriteDbConn;
        private readonly IAppRead_WriteDbConn<InputOptions_VM> AppRead_WriteDbConnInpOpt;



        public Department_Repo(DB_Context context) : base(context)
        {
            _context = context;
            AppRead_WriteDbConn = new AppRead_WriteDbConn<Department>(context);
            AppRead_WriteDbConnInpOpt = new AppRead_WriteDbConn<InputOptions_VM>(_context);
        }

        public IList<Department?> AllDepartment(Department? Entty)
        {
            string query = @"SELECT Name,DepartmentId FROM Department where CompanyId=@CompanyId and Name <> '' and DepartmentId is not null ORDER BY Name";
            return (IList<Department?>)AppRead_WriteDbConn.Query(query, Entty!);
        }

        public IList<InputOptions_VM?> AllDepartmentCustModel(RequiredInputInfos_VM? Entty)
        {
            string query = @"SELECT CONCAT(Name, ' (Code: ', COALESCE(NULLIF(Code, ''), 'None'), ')') AS Name, '" + Entty!.InputName + "' as InputName, 'DepartmentId' as PropertyName,DepartmentId as Id FROM Department where DepartmentId is not null and Name <> '' and CompanyId=@CompanyId ORDER BY Name;";

            return (IList<InputOptions_VM?>)AppRead_WriteDbConnInpOpt.Query(query, Entty!);
        }
        public IList<InputOptions_VM?> DepartmentByDynamicField(RequiredInputInfos_VM? Entty)
        {
            string query = @"SELECT Name, '" + Entty!.InputName + "' as InputName, 'DepartmentId' as PropertyName,DepartmentId as Id FROM Department where " + Entty!.QueryField + "=@QueryFieldVal and DepartmentId is not null and Name <> '' and CompanyId=@CompanyId";

            return (IList<InputOptions_VM?>)AppRead_WriteDbConnInpOpt.Query(query, Entty);
        }



    }
}
