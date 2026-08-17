using DAL.DBContext;
using DAL.Interfaces;
using DAL.Models;
using DAL.Repositories;
using DAL.VMModel;
using Repository.Interfaces;


namespace Repository.Repositories
{
    public class Supplier_Repo : GenericRepository<Supplier>, ISupplier_Repo
    {
        private new readonly DB_Context _context;
        private readonly IAppRead_WriteDbConn<Supplier> AppRead_WriteDbConn;
        private readonly IAppRead_WriteDbConn<InputOptions_VM> AppRead_WriteDbConnInpOpt;



        public Supplier_Repo(DB_Context context) : base(context)
        {
            _context = context;
            AppRead_WriteDbConn = new AppRead_WriteDbConn<Supplier>(context);
            AppRead_WriteDbConnInpOpt = new AppRead_WriteDbConn<InputOptions_VM>(_context);

        }

        public IEnumerable<Supplier?> GetAllSupplier<T>(T? Entty)
        {
            string query = @"SELECT Name,SupplierId FROM Supplier";

            return AppRead_WriteDbConn.Query(query);
        }

        public IList<InputOptions_VM?> AllSupplierCustModel(RequiredInputInfos_VM? Entty)
        {
            string query = @"SELECT CONCAT(Name, ' (Code: ', COALESCE(NULLIF(Code, ''), 'None') , ')') AS Name, '" + Entty!.InputName + "' as InputName, 'SupplierId' as PropertyName,SupplierId as Id FROM Supplier where SupplierId is not null and Name <> '' and CompanyId=@CompanyId ORDER BY Name";

            return (IList<InputOptions_VM?>)AppRead_WriteDbConnInpOpt.Query(query, Entty!);
        }
        public IList<InputOptions_VM?> SupplierByDynamicField(RequiredInputInfos_VM? Entty)
        {
            string query = @"SELECT Name, '" + Entty!.InputName + "' as InputName, 'SupplierId' as PropertyName,SupplierId as Id FROM Supplier where " + Entty!.QueryField + "=@QueryFieldVal and SupplierId is not null and Name <> '' and CompanyId=@CompanyId";

            return (IList<InputOptions_VM?>)AppRead_WriteDbConnInpOpt.Query(query, Entty);
        }

    }
}
