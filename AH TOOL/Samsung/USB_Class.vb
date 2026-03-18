Imports System.IO.Ports
Imports System.Threading
Imports AH_Tools.ColokToolUI
Namespace AH_Tools.Samsung
    Public Class USB_Class
        Public Shared seriall As New SerialPort()
        Private Const BAUDRATE As Integer = 115200
        Public Shared Function IsOpen(portName As String) As Boolean
            seriall = New SerialPort With {
                .PortName = portName,
                .BaudRate = BAUDRATE,
                .DtrEnable = True,
                .RtsEnable = True,
                .ReadTimeout = 1000,
                .WriteTimeout = 1000
            }
            Try
                Call seriall.Open()
                If seriall.IsOpen Then
                    Return True
                Else
                    Return False
                End If

            Catch
                Return False
            End Try

        End Function
        Public Shared Sub IsClose()
            Try
                If seriall IsNot Nothing Then
                    Call seriall.Close()
                    Call seriall.Dispose()
                    seriall = Nothing
                End If

            Catch
            End Try
        End Sub
        Public Shared Function Shell(cmd As String) As String
            Dim text = String.Empty
            Try
                If seriall Is Nothing Then
                    ProcessBar1(100, 100)
                    Return "ERROR"
                End If
                seriall.WriteLine(cmd)
                Dim pos = 0
                Dim delay = 10
                While Not text.Contains(vbLf & "OK") AndAlso Not text.Contains(vbLf & "ERROR") AndAlso Not text.Contains("FAIL")
                    Try
                        Thread.Sleep(delay)
                        If all_woker.worker.CancellationPending Then
                            ProcessBar1(100, 100)
                            Return "ERROR"
                        End If
                        text = seriall.ReadExisting()
                        Console.WriteLine(text)
                        If String.IsNullOrEmpty(text) Then
                            delay += 10
                        End If
                        pos += 5
                        If pos > 100 Then
                            pos = 0
                        End If
                        ProcessBar1(pos, 100)
                    Catch
                        ProcessBar1(100, 100)
                        Return "ERROR"
                    End Try
                End While
            Catch
                ProcessBar1(100, 100)
                Return "ERROR"
            End Try
            Return text
        End Function
        Public Shared Function Shell_(cmd As String) As Boolean
            Dim text = String.Empty
            Try
                If seriall Is Nothing Then
                    Return False
                End If
                seriall.WriteLine(cmd)
                Dim pos = 0
                Dim delay = 10
                While String.IsNullOrEmpty(text)
                    Try
                        Thread.Sleep(delay)
                        If all_woker.worker.CancellationPending Then
                            Return False
                        End If
                        text = seriall.ReadExisting()
                        If String.IsNullOrEmpty(text) Then
                            delay += 10
                        Else
                            Console.WriteLine(text)
                        End If
                        pos += 5
                        If pos > 100 Then pos = 0
                        ProcessBar1(pos, 100)
                    Catch
                        Return False
                    End Try
                End While
                Return True
            Catch
                Return False
            End Try
        End Function
        Public Shared Function Shells(cmd As String, timeout As Integer) As String
            Dim text = String.Empty
            Dim stopwatch As Stopwatch = New Stopwatch()
            stopwatch.Start()
            seriall.WriteLine(cmd)
            Do
                Try
                    text = seriall.ReadExisting()
                Catch
                    Exit Do
                End Try
            Loop While Not text.Contains(vbLf & "OK") AndAlso Not text.Contains(vbLf & "ERROR") AndAlso Not text.Contains("FAIL") AndAlso stopwatch.ElapsedMilliseconds <= timeout
            Return text
        End Function


        Public Shared Function Readstring(text As String, cmd As String, path As String) As String
            If Not text.Contains(cmd) Then Return String.Empty
            If Not text.Contains(path) Then Return String.Empty
            Dim i = text.IndexOf(cmd) + cmd.Length
            Dim k = text.IndexOf(path, i)
            If k = -1 Then Return ""
            If Equals(path, "") Then Return text.Substring(i)
            Return text.Substring(i, k - i)
        End Function
        Private Shared list As String(,) = New String(9, 1) {
            {" Model : ", "MN"},
            {" CSC : ", "PRD"},
            {" version : ", "VER"},
            {" IMEI : ", "IMEI"},
            {" SN : ", "SN"},
            {" Phone Number : ", "PN"},
            {" MCC : ", "MCC"},
            {" MNC : ", "MNC"},
            {" USB mode : ", "CON"},
            {" Unique number : ", "UN"}}
        Private Shared model As String(,) = New String(5, 1) {
            {" Model : ", "MN"},
            {" Produk : ", "PRD"},
            {" IMEI : ", "IMEI"},
            {" Serial Num : ", "SN"},
            {" UN : ", "UN"},
            {" SWVER : ", "VER"}}
        Public Shared Function readlistinfo(text As String) As Boolean
            Try
                For i = 0 To list.GetLength(0) - 1
                    Dim found = Readstring(text, list(i, 1) & "(", ");")
                    If Not String.IsNullOrEmpty(found) Then
                        If i = 2 Then
                            Dim version = found.Split("/"c)
                            RichLogs(" ⦁ AP version : ", Color.White, False, False)
                            RichLogs(If(version(0), ""), Color.DeepSkyBlue, True, True)
                            RichLogs(" ⦁ BL version : ", Color.White, False, False)
                            RichLogs(If(version(2), ""), Color.DeepSkyBlue, True, True)
                            RichLogs(" ⦁ CP version : ", Color.White, False, False)
                            RichLogs(If(version(3), ""), Color.DeepSkyBlue, True, True)
                            RichLogs(" ⦁ CSC version : ", Color.White, False, False)
                            RichLogs(If(version(1), ""), Color.DeepSkyBlue, True, True)
                        Else

                            RichLogs(" ⦁ " & list(i, 0), Color.White, False, False)
                            RichLogs(found, Color.DeepSkyBlue, True, True)
                        End If
                        Console.WriteLine(i)
                    End If
                Next
                Return True
            Catch
                Return False
            End Try
        End Function
        Public Shared Function Readdevices(respons As String) As Boolean
            Try
                Dim country = ""
                For i = 0 To model.GetLength(0) - 1
                    Dim text = Readstring(respons, model(i, 1) & "(", ");")
                    If Not String.IsNullOrEmpty(text) Then
                        RichLogs(model(i, 0), Color.White, False, False)
                        RichLogs(" ⦁ " & text, Color.DeepSkyBlue, True, True)
                    End If
                Next
                Return True
            Catch
                Return False
            End Try
        End Function


        Public Shared Function Readstring2(text As String, cmd As String, path As String) As String
            If Not text.Contains(cmd) Then Return String.Empty
            If Not text.Contains(path) Then Return String.Empty
            Dim i = text.IndexOf(cmd) + cmd.Length
            Dim k = text.IndexOf(path, i)
            If k = -1 Then Return ""
            If Equals(path, "") Then Return text.Substring(i)
            Return text.Substring(i, k - i)
        End Function
        Private Shared list2 As String(,) = New String(9, 1) {
            {" Model : ", "MN"},
            {" CSC : ", "PRD"},
            {" version : ", "VER"},
            {" IMEI : ", "IMEI"},
            {" SN : ", "SN"},
            {" Phone Number : ", "PN"},
            {" MCC : ", "MCC"},
            {" MNC : ", "MNC"},
            {" USB mode : ", "CON"},
            {" Unique number : ", "UN"}}
        Private Shared model2 As String(,) = New String(5, 1) {
            {" Model : ", "MN"},
            {" Produk : ", "PRD"},
            {" IMEI : ", "IMEI"},
            {" Serial Num : ", "SN"},
            {" UN : ", "UN"},
            {" SWVER : ", "VER"}}
        Public Shared Function readlistinfo2(text As String) As Boolean
            Try
                For i = 0 To list.GetLength(0) - 1
                    Dim found = Readstring2(text, list2(i, 1) & "(", ");")
                    If Not String.IsNullOrEmpty(found) Then
                        If i = 2 Then
                            Dim version = found.Split("/"c)
                        Else
                            RichLogs(" ⦁ " & list2(i, 0), Color.White, False, False)
                            RichLogs(found, Color.DeepSkyBlue, True, True)
                        End If
                        Console.WriteLine(i)
                    End If
                Next
                Return True
            Catch
                Return False
            End Try
        End Function
    End Class
End Namespace
