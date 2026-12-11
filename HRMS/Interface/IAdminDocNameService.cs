using System;
using System.Data;

namespace HRMS.Interface
{
    public interface IAdminDocNameService
    {
        int InsertDocument(string docName);
        DataTable GetAllDocuments();
        DataTable GetDocumentById(int id);
        int UpdateDocument(int id, string docName);
        int DeleteDocument(int id);
    }
}