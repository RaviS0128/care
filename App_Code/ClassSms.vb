Imports Microsoft.VisualBasic
Imports System
Imports System.IO
Imports System.Net
Imports System.Text
Imports System.Configuration
Imports System.Data
Imports System.Web
Imports System.Web.Security
Imports System.Web.UI
Imports System.Web.UI.HtmlControls
Imports System.Web.UI.WebControls
Imports System.Web.UI.WebControls.WebParts

Public Class ClassSms
    Private objProxy1 As WebProxy = Nothing
    Public Function IsRel(ByVal Mobile_Number As String) As Boolean
        Dim Str As String = ""
        Str = "93,9606,9607,7814,7419,7428,7429,7439,7483,7488,7489,7498,7499,9014,9015,9016,9017,9018,9019,9020,9021,9022,9023,9024,"
        Str += "9025,9026,9027,9098,9817,9827,9832,9835,9861,9863,9864,9883,9905,9707,9907,9749,9798,9608,9625,9641,9681,9691,9692,"
        Str += "9693,9696,9699,9508,9509,9510,9528,9529,9533,9541,9543,9548,9555,9569,9579,9580,9590,9595,8000,8905,8010,8817,8822,8928,"
        Str += "8144,8055,8955,8956,8957,8080,8880,8081,8881,8882,8688,8893,8695,8099,8899,7505,7620,7827,7828,7735,7666,7667,7668,7569,"
        Str += "7676,7876,7677,7878,7679,7879"
        Dim spstr() As String = Str.Split(",")
        Dim Flag As Boolean = False
        Dim Mob As String = ""
        For ii As Integer = 0 To spstr.Length - 1
            If Mobile_Number.StartsWith(spstr(ii)) = True Then
                Flag = True
                Exit For
            End If
            Mob = "91" & spstr(ii)
            If Mobile_Number.StartsWith(Mob) = True Then
                Flag = True
                Exit For
            End If
        Next
        Return Flag
    End Function
    Public Function SendSMS(ByVal User As String, ByVal password As String, ByVal Mobile_Number As String, ByVal Message As String, Optional ByVal MType As String = "N", Optional ByVal DR As String = "N") As String
        Dim stringResult As String = "12345"
        'If Mobile_Number.StartsWith("9193") = True Or Mobile_Number.StartsWith("93") = True Then
        If IsRel(Mobile_Number) = True Then
            stringResult = SendSMSFromWay2SMS(User, password, Mobile_Number, Message, , "Y")
        Else
            Dim stringpost As System.Object = "User=" & User & "&passwd=" & password & "&mobilenumber=" & Mobile_Number & "&message=" & Message & "&MTYPE=" & MType & "&DR=" & DR
            Dim functionReturnValue As String = Nothing
            functionReturnValue = ""
            Dim objWebRequest As HttpWebRequest = Nothing
            Dim objWebResponse As HttpWebResponse = Nothing
            Dim objStreamWriter As StreamWriter = Nothing
            Dim objStreamReader As StreamReader = Nothing
            Try
                objWebRequest = DirectCast(WebRequest.Create("http://www.smscountry.com/SMSCWebService_Bulk.aspx?"), HttpWebRequest)
                objWebRequest.Method = "POST"
                If (objProxy1 IsNot Nothing) Then
                    objWebRequest.Proxy = objProxy1
                End If
                objWebRequest.ContentType = "application/x-www-form-urlencoded"
                objStreamWriter = New StreamWriter(objWebRequest.GetRequestStream())
                objStreamWriter.Write(stringpost)
                objStreamWriter.Flush()
                objStreamWriter.Close()

                objWebResponse = DirectCast(objWebRequest.GetResponse(), HttpWebResponse)
                objStreamReader = New StreamReader(objWebResponse.GetResponseStream())

                stringResult = objStreamReader.ReadToEnd()

                objStreamReader.Close()

            Catch ex As Exception
                Return (ex.Message)
            Finally
                If (objStreamWriter IsNot Nothing) Then
                    objStreamWriter.Close()
                End If
                If (objStreamReader IsNot Nothing) Then
                    objStreamReader.Close()
                End If
                objWebRequest = Nothing
                objWebResponse = Nothing
                objProxy1 = Nothing
            End Try

        End If
        ' stringResult = "0"
        Return (stringResult)
    End Function
    Public Function SendSMSFromWay2SMSTEst(ByVal User As String, ByVal password As String, ByVal Mobile_Number As String, ByVal Message As String, Optional ByVal MType As String = "N", Optional ByVal DR As String = "N") As String
        Dim stringpost As System.Object = "uname=" & User & "&pass=" & password & "&mobile=" & Mobile_Number & "&msg=" & Message '& "&MTYPE=" & MType & "&DR=" & DR
        Dim functionReturnValue As String = Nothing
        functionReturnValue = ""
        Dim objWebRequest As HttpWebRequest = Nothing
        Dim objWebResponse As HttpWebResponse = Nothing
        Dim objStreamWriter As StreamWriter = Nothing
        Dim objStreamReader As StreamReader = Nothing
        Try
            Dim stringResult As String = Nothing
            objWebRequest = DirectCast(WebRequest.Create("http://smsc11.com/corp/extsendingsms1.jsp?"), HttpWebRequest)
            objWebRequest.Method = "POST"
            If (objProxy1 IsNot Nothing) Then
                objWebRequest.Proxy = objProxy1
            End If

            objWebRequest.ContentType = "application/x-www-form-urlencoded"
            objStreamWriter = New StreamWriter(objWebRequest.GetRequestStream())
            objStreamWriter.Write(stringpost)
            objStreamWriter.Flush()
            objStreamWriter.Close()

            objWebResponse = DirectCast(objWebRequest.GetResponse(), HttpWebResponse)
            objStreamReader = New StreamReader(objWebResponse.GetResponseStream())

            stringResult = objStreamReader.ReadToEnd()

            objStreamReader.Close()
            Return (stringResult)
        Catch ex As Exception
            Return (ex.Message)
        Finally
            If (objStreamWriter IsNot Nothing) Then
                objStreamWriter.Close()
            End If
            If (objStreamReader IsNot Nothing) Then
                objStreamReader.Close()
            End If
            objWebRequest = Nothing
            objWebResponse = Nothing
            objProxy1 = Nothing
        End Try
    End Function
    Public Function SendSMSFromWay2SMS(ByVal User As String, ByVal password As String, ByVal Mobile_Number As String, ByVal Message As String, Optional ByVal MType As String = "N", Optional ByVal DR As String = "N") As String
        Dim req As WebRequest = Nothing
        Dim send As String = ""
        req = WebRequest.Create("http://smsc11.com/corp/extsendingsms1.jsp?uname=" + User + "&pass=" + password + "&mobile=" & Mobile_Number & "&msg=" & Message & "")
        Dim resp As WebResponse = req.GetResponse()
        Dim reader As New StreamReader(resp.GetResponseStream())
        send = reader.ReadToEnd
        send = RemoveHTMLFull(send.Replace("Messages Submitted Successfully :", ""))
        Return send
    End Function
    Function RemoveHTMLFull(ByRef strText) As String
        Dim TAGLIST
        TAGLIST = ";!--;!DOCTYPE;A;ACRONYM;ADDRESS;APPLET;AREA;B;BASE;BASEFONT;"
        TAGLIST += "BGSOUND;BIG;BLOCKQUOTE;BODY;BR;BUTTON;CAPTION;CENTER;CITE;CODE;"
        TAGLIST += "COL;COLGROUP;COMMENT;DD;DEL;DFN;DIR;DIV;DL;DT;EM;EMBED;FIELDSET;"
        TAGLIST += "FONT;FORM;FRAME;FRAMESET;HEAD;H1;H2;H3;H4;H5;H6;HR;HTML;I;IFRAME;IMG;"
        TAGLIST += "INPUT;INS;ISINDEX;KBD;LABEL;LAYER;LAGEND;LI;LINK;LISTING;MAP;MARQUEE;"
        TAGLIST += "MENU;META;NOBR;NOFRAMES;NOSCRIPT;OBJECT;OL;OPTION;P;PARAM;PLAINTEXT;"
        TAGLIST += "PRE;Q;S;SAMP;SCRIPT;SELECT;SMALL;SPAN;STRIKE;STRONG;STYLE;SUB;SUP;"
        TAGLIST += "TABLE;TBODY;TD;TEXTAREA;TFOOT;TH;THEAD;TITLE;TR;TT;U;UL;VAR;WBR;XMP;"

        Const BLOCKTAGLIST = ";APPLET;EMBED;FRAMESET;HEAD;NOFRAMES;NOSCRIPT;OBJECT;SCRIPT;STYLE;"

        Dim nPos1
        Dim nPos2
        Dim nPos3
        Dim strResult
        Dim strTagName As String = "aaaaaa"
        Dim bRemove
        Dim bSearchForBlock

        nPos1 = InStr(strText, "<")
        Do While nPos1 > 0
            nPos2 = InStr(nPos1 + 1, strText, ">")
            If nPos2 > 0 Then
                strTagName = Mid(strText, nPos1 + 1, nPos2 - nPos1 - 1)
                strTagName = Replace(Replace(strTagName, vbCr, " "), vbLf, " ")

                nPos3 = InStr(strTagName, " ")
                If nPos3 > 0 Then
                    'strTagName = Left(strTagName, nPos3 - 1)
                    strTagName = strTagName.Substring(0, nPos3 - 1)
                End If
                If strTagName.Substring(0, 1) = "/" Then
                    'If Left(strTagName, 1) = "/" Then
                    strTagName = Mid(strTagName, 2)
                    bSearchForBlock = False
                Else
                    bSearchForBlock = True
                End If

                If InStr(1, TAGLIST, ";" & strTagName & ";", vbTextCompare) > 0 Then
                    bRemove = True
                    If bSearchForBlock Then
                        If InStr(1, BLOCKTAGLIST, ";" & strTagName & ";", vbTextCompare) > 0 Then
                            nPos2 = Len(strText)
                            nPos3 = InStr(nPos1 + 1, strText, "</" & strTagName, vbTextCompare)
                            If nPos3 > 0 Then
                                nPos3 = InStr(nPos3 + 1, strText, ">")
                            End If

                            If nPos3 > 0 Then
                                nPos2 = nPos3
                            End If
                        End If
                    End If
                Else
                    bRemove = False
                End If

                If bRemove Then

                    strResult = strResult & strText.Substring(0, nPos1 - 1)
                    strText = Mid(strText, nPos2 + 1)
                Else

                    strResult = strResult & strText.Substring(0, nPos1)
                    strText = Mid(strText, nPos1 + 1)
                End If
            Else
                strResult = strResult & strText
                strText = ""
            End If

            nPos1 = InStr(strText, "<")
        Loop
        strResult = strResult & strText

        RemoveHTMLFull = strResult
        Return RemoveHTMLFull
    End Function
    Public Function GetDeliveryReport(ByVal User As String, ByVal password As String, ByVal JobNo As String) As String
        Dim stringResult As String = Nothing
        'Dim stringpost As System.Object = "User=" & User & "&passwd=" & password & "&SMS_Job_No=" & JobNo
        'Dim functionReturnValue As String = Nothing
        'functionReturnValue = ""
        'Dim objWebRequest As HttpWebRequest = Nothing
        'Dim objWebResponse As HttpWebResponse = Nothing
        'Dim objStreamWriter As StreamWriter = Nothing
        'Dim objStreamReader As StreamReader = Nothing
        'Try
        '    Dim stringResult As String = Nothing
        '    objWebRequest = DirectCast(WebRequest.Create(" http://www.smscountry.com/SMSCwebservice_SMS_GetDR.asp?"), HttpWebRequest)
        '    objWebRequest.Method = "POST"

        '    If (objProxy1 IsNot Nothing) Then
        '        objWebRequest.Proxy = objProxy1
        '    End If

        '    ' Use below code if you want to SETUP PROXY. 
        '    'Parameters to pass: 1. ProxyAddress 2. Port 
        '    'You can find both the parameters in Connection settings of your internet explorer.

        '    'Dim myProxy As New WebProxy("YOUR PROXY", PROXPORT)
        '    'myProxy.BypassProxyOnLocal = True
        '    'wrGETURL.Proxy = myProxy

        '    objWebRequest.ContentType = "application/x-www-form-urlencoded"

        '    objStreamWriter = New StreamWriter(objWebRequest.GetRequestStream())
        '    objStreamWriter.Write(stringpost)
        '    objStreamWriter.Flush()
        '    objStreamWriter.Close()

        '    objWebResponse = DirectCast(objWebRequest.GetResponse(), HttpWebResponse)
        '    objStreamReader = New StreamReader(objWebResponse.GetResponseStream())

        '    stringResult = objStreamReader.ReadToEnd()

        '    objStreamReader.Close()
        '    Return (stringResult)
        'Catch ex As Exception
        '    Return (ex.Message)
        'Finally
        '    If (objStreamWriter IsNot Nothing) Then
        '        objStreamWriter.Close()
        '    End If
        '    If (objStreamReader IsNot Nothing) Then
        '        objStreamReader.Close()
        '    End If
        '    objWebRequest = Nothing
        '    objWebResponse = Nothing
        '    objProxy1 = Nothing
        'End Try
        stringResult = "918109406350-9-7/1/2010 11:33:00 AM"
        Return (stringResult)
    End Function
    Public Function GetBalance(ByVal User As String, ByVal password As String) As String
        Dim stringResult As String = Nothing
        'Dim stringpost As System.Object = "User=" & User & "&passwd=" & password

        'Dim functionReturnValue As String = Nothing
        'functionReturnValue = ""

        'Dim objWebRequest As HttpWebRequest = Nothing
        'Dim objWebResponse As HttpWebResponse = Nothing
        'Dim objStreamWriter As StreamWriter = Nothing
        'Dim objStreamReader As StreamReader = Nothing
        'Try
        '    Dim stringResult As String = Nothing
        '    objWebRequest = DirectCast(WebRequest.Create(" http://www.smscountry.com/SMSCwebservice_User_GetBal.asp?"), HttpWebRequest)
        '    objWebRequest.Method = "POST"
        '    If (objProxy1 IsNot Nothing) Then
        '        objWebRequest.Proxy = objProxy1
        '    End If

        '    ' Use below code if you want to SETUP PROXY. 
        '    'Parameters to pass: 1. ProxyAddress 2. Port 
        '    'You can find both the parameters in Connection settings of your internet explorer.

        '    'Dim myProxy As New WebProxy("YOUR PROXY", PROXPORT)
        '    'myProxy.BypassProxyOnLocal = True
        '    'wrGETURL.Proxy = myProxy

        '    objWebRequest.ContentType = "application/x-www-form-urlencoded"
        '    objStreamWriter = New StreamWriter(objWebRequest.GetRequestStream())
        '    objStreamWriter.Write(stringpost)
        '    objStreamWriter.Flush()
        '    objStreamWriter.Close()
        '    objWebResponse = DirectCast(objWebRequest.GetResponse(), HttpWebResponse)
        '    objStreamReader = New StreamReader(objWebResponse.GetResponseStream())

        '    stringResult = objStreamReader.ReadToEnd()

        '    objStreamReader.Close()
        '    Return (stringResult)
        'Catch ex As Exception
        '    Return (ex.Message)
        'Finally
        '    If (objStreamWriter IsNot Nothing) Then
        '        objStreamWriter.Close()
        '    End If
        '    If (objStreamReader IsNot Nothing) Then
        '        objStreamReader.Close()
        '    End If
        '    objWebRequest = Nothing
        '    objWebResponse = Nothing
        '    objProxy1 = Nothing
        'End Try
        stringResult = "You have sufficient balance..."
        Return (stringResult)
    End Function
End Class

