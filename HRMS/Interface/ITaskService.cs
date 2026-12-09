
using HRMS.Models;
using System.Collections.Generic;

namespace HRMS.Interface
{
    public interface ITaskService
    {
        // Get all tasks
        List<Tasks> GetTasks();

        // Get task by ID
        Tasks GetTaskById(int taskId);

        // Insert new task
        int InsertTask(Tasks task);

        // Update existing task
        void UpdateTask(Tasks task);

        // Delete task
        void DeleteTask(int taskId);

        // Get project team members
        List<User> GetProjectMembers(int projectId);

        // Get assigned members of a task
        List<int> GetAssignedMembers(int taskId);

        // Save task members
        void SaveTaskMembers(int taskId, List<int> userIds);

        // Get active projects
        List<Projects> GetProjects();
    }
}
