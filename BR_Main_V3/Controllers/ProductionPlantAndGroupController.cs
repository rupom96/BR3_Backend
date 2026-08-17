using DAL.DBContext;
using DAL.Models;
using DAL.VMModel;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Service.Common_Service.IServices;
using Service.Common_Service.Services;
using Service.IServices;
using Service.Services;
using System.ComponentModel.Design;
using System.Transactions;


namespace BR_Main_V3.Controllers
{
	[Route("API/[controller]")]
	[ApiController]
    [Authorize]
    public class ProductionPlantAndGroupController : ControllerBase
	{
		#region "Constructor" 

		private readonly DB_Context _context;
		public IProductionPlantAndGroup_Svr ProductionPlantAndGroup_Svr { get; private set; }



		private readonly IWebHostEnvironment _env;


		public ProductionPlantAndGroupController(DB_Context context, IWebHostEnvironment env)
		{
			_context = context;
			_env = env;

            ProductionPlantAndGroup_Svr = new ProductionPlantAndGroup_Svr(_context);
			
		}


		#endregion "Constructor" 
		#region "Http Get" 


        [HttpGet("Get_AllPrdctnPlantAndProdGroup")]
        public ActionResult? Get_AllPrdctnPlantAndProdGroup()
        {
            using TransactionScope scope = new();
            try 
            {
                var response = ProductionPlantAndGroup_Svr.GetAllFromProductionPlantAndGroupVM();
                scope.Complete();
                return response == null ? NotFound() : Ok(response);
            }
			catch(Exception ex)
			{
				throw ex;
			}
        }

        [HttpGet("Get_AllProductionPlant")]
        public ActionResult? Get_AllProductionPlant()
        {
            using TransactionScope scope = new();
            try
            {
                var response = ProductionPlantAndGroup_Svr.GetAllProductionPlant();
                scope.Complete();
                return response == null ? NotFound() : Ok(response);
            }
            catch (Exception ex)
            {
                throw ex;
            }

        }

        [HttpGet("Get_ProductionPlantBySubPlant")]
        public ActionResult? Get_ProductionPlantBySubPlant(int subPlantId)
        {
            using TransactionScope scope = new();
            ProductionSubPlant obj = new()
            {
                SubPlantId= subPlantId,
            };
            try
            {
                var response = ProductionPlantAndGroup_Svr.GetProductionPlantBySubPlant(obj).Select(s => new
                {
                    s!.PlantId,
                    s.PlantName
                }).ToList();
                scope.Complete();
                return response == null ? NotFound() : Ok(response);
                //return null!;
            }
            catch (Exception ex)
            {
                throw ex;
            }

        }

        [HttpGet("Get_AllProductionSubPlant")]
        public ActionResult? Get_AllProductionSubPlant()
        {
            using TransactionScope scope = new();
            try
            {
                var response = ProductionPlantAndGroup_Svr.GetAllProductionSubPlant();
                scope.Complete();
                return response == null ? NotFound() : Ok(response);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        [HttpGet("Get_ProductionSubPlantsByPlant")]
        public ActionResult? Get_ProductionSubPlantsByPlant(int plantId)
        {
            using TransactionScope scope = new();
            ProductionSubPlant obj = new() { 
            PlantId= plantId,
            };
            try
            {
                var response = ProductionPlantAndGroup_Svr.GetProductionSubPlantsByPlant(obj).Select(s => new
                {
                    s!.SubPlantId,
                    s.SubPlantName
                }).ToList();
                scope.Complete();
                return response == null ? NotFound() : Ok(response);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        [HttpGet("Get_AllProductGroup")]
        public ActionResult? Get_AllProductGroup(int companyId)
        {
            using TransactionScope scope = new();
            try
            {
                ProductGroup obj = new();
                obj.CompanyId = companyId;
                var response = ProductionPlantAndGroup_Svr.GetAllProductGroup(obj);
                scope.Complete();
                return response == null ? NotFound() : Ok(response);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        #endregion "Http Get" 


        #region "Http Post" 

        [Route("Post_NewPlant")]
        [HttpPost]
        [RequestSizeLimit(900_000_000)]
        public async Task<ActionResult> Post_NewPlant([FromBody()] ProductionPlant obj)
        {
            using TransactionScope scope = new();
            try
            {
                obj.DateOfEntry = DateTime.Now;
                var response = ProductionPlantAndGroup_Svr.AddNewPlant(obj);
                scope.Complete();
                return response == null ? NotFound() : Ok(response);
            }
            catch (Exception ex)
            {
                return Ok(ex.Message);
            }


        }
        [Route("Post_NewSubPlant")]
        [HttpPost]
        [RequestSizeLimit(900_000_000)]
        public async Task<ActionResult> Post_NewSubPlant([FromBody()] ProductionSubPlant obj)
        {
            using TransactionScope scope = new();
            try
            {
                obj.DateOfEntry = DateTime.Now;
                var response = ProductionPlantAndGroup_Svr.AddNewSubPlant(obj);
                scope.Complete();
                return response == null ? NotFound() : Ok(response);
            }
            catch (Exception ex)
            {
                return Ok(ex.Message);
            }
        }

        [Route("Post_NewProdPlantAndGroup")]
        [HttpPost]
        [RequestSizeLimit(900_000_000)]
        public async Task<ActionResult> Post_NewProdPlantAndGroup([FromBody()] ProductionPlantAndProductGroup obj)
        {
            using TransactionScope scope = new();
            try
            {
                obj.DateOfEntry = DateTime.Now;
                var response = ProductionPlantAndGroup_Svr.AddNewProdPlantAndGroup(obj);
                scope.Complete();
                return response == null ? NotFound() : Ok(response);
            }
            catch (Exception ex)
            {
                return Ok(ex.Message);
            }
        }
        [Route("Update_ProdPlantAndGroup")]
        [HttpPost]
        [RequestSizeLimit(900_000_000)]
        public async Task<ActionResult> Update_ProdPlantAndGroup([FromBody()] ProductionPlantAndProductGroup obj)
        {
            using TransactionScope scope = new();
            try
            {
                var response = ProductionPlantAndGroup_Svr.UpdateProdPlantAndGroup(obj);
                scope.Complete();
                return response == null ? NotFound() : Ok(response);
            }
            catch (Exception ex)
            {
                return Ok(ex.Message);
            }
        }

        [Route("Delete_ProdPlantAndGroup")]
        [HttpPost]
        [RequestSizeLimit(900_000_000)]
        public async Task<ActionResult> Delete_ProdPlantAndGroup([FromBody()] ProductionPlantAndProductGroup obj)
        {
            using TransactionScope scope = new();
            try
            {
                var response = ProductionPlantAndGroup_Svr.DeleteProdPlantAndGroup(obj);
                scope.Complete();
                return response == null ? NotFound() : Ok(response);
            }
            catch (Exception ex)
            {
                return Ok(ex.Message);
            }
        }
        #endregion "Http Post" 
    }
}
