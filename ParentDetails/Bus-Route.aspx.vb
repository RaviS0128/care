Imports Microsoft.VisualBasic
Imports System.Data.OleDb
Imports System.Data
Imports System.Data.SqlClient
Imports AjaxControlToolkit
Partial Class ParentDetails_Bus_Route
    Inherits System.Web.UI.Page
    Dim Dreader As System.Data.SqlClient.SqlDataReader
    Dim YrId, StId As Integer
    Dim obj As New clsCommon()
    Public Sub GetTitleDetails()
        Try

            YrId = obj.GetActiveAcadmicYear
            StId = obj.GetStudentField_ofStudent_FromParent("StID", User.Identity.Name, YrId)
            Dreader = obj.FatchDataFromTable("Select  * from RouteView where StID=" & StId)

            While Dreader.Read()

                If IsDBNull(Dreader("BusRouteNO")) = False Then
                    LBLBusroute.Text = Dreader("BusRouteNO")
                End If
                If IsDBNull(Dreader("RouteDescription")) = False Then
                    LBLRoutedesc.Text = Dreader("RouteDescription")
                End If
                If IsDBNull(Dreader("MorningBusTiming")) = False Then
                    LBLDepTime.Text = Dreader("MorningBusTiming")
                End If
                If IsDBNull(Dreader("AfternoonBusTiming")) = False Then
                    LBLArrivalTime.Text = Dreader("AfternoonBusTiming")
                End If
                If IsDBNull(Dreader("DriverName")) = False Then
                    LBLDriverName.Text = Dreader("DriverName")
                End If
                If IsDBNull(Dreader("DriverConactNO")) = False Then
                    LblDriverMob.Text = Dreader("DriverConactNO")
                End If
                If IsDBNull(Dreader("RouteInchargeName")) = False Then
                    LBLIncharge.Text = Dreader("RouteInchargeName")
                End If
                If IsDBNull(Dreader("RouteInchargeMob")) = False Then
                    LBLInchargeMob.Text = Dreader("RouteInchargeMob")
                End If
                '___________________________________________________________________

                If IsDBNull(Dreader("BusstopNo")) = False Then
                    LBLBusStopNo.Text = Dreader("BusstopNo")
                End If
                If IsDBNull(Dreader("arrivalTimeMorning")) = False Then
                    LBLMornigATime.Text = Dreader("arrivalTimeMorning")
                End If
                If IsDBNull(Dreader("arrivalTimeAfterNoon")) = False Then
                    LBLAfterNoonAT.Text = Dreader("arrivalTimeAfterNoon")
                End If
                If IsDBNull(Dreader("BusStopName")) = False Then
                    lblBusstandname.Text = Dreader("BusStopName")
                End If

                'If IsDBNull(Dreader("mainmapImage")) = False Then
                '    LblPic.Text = "<center><div style='padding:5px; background-color:SILVER;margin:5px; height:auto; width:auto;font-family: Arial; font-size:small ;'><img src='/main/RouteImages/" & Dreader("mainmapImage") & "' border=1  /> </div></center>"
                'End If
                '___________________________________________________________________________

                Try
                    GoogleMap1.Markers(0).Latitude = Dreader("StopX").ToString()
                    GoogleMap1.Markers(0).Longitude = Dreader("StopY").ToString()
                    GoogleMap1.Latitude = Dreader("StopX").ToString()
                    GoogleMap1.Longitude = Dreader("StopY").ToString()
                Catch ex As Exception

                End Try

            End While
            obj.CloseConnection()
            obj = Nothing

        Catch ex As Exception

        End Try
    End Sub
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

        If IsPostBack <> True Then
            GetTitleDetails()
        End If

    End Sub
End Class
