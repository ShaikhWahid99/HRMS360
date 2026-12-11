using System;
using System.Data;

namespace HRMS.Interface
{
    public interface IEvents
    {
        DataTable GetAllEvents();
        int AddEvent(string title, DateTime date);
    }
}