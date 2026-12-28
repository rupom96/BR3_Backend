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
using System.Globalization;
using System.Transactions;


namespace BR_Main_V3.Controllers
{
    [Route("API/[controller]")]
	[ApiController]
    [Authorize]
    public class MultiVouchAgtVouchController : ControllerBase
	{
		#region "Constructor" 

		private readonly DB_Context _context;
		public ILocation_Svr LocationSvr { get; private set; }
		public IVoucher_Svr VoucherSvr { get; private set; }
		public IAutoVoucher_Generater_Svr AutoVoucher { get; private set; }
   
        private readonly IWebHostEnvironment _env;
        private readonly IHttpContextAccessor _httpContextAccessor; // Saiful on 13-Mar-2025

        public MultiVouchAgtVouchController(DB_Context context, IWebHostEnvironment env , IHttpContextAccessor httpContextAccessor)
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

        [HttpGet("Get_AccHeadByCashBank")]
        public ActionResult<IEnumerable<Account>> Get_AccHeadByCashBank( int companyId)
        {
            using TransactionScope scope = new();
            CashAndBankIdentification obj1 = new();
            obj1.CompanyId = companyId;
            var obj = VoucherSvr.GetCashBankRows(obj1)!;
            AccountCustom_VM Entty = new()
            {
                CompanyId = companyId,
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

        [HttpGet("Get_PaymentModeOpts")]
        public ActionResult<IEnumerable<PaymentMode>> Get_PaymentModeOpts(int companyId, int locationId)
        {
            using TransactionScope scope = new();
            PaymentMode Entty = new()
            {
                CompanyId = companyId,
                LocationId = locationId
            };

            var response = VoucherSvr.Get_PaymentModeOpts(Entty)!.Select(s => new
            {
                s!.Name,
            }).AsEnumerable();
            scope.Complete();
            return response == null ? NotFound() : Ok(response);
        }

        [HttpGet("Get_SubPaymentModeOpts")]
        public ActionResult<IEnumerable<PaymentMode>> Get_SubPaymentModeOpts(int companyId, int locationId, string? parentPaymentModeName)
        {
            using TransactionScope scope = new();
            PaymentMode Entty = new()
            {
                CompanyId = companyId,
                LocationId = locationId,
                Name= parentPaymentModeName == "All Payment Mode" ? null : parentPaymentModeName
            };
            var response = VoucherSvr.Get_SubPaymentModeOpts(Entty)!.Select(s => new
            {
                s!.Name,
            }).AsEnumerable();
            scope.Complete();
            return response == null ? NotFound() : Ok(response);
        }

        [HttpGet("Get_AuthorizationNoOpts")]
        public ActionResult<IEnumerable<ChequeDetail>> Get_AuthorizationNoOpts()
        {
            using TransactionScope scope = new();
            var response = VoucherSvr.Get_AuthorizationNoOpts()!.Select(s => new
            {
                s!.AuthorizationNo,
            }).AsEnumerable();
            scope.Complete();
            return response == null ? NotFound() : Ok(response);
        }

        //////////////////////////////////////////////////////////////////////////This is the function to be modified//////////////////////
        [HttpGet("Get_PostedVouchersNoInterim")]
        public ActionResult<IEnumerable<VoucherPrevVouch_VM>> Get_PostedVouchersNoInterim(string dateTo, string dateFrom, int? locationId, string? paymentMode, string? subPaymentMode, string? authorizationNo, int companyId)
		{
            using TransactionScope scope = new();
            VoucherSearch_VM obj= new VoucherSearch_VM();
			obj.DateTo = Convert.ToDateTime(dateTo, CultureInfo.InvariantCulture);
			obj.DateFrom = Convert.ToDateTime(dateFrom, CultureInfo.InvariantCulture);
			obj.LocationId = locationId;
			obj.CompanyId = companyId;
			obj.CollectionModeName = paymentMode=="All Payment Mode"? null: paymentMode ;
            obj.SubCollectionModeName = subPaymentMode == "All Sub Payment Mode" ? null : subPaymentMode;
            obj.AuthorizationNo = authorizationNo == "All" ? null : authorizationNo;
            var response = VoucherSvr.Get_PostedVouchersNoInterim(obj).ToList();
            scope.Complete();
            return response == null ? NotFound() : Ok(response);
        }



        [HttpGet("Send_UserPreference")]
        public ActionResult<IEnumerable<Location>> Send_UserPreferenceHa(string userPreference)
        {
            using TransactionScope scope = new();
            var response = new Location();
            scope.Complete();
            return response == null ? NotFound() : Ok(response);
        }

        #endregion "Http Get" 


        #region "Http Post" 

        [Route("CreateMultiVav")]
		[HttpPost]
		[RequestSizeLimit(900_000_000)]
		public async Task<ActionResult> CreateMultiVav([FromBody()] MultiVouchAgtVouchers_VM sentdata)
		{
            using TransactionScope scope = new();
            try
			{
                string contentRootPath = _env.ContentRootPath;
                string webRootPath = _env.WebRootPath;
                var response = "Error";
                foreach (var perMultiVouch in sentdata!.MultiVouchAgtVouchers!)   //jodi voucher detail rows thake
                {
                    //-----------------------------------------[assigning values]-------------------------------------------//
                    Voucher_VM _Voucher_VM = new Voucher_VM();
                    _Voucher_VM.Voucher = new();
                    _Voucher_VM.UserInfos = new();

                    _Voucher_VM.UserInfos = sentdata.UserInfos;
                    //voucher model/table
                    _Voucher_VM.Voucher!.EarlierVoucherId= perMultiVouch.VoucherId;
                    _Voucher_VM.Voucher!.CompanyId = sentdata.UserInfos!.CompanyId;
                    _Voucher_VM.Voucher!.LocationId = (long)perMultiVouch.LocationId!;
                    _Voucher_VM.Voucher!.Description = perMultiVouch.Description;
                    _Voucher_VM.Voucher!.ReferenceNo = perMultiVouch.ReferenceNo;
                    _Voucher_VM.Voucher!.PreparedBy = sentdata.UserInfos!.SecurityUserId;

                    //sir er instruction e Y kora
                    _Voucher_VM.Voucher!.InterimClosed = 'Y';

                    _Voucher_VM.voucherDate = sentdata.AllVoucherDate;

                    
                    //voucherDetail model/table

                    VoucherDetail voucherDetailRow1 = new VoucherDetail();
                    VoucherDetail voucherDetailRow2 = new VoucherDetail();

                    voucherDetailRow1.AccountsId = (long)perMultiVouch.ExistingHeadId!;
                    voucherDetailRow1.Particulars = perMultiVouch.ExistingParticulars!;

                    voucherDetailRow2.AccountsId = (long)perMultiVouch.CounterHeadId!;
                    voucherDetailRow2.Particulars = perMultiVouch.CounterParticulars!;
                    voucherDetailRow2.ProjectId = perMultiVouch.ProjectId!;

                    if (perMultiVouch.Debit > 0) //puraan voucher er debit ta vouchAgtVouch e credit hoye jay single VouchAgtVouch Page e
                    {
                        voucherDetailRow1.Credit = (double)perMultiVouch.Amount!;
                        voucherDetailRow1.Debit = 0;
                        voucherDetailRow2.Credit = 0;
                        voucherDetailRow2.Debit = (double)perMultiVouch.Amount!;

                    }
                    else if(perMultiVouch.Credit > 0)
                    {
                        voucherDetailRow1.Debit = (double)perMultiVouch.Amount!;
                        voucherDetailRow1.Credit = 0;
                        voucherDetailRow2.Debit = 0;
                        voucherDetailRow2.Credit = (double)perMultiVouch.Amount!;
                    }

                    // DateOfEntry sequence: existing head 1st, counter head 2nd (+10ms) — ORDER BY DateOfEntry ASC e same order
                    var dateOfEntryBase = DateTime.Now;
                    voucherDetailRow1.DateOfEntry = dateOfEntryBase;
                    voucherDetailRow2.DateOfEntry = dateOfEntryBase.AddMilliseconds(10);
                    
                    _Voucher_VM.VoucherDetail = new List<VoucherDetail>();
                    _Voucher_VM.VoucherDetail!.Add(voucherDetailRow1);
                    _Voucher_VM.VoucherDetail!.Add(voucherDetailRow2);


                    //-----------------------------------------[voucher save]-------------------------------------------//

                    _Voucher_VM = await VoucherSvr.PostVoucherAsync<Voucher_VM>(_Voucher_VM);


                    //-----------------------------------------[voucher approve]-------------------------------------------//
                    SendVouchers_VM voucherToApproveObj = new SendVouchers_VM();
                    voucherToApproveObj.Voucher = new List<Voucher>();
                    voucherToApproveObj.UserInfos = new();

                    if (_Voucher_VM.Voucher!.VoucherId != Guid.Empty)
                    {
                        //SendVouchers_VM voucherToApproveObj = new SendVouchers_VM();
                        //voucherToApproveObj.Voucher = new List<Voucher>();
                        voucherToApproveObj.Voucher.Add(_Voucher_VM.Voucher);
                        //voucherToApproveObj.Voucher![0] = _Voucher_VM.Voucher!;
                        voucherToApproveObj.UserInfos = sentdata.UserInfos;

                        voucherToApproveObj = await VoucherSvr.VoucherApprovalAsync<SendVouchers_VM>(voucherToApproveObj!);
                    }

                    //-----------------------------------------[voucher posting]-------------------------------------------//
                    SendVouchers_VM vouchersForPosting = new SendVouchers_VM();
                    vouchersForPosting.Voucher= new List<Voucher>();
                    vouchersForPosting.UserInfos = new();

                    if (voucherToApproveObj.Voucher!.Count() > 0)
                    {
                        //vouchersForPosting.Voucher = new List<Voucher>();
                        vouchersForPosting.Voucher.Add(_Voucher_VM.Voucher);
                        //vouchersForPosting.Voucher![0] = _Voucher_VM.Voucher!;
                        vouchersForPosting.UserInfos = sentdata.UserInfos;
                        vouchersForPosting = await VoucherSvr.VoucherPostingAsync<SendVouchers_VM>(vouchersForPosting!);
                    }

                    if(voucherToApproveObj.Voucher!.Count() > 0)
                    {
                        response = "Success";
                    }
                    else
                    {
                        response = "Error";
                    }

                }
                scope.Complete();
                return response == null ? NotFound() : Ok(response);
			}
			catch (Exception ex)
			{
				return Ok(ex.Message);
			}
		}


        //[Route("Post_MultiVAV_VoucherHa")]
        //[HttpPost]
        //[RequestSizeLimit(900_000_000)]
        //public async Task<ActionResult> Post_MultiVAV_VoucherHa([FromBody()] MultiVouchAgtVouchers_VM sentdata)
        //{
        //    try
        //    {


        //        string contentRootPath = _env.ContentRootPath;
        //        string webRootPath = _env.WebRootPath;
        //        var response = "Error";
                

        //        return response == null ? NotFound() : Ok(response);
        //    }
        //    catch (Exception ex)
        //    {
        //        return Ok(ex.Message);
        //    }
        //}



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
                scope.Complete();
                return _Voucher_VM == null ? NotFound() : Ok(_Voucher_VM);
            }
            catch (Exception ex)
            {
                return Ok(ex.Message);
            }
        }

        [Route("Send_UserPreference")]
        [HttpPost]
        [RequestSizeLimit(900_000_000)]
        public async Task<ActionResult> Send_UserPreference([FromBody()] UserPreferenceString_VM UserPreferenceString)
        {
            try
            {
                return null;

            }
            catch (Exception ex)
            {

                return Ok(ex.Message);
            }

        }

        #endregion "Http Post" 
    }
}
