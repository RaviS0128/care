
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
Imports System.Web.Script.Serialization
Imports System.Collections.Generic

Public Class clsSmsCommon
    Private objProxy1 As WebProxy = Nothing
    Public Function SendSMS(ByVal User As String, ByVal password As String, ByVal Mobile_Number As String, ByVal Message As String, Optional ByVal MType As String = "N", Optional ByVal DR As String = "N", Optional ByVal DND As Integer = 0) As String
        Try
            Dim stringResult As String = ""
            Dim SenderId As String
            SenderId = ""
            If DND >= 0 Then
                stringResult = SendBulkSms(User, password, Mobile_Number, Message, , "Y")
            Else
                '  Dim stringpost As System.Object = "User=" & User & "&passwd=" & password & "&mobilenumber=" & Mobile_Number & "&message=" & Message & "&sid=" & SenderId & "&MTYPE=" & MType & "&DR=" & DR
                Dim stringpost As System.Object = "http://sms.osrinfotech.in/rest/services/sendSMS/sendGroupSms?AUTH_KEY=ab3f47f8841d64f7eb45ed2553d3628&message=" & Message & "&senderId=OSRBPL&routeId=1&mobileNos=" & Mobile_Number & "&smsContentType=english"
                Dim functionReturnValue As String = Nothing
                functionReturnValue = ""
                Dim objWebRequest As HttpWebRequest = Nothing
                Dim objWebResponse As HttpWebResponse = Nothing
                Dim objStreamWriter As StreamWriter = Nothing
                Dim objStreamReader As StreamReader = Nothing
                Try
                    objWebRequest = DirectCast(WebRequest.Create("#?"), HttpWebRequest)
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

            Return (stringResult)

        Catch ex As Exception

        End Try
    End Function
    Public Function SendBulkSms(ByVal User As String, ByVal password As String, ByVal Mobile_Number As String, ByVal Message As String, Optional ByVal MType As String = "N", Optional ByVal DR As String = "N") As String
        Try
            Dim req As WebRequest = Nothing
            Dim send As String = ""
            Dim Sender As String = ""
            User = ""
            password = ""
            Sender = ""
            ' req = WebRequest.Create("#?uname=" + User + "&pass=" + password + "&mobile=" & Mobile_Number & "&msg=" & Message & "&sender=" & Sender)
            req = WebRequest.Create("http://sms.osrinfotech.in/rest/services/sendSMS/sendGroupSms?AUTH_KEY=ab3f47f8841d64f7eb45ed2553d3628&message=" & Message & "&senderId=OSRBPL&routeId=1&mobileNos=" & Mobile_Number & "&smsContentType=english")
            Dim resp As WebResponse = req.GetResponse()
            Dim reader As New StreamReader(resp.GetResponseStream())
            send = reader.ReadToEnd
            send = RemoveHTMLFull(send.Replace("Messages Submitted Successfully :", ""))
            Return send

        Catch ex As Exception

        End Try
    End Function
    Function RemoveHTMLFull(ByRef strText) As String
        Try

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

        Catch ex As Exception

        End Try
    End Function
    Public Function GetDeliveryReport(ByVal User As String, ByVal password As String, ByVal JobNo As String) As String
        Dim stringResult As String = Nothing
        stringResult = "918109006350-9-7/1/2016 11:33:00 AM"

        Return (stringResult)
    End Function
    Public Function GetBalance(ByVal User As String, ByVal password As String) As String
        Dim stringResult As String = Nothing
        stringResult = " Sufficient balance"
        Return (stringResult)
    End Function
    'Public Function GetMainBalance(ByVal User As String, ByVal password As String) As String
    '    Try

    '        Dim stringResult As String = Nothing
    '        Dim reqforbalance As WebRequest = Nothing
    '        reqforbalance = WebRequest.Create("http://sms.osrinfotech.in/rest/services/sendSMS/getClientRouteBalance?AUTH_KEY=ab3f47f8841d64f7eb45ed2553d3628&clientId=1712")
    '        Dim resp As WebResponse = reqforbalance.GetResponse()
    '        Dim reader As New StreamReader(resp.GetResponseStream())
    '        stringResult = reader.ReadToEnd
    '        Return stringResult
    '        'stringResult = " Sufficient balance"
    '        Return (stringResult)

    '    Catch ex As Exception

    '    End Try
    'End Function
    'Public Function getBalance1(ByVal iSMSusername As String, ByVal iSMSpassword As String) As String
    '    Dim url As New System.Uri("http://sms.osrinfotech.in/rest/services/sendSMS/getClientRouteBalance?AUTH_KEY=ab3f47f8841d64f7eb45ed2553d3628&clientId=1712")
    '    Dim req As System.Net.WebRequest
    '    req = System.Net.WebRequest.Create(url)
    '    Dim resp As System.Net.WebResponse
    '    Try
    '        resp = req.GetResponse()
    '        Dim reader As StreamReader = New StreamReader(resp.GetResponseStream())
    '        Dim sb As New StringBuilder()

    '        Dim balance_str As String = reader.ReadToEnd()
    '        Dim json = New JavaScriptSerializer().Serialize(balance_str)
    '        Dim data = New JavaScriptSerializer().Deserialize(Of Object)(json)

    '        resp.Close()
    '        req = Nothing
    '        Return data
    '    Catch ex As Exception
    '        req = Nothing
    '        Return ""
    '    End Try

    'End Function

End Class
