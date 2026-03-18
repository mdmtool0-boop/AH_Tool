
Imports AH_Tools.AH_Tools.advanced
Imports AH_Tools.AH_Tools.Samsung
Imports AH_Tools.AH_Tools.Samsung.Thread_Samsung
Imports AH_Tools.AH_Tools.usb
Imports AH_Tools.ColokToolUI
Imports AH_Tools.ColokToolUI.Xtra_Mod
Imports DevExpress.XtraEditors
Imports Microsoft.VisualBasic.CompilerServices
Public Class Form_Odin
    Public ProcessOdin As String = "Flash"
    Public Sub Loadinglock()
        Model_List.Buttonlist_odin(Odin_Control)
        XtraTabControl1.SelectedTabPage = XtraTabPage1
    End Sub
    Public Sub Odin_Unlock(sender As Object, e As EventArgs)
        Dim str As String = Conversions.ToString(NewLateBinding.LateGet(sender, Nothing, "text", New Object(-1) {}, Nothing, Nothing, Nothing))
        If all_woker.worker.IsBusy Then
            Return
        End If
        ProcessOdin = str
        RichTextBox1.Clear()
        Odin_Woker.RunWorkerAsync()
        Odin_Woker.Dispose()
    End Sub
    Private Sub Btn_job_Flash_Click(sender As Object, e As EventArgs) Handles Btn_job_Flash.Click
        If all_woker.worker.IsBusy Then
            Return
        End If
        ProcessOdin = "Odin Flash"
        RichTextBox1.Clear()
        Odin_Woker.RunWorkerAsync()
        Odin_Woker.Dispose()
    End Sub
    Private Function SelectFirmwareFile(targetTextBox As TextEdit) As String
        Using openFileDialog As New OpenFileDialog()
            openFileDialog.Filter = "samsung firmware|*.tar;*.md5;*.limra"
            openFileDialog.Title = "Open the firmware file"
            openFileDialog.RestoreDirectory = True
            If openFileDialog.ShowDialog() = DialogResult.OK Then
                Dim filePath As String = openFileDialog.FileName
                targetTextBox.Text = filePath
                Dim fileName As String = IO.Path.GetFileName(filePath)
                Return fileName
            End If
            Return ""
        End Using
    End Function
    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        Dim selectedFile As String = SelectFirmwareFile(TxtFlashBL)
        If selectedFile <> "" Then
            cbFlashBL.Checked = True
        End If
        If Not selectedFile.StartsWith("BL_") AndAlso selectedFile <> "" Then

        End If
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Dim selectedFile As String = SelectFirmwareFile(TxtFlashAP)
        If selectedFile <> "" Then
            cbFlashAP.Checked = True
        End If
        If Not selectedFile.StartsWith("AP_") AndAlso selectedFile <> "" Then

        End If
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        Dim selectedFile As String = SelectFirmwareFile(TxtFlashCP)
        If selectedFile <> "" Then
            cbFlashCP.Checked = True
        End If
        If Not selectedFile.StartsWith("CP_") AndAlso selectedFile <> "" Then

        End If
    End Sub

    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles Button4.Click
        Dim selectedFile As String = SelectFirmwareFile(TxtFlashCSC)
        If selectedFile <> "" Then
            cbFlashCSC.Checked = True
        End If
        If Not selectedFile.StartsWith("CSC_") AndAlso selectedFile <> "" Then

        End If
    End Sub

    Private Sub Odin_Woker_RunWorkerCompleted(sender As Object, e As System.ComponentModel.RunWorkerCompletedEventArgs) Handles Odin_Woker.RunWorkerCompleted
        Main.Watch.Stop()
        Elapseddone(Main.Watch)
    End Sub

    Private Async Function Odin_Woker_DoWorkAsync(sender As Object, e As System.ComponentModel.DoWorkEventArgs) As Task Handles Odin_Woker.DoWork
        Main.Watch.Reset()
        Main.Watch.Start()
        all_woker.thread(Odin_Woker, e)
        RichLogs("Checking Connection...", Color.White)
        Try
            If innet.ping Then
                RichLogs($"OK", Color.GreenYellow, True, True)
                RichLogs("Checking Server...", Color.White)
                If User_Login.Check_Server(User_Reg.Login.UserName, User_Reg.Login.Password) Then
                    RichLogs($"OK", Color.GreenYellow, True, True)
                    RichLog.RichLogs(" ⦁ Username : ", Color.White)
                    RichLog.RichLogs($"{User_Reg.Login.UserName}", Color.DeepSkyBlue, True, True)
                    RichLog.RichLogs(" ⦁ Credit : ", Color.White)
                    RichLog.RichLogs($"{User_Reg.Login.Credit}", Color.DeepSkyBlue, True, True)
                    RichLog.RichLogs(" ⦁ Selected model : ", Color.White)
                    RichLog.RichLogs($"{User_List.Devices} - {User_List.Model}", Color.DeepSkyBlue, True, True)
                    RichLog.RichLogs(" ⦁ Operation : ", Color.White)
                    RichLog.RichLogs(ProcessOdin, Color.DeepSkyBlue, True, True)
                    ProcessLog("Waiting for device...")
                    RichLogs("Waiting for device...", Color.White)
                    If usbstate.finderusb(New List(Of String)() From {"modem"}, "modem") Then
                        RichLogs($"{usbstate.portcom}", Color.GreenYellow, True, True)
                        RichLogs(" ⦁ USB Devices : ", Color.White)
                        RichLogs($" [{usbstate.usbFriendly}]", Color.DeepSkyBlue, True, True)
                        RichLogs(" ⦁ USB Id : ", Color.White)
                        RichLogs($" [{usbstate.hardwareId}]", Color.DeepSkyBlue, True, True)
                        If ProcessOdin = "Odin Flash" Then
                            settflash(usbstate.portcom, sender, e)
                        Else
                            Await sett_auto(usbstate.portcom, sender, e)
                        End If
                    Else
                        If all_woker.worker.CancellationPending Then
                            RichLogs($"Failed", Color.Red, True, True)
                            RichLogs($"Info : User Canceled!", Color.Red, True, True)
                        Else
                            RichLogs($"Failed", Color.Red, True, True)
                            RichLogs($"Info : Device Not Found!", Color.Red, True, True)
                        End If
                    End If
                End If
            Else
                RichLogs($"Failed", Color.Red, True, True)
                RichLogs($"Info : Internet Is Low!", Color.Red, True, True)
            End If
        Catch ex As Exception
            RichLogs($"Failed", Color.Red, True, True)
            RichLogs($"Info : {ex.Message}", Color.Red, True, True)
        End Try
    End Function
    Private Async Function sett_auto(portcom As String, sender As Object, e As System.ComponentModel.DoWorkEventArgs) As Task(Of Boolean)
        If ProcessOdin = "Read Info" Then
            Await StartOdin(portcom)
        ElseIf ProcessOdin = "Reset FRP" Then
            FRP_Old(portcom, sender, e)
        ElseIf ProcessOdin = "Reset FRP 2025" Then
            Await StartOdin(portcom)
        ElseIf ProcessOdin = "Fix Softbrick" Then
            Await StartOdin(portcom)
        ElseIf ProcessOdin = "Download To Normal" Then
            Await StartOdin(portcom)
        End If
        Return True
    End Function
    Public cmd As New Downloader.Thread
    Public Async Function StartOdin(portcom As String) As Task
        RichLogs("Initializing data... ", Color.White, False, False)
        If Await cmd.FindAndSetDownloadMode Then
            RichLogs("OK", Color.GreenYellow, True, True)
            Await PrintOdin()
            If ProcessOdin = "Read Info" Then

            End If
            If ProcessOdin = "Download To Normal" Then
                Await cmd.PDAToNormal
            End If
            If ProcessOdin = "Reset FRP 2024" Then
                While True
                    RichLogs("Reading protection data... ", Color.White, False, False)
                    If Not Await cmd.ReadBytes("111111111333") Then
                        RichLogs($"Failed", Color.Red, True, True)
                        Exit While
                    End If
                    RichLogs("OK", Color.GreenYellow, True, True)
                    ProcessLog("Waiting for device...")
                    RichLogs("Waiting for device... ", Color.White, False, False)
                    If usbstate.finderusb(New List(Of String)() From {"modem"}, "modem") Then
                        RichLogs($"{usbstate.portcom}", Color.GreenYellow, True, True)
                        RichLogs(" ⦁ USB Devices : ", Color.White)
                        RichLogs($" [{usbstate.usbFriendly}]", Color.DeepSkyBlue, True, True)
                        RichLogs(" ⦁ USB Id : ", Color.White)
                        RichLogs($" [{usbstate.hardwareId}]", Color.DeepSkyBlue, True, True)
                        RichLogs("Handshaking data... ", Color.White, False, False)
                        If Await cmd.FindAndSetDownloadMode Then
                            RichLogs("OK", Color.GreenYellow, True, True)
                            Return
                            RichLogs("Erase FRP... ", Color.White, False, False)
                            If Not Await cmd.WriteBytes("111111111313") Then
                                RichLogs($"Failed", Color.Red, True, True)
                                Exit While
                            End If
                            RichLogs("OK", Color.GreenYellow, True, True)
                        Else
                            RichLogs($"Failed", Color.Red, True, True)
                            RichLogs($"Info : Failed to handshake!", Color.Red, True, True)
                        End If
                    Else
                        RichLogs($"Failed", Color.Red, True, True)
                        RichLogs($"Info : Device Not Found!", Color.Red, True, True)
                        Exit While
                    End If
                End While
            End If
            If ProcessOdin = "Fix Softbrick" Then
                While True
                    RichLogs("Fix Softbrick... ", Color.White, False, False)
                    If Await cmd.SoftbrickFix() Then
                        RichLogs("OK", Color.GreenYellow, True, True)
                    Else
                        RichLogs($"Failed", Color.Red, True, True)
                    End If
                End While
            End If
        Else
            RichLogs($"Failed", Color.Red, True, True)
            RichLogs($"Info : Device Not Found!", Color.Red, True, True)
        End If
    End Function
    Public Async Function PrintOdin() As Task
        RichLogs("Reading device info... ", Color.White, False, False)
        Dim resp = Await cmd.Print()
        If resp.Count = 0 Then
            RichLogs($"Failed", Color.Red, True, True)
        Else
            RichLogs("OK", Color.GreenYellow, True, True)
        End If
        For Each item As KeyValuePair(Of String, String) In resp
            Select Case item.Key.ToLower()
                Case "capa"
                    RichLogs(" ⦁ Capa : ", Color.White, False, False)
                    RichLogs(item.Value.ToUpper, Color.DeepSkyBlue, True, True)
                Case "product"
                    RichLogs(" ⦁ Product : ", Color.White, False, False)
                    RichLogs(item.Value.ToUpper, Color.DeepSkyBlue, True, True)
                Case "model"
                    RichLogs(" ⦁ Model : ", Color.White, False, False)
                    RichLogs(item.Value.ToUpper, Color.DeepSkyBlue, True, True)
                Case "fwver"
                    RichLogs(" ⦁ Fwver : ", Color.White, False, False)
                    RichLogs(item.Value.ToUpper, Color.DeepSkyBlue, True, True)
                Case "vendor"
                    RichLogs(" ⦁ Vendor : ", Color.White, False, False)
                    RichLogs(item.Value.ToUpper, Color.DeepSkyBlue, True, True)
                Case "sales"
                    RichLogs(" ⦁ Sales : ", Color.White, False, False)
                    RichLogs(item.Value.ToUpper, Color.DeepSkyBlue, True, True)
                Case "ver"
                    RichLogs(" ⦁ Ver : ", Color.White, False, False)
                    RichLogs(item.Value.ToUpper, Color.DeepSkyBlue, True, True)
                Case "did"
                    RichLogs(" ⦁ Did : ", Color.White, False, False)
                    RichLogs(item.Value.ToUpper, Color.DeepSkyBlue, True, True)
                Case "un"
                    RichLogs(" ⦁ Unique : ", Color.White, False, False)
                    RichLogs(item.Value.ToUpper, Color.DeepSkyBlue, True, True)
                Case "tmu_temp"
                    RichLogs(" ⦁ Tmu_temp : ", Color.White, False, False)
                    RichLogs(item.Value.ToUpper, Color.DeepSkyBlue, True, True)
                Case "prov"
                    RichLogs(" ⦁ Prov : ", Color.White, False, False)
                    RichLogs(item.Value.ToUpper, Color.DeepSkyBlue, True, True)
            End Select
        Next
    End Function
    Private Function FRP_Old(portcom As String, sender As Object, e As System.ComponentModel.DoWorkEventArgs) As Boolean
        Try
            RichLogs("Handshaking... ", Color.White, False, False)
            If USB_Class.IsOpen(portcom) Then
                RichLogs("OK", Color.GreenYellow, True, True)
                Thread_Samsung.ReadInfoDLMSamsung()
                RichLogs("Conneting to phone... ", Color.White, False, False)
                Dim stff As String = OdinDetect(" -l", sender, e).Trim()
                Console.WriteLine(stff)
                If stff.Contains("COM") Then
                    RichLogs("OK", Color.GreenYellow, True, True)
                Else
                    RichLogs($"Failed", Color.Red, True, True)
                    Return False
                End If
                RichLogs("Initializing data... ", Color.White, False, False)
                Dim filePath As String = String.Empty
                If User_List.Platform = "Exynos" Then
                    filePath = CurDir() & "\data\misc\boot_a.tar"
                Else
                    filePath = CurDir() & "\data\misc\boot_b.tar"
                End If
                RichLogs("OK", Color.GreenYellow, True, True)
                RichLogs("Erase FRP...  ", Color.White, False, False)
                Dim text As String = ExecuteOdin("-a """ & filePath & """ -d " & portcom)
                If text.Contains("FAIL!") Then
                    RichLogs($"Failed", Color.Red, True, True)
                    USB_Class.IsClose()
                    Return False
                ElseIf text.Contains("Close Connection") Then
                    RichLogs("OK", Color.GreenYellow, True, True)
                    USB_Class.IsClose()
                    Return True
                End If
            Else
                RichLogs($"Failed", Color.Red, True, True)
                Return False
            End If
            Return True
        Catch ex As Exception
            Return False
        End Try
    End Function
    Private Function settflash(portcom As String, sender As Object, e As System.ComponentModel.DoWorkEventArgs) As Boolean
        RichLogs("Checking Packet... ", Color.White, False, False)
        Dim blFile = If(cbFlashBL.Checked, TxtFlashBL.Text, "")
        Dim apFile = If(cbFlashAP.Checked, TxtFlashAP.Text, "")
        Dim cpFile = If(cbFlashCP.Checked, TxtFlashCP.Text, "")
        Dim cscFile = If(cbFlashCSC.Checked, TxtFlashCSC.Text, "")
        If String.IsNullOrEmpty(blFile) AndAlso String.IsNullOrEmpty(apFile) AndAlso String.IsNullOrEmpty(cpFile) AndAlso String.IsNullOrEmpty(cscFile) Then
            RichLogs("Error: Please select firmware file before flashing", Color.Red, True, True)
            Return False
        End If
        RichLogs("OK", Color.GreenYellow, True, True)
        Dim cmdOptions = ""
        Dim checkMd5 = False
        Dim fileList As List(Of String) = New List(Of String)()
        If Not Ck_Reboot.Checked Then
            cmdOptions += " --noreboot"
        End If
        If Not cbFlashMd5.Checked Then
            cmdOptions += " --ignore-md5"
        Else
            checkMd5 = True
        End If
        If cbFlashNANDErase.Checked Then
            cmdOptions += " -e"
        End If
        If Not String.IsNullOrEmpty(blFile) Then
            cmdOptions = cmdOptions & " -b """ & blFile & """"
            fileList.Add(blFile)
        End If
        If Not String.IsNullOrEmpty(apFile) Then
            cmdOptions = cmdOptions & " -a """ & apFile & """"
            fileList.Add(apFile)
        End If
        If Not String.IsNullOrEmpty(cpFile) Then
            cmdOptions = cmdOptions & " -c """ & cpFile & """"
            fileList.Add(cpFile)
        End If
        If Not String.IsNullOrEmpty(cscFile) Then
            cmdOptions = cmdOptions & " -s """ & cscFile & """"
            fileList.Add(cscFile)
        End If
        Dim firmwareList As New List(Of ObjectFirmwares)()
        RichLogs("Initialize Firmwares resources... ", Color.White, False, True)
        For Each filePath In fileList
            Thread_Samsung.ExtractFirmwareFiles(filePath, Thread_Samsung.flashTotalSize, firmwareList)
        Next
        If USB_Class.IsOpen(portcom) Then
            Thread_Samsung.ReadInfoDLMSamsung()
            RichLogs("Conneting to phone... ", Color.White, False, False)
            Dim stff As String = Thread_Samsung.OdinDetect(" -l", sender, e).Trim()
            Console.WriteLine(stff)
            If stff.Contains("COM") Then
                RichLogs("OK", Color.GreenYellow, True, True)
            Else
                RichLogs($"Failed", Color.Red, True, True)
                Return False
            End If
            cmdOptions = cmdOptions & " -d " & portcom
            Thread_Samsung.firmwareinfo = firmwareList
            Dim odinResponse As String = Thread_Samsung.ExecuteOdin(cmdOptions, 20000, True, checkMd5)
            If odinResponse.Contains("FAIL!") Then
                RichLogs($"Failed", Color.Red, True, True)
                USB_Class.IsClose()
                Return False
            ElseIf odinResponse.Contains("Close Connection") Then
                USB_Class.IsClose()
                Return False
            End If
        End If
        Return True
    End Function
End Class
