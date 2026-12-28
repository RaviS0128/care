Imports System.Drawing.Image
Imports System.Drawing
Imports System.IO
Imports System.Text

Public Class ImgX
    Public Function ResizeImage(ByVal sourceImage As System.Drawing.Image, ByVal width As Integer, ByVal height As Integer) As System.Drawing.Image
        Dim oThumbNail As System.Drawing.Image = New Bitmap(sourceImage, width, height)
        Dim oGraphic As Graphics = Graphics.FromImage(oThumbNail)

        oGraphic.CompositingQuality = Drawing2D.CompositingQuality.HighQuality
        oGraphic.SmoothingMode = Drawing2D.SmoothingMode.HighQuality
        oGraphic.InterpolationMode = Drawing2D.InterpolationMode.HighQualityBicubic

        Dim oRectangle As New Rectangle(0, 0, width, height)
        oGraphic.DrawImage(sourceImage, oRectangle)

        ResizeImage = oThumbNail

        'oThumbNail.Dispose()
        oGraphic.Dispose()
    End Function
    Public Function CropImageSquare(ByVal sourceImage As System.Drawing.Image, ByVal x As Integer, ByVal y As Integer, ByVal width As Integer, ByVal height As Integer, ByVal outputSize As Integer) As System.Drawing.Image
        Dim oThumbNail As System.Drawing.Image = New Bitmap(sourceImage, outputSize, outputSize)
        Dim oGraphic As Graphics = Graphics.FromImage(oThumbNail)

        oGraphic.CompositingQuality = Drawing2D.CompositingQuality.HighQuality
        oGraphic.SmoothingMode = Drawing2D.SmoothingMode.HighQuality
        oGraphic.InterpolationMode = Drawing2D.InterpolationMode.HighQualityBicubic

        Dim srcRect As New Rectangle(x, y, width, height)
        Dim destRect As New Rectangle(0, 0, outputSize, outputSize)

        oGraphic.DrawImage(sourceImage, destRect, srcRect, System.Drawing.GraphicsUnit.Pixel)

        CropImageSquare = oThumbNail

        'oThumbNail.Dispose()
        oGraphic.Dispose()
    End Function

    
End Class
