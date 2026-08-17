using DAL.DBContext;
using DAL.Models;
using DAL.VMModel;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NPOI.POIFS.FileSystem;
using Service.Common_Service.IServices;
using Service.Common_Service.Services;
using Service.IServices;
using Service.Services;
using System.ComponentModel.Design;
using System.Globalization;
using System.Transactions;
using static Service.Common_Service.Enum_TypeData;
using static System.Runtime.InteropServices.JavaScript.JSType;


namespace BR_Main_V3.Controllers
{
	[Route("API/[controller]")]
	[ApiController]
    [Authorize]
    public class VouchAgtVouchController : ControllerBase
	{
		#region "Constructor" 

		private readonly DB_Context _context;
		public ILocation_Svr LocationSvr { get; private set; }
		public IVoucher_Svr VoucherSvr { get; private set; }
		public IAutoVoucher_Generater_Svr AutoVoucher { get; private set; }


		private readonly IWebHostEnvironment _env;
		private readonly IHttpContextAccessor _httpContextAccessor; // Saiful on 13-Mar-2025

        public VouchAgtVouchController(DB_Context context, IWebHostEnvironment env, IHttpContextAccessor httpContextAccessor)
		{
			_context = context;
			_env = env;
			_httpContextAccessor = httpContextAccessor; // Saiful on 13-Mar-2025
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

        [HttpGet("Get_PrevVouchNo")]
        public ActionResult<IEnumerable<VoucherPrevVouch_VM>> Get_PrevVouchNo(string dateTo, string dateFrom, int locationId, int companyId)
		{
            using TransactionScope scope = new();
            //CashAndBankIdentification obj = new();
            VoucherEdit_VM obj= new VoucherEdit_VM();
			obj.DateTo = Convert.ToDateTime(dateTo, CultureInfo.InvariantCulture);
			obj.DateFrom = Convert.ToDateTime(dateFrom, CultureInfo.InvariantCulture);
			obj.LocationId = locationId;
			obj.CompanyId = companyId;
            var response = VoucherSvr.GetPrevVouchNo(obj).ToList();
			scope.Complete();
            return response == null ? NotFound() : Ok(response);
        }

        [HttpGet("Get_AccHeadByCashBank")]
		public ActionResult<IEnumerable<Account>> Get_AllAccHeadByCashBankAsync(int locationId, int companyId)
		{
            using TransactionScope scope = new();
            CashAndBankIdentification obj1 = new();
			obj1.CompanyId= companyId;
            var obj = VoucherSvr.GetCashBankRows(obj1)!;
            AccountCustom_VM Entty = new()
            {
                CompanyId = companyId,
                LocationId = locationId,
                //SubsidiaryAccountId = (long)obj.SubsidiaryAccountId,
                //ControlAccountId = (long)obj.ControlAccountId,

            };
			if (obj != null)
			{
                foreach (var item in obj)
                {
                    if (item!.IdentificationType == "Bank")
                    {
                        Entty.ControlAccountIdBank = (long)item!.ControlAccountId!;
                        Entty.SubsidiaryAccountIdBank = (long)item.SubsidiaryAccountId!;
                    }
                    if (item!.IdentificationType == "Cash")
                    {
                        Entty.ControlAccountIdCash = (long)item!.ControlAccountId!;
                        Entty.SubsidiaryAccountIdCash = (long)item.SubsidiaryAccountId!;
                    }
                }
            }
            var response = VoucherSvr.GetAccHeadCashBankBoth(Entty).AsEnumerable();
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

        [HttpGet("Get_PrevVoucherNoById")]
        public ActionResult? Get_PrevVoucherNoById(string voucherId)
        {
            using TransactionScope scope = new();
            Voucher obj = new();
			obj.VoucherId = new Guid(voucherId);
            var response = VoucherSvr.GetPrevVoucherNoById(obj);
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

        [HttpGet("Get_PrevVoucherAllInfo")]
        public ActionResult? Get_PrevVoucherAllInfo(string voucherNo, string voucherId)
        {
            using TransactionScope scope = new();
            try
            {
                VoucherAllTable_VM Entity = new();
                Entity!.Voucher = new();
                Entity!.Voucher!.VoucherId = new Guid(voucherId);
                Entity.Voucher!.VoucherNo = voucherNo;
                var response = VoucherSvr.PrevVouchfAllInfo4VouchAgVouch(Entity);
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

        [Route("Post_VAV_Voucher")]
		[HttpPost]
		[RequestSizeLimit(900_000_000)]
		public async Task<ActionResult> Post_CtV_VoucherAsync([FromBody()] Voucher_VM _Voucher_VM)
		{
            using TransactionScope scope = new();
            try
			{
				string contentRootPath = _env.ContentRootPath;
				string webRootPath = _env.WebRootPath;
				_Voucher_VM.Attachment!.AttachmentURL = _env.ContentRootPath;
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

        [Route("Update_VAV_Voucher")]
        [HttpPost]
        [RequestSizeLimit(900_000_000)]
        public async Task<ActionResult> Update_CtV_VoucherAsync([FromBody()] Voucher_VM _Voucher_VM)
        {
            using TransactionScope scope = new();
            try
            {
				_Voucher_VM.Attachment ??= new(); //if(_Voucher_VM.Attachment ==null) then new()
                _Voucher_VM.Attachment!.AttachmentURL = _env.ContentRootPath;
				_Voucher_VM = await VoucherSvr.UpdateVoucherAsync<Voucher_VM>(_Voucher_VM);
                //var response = _Voucher_VM.VoucherNo!.VoucherNo1!;
                //return response == null ? NotFound() : Ok(response);
				scope.Complete();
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
