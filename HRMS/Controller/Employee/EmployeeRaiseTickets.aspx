
<%@ Page Title="Raise New Ticket"
    Language="C#"
    MasterPageFile="~/Controller/User.master"
    AutoEventWireup="true"
    CodeBehind="EmployeeRaiseTickets.aspx.cs"
    Inherits="HRMS.Controller.Employee.EmployeeRaiseTickets" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    Raise New Ticket
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

<style>
    .raise-ticket-card {
        background: white;
        border: 1px solid #e5e5e5;
        border-radius: 8px;
        padding: 25px;
        box-shadow: 0 2px 5px rgba(0,0,0,.05);
    }

    .orange-btn {
        background: #f36b21;
        color: white;
        border: none;
    }

    .orange-btn:hover {
        background: #dc5c18;
        color: white;
    }
</style>

<div class="container-fluid mt-4">

    <!-- PAGE HEADER -->
    <div class="mb-4">
        <h3>Raise New Ticket</h3>

        <nav aria-label="breadcrumb">
            <ol class="breadcrumb">
                <li class="breadcrumb-item">
                    <i class="fa fa-home"></i>
                </li>
                <li class="breadcrumb-item">Employee</li>
                <li class="breadcrumb-item">Tickets</li>
                <li class="breadcrumb-item active">Raise Ticket</li>
            </ol>
        </nav>
    </div>

    <!-- TICKET FORM -->
    <div class="raise-ticket-card">

        <h5 class="mb-4">Ticket Information</h5>

        <asp:Label ID="lblMessage"
            runat="server"
            CssClass="d-block mb-3 fw-bold">
        </asp:Label>

        <!-- SUBJECT -->
        <div class="mb-3">
            <label class="form-label">Subject <span class="text-danger">*</span></label>

            <asp:TextBox ID="txtSubject"
                runat="server"
                CssClass="form-control"
                MaxLength="200"
                placeholder="Enter ticket subject">
            </asp:TextBox>
        </div>

        <!-- DESCRIPTION -->
        <div class="mb-3">
            <label class="form-label">Description <span class="text-danger">*</span></label>

            <asp:TextBox ID="txtDescription"
                runat="server"
                CssClass="form-control"
                TextMode="MultiLine"
                Rows="5"
                placeholder="Describe your issue">
            </asp:TextBox>
        </div>

        <!-- PRIORITY -->
        <div class="mb-3">
            <label class="form-label">Priority <span class="text-danger">*</span></label>

            <asp:DropDownList ID="ddlPriority"
                runat="server"
                CssClass="form-select">

                <asp:ListItem Text="-- Select Priority --" Value="" />
                <asp:ListItem Text="High" Value="High" />
                <asp:ListItem Text="Medium" Value="Medium" />
                <asp:ListItem Text="Low" Value="Low" />

            </asp:DropDownList>
        </div>

        <!-- ATTACHMENT -->
        <div class="mb-4">
            <label class="form-label">Attachment (Optional)</label>

            <asp:FileUpload ID="fuAttachment"
                runat="server"
                CssClass="form-control" />

            <small class="text-muted">
                Allowed files: PDF, DOC, DOCX, JPG, JPEG, PNG, TXT. Maximum size: 5 MB.
            </small>
        </div>

        <!-- BUTTONS -->
        <div class="d-flex gap-2">

            <asp:Button ID="btnSubmitTicket"
                runat="server"
                Text="Submit Ticket"
                CssClass="btn orange-btn"
                OnClick="btnSubmitTicket_Click" />

            <asp:HyperLink ID="lnkCancel"
                runat="server"
                NavigateUrl="~/Controller/Employee/EmployeeTickets.aspx"
                CssClass="btn btn-light border">
                Cancel
            </asp:HyperLink>

        </div>

    </div>

</div>

</asp:Content>

