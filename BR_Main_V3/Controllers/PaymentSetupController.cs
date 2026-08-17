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
using static Dapper.SqlMapper;
using static Service.Common_Service.Enum_TypeData;
using static System.Runtime.InteropServices.JavaScript.JSType;


namespace BR_Main_V3.Controllers
{
	[Route("API/[controller]")]
	[ApiController]
    [Authorize]
    public class PaymentSetupController : ControllerBase
	{
		#region "Constructor" 

		private readonly DB_Context _context;
		public ILocation_Svr LocationSvr { get; private set; }
		public IVoucher_Svr VoucherSvr { get; private set; }
		public IAutoVoucher_Generater_Svr AutoVoucher { get; private set; }

        public IPaymentSetup_Svr PaymentSetupSvr { get; private set; }


        private readonly IWebHostEnvironment _env;


		public PaymentSetupController(DB_Context context, IWebHostEnvironment env)
		{
			_context = context;
			_env = env;

			//VoucherSvr = new Voucher_Svr(_context);

			//LocationSvr = new Location_Svr(_context);
            PaymentSetupSvr = new PaymentSetup_Svr(_context);



            //AutoVoucher = new AutoVoucher_Generater_Svr(_context);
			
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


        [HttpGet("Get_BankExpenseInfoByBankId")]
        public ActionResult? Get_BankExpenseInfoByBankId(long bankId, long companyId)
        {
            using TransactionScope scope = new();
            try
            {
                BankExpense Entty = new()
                {
                    BankId = bankId,
                    CompanyId = companyId
                };
                var response = PaymentSetupSvr.Get_BankExpenseInfoByBankId(Entty);
                scope.Complete();
                return response == null ? NotFound() : Ok(response);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        [HttpGet("Get_CardEMIDeductionRowsByBankId")]
        public ActionResult<IEnumerable<CardEMIDeduction>> Get_CardEMIDeductionRowsByBankId(long? bankId)
        {
            using TransactionScope scope = new();
            CardEMIDeduction Entity = new()
            {
                EMIBankId = bankId
            };
            var response = PaymentSetupSvr.Get_CardEMIDeductionRowsByBankId(Entity)!.AsEnumerable();
            scope.Complete();
            return response == null ? NotFound() : Ok(response);
        }

        [HttpGet("Get_PaymentModeGridData")]
        public ActionResult<IEnumerable<PaymentModeSetup_VM>> Get_PaymentModeGridData(long? companyId)
        {
            using TransactionScope scope = new();
            PaymentMode Entty = new()
            {
                CompanyId = (long)companyId!
            };
            var response = PaymentSetupSvr.Get_PaymentModeGridData(Entty)!.AsEnumerable();
            scope.Complete();
            return response == null ? NotFound() : Ok(response);
        }

        [HttpGet("Get_AllBanksFromBankExpense")]
        public ActionResult<IEnumerable<Bank>> Get_AllBanksFromBankExpense(long? companyId)
        {
            using TransactionScope scope = new();
            BankExpense Entty = new()
            {
                CompanyId = (long)companyId!
            };
            var response = PaymentSetupSvr.Get_AllBanksFromBankExpense(Entty)!.Select(s => new
            {
                s!.BankName,
                s!.BankId
            }).AsEnumerable();
            scope.Complete();
            return response == null ? NotFound() : Ok(response);
        }

        [HttpGet("Get_PaymentModeOpts")]
        public ActionResult<IEnumerable<PaymentMode>> Get_PaymentModeOpts(int companyId)
        {
            using TransactionScope scope = new();
            PaymentMode Entty = new()
            {
                CompanyId = companyId,
            };
            var response = PaymentSetupSvr.Get_PaymentModeOptsAllLocation(Entty)!.Select(s => new
            {
                s!.Name,
            }).AsEnumerable();
            scope.Complete();
            return response == null ? NotFound() : Ok(response);
        }
        [HttpGet("Get_SubPaymentModeOpts")]
        public ActionResult<IEnumerable<PaymentModeSetup_VM>> Get_SubPaymentModeOpts(int companyId)
        {
            using TransactionScope scope = new();
            PaymentMode Entty = new()
            {
                CompanyId = companyId,
            };
            var response = PaymentSetupSvr.Get_SubPaymentModeOptsAllLocation(Entty)!.Select(s => new
            {
                s!.PaymentModeName,
                s!.SubPaymentModeName
            }).AsEnumerable();
            scope.Complete();
            return response == null ? NotFound() : Ok(response);
        }


        #endregion "Http Get" 


        #region "Http Post" 

        [Route("Update_PaymentModeBankIds")]
		[HttpPost]
		[RequestSizeLimit(900_000_000)]
		public async Task<ActionResult> Update_PaymentModeBankIds([FromBody()] IList<PaymentModeSetup_VM>? Entity)
		{
            using TransactionScope scope = new();
            try
			{
                var response =  PaymentSetupSvr.Update_PaymentModeBankIds(Entity);
                var OperationMessage = "";
                if(response < Entity!.Count())
                {
                    OperationMessage = "Error, Failed to update some rows";
                }
                else
                {
                    OperationMessage = "Success";
                }
                scope.Complete();
                return OperationMessage == null ? NotFound() : Ok(OperationMessage);
			}
			catch (Exception ex)
			{
				return Ok(ex.Message);
			}
		}
        [Route("Delete_PaymentSubPaymentMode")]
        [HttpPost]
        [RequestSizeLimit(900_000_000)]
        public async Task<ActionResult> Delete_PaymentSubPaymentMode([FromBody()] PaymentModeSetup_VM? Entity)
        {
            using TransactionScope scope = new();
            try
            {
                var response = PaymentSetupSvr.Delete_PaymentSubPaymentMode(Entity!);
                var OperationMessage = "";
                if (response < 1)
                {
                    OperationMessage = "Error, Failed to update some rows";
                }
                else
                {
                    OperationMessage = "Success";
                }
                scope.Complete();
                return OperationMessage == null ? NotFound() : Ok(OperationMessage);
            }
            catch (Exception ex)
            {
                return Ok(ex.Message);
            }
        }

        [Route("Insert_PaymentModeName")]
        [HttpPost]
        [RequestSizeLimit(900_000_000)]
        public async Task<ActionResult> Insert_PaymentModeName([FromBody()] PaymentModeSetup_VM? Entity)
        {
            using TransactionScope scope = new();
            try
            {
                var response = PaymentSetupSvr.Insert_PaymentModeName(Entity!);
                var OperationMessage = "";
                if (response < 1)
                {
                    OperationMessage = "Error, Failed to update some rows";
                }
                else
                {
                    OperationMessage = "Success";
                }
                scope.Complete();
                return OperationMessage == null ? NotFound() : Ok(OperationMessage);
            }
            catch (Exception ex)
            {
                return Ok(ex.Message);
            }
        }

        [Route("Update_PaymentModeName")]
        [HttpPost]
        [RequestSizeLimit(900_000_000)]
        public async Task<ActionResult> Update_PaymentModeName([FromBody()] PaymentMode_VM? Entity)
        {
            using TransactionScope scope = new();
            try
            {
                var response = PaymentSetupSvr.Update_PaymentModeName(Entity!);
                var OperationMessage = "";
                if (response < 0)
                {
                    OperationMessage = "Error, Failed to update some rows";
                }
                else
                {
                    OperationMessage = "Success";
                }
                scope.Complete();
                return OperationMessage == null ? NotFound() : Ok(OperationMessage);
            }
            catch (Exception ex)
            {
                return Ok(ex.Message);
            }
        }

        [Route("Insert_SubPaymentModeName")]
        [HttpPost]
        [RequestSizeLimit(900_000_000)]
        public async Task<ActionResult> Insert_SubPaymentModeName([FromBody()] PaymentModeSetup_VM? Entity)
        {
            using TransactionScope scope = new();
            try
            {
                var response = PaymentSetupSvr.Insert_SubPaymentModeName(Entity!);
                var OperationMessage = "";
                if (response < 1)
                {
                    OperationMessage = "Error, Failed to update some rows";
                }
                else
                {
                    OperationMessage = "Success";
                }
                scope.Complete();
                return OperationMessage == null ? NotFound() : Ok(OperationMessage);
            }
            catch (Exception ex)
            {
                return Ok(ex.Message);
            }
        }

        [Route("Update_SubPaymentModeName")]
        [HttpPost]
        [RequestSizeLimit(900_000_000)]
        public async Task<ActionResult> Update_SubPaymentModeName([FromBody()] PaymentMode_VM? Entity)
        {
            using TransactionScope scope = new();
            try
            {
                var response = PaymentSetupSvr.Update_SubPaymentModeName(Entity!);
                var OperationMessage = "";
                if (response < 1)
                {
                    OperationMessage = "Error, Failed to update some rows";
                }
                else
                {
                    OperationMessage = "Success";
                }
                scope.Complete();
                return OperationMessage == null ? NotFound() : Ok(OperationMessage);
            }
            catch (Exception ex)
            {
                return Ok(ex.Message);
            }
        }


        [Route("Update_BankExpenseRows")]
        [HttpPost]
        [RequestSizeLimit(900_000_000)]
        public async Task<ActionResult> Update_BankExpenseRows([FromBody()] IList<BankExpense> BankExpenseObj)
        {
            using TransactionScope scope = new();
            try
            {
                var response = PaymentSetupSvr.Update_BankExpenseRows(BankExpenseObj);
                var OperationMessage = "";
                if (response != BankExpenseObj!.Count())
                {
                    OperationMessage = "Error, Failed to save some rows";
                }
                else
                {
                    OperationMessage = "Success";
                }
                scope.Complete();
                return OperationMessage == null ? NotFound() : Ok(OperationMessage);
            }
            catch (Exception ex)
            {
                return Ok(ex.Message);
            }

        }

        [Route("Save_CardEMIDeductionRows")]
        [HttpPost]
        [RequestSizeLimit(900_000_000)]
        public async Task<ActionResult> Save_CardEMIDeductionRows([FromBody()] IList<CardEMIDeduction> Entity)
        {
            using TransactionScope scope = new();
            try
            {
                var response = PaymentSetupSvr.Save_CardEMIDeductionRows(Entity);
                var OperationMessage = "";

                if (response != Entity!.Count())
                {
                    OperationMessage = "Error, Failed to save some rows";
                }
                else
                {
                    OperationMessage = "Success";
                }
                scope.Complete();
                return OperationMessage == null ? NotFound() : Ok(OperationMessage);
            }
            catch (Exception ex)
            {
                return Ok(ex.Message);
            }
        }
        #endregion "Http Post" 
    }
}
