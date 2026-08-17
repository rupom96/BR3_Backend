using DAL.DBContext;
using DAL.Models;
using DAL.VMModel;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Mvc;
using Service.Common_Service.IServices;
using Service.Common_Service.Services;
using Service.IServices;
using Service.Services;
using IHostingEnvironment = Microsoft.AspNetCore.Hosting.IHostingEnvironment;

namespace API.Controllers
{
	[Route("API/[controller]")]
    [ApiController]
    public class JournalVoucherController : ControllerBase
    {
        #region "Constructor" 

        private readonly DB_Context _context;
        public ILocation_Svr LocationSvr { get; private set; }
        public IVoucher_Svr VoucherSvr { get; private set; }
        public IAutoVoucher_Generater_Svr AutoVoucher { get; private set; }

		[Obsolete]
		private readonly IHostingEnvironment HostEnvirment;
        private readonly IHttpContextAccessor _httpContextAccessor; // Saiful on 13-Mar-2025

        [Obsolete]
		public JournalVoucherController(DB_Context context, IHostingEnvironment hostEnvironment , IHttpContextAccessor httpContextAccessor)
        {
            _context = context;
            _httpContextAccessor = httpContextAccessor;  // Saiful on 13-Mar-2025
            LocationSvr = new Location_Svr(_context);
            VoucherSvr = new Voucher_Svr(_context, httpContextAccessor);
            AutoVoucher = new AutoVoucher_Generater_Svr(_context);
			HostEnvirment = hostEnvironment;
		}


		#endregion "Constructor" 
		#region "Http Get" 

		[HttpGet("Get_Location")]
		public ActionResult<IEnumerable<Location>> Get_Location(int companyId)
		{
			HttpContext.Session.SetString("key", "value"); // Set Session  
			var x = HttpContext.Session.GetString("key"); // Get Value of Session

			Location Entty = new()
            {
                CompanyId = companyId
            };

            var response = LocationSvr.Location_(Entty).AsEnumerable();
			return response == null ? NotFound() : Ok(response);

			//return Ok(LocationSvr.Location_(Entty).AsEnumerable());
		}


		[HttpGet("Get_AccountHead")]
        public ActionResult<IEnumerable<Account>> Get_AccountHeadAsync(int locationId, int companyId)
        {
            Account Entty = new()
            {
                CompanyId = companyId,
                LocationId= locationId
            };
            var response = VoucherSvr.GetAccountHead(Entty).AsEnumerable();
			return response == null ? NotFound() : Ok(response);
			
        }

        [HttpGet("Get_AllBuyerEmpSupLoc")]
        public ActionResult<IEnumerable<AllBuyerEmpSupLoc_VM>> Get_AllBuyerEmpSupLocAsync(int companyId)
        {
            AllBuyerEmpSupLoc_VM Entty = new()
            {
                CompanyId = companyId
            };

			var response = VoucherSvr.GetAllBuyerEmpSupLoc(Entty).AsEnumerable();
			return response == null ? NotFound() : Ok(response);
			
        }
     
        [HttpGet("Get_ControlAccount")]
        public ActionResult<IEnumerable<ControlAccount>> Get_ControlAccountAsync(string controlAccId)
        {
            ControlAccount Entty = new()
            {
                ControlAccountId = (long)Convert.ToDouble(controlAccId)
            };
            var ControlAccount = VoucherSvr.GetControlAccount<ControlAccount>(Entty).Select(s => new
            {
                s!.ControlAccountId,
                s.Name
            }).ToList();

            return Ok(ControlAccount);

        }

        [HttpGet("Get_Project")]
        public ActionResult<IEnumerable<Project>> Get_ProjectAsync(int companyId)
        {
            Project Entty = new()
            {
                CompanyId = companyId
            };
			var response = VoucherSvr.GetProject<Project>(Entty).AsEnumerable();
			return response == null ? NotFound() : Ok(response);
			
        }

        [HttpGet("Get_VoucherNo")]
        public async Task<ActionResult?> Get_VoucherNoAsync()
        {
            VoucherNo VoucherNo_ = new();
			var response = await AutoVoucher.GetVoucerNoAsync("Voucher", 1, 1, 1, "DATABIZ");			
			return response == null ? NotFound() : Ok(response);
        }
		#endregion "Http Get" 


		#region "Http Post" 

		[Route("Post_JV_Voucher")]
        [HttpPost]
        [RequestSizeLimit(900_000_000)]
        public async Task<ActionResult> Post_JV_VoucherAsync([FromBody()] Voucher_VM _Voucher_VM)
        {
            try
            {

                //_Voucher_VM.HostEnvirment = HostEnvirment;

			   _Voucher_VM = (Voucher_VM)await VoucherSvr.PostVoucherAsync<Voucher_VM>(_Voucher_VM);

				var response = _Voucher_VM.VoucherNo!.VoucherNo1!;
				return response == null ? NotFound() : Ok(response);
            }
            catch (Exception)
            {

                return Ok("Error");
            }


        }

		#endregion "Http Post" 
	}
}
