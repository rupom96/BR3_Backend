using DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Repository.Interfaces
{
    public interface IAttachment_Data_Repo
    {
        public int? Post_Attchments(Attachment_Data? Entty);
        public Attachment_Data? RowsWithAttachId(Attachment_Data? Entity);
        public int? Delete_Attachments(Attachment_Data? Entty);
    }
}
