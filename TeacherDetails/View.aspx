<%@ Page Title="" Language="VB" MasterPageFile="~/TeacherDetails/MasterPage.master" AutoEventWireup="false"
    CodeFile="View.aspx.vb" Inherits="ViewNotice" %>

<asp:Content ID="Content1" ContentPlaceHolderID="header" runat="Server">
    Notice
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentStudent" runat="Server">
    <div>
        <p>
            <asp:Label ID="lblheading" runat="server" Text=""></asp:Label>
        </p>
    </div>
    <br />
    <div >
        <p>
            <asp:Label ID="lblnotice" runat="server" Text=""></asp:Label>
        </p>
    </div>
    
    
    
    
</asp:Content>
