using System;
using System.Web.UI;
using System.Web.UI.WebControls;
using HRMS.Interface;
using HRMS.Services;
using UserModel = HRMS.Models.User;
using DeptModel = HRMS.Models.Department;
using DesigModel = HRMS.Models.Designation;
using BankModel = HRMS.Models.BankDetail;
using FamilyModel = HRMS.Models.FamilyDetail;
using EducationModel = HRMS.Models.EducationDetail;
using ExperienceModel = HRMS.Models.ExperienceDetail;
using System.Collections.Generic;

namespace HRMS.Controller.Admin
{
    public partial class EmployeeDetails : System.Web.UI.Page
    {
        IUserService service = new UserService();
        IEmployeeDetailService detailService = new EmployeeDetailService();

        protected void Page_Load(object sender, EventArgs e)
        {
            // 1. Must be logged in
            if (Session["UserName"] == null || Session["RoleName"] == null)
            {
                Response.Redirect("~/Controller/AuthController.aspx");
                return;
            }

            // 2. Only Admin and Employee can open this page (checked on every request)
            string role = Session["RoleName"].ToString();
            if (role != "Admin" && role != "Employee")
            {
                Response.Redirect("~/Controller/Manager/ManagerDash.aspx");
                return;
            }

            if (!IsPostBack)
            {
                // ... keep the rest exactly as it is

                if (!IsPostBack)
                {
                    int id = GetLoggedInUserId();
                    if (id == 0)
                    {
                        Response.Redirect("~/Controller/AuthController.aspx");
                        return;
                    }

                    LoadDropdowns();
                    LoadEmployee(id);
                    LoadBank(id);
                    LoadFamily(id);
                    LoadEducation(id);
                    LoadExperience(id);
                }
            }
        }

        // UserId of the person who is logged in (found from the email in the session)
        private int GetLoggedInUserId()
        {
            string email = Session["UserName"].ToString();
            return service.GetUserIdByEmail(email);
        }

        // Fill the Department and Designation dropdowns
        private void LoadDropdowns()
        {
            ddlDepartment.Items.Clear();
            ddlDepartment.Items.Add(new ListItem("Select", ""));
            foreach (DeptModel d in service.GetDepartmentList())
            {
                ddlDepartment.Items.Add(new ListItem(d.Name, d.DepartmentId.ToString()));
            }

            ddlDesignation.Items.Clear();
            ddlDesignation.Items.Add(new ListItem("Select", ""));
            foreach (DesigModel g in service.GetDesignationList())
            {
                ddlDesignation.Items.Add(new ListItem(g.Name, g.DesignationId.ToString()));
            }
        }

        // Fill the profile card, basic info, about and the edit modal
        private void LoadEmployee(int id)
        {
            UserModel user = service.GetUserById(id);
            if (user == null)
            {
                Response.Redirect("~/Controller/AuthController.aspx");
                return;
            }

            // Profile card
            lblName.Text = user.FirstName + " " + user.LastName;
            // Profile picture: the DB stores a path like Content/uploads/photo.jpg
            string pic = user.ProfilePicture;
            if (string.IsNullOrEmpty(pic) || pic.Trim().ToLower() == "nill")
            {
                imgProfile.ImageUrl = "~/Controller/assets/img/users/user-13.jpg";   // default picture
            }
            else
            {
                // spaces in file names must be %20 in a web address
                imgProfile.ImageUrl = "~/" + pic.Replace("\\", "/").Replace(" ", "%20");
            }
            lblDesignation.Text = string.IsNullOrEmpty(user.DesignationName) ? "-" : user.DesignationName;
            lblEmpId.Text = "EMP-" + user.UserId.ToString("0000");
            lblDepartment.Text = string.IsNullOrEmpty(user.DepartmentName) ? "-" : user.DepartmentName;
            lblJoinDate.Text = user.DateOfJoining.ToString("d MMM yyyy");
            lblReportingManager.Text = string.IsNullOrEmpty(user.ReportingManager) ? "-" : user.ReportingManager;

            // Basic information
            lblPhone.Text = user.PhoneNumber;
            lblEmail.Text = user.Email;
            lblGender.Text = user.Gender;
            lblBirthday.Text = user.DateOfBirth.ToString("d MMM yyyy");
            lblAddress.Text = user.Address;

            // About
            lblAbout.Text = user.AboutEmployee;

            // Edit modal
            lblEmpIdModal.Text = "Employee ID : EMP-" + user.UserId.ToString("0000");
            txtFirstName.Text = user.FirstName;
            txtLastName.Text = user.LastName;
            txtEmail.Text = user.Email;
            txtPhone.Text = user.PhoneNumber;
            txtJoinDate.Text = user.DateOfJoining.ToString("yyyy-MM-dd");
            txtBirthDate.Text = user.DateOfBirth.ToString("yyyy-MM-dd");
            txtAddress.Text = user.Address;
            txtAbout.Text = user.AboutEmployee;

            ddlGender.SelectedIndex = 0;
            if (ddlGender.Items.FindByValue(user.Gender) != null)
                ddlGender.SelectedValue = user.Gender;

            ddlDepartment.SelectedValue = user.DepartmentId.HasValue ? user.DepartmentId.Value.ToString() : "";
            ddlDesignation.SelectedValue = user.DesignationId.HasValue ? user.DesignationId.Value.ToString() : "";
        }

        // Save button in the Edit Employee modal
        protected void btnSave_Click(object sender, EventArgs e)
        {
            // always take the id from the session, never from the page
            int id = GetLoggedInUserId();
            if (id == 0)
            {
                Response.Redirect("~/Controller/AuthController.aspx");
                return;
            }

            string firstName = txtFirstName.Text.Trim();
            string lastName = txtLastName.Text.Trim();
            string email = txtEmail.Text.Trim();
            string phone = txtPhone.Text.Trim();

            if (firstName == "" || email == "" || phone == "")
            {
                ShowMessage("First name, email and phone are required.", false);
                return;
            }

            DateTime joinDate;
            if (!DateTime.TryParse(txtJoinDate.Text, out joinDate))
            {
                ShowMessage("Please enter a valid joining date.", false);
                return;
            }

            DateTime birthDate;
            if (!DateTime.TryParse(txtBirthDate.Text, out birthDate))
            {
                ShowMessage("Please enter a valid birth date.", false);
                return;
            }

            if (service.EmailExists(email, id))
            {
                ShowMessage("Another employee already uses this email.", false);
                return;
            }

            UserModel user = new UserModel();
            user.UserId = id;
            user.FirstName = firstName;
            user.LastName = lastName;
            user.Email = email;
            user.PhoneNumber = phone;
            user.DateOfJoining = joinDate;
            user.DateOfBirth = birthDate;
            user.Gender = ddlGender.SelectedValue;
            user.Address = txtAddress.Text.Trim();
            user.AboutEmployee = txtAbout.Text.Trim();

            if (ddlDepartment.SelectedValue != "")
                user.DepartmentId = Convert.ToInt32(ddlDepartment.SelectedValue);
            if (ddlDesignation.SelectedValue != "")
                user.DesignationId = Convert.ToInt32(ddlDesignation.SelectedValue);

            user.ModifiedBy = Session["UserName"].ToString();

            service.UpdateUser(user);

            // the email may have changed, so keep the session in sync
            Session["UserName"] = email;

            LoadEmployee(id);
            ShowMessage("Your details were updated successfully.", true);
        }


        // ---------- BANK ----------
        private void LoadBank(int id)
        {
            List<BankModel> list = detailService.GetBankList(id);
            rptBank.DataSource = list;
            rptBank.DataBind();
            lblBankEmpty.Visible = (list.Count == 0);

            // Edit modal shows the newest record (first in the list)
            if (list.Count == 0)
            {
                txtEditBankId.Text = "";
                txtEditBankName.Text = "";
                txtEditAccountNo.Text = "";
                txtEditIfsc.Text = "";
                txtEditBranch.Text = "";
            }
            else
            {
                BankModel last = list[0];
                txtEditBankId.Text = last.BankDetailId.ToString();
                txtEditBankName.Text = last.BankName;
                txtEditAccountNo.Text = last.AccountNumber;
                txtEditIfsc.Text = last.IFSCCode;
                txtEditBranch.Text = last.BranchName;
            }
        }

        // Add modal: + icon
        protected void btnSaveBank_Click(object sender, EventArgs e)
        {
            int id = GetLoggedInUserId();

            if (txtBankName.Text.Trim() == "" || txtAccountNo.Text.Trim() == "" ||
                txtIfsc.Text.Trim() == "" || txtBranch.Text.Trim() == "")
            {
                ShowMessage("Please fill all the bank details.", false);
                return;
            }

            BankModel bank = new BankModel();
            bank.UserId = id;
            bank.BankName = txtBankName.Text.Trim();
            bank.AccountNumber = txtAccountNo.Text.Trim();
            bank.IFSCCode = txtIfsc.Text.Trim();
            bank.BranchName = txtBranch.Text.Trim();

            detailService.AddBank(bank);

            txtBankName.Text = "";
            txtAccountNo.Text = "";
            txtIfsc.Text = "";
            txtBranch.Text = "";

            LoadBank(id);
            ShowMessage("Bank details added successfully.", true);
        }

        // Edit modal: edit icon
        protected void btnUpdateBank_Click(object sender, EventArgs e)
        {
            int id = GetLoggedInUserId();

            int bankId;
            if (!int.TryParse(txtEditBankId.Text, out bankId))
            {
                ShowMessage("There is no bank record to edit. Click + to add one.", false);
                return;
            }

            if (txtEditBankName.Text.Trim() == "" || txtEditAccountNo.Text.Trim() == "" ||
                txtEditIfsc.Text.Trim() == "" || txtEditBranch.Text.Trim() == "")
            {
                ShowMessage("Please fill all the bank details.", false);
                return;
            }

            BankModel bank = new BankModel();
            bank.BankDetailId = bankId;
            bank.UserId = id;
            bank.BankName = txtEditBankName.Text.Trim();
            bank.AccountNumber = txtEditAccountNo.Text.Trim();
            bank.IFSCCode = txtEditIfsc.Text.Trim();
            bank.BranchName = txtEditBranch.Text.Trim();

            detailService.UpdateBank(bank);

            LoadBank(id);
            ShowMessage("Bank details updated successfully.", true);
        }

        // ---------- FAMILY ----------
        private void LoadFamily(int id)
        {
            List<FamilyModel> list = detailService.GetFamily(id);
            rptFamily.DataSource = list;
            rptFamily.DataBind();
            lblFamilyEmpty.Visible = (list.Count == 0);

            // Edit modal shows the newest record (first in the list)
            if (list.Count == 0)
            {
                txtEditFamId.Text = "";
                txtEditFamName.Text = "";
                txtEditFamRelation.Text = "";
                txtEditFamPhone.Text = "";
                txtEditFamDob.Text = "";
            }
            else
            {
                FamilyModel last = list[0];
                txtEditFamId.Text = last.FamilyDetailId.ToString();
                txtEditFamName.Text = last.Name;
                txtEditFamRelation.Text = last.Relation;
                txtEditFamPhone.Text = last.phone;
                txtEditFamDob.Text = last.DateOfBirth.ToString("yyyy-MM-dd");
            }
        }

        protected void btnSaveFamily_Click(object sender, EventArgs e)
        {
            int id = GetLoggedInUserId();

            if (txtFamName.Text.Trim() == "" || txtFamRelation.Text.Trim() == "" || txtFamPhone.Text.Trim() == "")
            {
                ShowMessage("Name, relationship and phone are required.", false);
                return;
            }

            DateTime dob;
            if (!DateTime.TryParse(txtFamDob.Text, out dob))
            {
                ShowMessage("Please enter a valid date of birth.", false);
                return;
            }

            FamilyModel family = new FamilyModel();
            family.UserId = id;
            family.Name = txtFamName.Text.Trim();
            family.Relation = txtFamRelation.Text.Trim();
            family.phone = txtFamPhone.Text.Trim();
            family.DateOfBirth = dob;

            detailService.AddFamily(family);

            txtFamName.Text = "";
            txtFamRelation.Text = "";
            txtFamPhone.Text = "";
            txtFamDob.Text = "";

            LoadFamily(id);
            ShowMessage("Family member added successfully.", true);
        }

        // ---------- EDUCATION ----------
        private void LoadEducation(int id)
        {
            List<EducationModel> list = detailService.GetEducation(id);
            rptEducation.DataSource = list;
            rptEducation.DataBind();
            lblEducationEmpty.Visible = (list.Count == 0);

            if (list.Count == 0)
            {
                txtEditEduId.Text = "";
                txtEditInstitution.Text = "";
                txtEditCourse.Text = "";
                txtEditEduStart.Text = "";
                txtEditEduEnd.Text = "";
            }
            else
            {
                EducationModel last = list[0];
                txtEditEduId.Text = last.EducationDetailsId.ToString();
                txtEditInstitution.Text = last.UniversityName;
                txtEditCourse.Text = last.EducationType;
                txtEditEduStart.Text = last.startdate.HasValue ? last.startdate.Value.ToString("yyyy-MM-dd") : "";
                txtEditEduEnd.Text = last.enddate.HasValue ? last.enddate.Value.ToString("yyyy-MM-dd") : "";
            }
        }

        protected void btnSaveEducation_Click(object sender, EventArgs e)
        {
            int id = GetLoggedInUserId();

            if (txtInstitution.Text.Trim() == "" || txtCourse.Text.Trim() == "")
            {
                ShowMessage("Institution name and course are required.", false);
                return;
            }

            EducationModel education = new EducationModel();
            education.UserId = id;
            education.UniversityName = txtInstitution.Text.Trim();
            education.EducationType = txtCourse.Text.Trim();

            // dates are optional
            if (txtEduStart.Text != "")
            {
                DateTime start;
                if (!DateTime.TryParse(txtEduStart.Text, out start))
                {
                    ShowMessage("Please enter a valid start date.", false);
                    return;
                }
                education.startdate = start;
            }

            if (txtEduEnd.Text != "")
            {
                DateTime end;
                if (!DateTime.TryParse(txtEduEnd.Text, out end))
                {
                    ShowMessage("Please enter a valid end date.", false);
                    return;
                }
                education.enddate = end;
            }

            if (education.startdate.HasValue && education.enddate.HasValue &&
                education.enddate.Value < education.startdate.Value)
            {
                ShowMessage("End date cannot be before start date.", false);
                return;
            }

            detailService.AddEducation(education);

            txtInstitution.Text = "";
            txtCourse.Text = "";
            txtEduStart.Text = "";
            txtEduEnd.Text = "";

            LoadEducation(id);
            ShowMessage("Education added successfully.", true);
        }

        // ---------- EXPERIENCE ----------
        private void LoadExperience(int id)
        {
            List<ExperienceModel> list = detailService.GetExperience(id);
            rptExperience.DataSource = list;
            rptExperience.DataBind();
            lblExperienceEmpty.Visible = (list.Count == 0);

            if (list.Count == 0)
            {
                txtEditExpId.Text = "";
                txtEditExpCompany.Text = "";
                txtEditExpDesignation.Text = "";
                txtEditExpFrom.Text = "";
                txtEditExpTo.Text = "";
            }
            else
            {
                ExperienceModel last = list[0];
                txtEditExpId.Text = last.ExperienceId.ToString();
                txtEditExpCompany.Text = last.CompanyName;
                txtEditExpDesignation.Text = last.DesignationName;
                txtEditExpFrom.Text = last.FromDate.ToString("yyyy-MM-dd");
                txtEditExpTo.Text = last.ToDate.ToString("yyyy-MM-dd");
            }
        }

        protected void btnSaveExperience_Click(object sender, EventArgs e)
        {
            int id = GetLoggedInUserId();

            if (txtExpCompany.Text.Trim() == "" || txtExpDesignation.Text.Trim() == "")
            {
                ShowMessage("Company name and designation are required.", false);
                return;
            }

            DateTime from;
            if (!DateTime.TryParse(txtExpFrom.Text, out from))
            {
                ShowMessage("Please enter a valid start date.", false);
                return;
            }

            DateTime to;
            if (!DateTime.TryParse(txtExpTo.Text, out to))
            {
                ShowMessage("Please enter a valid end date.", false);
                return;
            }

            if (to < from)
            {
                ShowMessage("End date cannot be before start date.", false);
                return;
            }

            ExperienceModel experience = new ExperienceModel();
            experience.UserId = id;
            experience.CompanyName = txtExpCompany.Text.Trim();
            experience.DesignationName = txtExpDesignation.Text.Trim();
            experience.FromDate = from;
            experience.ToDate = to;

            detailService.AddExperience(experience);

            txtExpCompany.Text = "";
            txtExpDesignation.Text = "";
            txtExpFrom.Text = "";
            txtExpTo.Text = "";

            LoadExperience(id);
            ShowMessage("Experience added successfully.", true);
        }




        // Family: edit icon
        protected void btnUpdateFamily_Click(object sender, EventArgs e)
        {
            int id = GetLoggedInUserId();

            int familyId;
            if (!int.TryParse(txtEditFamId.Text, out familyId))
            {
                ShowMessage("There is no family record to edit. Click + to add one.", false);
                return;
            }

            if (txtEditFamName.Text.Trim() == "" || txtEditFamRelation.Text.Trim() == "" || txtEditFamPhone.Text.Trim() == "")
            {
                ShowMessage("Name, relationship and phone are required.", false);
                return;
            }

            DateTime dob;
            if (!DateTime.TryParse(txtEditFamDob.Text, out dob))
            {
                ShowMessage("Please enter a valid date of birth.", false);
                return;
            }

            FamilyModel family = new FamilyModel();
            family.FamilyDetailId = familyId;
            family.UserId = id;
            family.Name = txtEditFamName.Text.Trim();
            family.Relation = txtEditFamRelation.Text.Trim();
            family.phone = txtEditFamPhone.Text.Trim();
            family.DateOfBirth = dob;

            detailService.UpdateFamily(family);

            LoadFamily(id);
            ShowMessage("Family member updated successfully.", true);
        }

        // Education: edit icon
        protected void btnUpdateEducation_Click(object sender, EventArgs e)
        {
            int id = GetLoggedInUserId();

            int eduId;
            if (!int.TryParse(txtEditEduId.Text, out eduId))
            {
                ShowMessage("There is no education record to edit. Click + to add one.", false);
                return;
            }

            if (txtEditInstitution.Text.Trim() == "" || txtEditCourse.Text.Trim() == "")
            {
                ShowMessage("Institution name and course are required.", false);
                return;
            }

            EducationModel education = new EducationModel();
            education.EducationDetailsId = eduId;
            education.UserId = id;
            education.UniversityName = txtEditInstitution.Text.Trim();
            education.EducationType = txtEditCourse.Text.Trim();

            // dates are optional
            if (txtEditEduStart.Text != "")
            {
                DateTime start;
                if (!DateTime.TryParse(txtEditEduStart.Text, out start))
                {
                    ShowMessage("Please enter a valid start date.", false);
                    return;
                }
                education.startdate = start;
            }

            if (txtEditEduEnd.Text != "")
            {
                DateTime end;
                if (!DateTime.TryParse(txtEditEduEnd.Text, out end))
                {
                    ShowMessage("Please enter a valid end date.", false);
                    return;
                }
                education.enddate = end;
            }

            if (education.startdate.HasValue && education.enddate.HasValue &&
                education.enddate.Value < education.startdate.Value)
            {
                ShowMessage("End date cannot be before start date.", false);
                return;
            }

            detailService.UpdateEducation(education);

            LoadEducation(id);
            ShowMessage("Education updated successfully.", true);
        }

        // Experience: edit icon
        protected void btnUpdateExperience_Click(object sender, EventArgs e)
        {
            int id = GetLoggedInUserId();

            int expId;
            if (!int.TryParse(txtEditExpId.Text, out expId))
            {
                ShowMessage("There is no experience record to edit. Click + to add one.", false);
                return;
            }

            if (txtEditExpCompany.Text.Trim() == "" || txtEditExpDesignation.Text.Trim() == "")
            {
                ShowMessage("Company name and designation are required.", false);
                return;
            }

            DateTime from;
            if (!DateTime.TryParse(txtEditExpFrom.Text, out from))
            {
                ShowMessage("Please enter a valid start date.", false);
                return;
            }

            DateTime to;
            if (!DateTime.TryParse(txtEditExpTo.Text, out to))
            {
                ShowMessage("Please enter a valid end date.", false);
                return;
            }

            if (to < from)
            {
                ShowMessage("End date cannot be before start date.", false);
                return;
            }

            ExperienceModel experience = new ExperienceModel();
            experience.ExperienceId = expId;
            experience.UserId = id;
            experience.CompanyName = txtEditExpCompany.Text.Trim();
            experience.DesignationName = txtEditExpDesignation.Text.Trim();
            experience.FromDate = from;
            experience.ToDate = to;

            detailService.UpdateExperience(experience);

            LoadExperience(id);
            ShowMessage("Experience updated successfully.", true);
        }

        private void ShowMessage(string text, bool success)
        {
            lblMessage.Text = text;
            lblMessage.CssClass = success ? "alert alert-success d-block" : "alert alert-danger d-block";
            lblMessage.Visible = true;
        }
    }
}