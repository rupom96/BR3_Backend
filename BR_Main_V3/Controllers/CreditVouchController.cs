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
    public class CreditVouchController : ControllerBase
	{
		#region "Constructor" 

		private readonly DB_Context _context;
		public ILocation_Svr LocationSvr { get; private set; }
		public IVoucher_Svr VoucherSvr { get; private set; }
		public IAutoVoucher_Generater_Svr AutoVoucher { get; private set; }


		private readonly IWebHostEnvironment _env;
        private readonly IHttpContextAccessor _httpContextAccessor;  // Saiful on 13-Mar-2025

        public CreditVouchController(DB_Context context, IWebHostEnvironment env,IHttpContextAccessor httpContextAccessor)
		{
			_context = context;
			_env = env;
            _httpContextAccessor = httpContextAccessor;  // Saiful on 13-Mar-2025
            VoucherSvr = new Voucher_Svr(_context, _httpContextAccessor);

			LocationSvr = new Location_Svr(_context);
			

			AutoVoucher = new AutoVoucher_Generater_Svr(_context);
			
		}


		#endregion "Constructor" 
		#region "Http Get" 

		[HttpGet("Get_Location")]
		public ActionResult<IEnumerable<Location>> Get_Location(int companyId)
		{
            using TransactionScope scope = new();
            HttpContext.Session.SetString("key", "value"); // Set Session  
			var x = HttpContext.Session.GetString("key"); // Get Value of Session
			Location Entty = new()
			{
				CompanyId = companyId
			};
			var response = LocationSvr.Location_(Entty).AsEnumerable();
            scope.Complete();
			return response == null ? NotFound() : Ok(response);
		}


        [HttpGet("Get_AccountHeadDeb")]
        public ActionResult<IEnumerable<Account>> Get_AccountHeadDebAsync(int locationId, int companyId, string identificationType)
        {
            using TransactionScope scope = new();
            CashAndBankIdentification obj = new()
            {
                IdentificationType = identificationType,
                CompanyId= companyId,
            };
            obj = VoucherSvr.GetCashBankIdentification(obj)!;


            Account Entty = new()
            {
                CompanyId = companyId,
                LocationId = locationId,
                SubsidiaryAccountId = (long)obj.SubsidiaryAccountId,
                ControlAccountId = (long)obj.ControlAccountId,

            };
            var response = VoucherSvr.GetHeadByIdentificationType(Entty).AsEnumerable();
            scope.Complete();
            return response == null ? NotFound() : Ok(response);

        }
        [HttpGet("Get_AccountHeadAll")]
        public ActionResult<IEnumerable<Account>> Get_AccountHeadAllAsync(int locationId, int companyId)
        {
            using TransactionScope scope = new();
            Account Entty = new()
            {
                CompanyId = companyId,
                LocationId = locationId
            };
            var response = VoucherSvr.GetAccountHead(Entty).AsEnumerable();
            scope.Complete();
            return response == null ? NotFound() : Ok(response);
        }

        [HttpGet("Get_AllBuyerEmpSupLoc")]
		public ActionResult<IEnumerable<AllBuyerEmpSupLoc_VM>> Get_AllBuyerEmpSupLocAsync(int companyId)
		{
            using TransactionScope scope = new();
            AllBuyerEmpSupLoc_VM Entty = new()
			{
				CompanyId = companyId
			};

			var response = VoucherSvr.GetAllBuyerEmpSupLoc(Entty).AsEnumerable();
            scope.Complete();
			return response == null ? NotFound() : Ok(response);

		}

		[HttpGet("Get_ControlAccount")]
		public ActionResult<IEnumerable<ControlAccount>> Get_ControlAccountAsync(string controlAccId)
		{
            using TransactionScope scope = new();
            ControlAccount Entty = new()
			{
				ControlAccountId = (long)Convert.ToDouble(controlAccId)
			};
			var ControlAccount = VoucherSvr.GetControlAccount<ControlAccount>(Entty).Select(s => new
			{
				s!.ControlAccountId,
				s.Name
			}).ToList();
            scope.Complete();
			return Ok(ControlAccount);
		}

		[HttpGet("Get_Project")]
		public ActionResult<IEnumerable<Project>> Get_ProjectAsync(int companyId)
		{
            using TransactionScope scope = new();
            Project Entty = new()
			{
				CompanyId = companyId
			};
			var response = VoucherSvr.GetProject(Entty).AsEnumerable();
            scope.Complete();
			return response == null ? NotFound() : Ok(response);
		}

		[HttpGet("Get_VoucherNo")]
		public async Task<ActionResult?> Get_VoucherNoAsync()
		{
            using TransactionScope scope = new();
            VoucherNo VoucherNo_ = new();
			var response = await AutoVoucher.GetVoucerNoAsync("Voucher", 1, 1, 1, "DATABIZ");
            scope.Complete();
			return response == null ? NotFound() : Ok(response);
		}


        [HttpGet("Get_VoucherAllInfo")]
        public ActionResult? Get_VoucherAllInfo(string voucherNo, string voucherId)
        {
            using TransactionScope scope = new();
            try {
                VoucherAllTable_VM Entity = new();

                Entity!.Voucher = new();
                Entity!.Voucher!.VoucherId = new Guid(voucherId);
                Entity.Voucher!.VoucherNo = voucherNo;
                var response = VoucherSvr.GetVoucherAllInfo(Entity);
                scope.Complete();
                return response == null ? NotFound() : Ok(response);
            }
			catch(Exception ex)
			{
				throw ex;
			}
        }

        [HttpGet("Get_VoucherAllInfoFeatOn")]
        public ActionResult? Get_VoucherAllInfoFeatOn(string voucherNo, string voucherId)
        {
            using TransactionScope scope = new();
            try
            {
                VoucherAllTable_VM Entity = new();
                Entity!.Voucher = new();
                Entity!.Voucher!.VoucherId = new Guid(voucherId);
                Entity.Voucher!.VoucherNo = voucherNo;
                var response = VoucherSvr.GetVoucherAllInfoFeatOn(Entity);
                scope.Complete();
                return response == null ? NotFound() : Ok(response);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        [HttpGet("GetRequiredInputInfos")]
        public ActionResult? GetRequiredInputInfos(int accountId, int companyId, int locationId)
        {
            using TransactionScope scope = new();
            try
            {
                Account obj = new();
                obj.AccountsId = accountId;
                obj.CompanyId = companyId;
                obj.LocationId = locationId;
                var allInputSet = VoucherSvr.GetAllInputSetByAccId(obj);
                scope.Complete();
                return allInputSet == null ? NotFound() : Ok(allInputSet);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }


        [Route("GetAutoCompOptions")]
        [HttpPost]
        [RequestSizeLimit(900_000_000)]
        public async Task<ActionResult> GetAutoCompOptions([FromBody()] IList<RequiredInputInfos_VM> jsonObj)
        {
            using TransactionScope scope = new();
            try
            {
                var inputNameAndOpt = VoucherSvr.GetAllAutoCompOpts(jsonObj);
                scope.Complete();
                return inputNameAndOpt == null ? NotFound() : Ok(inputNameAndOpt);
            }
            catch (Exception ex)
            {
                return Ok(ex.Message);
            }
        }

        #endregion "Http Get" 


        #region "Http Post" 

        [Route("Post_CV_Voucher")]
        [HttpPost]
        [RequestSizeLimit(900_000_000)]
        public async Task<ActionResult> Post_CV_VoucherAsync([FromBody()] Voucher_VM _Voucher_VM)
        {
            using TransactionScope scope = new();
            try
            {
                string contentRootPath = _env.ContentRootPath;
                string webRootPath = _env.WebRootPath;
                _Voucher_VM.Attachment!.AttachmentURL = _env.ContentRootPath;
                _Voucher_VM.VoucherType = "CV";
                _Voucher_VM = await VoucherSvr.PostVoucherAsync<Voucher_VM>(_Voucher_VM);
                var response = _Voucher_VM.Voucher!;
                scope.Complete();
                return response == null ? NotFound() : Ok(response);
            }
            catch (Exception ex)
            {
                return Ok(ex.Message);
            }
        }

        [Route("Update_CV_Voucher")]
        [HttpPost]
        [RequestSizeLimit(900_000_000)]
        public async Task<ActionResult> Update_CV_VoucherAsync([FromBody()] Voucher_VM _Voucher_VM)
        {
            using TransactionScope scope = new();
            try
            {
                _Voucher_VM.Attachment ??= new(); //if(_Voucher_VM.Attachment ==null) then new()
                _Voucher_VM.Attachment!.AttachmentURL = _env.ContentRootPath;
                _Voucher_VM = await VoucherSvr.UpdateVoucherAsync<Voucher_VM>(_Voucher_VM);
                scope.Dispose();
                return _Voucher_VM == null ? NotFound() : Ok(_Voucher_VM);
            }
            catch (Exception ex)
            {
                return Ok(ex.Message);
            }
        }

        #endregion "Http Post" 
    }
}
