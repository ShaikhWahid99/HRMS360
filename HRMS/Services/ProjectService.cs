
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
        string connectionString =
            ConfigurationManager.ConnectionStrings["DBConn"].ConnectionString;

        private string SqlText(string value)
        {
            if (value == null) return "NULL";
            return "'" + value.Replace("'", "''") + "'";
        }

        private string SqlDate(DateTime? value)
        {
            if (value == null) return "NULL";
            return "'" + value.Value.ToString("yyyyMMdd") + "'";
        }

        public List<string> GetTeamMembers()
        {
            List<string> members = new List<string>();

            using (SqlConnection con = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand(
                "SELECT FirstName + ' ' + LastName AS FullName FROM [User] ORDER BY FirstName", con))
            {
                con.Open();
                SqlDataReader dr = cmd.ExecuteReader();

                while (dr.Read())
                {
                    members.Add(dr["FullName"].ToString());
                }
            }

            return members;
        }

        // Get employee names and profile pictures
        private List<ProjectTeamMember> GetTeamMembersWithPictures()
        {
            List<ProjectTeamMember> members = new List<ProjectTeamMember>();

            using (SqlConnection con = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand(
                @"SELECT UserId,
                         FirstName + ' ' + LastName AS FullName,
                         ProfilePicture
                  FROM [User]
                  ORDER BY FirstName", con))
            {
                con.Open();

                SqlDataReader dr = cmd.ExecuteReader();

                while (dr.Read())
                {
                    ProjectTeamMember member = new ProjectTeamMember();

                    member.UserId = Convert.ToInt32(dr["UserId"]);
                    member.FullName = dr["FullName"].ToString();

                    member.ProfilePicture = dr["ProfilePicture"] == DBNull.Value
                        ? ""
                        : dr["ProfilePicture"].ToString();

                    members.Add(member);
                }
            }

            return members;
        }

        public List<Projects> GetProjects()
        {
            List<Projects> projects = new List<Projects>();

            using (SqlConnection con = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand("sp_GetProjects", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                con.Open();

                SqlDataReader dr = cmd.ExecuteReader();

                while (dr.Read())
                {
                    Projects project = new Projects();

                    project.ProjectID = Convert.ToInt32(dr["ProjectID"]);
                    project.ProjectName = dr["ProjectName"].ToString();
                    project.Description = dr["Description"].ToString();
                    project.Leader = dr["Leader"].ToString();
                    project.Team = dr["Team"].ToString();

                    project.Deadline = dr["Deadline"] == DBNull.Value
                        ? (DateTime?)null
                        : Convert.ToDateTime(dr["Deadline"]);

                    project.Priority = dr["Priority"].ToString();
                    project.Status = dr["Status"].ToString();
                    project.CompletedTasks = Convert.ToInt32(dr["CompletedTasks"]);
                    project.TotalTasks = Convert.ToInt32(dr["TotalTasks"]);

                    projects.Add(project);
                }
            }

            // Load employee pictures once
            List<ProjectTeamMember> allMembers = GetTeamMembersWithPictures();

            // Assign selected members to each project
            foreach (Projects project in projects)
            {
                project.TeamMembers = new List<ProjectTeamMember>();

                string[] selectedNames = (project.Team ?? "").Split(',');

                foreach (string name in selectedNames)
                {
                    string selectedName = name.Trim();

                    if (selectedName == "")
                        continue;

                    foreach (ProjectTeamMember member in allMembers)
                    {
                        if (member.FullName.Equals(
                            selectedName,
                            StringComparison.OrdinalIgnoreCase))
                        {
                            project.TeamMembers.Add(member);
                            break;
                        }
                    }
                }
            }

            return projects;
        }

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

        public void DeleteProject(int projectID)
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand(
                $"EXEC sp_DeleteProject {projectID}", con))
            {
                con.Open();
                cmd.ExecuteNonQuery();
            }
        }
    }
}


