using Azure;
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
using System.Globalization;
using System.Transactions;


namespace BR_Main_V3.Controllers
{
    [Route("API/[controller]")]
    [ApiController]
    [Authorize]
    public class VoucherPostingController : ControllerBase
    {
        #region "Constructor" 

        private readonly DB_Context _context;
        public ILocation_Svr LocationSvr { get; private set; }
        public IVoucher_Svr VoucherSvr { get; private set; }

        private readonly IWebHostEnvironment _env;
        private readonly IHttpContextAccessor _httpContextAccessor; // Saiful on 13-Mar-2025

        public VoucherPostingController(DB_Context context, IWebHostEnvironment env, IHttpContextAccessor httpContextAccessor)
        {
            _context = context;
            _env = env;
            _httpContextAccessor = httpContextAccessor;
            VoucherSvr = new Voucher_Svr(_context, _httpContextAccessor);
            LocationSvr = new Location_Svr(_context);


        }


        #endregion "Constructor" 
        #region "Http Get" 

        [HttpGet("Get_Location")]
        public ActionResult<IEnumerable<Location>> Get_Location(int companyId)
        {
            using TransactionScope scope = new();
            Location Entty = new()
            {
                CompanyId = companyId
            };
            var response = LocationSvr.Location_(Entty).AsEnumerable();
            scope.Complete();
            return response == null ? NotFound() : Ok(response);
        }


        [HttpGet("Get_VouchersForPosting")]
        public ActionResult? Get_VouchersForPosting(string dateTo, string dateFrom, string voucherType, int locationId, int companyId)
        {
            using TransactionScope scope = new();
            try
            {
                VoucherEdit_VM Entty = new()
                {
                    DateTo = Convert.ToDateTime(dateTo, CultureInfo.InvariantCulture),
                    DateFrom = Convert.ToDateTime(dateFrom, CultureInfo.InvariantCulture),
                    //VoucherType = voucherType,
                    //LocationId = locationId,
                    CompanyId = companyId
                };

                if (voucherType == "nothing")
                {
                    Entty.VoucherType = null;
                }
                else
                {
                    Entty.VoucherType = voucherType;
                }

                if (locationId==0)
                {
                    Entty.LocationId = null;
                }
                else
                {
                    Entty.LocationId = locationId;
                }
                var response = VoucherSvr.Get_VouchersForPosting(Entty!);
                scope.Complete();
                return response == null ? NotFound() : Ok(response);
            }
            catch (Exception ex)
            {
                throw ex;
            }

        }
        [HttpGet("Get_VoucherForPostingByVoucherNo")]
        public ActionResult? Get_VoucherForPostingByVoucherNo(string voucherNo, int companyId)
        {
            using TransactionScope scope = new();
            try
            {
                VoucherEdit_VM Entty = new()
                {
                    VoucherNo= voucherNo,
                    CompanyId = companyId
                };
                var response = VoucherSvr.Get_VoucherForPostingByVoucherNo(Entty!);
                scope.Complete();
                return response == null ? NotFound() : Ok(response);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }


        [HttpGet("Get_VoucherTypes")]
        public ActionResult? Get_VoucherTypes()
        {
            using TransactionScope scope = new();
            try
            {
                var response = VoucherSvr.Get_VoucherTypes()!.Select(s => new
                {
                  Name= s!.VoucherType,
                  Value= s!.VoucherType,

                }).ToList();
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

        [Route("Post_Voucher")]
        [HttpPost]
        [RequestSizeLimit(900_000_000)]
        public async Task<ActionResult> Post_Voucher([FromBody()] SendVouchers_VM voucherFullData)
        {
            using TransactionScope scope = new();
            try
            {
                var postingVouchers = await VoucherSvr.VoucherPostingAsync<SendVouchers_VM>(voucherFullData!);
                scope.Complete();
                return postingVouchers == null ? NotFound() : Ok(postingVouchers);
            }
            catch (Exception ex)
            {
                return Ok(ex.Message);
            }
        }

        [Route("Post_VoucherLCBr24")]
        [HttpPost]
        [RequestSizeLimit(900_000_000)]
        public async Task<ActionResult> Post_VoucherLCBr24([FromBody()] SendVouchers_VM voucherFullData)
        {
            using TransactionScope scope = new();
            try
            {
                var postingVouchers = await VoucherSvr.VoucherPostingAsync<SendVouchers_VM>(voucherFullData!);
                scope.Complete();
                return postingVouchers == null ? NotFound() : Ok(postingVouchers);
            }
            catch (Exception ex)
            {
                return Ok(ex.Message);
            }
        }

        #endregion "Http Post" 
    }
}
