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
    public class NameAgtAccSetupController : ControllerBase
	{
		#region "Constructor" 

		private readonly DB_Context _context;
		public INameAgtAccSetup_Svr NameAgtAccSetupSvr { get; private set; }

		private readonly IWebHostEnvironment _env;


		public NameAgtAccSetupController(DB_Context context, IWebHostEnvironment env)
		{
			_context = context;
			_env = env;

            NameAgtAccSetupSvr = new NameAgtAccSetup_Svr(_context);
			
		}


        #endregion "Constructor" 
        #region "Http Get" 


        [HttpGet("Get_AllBuyerGroup")]
        public ActionResult? Get_AllBuyerGroup(int companyId)
        {
            using TransactionScope scope = new();
            try
            {
                BuyerGroup obj = new()
                {
                    CompanyId = companyId
                };
                var response = NameAgtAccSetupSvr.GetAllBuyerGroup(obj).Select(s => new
                {
                    Name= s!.Name,
                    Id= s.BuyerGroupId
                }).ToList();
                scope.Complete();
                return response == null ? NotFound() : Ok(response);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        [HttpGet("Get_AllSupplierGroup")]
        public ActionResult? Get_AllSupplierGroup(int companyId)
        {
            using TransactionScope scope = new();
            try
            {
                SupplierGroup obj = new()
                {
                    CompanyId = companyId
                };

                var response = NameAgtAccSetupSvr.GetAllSupplierGroup(obj).Select(s => new
                {
                    Name = s!.Name,
                    Id= s.SupplierGroupId
                }).ToList();
                scope.Complete();
                return response == null ? NotFound() : Ok(response);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        [HttpGet("Get_AllDepartment")]
        public ActionResult? Get_AllDepartment(int companyId)
        {
            using TransactionScope scope = new();
            try
            {
                Department obj = new()
                {
                    CompanyId = companyId
                };

                var response = NameAgtAccSetupSvr.GetAllDepartment(obj).Select(s => new
                {
                    Name = s!.Name,
                    Id= s.DepartmentId
                }).ToList();
                scope.Complete();
                return response == null ? NotFound() : Ok(response);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        [HttpGet("Get_ParentLocation")]
        public ActionResult<IEnumerable<Location>> Get_ParentLocation(int companyId)
        {
            using TransactionScope scope = new();
            Location Entty = new()
            {
                CompanyId = companyId
            };

            var response = NameAgtAccSetupSvr.GetLocation(Entty).Select(s => new
            {
                Id= s!.LocationId,
                Name= s.Name
            }).AsEnumerable();
            scope.Complete();
            return response == null ? NotFound() : Ok(response);
        }


        [HttpGet("Get_AllAnalysisGroup")]
        public ActionResult? Get_AllAnalysisGroup(int companyId, int locationId)
        {
            using TransactionScope scope = new();
            try
            {
                AccountsAnalysisGroup obj = new()
                {
                    CompanyId = companyId,
                    LocationId= locationId
                };
                var response = NameAgtAccSetupSvr.GetAllAnalysisGroup(obj).Select(s => new
                {
                    Name = s!.Name,
                    Id = s.AnalysisGroupId
                }).ToList();
                scope.Complete();
                return response == null ? NotFound() : Ok(response);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }


        [HttpGet("Get_AccountHead")]
        public ActionResult<IEnumerable<Account>> Get_AccountHeadAsync(int locationId, int companyId)
        {
            using TransactionScope scope = new();
            Account Entty = new()
            {
                CompanyId = companyId,
                LocationId = locationId
            };
            var response = NameAgtAccSetupSvr.GetAccountHead(Entty).Select(s => new
                {
                    AccountsName = s!.Name,
                    s.AccountsId
                }).AsEnumerable();
            scope.Complete();
            return response == null ? NotFound() : Ok(response);
        }

        [HttpGet("Get_AccNamePermitsByAccId")]
        public ActionResult? Get_AccNamePermitsByAccId(int companyId, int locationId, int accountsId)
        {
            using TransactionScope scope = new();
            try
            {
                NameAgtAccSetupSend_VM obj = new()
                {
                    CompanyId = companyId,
                    LocationId = locationId,
                    AccountsId=accountsId
                };
                var response = NameAgtAccSetupSvr.GetAccNamePermitsByAccId(obj);
                scope.Complete();
                return response == null ? NotFound() : Ok(response);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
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

        [Route("Post_NameAgtAccPermits")]
        [HttpPost]
        [RequestSizeLimit(900_000_000)]
        public async Task<ActionResult> Post_NameAgtAccPermits([FromBody()] NameAgtAccPermitPost_VM postedObj)
        {
            using TransactionScope scope = new();
            try
            {
                var response = NameAgtAccSetupSvr.HandlePermissions(postedObj);
                scope.Complete();
                return response == null ? NotFound() : Ok(response);
            }
            catch (Exception ex)
            {
                return Ok(ex.Message);
            }
        }

        //    [Route("Update_JV_Voucher")]
        //    [HttpPost]
        //    [RequestSizeLimit(900_000_000)]
        //    public async Task<ActionResult> Update_JV_VoucherAsync([FromBody()] Voucher_VM _Voucher_VM)
        //    {

        //        try
        //        {
        ////string contentRootPath = _env.ContentRootPath;
        ////string webRootPath = _env.WebRootPath;

        //_Voucher_VM.Attachment ??= new(); //if(_Voucher_VM.Attachment ==null) then new()

        //            _Voucher_VM.Attachment!.AttachmentURL = _env.ContentRootPath;

        //_Voucher_VM = await VoucherSvr.UpdateVoucherAsync<Voucher_VM>(_Voucher_VM);

        //            //var response = _Voucher_VM.VoucherNo!.VoucherNo1!;
        //            //return response == null ? NotFound() : Ok(response);
        //            return _Voucher_VM == null ? NotFound() : Ok(_Voucher_VM);

        //        }
        //        catch (Exception ex)
        //        {

        //            return Ok(ex.Message);
        //        }

        //    }

        #endregion "Http Post" 
    }
}
