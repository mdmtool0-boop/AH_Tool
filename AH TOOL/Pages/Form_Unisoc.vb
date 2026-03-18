Imports AH_Tools.AH_Tools.advanced
Imports AH_Tools.AH_Tools.Qmslphone
Imports AH_Tools.AH_Tools.Unisoc
Imports AH_Tools.AH_Tools.usb
Imports AH_Tools.ColokToolUI
Imports DevExpress.XtraEditors
Imports DevExpress.XtraTab
Imports Microsoft.VisualBasic.CompilerServices
Public Class Form_Unisoc
    Private ProcessSPD As String = String.Empty
    Public SoCSPD As String = String.Empty
    Public PAc_txt As String = String.Empty
    Public PAc_save As String = String.Empty
    Public Sub Loadinglock()
        Unisoc_Thread.ReadHwConfig()
        RichLog.RichTextBox1 = RichTextBox1
        ProgresBar_UI.ProcessBars1 = ProgressBarControl1
        RichTextBox1.Clear()
        TextFirmware.Clear()
        bypass.Checked = False
        Model_List.Buttonlist_Adb(User_List.Brand, ADB_Control)
        XtraTabControl1.SelectedTabPage = XtraTabPage1
        SoCSPD = User_List.Platform
        If User_List.Brand = "XIAOMI" Then
            Pnl_MI.Controls.Clear()
            Pnl_MI.Controls.Add(Main.Menu_MiFlash)
            Main.Menu_MiFlash.BringToFront()
            Main.Menu_MiFlash.Dock = DockStyle.Fill
            Main.Menu_MiFlash.Loadinglock()
            XtraTabPage5.PageVisible = True
        Else
            XtraTabPage5.PageVisible = False
        End If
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
    Private Sub SPD_Woker_RunWorkerCompleted(sender As Object, e As System.ComponentModel.RunWorkerCompletedEventArgs) Handles SPD_Woker.RunWorkerCompleted
        Main.Watch.Stop()
        Elapseddone(Main.Watch)
    End Sub

    Private Sub SPD_Woker_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles SPD_Woker.DoWork
        Main.Watch.Reset()
        Main.Watch.Start()
        all_woker.thread(SPD_Woker, e)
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
                    RichLog.RichLogs(ProcessSPD, Color.DeepSkyBlue, True, True)
                    ProcessLog("Waiting for device...")
                    RichLogs("Waiting for device...", Color.White)
                    If usbstate.finderusb(New List(Of String)() From {"sprd"}, "sprd") Then
                        RichLogs($"{usbstate.portcom}", Color.GreenYellow, True, True)
                        RichLogs(" ⦁ USB Devices : ", Color.White)
                        RichLogs($" {usbstate.usbFriendly}", Color.DeepSkyBlue, True, True)
                        RichLogs(" ⦁ USB Id : ", Color.White)
                        RichLogs($" {usbstate.hardwareId}", Color.DeepSkyBlue, True, True)
                        If Unisoc_Thread.InitspdDevice(usbstate.portcom, bypass.Checked) Then
                            If ProcessSPD = SimpleButton2.Text Then
                                Unisoc_Thread.Init_format()
                            End If
                            If ProcessSPD = SimpleButton4.Text Then
                                Unisoc_Thread.Init_formatfrp()
                            End If
                            If ProcessSPD = SimpleButton1.Text Then
                                Unisoc_Thread.Init_formatsafe1()
                            End If
                            If ProcessSPD = SimpleButton9.Text Then
                                Unisoc_Thread.Init_formatsafe2()
                            End If
                            If ProcessSPD = SimpleButton7.Text Then
                                Unisoc_Thread.Init_gpt()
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

    Private Sub ATWoker_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles ATWoker.DoWork
        Main.Watch.Reset()
        Main.Watch.Start()
        all_woker.thread(SPD_Woker, e)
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
                    RichLog.RichLogs(ProcessSPD, Color.DeepSkyBlue, True, True)
                    RichLog.RichLogs("Do not press any button to enter diag mode.", Color.GreenYellow, True, True)
                    RichLog.RichLogs("insert the USB cable into the device.", Color.GreenYellow, True, True)
                    ProcessLog("Waiting for device...")
                    RichLogs("Waiting for device...", Color.White)
                    If usbstate.finderusb(New List(Of String)() From {"sprd"}, "sprd") Then
                        RichLogs($"{usbstate.portcom}", Color.GreenYellow, True, True)
                        RichLogs(" ⦁ USB Devices : ", Color.White)
                        RichLogs($" {usbstate.usbFriendly}", Color.DeepSkyBlue, True, True)
                        RichLogs(" ⦁ USB Id : ", Color.White)
                        RichLogs($" {usbstate.hardwareId}", Color.DeepSkyBlue, True, True)
                        If Unisoc_Thread.InitatDevice(usbstate.portcom, bypass.Checked) Then
                            If ProcessSPD = Rd_info.Text Then
                                Unisoc_Thread.diag_info()
                            End If
                            If ProcessSPD = Rd_imei.Text Then
                                Unisoc_Thread.diag_Writeimei(CK_Imei1Flash.Checked, CK_Imei2Flash.Checked)
                            End If
                            If ProcessSPD = Rd_reset.Text Then
                                Unisoc_Thread.diag_format()
                            End If
                            If ProcessSPD = Rd_off.Text Then
                                Unisoc_Thread.diag_reboot()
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

    Private Sub ATWoker_RunWorkerCompleted(sender As Object, e As System.ComponentModel.RunWorkerCompletedEventArgs) Handles ATWoker.RunWorkerCompleted
        Main.Watch.Stop()
        Elapseddone(Main.Watch)
    End Sub

    Private Sub Btn_job_univ_Click(sender As Object, e As EventArgs) Handles Btn_job_univ.Click
        If all_woker.worker.IsBusy Then
            Return
        End If
        RichTextBox1.Clear()
        ATWoker.RunWorkerAsync()
        ATWoker.Dispose()
    End Sub

    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        Dim openFileDialog As New OpenFileDialog() With
                       {
                       .Title = "Select PAC Firmware",
                       .InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.MyComputer),
                       .FileName = "*.*",
                       .Filter = "PAC Firmware |*.pac* ",
                       .FilterIndex = 2,
                       .RestoreDirectory = True
                       }
        If openFileDialog.ShowDialog() = DialogResult.OK Then
            TextFirmware.Text = openFileDialog.SafeFileName
            PAc_txt = openFileDialog.FileName
            DataViewSPD.Rows.Clear()
            Unisoc_Thread.SPD_PAC()
        End If
    End Sub
    Private Sub VScrollBarDataview_Scroll(sender As Object, e As ScrollEventArgs) Handles VScrollBarDataview.Scroll
        DataViewSPD.FirstDisplayedScrollingRowIndex = e.NewValue
    End Sub

    Private Sub DataViewSPD_RowsAdded(sender As Object, e As DataGridViewRowsAddedEventArgs) Handles DataViewSPD.RowsAdded
        VScrollBarDataview.Visible = DataViewSPD.Rows.Count > 15
        If DataViewSPD.Rows.Count > 15 Then
            VScrollBarDataview.LargeChange = DataViewSPD.Rows.Count - 15
            VScrollBarDataview.Maximum = DataViewSPD.Rows.Count - 15 + VScrollBarDataview.LargeChange - 1
            DataViewSPD.EndEdit()
        End If
    End Sub
    Private Sub DataViewSPD_Mousewheel(sender As Object, e As MouseEventArgs) Handles DataViewSPD.MouseWheel
        If DataViewSPD.Rows.Count > 15 Then
            If e.Delta > 0 AndAlso DataViewSPD.FirstDisplayedScrollingRowIndex > 0 Then
                DataViewSPD.FirstDisplayedScrollingRowIndex -= 1
            ElseIf e.Delta < 0 Then
                DataViewSPD.FirstDisplayedScrollingRowIndex += 1
            End If
            VScrollBarDataview.Value = DataViewSPD.FirstDisplayedScrollingRowIndex
            DataViewSPD.EndEdit()
        End If
    End Sub

    Private Sub Rd_info_CheckedChanged(sender As Object, e As EventArgs) Handles Rd_info.CheckedChanged
        If Rd_info.Checked Then
            ProcessSPD = DirectCast(sender, CheckEdit).Text
            Rd_info.Checked = True
            Rd_imei.Checked = False
            Rd_reset.Checked = False
            Rd_off.Checked = False
        Else
            Rd_info.Checked = False
        End If
    End Sub

    Private Sub Rd_imei_CheckedChanged(sender As Object, e As EventArgs) Handles Rd_imei.CheckedChanged
        If Rd_imei.Checked Then
            ProcessSPD = DirectCast(sender, CheckEdit).Text
            Rd_info.Checked = False
            Rd_imei.Checked = True
            Rd_reset.Checked = False
            Rd_off.Checked = False
        Else
            Rd_imei.Checked = False
        End If
    End Sub

    Private Sub Rd_reset_CheckedChanged(sender As Object, e As EventArgs) Handles Rd_reset.CheckedChanged
        If Rd_reset.Checked Then
            ProcessSPD = DirectCast(sender, CheckEdit).Text
            Rd_info.Checked = False
            Rd_imei.Checked = False
            Rd_reset.Checked = True
            Rd_off.Checked = False
        Else
            Rd_reset.Checked = False
        End If
    End Sub

    Private Sub Rd_off_CheckedChanged(sender As Object, e As EventArgs) Handles Rd_off.CheckedChanged
        If Rd_off.Checked Then
            ProcessSPD = DirectCast(sender, CheckEdit).Text
            Rd_info.Checked = False
            Rd_imei.Checked = False
            Rd_reset.Checked = False
            Rd_off.Checked = True
        Else
            Rd_off.Checked = False
        End If
    End Sub

    Private Sub Diag1_CheckedChanged(sender As Object, e As EventArgs) Handles Diag1.CheckedChanged
        If Diag1.Checked Then
            Diag1.Checked = True
            Diag2.Checked = False
            Unisoc_Thread.DiagPayload = Unisoc_Checksum.StringToByteArray("7E 00 00 00 00 08 00 FE 81 7E")
        Else
            Unisoc_Thread.DiagPayload = Unisoc_Checksum.StringToByteArray("7E 00 00 00 00 08 00 FE 95 7E")
            Diag2.Checked = True
            Diag1.Checked = False
        End If
    End Sub

    Private Sub Diag2_CheckedChanged(sender As Object, e As EventArgs) Handles Diag2.CheckedChanged
        If Diag2.Checked Then
            Unisoc_Thread.DiagPayload = Unisoc_Checksum.StringToByteArray("7E 00 00 00 00 08 00 FE 81 7E")
            Diag2.Checked = True
            Diag1.Checked = False
        Else
            Unisoc_Thread.DiagPayload = Unisoc_Checksum.StringToByteArray("7E 00 00 00 00 08 00 FE 95 7E")
            Diag1.Checked = True
            Diag2.Checked = False
        End If
    End Sub

    Private Sub CK_ImeiImfo_CheckedChanged(sender As Object, e As EventArgs) Handles CK_ImeiImfo.CheckedChanged
        If CK_ImeiImfo.Checked Then
            Lab_info.ForeColor = Color.Red
            Grp_imei.Enabled = True
        Else
            Lab_info.ForeColor = Color.Silver
            Grp_imei.Enabled = False
        End If
    End Sub

    Private Sub Lab_info_Click(sender As Object, e As EventArgs) Handles Lab_info.Click
        If CK_ImeiImfo.Checked Then
            CK_ImeiImfo.Checked = False
        Else
            CK_ImeiImfo.Checked = True
        End If
    End Sub
    Private Sub XtraTabControl1_SelectedPageChanged(sender As Object, e As DevExpress.XtraTab.TabPageChangedEventArgs) Handles XtraTabControl1.SelectedPageChanged
        If XtraTabControl1.SelectedTabPage Is XtraTabPage4 Then
            ProcessSPD = "Read Info"
            Rd_info.Checked = True
            Diag1.Checked = True
        End If
    End Sub

    Private Sub SimpleButton2_Click(sender As Object, e As EventArgs) Handles SimpleButton2.Click
        Dim str As String = Conversions.ToString(NewLateBinding.LateGet(sender, Nothing, "text", New Object(-1) {}, Nothing, Nothing, Nothing))
        If all_woker.worker.IsBusy Then
            Return
        End If
        ProcessSPD = str
        RichTextBox1.Clear()
        SPD_Woker.RunWorkerAsync()
        SPD_Woker.Dispose()
    End Sub

    Private Sub SimpleButton4_Click(sender As Object, e As EventArgs) Handles SimpleButton4.Click
        Dim str As String = Conversions.ToString(NewLateBinding.LateGet(sender, Nothing, "text", New Object(-1) {}, Nothing, Nothing, Nothing))
        If all_woker.worker.IsBusy Then
            Return
        End If
        ProcessSPD = str
        RichTextBox1.Clear()
        SPD_Woker.RunWorkerAsync()
        SPD_Woker.Dispose()
    End Sub

    Private Sub SimpleButton1_Click(sender As Object, e As EventArgs) Handles SimpleButton1.Click
        Dim str As String = Conversions.ToString(NewLateBinding.LateGet(sender, Nothing, "text", New Object(-1) {}, Nothing, Nothing, Nothing))
        If all_woker.worker.IsBusy Then
            Return
        End If
        ProcessSPD = str
        RichTextBox1.Clear()
        SPD_Woker.RunWorkerAsync()
        SPD_Woker.Dispose()
    End Sub

    Private Sub SimpleButton9_Click(sender As Object, e As EventArgs) Handles SimpleButton9.Click
        Dim str As String = Conversions.ToString(NewLateBinding.LateGet(sender, Nothing, "text", New Object(-1) {}, Nothing, Nothing, Nothing))
        If all_woker.worker.IsBusy Then
            Return
        End If
        ProcessSPD = str
        RichTextBox1.Clear()
        SPD_Woker.RunWorkerAsync()
        SPD_Woker.Dispose()
    End Sub

    Private Sub SimpleButton7_Click(sender As Object, e As EventArgs) Handles SimpleButton7.Click
        Dim str As String = Conversions.ToString(NewLateBinding.LateGet(sender, Nothing, "text", New Object(-1) {}, Nothing, Nothing, Nothing))
        If all_woker.worker.IsBusy Then
            Return
        End If
        ProcessSPD = str
        RichTextBox1.Clear()
        SPD_Woker.RunWorkerAsync()
        SPD_Woker.Dispose()
    End Sub

End Class
