
<%@ Page Title="Add Training" Language="C#"
    MasterPageFile="~/Controller/Admin.Master"
    AutoEventWireup="true"
    CodeBehind="AddTraining.aspx.cs"
    Inherits="HRMS.Controller.Admin.AddTraining" %>

<asp:Content ID="Content1"
    ContentPlaceHolderID="head"
    runat="server">

    <style type="text/css">

        body {
            background: #f8f9fa;
            font-family: Arial, sans-serif;
        }

        .main-container {
            margin: 28px;
        }

        .page-heading {
            color: #30394a;
            font-size: 28px;
            font-weight: bold;
            margin-bottom: 25px;
        }

        .training-card {
            background: white;
            border: 1px solid #e5e5e5;
            border-radius: 5px;
            box-shadow: 0 1px 4px #ddd;
        }

        .card-header {
            padding: 20px 25px;
            border-bottom: 1px solid #eee;
        }

        .card-header h4 {
            font-size: 19px;
            font-weight: bold;
            margin: 0;
            color: #30394a;
        }

        .card-body {
            padding: 25px;
        }

        .form-label {
            color: #777;
            margin-bottom: 7px;
            display: block;
        }

        .form-control {
            height: 45px;
            border: 1px solid #ddd;
            border-radius: 6px;
            margin-bottom: 18px;
            width: 100%;
            padding: 8px 12px;
        }

        textarea.form-control {
            height: 90px;
        }

        .btn-orange {
            background: #f36b21;
            color: white;
            padding: 11px 22px;
            border: none;
            border-radius: 5px;
            cursor: pointer;
            text-decoration: none;
            display: inline-block;
        }

        .btn-orange:hover {
            background: #df5b16;
            color: white;
        }

        .error-message {
            color: red;
            display: block;
            margin-bottom: 15px;
        }

    </style>

</asp:Content>


<asp:Content ID="Content2"
    ContentPlaceHolderID="ContentPlaceHolder1"
    runat="server">

    <div class="main-container">

        <!-- Page Heading -->

        <div class="d-flex justify-content-between align-items-center mb-4">

            <div>
                <h2 class="page-heading">Training</h2>

                <span>
                    ⌂ &nbsp; / &nbsp; Performance &nbsp; / &nbsp; Training
                    &nbsp; / &nbsp; Add Training
                </span>
            </div>

        </div>


        <!-- Training Card -->

        <div class="training-card">

            <div class="card-header">

                <h4>
                    <asp:Label ID="lblHeading" runat="server"
                        Text="Add Training">
                    </asp:Label>
                </h4>

            </div>


            <div class="card-body">

                <asp:Label ID="lblMessage" runat="server"
                    CssClass="error-message">
                </asp:Label>


                <!-- Trainer -->

                <div class="form-group">

                    <label class="form-label">Trainer</label>

                    <asp:DropDownList ID="ddlTrainer" runat="server"
                        CssClass="form-control">
                    </asp:DropDownList>

                </div>


                <!-- Training Type -->

                <div class="form-group">

                    <label class="form-label">Training Type</label>

                    <asp:DropDownList ID="ddlTrainingType" runat="server"
                        CssClass="form-control">
                    </asp:DropDownList>

                </div>


                <!-- Employee -->

                <div class="form-group">

                    <label class="form-label">Employee</label>

                    <asp:DropDownList ID="ddlEmployee" runat="server"
                        CssClass="form-control">
                    </asp:DropDownList>

                </div>


                <!-- Training Cost -->

                <div class="form-group">

                    <label class="form-label">Training Cost</label>

                    <asp:TextBox ID="txtTrainingCost" runat="server"
                        CssClass="form-control"
                        TextMode="Number">
                    </asp:TextBox>

                </div>


                <!-- Description -->

                <div class="form-group">

                    <label class="form-label">Description</label>

                    <asp:TextBox ID="txtDescription" runat="server"
                        CssClass="form-control"
                        TextMode="MultiLine">
                    </asp:TextBox>

                </div>


                <!-- Status -->

                <div class="form-group">

                    <label class="form-label">Status</label>

                    <asp:DropDownList ID="ddlStatus" runat="server"
                        CssClass="form-control">

                        <asp:ListItem Text="Active" Value="Active" />
                        <asp:ListItem Text="Inactive" Value="Inactive" />

                    </asp:DropDownList>

                </div>


                <!-- Start Date -->

                <div class="form-group">

                    <label class="form-label">Start Date</label>

                    <asp:TextBox ID="txtStartDate" runat="server"
                        CssClass="form-control"
                        TextMode="Date">
                    </asp:TextBox>

                </div>


                <!-- End Date -->

                <div class="form-group">

                    <label class="form-label">End Date</label>

                    <asp:TextBox ID="txtEndDate" runat="server"
                        CssClass="form-control"
                        TextMode="Date">
                    </asp:TextBox>

                </div>


                <!-- Submit Button -->

                <div class="text-end">

                    <asp:Button ID="btnSubmit" runat="server"
                        Text="Submit"
                        CssClass="btn-orange"
                        OnClick="btnSubmit_Click" />

                </div>

            </div>

        </div>

    </div>

</asp:Content>
