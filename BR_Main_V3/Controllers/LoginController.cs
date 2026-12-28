using DAL.DBContext;
using DAL.Models;
using DAL.VMModel;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using Service.Common_Service;
using Service.Common_Service.IServices;
using Service.Common_Service.Services;
using Service.IServices;
using Service.Services;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using IHostingEnvironment = Microsoft.AspNetCore.Hosting.IHostingEnvironment;

namespace BR_Main_V3.Controllers
{
	[Route("API/[controller]")]
	[ApiController]

	public class LoginController : ControllerBase
	{
		#region "Constructor" 

		private readonly DB_Context _context;
        public ILogin_Svr _LoginSvr { get; private set; }
        private readonly IConfiguration _configuration;

        [Obsolete]
		public LoginController(DB_Context context,IConfiguration configuration)
		{
			_context = context;
			_LoginSvr = new Login_Svr(_context);
			_configuration = configuration;
		}

		private SecurityUserData_VM? SecurityUserData_Obj { get; set; }



		#endregion "Constructor" 
		#region "Http Get" 

		[HttpGet("Get_Location")]
		[AllowAnonymous]
		public ActionResult<IEnumerable<Location>> Get_Location(int companyId)
		{
			HttpContext.Session.SetString("key", "value"); // Set Session  
			var x = HttpContext.Session.GetString("key"); // Get Value of Session

			Location Entty = new()
			{
				CompanyId = companyId
			};

			var response = _LoginSvr.GetLocation(Entty).AsEnumerable().Select(s => new
			{
				s!.LocationId,
				s.Name
			}).ToList(); ;
			return response == null ? NotFound() : Ok(response);

			//return Ok(LocationSvr.Location_(Entty).AsEnumerable());
		}


		[HttpGet("Get_Company")]
        [AllowAnonymous]
        public ActionResult<IEnumerable<Company>> Get_Company()
		{
			Company Entty = new();
			var response = _LoginSvr.GetCompany(Entty).AsEnumerable().Select(s => new
			{
				s!.CompanyId,
				s.Name
			}).ToList();
			return response == null ? NotFound() : Ok(response);

		}



		public class UserPassMatchRequest
		{
			public string? u { get; set; }      // userName
			public string? k { get; set; }      // password, base64(UTF8)
			public int companyId { get; set; }
			public int locationId { get; set; }
		}

		private static string DecodePassword(string? encoded)
		{
			return Encoding.UTF8.GetString(Convert.FromBase64String(encoded ?? string.Empty));
		}

		[HttpPost("Get_UserPassMatch")]
		public async Task<ActionResult> Get_UserPassMatch([FromBody] UserPassMatchRequest req)
		{

			try
			{
				SecurityUser Entty = new()
                {
					UserName = req.u,
					Password = DecodePassword(req.k),
					CompanyId = req.companyId,
					LocationId = req.locationId
				};

				SecurityUserData_VM? SecurityUserData_Obj = new();

				SecurityUserData_Obj = await _LoginSvr.GetUserPassMatchAsync(Entty, HttpContext)!;
				if (SecurityUserData_Obj != null || SecurityUserData_Obj?.SecurityUserId is not 0) 
				{
                    // Generate JWT Token
                    GenerateJwtToken(Entty.UserName, SecurityUserData_Obj);
                }

                HttpContext.Session.SetObjectAsJson("_LogInStatus", SecurityUserData_Obj!);

				SecurityUserData_Obj = HttpContext.Session.GetObjectFromJson<SecurityUserData_VM>("_LogInStatus");

				return Ok(SecurityUserData_Obj);
			}
			catch (Exception)
			{
				return Ok(null);
			}
		}

        private void GenerateJwtToken(string UserName, SecurityUserData_VM? data)
        {
            var claims = new[] {
                        new Claim(JwtRegisteredClaimNames.Sub, _configuration["Jwt:Subject"]!),
                        new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
                        new Claim(JwtRegisteredClaimNames.Iat, DateTime.UtcNow.ToString()),
                        new Claim("UserName", UserName)
                    };
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration["Jwt:Key"]!));
            var signIn = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
            var token = new JwtSecurityToken(
                _configuration["Jwt:Issuer"],
                _configuration["Jwt:Audience"],
                claims,
                expires: DateTime.UtcNow.AddYears(1),
                signingCredentials: signIn);
            data!.UserToken = new JwtSecurityTokenHandler().WriteToken(token);
        }

        #endregion "Http Get" 

    }
}
