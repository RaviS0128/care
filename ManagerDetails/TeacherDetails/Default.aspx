<%@ Page Title="" Language="VB" MasterPageFile="~/TeacherDetails/MasterPage.master" AutoEventWireup="false" CodeFile="Default.aspx.vb" Inherits="TeacherDetails_Default" %>

<asp:Content ID="Content1" ContentPlaceHolderID="header" runat="Server">
    Teachers
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentStudent" runat="Server">
    
    <div>
        <div style="float: right; border: solid 0px red; width: 600px;">
           <div style="float: right; width: 100%; border: solid 0px #E5E5E5; border-top:0px;">
                        <div >
                   Teachers
                </div>
               <div style="float: left; margin-top: 5px; overflow: scroll; overflow-x: hidden; width:100%;
                            height: 250px;">
                    <asp:Label ID="LBLTeachers" runat="server" Text="-"></asp:Label>
                </div>
            </div>
            <asp:UpdatePanel ID="UpdatePanel1" runat="server">
                <ContentTemplate>
                     <div style="float: right; width: 100%; border: solid 0px #E5E5E5; margin-top: 10px; border-top:0px;">
                        <div>
                           Students I Teach In Class
                            <asp:DropDownList ID="LStClass" runat="server" AutoPostBack="true" class="form-control">
                            </asp:DropDownList>
                        </div>
                        <div style="float: left; margin-top: 5px; overflow: scroll; overflow-x: hidden; width:100%;
                            height: 250px;">
                            <asp:Label ID="LBLStudents" runat="server" Text="-"></asp:Label>
                        </div>
                    </div>
                </ContentTemplate>
                <Triggers>
                    <asp:AsyncPostBackTrigger ControlID="LStClass" EventName="SelectedIndexChanged" />
                </Triggers>
            </asp:UpdatePanel>
              <div style="float: right; width: 100%; border: solid 0px #E5E5E5; margin-top: 10px; border-top:0px;">
                <div>
                   IT Executive
                </div>
                <div style="float: left; margin-top: 5px; overflow: scroll; overflow-x: hidden; width: 100%;
                    height: 250px;">
                    <asp:Label ID="LBLFacilitor" runat="server" Text=""></asp:Label>
                </div>
            </div>
        </div>
        
    </div>
    
</asp:Content>

