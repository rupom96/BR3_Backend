using DAL.DBContext;
using DAL.Interfaces;
using DAL.Models;
using DAL.Repositories;
using Repository.Interfaces;

namespace Repository.Repositories
{
    public class Attachment_Data_Repo : GenericRepository<Attachment_Data>, IAttachment_Data_Repo
    {
        private new readonly DB_Context _context;
        private IAppRead_WriteDbConn<Attachment_Data> AppRead_WriteDbConn;
        public Attachment_Data_Repo(DB_Context context) : base(context)
        {
            _context = context;
            AppRead_WriteDbConn = new AppRead_WriteDbConn<Attachment_Data>(context);
        }

        public Attachment_Data? RowsWithAttachId(Attachment_Data? Entity)
        {
            try
            {
                string sql = @"Select * from Attachment_Data where AttachmentId=@AttachmentId";
                Entity!.AttachmentData_List = (List<Attachment_Data>?)AppRead_WriteDbConn.Query(sql, param: Entity!);
                return Entity;
            }
            catch (Exception)
            {
                throw;
            }
        }

        public int? Post_Attchments(Attachment_Data? Entty)
        {
            try
            {

                string sql = @"INSERT INTO Attachment_Data
                  (AttachmentId,JobName, FileName, FolderLink, AttachmentType,AttachementDetail, AttachmentURL, Reference, DateOfEntry, EntryBy, EditDate, EditBy)
                  VALUES 
                  ('" + Entty!.AttachmentId + "','" + Entty!.JobName + "','" + Entty!.FileName + "','" + Entty!.FolderLink + "','" + Entty!.AttachmentType + "','" + Entty!.AttachementDetail + "','" + Entty!.AttachmentURL + "','" + Entty!.Reference + "','" + Entty!.DateOfEntry + "','" + Entty!.EditDate + "','" + Entty!.EditDate + "','" + Entty!.EditBy + "')";
                return AppRead_WriteDbConn.Execute(sql);
            }
            catch (Exception)
            {
                throw;
            }
        }

        public int? Delete_Attachments(Attachment_Data? Entty)
        {
            try
            {

                string sql = @"Delete from Attachment_Data WHERE  (AutoSL = @AutoSL)";
                return AppRead_WriteDbConn.Execute(sql, Entty!);
            }
            catch (Exception)
            {
                throw;
            }
        }



    }
}
