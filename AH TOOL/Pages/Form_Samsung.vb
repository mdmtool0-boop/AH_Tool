Imports adblib.libadb
Imports AH_Tools.AH_Tools.advanced
Imports AH_Tools.AH_Tools.Samsung
Imports AH_Tools.AH_Tools.usb
Imports AH_Tools.ColokToolUI
Imports DevExpress.XtraEditors
Imports Microsoft.VisualBasic.CompilerServices
Public Class Form_Samsung
    Private adbc As New AdbClient()
    Private ProcessSAM As String = String.Empty
    Public Sub Loadinglock()
        RichLog.RichTextBox1 = RichTextBox1
        ProgresBar_UI.ProcessBars1 = ProgressBarControl1
        RichTextBox1.Clear()
        Pnl_odin.Controls.Clear()
        Pnl_odin.Controls.Add(Main.Menu_odin)
        Main.Menu_odin.BringToFront()
        Main.Menu_odin.Dock = DockStyle.Fill
        Main.Menu_odin.Loadinglock()
        Model_List.Buttonlist_Adb(User_List.Brand, ADB_Control)
        If User_List.Soc = "Exynos2" Then
            XtraTabControl1.SelectedTabPage = XtraTabPage2
        Else
            XtraTabControl1.SelectedTabPage = XtraTabPage1
        End If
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
            all_woker.canceled()
        End If
    End Sub
    Private Sub RichTextBox1_MouseDown(sender As Object, e As MouseEventArgs) Handles RichTextBox1.MouseDown
        If e.Button = System.Windows.Forms.MouseButtons.Right Then
            Main.Menu_QC.PopupMenu1.ShowPopup(Control.MousePosition)
        End If
    End Sub
    Private Sub MTP_Woker_RunWorkerCompleted(sender As Object, e As System.ComponentModel.RunWorkerCompletedEventArgs) Handles MTP_Woker.RunWorkerCompleted
        Main.Watch.Stop()
        Elapseddone(Main.Watch)
    End Sub

    Private Sub MTP_Woker_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles MTP_Woker.DoWork
        Main.Watch.Reset()
        Main.Watch.Start()
        all_woker.thread(MTP_Woker, e)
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
                    RichLog.RichLogs(ProcessSAM, Color.DeepSkyBlue, True, True)
                    ProcessLog("Waiting for device...")
                    RichLogs("Waiting for device...", Color.White)
                    If usbstate.finderusb(New List(Of String)() From {"modem"}, "modem") Then
                        RichLogs($"{usbstate.portcom}", Color.GreenYellow, True, True)
                        RichLogs(" ⦁ USB Devices : ", Color.White)
                        RichLogs($" {usbstate.usbFriendly}", Color.DeepSkyBlue, True, True)
                        RichLogs(" ⦁ USB Id : ", Color.White)
                        RichLogs($" {usbstate.hardwareId}", Color.DeepSkyBlue, True, True)
                        Samsung_MTP.sett_mtp(usbstate.portcom, ProcessSAM)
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

    Private Sub mtp_info_Click(sender As Object, e As EventArgs) Handles mtp_info.Click
        Dim str As String = Conversions.ToString(NewLateBinding.LateGet(sender, Nothing, "text", New Object(-1) {}, Nothing, Nothing, Nothing))
        If all_woker.worker.IsBusy Then
            Return
        End If
        ProcessSAM = str
        RichTextBox1.Clear()
        MTP_Woker.RunWorkerAsync()
        MTP_Woker.Dispose()
    End Sub

    Private Sub mtp_format_Click(sender As Object, e As EventArgs) Handles mtp_format.Click
        Dim str As String = Conversions.ToString(NewLateBinding.LateGet(sender, Nothing, "text", New Object(-1) {}, Nothing, Nothing, Nothing))
        If all_woker.worker.IsBusy Then
            Return
        End If
        ProcessSAM = str
        RichTextBox1.Clear()
        MTP_Woker.RunWorkerAsync()
        MTP_Woker.Dispose()
    End Sub

    Private Sub mtp_frp_Click(sender As Object, e As EventArgs) Handles mtp_frp.Click
        Dim str As String = Conversions.ToString(NewLateBinding.LateGet(sender, Nothing, "text", New Object(-1) {}, Nothing, Nothing, Nothing))
        If all_woker.worker.IsBusy Then
            Return
        End If
        ProcessSAM = str
        RichTextBox1.Clear()
        MTP_Woker.RunWorkerAsync()
        MTP_Woker.Dispose()
    End Sub

    Private Sub mtp_frp23_Click(sender As Object, e As EventArgs) Handles mtp_frp23.Click
        Dim str As String = Conversions.ToString(NewLateBinding.LateGet(sender, Nothing, "text", New Object(-1) {}, Nothing, Nothing, Nothing))
        If all_woker.worker.IsBusy Then
            Return
        End If
        ProcessSAM = str
        RichTextBox1.Clear()
        MTP_Woker.RunWorkerAsync()
        MTP_Woker.Dispose()
    End Sub

    Private Sub mtp_andro16_Click(sender As Object, e As EventArgs) Handles mtp_andro16.Click
        Dim str As String = Conversions.ToString(NewLateBinding.LateGet(sender, Nothing, "text", New Object(-1) {}, Nothing, Nothing, Nothing))
        If all_woker.worker.IsBusy Then
            Return
        End If
        ProcessSAM = str
        RichTextBox1.Clear()
        MTP_Woker.RunWorkerAsync()
        MTP_Woker.Dispose()
    End Sub

    Private Sub mtp_enableadb_Click(sender As Object, e As EventArgs) Handles mtp_enableadb.Click
        Dim str As String = Conversions.ToString(NewLateBinding.LateGet(sender, Nothing, "text", New Object(-1) {}, Nothing, Nothing, Nothing))
        If all_woker.worker.IsBusy Then
            Return
        End If
        ProcessSAM = str
        RichTextBox1.Clear()
        MTP_Woker.RunWorkerAsync()
        MTP_Woker.Dispose()
    End Sub

    Private Sub mtp_reboot_Click(sender As Object, e As EventArgs) Handles mtp_reboot.Click
        Dim str As String = Conversions.ToString(NewLateBinding.LateGet(sender, Nothing, "text", New Object(-1) {}, Nothing, Nothing, Nothing))
        If all_woker.worker.IsBusy Then
            Return
        End If
        ProcessSAM = str
        RichTextBox1.Clear()
        MTP_Woker.RunWorkerAsync()
        MTP_Woker.Dispose()
    End Sub

    Private Sub mtp_youtube_Click(sender As Object, e As EventArgs) Handles mtp_youtube.Click
        Dim str As String = Conversions.ToString(NewLateBinding.LateGet(sender, Nothing, "text", New Object(-1) {}, Nothing, Nothing, Nothing))
        If all_woker.worker.IsBusy Then
            Return
        End If
        ProcessSAM = str
        RichTextBox1.Clear()
        MTP_Woker.RunWorkerAsync()
        MTP_Woker.Dispose()
    End Sub

    Private Sub mtp_samsungstore_Click(sender As Object, e As EventArgs) Handles mtp_samsungstore.Click
        Dim str As String = Conversions.ToString(NewLateBinding.LateGet(sender, Nothing, "text", New Object(-1) {}, Nothing, Nothing, Nothing))
        If all_woker.worker.IsBusy Then
            Return
        End If
        ProcessSAM = str
        RichTextBox1.Clear()
        MTP_Woker.RunWorkerAsync()
        MTP_Woker.Dispose()
    End Sub

    Private Sub mtp_googlemap_Click(sender As Object, e As EventArgs) Handles mtp_googlemap.Click
        Dim str As String = Conversions.ToString(NewLateBinding.LateGet(sender, Nothing, "text", New Object(-1) {}, Nothing, Nothing, Nothing))
        If all_woker.worker.IsBusy Then
            Return
        End If
        ProcessSAM = str
        RichTextBox1.Clear()
        MTP_Woker.RunWorkerAsync()
        MTP_Woker.Dispose()
    End Sub

    Private Sub SimpleButton1_Click(sender As Object, e As EventArgs)
        Dim str As String = Conversions.ToString(NewLateBinding.LateGet(sender, Nothing, "text", New Object(-1) {}, Nothing, Nothing, Nothing))
        If all_woker.worker.IsBusy Then
            Return
        End If
        ProcessSAM = str
        RichTextBox1.Clear()
        MTP_Woker.RunWorkerAsync()
        MTP_Woker.Dispose()
    End Sub
End Class
