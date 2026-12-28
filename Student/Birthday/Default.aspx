<%@ Page Language="VB" AutoEventWireup="false" CodeFile="Default.aspx.vb" Inherits="Birthday_Default" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Birthday</title>
    <script src="jquery-1.6.min.js"></script>

    <link href="wt-scroller.css" rel="stylesheet" />
    <script src="preview.js"></script>
    <script src="jquery.wt-scroller.min.js"></script>
</head>
<body>
    <form id="form1" runat="server">
        <div>
            <div class="toppers">
                <%--<div class="toppers-hdr">
                    Birthday
                </div>--%>
                <div class="toppers-main round">
                    <div class="slidertoppers">
                        <div class="class-head">

                            <b style="color: #336699;font-family :Arial ; font-size :15px;">Student Birthday</b>
                        </div>
                        <div class="wt-scroller" style="position: relative; left: 25px;">
                            <div class="prev-btn">
                            </div>
                            <div class="slides">
                                <asp:Repeater ID="rptStudentBirthday" runat="server">
                                    <HeaderTemplate>
                                        <ul>
                                    </HeaderTemplate>
                                    <ItemTemplate>
                                        <li><a href="/Student/Send-Message-Single.aspx?ToId=<%#(DataBinder.Eval(Container.DataItem, "STLoginID"))%>&tsp=1" target="_parent">
                                            <img alt="" src='../../StdImages/Thumb/<%#DataBinder.Eval(Container.DataItem, "photo")%>' />
                                            <%-- <img src="images/vishesh-sejal-khare.JPG" alt="" />--%></a><p>
                                                <span style ="color :#336699;"><%#DateWithYear(DataBinder.Eval(Container.DataItem, "STDob"))%></span>
                                                <br />
                                                <%-- <span style="font-size: 11px;">(86.6%)</span>--%>
                                            </p>
                                        </li>

                                    </ItemTemplate>
                                    <FooterTemplate>
                                        </ul>
                                    </FooterTemplate>
                                </asp:Repeater>


                                <%--  </ul>--%>
                            </div>
                            <div class="next-btn">
                            </div>
                            <div class="lower-panel" style="display: none;">
                            </div>
                        </div>
                    </div>
                    <div class="slidertoppers">
                        <div class="class-head">
                            <b style="color: #336699; font-family :Arial ; font-size :15px;">Teacher Birthday</b>
                        </div>
                        <div class="wt-scroller" style="position: relative; left: 25px;">
                            <div class="prev-btn">
                            </div>
                            <div class="slides">
                                <asp:Repeater ID="rptTeachersbirthday" runat="server">
                                    <HeaderTemplate>
                                        <ul>
                                    </HeaderTemplate>
                                    <ItemTemplate>
                                        <li><a href="/Student/Send-Message-Single.aspx?ToId=<%#(DataBinder.Eval(Container.DataItem, "LoginID"))%>&tsp=1" target="_parent">
                                            <img alt="" src='../../StdImages/Thumb/<%#DataBinder.Eval(Container.DataItem, "photo")%>' />
                                            <%--<img src="images/vishesh-sejal-khare.JPG" alt="" />--%></a><p>
                                                <span style ="color :#336699;"><%#DateFormate(DataBinder.Eval(Container.DataItem, "Dob"))%></span>
                                                <br />
                                                <%-- <span style="font-size: 11px;">(86.6%)</span>--%>
                                            </p>
                                        </li>

                                    </ItemTemplate>
                                    <FooterTemplate>
                                        </ul>
                                    </FooterTemplate>
                                </asp:Repeater>


                                <%--  </ul>--%>
                            </div>
                            <div class="next-btn">
                            </div>
                            <div class="lower-panel" style="display: none;">
                            </div>
                        </div>
                    </div>
                </div>
            </div>


        </div>
    </form>
</body>
</html>
