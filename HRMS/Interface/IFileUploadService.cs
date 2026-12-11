using System;
using System.Data;
using HRMS.Models;

namespace HRMS.Interface
{
    public interface IFileUploadService
    {
        DataTable GetAllUsers();
        bool SaveFileUpload(FileUploadModel model);
        DataTable GetAllFileUploads(string search);
        DataTable GetFileById(int documentId);
        bool DeleteFileUpload(int documentId, out string filePath);
        int GetUserIdByEmail(string email);
    }
}