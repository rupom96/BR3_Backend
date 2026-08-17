using DAL.DBContext;
using DAL.Interfaces;
using DAL.Repositories;
using System.Data;
using DAL.VMModel;
using Repository.VM_Interface;

namespace Repository.VM_Repositories
{
	public class BuyerEmpSupLoc_VMR<T> : GenericRepository<AllBuyerEmpSupLoc_VM>, IBuyerEmpSupLoc_VMR<T>
	{
		#region "Constructor"
		private new readonly DB_Context _context;
		private readonly IAppRead_WriteDbConn<AllBuyerEmpSupLoc_VM> AppRead_WriteDbConn;

		public BuyerEmpSupLoc_VMR(DB_Context context) : base(context)
		{
			_context = context;
			AppRead_WriteDbConn = new AppRead_WriteDbConn<AllBuyerEmpSupLoc_VM>(_context);

		}
		#endregion

		private string sql = "";

		public IEnumerable<T?> AllBuyerEmpSupLoc_VM_List<T>(T? Entty)
		{
			try
			{

				sql = @"SELECT  Name, BuyerId as Id, 'Buyer' as TableName FROM  Buyer where BuyerId is not null and Name <> '' and CompanyId=@CompanyId
                            union all
                            SELECT  Name, SupplierId as Id, 'Supplier' as TableName FROM  Supplier where SupplierId is not null and Name <> '' and CompanyId=@CompanyId
                            union all
                            SELECT  Name, EmployeeId as Id, 'Employee' as TableName FROM  Employee where EmployeeId is not null and Name <> '' and CompanyId=@CompanyId
                            union all
                            SELECT  Name, LocationId as Id, 'Location' as TableName FROM  Location where LocationId is not null and Name <> '' and CompanyId=@CompanyId"
				;

				return (IEnumerable<T?>)AppRead_WriteDbConn.Query(sql, Entty!).AsEnumerable();
			}
			catch (Exception)
			{
				throw;
			}

		}



	}
}
