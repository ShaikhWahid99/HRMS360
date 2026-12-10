
<%@ Page Title="Add Promotion"
    Language="C#"
    AutoEventWireup="true"
    CodeBehind="AddPromotion.aspx.cs"
    Inherits="HRMS.Controller.AddPromotion" %>

<!DOCTYPE html>
<html>
<head runat="server">

    <title>Add Promotion</title>

    <meta name="viewport" content="width=device-width, initial-scale=1" />

    <!-- Bootstrap CSS -->
    <link rel="stylesheet"
        href="<%= ResolveUrl("~/Controller/assets/css/bootstrap.min.css") %>" />

    <style>
        body {
            background: #fff;
            font-family: Arial, sans-serif;
            margin: 0;
            padding: 0;
        }

        .promotion-container {
            width: 100%;
        }

        .promotion-header {
            padding: 15px 20px;
            border-bottom: 1px solid #dee2e6;
            display: flex;
            justify-content: space-between;
            align-items: center;
        }

        .promotion-header h4 {
            margin: 0;
            font-size: 20px;
            font-weight: 600;
        }

        .close-btn {
            font-size: 25px;
            text-decoration: none;
            color: #222;
        }

        .promotion-body {
            padding: 20px;
        }

        .form-label {
            display: block;
            font-weight: 500;
            margin-bottom: 8px;
        }

        .form-control,
        .form-select {
            width: 100%;
            height: 42px;
            border-radius: 7px;
        }

        .btn-submit {
            background: #f26522;
            border: 1px solid #f26522;
            color: white;
            padding: 10px 18px;
            border-radius: 6px;
        }

        .btn-submit:hover {
            background: #e45a1b;
            color: white;
        }
    </style>

</head>

<body>

    <form id="form1" runat="server">

        <div class="promotion-container">

            <!-- Header -->

            <div class="promotion-header">

                <h4>Add Promotion</h4>

                <a href="promotion.aspx"
                    target="_top"
                    class="close-btn">
                    &times;
                </a>

            </div>


            <!-- Form Body -->

            <div class="promotion-body">

                <!-- Employee -->

                <div class="mb-3">

                    <label class="form-label">Employee</label>

                    <asp:DropDownList ID="ddlUser"
                        runat="server"
                        CssClass="form-select"
                        required="required">

                        <asp:ListItem Value="">Select Employee</asp:ListItem>

                    </asp:DropDownList>

                </div>


                <!-- Designation From -->

                <div class="mb-3">

                    <label class="form-label">Designation From</label>

                    <asp:DropDownList ID="ddlDesignationFrom"
                        runat="server"
                        CssClass="form-select"
                        required="required">

                        <asp:ListItem Value="">Select Designation</asp:ListItem>

                    </asp:DropDownList>

                </div>


                <!-- Designation To -->

                <div class="mb-3">

                    <label class="form-label">Designation To</label>

                    <asp:DropDownList ID="ddlDesignationTo"
                        runat="server"
                        CssClass="form-select"
                        required="required">

                        <asp:ListItem Value="">Select Designation</asp:ListItem>

                    </asp:DropDownList>

                </div>


                <!-- Promotion Date -->

                <div class="mb-3">

                    <label class="form-label">Promotion Date</label>

                    <asp:TextBox ID="txtPromotionDate"
                        runat="server"
                        TextMode="Date"
                        CssClass="form-control"
                        required="required">
                    </asp:TextBox>

                </div>


                <!-- Submit Button -->

                <asp:Button ID="btnSavePromotion"
                    runat="server"
                    Text="Submit"
                    CssClass="btn btn-submit"
                    OnClick="btnSavePromotion_Click" />

            </div>

        </div>

    </form>

    <!-- Bootstrap JavaScript -->

    <script src="<%= ResolveUrl("~/Controller/assets/js/bootstrap.bundle.min.js") %>"></script>

</body>
</html>
