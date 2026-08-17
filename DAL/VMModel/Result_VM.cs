using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace DAL.VMModel
{
	public class Result_VM
	{
		public bool IsSuccess { get; set; }
		public string Message { get; set; }
		public string Message1 { get; set; }
		public string Id { get; set; }
		public string BiznessEventTypeDetail_EventInitial { get; set; }
		public string BiznessEventTypeDetail_VoucherInitial { get; set; }
	}
}
