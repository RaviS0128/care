<%@ Page Title="" Language="VB" MasterPageFile="~/Student/MasterPage.master" AutoEventWireup="false" CodeFile="Default222.aspx.vb" Inherits="Student_Default" %>

<asp:Content ID="Content1" ContentPlaceHolderID="header" runat="Server">
    Student Panel
    <style>
        .left-area {
            position: relative;
            min-height: 500px;
            float: left;
            width: 89%;
            padding-left: 10px;
            padding-right: 10px;
            background: white;
        }


        .right-area {
            position: relative;
            float: RIGHT;
            width: 10%;
            padding-left: 10px;
            padding-right: 10px;
        }

        .div1 {
            width: 100%;
            float: left;
            background: #fff;
            min-height: 300px;
        }

        .div2 {
            width: 100%;
            float: left;
            background: #fff;
            min-height: 300px;
            margin-top: 10px;
        }
         .Headdetails 
        {
            border :solid #428bca 1px; width :100%; float :left ; height :50px; background-color :#428bca; color :#fff; font-family :Arial ; font-size :25px;
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentStudent" runat="Server">
    <div class="row">
        <div class="col-md-6" style="width: 300px">
      
                            <div style="float: left; width: 300px;">
                                <div>
                                    <h4 class="panel-title">Current updates</h4>

                                </div>
                                <div style="float: left; padding: 1%; border: 1px solid #E8E7E7; border-top: 0px; width: 98%; margin-bottom: 10px;">

                                    <asp:Label runat="server" ID="LblLink_"></asp:Label>
                                    <asp:Label ID="LBLAlerts" runat="server" Text=""></asp:Label>
                                </div>
                                <div>
                                    <h4 class="panel-title">Thoughts</h4>

                                </div>
                                <div style="float: left; padding: 1%; border: 1px solid #E8E7E7; border-top: 0px; width: 98%; margin-bottom: 10px;">
                                    <asp:Label ID="Lblthought" runat="server" Text="-"></asp:Label>
                                </div>
                                <div>
                                    <h4 class="panel-title">Upcoming Activities</h4>

                                </div>
                                <div style="float: left; padding: 1%; border: 1px solid #E8E7E7; border-top: 0px; width: 98%; margin-bottom: 10px;">
                                    <asp:Label ID="LBLActivity" runat="server" Text="-"></asp:Label>
                                </div>


                                <div>
                                    <h4 class="panel-title">Question Update</h4>
                                    <a href='/Student/See-All-Question.aspx'>See All</a>
                                </div>
                                <div style="float: left; padding: 1%; border: 1px solid #E8E7E7; border-top: 0px; background-color: #F4F4F4; width: 98%; margin-bottom: 10px;">
                                    <a href='See-All-Question.aspx'>
                                        <asp:Label ID="LBLQuestion" runat="server" Text=""></asp:Label>
                                    </a>
                                </div>
                            </div>
                      
            </div>
        <div class="col-md-6" style="width: 400px">

            <asp:UpdatePanel ID="UpdatePanel1" runat="server">
                <ContentTemplate>

                    <div class="form-group">
                        <h4 class="panel-title">My Teachers</h4>

                        &nbsp;&nbsp;
                            <asp:DropDownList ID="DropDownList1" Width="380px" runat="server" AutoPostBack="true" CssClass="form-control">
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

