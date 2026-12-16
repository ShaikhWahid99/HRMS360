using System.IO;

namespace HRMS.Models
{
    public class CompanyLetterModel
    {
        public int Id { get; set; }
        public string FileName { get; set; }   // Document Name  (e.g. Offer-letter)
        public string FilePath { get; set; }   // stored path
        public int UserId { get; set; }

        // Attachment column (e.g. Offer-letter1462619.pdf)
        public string AttachmentName
        {
            get { return string.IsNullOrEmpty(FilePath) ? "" : Path.GetFileName(FilePath); }
        }
    }
}