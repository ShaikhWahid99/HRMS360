<%@ Page Title="" Language="C#" MasterPageFile="~/Controller/Admin.Master" AutoEventWireup="true" CodeBehind="ATrainingList.aspx.cs" Inherits="HRMS.Controller.ATrainingList" %>



<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">

    <!-- Bootstrap Icons -->
    <link href="https://cdn.jsdelivr.net/npm/bootstrap-icons@1.11.3/font/bootstrap-icons.min.css"
        rel="stylesheet" />

    <!-- DataTables CSS -->
    <link href="https://cdn.datatables.net/1.13.5/css/jquery.dataTables.min.css"
        rel="stylesheet" />

    <style>
        body {
            background-color: #f8f9fa;
        }

        .page-heading {
            display: flex;
            justify-content: space-between;
            align-items: center;
            margin-bottom: 25px;
        }

        .page-heading h2 {
            font-size: 28px;
            font-weight: 600;
            color: #26364a;
        }

        .btn-add {
            background-color: #f36b21;
            color: white;
            padding: 13px 20px;
            border: none;
            border-radius: 6px;
            font-weight: 600;
            text-decoration: none;
        }

        .btn-add:hover {
            background-color: #df5915;
            color: white;
        }

        .trainer-card {
            background: white;
            border: 1px solid #ddd;
            border-radius: 7px;
            box-shadow: 0 2px 5px rgba(0,0,0,0.05);
        }

        .trainer-card-header {
            padding: 20px 25px;
            border-bottom: 1px solid #ddd;
        }

        .trainer-card-body {
            padding: 25px;
        }

        .trainer-table {
            width: 100%;
        }

        .trainer-table th {
            background-color: #e9ecef;
            color: #26364a;
            padding: 15px;
            white-space: nowrap;
        }

        .trainer-table td {
            padding: 15px;
            vertical-align: middle;
        }

        .trainer-img {
            width: 38px;
            height: 38px;
            border-radius: 50%;
            object-fit: cover;
            margin-right: 8px;
        }

        .status-active {
            background: #12c76a;
            color: white;
            padding: 5px 10px;
            border-radius: 5px;
            font-size: 12px;
        }

        .status-inactive {
            background: #dc3545;
            color: white;
            padding: 5px 10px;
            border-radius: 5px;
            font-size: 12px;
        }

        .action-icon {
            color: #26364a;
            font-size: 17px;
            margin-right: 12px;
            text-decoration: none;
        }

        @media(max-width: 768px) {
            .page-heading {
                flex-direction: column;
                align-items: flex-start;
                gap: 15px;
            }
        }
    </style>

</asp:Content>


<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

    <!-- PAGE HEADING -->

    <div class="page-heading">

        <div>
            <h2>Trainers</h2>

            <nav aria-label="breadcrumb">
                <ol class="breadcrumb">
                    <li class="breadcrumb-item">
                        <i class="bi bi-house"></i>
                    </li>
                    <li class="breadcrumb-item">Performance</li>
                    <li class="breadcrumb-item active">Trainers List</li>
                </ol>
            </nav>
        </div>

        <div>
            <asp:HyperLink ID="btnAddTrainer"
                runat="server"
                NavigateUrl="AddTrainer.aspx"
                CssClass="btn-add">

                <i class="bi bi-plus-circle me-2"></i>
                Add Trainer

            </asp:HyperLink>
        </div>

    </div>


    <!-- SUCCESS MESSAGE -->

    <asp:Label ID="lblMessage" runat="server"
        CssClass="alert alert-success d-block"
        Visible="false">
    </asp:Label>


    <!-- TRAINER CARD -->

    <div class="trainer-card">

        <div class="trainer-card-header d-flex justify-content-between align-items-center">

            <h5 class="mb-0 fw-bold">Trainer List</h5>

            <asp:DropDownList ID="ddlSort"
                runat="server"
                CssClass="form-select"
                Style="width: 220px;"
                AutoPostBack="true"
                OnSelectedIndexChanged="ddlSort_SelectedIndexChanged">

                <asp:ListItem Value="recentlyAdded">Sort By: Recently Added</asp:ListItem>
                <asp:ListItem Value="ascending">Ascending</asp:ListItem>
                <asp:ListItem Value="descending">Descending</asp:ListItem>

            </asp:DropDownList>

        </div>


        <div class="trainer-card-body">

            <div class="table-responsive">

                <asp:GridView ID="gvTrainers"
                    runat="server"
                    AutoGenerateColumns="False"
                    CssClass="table table-hover trainer-table"
                    GridLines="None"
                    DataKeyNames="TrainerId"
                    OnRowCommand="gvTrainers_RowCommand">

                    <Columns>

                        <asp:BoundField DataField="TrainerId"
                            HeaderText="TrainerId" />

                        <asp:TemplateField HeaderText="Name">

                            <ItemTemplate>

                                <div class="d-flex align-items-center">

                                    <asp:Image ID="imgTrainer"
                                        runat="server"
                                        ImageUrl='<%# ResolveUrl("~/Content/uploads/") + Eval("ProfilePicture") %>'
                                        CssClass="trainer-img"
                                        AlternateText="Trainer" />

                                    <span class="fw-semibold">
                                        <%# Eval("FirstName") %>
                                    </span>

                                </div>

                            </ItemTemplate>

                        </asp:TemplateField>

                        <asp:BoundField DataField="Phone"
                            HeaderText="Phone" />

                        <asp:BoundField DataField="Email"
                            HeaderText="Email" />

                        <asp:BoundField DataField="Description"
                            HeaderText="Description" />

                        <asp:TemplateField HeaderText="Status">

                            <ItemTemplate>

                                <asp:Label ID="lblStatus"
                                    runat="server"
                                    Text='<%# Eval("Status") %>'
                                    CssClass='<%# Eval("Status").ToString() == "Active" ? "status-active" : "status-inactive" %>'>
                                </asp:Label>

                            </ItemTemplate>

                        </asp:TemplateField>


                        <asp:TemplateField HeaderText="Actions">

                            <ItemTemplate>

                                <asp:LinkButton ID="btnEdit"
                                    runat="server"
                                    CommandName="EditTrainer"
                                    CommandArgument='<%# Eval("TrainerId") %>'
                                    CssClass="action-icon"
                                    CausesValidation="false">

                                    <i class="bi bi-pencil-square"></i>

                                </asp:LinkButton>

                                <asp:LinkButton ID="btnDelete"
                                    runat="server"
                                    CommandName="DeleteTrainer"
                                    CommandArgument='<%# Eval("TrainerId") %>'
                                    CssClass="action-icon"
                                    CausesValidation="false"
                                    OnClientClick="return confirm('Are you sure you want to delete this trainer?');">

                                    <i class="bi bi-trash"></i>

                                </asp:LinkButton>

                            </ItemTemplate>

                        </asp:TemplateField>

                    </Columns>

                    <EmptyDataTemplate>
                        <div class="text-center p-4">
                            No trainers found.
                        </div>
                    </EmptyDataTemplate>

                </asp:GridView>

            </div>

        </div>

    </div>

    <!-- jQuery and DataTables -->
    <script src="https://code.jquery.com/jquery-3.7.1.min.js"></script>
    <script src="https://cdn.datatables.net/1.13.5/js/jquery.dataTables.min.js"></script>

    <script>
        $(document).ready(function () {
            $('#<%= gvTrainers.ClientID %>').DataTable({
                pageLength: 10,
                lengthMenu: [10, 25, 50, 100],
                ordering: true,
                searching: true,
                language: {
                    search: "",
                    searchPlaceholder: "Search",
                    lengthMenu: "Row Per Page: _MENU_ Entries"
                }
            });
        });
</script>

</asp:Content>
