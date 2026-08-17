using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Service.Common_Service.Services
{
	public class UserLogin
	{
		private ISession session => httpContext.Session;
		public UserLogin(HttpContext httpContext) => this.httpContext = httpContext;
		private void SetSession(ClassInstance ObjOutput)
		{

			session.SetString("SessionID", ObjOutput.strSession.ToString());
		}
	}
}
