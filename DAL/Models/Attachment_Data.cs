using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DAL.Models
{
	[Table("Attachment_Data")]
	public class Attachment_Data
	{
		[Key]
		public int AutoSL { get; set; }
		public Guid AttachmentId { get; set; }
		public string? JobName { get; set; }

		public string? FileName { get; set; }
        public string? AttachmentType { get; set; }

        public string? FolderLink { get; set; }
		public string? AttachementDetail { get; set; }
		public string? AttachmentURL { get; set; }
		public string? Reference { get; set; }

		[Column(TypeName = "datetime")]
		public DateTime? DateOfEntry { get; set; }

		public int EntryBy { get; set; }

		[Column(TypeName = "datetime")]
		public DateTime? EditDate { get; set; }

		public int EditBy { get; set; }

		//---------------------------------------------------------------------------------------
		//public IFormFile? ImageFile { get; set; }
		//public List<string>? VideoFile { get; set; }
		//public List<IFormFile>? FormFiles { get; set; }
		//public List<string>? CapturedFiles { get; set; }

        public virtual string? FileBase64 { get; set; }

        public List<Attachment_Data>? AttachmentData_List { get; set; }

	}
}
