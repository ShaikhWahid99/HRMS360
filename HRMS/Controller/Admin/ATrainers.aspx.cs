
using HRMS.Models;
using HRMS.Services;
using System;
using System.IO;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace HRMS.Controller.Admin
{
    public partial class ATrainers : System.Web.UI.Page
    {
        ATrainerService service = new ATrainerService();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                BindTrainers();
            }
        }


        // DISPLAY TRAINERS

        private void BindTrainers()
        {
            rptTrainers.DataSource =
                service.GetTrainers(txtSearch.Text.Trim(), ddlSort.SelectedValue);

            rptTrainers.DataBind();
        }


        protected void btnSearch_Click(object sender, EventArgs e)
        {
            BindTrainers();
        }




        protected void ddlSort_SelectedIndexChanged(object sender, EventArgs e)
        {
            BindTrainers();
        }




        protected void btnAdd_Click(object sender, EventArgs e)
        {
            string imageName = "";

            if (fuTrainerImage.HasFile)
            {
                imageName = SaveTrainerImage(fuTrainerImage);
            }

            Trainer t = new Trainer
            {
                FirstName = txtFirstName.Text.Trim(),
                LastName = txtLastName.Text.Trim(),
                Phone = txtPhone.Text.Trim(),
                Role = ddlRole.SelectedValue,
                Email = txtEmail.Text.Trim(),
                Description = txtDescription.Text.Trim(),
                Status = ddlStatus.SelectedValue,
                ProfilePicture = imageName
            };

            int result = service.InsertTrainer(t);

            if (result > 0)
            {
                Response.Redirect("ATrainers.aspx");
            }
            else
            {
                lblMsg.Text = "Unable to add Trainer.";
            }
        }



        private string SaveTrainerImage(System.Web.UI.WebControls.FileUpload upload)
        {
            string folderPath = Server.MapPath("~/Uploads/Trainers/");

            if (!Directory.Exists(folderPath))
            {
                Directory.CreateDirectory(folderPath);
            }

            string extension =
                Path.GetExtension(upload.FileName).ToLower();

            if (extension != ".jpg" &&
                extension != ".jpeg" &&
                extension != ".png")
            {
                throw new Exception("Please upload JPG, JPEG or PNG image.");
            }

            string fileName = Guid.NewGuid().ToString() + extension;

            upload.SaveAs(Path.Combine(folderPath, fileName));

            return fileName;
        }


        protected void rptTrainers_ItemCommand(
            object source, RepeaterCommandEventArgs e)
        {
            int id;

            if (!int.TryParse(Convert.ToString(e.CommandArgument), out id))
            {
                lblMsg.Text = "Invalid Trainer ID.";
                return;
            }

            if (e.CommandName == "DeleteTrainer")
            {
                int result = service.DeleteTrainer(id);

                if (result > 0)
                {
                    BindTrainers();
                    lblMsg.Text = "Trainer deleted successfully.";
                }
                else
                {
                    lblMsg.Text = "Unable to delete Trainer.";
                }
            }
        }
    }
}
