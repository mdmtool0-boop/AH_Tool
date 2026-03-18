Imports System.IO
Imports System.IO.Ports
Imports System.Text
Imports System.Threading

Namespace AH_Tools.Unisoc.api
    Public Class PortIO
        Public Shared serialPort As SerialPort
        Public Shared PortCOMDiag As String = String.Empty
        Public Shared resp As Byte() = New Byte(0) {}
        Public Shared DataReadFlash As Byte() = New Byte(0) {}

        Public Shared Sub PortOpen(PortCOMDiag As String)
            serialPort = New SerialPort(PortCOMDiag)
            serialPort.BaudRate = 115200
            serialPort.Parity = Parity.None
            serialPort.Handshake = Handshake.None
            serialPort.DataBits = 8
            serialPort.StopBits = StopBits.One
            serialPort.Open()
        End Sub

        Public Shared Sub PortClose()
            If serialPort.IsOpen Then
                serialPort.Close()
                serialPort.Dispose()
            End If
        End Sub

        Public Shared Function PortRead() As Byte()
            If Not serialPort.IsOpen Then
                Return New Byte(0) {}
            End If
            Dim numBytes As Integer = serialPort.BytesToRead
            Dim buffer = New Byte(numBytes - 1) {}
            serialPort.BaseStream.ReadAsync(buffer, 0, numBytes)
            Return buffer
        End Function

        Private Shared Sub raiseAppSerialDataEvent(received As Byte())
            Throw New NotImplementedException()
        End Sub

        Public Shared Sub PortWrite(request As Byte())
            If serialPort.IsOpen Then
                serialPort.Write(request, 0, request.Length)
                Thread.Sleep(15)
            End If
        End Sub

        Public Shared Function MergeBytes(First As String, Data As Byte(), Last As String) As Byte()
            Dim b1 = StringToByteArray(First)
            Dim b2 = Data
            Dim b3 = StringToByteArray(Last)
            Dim s = New MemoryStream()
            s.Write(b1, 0, b1.Length)
            s.Write(b2, 0, b2.Length)
            s.Write(b3, 0, b3.Length)
            Dim b4 = s.ToArray()
            Return b4
        End Function

        Public Shared Function StringToByteArray(hex As String) As Byte()
            hex = hex.Replace(" ", String.Empty).Replace("-", String.Empty)

            Dim bytes = New Byte(hex.Length / 2 - 1) {}

            For i = 0 To bytes.Length - 1
                bytes(i) = Convert.ToByte(hex.Substring(i * 2, 2), 16)
            Next

            Return bytes
        End Function

        Public Shared Function TakeByte(source As Byte(), start As Integer, length As Integer) As Byte()
            Return (From element In source Select element).Skip(start).Take(length).ToArray()
        End Function

        Public Shared Function HexStringToAscii(hex As String) As String
            hex = hex.Replace(" ", String.Empty)
            Dim bytes = New Byte(hex.Length / 2 - 1) {}
            For i = 0 To bytes.Length - 1
                bytes(i) = Convert.ToByte(hex.Substring(i * 2, 2), 16)
            Next
            Dim asciiString = Encoding.ASCII.GetString(bytes)
            Return asciiString
        End Function

        Public Shared Function ReverseBytes(value As String) As String
            Dim reversed = String.Empty
            For i = value.Length - 2 To 0 Step -2
                reversed += value.Substring(i, 2)
            Next
            Return reversed
        End Function
    End Class

End Namespace
