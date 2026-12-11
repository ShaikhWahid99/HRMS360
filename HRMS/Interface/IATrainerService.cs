using System;
using System.Collections.Generic;
using HRMS.Models;

namespace HRMS.Interface
{
    public interface IATrainerService
    {
        List<Trainer> GetTrainers(string search, string sort);
        Trainer GetTrainerById(int id);
        int InsertTrainer(Trainer t);
        int UpdateTrainer(Trainer t);
        int DeleteTrainer(int id);
    }
}