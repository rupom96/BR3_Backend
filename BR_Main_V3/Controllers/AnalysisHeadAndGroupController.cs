using DAL.DBContext;
using DAL.Models;
using DAL.VMModel;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore.Storage;
using Service.Common_Service.IServices;
using Service.Common_Service.Services;
using Service.IServices;
using Service.Services;
using System.ComponentModel.Design;
using System.Data.SqlClient;
using System.Transactions;


namespace BR_Main_V3.Controllers
{
	[Route("API/[controller]")]
	[ApiController]
    [Authorize]
    public class AnalysisHeadAndGroupController : ControllerBase
	{
		private readonly DB_Context _context;
		public IAnalysisHeadAndGroup_Svr AnalysisHeadAndGroupSvr { get; private set; }
		private readonly IWebHostEnvironment _env;

        #region "Constructor"
        public AnalysisHeadAndGroupController(DB_Context context, IWebHostEnvironment env)
		{
			_context = context;
			_env = env;
            AnalysisHeadAndGroupSvr = new AnalysisHeadAndGroup_Svr(_context);
        }
        #endregion "Constructor" 


        #region "Http Get" 
  

        [HttpGet("Get_AllAnalysisGroup")]
        public ActionResult? Get_AllAnalysisGroup(int companyId, int locationId)
        {
            using TransactionScope scope = new();
            try
            {
                AccountsAnalysisGroup Entity = new();

                Entity!.CompanyId = companyId;
                Entity!.LocationId = locationId;

                var response = AnalysisHeadAndGroupSvr.GetAllAnalysisGroups(Entity).Select(s => new
                {
                    Id=s!.AnalysisGroupId,
                    s.Name
                }).ToList();
                scope.Complete();
                return response == null ? NotFound() : Ok(response);
            }
            catch (Exception ex)
            {
                throw ex;
            }

        }


        [HttpGet("GetAllAnalysisGroup2")]
        public ActionResult? GetAllAnalysisGroup2(int companyId, int locationId)
        {
            using TransactionScope scope = new();
            try
            {
                AccountsAnalysisGroup Entity = new();

                Entity!.CompanyId = companyId;
                Entity!.LocationId = locationId;

                var response = AnalysisHeadAndGroupSvr.GetAllAnalysisGroups(Entity).Select(s => new
                {
                    Id = s!.AnalysisGroupId,
                    s.Name
                }).ToList();
                scope.Complete();
                return response == null ? NotFound() : Ok(response);
            }
            catch (Exception ex)
            {
                throw ex;
            }

        }



        [HttpGet("Get_AnalysisHeadByGroupId")]
        public ActionResult? Get_AnalysisHeadByGroupId(int companyId, int locationId, int analysisGroupId)
        {
            using TransactionScope scope = new();
            try
            {
                AccountsAnalysisHead Entity = new();

                Entity!.CompanyId = companyId;
                Entity!.LocationId = locationId;
                Entity!.AnalysisGroupId = analysisGroupId;

                var response = AnalysisHeadAndGroupSvr.GetAnalysisHeadByGroupId(Entity);
                scope.Complete();
                return response == null ? NotFound() : Ok(response);
            }
            catch (Exception ex)
            {
                throw ex;
            }

        }


        [HttpGet("CheckIfHeadExistsByGroup")]
        public ActionResult? CheckIfHeadExistsByGroup(int analysisGroupId)
        {
            using TransactionScope scope = new();
            try
            {
                HeadIdExistsInVoucherDet_VM obj = new()
                {
                    AnalysisGroupId = analysisGroupId,
                };

                var response = AnalysisHeadAndGroupSvr.CheckIfHeadExistsByGroup(obj);
                scope.Complete();
                return response == null ? NotFound() : Ok(response);
                //return null!;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        //    [HttpGet("GetAutoCompOptions")]
        //    public ActionResult? GetAutoCompOptions(string queryTable, string queryField, long queryFieldVal)
        //    {
        //        try
        //        {
        //RequiredInputInfos_VM obj = new()
        //{
        //	QueryTable = queryTable,
        //	QueryField = queryField,
        //	QueryFieldVal = queryFieldVal
        //};


        //            var allInputSet = VoucherSvr.GetAllAutoCompOpts(obj);

        //            return allInputSet == null ? NotFound() : Ok(allInputSet);
        //            //return null!;
        //        }
        //        catch (Exception ex)
        //        {
        //            throw ex;
        //        }

        //    }

        //[Route("GetAutoCompOptions")]
        //[HttpPost]
        //[RequestSizeLimit(900_000_000)]
        //public async Task<ActionResult> GetAutoCompOptions([FromBody()] IList<RequiredInputInfos_VM> jsonObj)
        //{
        //    try
        //    {

        //        var inputNameAndOpt = VoucherSvr.GetAllAutoCompOpts(jsonObj);
        //        return inputNameAndOpt == null ? NotFound() : Ok(inputNameAndOpt);

        //    }
        //    catch (Exception ex)
        //    {

        //        return Ok(ex.Message);
        //    }


        //}

        #endregion "Http Get" 


        #region "Http Post" 

        [Route("Post_NewAnalysisGroup")]
        [HttpPost]
        [RequestSizeLimit(900_000_000)]
        public async Task<ActionResult> Post_NewAnalysisGroup([FromBody()] AccountsAnalysisGroup obj)
        {
            using TransactionScope scope = new();
            try
            {
                obj.DateOfEntry = DateTime.Now;

                var response = AnalysisHeadAndGroupSvr.AddNewAnalysisGroup(obj!);
                scope.Complete();
                return response == null ? NotFound() : Ok(response);
            }
            catch (Exception ex)
            {

                return Ok(ex.Message);
            }


        }

        [Route("Post_NewAnalysisHead")]
        [HttpPost]
        [RequestSizeLimit(900_000_000)]
        public async Task<ActionResult> Post_NewAnalysisHead([FromBody()] AccountsAnalysisHead obj)
        {
            using TransactionScope scope = new();
            try
            {
                obj.DateOfEntry = DateTime.Now;

                var response = AnalysisHeadAndGroupSvr.AddNewAnalysisHead(obj!);
                scope.Complete();
                return response == null ? NotFound() : Ok(response);
            }
            catch (Exception ex)
            {

                return Ok(ex.Message);
            }


        }

        [Route("Delete_AnalysisGroup")]
        [HttpPost]
        [RequestSizeLimit(900_000_000)]
        public async Task<ActionResult> Delete_AnalysisGroup([FromBody()] AccountsAnalysisGroup obj)
        {
            using TransactionScope scope = new();
            try
            {
                var response = AnalysisHeadAndGroupSvr.DeleteAnalysisGroup(obj!);
                scope.Complete();
                return response == null ? NotFound() : Ok(response);
            }
            catch (Exception ex)
            {
                return Ok(ex.Message);
            }
        }

        [Route("Delete_AnalysisHead")]
        [HttpPost]
        [RequestSizeLimit(900_000_000)]
        public async Task<ActionResult> Delete_AnalysisHead([FromBody()] AccountsAnalysisHead obj)
        {
            using TransactionScope scope = new();
            try
            {
                var response = AnalysisHeadAndGroupSvr.DeleteAnalysisHead(obj!);
                scope.Complete();
                return response == null ? NotFound() : Ok(response);
            }
            catch (Exception ex)
            {

                return Ok(ex.Message);
            }
        }

        [Route("Update_AnalysisHead")]
        [HttpPost]
        [RequestSizeLimit(900_000_000)]
        public async Task<ActionResult> Update_AnalysisHead([FromBody()] AccountsAnalysisHead obj)
        {
            using TransactionScope scope = new();
            try
            {
                var response = AnalysisHeadAndGroupSvr.UpdateAnalysisHead(obj!);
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
