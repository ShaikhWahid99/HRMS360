
<%@ Page Title="Holidays" Language="C#" MasterPageFile="~/Controller/Admin.Master" AutoEventWireup="true" CodeBehind="AEventType.aspx.cs" Inherits="HRMS.Controller.AEventType" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">

    <style>

        .event-page-title {
            font-size: 28px;
            font-weight: bold;
            margin: 20px 25px;
            color: #202c46;
        }

        .event-breadcrumb {
            margin-left: 25px;
            margin-bottom: 25px;
            color: #777;
        }

        .event-card {
            background: #fff;
            border: 1px solid #e5e5e5;
            border-radius: 6px;
            margin: 15px;
            box-shadow: 0 2px 4px rgba(0,0,0,0.08);
            overflow: hidden;
        }

        .event-card-heading {
            padding: 18px 25px;
            border-bottom: 1px solid #e5e5e5;
            font-size: 22px;
            font-weight: bold;
            color: #202c46;
        }

        /* TEXTBOX SPACING */

        .event-card-body {
            padding: 25px;
        }

        .event-label {
            display: block;
            font-weight: 600;
            color: #202c46;
            margin-bottom: 10px;
        }

        .event-input {
            width: 100%;
            height: 48px;
            padding: 10px 15px;
            border: 1px solid #ddd;
            border-radius: 6px;
            font-size: 15px;
            margin-bottom: 22px;
            box-sizing: border-box;
            display: block;
        }

        .event-input:focus {
            border-color: #f36b21;
            outline: none;
            box-shadow: 0 0 4px rgba(243,107,33,0.2);
        }

        
        .event-color {
            width: 30px;
            height: 30px;
            padding: 0;
            border: none;
            cursor: pointer;
            background: transparent;
            display: block;
        }

        .event-help-text {
            display: block;
            color: #777;
            margin-top: 8px;
            font-size: 14px;
        }

     
        .btn-orange {
            background: #f36b21;
            color: white;
            border: none;
            padding: 12px 20px;
            border-radius: 5px;
            font-size: 15px;
            cursor: pointer;
        }

        .btn-orange:hover {
            background: #db5915;
            color: white;
        }

     

        .event-grid {
            width: 100%;
            border-collapse: collapse;
        }

        .event-grid th {
            background: #e5e5e9;
            color: #202c46;
            padding: 14px 15px;
            text-align: left;
            font-weight: 600;
            border-bottom: 1px solid #202c46;
        }

        .event-grid td {
            padding: 10px 15px;
            vertical-align: middle;
            color: #777;
            border-bottom: 1px solid #eee;
        }

      

        .color-box {
            width: 28px !important;
            height: 28px !important;
            display: inline-block;
            border-radius: 6px;
            vertical-align: middle;
        }

     

        .delete-icon {
            color: #202c2c;
            font-size: 18px;
            text-decoration: none;
            display: inline-block;
        }

        .delete-icon:hover {
            color: #f36b21;
        }

        .event-action-cell {
            text-align: center;
        }

    </style>

</asp:Content>


<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

    <div class="container-fluid">

       

        <h2 class="event-page-title">Holidays</h2>

        <p class="event-breadcrumb">
            <i class="ti ti-home"></i>
            &nbsp; / &nbsp; Event &nbsp; / &nbsp; Holidays List
        </p>

        <div class="row">

           

            <div class="col-md-6">

                <div class="event-card">

                    <div class="event-card-heading">
                        Add Event Type
                    </div>

                    <div class="event-card-body">

                        <label class="event-label">
                            Event Type Name
                        </label>

                        <asp:TextBox ID="txtEventTypeName"
                            runat="server"
                            CssClass="event-input">
                        </asp:TextBox>


                        <label class="event-label">
                            Color
                        </label>

                        <input type="color"
                            id="txtColor"
                            name="txtColor"
                            value="#563d7c"
                            class="event-color" />

                        <span class="event-help-text">
                            Choose a color for this event type
                        </span>

                        <br />

                        <asp:Button ID="btnAdd"
                            runat="server"
                            Text="⊕ Add Event Type"
                            CssClass="btn-orange"
                            OnClick="btnAdd_Click" />

                        <br /><br />

                        <asp:Label ID="lblMessage"
                            runat="server">
                        </asp:Label>

                    </div>

                </div>

            </div>


           
            <div class="col-md-6">

                <div class="event-card">

                    <div class="event-card-heading">
                        Existing Event Types
                    </div>

                    <div class="event-card-body">

                        <asp:GridView ID="gvEventTypes"
                            runat="server"
                            AutoGenerateColumns="False"
                            DataKeyNames="Id"
                            CssClass="event-grid"
                            GridLines="None"
                            OnRowDeleting="gvEventTypes_RowDeleting">

                            <Columns>

                               

                                <asp:BoundField
                                    DataField="Name"
                                    HeaderText="Name" />

                               
                                <asp:BoundField
                                    DataField="Color"
                                    HeaderText="Color" />

                               

                                <asp:TemplateField HeaderText="Sample">

                                    <ItemTemplate>

                                        <span class="color-box"
                                            style='background-color:<%# Eval("Color") %>;'>
                                        </span>

                                    </ItemTemplate>

                                </asp:TemplateField>


                                <asp:TemplateField HeaderText="Action">

                                    <ItemStyle CssClass="event-action-cell" />

                                    <ItemTemplate>

                                        <asp:LinkButton ID="btnDelete"
                                            runat="server"
                                            CommandName="Delete"
                                            CssClass="delete-icon"
                                            ToolTip="Delete"
                                            OnClientClick="return confirm('Are you sure you want to delete this event type?');">

                                            <i class="ti ti-trash"></i>

                                        </asp:LinkButton>

                                    </ItemTemplate>

                                </asp:TemplateField>

                            </Columns>

                        </asp:GridView>

                    </div>

                </div>

            </div>

        </div>

    </div>

</asp:Content>
