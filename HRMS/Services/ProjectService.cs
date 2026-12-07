
using HRMS.Interface;
using HRMS.Models;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace HRMS.Services
{
    public class ProjectService : IProjectService
    {
        string connectionString = ConfigurationManager.ConnectionStrings["DBConn"].ConnectionString;

        private string SqlText(string value)
        {
            if (value == null)
                return "NULL";

            return "'" + value.Replace("'", "''") + "'";
        }

        private string SqlDate(DateTime? value)
        {
            if (value == null)
                return "NULL";

            return "'" + value.Value.ToString("yyyyMMdd") + "'";
        }

        // Get All Projects
        public List<Projects> GetProjects()
        {
            List<Projects> projects = new List<Projects>();

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                using (SqlCommand cmd = new SqlCommand("sp_GetProjects", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    con.Open();

                    SqlDataReader dr = cmd.ExecuteReader();

                    while (dr.Read())
                    {
                        Projects project = new Projects();

                        project.ProjectID = int.Parse(dr["ProjectID"].ToString());
                        project.ProjectName = dr["ProjectName"].ToString();
                        project.Description = dr["Description"].ToString();
                        project.Leader = dr["Leader"].ToString();
                        project.Team = dr["Team"].ToString();

                        if (dr["Deadline"] != DBNull.Value)
                            project.Deadline = DateTime.Parse(dr["Deadline"].ToString());
                        else
                            project.Deadline = null;

                        project.Priority = dr["Priority"].ToString();
                        project.Status = dr["Status"].ToString();
                        project.CompletedTasks = int.Parse(dr["CompletedTasks"].ToString());
                        project.TotalTasks = int.Parse(dr["TotalTasks"].ToString());

                        projects.Add(project);
                    }
                }
            }

            return projects;
        }

        // Insert Project
        public void InsertProject(Projects project)
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = $@"EXEC sp_InsertProject
                    {SqlText(project.ProjectName)},
                    {SqlText(project.Description)},
                    {SqlText(project.Leader)},
                    {SqlText(project.Team)},
                    {SqlDate(project.Deadline)},
                    {SqlText(project.Priority)},
                    {SqlText(project.Status)},
                    {project.CompletedTasks},
                    {project.TotalTasks}";

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    con.Open();
                    cmd.ExecuteNonQuery();
                }
            }
        }

        // Update Project
        public void UpdateProject(Projects project)
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = $@"EXEC sp_UpdateProject
                    {project.ProjectID},
                    {SqlText(project.ProjectName)},
                    {SqlText(project.Description)},
                    {SqlText(project.Leader)},
                    {SqlText(project.Team)},
                    {SqlDate(project.Deadline)},
                    {SqlText(project.Priority)},
                    {SqlText(project.Status)},
                    {project.CompletedTasks},
                    {project.TotalTasks}";

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    con.Open();
                    cmd.ExecuteNonQuery();
                }
            }
        }

        // Delete Project
        public void DeleteProject(int projectID)
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = $"EXEC sp_DeleteProject {projectID}";

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    con.Open();
                    cmd.ExecuteNonQuery();
                }
            }
        }
    }
}
