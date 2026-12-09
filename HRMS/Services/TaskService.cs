
using HRMS.Interface;
using HRMS.Models;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Globalization;

namespace HRMS.Services
{
    public class TaskService : ITaskService
    {
        private readonly string connectionString =
            ConfigurationManager.ConnectionStrings["DBConn"].ConnectionString;

        // Convert string into SQL text
        private string SqlText(string value)
        {
            if (value == null)
                return "NULL";

            return "N'" + value.Replace("'", "''") + "'";
        }

        // Convert date into SQL datetime2 format
        private string SqlDate(DateTime value)
        {
            return "'" + value.ToString(
                "yyyy-MM-dd HH:mm:ss.fff",
                CultureInfo.InvariantCulture) + "'";
        }

        // Get all tasks
        public List<Tasks> GetTasks()
        {
            List<Tasks> tasks = new List<Tasks>();

            using (SqlConnection con = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand("EXEC sp_GetTasks", con))
            {
                con.Open();

                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        Tasks task = new Tasks();

                        task.TaskId = Convert.ToInt32(dr["TaskId"]);
                        task.ProjectId = Convert.ToInt32(dr["ProjectId"]);
                        task.Title = dr["Title"].ToString();
                        task.Description = dr["Description"].ToString();
                        task.Status = dr["Status"].ToString();
                        task.Priority = dr["Priority"].ToString();
                        task.FilePath = dr["FilePath"] == DBNull.Value
                            ? null : dr["FilePath"].ToString();
                        task.Deadline = Convert.ToDateTime(dr["Deadline"]);

                        tasks.Add(task);
                    }
                }
            }

            return tasks;
        }

        // Get task by ID
        public Tasks GetTaskById(int taskId)
        {
            Tasks task = null;

            using (SqlConnection con = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand(
                $"EXEC sp_GetTaskById @TaskId = {taskId}", con))
            {
                con.Open();

                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    if (dr.Read())
                    {
                        task = new Tasks();

                        task.TaskId = Convert.ToInt32(dr["TaskId"]);
                        task.ProjectId = Convert.ToInt32(dr["ProjectId"]);
                        task.Title = dr["Title"].ToString();
                        task.Description = dr["Description"].ToString();
                        task.Status = dr["Status"].ToString();
                        task.Priority = dr["Priority"].ToString();
                        task.FilePath = dr["FilePath"] == DBNull.Value
                            ? null : dr["FilePath"].ToString();
                        task.Deadline = Convert.ToDateTime(dr["Deadline"]);
                    }
                }
            }

            return task;
        }

        // Insert task
        public int InsertTask(Tasks task)
        {
            string query = $@"EXEC sp_InsertTask
                @ProjectId = {task.ProjectId},
                @Title = {SqlText(task.Title)},
                @Description = {SqlText(task.Description ?? "")},
                @Status = {SqlText(task.Status)},
                @Priority = {SqlText(task.Priority)},
                @FilePath = {SqlText(task.FilePath)},
                @Deadline = {SqlDate(task.Deadline)}";

            using (SqlConnection con = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand(query, con))
            {
                con.Open();

                return Convert.ToInt32(cmd.ExecuteScalar());
            }
        }

        // Update task
        public void UpdateTask(Tasks task)
        {
            string query = $@"EXEC sp_UpdateTask
                @TaskId = {task.TaskId},
                @ProjectId = {task.ProjectId},
                @Title = {SqlText(task.Title)},
                @Description = {SqlText(task.Description ?? "")},
                @Status = {SqlText(task.Status)},
                @Priority = {SqlText(task.Priority)},
                @FilePath = {SqlText(task.FilePath)},
                @Deadline = {SqlDate(task.Deadline)}";

            using (SqlConnection con = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand(query, con))
            {
                con.Open();
                cmd.ExecuteNonQuery();
            }
        }

        // Delete task
        public void DeleteTask(int taskId)
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand(
                $"EXEC sp_DeleteTask @TaskId = {taskId}", con))
            {
                con.Open();
                cmd.ExecuteNonQuery();
            }
        }

        // Get project team members
        public List<User> GetProjectMembers(int projectId)
        {
            List<User> users = new List<User>();

            using (SqlConnection con = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand(
                $"EXEC sp_GetProjectMembers @ProjectId = {projectId}", con))
            {
                con.Open();

                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        User user = new User();

                        user.UserId = Convert.ToInt32(dr["UserId"]);
                        user.FirstName = dr["FirstName"].ToString();
                        user.LastName = dr["LastName"].ToString();
                        user.ProfilePicture = dr["ProfilePicture"] == DBNull.Value
                            ? null : dr["ProfilePicture"].ToString();

                        users.Add(user);
                    }
                }
            }

            return users;
        }

        // Get assigned members of a task
        public List<int> GetAssignedMembers(int taskId)
        {
            List<int> userIds = new List<int>();

            using (SqlConnection con = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand(
                $"EXEC sp_GetAssignedMembers @TaskId = {taskId}", con))
            {
                con.Open();

                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        userIds.Add(Convert.ToInt32(dr["UserId"]));
                    }
                }
            }

            return userIds;
        }

        // Save task members
        public void SaveTaskMembers(int taskId, List<int> userIds)
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();

                // Remove previous assignments
                using (SqlCommand cmd = new SqlCommand(
                    $"DELETE FROM Taskmember WHERE TaskId = {taskId}", con))
                {
                    cmd.ExecuteNonQuery();
                }

                // Insert newly selected members
                if (userIds != null)
                {
                    foreach (int userId in userIds)
                    {
                        using (SqlCommand cmd = new SqlCommand(
                            $"EXEC sp_SaveTaskMembers @TaskId = {taskId}, @UserId = {userId}",
                            con))
                        {
                            cmd.ExecuteNonQuery();
                        }
                    }
                }
            }
        }

        // Get active projects
        // Get projects from AllProjects
        public List<Projects> GetProjects()
        {
            List<Projects> projects = new List<Projects>();

            using (SqlConnection con = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand("EXEC sp_GetTaskProjects", con))
            {
                con.Open();

                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        Projects project = new Projects();

                        project.ProjectID = Convert.ToInt32(dr["ProjectID"]);
                        project.ProjectName = dr["ProjectName"].ToString();

                        projects.Add(project);
                    }
                }
            }

            return projects;
        }
    }
}


