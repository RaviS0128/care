<%@ Page Title="" Language="VB" MasterPageFile="~/Student/MasterPage.master" AutoEventWireup="false" CodeFile="Default.aspx.vb" Inherits="Student_Default" %>

<asp:Content ID="Content1" ContentPlaceHolderID="header" runat="Server">
    Student Panel
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentStudent" runat="Server">
    <div class="row">
        <div class="col-md-6" style ="width :600px">

            <asp:UpdatePanel ID="UpdatePanel1" runat="server">
                <ContentTemplate>

                    <div class="form-group">
                        <h4 class="panel-title">My Teachers</h4>

                        &nbsp;&nbsp;
                            <asp:DropDownList ID="DropDownList1" Width="600px" runat="server" AutoPostBack="true" CssClass="form-control">
                                <asp:ListItem>Class Teachers</asp:ListItem>
                                <asp:ListItem>All Teachers</asp:ListItem>
                            </asp:DropDownList>
                    </div>
                    <div style="float: left; margin-top: 5px; overflow: scroll; overflow-x: hidden; width: 100%; height: 250px;">
                        <asp:Label ID="LBLTeachers" runat="server" Text="-"></asp:Label>
                    </div>

                </ContentTemplate>
                <Triggers>
                    <asp:AsyncPostBackTrigger ControlID="DropDownList1" EventName="SelectedIndexChanged" />
                </Triggers>
            </asp:UpdatePanel>
            <div class="form-group">
                <h4 class="panel-title">My Classmates</h4>

                <div class="col-sm-8" style="float: left; margin-top: 5px; overflow: scroll; overflow-x: hidden; width: 100%; height: 250px;">
                    <asp:Label ID="LBLStudents" runat="server" Text="-"></asp:Label>
                </div>
            </div>

        </div>

    </div>
    <!-- col-md-6 -->


</asp:Content>

