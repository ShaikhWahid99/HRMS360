
<%@ Page Title="" Language="C#" MasterPageFile="~/Controller/User.Master" AutoEventWireup="true" CodeBehind="EmployeeFileUpload.aspx.cs" Inherits="HRMS.Controller.Employee.EmployeeFileUpload" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">

<style type="text/css">

    .fileupload-page {
        background: #f8f9fa;
        font-family: Arial, sans-serif;
        color: #344054;
        min-height: 100vh;
        width: 100%;
        padding: 20px 0 30px;
    }

    .page-title {
        font-size: 28px;
        font-weight: 600;
        margin: 5px 0;
    }

    .breadcrumb-text {
        color: #777;
        margin-bottom: 55px;
        font-size: 14px;
    }

    .upload-card {
        background: white;
        margin-bottom: 25px;
        border: 1px solid #e5e5e5;
        border-radius: 7px;
        box-shadow: 0 2px 5px rgba(0,0,0,0.05);
        width: 100%;
    }

    .card-heading {
        padding: 20px 25px;
        font-size: 20px;
        font-weight: 600;
        border-bottom: 1px solid #eee;
    }

    .upload-body {
        padding: 75px 40px 25px;
    }

    .form-label {
        display: block;
        color: #777;
        font-size: 16px;
        margin-bottom: 6px;
    }

    .form-control-custom {
        width: 100%;
        height: 47px;
        border: 1px solid #ddd;
        border-radius: 6px;
        padding: 10px 12px;
        font-size: 16px;
        box-sizing: border-box;
    }

    .upload-row {
        margin-top: 18px;
        display: flex;
        align-items: center;
        gap: 15px;
        width: 100%;
    }

    .document-title {
        width: 42%;
    }

    .document-file {
        width: 42%;
        height: 47px;
        border: 1px solid #ddd;
        border-radius: 6px;
        padding: 7px;
        box-sizing: border-box;
        font-size: 15px;
    }

    .add-btn {
        background: #f36b21;
        color: white;
        border: none;
        border-radius: 6px;
        width: 38px;
        height: 36px;
        font-size: 22px;
        cursor: pointer;
    }

    .delete-btn {
        background: transparent;
        border: none;
        color: #222;
        font-size: 20px;
        cursor: pointer;
        width: 35px;
    }

    .save-btn {
        background: #f36b21;
        color: white;
        border: none;
        padding: 13px 25px;
        border-radius: 6px;
        font-size: 16px;
        margin-top: 25px;
        cursor: pointer;
    }

    .add-btn:hover,
    .save-btn:hover {
        background: #dc5716;
        color: white;
    }

    .message {
        display: block;
        margin-top: 15px;
        font-weight: 600;
    }

    .file-grid {
        width: 100%;
        border-collapse: collapse;
        margin-top: 10px;
    }

    .file-grid th {
        background: #f8f9fa;
        padding: 13px;
        text-align: left;
        border: 1px solid #eee;
    }

    .file-grid td {
        padding: 13px;
        border: 1px solid #eee;
    }

    @media(max-width:768px) {

        .upload-body {
            padding: 30px 15px;
        }

        .upload-row {
            flex-wrap: wrap;
        }

        .document-title,
        .document-file {
            width: 100%;
        }

        .breadcrumb-text {
            margin-bottom: 25px;
        }
    }

</style>

</asp:Content>


<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

<div class="fileupload-page">

    <div class="container-fluid">

        <h3 class="page-title">File Upload</h3>

        <div class="breadcrumb-text">
            Employee / File Upload
        </div>

        <!-- Upload Card -->
        <div class="upload-card">

            <div class="card-heading">
                File Upload
            </div>

            <div class="upload-body">

                <label class="form-label">User Email</label>

                <asp:TextBox
                    ID="txtEmail"
                    runat="server"
                    ReadOnly="true"
                    CssClass="form-control-custom">
                </asp:TextBox>

                <!-- Dynamic Document Upload Rows -->

                <div id="documentContainer">

                    <div class="upload-row">

                        <input type="text"
                               name="documentTitles[]"
                               class="form-control document-title"
                               placeholder="Document Title" />

                        <input type="file"
                               name="documents[]"
                               class="form-control document-file" />

                        <button type="button"
                                class="add-btn"
                                onclick="hrmsAddUploadRow()">
                            +
                        </button>

                       <button type="button"
        class="delete-btn"
        onclick="hrmsRemoveUploadRow(this)">
    <i class="fa fa-trash"></i>
</button>

                    </div>

                </div>

                <!-- Save Button -->

                <asp:Button
                    ID="btnSave"
                    runat="server"
                    Text="Save"
                    CssClass="save-btn"

                    OnClick="btnSave_Click" />
                <br />


                <a href="EmployeeFileList.aspx"
   style="color:#f36b21; font-weight:600;">
    View My Uploaded Files
</a>

                <asp:Label
                    ID="lblMessage"
                    runat="server"
                    CssClass="message">
                </asp:Label>

            </div>

        </div>


        

    </div>

</div>



<script type="text/javascript">

function hrmsAddUploadRow() {

    var container = document.getElementById("documentContainer");

    if (!container) {
        return;
    }

    var row = document.createElement("div");
    row.className = "upload-row";

    row.innerHTML =
        '<input type="text" name="documentTitles[]" ' +
        'class="form-control document-title" placeholder="Document Title" />' +

        '<input type="file" name="documents[]" ' +
        'class="form-control document-file" />' +

        '<button type="button" class="add-btn" onclick="hrmsAddUploadRow()">+</button>' +

        '<button type="button" class="delete-btn" onclick="hrmsRemoveUploadRow(this)">' +
        '<i class="fa fa-trash"></i></button>';

    container.appendChild(row);
}
/**
 * @param {HTMLButtonElement} button
 */


function hrmsRemoveUploadRow(button) {

    var container = document.getElementById("documentContainer");

    if (!container) {
        return;
    }

    if (container.children.length > 1) {
        button.parentElement.remove();
    }
    else {
        alert("At least one document row is required.");
    }
}

</script>

</asp:Content>
