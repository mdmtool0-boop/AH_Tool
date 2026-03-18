Imports System.IO
Imports System.IO.Ports
Imports AH_Tools.ColokToolUI
Public Class ImageFlasher
    Private Const BAUDRATE As Integer = 115200
    Private Const MAX_DATA_LEN As Integer = &H400
    Private Shared ReadOnly headframe As Byte() = New Byte() {&HFE, &H0, &HFF, &H1}
    Private Shared ReadOnly dataframe As Byte() = New Byte() {&HDA}
    Private Shared ReadOnly tailframe As Byte() = New Byte() {&HED}
    Private port As SerialPort
    Public Sub Open(portName As String)
        port = New SerialPort With {
            .PortName = portName,
            .BaudRate = BAUDRATE,
            .DtrEnable = True,
            .RtsEnable = True,
            .ReadTimeout = 30000,
            .WriteTimeout = 30000
        }
        port.Open()
    End Sub
    Public Sub Close()
        If port IsNot Nothing AndAlso port.IsOpen Then
            port.Close()
            port.Dispose()
            port = Nothing
        End If
    End Sub
    Public Sub WriteData(data As Byte())
        Try
            port.Write(data, 0, data.Length)
        Catch __unusedException1__ As Exception
        End Try
    End Sub
    Public Function Write(x As Byte(), address As UInteger) As Boolean
        Using stream = New MemoryStream(x, FileMode.Open, FileAccess.Read)
            Dim length = CInt(stream.Length)
            Dim nframes = length / (MAX_DATA_LEN + If(length Mod MAX_DATA_LEN > 0, 1, 0))
            Dim n = 0
            Dim buffer = New Byte(1023) {}
            SendHeadFrame(length, address)
            While length > MAX_DATA_LEN
                stream.Read(buffer, 0, MAX_DATA_LEN)
                SendDataFrame(n + 1, buffer)
                n += 1
                length -= MAX_DATA_LEN
                If n Mod If(nframes > 250, 10, 3) = 0 Then
                    ProcessBar1(100.0F * n / nframes, 100)
                    ProcessLog("Writing Block " & Passhex(Hex(nframes)))
                End If
            End While
            If length > 0 Then
                buffer = New Byte(length - 1) {}
                stream.Read(buffer, 0, length)
                SendDataFrame(n + 1, buffer)
            End If
            ProcessBar1(100, 100)
            SendTailFrame(n + 2)
            Return True
        End Using
    End Function

    Private Sub SendHeadFrame(length As Integer, address As UInteger)
        Dim data = New List(Of Byte)(headframe)
        data.AddRange(BitConverter.GetBytes(length).Reverse())
        data.AddRange(BitConverter.GetBytes(address).Reverse())
        SendFrame(data.ToArray())
    End Sub

    Private Sub SendDataFrame(n As Integer, data As Byte())
        Dim frame = New List(Of Byte)(dataframe) From {n And &HFF, Not n And &HFF}
        frame.AddRange(data)
        SendFrame(frame.ToArray())
    End Sub

    Private Sub SendTailFrame(n As Integer)
        Dim frame = New List(Of Byte)(tailframe) From {n And &HFF, Not n And &HFF}
        SendFrame(frame.ToArray())
    End Sub

    Private Sub SendFrame(data As Byte())
        Dim crcs = CRC.GetChecksum(data)
        Dim frameList = New List(Of Byte)(data) From {crcs >> 8 And &HFF, crcs And &HFF}
        Dim count = frameList.Count()
        Dim frame = frameList.ToArray()
        port.Write(frame, 0, count)
        port.DiscardInBuffer()
        port.DiscardOutBuffer()
    End Sub
End Class
