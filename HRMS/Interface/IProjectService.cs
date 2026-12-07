
using HRMS.Models;
using System.Collections.Generic;

namespace HRMS.Interface
{
    public interface IProjectService
    {
        List<Projects> GetProjects();

        void InsertProject(Projects project);

        void UpdateProject(Projects project);

        void DeleteProject(int projectID);
    }
}
