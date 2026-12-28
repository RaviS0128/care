<%@ Page Title="" Language="VB" MasterPageFile="~/Student/MasterPage.master" AutoEventWireup="false" CodeFile="StudentsDetails.aspx.vb" Inherits="Student_StudentsDetails" %>

<asp:Content ID="Content1" ContentPlaceHolderID="header" Runat="Server">
     Profile
     <style type="text/css">
        .style2
        {
            width: 50%;
            text-align: right;
            
        }
               .styler1
        {
            width: 50%;
            text-align: right;
            background-color:#E1F8C1;
             
        }
          .styler2
        {
            width: 50%;
            text-align: right;
           
             
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentStudent" Runat="Server">
    <script type="text/jscript">

        function roll_over(img_name, img_src) {
            document[img_name].src = img_src;
            alert("hi");
        }

</script>
 <div class="ChildPageContainerAdmin">
   <div class="ChildPageContainerHeadingAdmin">
        <table cellpadding="0" cellspacing="0" width="100%" border="0" style="border: 0px solid #C0C0C0;
                    border-collapse: collapse;">
                <tr>
                                      
                       <td style="width: 40%;">
                          
                        <asp:Label ID="TotalRec" runat="server" Text=" "></asp:Label>
                    </td>
                    <td style="width: 60%; text-align:right ; padding-right:10px;">
                        
               
                    </td>
                    
                </tr>
            </table>
        </div>
    
      <div class="ChildPageContainerDetailsAdmin">
      <div style=" margin-right:5px; text-align:center;"> 
       <asp:Image ID="Image1" runat="server" BorderColor="#5C5C5C" BorderWidth="5"  /><br />
      <span style="font-size:13px; font-weight:bold; margin-top:5px;">  <asp:Label ID="LBLNAme" runat="server" Text=""></asp:Label> 
          <br />
          <br /><asp:Label ID="LBLSendSMS" runat="server" Text=""></asp:Label>
          <br />
          </span><br />
          
         <%-- <a href="ToId=<%#Request.QueryString("Id")%>&tsp=2'" onmouseover="document.but.src='/images/images/send_message_icon1.jpg'" onmouseout="document.but.src='/images/images/send_message_icon.jpg'" > <img src="/images/images/send_message_icon.jpg" border="0" NAME="but"/> </a>--%>
         
      </div>
         <div style="float:left ; margin-right:5px; width:100%;"> 
           <table cellpadding="3" cellspacing="0" width="100%" border="0" style="border: 0px solid #C0C0C0;
                    border-collapse: collapse;">
              
              <tr class="styler1">
                  <td class="style2">
                      Date of Birth :</td>
                  <td style="text-align: left" >
                      <asp:Label ID="LBLDOB" runat="server" Text=""></asp:Label></td>
              </tr>
              <tr class="styler2">
                  <td class="style2">
                      Father&#39;s Name :</td>
                  <td style="text-align: left">
                     <asp:Label ID="LBLFatherName" runat="server" Text=""></asp:Label></td>
              </tr>
              </table>
        </div>
      </div> 
 </div> 
</asp:Content>

