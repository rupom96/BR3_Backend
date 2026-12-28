
using DAL.DBContext;
using DAL.Models;
using DAL.VMModel;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Service.Common_Service;
using Service.Common_Service.IServices;
using Service.Common_Service.Services;
using Service.IServices;
using Service.Services;
using System.Globalization;
using System.Transactions;
using IHostingEnvironment = Microsoft.AspNetCore.Hosting.IHostingEnvironment;

namespace BR_Main_V3.Controllers
{
    [Route("API/[controller]")]
    [ApiController]
    [Authorize]
    public class VoucherEditController : ControllerBase
    {
        #region "Constructor" 

        private readonly DB_Context _context;
        public IVoucherEdit_Svr _VocuherEditSvr { get; private set; }
        public INameAgtAccSetup_Svr NameAgtAccSetupSvr { get; private set; }


        [Obsolete]
        public VoucherEditController(DB_Context context)
        {
            _context = context;
            _VocuherEditSvr = new VoucherEdit_Svr(_context);
            NameAgtAccSetupSvr = new NameAgtAccSetup_Svr(_context);
        }

        //private SecurityUserData_VM? SecurityUserData_Obj { get; set; }



        #endregion "Constructor" 
        #region "Http Get" 

        [HttpGet("Get_VoucherNo")]
        public IList<VoucherVMM> Get_VoucherNo(string dateTo, string dateFrom, string vocuherType, int companyId, long? accountsId = null)
        {
            using TransactionScope scope = new();
            try
            {
                VoucherEdit_VM Entty = new()
                {
                    DateTo = Convert.ToDateTime(dateTo, CultureInfo.InvariantCulture),
                    DateFrom = Convert.ToDateTime(dateFrom, CultureInfo.InvariantCulture),
                    VoucherType = vocuherType,
                    //LocationId = locationId,
                    CompanyId = companyId,
                    // 0 / missing / null --> no accounts head filter
                    AccountsId = (accountsId.HasValue && accountsId.Value > 0) ? accountsId : null
                };
                var response = _VocuherEditSvr?.GetVoucherNo(Entty);
                scope.Complete();
                return (IList<VoucherVMM>)response!;
            }
            catch (Exception e)
            {
                throw e;
            }
        }

        [HttpGet("Get_VoucherNoColumnWiseEdit")]
        public IList<VoucherVMM> Get_VoucherNoColumnWiseEdit(string dateTo, string dateFrom, string vocuherType, string accountsIds, int locationId, int companyId)
        {
            using TransactionScope scope = new();
            try
            {
                VoucherEdit_VM Entty = new()
                {
                    DateTo = Convert.ToDateTime(dateTo, CultureInfo.InvariantCulture),
                    DateFrom = Convert.ToDateTime(dateFrom, CultureInfo.InvariantCulture),
                    VoucherType = vocuherType,
                    LocationId = locationId,
                    CompanyId = companyId,
                    AccountsIds = accountsIds
                };
                var response = _VocuherEditSvr?.GetVoucherNoColumnWiseEdit(Entty);
                scope.Complete();
                return (IList<VoucherVMM>)response!;
            }
            catch (Exception e)
            {
                throw e;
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
                s.AccountsId,
                s.BalanceType
            }).AsEnumerable();
            scope.Complete();
            return response == null ? NotFound() : Ok(response);
        }

        //public IList<Account?> Get_AccountHeadsOfSomeVouchersAsync(VoucherVMMToFetchHeads? Entty)
        [HttpGet("Get_AccountHeadsOfSomeVouchers")]
        public ActionResult<IEnumerable<Account>> Get_AccountHeadsOfSomeVouchersAsync(string voucherIds, int companyId)
        {
            using TransactionScope scope = new();
            VoucherVMMToFetchHeads Entty = new()
            {
                CompanyId = companyId,
                VoucherIds = voucherIds,
            };


            var response = _VocuherEditSvr.Get_AccountHeadsOfSomeVouchersAsync(Entty).Select(s => new
            {
                AccountsName = s!.Name,
                s.AccountsId,
                s.BalanceType
            }).ToList();
            scope.Complete();
            return response == null ? NotFound() : Ok(response);
        }

        [HttpGet("Get_DetailRowsByVoucherIds")]
        public ActionResult<IEnumerable<V_VoucherDetailRows_VM>> Get_DetailRowsByVoucherIds(string voucherIds, int companyId)
        {
            using TransactionScope scope = new();
            VoucherVMMToFetchHeads Entty = new()
            {
                CompanyId = companyId,
                VoucherIds = voucherIds,
            };

            var response = _VocuherEditSvr.Get_DetailRowsByVoucherIds(Entty);
            scope.Complete();
            return response == null ? NotFound() : Ok(response);
        }


        [HttpGet("Get_DetailRowsByFilter")]
        public ActionResult<IEnumerable<V_VoucherDetailRows_VM>> Get_DetailRowsByFilter(string dateTo, string dateFrom, string vocuherType, string accountsIds, int locationId, int companyId)
        {
            using TransactionScope scope = new();
            try
            {
                VoucherEdit_VM Entty = new()
                {
                    DateTo = Convert.ToDateTime(dateTo, CultureInfo.InvariantCulture),
                    DateFrom = Convert.ToDateTime(dateFrom, CultureInfo.InvariantCulture),
                    VoucherType = vocuherType,
                    LocationId = locationId,
                    CompanyId = companyId,
                    AccountsIds = accountsIds
                };
                var response = _VocuherEditSvr.Get_DetailRowsByFilter(Entty);
                scope.Complete();
                return response == null ? NotFound() : Ok(response);
            }
            catch (Exception e)
            {
                throw e;
            }
        }



        [HttpGet("Get_Rupom")]

        public ActionResult<IEnumerable<VoucherEdit_VM>> Get_Rupom(string rup)
        {
            return null;
        }

        #endregion "Http Get" 


        #region "Http POST" 




        //[Route("ChangeVoucherAccountHeads")]
        //[HttpPost]
        //[RequestSizeLimit(900_000_000)]
        //public async Task<ActionResult> ChangeVoucherAccountHeads([FromBody()] ChangeAccountHeads_VM postedObj)
        //{
        //    using TransactionScope scope = new();
        //    try
        //    {
        //        var response = _VocuherEditSvr.ChangeVoucherAccountHeads(postedObj);
        //        scope.Complete();
        //        return response == null ? NotFound() : Ok(response);
        //    }
        //    catch (Exception ex)
        //    {
        //        return Ok(ex.Message);
        //    }
        //}


        //[Route("DeleteVoucherAccountHeads")]
        //[HttpPost]
        //[RequestSizeLimit(900_000_000)]
        //public async Task<ActionResult> DeleteVoucherAccountHeads([FromBody()] VoucherWithUserInfo_VM sendingObj)
        //{
        //    using TransactionScope scope = new();
        //    try
        //    {
        //        var response = _VocuherEditSvr.DeleteVoucherAccountHeads(sendingObj);
        //        scope.Complete();
        //        return response == null ? NotFound() : Ok(response);
        //    }
        //    catch (Exception ex)
        //    {
        //        return Ok(ex.Message);
        //    }
        //}


        [Route("ChangeVoucherAccountHeads")]
        [HttpPost]
        [RequestSizeLimit(900_000_000)]
        public async Task<ActionResult> ChangeVoucherAccountHeads([FromBody()] ChangeAccountHeadsByVoucherDetail_VM postedObj)
        {
            using TransactionScope scope = new();
            try
            {
                var response = _VocuherEditSvr.ChangeVoucherAccountHeadsWithVoucherDetailId(postedObj);
                scope.Complete();
                return response == null ? NotFound() : Ok(response);
            }
            catch (Exception ex)
            {
                return Ok(ex.Message);
            }
        }


        [Route("DeleteVoucherAccountHeads")]
        [HttpPost]
        [RequestSizeLimit(900_000_000)]
        public async Task<ActionResult> DeleteVoucherAccountHeads([FromBody()] VoucherDetailWithUserInfo_VM sendingObj)
        {
            using TransactionScope scope = new();
            try
            {
                var response = _VocuherEditSvr.DeleteVoucherAccountHeadsByVoucherDetail(sendingObj);
                scope.Complete();
                return response == null ? NotFound() : Ok(response);
            }
            catch (Exception ex)
            {
                return Ok(ex.Message);
            }
        }


        [Route("Delete_VouchersByFilter")]
        [HttpPost]
        public ActionResult Delete_VouchersByFilter([FromBody()] VoucherEdit_VM sendingObj)
        {
            using TransactionScope scope = new(
                TransactionScopeOption.Required,
                new TransactionOptions { Timeout = TimeSpan.FromMinutes(10) });
            try
            {
                var deleted = _VocuherEditSvr.Delete_VouchersByFilter(sendingObj);
                scope.Complete();
                return Ok(deleted);
            }
            catch (Exception ex)
            {
                // real HTTP 500 (not 200 + text) so the frontend treats it as a failure
                return StatusCode(500, ex.Message);
            }
        }

        [Route("Delete_Voucher")]
        [HttpPost]
        public ActionResult Delete_Voucher([FromBody()] VoucherEdit_VM sendingObj)
        {
            using TransactionScope scope = new();
            try
            {
                var response = _VocuherEditSvr.Delete_Voucher(sendingObj);
                scope.Complete();
                return response == null ? NotFound() : Ok(response);
            }
            catch (Exception ex)
            {
                return Ok(ex.Message);
            }
        }


        #endregion "Http POST"



    }
}

