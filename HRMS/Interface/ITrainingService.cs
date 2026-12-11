using System.Data;
using HRMS.Models;

namespace HRMS.Interface
{
    public interface ITrainingService
    {
        DataTable GetAllTraining();
        DataTable GetTrainer();
        DataTable GetTrainingType();
        DataTable GetEmployee();
        int InsertTraining(Training t);
        DataTable GetTrainingById(int id);
        int UpdateTraining(Training t);
        int DeleteTraining(int id);
    }
}