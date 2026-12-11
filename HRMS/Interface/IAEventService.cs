
using System;
using System.Data;

namespace HRMS.Interface
{
    public interface IAEventService
    {
       
        DataTable GetAllEvents();
        DataTable GetEventTypes();
        string AddEvent(string title, DateTime date, int eventTypeId);
        DataTable GetEventById(int id);
        string UpdateEvent(int id, string title, DateTime date, int eventTypeId);
        string DeleteEvent(int id);
        DataTable GetEventType();
        void AddEventType(string name, string color);
        void DeleteEventType(int id);
    }
}
