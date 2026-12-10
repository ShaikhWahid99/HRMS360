<%@ Page Title="" Language="C#" MasterPageFile="~/Controller/Admin.Master" AutoEventWireup="true" CodeBehind="AFileUpload.aspx.cs" Inherits="HRMS.Controller.Admin.AFileUpload" %>



<asp:Content ID="Content1"
    ContentPlaceHolderID="head"
    runat="server">

    <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.3.3/dist/css/bootstrap.min.css"
        rel="stylesheet" />

    <link href="https://cdnjs.cloudflare.com/ajax/libs/font-awesome/6.5.0/css/all.min.css"
        rel="stylesheet" />

    <style type="text/css">

        .fileupload-page {
            background: #f8f9fa;
            font-family: Arial, sans-serif;
            color: #344054;
            padding-bottom: 30px;
            min-height: 100vh;
        }

        .page-title {
            font-size: 28px;
            font-weight: 600;
            margin: 25px 0 5px 28px;
        }

        .breadcrumb-text {
            margin-left: 30px;
            color: #777;
            margin-bottom: 55px;
        }

        .upload-card {
            background: white;
            margin: 0 28px;
            border: 1px solid #e5e5e5;
            border-radius: 7px;
            box-shadow: 0 2px 5px rgba(0,0,0,0.05);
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
            color: #777;
            font-size: 16px;
        }

        .upload-body .form-control {
            height: 47px;
            border-radius: 6px;
            font-size: 16px;
        }

        .upload-row {
            margin-top: 18px;
            display: flex;
            align-items: center;
            gap: 15px;
        }

        .document-title {
            width: 42%;
        }

        .document-file {
            width: 42%;
        }

        .add-btn {
            background: #f36b21;
            color: white;
            border: none;
            border-radius: 6px;
            width: 38px;
            height: 36px;
            cursor: pointer;
        }

        .delete-btn {
            background: transparent;
            border: none;
            color: #222;
            font-size: 19px;
            cursor: pointer;
            width: 35px;
        }

        .add-btn:hover,
        .save-btn:hover {
            background: #dc5716;
            color: white;
        }

        .save-btn {
            background: #f36b21;
            color: white;
            border: none;
            padding: 13px 25px;
            border-radius: 6px;
            font-size: 16px;
            margin-top: 25px;
        }

        .message {
            display: block;
            margin-top: 15px;
            font-weight: 600;
        }

        @media(max-width: 768px) {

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
        }

    </style>

    <script type="text/javascript">

        function addDocument() {

            var container =
                document.getElementById("documentContainer");

            var row = document.createElement("div");

            row.className = "upload-row";

            row.innerHTML = `
                <input type="text"
                       name="documentTitle"
                       class="form-control document-title"
                       placeholder="Document Name"
                       required />

                <input type="file"
                       name="documents"
                       class="form-control document-file"
                       required />

                <button type="button"
                        class="add-btn"
                        onclick="addDocument()">
                    <i class="fa fa-plus"></i>
                </button>

                <button type="button"
                        class="delete-btn"
                        onclick="deleteDocument(this)">
                    <i class="fa fa-trash"></i>
                </button>
            `;

            container.appendChild(row);
        }

        function deleteDocument(button) {

            var container =
                document.getElementById("documentContainer");

            var rows =
                container.getElementsByClassName("upload-row");

            if (rows.length > 1) {
                button.parentElement.remove();
            }
            else {
                alert("At least one document row is required.");
            }
        }

    </script>

</asp:Content>


<asp:Content ID="Content2"
    ContentPlaceHolderID="ContentPlaceHolder1"
    runat="server">

    <div class="fileupload-page">

        <h2 class="page-title">
            Admin FileUpload
        </h2>

        <div class="breadcrumb-text">
            <i class="fa fa-home"></i>
            &nbsp; / &nbsp; Admin
            &nbsp; / &nbsp; Admin FileUpload
        </div>

        <div class="upload-card">

            <div class="card-heading">
                Admin FileUpload
            </div>

            <div class="upload-body">
<div class="mb-3">

    <label class="form-label">
        User Email ID
    </label>

    <asp:DropDownList ID="ddlUser"
        runat="server"
        CssClass="form-control">

        <asp:ListItem Text="-- Select User Email --"
            Value="0">
        </asp:ListItem>

    </asp:DropDownList>

</div>

                <div id="documentContainer">

                    <div class="upload-row">

                        <input type="text"
                            name="documentTitle"
                            class="form-control document-title"
                            placeholder="Document Name"
                            required />

                        <input type="file"
                            name="documents"
                            class="form-control document-file"
                            required />

                        <button type="button"
                            class="add-btn"
                            onclick="addDocument()">

                            <i class="fa fa-plus"></i>

                        </button>

                        <button type="button"
                            class="delete-btn"
                            onclick="deleteDocument(this)">

                            <i class="fa fa-trash"></i>

                        </button>

                    </div>

                </div>

                <asp:Button ID="btnSave"
                    runat="server"
                    Text="Save"
                    CssClass="save-btn"
                    OnClick="btnSave_Click" />

                <asp:Label ID="lblMessage"
                    runat="server"
                    CssClass="message">
                </asp:Label>

            </div>

        </div>

    </div>

</asp:Content>

