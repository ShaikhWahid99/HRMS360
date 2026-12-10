
using HRMS.Models;
using HRMS.Services;
using System;
using System.IO;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace HRMS.Controller.Admin
{
    public partial class EditTrainer : System.Web.UI.Page
    {
        ATrainerService service = new ATrainerService();


        // PAGE LOAD

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                int id;

                if (int.TryParse(Request.QueryString["id"], out id))
                {
                    LoadTrainer(id);
                }
                else
                {
                    Response.Redirect("ATrainers.aspx");
                }
            }
        }


        // LOAD TRAINER DATA

        private void LoadTrainer(int id)
        {
            Trainer t = service.GetTrainerById(id);

            if (t != null)
            {
                hfTrainerId.Value = t.TrainerId.ToString();

                hfProfilePicture.Value = t.ProfilePicture;

                txtFirstName.Text = t.FirstName;

                txtLastName.Text = t.LastName;

                txtPhone.Text = t.Phone;

                txtEmail.Text = t.Email;

                txtDescription.Text = t.Description;

                ddlStatus.SelectedValue = t.Status;

                // LOAD EXISTING ROLE

                if (ddlRole.Items.FindByValue(t.Role) == null)
                {
                    ddlRole.Items.Add(
                        new ListItem(t.Role, t.Role)
                    );
                }

                ddlRole.SelectedValue = t.Role;

                // DISPLAY EXISTING IMAGE

                if (!string.IsNullOrEmpty(t.ProfilePicture))
                {
                    imgTrainer.ImageUrl =
                        ResolveUrl("~/Uploads/Trainers/" + t.ProfilePicture);

                    imgTrainer.Visible = true;
                }
                else
                {
                    imgTrainer.Visible = false;
                }
            }
            else
            {
                Response.Redirect("ATrainers.aspx");
            }
        }


        // UPDATE TRAINER

        protected void btnUpdate_Click(object sender, EventArgs e)
        {
            int id;

            if (!int.TryParse(hfTrainerId.Value, out id))
            {
                lblMsg.Text = "Invalid Trainer ID.";
                return;
            }

            // KEEP OLD IMAGE

            string imageName = hfProfilePicture.Value;

            // UPLOAD NEW IMAGE IF SELECTED

            if (fuTrainerImage.HasFile)
            {
                string extension =
                    Path.GetExtension(fuTrainerImage.FileName).ToLower();

                if (extension != ".jpg" &&
                    extension != ".jpeg" &&
                    extension != ".png")
                {
                    lblMsg.Text = "Please upload JPG, JPEG or PNG image.";
                    return;
                }

                string folderPath =
                    Server.MapPath("~/Uploads/Trainers/");

                if (!Directory.Exists(folderPath))
                {
                    Directory.CreateDirectory(folderPath);
                }

                imageName = Guid.NewGuid().ToString() + extension;

                fuTrainerImage.SaveAs(
                    Path.Combine(folderPath, imageName)
                );
            }


            Trainer t = new Trainer
            {
                TrainerId = id,

                FirstName = txtFirstName.Text.Trim(),

                LastName = txtLastName.Text.Trim(),

                Phone = txtPhone.Text.Trim(),

                Role = ddlRole.SelectedValue,

                Email = txtEmail.Text.Trim(),

                Description = txtDescription.Text.Trim(),

                Status = ddlStatus.SelectedValue,

                ProfilePicture = imageName
            };


            int result = service.UpdateTrainer(t);

            if (result > 0)
            {
                Response.Redirect("ATrainers.aspx");
            }
            else
            {
                lblMsg.Text = "Unable to update Trainer.";
            }
        }


        // CANCEL BUTTON

        protected void btnCancel_Click(object sender, EventArgs e)
        {
            Response.Redirect("ATrainers.aspx");
        }
    }
}
