using System;
using System.Data;

namespace HRMS.Interface
{
    public interface IEFileUploadService
    {
        int GetUserIdByEmail(string email);
        void InsertFileUpload(string fileName, string filePath, int userId);
        DataTable GetFilesByUserId(int userId);
    }
}