Imports AH_Tools.AH_Tools.Mediatek
Imports AH_Tools.ColokToolUI.Xtra_Mod

Namespace AH_Tools.usb
    Public Class winUsb
        Public Shared devices As New SerialDevices()

        Public Shared Function Open(ByVal PortName As String, ByVal Timeout As Integer) As Boolean
            devices = New SerialDevices() With {
                .PortName = PortName,
                .BaudRate = 921600,
                .Timeout = Timeout,
                .max_to_read = &H100000,
                .max_to_write = &H100000,
                .readTimeout = 1000,
                .writeTimeout = 1000
            }
            devices.Open()
            Return devices.IsOpen
        End Function
        Public Shared Function IsOpen(ByVal PortName As String, Optional ByVal Timeout As Integer = 100) As Boolean ', int Timeout = 20
            devices = New SerialDevices() With {
                .PortName = PortName,
                .BaudRate = 921600,
                .Timeout = Timeout,
                .max_to_read = &H200000,
                .max_to_write = &H200000,
                .readTimeout = 1000,
                .writeTimeout = 1000
            }
            devices.Open()
            Return devices.IsOpen
        End Function

        Public Shared Function writeqc(ByVal send() As Byte) As Boolean ' For-qcom
            Return devices.write(send)
        End Function
        Public Shared Function readqc(Optional ByVal setting As Boolean = False) As Byte() ' For-qcom
            Return devices.read(setting)
        End Function
        Public Shared Function writemtk(ByVal send() As Byte) As Boolean ' For-MTK
            Return devices.writeusb(send)
        End Function
        Public Shared Function ReadWordAsync(ByVal little As Boolean) As UShort ' For-Meta
            Dim buff(1) As Byte
            ReadAsync(buff, 0, buff.Length)
            If little Then
                buff = buff.Reverse().ToArray()
            End If
            Return BitConverter.ToUInt16(buff, 0)
        End Function
        Public Shared Function ReadmetaAsync(ByVal little As Boolean) As Byte() ' For-Meta
            Dim buff(1) As Byte
            ReadAsync(buff, 0, buff.Length)
            If little Then
                buff = buff.Reverse().ToArray()
            End If
            Return buff
        End Function
        Public Shared Function ReadAsync(ByVal buffer() As Byte, ByVal offset As Integer, ByVal length As Integer) As Integer
            Dim readTask As Integer = devices.ReadData(buffer, length)
            If readTask > 0 Then
                Return readTask
            End If
            Throw New InvalidOperationException("Port not connected")
            Return 0
        End Function
        Public Shared Function readmtk(ByVal tempread As Integer) As Byte() ' For-MTK
            Return devices.readusb(tempread)
        End Function
        Public Shared Sub IsClose()
            devices.Dispose()
        End Sub
        Public Shared Function serial_handshake(Optional ByVal status() As Byte = Nothing) As Boolean
            Dim i As Integer = 0
            Dim startcmd() As Byte = {&HA0, &HA, &H50, &H5}
            Dim lenght As Integer = startcmd.Length
            Dim retry As Integer = 0
            Do While i < lenght
                Try
                    writemtk(New Byte() {startcmd(i)})
                    status = readmtk(1)
                    If status IsNot Nothing AndAlso status(0) = CByte(Not startcmd(i) And &HFF) Then
                        i += 1
                    Else
                        If all_woker.worker.CancellationPending Then
                            Return False
                        End If
                        devices.DiscardInBuffer()
                        devices.DiscardOutBuffer()
                        If retry = 10 Then
                            IsClose()
                            Return False
                        End If
                        retry += 1
                    End If
                Catch
                    Return False
                End Try
            Loop
            Return True
        End Function
        Public Shared Function echo_meta(ByVal Arg As Object) As Boolean
            Dim data() As Byte
            If IsNumber(Arg) Then
                data = StructConverter.Pack(">I", New Object() {Arg})
            Else
                data = DirectCast(Arg, Byte())
            End If
            writemtk(data)
            Dim tmp = readmtk(data.Length)
            If tmp Is Nothing OrElse Not tmp.SequenceEqual(data) Then
                Return False
            End If
            Return True
        End Function
        Public Shared Function IsNumber(ByVal value As Object) As Boolean
            Return TypeOf value Is SByte OrElse TypeOf value Is Byte OrElse TypeOf value Is Short OrElse TypeOf value Is UShort OrElse TypeOf value Is Integer OrElse TypeOf value Is UInteger OrElse TypeOf value Is Long OrElse TypeOf value Is ULong OrElse TypeOf value Is Single OrElse TypeOf value Is Double OrElse TypeOf value Is Decimal
        End Function
        Public Shared Function echo(ByVal data As Object, Optional ByVal size As Integer = 1) As Boolean
            If size < 4 Then
                data = New Byte() {CByte(DirectCast(data, Integer))}
            Else
                data = BitConverter.GetBytes(DirectCast(data, Integer)).Reverse().ToArray()
            End If
            For Each val As Byte() In New List(Of Byte()) From {DirectCast(data, Byte())}
                writemtk(val)
                Dim tmp() As Byte = readmtk(size)
                If tmp IsNot Nothing AndAlso val.SequenceEqual(tmp) Then
                    Return True
                End If
            Next val
            Return False
        End Function
        Public Shared Function usb_filterlib(ByVal hardwareid As String) As Boolean
            Dim pathx As String = System.IO.Path.Combine(System.IO.Path.GetDirectoryName(System.Reflection.Assembly.GetExecutingAssembly().Location), If(IntPtr.Size * 8 = 32, $"{IO.Path.Combine(Application.StartupPath, "data")}\usb_driver\MS64", $"{IO.Path.Combine(Application.StartupPath, "data")}\usb_driver\MS32"), "install.exe")
            Dim cmd As String = $"install ""--device={hardwareid}"""
            Console.WriteLine(cmd)
            Dim processStartInfo As New ProcessStartInfo(pathx, cmd) With {
                .CreateNoWindow = True,
                .WindowStyle = ProcessWindowStyle.Hidden,
                .UseShellExecute = False,
                .RedirectStandardError = True,
                .RedirectStandardOutput = True
            }
            Dim process As Process = System.Diagnostics.Process.Start(processStartInfo)
            process.WaitForExit()
            Return process.ExitCode = 0
        End Function
    End Class
End Namespace
