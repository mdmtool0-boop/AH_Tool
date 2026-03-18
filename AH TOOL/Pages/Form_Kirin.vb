Imports adblib.Fastbootlib
Imports adblib.libadb
Imports AH_Tools.AH_Tools.advanced
Imports Microsoft.VisualBasic.CompilerServices
Imports AH_Tools.AH_Tools.usb
Imports AH_Tools.ColokToolUI

Public Class Form_Kirin
    Private fastboot As New fastboot()
    Private adbc As New AdbClient()
    Public Shared HisiDevice As hisi = New hisi
    Public Shared DeviceHise As String = ""
    Private ProcessKir As String = String.Empty
    Public Sub Loadinglock()
        RichLog.RichTextBox1 = RichTextBox1
        ProgresBar_UI.ProcessBars1 = ProgressBarControl1
        RichTextBox1.Clear()
        Model_List.Buttonlist_Adb(User_List.Brand, ADB_Control)
        XtraTabControl1.SelectedTabPage = XtraTabPage1
        DeviceHise = User_List.Platform.Replace("Kirin ", "")
    End Sub

    Private Sub Fastboot_Woker_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles Fastboot_Woker.DoWork
        Main.Watch.Reset()
        Main.Watch.Start()
        all_woker.thread(Fastboot_Woker, e)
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
                    RichLog.RichLogs(ProcessKir, Color.DeepSkyBlue, True, True)
                    ProcessLog("Waiting Fastboot Devices...")
                    RichLogs("Waiting Fastboot Devices... ", Color.White)
                    If fastboot.IsOpen(60, all_woker.worker) Then
                        RichLogs($"OK", Color.GreenYellow, True, True)
                        RichLogs("Read Device info... ", Color.White, True, True)
                        Dim deviceinfo As List(Of fastboot.deviceinfo) = fastboot.getdevicesinfo(fastboot.devinfo)
                        If deviceinfo IsNot Nothing AndAlso deviceinfo.Count > 3 Then
                            For Each devices As fastboot.deviceinfo In deviceinfo
                                RichLogs($" ⦁ {devices.Info.Replace(":", " : ")}", Color.White)
                                RichLogs($"{devices.Found.ToUpper}", Color.DeepSkyBlue, True, True)
                            Next devices
                        End If
                        If ProcessKir = "Read Info" Then

                        ElseIf ProcessKir = "Reset FRP" Then
                            RichLogs("FRP", Color.DeepSkyBlue, True, False)
                            RichLogs("... ", Color.White, False, False)
                            Dim ID = fastboot.cmd("oem frp-erase")
                            RichLogs("OK", Color.GreenYellow, True, True)
                        ElseIf ProcessKir = "Format Data" Then
                            RichLogs("Reseting ", Color.White, False, False)
                            RichLogs("USERDATA", Color.DeepSkyBlue, True, False)
                            RichLogs("... ", Color.White, False, False)
                            Dim Data = fastboot.cmd("erase:userdata")
                            RichLogs("OK", Color.GreenYellow, True, True)
                            RichLogs("Reseting ", Color.White, False, False)
                            RichLogs("Huawei ID", Color.DeepSkyBlue, True, False)
                            RichLogs("... ", Color.White, False, False)
                            Dim ID = fastboot.cmd("oem oeminfoerase-antithivestate")
                            RichLogs("OK", Color.GreenYellow, True, True)
                            RichLogs("Reseting ", Color.White, False, False)
                            RichLogs("FRP", Color.DeepSkyBlue, True, False)
                            RichLogs("... ", Color.White, False, False)
                            ID = fastboot.cmd("oem frp-erase")
                            RichLogs("OK", Color.GreenYellow, True, True)
                        ElseIf ProcessKir = "Reset Huawei ID" Then
                            RichLogs("Huawei ID", Color.DeepSkyBlue, True, False)
                            RichLogs("... ", Color.White, False, False)
                            Dim ID = fastboot.cmd("oem oeminfoerase-antithivestate")
                            RichLogs("OK", Color.GreenYellow, True, True)
                            RichLogs("Reseting ", Color.White, False, False)
                            RichLogs("FRP", Color.DeepSkyBlue, True, False)
                            RichLogs("... ", Color.White, False, False)
                            ID = fastboot.cmd("oem frp-erase")
                            RichLogs("OK", Color.GreenYellow, True, True)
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
                    fastboot.Disconnect()
                End If
            Else
                RichLogs($"Failed", Color.Red, True, True)
                RichLogs($"Info : Internet Is Low!", Color.Red, True, True)
            End If
        Catch ex As Exception
            RichLogs($"Failed", Color.Red, True, True)
            RichLogs($"Info : {ex.Message}", Color.Red, True, True)
        End Try
    End Sub

    Private Sub Download_Woker_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles Download_Woker.DoWork
        Main.Watch.Reset()
        Main.Watch.Start()
        all_woker.thread(Download_Woker, e)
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
                    RichLog.RichLogs(ProcessKir, Color.DeepSkyBlue, True, True)
                    ProcessLog("Waiting for HUAWEI USB COM 1.0...")
                    RichLogs("Please TestPoint to Connect Devices !!!", Color.DeepSkyBlue, True, True)
                    RichLogs("Waiting for HUAWEI USB COM 1.0...", Color.White)
                    If usbstate.finderusb(New List(Of String)() From {"Ports"}, "Ports") Then
                        RichLogs($"{usbstate.portcom}", Color.GreenYellow, True, True)
                        RichLogs(" ⦁ USB Devices : ", Color.White)
                        RichLogs($" {usbstate.usbFriendly}", Color.DeepSkyBlue, True, True)
                        RichLogs(" ⦁ USB Id : ", Color.White)
                        RichLogs($" {usbstate.hardwareId}", Color.DeepSkyBlue, True, True)
                        If HisiDevice.UnlockBL(DeviceHise, usbstate.portcom) Then
                            If IsFastbootUnlock() Then
                                If ProcessKir = "Reset FRP" Then
                                    RichLogs("Reseting ", Color.White, False, False)
                                    RichLogs("FRP", Color.DeepSkyBlue, True, False)
                                    RichLogs("... ", Color.White, False, False)
                                    Dim ID = fastboot.cmd("oem frp-erase")
                                    RichLogs("OK", Color.Green, True, True)
                                End If
                                If ProcessKir = "Format Data" Then
                                    RichLogs("Reseting ", Color.White, False, False)
                                    RichLogs("USERDATA", Color.DeepSkyBlue, True, False)
                                    RichLogs("... ", Color.White, False, False)
                                    Dim Data = fastboot.cmd("erase:userdata")
                                    RichLogs("OK", Color.Green, True, True)
                                    RichLogs("Reseting ", Color.White, False, False)
                                    RichLogs("Huawei ID", Color.DeepSkyBlue, True, False)
                                    RichLogs("... ", Color.White, False, False)
                                    Dim ID = fastboot.cmd("oem oeminfoerase-antithivestate")
                                    RichLogs("OK", Color.Green, True, True)
                                    RichLogs("Reseting ", Color.White, False, False)
                                    RichLogs("FRP", Color.DeepSkyBlue, True, False)
                                    RichLogs("... ", Color.White, False, False)
                                    ID = fastboot.cmd("oem frp-erase")
                                    RichLogs("OK", Color.Green, True, True)
                                End If
                                If ProcessKir = "Reset Huawei ID" Then
                                    RichLogs("Reseting ", Color.White, False, False)
                                    RichLogs("Huawei ID", Color.DeepSkyBlue, True, False)
                                    RichLogs("... ", Color.White, False, False)
                                    Dim ID = fastboot.cmd("oem oeminfoerase-antithivestate")
                                    RichLogs("OK", Color.Green, True, True)
                                    RichLogs("Reseting ", Color.White, False, False)
                                    RichLogs("FRP", Color.DeepSkyBlue, True, False)
                                    RichLogs("... ", Color.White, False, False)
                                    ID = fastboot.cmd("oem frp-erase")
                                    RichLogs("OK", Color.Green, True, True)
                                End If
                                If ProcessKir = "Unlock Bootloader" Then
                                    RichLogs("", Color.White, False, False)
                                End If
                            End If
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
    End Sub
    Private Function IsFastbootUnlock() As Boolean
        ProcessLog("Waiting Fastboot Devices...")
        RichLogs("Waiting Fastboot Devices... ", Color.White)
        If fastboot.IsOpen(60, all_woker.worker) Then
            RichLogs($"OK", Color.GreenYellow, True, True)
            RichLogs("Read Device info... ", Color.White, True, True)
            Dim deviceinfo As List(Of fastboot.deviceinfo) = fastboot.getdevicesinfo(fastboot.devinfo)
            If deviceinfo IsNot Nothing AndAlso deviceinfo.Count > 3 Then
                For Each devices As fastboot.deviceinfo In deviceinfo
                    RichLogs($" ⦁ {devices.Info.ToUpper}", Color.White)
                    RichLogs($" {devices.Found.ToUpper}", Color.DeepSkyBlue, True, True)
                Next devices
                RichLogs("Checking bootloader..", Color.White, False, False)
                Dim bootinf = fastboot.cmd("oem get-bootinfo")
                If bootinf.Payload.Contains("unlocked") Then
                    RichLogs("UNLOCKED", Color.GreenYellow, True, True)
                    Return True
                End If
                RichLogs("LOCKED", Color.Red, True, True)
                RichLogs("device bootloader status is lock, this feature maybe required bootloader unlock", Color.DeepSkyBlue, True, True)
                Return False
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
        Return False
    End Function
    Private Sub Download_Woker_RunWorkerCompleted(sender As Object, e As System.ComponentModel.RunWorkerCompletedEventArgs) Handles Download_Woker.RunWorkerCompleted
        Main.Watch.Stop()
        Elapseddone(Main.Watch)
    End Sub

    Private Sub Fastboot_Woker_RunWorkerCompleted(sender As Object, e As System.ComponentModel.RunWorkerCompletedEventArgs) Handles Fastboot_Woker.RunWorkerCompleted
        Main.Watch.Stop()
        Elapseddone(Main.Watch)
    End Sub
    Private Sub RichTextBox1_LinkClicked(sender As Object, e As LinkClickedEventArgs) Handles RichTextBox1.LinkClicked
        Try
            Dim fileName As String = String.Empty
            Dim flag As Boolean = e.LinkText.Contains("www.")
            If flag Then
                fileName = "http://" + e.LinkText
            Else
                If e.LinkText.Contains("Link") Then
                    fileName = "http://www.youtube.com"
                Else
                    fileName = IO.Path.GetDirectoryName(e.LinkText.Replace("\\", ""))
                End If
            End If
            Process.Start(fileName)
        Catch ex As Exception

        End Try
    End Sub
    Private Sub Btn_stop_Click(sender As Object, e As EventArgs) Handles Btn_stop.Click
        If all_woker.worker.IsBusy Then
            winUsb.devices.Dispose()
            hisi.Flasher.Close()
            all_woker.canceled()
        End If
    End Sub
    Private Sub RichTextBox1_MouseDown(sender As Object, e As MouseEventArgs) Handles RichTextBox1.MouseDown
        If e.Button = System.Windows.Forms.MouseButtons.Right Then
            Main.Menu_QC.PopupMenu1.ShowPopup(Control.MousePosition)
        End If
    End Sub
    Private Sub mtp_info_Click(sender As Object, e As EventArgs) Handles mtp_info.Click
        Dim str As String = Conversions.ToString(NewLateBinding.LateGet(sender, Nothing, "text", New Object(-1) {}, Nothing, Nothing, Nothing))
        If all_woker.worker.IsBusy Then
            Return
        End If
        ProcessKir = str
        RichTextBox1.Clear()
        Fastboot_Woker.RunWorkerAsync()
        Fastboot_Woker.Dispose()
    End Sub

    Private Sub mtp_format_Click(sender As Object, e As EventArgs) Handles mtp_format.Click
        Dim str As String = Conversions.ToString(NewLateBinding.LateGet(sender, Nothing, "text", New Object(-1) {}, Nothing, Nothing, Nothing))
        If all_woker.worker.IsBusy Then
            Return
        End If
        ProcessKir = str
        RichTextBox1.Clear()
        Fastboot_Woker.RunWorkerAsync()
        Fastboot_Woker.Dispose()
    End Sub

    Private Sub mtp_frp_Click(sender As Object, e As EventArgs) Handles mtp_frp.Click
        Dim str As String = Conversions.ToString(NewLateBinding.LateGet(sender, Nothing, "text", New Object(-1) {}, Nothing, Nothing, Nothing))
        If all_woker.worker.IsBusy Then
            Return
        End If
        ProcessKir = str
        RichTextBox1.Clear()
        Fastboot_Woker.RunWorkerAsync()
        Fastboot_Woker.Dispose()
    End Sub

    Private Sub mtp_frp23_Click(sender As Object, e As EventArgs) Handles mtp_frp23.Click
        Dim str As String = Conversions.ToString(NewLateBinding.LateGet(sender, Nothing, "text", New Object(-1) {}, Nothing, Nothing, Nothing))
        If all_woker.worker.IsBusy Then
            Return
        End If
        ProcessKir = str
        RichTextBox1.Clear()
        Fastboot_Woker.RunWorkerAsync()
        Fastboot_Woker.Dispose()
    End Sub

    Private Sub SimpleButton2_Click(sender As Object, e As EventArgs) Handles SimpleButton2.Click
        Dim str As String = Conversions.ToString(NewLateBinding.LateGet(sender, Nothing, "text", New Object(-1) {}, Nothing, Nothing, Nothing))
        If all_woker.worker.IsBusy Then
            Return
        End If
        ProcessKir = str
        RichTextBox1.Clear()
        Download_Woker.RunWorkerAsync()
        Download_Woker.Dispose()
    End Sub

    Private Sub SimpleButton4_Click(sender As Object, e As EventArgs) Handles SimpleButton4.Click
        Dim str As String = Conversions.ToString(NewLateBinding.LateGet(sender, Nothing, "text", New Object(-1) {}, Nothing, Nothing, Nothing))
        If all_woker.worker.IsBusy Then
            Return
        End If
        ProcessKir = str
        RichTextBox1.Clear()
        Download_Woker.RunWorkerAsync()
        Download_Woker.Dispose()
    End Sub

    Private Sub SimpleButton3_Click(sender As Object, e As EventArgs) Handles SimpleButton3.Click
        Dim str As String = Conversions.ToString(NewLateBinding.LateGet(sender, Nothing, "text", New Object(-1) {}, Nothing, Nothing, Nothing))
        If all_woker.worker.IsBusy Then
            Return
        End If
        ProcessKir = str
        RichTextBox1.Clear()
        Download_Woker.RunWorkerAsync()
        Download_Woker.Dispose()
    End Sub

    Private Sub SimpleButton1_Click(sender As Object, e As EventArgs) Handles SimpleButton1.Click
        Dim str As String = Conversions.ToString(NewLateBinding.LateGet(sender, Nothing, "text", New Object(-1) {}, Nothing, Nothing, Nothing))
        If all_woker.worker.IsBusy Then
            Return
        End If
        ProcessKir = str
        RichTextBox1.Clear()
        Download_Woker.RunWorkerAsync()
        Download_Woker.Dispose()
    End Sub
End Class
