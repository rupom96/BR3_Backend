using DAL.DBContext;
using DAL.Interfaces;
using DAL.Repositories;
using System.Data;
using DAL.VMModel;
using Repository.VM_Interface;
using DAL.Models;
using Repository.Interfaces;

namespace Repository.VM_Repositories
{


    public class ProductionPlantAndProductGroup_VMR : GenericRepository<ProductionPlantAndProductGroup_VM>, IProductionPlantAndProductGroup_VMR
	{
		#region "Constructor"
		private new readonly DB_Context _context;
		private readonly IAppRead_WriteDbConn<ProductionPlantAndProductGroup_VM> AppRead_WriteDbConn;

		public ProductionPlantAndProductGroup_VMR(DB_Context context) : base(context)
		{
			_context = context;
			AppRead_WriteDbConn = new AppRead_WriteDbConn<ProductionPlantAndProductGroup_VM>(_context);

		}
		#endregion

		private string sql = "";

        public IList<ProductionPlantAndProductGroup_VM> AllProductionPlantAndProductGroup()
        {
            try
            {

                sql = @"SELECT ProductionPlantAndProductGroup.ProductionPlantAndProductGroupId, ProductionPlant.PlantId, ProductionPlant.PlantName, ProductionSubPlant.SubPlantId, ProductionSubPlant.SubPlantName, 
                  ProductGroup.ProductGroupId, ProductGroup.Name AS ProductGroupName, ProductionPlantAndProductGroup.DateOfEntry
                  FROM     ProductionPlantAndProductGroup LEFT OUTER JOIN
                                  ProductGroup ON ProductionPlantAndProductGroup.ProductGroupId = ProductGroup.ProductGroupId LEFT OUTER JOIN
                                  ProductionSubPlant ON ProductionPlantAndProductGroup.SubPlantId = ProductionSubPlant.SubPlantId LEFT OUTER JOIN
                                  ProductionPlant ON ProductionPlantAndProductGroup.PlantId = ProductionPlant.PlantId
                  ORDER BY ProductionPlantAndProductGroup.DateOfEntry DESC";

                return (IList<ProductionPlantAndProductGroup_VM>)AppRead_WriteDbConn.Query(sql);
            }
            catch (Exception)
            {
                throw;
            }
        }

    }
}
