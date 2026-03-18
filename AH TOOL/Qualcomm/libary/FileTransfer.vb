Imports System.IO
Imports AH_Tools.AH_Tools.usb

Namespace AH_Tools.Qualcomm.libary
    Public Class FileTransfer
        Protected stream As Stream
        Public filePath() As Byte
        Public fileLength As Long
        Public Sub New(ByVal filePath() As Byte)
            Me.filePath = filePath
            If filePath.Length > 0 Then
                Me.filePath = filePath
                stream = New MemoryStream(filePath)
            End If
        End Sub
        Public Function transfer(ByVal offset As Integer, ByVal size As Integer) As Integer
            Dim n As Integer
            Dim read() As Byte = BytesFromFile(offset, size, n)
            If winUsb.writeqc(read) Then
                Return n
            Else
                Return n
            End If
        End Function
        Public Function BytesFromFile(ByVal offset As Long, ByVal size As Integer, <System.Runtime.InteropServices.Out()> ByRef n As Integer) As Byte()
            Dim array(size - 1) As Byte
            stream.Seek(offset, SeekOrigin.Begin)
            n = stream.Read(array, 0, size)
            Return array
        End Function
    End Class
End Namespace
