using HRMS.Models;
using System.Collections.Generic;

namespace HRMS.Interface
{
    public interface ITaskBoardService
    {
        List<TaskBoards> GetTaskBoards();

        int InsertTaskBoard(TaskBoards taskBoard);

        List<Projects> GetProjects();

        List<Tasks> GetTasksByProject(int projectId);
    }
}
