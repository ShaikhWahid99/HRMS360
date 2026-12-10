
using HRMS.Interface;
using HRMS.Models;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;

namespace HRMS.Services
{
    public class TaskBoardService : ITaskBoardService
    {
        string connectionString =
            ConfigurationManager.ConnectionStrings["DBConn"].ConnectionString;

        public List<TaskBoards> GetTaskBoards()
        {
            List<TaskBoards> boards = new List<TaskBoards>();

            using (SqlConnection con = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand("EXEC sp_GetTaskBoards", con))
            {
                con.Open();
                SqlDataReader dr = cmd.ExecuteReader();

                while (dr.Read())
                {
                    int id = Convert.ToInt32(dr["TaskBoardId"]);

                    TaskBoards board = boards.Find(x => x.TaskBoardId == id);

                    if (board == null)
                    {
                        board = new TaskBoards
                        {
                            TaskBoardId = id,
                            ProjectId = Convert.ToInt32(dr["ProjectId"]),
                            ProjectName = dr["ProjectName"].ToString(),
                            TaskId = Convert.ToInt32(dr["TaskId"]),
                            Title = dr["Title"].ToString(),
                            Status = dr["Status"].ToString(),
                            Priority = dr["Priority"].ToString(),
                            Percentage = Convert.ToInt32(dr["Percentage"]),
                            DueDate = Convert.ToDateTime(dr["DueDate"]),
                            Members = new List<TaskBoardMember>()
                        };

                        boards.Add(board);
                    }

                    if (dr["UserId"] != DBNull.Value)
                    {
                        board.Members.Add(new TaskBoardMember
                        {
                            UserId = Convert.ToInt32(dr["UserId"]),
                            FullName = dr["FirstName"] + " " + dr["LastName"],
                            ProfilePicture = dr["ProfilePicture"] == DBNull.Value
                                ? ""
                                : dr["ProfilePicture"].ToString()
                        });
                    }
                }
            }

            return boards;
        }

        public int InsertTaskBoard(TaskBoards board)
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand(
                $"EXEC sp_InsertTaskBoard {board.ProjectId}, {board.TaskId}, {board.Percentage}, '{board.DueDate:yyyy-MM-dd}'", con))
            {
                con.Open();
                return Convert.ToInt32(cmd.ExecuteScalar());
            }
        }

        public List<Projects> GetProjects()
        {
            List<Projects> projects = new List<Projects>();

            using (SqlConnection con = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand("EXEC sp_GetTaskProjects", con))
            {
                con.Open();
                SqlDataReader dr = cmd.ExecuteReader();

                while (dr.Read())
                {
                    projects.Add(new Projects
                    {
                        ProjectID = Convert.ToInt32(dr["ProjectID"]),
                        ProjectName = dr["ProjectName"].ToString()
                    });
                }
            }

            return projects;
        }

        public List<Tasks> GetTasksByProject(int projectId)
        {
            List<Tasks> tasks = new List<Tasks>();

            using (SqlConnection con = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand($"EXEC sp_GetTasksByProject {projectId}", con))
            {
                con.Open();
                SqlDataReader dr = cmd.ExecuteReader();

                while (dr.Read())
                {
                    tasks.Add(new Tasks
                    {
                        TaskId = Convert.ToInt32(dr["TaskId"]),
                        Title = dr["Title"].ToString()
                    });
                }
            }

            return tasks;
        }
    }
}
