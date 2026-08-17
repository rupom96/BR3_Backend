using DAL.Models;
using Microsoft.AspNetCore.Http;

namespace DAL.VMModel
{
	public class Attachment_VM
	{

		public IFormFile? ImageFile { get; set; }
		public List<string>? VideoFile { get; set; }
		public List<IFormFile>? FormFiles { get; set; }
		public List<string>? CapturedFiles { get; set; }
		public List<Attachment_VM>? Attachment_List { get; set; }


	}
}
