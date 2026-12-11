using System.Collections.Generic;
using HRMS.Models;

namespace HRMS.Interface
{
    public interface ITrainingTypeService
    {
        List<TrainingType> GetTrainingTypes(string search, string sort);
        TrainingType GetTrainingTypeById(int id);
        int InsertTrainingType(TrainingType t);
        int UpdateTrainingType(TrainingType t);
        int DeleteTrainingType(int id);
    }
}