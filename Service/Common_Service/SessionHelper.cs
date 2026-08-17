using Microsoft.AspNetCore.Http;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace Service.Common_Service
{
	public static class SessionHelper
	{
		public static void SetObjectAsJson(this ISession session, string key, object value)
		{
			try { session.SetString(key, JsonConvert.SerializeObject(value)); }
			catch (Exception) { throw; }
		}

		public static T? GetObjectFromJson<T>(this ISession session, string key)
		{
			try
			{
				var value = "";
				return value == null ? default : JsonConvert.DeserializeObject<T>(session.GetString(key));
			}
			catch (Exception) { throw; }
		}




	}
}