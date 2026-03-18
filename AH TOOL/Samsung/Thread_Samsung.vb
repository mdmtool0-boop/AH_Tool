Imports System.ComponentModel
Imports System.IO
Imports System.IO.Ports
Imports System.Threading
Imports AH_Tools.ColokToolUI

Namespace AH_Tools.Samsung
    Public Class Thread_Samsung
        Public Shared Function ReadInfoDLMSamsung() As String
            Using serialPort = USB_Class.seriall
                Try
                    RichLogs("Reading device info... ", Color.White, False, False)
                    Dim response As String = odinInfo(serialPort, "DVIF", 2000)
                    If response.Contains("@#") Then
                        RichLogs("OK", Color.GreenYellow, True, True)
                        Dim infoArray = New String(9, 1) {
                            {"Model", "MODEL"},
                            {"CSC", "SALES"},
                            {"AP version", ";VER"},
                            {"FWVER", "FWVER"},
                            {"Unique number", "UN"},
                            {"Storage", "CAPA"},
                            {"Vendor", "VENDOR"},
                            {"Disk", "PRODUCT"},
                            {"DID", "DID"},
                            {"TMU_TEMP", "TMU_TEMP"}
                        }
                        For i = 0 To infoArray.GetLength(0) - 1
                            If response.Contains(infoArray(i, 1)) Then
                                Dim extractedValue As String = ExtractSubstring(response, infoArray(i, 1) & "=", ";")
                                If Equals(extractedValue, "") Then
                                    extractedValue = ExtractSubstring(response, infoArray(i, 1) & "=", "@#")
                                End If
                                If Not String.IsNullOrEmpty(extractedValue) Then
                                    RichLogs(" ⦁ " & infoArray(i, 0) & " : ", Color.White, False, False)
                                    RichLogs(extractedValue, Color.DeepSkyBlue, True, True)
                                End If
                            End If
                        Next
                        RichLogs(" ⦁ Firmware : ", Color.White, False, False)
                        RichLink("https://samfw.com/firmware/" & ExtractSubstring(response, "MODEL=", ";").ToString().ToString() & "/" + ExtractSubstring(response, "SALES=", ";"), Color.DeepSkyBlue)
                        Return response
                    End If
                    RichLogs("failed", Color.Red, True, True)
                    Return String.Empty
                Catch ex As UnauthorizedAccessException
                    RichLogs("failed", Color.Red, True, True)
                    Return Nothing
                Catch ex2 As Exception
                    RichLogs("failed", Color.Red, True, True)
                    Return Nothing
                End Try
            End Using
        End Function
        Private Shared Function odinInfo(ByVal serialPort As SerialPort, ByVal command As String, ByVal Optional timeout As Integer = 3000) As String
            If Not serialPort.IsOpen Then
                Return Nothing
            End If
            serialPort.WriteLine("DVIF")
            Dim response = ""
            Dim stopwatch As Stopwatch = New Stopwatch()
            stopwatch.Start()
            Do
                Thread.Sleep(50)
                If Not serialPort.IsOpen Then
                    Exit Do
                End If
                Try
                    response = serialPort.ReadExisting()
                Catch ex As Exception
                    Exit Do
                End Try
            Loop While Not response.Contains("@#") AndAlso Not response.Contains(vbLf & "ERROR") AndAlso stopwatch.ElapsedMilliseconds <= timeout
            Console.WriteLine(response)
            Return response
        End Function
        Public Shared flashTotalSize As Long
        Public Shared flashFlashedSize As Long
        Public Shared Sub ExtractFirmwareFiles(ByVal filePath As String, ByRef totalSize As Long, ByRef firmwareObjects As List(Of ObjectFirmwares))
            Dim arguments = "l """ & filePath & """ -slt"
            Dim process As Process = New Process()
            Dim startInfo As ProcessStartInfo = New ProcessStartInfo With {
                .FileName = CurDir() & "/data/7z/7z.exe",
                .Arguments = arguments,
                .RedirectStandardOutput = True,
                .UseShellExecute = False,
                .CreateNoWindow = True
            }
            process.StartInfo = startInfo
            process.Start()
            Dim output = ""
            Dim stopwatch As Stopwatch = New Stopwatch()
            stopwatch.Start()
            While True
                If Not process.HasExited Then
                    If stopwatch.ElapsedMilliseconds <= 10000L Then
                        Thread.Sleep(100)
                        output += process.StandardOutput.ReadToEnd()
                        Continue While
                    End If
                    process.Kill()
                    Exit While
                End If
                process.Dispose()
                If Not output.Contains("----------") Then
                    Exit While
                End If
                Dim outputSubstring As String = ExtractSubstring(output, "----------", "")
                Dim outputSections = outputSubstring.Split(New String(0) {vbCrLf & vbCrLf}, StringSplitOptions.None)
                Dim fileExtensions = New String(5) {".img", ".lz4", "ext4", ".bin", ".mbn", "ext2"}
                For Each section In outputSections
                    If section.Contains("Path = ") Then
                        Dim firmwareObject As ObjectFirmwares = New ObjectFirmwares()
                        If ExtractSubstring(section, "Folder = ", vbCrLf) Is "+" Then
                            Exit For
                        End If
                        Dim fileName As String = ExtractSubstring(section, "Path = ", vbCrLf)
                        Dim size = Long.Parse(ExtractSubstring(section, "Size = ", vbCrLf))
                        If fileExtensions.Any(New Func(Of String, Boolean)(AddressOf fileName.Contains)) Then
                            firmwareObject.name = fileName
                            firmwareObject.size = size
                            firmwareObjects.Add(firmwareObject)
                            totalSize += firmwareObject.size
                        End If
                    End If
                Next
                Exit While
            End While
        End Sub
        Public Shared Function ExecuteOdin(ByVal cmdOptions As String, Optional ByVal timeout As Integer = 5000, Optional ByVal flash As Boolean = False, Optional ByVal checkMd5 As Boolean = False) As String
            Dim odinProcess As New Process()
            Dim startInfo As New ProcessStartInfo With {
                .FileName = CurDir() & "/data/misc/download.exe",
                .WorkingDirectory = Path.Combine(Application.StartupPath, "data/misc"),
                .Arguments = cmdOptions,
                .RedirectStandardOutput = True,
                .UseShellExecute = False,
                .CreateNoWindow = True
            }
            odinProcess.StartInfo = startInfo
            Dim processOutput As String = ""
            If flash Then
                Dim firmwareCounter As Integer = 0
                Dim progressPercent As Integer = 0
                AddHandler odinProcess.OutputDataReceived, Sub(sender As Object, e As DataReceivedEventArgs)
                                                               ProcessFlashOutputData(e.Data, processOutput, firmwareCounter, progressPercent, checkMd5)
                                                           End Sub
            Else
                AddHandler odinProcess.OutputDataReceived, Sub(sender As Object, e As DataReceivedEventArgs)
                                                               ProcessOutputData(e.Data, processOutput)
                                                           End Sub
            End If
            odinProcess.Start()
            odinProcess.BeginOutputReadLine()
            Dim stopwatch As New Stopwatch()
            stopwatch.Start()
            While Not odinProcess.HasExited
                If stopwatch.ElapsedMilliseconds <= timeout OrElse processOutput.Contains("Upload Binaries") OrElse processOutput.Contains("Check file :") Then
                    Thread.Sleep(10)
                    Continue While
                End If
                odinProcess.Kill()
                Exit While
            End While
            odinProcess.Dispose()
            Return processOutput
        End Function

        Private Shared Sub ProcessOutputData(ByVal data As String, ByRef output As String)
            If Not String.IsNullOrEmpty(data) Then
                Console.WriteLine(data)
                output += data
            End If
        End Sub
        Public Class ObjectFirmwares
            Public Property name As String
            Public Property size As Long
        End Class
        Public Shared firmwareinfo As List(Of ObjectFirmwares) = New List(Of ObjectFirmwares)()
        Private Shared Sub ProcessFlashOutputData(ByVal data As String, ByRef output As String, ByRef firmwareCounter As Integer, ByRef progressPercent As Integer, Optional ByVal checkMd5 As Boolean = False)
            If String.IsNullOrEmpty(data) Then
                Return
            End If
            Dim firmware As ObjectFirmwares = firmwareinfo.Find(Function(fw) data.Contains(fw.name))
            If firmware IsNot Nothing Then
                firmwareCounter += 1
                If firmwareCounter >= 2 Then
                    RichLogs("OK", Color.GreenYellow, True, True)
                End If
                RichLogs(" Flashing ", Color.White, False, False)
                RichLogs(firmware.name.ToLower, Color.DeepSkyBlue, True, False)
                RichLogs("...", Color.White, False, False)
                ProcessLog("Flashing " & firmware.name.ToLower & "...")
            End If
            If data.Contains("%)") Then
                Dim currentProgress As Integer = Integer.Parse(ExtractSubstring(data, "(", "%)"))
                If currentProgress <> progressPercent Then
                    ProcessBar1(currentProgress)
                    progressPercent = currentProgress
                End If
            End If
            If data.Contains("Check file") Then
                Dim filePath As String = ExtractSubstring(data, "Check file : ", "")
                ProcessLog("Checking file...")
            End If
            If data.Contains("md5 fail") Then
                Dim dat5 As String = ExtractSubstring(data, "md5 fail : ", "")
                RichLogs("Checking file...", Color.White, False, False)
                RichLogs($"Failed", Color.Red, True, True)
                RichLogs($"Info : md5 fail : " & dat5, Color.Red, True, True)
            End If
            If data.Contains("Close Connection") Then
                RichLogs("OK", Color.GreenYellow, True, True)
            End If
            If data.Contains("Setup Connection") Then
                ProcessLog("Setup Connection...")
            End If
            If data.Contains("initializeConnection") Then
                ProcessLog("initialize Connection...")
            End If
            If data.Contains("Receive PIT Info") Then
                ProcessLog("Receive PIT Info...")
            End If
            If data.Contains("Upload Binaries") Then
                ProcessLog("Upload Binaries...")
            End If
            If data.Contains("Set Partition") Then
                ProcessLog("Set Partition...")
            End If
            If data.Contains("success getpit") Then
                ProcessLog("success getpit...")
            End If
            Console.WriteLine(data)
            output = output & data & vbCrLf
        End Sub
        Public Shared Function ExtractSubstring(source As String, startDelimiter As String, endDelimiter As String) As String
            If Not source.Contains(startDelimiter) Then
                Return String.Empty
            End If
            If Not source.Contains(endDelimiter) Then
                Return String.Empty
            End If
            Dim startIndex As Integer = source.IndexOf(startDelimiter) + startDelimiter.Length
            Dim endIndex As Integer = source.IndexOf(endDelimiter, startIndex)
            If endIndex = -1 Then
                Return ""
            End If
            If endDelimiter = "" Then
                Return source.Substring(startIndex)
            End If
            Return source.Substring(startIndex, endIndex - startIndex)
        End Function
        Public Shared Function OdinDetect(cmd As String, worker As BackgroundWorker, e As DoWorkEventArgs) As String
            Dim processStartInfo As ProcessStartInfo = New ProcessStartInfo(CurDir() & "\data\misc\download.exe", cmd) With {
                .CreateNoWindow = True,
                .WindowStyle = ProcessWindowStyle.Hidden,
                .UseShellExecute = False,
                .Verb = "runas",
                .RedirectStandardOutput = True
                }
            Using process As Process = Process.Start(processStartInfo)
                If worker.CancellationPending Then
                    process.Dispose()
                    e.Cancel = True
                End If
                process.Start()
                Return process.StandardOutput.ReadToEnd()
            End Using
        End Function
    End Class
End Namespace

