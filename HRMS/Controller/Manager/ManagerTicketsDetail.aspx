
<%@ Page Title="Manager Ticket Details"
    Language="C#"
    MasterPageFile="~/Controller/Manager.Master"
    AutoEventWireup="true"
    CodeBehind="ManagerTicketsDetail.aspx.cs"
    Inherits="HRMS.Controller.Manager.ManagerTicketDetails" %>

<asp:Content ID="Content1"
    ContentPlaceHolderID="ContentPlaceHolder1"
    runat="server">

    <div class="container-fluid mt-4">

        <div class="d-flex justify-content-between align-items-center mb-4">
            <div>
                <h3>Ticket Details</h3>
                <p class="text-muted">
                    View all tickets and their current status.
                </p>
            </div>

            <asp:Label ID="lblTotalTickets"
                  runat="server"
                  Text="Total Tickets: 0"
                  Style="font-size: 18px;
                  padding: 12px 20px;
                  border-radius: 6px;
                  display: inline-block;
                  font-weight: 400;
                  background-color: #ffc107;
                  color: #212529;">
            </asp:Label>
        </div>

        <div class="card">
            <div class="card-body table-responsive">

                <asp:Label ID="lblNoTickets"
                    runat="server"
                    Text="No tickets available."
                    CssClass="text-muted"
                    Visible="false">
                </asp:Label>

                <asp:GridView ID="gvTicketDetails"
                    runat="server"
                    AutoGenerateColumns="False"
                    CssClass="table table-bordered table-hover"
                    HeaderStyle-BackColor="#f8f9fa"
                    EmptyDataText="No tickets available.">

                    <Columns>

                        <asp:BoundField
                            DataField="TicketNo"
                            HeaderText="Ticket No" />

                        <asp:BoundField
                            DataField="TicketTitle"
                            HeaderText="Title" />

                        <asp:BoundField
                            DataField="Subject"
                            HeaderText="Subject" />

                        <asp:BoundField
                            DataField="RaisedByName"
                            HeaderText="Raised By" />

                        <asp:BoundField
                            DataField="AssignedToName"
                            HeaderText="Assigned To" />

                        <asp:BoundField
                            DataField="AssignedByName"
                            HeaderText="Assigned By" />

                        <asp:BoundField
                            DataField="Priority"
                            HeaderText="Priority" />

                        <asp:BoundField
                            DataField="Status"
                            HeaderText="Status" />

                        <asp:BoundField
                            DataField="CommentsCount"
                            HeaderText="Comments" />

                        <asp:BoundField
                            DataField="CreatedAt"
                            HeaderText="Created Date"
                            DataFormatString="{0:dd-MM-yyyy hh:mm tt}" />

                    </Columns>

                </asp:GridView>

            </div>
        </div>

    </div>

</asp:Content>

