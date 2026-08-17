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
    public class EmiSetupController : ControllerBase
	{
		#region "Constructor" 

		private readonly DB_Context _context;
		//public ILocation_Svr LocationSvr { get; private set; }

        public IPaymentSetup_Svr PaymentSetupSvr { get; private set; }


        private readonly IWebHostEnvironment _env;


		public EmiSetupController(DB_Context context, IWebHostEnvironment env)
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

		//[HttpGet("Get_Location")]
		//public ActionResult<IEnumerable<Location>> Get_Location(int companyId)
		//{
		//	HttpContext.Session.SetString("key", "value"); // Set Session  
		//	var x = HttpContext.Session.GetString("key"); // Get Value of Session

		//	Location Entty = new()
		//	{
		//		CompanyId = companyId
		//	};

		//	var response = LocationSvr.Location_(Entty).AsEnumerable();
		//	return response == null ? NotFound() : Ok(response);

		//	//return Ok(LocationSvr.Location_(Entty).AsEnumerable());
		//}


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


        [HttpGet("Get_BanksFromBankByCompanyId")]
        public ActionResult<IEnumerable<Bank>> Get_BanksFromBankByCompanyId(long? companyId)
        {
            using TransactionScope scope = new();
            Bank Entty = new()
            {
                CompanyId = (long)companyId!
            };

            var response = PaymentSetupSvr.Get_BanksFromBank(Entty)!.Select(s => new
            {
                s!.BankName,
                s!.BankId
            }).AsEnumerable();
            scope.Complete();
            return response == null ? NotFound() : Ok(response);
        }



        #endregion "Http Get" 


        #region "Http Post" 

        [Route("Save_CardEMIDeductionRows")]
        [HttpPost]
        [RequestSizeLimit(900_000_000)]
        public async Task<ActionResult> Save_CardEMIDeductionRows([FromBody()] IList<CardEMIDeduction> Entity)
        {
            using TransactionScope scope = new();
            try
            {

                //var response = PaymentSetupSvr.Update_BankExpenseRows(BankExpenseObj);
                //var OperationMessage = "";
                //if (response != BankExpenseObj!.Count())
                //{
                //    OperationMessage = "Error, Failed to save some rows";
                //}
                //else
                //{
                //    OperationMessage = "Success";
                //}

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
