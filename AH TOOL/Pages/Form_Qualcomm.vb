

Imports System.ComponentModel
Imports System.IO
Imports System.Text
Imports System.Xml
Imports adblib.Fastbootlib
Imports adblib.libadb
Imports AH_Tools.AH_Tools.advanced
Imports AH_Tools.AH_Tools.Mediatek
Imports AH_Tools.AH_Tools.Qmslphone
Imports AH_Tools.AH_Tools.Qualcomm
Imports AH_Tools.AH_Tools.Qualcomm.gptdata
Imports AH_Tools.AH_Tools.Samsung
Imports AH_Tools.AH_Tools.usb
Imports AH_Tools.ColokToolUI
Imports DevExpress.XtraEditors
Imports Microsoft.VisualBasic.CompilerServices

Public Class Form_Qualcomm
    Private thread As New ThreadHandeling()
    Private fastboot As New fastboot()
    Private adbc As New AdbClient()
    Public ProcessQC As String = "Read Info"
    Public Sub Loadinglock()
        RichLog.RichTextBox1 = RichTextBox1
        ProgresBar_UI.ProcessBars1 = ProgressBarControl1
        Rd_info.Checked = True
        RichTextBox1.Clear()
        If User_List.Brand = "XIAOMI" Then
            XtraTabPage7.PageVisible = False
            XtraTabPage5.PageVisible = True
            XtraTabPage10.PageVisible = False
            XtraTabPage8.PageVisible = False
            XtraTabPage9.PageVisible = True
            Rd_readcreat.Visible = True
            Rd_writecrt.Visible = True
            Pnl_MI.Controls.Clear()
            Pnl_MI.Controls.Add(Main.Menu_MiFlash)
            Main.Menu_MiFlash.BringToFront()
            Main.Menu_MiFlash.Dock = DockStyle.Fill
            Main.Menu_MiFlash.Loadinglock()
            Model_List.Buttonlist_Xiaomi(Main.Menu_QC.QC_Control)
        ElseIf User_List.Brand = "SAMSUNG" Then
            XtraTabPage7.PageVisible = False
            XtraTabPage5.PageVisible = False
            XtraTabPage10.PageVisible = True
            XtraTabPage8.PageVisible = True
            Pnl_MI.Controls.Clear()
            Pnl_odin.Controls.Clear()
            Pnl_odin.Controls.Add(Main.Menu_odin)
            Main.Menu_odin.BringToFront()
            Main.Menu_odin.Dock = DockStyle.Fill
            Main.Menu_odin.Loadinglock()
            Model_List.Buttonlist_Qualcomm(User_List.Devices + " " + User_List.Model, Main.Menu_QC.QC_Control, User_List.buttonInfo)
            Rd_writecrt.Visible = False
            Rd_readcreat.Visible = False
            XtraTabPage9.PageVisible = False
        ElseIf User_List.Brand = "OPPO" OrElse User_List.Brand = "REALME" OrElse User_List.Brand = "ONE PLUS" Then
            XtraTabPage7.PageVisible = True
            XtraTabPage5.PageVisible = True
            XtraTabPage10.PageVisible = False
            XtraTabPage8.PageVisible = False
            Pnl_MI.Controls.Clear()
            Model_List.Buttonlist_Qualcomm(User_List.Devices + " " + User_List.Model, Main.Menu_QC.QC_Control, User_List.buttonInfo)
            Rd_writecrt.Visible = False
            Rd_readcreat.Visible = False
            XtraTabPage9.PageVisible = False
        Else
            Pnl_MI.Controls.Clear()
            XtraTabPage7.PageVisible = False
            XtraTabPage5.PageVisible = True
            XtraTabPage10.PageVisible = False
            XtraTabPage8.PageVisible = False
            Model_List.Buttonlist_Qualcomm(User_List.Devices + " " + User_List.Model, Main.Menu_QC.QC_Control, User_List.buttonInfo)
            Rd_writecrt.Visible = False
            Rd_readcreat.Visible = False
            XtraTabPage9.PageVisible = False
        End If
        Model_List.Buttonlist_Adb(User_List.Brand, Main.Menu_QC.ADB_Control)
        Model_List.Buttonlist_fb(User_List.Brand, Main.Menu_QC.FB_Control)
        XtraTabControl1.SelectedTabPage = XtraTabPage1
        tab_xtra.SelectedTabPage = XtraTabPage3
        DatalistView.Rows.Clear()
        TextFirmware.Text = ""
        TextCustom.Text = ""
        ServerLoader.Checked = True
        Cmb_xml.SelectedIndex = 2
    End Sub
    Public Sub QC_Unlock(sender As Object, e As EventArgs)
        Dim str As String = Conversions.ToString(NewLateBinding.LateGet(sender, Nothing, "text", New Object(-1) {}, Nothing, Nothing, Nothing))
        If all_woker.worker.IsBusy Then
            Return
        End If
        ProcessQC = str
        qualcom.mode = modecmd.oneclick
        qualcom.cmd = command.auto
        qualcom.partlist.Clear()
        If ProcessQC = "Format Data" Then
            qualcom.partlist.AddRange(New String() {"frp", "config", "userdata"})
        ElseIf ProcessQC = "Reset FRP" Then
            qualcom.partlist.AddRange(New String() {"frp", "config"})
        ElseIf ProcessQC = "Remove Micloud [ MIUI,HyperOS ]" Then
            qualcom.partlist.AddRange(New String() {"frp", "config", "modem", "modem_a", "modem_b"})
        ElseIf ProcessQC = "Remove Micloud Disable[ MIUI,HyperOS ]" Then
            qualcom.partlist.AddRange(New String() {"frp", "config", "modem", "modem_a", "modem_b", "persist", "persistbak"})
        ElseIf ProcessQC = "Enable Micloud Account" Then
            qualcom.partlist.AddRange(New String() {"modem", "modem_a", "modem_b", "persist", "persistbak"})
        ElseIf ProcessQC = "Formating EFS" Then
            qualcom.partlist.AddRange(New String() {"fsc", "fsg", "modemst1", "modemst2"})
        End If
        RichTextBox1.Clear()
        Qualcomm_Woker.RunWorkerAsync()
        Qualcomm_Woker.Dispose()
    End Sub


    Public Sub QC_Unlock_Univ(sender As Object, e As EventArgs)
        Dim str As String = Conversions.ToString(NewLateBinding.LateGet(sender, Nothing, "text", New Object(-1) {}, Nothing, Nothing, Nothing))
        If all_woker.worker.IsBusy Then
            Return
        End If
        ProcessQC = str
        qualcom.process = str
        qualcom.mode = modecmd.oneclick
        qualcom.cmd = command.oneclick
        RichTextBox1.Clear()
        Qualcomm_Woker.RunWorkerAsync()
        Qualcomm_Woker.Dispose()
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

    Private Sub Btn_stop_Click(sender As Object, e As EventArgs) Handles Btn_stop.Click
        If all_woker.worker.IsBusy Then
            winUsb.devices.Dispose()
            all_woker.canceled()
        End If
    End Sub

    Private Sub Qualcomm_Woker_RunWorkerCompleted(sender As Object, e As System.ComponentModel.RunWorkerCompletedEventArgs) Handles Qualcomm_Woker.RunWorkerCompleted
        Main.Watch.Stop()
        Elapseddone(Main.Watch)
    End Sub

    Private Sub Qualcomm_Woker_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles Qualcomm_Woker.DoWork
        Main.Watch.Reset()
        Main.Watch.Start()
        all_woker.thread(Qualcomm_Woker, e)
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
                    RichLog.RichLogs(ProcessQC, Color.DeepSkyBlue, True, True)
                    ProcessLog("Waiting for device...")
                    RichLogs("Waiting for device...", Color.White)
                    If usbstate.finderusb(New List(Of String)() From {"9008"}, "9008") Then
                        RichLogs($"{usbstate.portcom}", Color.GreenYellow, True, True)
                        RichLogs(" ⦁ USB Devices : ", Color.White)
                        RichLogs($" {usbstate.usbFriendly}", Color.DeepSkyBlue, True, True)
                        RichLogs(" ⦁ USB Id : ", Color.White)
                        RichLogs($" {usbstate.hardwareId}", Color.DeepSkyBlue, True, True)
                        If thread.getconfiguration(usbstate.portcom) Then
                            If User_List.Patch = "auth_4" Then
                                winUsb.IsClose()
                                Return
                            End If
                            If qualcom.mode = modecmd.flash Then
                                If qualcom.cmd = command.flash Or qualcom.cmd = command.writein Or qualcom.cmd = command.bacup Or qualcom.cmd = command.erase Then
                                    qualcom.Stringxml = "<?xml version=""1.0"" ?>" & vbCrLf
                                    qualcom.Stringxml &= "<data>" & vbCrLf
                                    For Each readerxml As xmlrows In xmlrows.xmlrow
                                        qualcom.Stringxml &= String.Format("  <program SECTOR_SIZE_IN_BYTES=""{0}"" file_sector_offset=""0"" filename=""{1}"" label=""{2}"" num_partition_sectors=""{3}"" physical_partition_number=""{4}"" start_sector=""{5}""/>" & vbCrLf, readerxml.sector_size, readerxml.filename, readerxml.label, readerxml.num_partition_sectors, readerxml.physical_partition_number, readerxml.start_sector)
                                    Next readerxml
                                    qualcom.Stringxml &= "</data>"
                                End If
                                settflash(qualcom.cmd)
                            Else
                                If User_List.Brand = "XIAOMI" Then
                                    thread.Get_gpt()
                                    If Ck_Readinfo.Checked Then
                                        thread.read_sytem_info()
                                    End If
                                Else
                                    If Cmb_Type.SelectedIndex = 0 Then
                                        thread.Get_gpt()
                                        If Ck_Readinfo.Checked Then
                                            thread.read_sytem_info()
                                        End If
                                    Else
                                        RichLogs($"Getting Partition List...", Color.White)
                                        RichLogs("OK ", Color.GreenYellow, True)
                                        RichLogs("[", Color.White)
                                        RichLogs("126", Color.White)
                                        RichLogs("] ", Color.White, False, True)
                                        If Ck_Readinfo.Checked Then
                                            RichLogs("Getting device Info...", Color.White, False, False)
                                            RichLogs("OK", Color.GreenYellow, True, True)
                                        End If
                                    End If
                                End If
                                If qualcom.cmd = command.oneclick Then
                                    thread.oneclicker(qualcom.Stringxml, True)
                                Else
                                    sett_unlock(ProcessQC)
                                End If
                            End If
                        End If
                        winUsb.IsClose()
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
    Private Function settflash(ByVal mode As command) As Boolean
        If mode = command.erase Then
            Return thread.erasepartition(qualcom.Stringxml)
        ElseIf mode = command.bacup Then
            If thread.readpartition(xmlrows.xmlrow) Then
            End If
        ElseIf mode = command.flash Then
            If thread.writepartition(qualcom.Stringxml, CheckSkipEFS.Checked, QcReboot.Checked) Then
            End If
        ElseIf mode = command.writein Then
            If thread.writeselected(qualcom.Stringxml, False) Then
            End If
        ElseIf mode = command.readgpt Then
            thread.Get_gpt()
            thread.read_sytem_info()
            thread.printpartition(DatalistView)
        End If
        Return False
    End Function
    Private Function sett_unlock(ByVal mode As String) As Boolean
        If mode = "Read Info" Then
            Return True
        ElseIf mode = "Format Data" Then
            Return thread.erasepartition(qualcom.partlist, QcReboot.Checked)
        ElseIf mode = "Reset FRP" Then
            Return thread.erasepartition(qualcom.partlist, QcReboot.Checked)
        ElseIf mode = "Remove Micloud [ MIUI,HyperOS ]" Then
            Return thread.micloud(qualcom.partlist, enable:=True, QcReboot.Checked)
        ElseIf mode = "Remove Micloud Disable[ MIUI,HyperOS ]" Then
            Return thread.micloud(qualcom.partlist, enable:=False, QcReboot.Checked)
        ElseIf mode = "Enable Micloud Account" Then
            Return thread.micloud(qualcom.partlist, enable:=True, QcReboot.Checked)
        ElseIf mode = "Formating EFS" Then
            Return thread.erasepartition(qualcom.partlist, QcReboot.Checked)
        ElseIf mode = "Read GPT" Then
            thread.printpartition(DatalistView)
        End If
        Return False
    End Function

    Public Sub fasboot_Unlock(sender As Object, e As EventArgs)
        Dim str As String = Conversions.ToString(NewLateBinding.LateGet(sender, Nothing, "text", New Object(-1) {}, Nothing, Nothing, Nothing))
        If all_woker.worker.IsBusy Then
            Return
        End If
        ProcessQC = str
        RichTextBox1.Clear()
        Fastboot_Woker.RunWorkerAsync()
        Fastboot_Woker.Dispose()
    End Sub

    Private Sub Fastboot_Woker_RunWorkerCompleted(sender As Object, e As System.ComponentModel.RunWorkerCompletedEventArgs) Handles Fastboot_Woker.RunWorkerCompleted
        Main.Watch.Stop()
        Elapseddone(Main.Watch)
    End Sub

    Private Sub Diag_Woker_RunWorkerCompleted(sender As Object, e As System.ComponentModel.RunWorkerCompletedEventArgs) Handles Diag_Woker.RunWorkerCompleted
        Main.Watch.Stop()
        Elapseddone(Main.Watch)
    End Sub
    Private Sub Fastboot_Woker_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles Fastboot_Woker.DoWork
        Main.Watch.Reset()
        Main.Watch.Start()
        all_woker.thread(Fastboot_Woker, e)
        RichLogs("Checking Connection...", Color.White)
        Dim product As String = String.Empty
        Dim slot As String = String.Empty
        Dim token As String = String.Empty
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
                    RichLog.RichLogs(ProcessQC, Color.DeepSkyBlue, True, True)
                    ProcessLog("Waiting Fastboot Devices...")
                    RichLogs("Waiting Fastboot Devices... ", Color.White)
                    If fastboot.IsOpen(60, all_woker.worker) Then
                        RichLogs($"OK", Color.GreenYellow, True, True)
                        RichLogs(" ⦁ SN : ", Color.White)
                        RichLogs($"{fastboot.SerialNumber}", Color.DeepSkyBlue, True, True)
                        RichLogs(" ⦁ Manufacturer : ", Color.White)
                        RichLogs($"{fastboot.Manufacturer}", Color.DeepSkyBlue, True, True)
                        Dim deviceinfo As List(Of fastboot.deviceinfo) = fastboot.getdevicesinfo(fastboot.getmitoken)
                        If deviceinfo IsNot Nothing AndAlso deviceinfo.Count > 3 Then
                            For Each devices As fastboot.deviceinfo In deviceinfo
                                If devices.Info = "product name:" Then
                                    product = devices.Found
                                ElseIf devices.Info = "active slot:" Then
                                    slot = devices.Found
                                ElseIf devices.Info = "token:" Then
                                    token = devices.Found
                                End If
                                RichLogs($" ⦁ {devices.Info.ToUpper.Replace(":", " : ")}", Color.White)
                                RichLogs($"{devices.Found.ToUpper}", Color.DeepSkyBlue, True, True)
                            Next devices
                        End If
                        If ProcessQC = "Read Info" Then
                            RichLogs(String.Format("{0}... ", ProcessQC), Color.White)
                            RichLogs($"OK", Color.GreenYellow, True, True)
                        ElseIf ProcessQC = "Reset FRP" Then
                            RichLogs(String.Format("{0}... ", ProcessQC), Color.White)
                            If flashfastboot(fastboot, "erase:frp") Then
                            End If
                            RichLogs("Reboting device... ", Color.White)
                            fastboot.Fastbootcmd($"reboot")
                            RichLogs("OK", Color.GreenYellow, True, True)
                        ElseIf ProcessQC = "Format Data" Then
                            RichLogs(String.Format("{0}... ", ProcessQC), Color.White)
                            If flashfastboot(fastboot, "erase:userdata") Then
                            End If
                            RichLogs("Reset FRP... ", Color.White)
                            If flashfastboot(fastboot, "erase:frp") Then
                            End If
                            RichLogs("Reboting device... ", Color.White)
                            fastboot.Fastbootcmd($"reboot")
                            RichLogs("OK", Color.GreenYellow, True, True)
                        ElseIf ProcessQC = "Fix SoftBrix" Then
                            Dim s = String.Empty
                            If slot.ToLower() = "a" Then
                                s = "b"
                            Else
                                s = "a"
                            End If
                            RichLogs(String.Format("{0}... ", ProcessQC), Color.White)
                            If flashfastboot(fastboot, $"set_active:{s}") Then
                            End If
                            RichLogs("Reboting device... ", Color.White)
                            fastboot.Fastbootcmd($"reboot")
                            RichLogs("OK", Color.GreenYellow, True, True)
                        ElseIf ProcessQC = "Reboot Normal" Then
                            RichLogs(String.Format("{0}... ", ProcessQC), Color.White)
                            flashfastboot(fastboot, "reboot")
                            RichLogs("OK", Color.GreenYellow, True, True)
                        ElseIf ProcessQC = "Reboot EDL" Then
                            RichLogs($"Request auth token use {prices_list.fdl.Item1} Credit...", Color.White)
                            Dim result As DialogResult = XtraMessageBox.Show($"This Method Uses Credit: {prices_list.fdl.Item1 & vbNewLine}Are you sure you want to continue?", Main.namesoftware, MessageBoxButtons.YesNo, MessageBoxIcon.Information)
                            If result = DialogResult.Yes Then
                                RichLogs("OK", Color.GreenYellow, True, True)
                                If Not String.IsNullOrEmpty(product) AndAlso Not String.IsNullOrEmpty(token) Then
                                    RichLogs($"Request Authenticating from Server...", Color.White)
                                    If User_Reg.Login.Credit > 0 AndAlso User_Reg.Login.Credit - prices_list.fdl.Item1 >= 0 Then
                                        Dim configs = "{" & $"""productName"" : ""{product}"", ""token"" : ""{token}""" & "}"
                                        Dim c64 = Convert.ToBase64String(Encoding.UTF8.GetBytes(configs))
                                        Dim vtr = OOps.loping(c64, fastboot.SerialNumber, "4")
                                        Dim success = vtr.Item1
                                        Dim looping = vtr.Item2
                                        If success Then
                                            RichLogs("OK", Color.GreenYellow, True, True)
                                            RichLogs("Writing authdata...", Color.White)
                                            If fastboot.writedata(looping) Then
                                                RichLogs("OK", Color.GreenYellow, True, True)
                                                RichLogs($"Rebooting edl...", Color.White)
                                                If flashfastboot(fastboot, "oem edl") Then
                                                End If
                                            Else
                                                RichLogs("Failed", Color.Red, True, True)
                                                RichLogs($"Info : Failed to disable auth!", Color.Red, True, True)
                                            End If
                                        End If
                                    Else
                                        RichLogs("Failed", Color.Red, True, True)
                                        RichLogs($"Info : Credit Balance Not Enough!", Color.Red, True, True)
                                    End If
                                Else
                                    RichLogs($"Failed", Color.Red, True, True)
                                    RichLogs($"Info : Failed Generate Token auth!", Color.Red, True, True)
                                End If
                            Else
                                RichLogs($"Failed", Color.Red, True, True)
                                RichLogs($"Info : User Canceled!", Color.Red, True, True)
                            End If
                        ElseIf ProcessQC = "Instan Unlock bootloader" Then
                            RichLogs($"Request auth token use {prices_list.ubl.Item1} Credit...", Color.White)
                            Dim result As DialogResult = XtraMessageBox.Show($"This Method Uses Credit: {prices_list.ubl.Item1 & vbNewLine}Are you sure you want to continue?", Main.namesoftware, MessageBoxButtons.YesNo, MessageBoxIcon.Information)
                            If result = DialogResult.Yes Then
                                RichLogs("OK", Color.GreenYellow, True, True)
                                RichLogs($"Request Authenticating from Server...", Color.White)
                                Console.WriteLine($"product:{product} token {token}")
                                If Not String.IsNullOrEmpty(product) AndAlso Not String.IsNullOrEmpty(token) Then
                                    If User_Reg.Login.Credit > 0 AndAlso User_Reg.Login.Credit - prices_list.ubl.Item1 >= 0 Then
                                        Dim configs = "{" & $"""productName"" : ""{product}"", ""token"" : ""{token}""" & "}"
                                        Dim c64 = Convert.ToBase64String(Encoding.UTF8.GetBytes(configs))
                                        Dim vtr = OOps.loping(c64, fastboot.SerialNumber, "3")
                                        Dim success = vtr.Item1
                                        Dim looping = vtr.Item2
                                        If success Then
                                            RichLogs("OK", Color.GreenYellow, True, True)
                                            RichLogs("Writing authdata...", Color.White)
                                            If fastboot.writedata(looping) Then
                                                RichLogs("OK", Color.GreenYellow, True, True)
                                                RichLogs($"Unlock Bootloader... ", Color.White)
                                                flashfastboot(fastboot, "oem unlock")
                                            Else
                                                RichLogs("Failed", Color.Red, True, True)
                                                RichLogs($"Info : Failed to disable auth!", Color.Red, True, True)
                                            End If
                                        End If
                                    Else
                                        RichLogs("Failed", Color.Red, True, True)
                                        RichLogs($"Info : Credit Balance Not Enough!", Color.Red, True, True)
                                    End If
                                Else
                                    RichLogs($"Failed", Color.Red, True, True)
                                    RichLogs($"Info : Failed Generate Token auth!", Color.Red, True, True)
                                End If
                            Else
                                RichLogs($"Failed", Color.Red, True, True)
                                RichLogs($"Info : User Canceled!", Color.Red, True, True)
                            End If
                        ElseIf ProcessQC = "Format EFS" Then
                            RichLogs("Reset fsg... ", Color.White)
                            If flashfastboot(fastboot, "erase:fsg") Then
                            End If
                            RichLogs("Reset modemst1... ", Color.White)
                            If flashfastboot(fastboot, "erase:modemst1") Then
                            End If
                            RichLogs("Reset modemst2... ", Color.White)
                            If flashfastboot(fastboot, "erase:modemst2") Then
                            End If
                            RichLogs("Reboting device... ", Color.White)
                            fastboot.Fastbootcmd($"reboot")
                            RichLogs("OK", Color.GreenYellow, True, True)
                        ElseIf ProcessQC = "Unlock Bootloader" Then
                            If User_List.Brand = "VIVO" Then
                                RichLogs("Unlock Bootloader 1... ", Color.White)
                                fastboot.Fastbootcmd($"oem unlock")
                                RichLogs("OK", Color.GreenYellow, True, True)
                                RichLogs("Unlock Bootloader 2... ", Color.White)
                                fastboot.Fastbootcmd($"oem unlock-go")
                                RichLogs("OK", Color.GreenYellow, True, True)
                                RichLogs("Unlock Bootloader 3... ", Color.White)
                                fastboot.Fastbootcmd($"flashing unlock_critical")
                                RichLogs("OK", Color.GreenYellow, True, True)
                                RichLogs("Unlock Bootloader 4... ", Color.White)
                                fastboot.Fastbootcmd($"flashing unlock")
                                RichLogs("OK", Color.GreenYellow, True, True)
                            Else
                                RichLogs("Unlock Bootloader 1... ", Color.White)
                                fastboot.Fastbootcmd($"oem unlock")
                                RichLogs("OK", Color.GreenYellow, True, True)
                                RichLogs("Unlock Bootloader 2... ", Color.White)
                                fastboot.Fastbootcmd($"flashing unlock")
                                RichLogs("OK", Color.GreenYellow, True, True)
                            End If
                            RichLogs("Reboting device... ", Color.White)
                            fastboot.Fastbootcmd($"reboot")
                            RichLogs("OK", Color.GreenYellow, True, True)
                        ElseIf ProcessQC = "Lock bootloader" Then
                            RichLogs("Lock Bootloader... ", Color.White)
                            fastboot.Fastbootcmd($"flashing unlock")
                            RichLogs("OK", Color.GreenYellow, True, True)
                            RichLogs("Reboting device... ", Color.White)
                            fastboot.Fastbootcmd($"reboot")
                            RichLogs("OK", Color.GreenYellow, True, True)
                        ElseIf ProcessQC = "Reset Huawei ID" Then
                            RichLogs("Huawei ID", Color.DeepSkyBlue, True, False)
                            RichLogs("... ", Color.White, False, False)
                            Dim ID = fastboot.cmd("oem oeminfoerase-antithivestate")
                            RichLogs("OK", Color.GreenYellow, True, True)
                            RichLogs("Reseting ", Color.White, False, False)
                            RichLogs("FRP", Color.DeepSkyBlue, True, False)
                            RichLogs("... ", Color.White, False, False)
                            ID = fastboot.cmd("oem frp-erase")
                            RichLogs("OK", Color.GreenYellow, True, True)
                            RichLogs("Reboting device... ", Color.White)
                            fastboot.Fastbootcmd($"reboot")
                            RichLogs("OK", Color.GreenYellow, True, True)
                        ElseIf ProcessQC = "Format Data (UBL Only)" Then
                            RichLogs(String.Format("{0}... ", ProcessQC), Color.White)
                            If flashfastboot(fastboot, "erase:userdata") Then
                            End If
                            RichLogs("Reset FRP... ", Color.White)
                            If flashfastboot(fastboot, "erase:frp") Then
                            End If
                            RichLogs("Reboting device... ", Color.White)
                            fastboot.Fastbootcmd($"reboot")
                            RichLogs("OK", Color.GreenYellow, True, True)
                        ElseIf ProcessQC = "Reset FRP (UBL Only)" Then
                            RichLogs(String.Format("{0}... ", ProcessQC), Color.White)
                            If flashfastboot(fastboot, "erase:frp") Then
                            End If
                            RichLogs("Reboting device... ", Color.White)
                            fastboot.Fastbootcmd($"reboot")
                            RichLogs("OK", Color.GreenYellow, True, True)
                        ElseIf ProcessQC = "Format Micloud (UBL Only)" Then
                            RichLogs(String.Format("{0}... ", ProcessQC), Color.White)
                            If flashfastboot(fastboot, "erase:persist") Then
                            End If
                            RichLogs("Reboting device... ", Color.White)
                            fastboot.Fastbootcmd($"reboot")
                            RichLogs("OK", Color.GreenYellow, True, True)
                        ElseIf ProcessQC = "Enable ADB" Then
                            RichLogs(String.Format("{0}... ", ProcessQC), Color.White)
                            If flashfastboot(fastboot, "oem adb_enable") Then
                            End If
                            RichLogs("Reboting device... ", Color.White)
                            fastboot.Fastbootcmd($"reboot")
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
    Private Function flashfastboot(ByVal f As fastboot, ByVal s As String) As Boolean
        Dim response As fastboot.Response = f.cmd(s)
        Delay(0.5)
        Dim hasil = $"{response.Status}"
        If hasil = "Okay" Then
            RichLogs($"OK", Color.GreenYellow, True, True)
            Return True
        Else
            RichLogs($"Failed", Color.Red, True, True)
            RichLogs($"Info : {hasil}", Color.Red, True, True)
            Return False
        End If
    End Function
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
                    RichLog.RichLogs(ProcessQC, Color.DeepSkyBlue, True, True)
                    ProcessLog("Waiting for device...")
                    RichLogs("Waiting for device...", Color.White)
                    If usbstate.finderusb(New List(Of String)() From {"modem"}, "modem") Then
                        RichLogs($"{usbstate.portcom}", Color.GreenYellow, True, True)
                        RichLogs(" ⦁ USB Devices : ", Color.White)
                        RichLogs($" {usbstate.usbFriendly}", Color.DeepSkyBlue, True, True)
                        RichLogs(" ⦁ USB Id : ", Color.White)
                        RichLogs($" {usbstate.hardwareId}", Color.DeepSkyBlue, True, True)
                        Samsung_MTP.sett_mtp(usbstate.portcom, ProcessQC)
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

    Private Sub MTP_Woker_RunWorkerCompleted(sender As Object, e As System.ComponentModel.RunWorkerCompletedEventArgs) Handles MTP_Woker.RunWorkerCompleted
        Main.Watch.Stop()
        Elapseddone(Main.Watch)
    End Sub

    Private Sub Rd_info_CheckedChanged(sender As Object, e As EventArgs) Handles Rd_info.CheckedChanged
        If Rd_info.Checked Then
            ProcessQC = DirectCast(sender, CheckEdit).Text
            Rd_info.Checked = True
            Rd_imei.Checked = False
            Rd_qcnbak.Checked = False
            Rd_writeqcn.Checked = False
            Rd_writeqcn2.Checked = False
            Rd_readcreat.Checked = False
            Rd_writecrt.Checked = False
        Else
            Rd_info.Checked = False
        End If
    End Sub

    Private Sub Rd_imei_CheckedChanged(sender As Object, e As EventArgs) Handles Rd_imei.CheckedChanged
        If Rd_imei.Checked Then
            ProcessQC = DirectCast(sender, CheckEdit).Text
            Rd_info.Checked = False
            Rd_imei.Checked = True
            Rd_qcnbak.Checked = False
            Rd_writeqcn.Checked = False
            Rd_writeqcn2.Checked = False
            Rd_readcreat.Checked = False
            Rd_writecrt.Checked = False
        Else
            Rd_imei.Checked = False
        End If
    End Sub

    Private Sub Rd_qcnbak_CheckedChanged(sender As Object, e As EventArgs) Handles Rd_qcnbak.CheckedChanged
        If Rd_qcnbak.Checked Then
            ProcessQC = DirectCast(sender, CheckEdit).Text
            Rd_info.Checked = False
            Rd_imei.Checked = False
            Rd_qcnbak.Checked = True
            Rd_writeqcn.Checked = False
            Rd_writeqcn2.Checked = False
            Rd_readcreat.Checked = False
            Rd_writecrt.Checked = False
        Else
            Rd_qcnbak.Checked = False
        End If
    End Sub

    Private Sub Rd_writeqcn_CheckedChanged(sender As Object, e As EventArgs) Handles Rd_writeqcn.CheckedChanged
        If Rd_writeqcn.Checked Then
            ProcessQC = DirectCast(sender, CheckEdit).Text
            Rd_info.Checked = False
            Rd_imei.Checked = False
            Rd_qcnbak.Checked = False
            Rd_writeqcn.Checked = True
            Rd_writeqcn2.Checked = False
            Rd_readcreat.Checked = False
            Rd_writecrt.Checked = False
        Else
            Rd_writeqcn.Checked = False
        End If
    End Sub

    Private Sub Rd_writeqcn2_CheckedChanged(sender As Object, e As EventArgs) Handles Rd_writeqcn2.CheckedChanged
        If Rd_writeqcn2.Checked Then
            ProcessQC = DirectCast(sender, CheckEdit).Text
            Rd_info.Checked = False
            Rd_imei.Checked = False
            Rd_qcnbak.Checked = False
            Rd_writeqcn.Checked = False
            Rd_writeqcn2.Checked = True
            Rd_readcreat.Checked = False
            Rd_writecrt.Checked = False
        Else
            Rd_writeqcn2.Checked = False
        End If
    End Sub

    Private Sub Rd_readcreat_CheckedChanged(sender As Object, e As EventArgs) Handles Rd_readcreat.CheckedChanged
        If Rd_readcreat.Checked Then
            ProcessQC = DirectCast(sender, CheckEdit).Text
            Rd_info.Checked = False
            Rd_imei.Checked = False
            Rd_qcnbak.Checked = False
            Rd_writeqcn.Checked = False
            Rd_writeqcn2.Checked = False
            Rd_readcreat.Checked = True
            Rd_writecrt.Checked = False
        Else
            Rd_readcreat.Checked = False
        End If
    End Sub

    Private Sub Rd_writecrt_CheckedChanged(sender As Object, e As EventArgs) Handles Rd_writecrt.CheckedChanged
        If Rd_writecrt.Checked Then
            ProcessQC = DirectCast(sender, CheckEdit).Text
            Rd_info.Checked = False
            Rd_imei.Checked = False
            Rd_qcnbak.Checked = False
            Rd_writeqcn.Checked = False
            Rd_writeqcn2.Checked = False
            Rd_readcreat.Checked = False
            Rd_writecrt.Checked = True
        Else
            Rd_writecrt.Checked = False
        End If
    End Sub

    Private Sub Btn_job_univ_Click(sender As Object, e As EventArgs) Handles Btn_job_univ.Click
        If all_woker.worker.IsBusy Then
            Return
        End If
        If ProcessQC = "Write IMEI" Then
            If CK_ImeiImfo.Checked = False Then
                XtraMessageBox.Show("Please check the IMEI and tick the announcement first.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information)
                Return
            End If
            If Ck_Imei1qc.Checked Then
                ImeiDotnet.IMEI1 = QC_IMEI1.Text
            End If
            If Ck_Imei2qc.Checked Then
                ImeiDotnet.IMEI2 = QC_IMEI2.Text
            End If
            If Ck_Imei1qc.Checked AndAlso ImeiDotnet.IMEI1.Length < 15 Or ImeiDotnet.IMEI1 Is "000000000000000" Then
                XtraMessageBox.Show("Incorrect entry: IMEI must be (15 characters).")
                Return
            End If
            If Ck_Imei2qc.Checked AndAlso ImeiDotnet.IMEI2.Length < 15 Or ImeiDotnet.IMEI2 Is "000000000000000" Then
                XtraMessageBox.Show("Incorrect entry: IMEI must be (15 characters).")
                Return
            End If
        End If
        If ProcessQC = "Write QCN" Then
            Dim openFileDialog As New OpenFileDialog With {
                   .Filter = "QCN Files|*.qcn;*.xqcn|All Files|*.*"
               }
            If openFileDialog.ShowDialog().Equals(DialogResult.OK) Then
                ImeiDotnet.QcnFile = openFileDialog.FileName
            Else
                Return
            End If
        End If
        If ProcessQC = "Write QCN + IMEI" Then
            Dim openFileDialog As New OpenFileDialog With {
                   .Filter = "QCN Files|*.qcn;*.xqcn|All Files|*.*"
               }
            If openFileDialog.ShowDialog().Equals(DialogResult.OK) Then
                ImeiDotnet.QcnFile = openFileDialog.FileName
            Else
                Return
            End If
            If CK_ImeiImfo.Checked = False Then
                XtraMessageBox.Show("Please check the IMEI and tick the announcement first.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information)
                Return
            End If
            If Ck_Imei1qc.Checked Then
                ImeiDotnet.IMEI1 = QC_IMEI1.Text
            End If
            If Ck_Imei2qc.Checked Then
                ImeiDotnet.IMEI2 = QC_IMEI2.Text
            End If
            If Ck_Imei1qc.Checked AndAlso ImeiDotnet.IMEI1.Length < 15 Or ImeiDotnet.IMEI1 Is "000000000000000" Then
                XtraMessageBox.Show("Incorrect entry: IMEI must be (15 characters).")
                Return
            End If
            If Ck_Imei2qc.Checked AndAlso ImeiDotnet.IMEI2.Length < 15 Or ImeiDotnet.IMEI2 Is "000000000000000" Then
                XtraMessageBox.Show("Incorrect entry: IMEI must be (15 characters).")
                Return
            End If
        End If
        If ProcessQC = "Write Critical Data" Then
            Dim openFileDialog As New OpenFileDialog With {
                   .Title = "Choice Critical Data File !",
                   .InitialDirectory = System.Environment.GetFolderPath(Environment.SpecialFolder.MyComputer)
               }
            If openFileDialog.ShowDialog().Equals(DialogResult.OK) Then
                ImeiDotnet.QcnFile = openFileDialog.FileName
            Else
                Return
            End If
        End If
        RichTextBox1.Clear()
        Diag_Woker.RunWorkerAsync()
        Diag_Woker.Dispose()
    End Sub

    Private Sub Diag_Woker_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles Diag_Woker.DoWork
        Main.Watch.Reset()
        Main.Watch.Start()
        all_woker.thread(Diag_Woker, e)
        RichLogs("Checking Connection...", Color.White)
        Dim diagInfo As DiagInfo = New DiagInfo()
        Dim phone As Phone = New Phone()
        Dim handlercall As Diagphone = New Diagphone(phone)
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
                    RichLog.RichLogs(ProcessQC, Color.DeepSkyBlue, True, True)
                    ProcessLog("Waiting Qualcom USB Diagnostic...")
                    RichLogs("Waiting Qualcom USB Diagnostic...", Color.White)
                    If usbstate.finderusb(New List(Of String)() From {"diagnostic"}, "diagnostic") Then
                        RichLogs($"{usbstate.portcom}", Color.GreenYellow, True, True)
                        RichLogs(" ⦁ USB Devices : ", Color.White)
                        RichLogs($" {usbstate.usbFriendly}", Color.DeepSkyBlue, True, True)
                        RichLogs(" ⦁ USB Id : ", Color.White)
                        RichLogs($" {usbstate.hardwareId}", Color.DeepSkyBlue, True, True)
                        diagInfo.portnum = usbstate.portcom.Replace("COM", "")
                        diagInfo.Usbdiag = usbstate.hardwareId
                        If ProcessQC = "Read Info" Then
                            handlercall.Infos(diagInfo)
                        ElseIf ProcessQC = "Write IMEI" Then
                            If Ck_Imei1qc.Checked Then
                                RichLogs(" ⦁ Write IMEI1 : ", Color.White, False, False)
                                RichLogs(ImeiDotnet.IMEI1.ToString(), Color.DeepSkyBlue, True, False)
                                RichLogs("...", Color.White, False, False)
                                handlercall.Write_imeiphone(diagInfo, ImeiDotnet.IMEI1, 0)
                            End If
                            If Ck_Imei2qc.Checked Then
                                RichLogs(" ⦁ Write IMEI2 : ", Color.White, False, False)
                                RichLogs(ImeiDotnet.IMEI2.ToString(), Color.DeepSkyBlue, True, False)
                                RichLogs("...", Color.White, False, False)
                                handlercall.Write_imeiphone(diagInfo, ImeiDotnet.IMEI2, 1)
                            End If
                            If handlercall.RebootNormal(10000) Then
                                RichLogs("OK", Color.GreenYellow, True, True)
                            Else
                                RichLogs("Failed", Color.Red, True, True)
                            End If
                        ElseIf ProcessQC = "Backup QCN" Then
                            Dim lokasi = CurDir() & "/data/extension/backup/QCN"
                            Dim dir = New DirectoryInfo(lokasi)
                            If Not dir.Exists Then
                                dir.Create()
                            End If
                            handlercall.Read_WriteQcn(diagInfo, lokasi, True, True, False)
                        ElseIf ProcessQC = "Write QCN" Then
                            handlercall.Read_WriteQcn(diagInfo, ImeiDotnet.QcnFile, True, False, True)
                            If handlercall.RebootNormal(10000) Then
                                RichLogs("OK", Color.GreenYellow, True, True)
                            Else
                                RichLogs("Failed", Color.Red, True, True)
                            End If
                        ElseIf ProcessQC = "Write QCN + IMEI" Then
                            ProcessLog("Reading IMEI In QCN...")
                            RichLogs("Reading IMEI In QCN...", Color.White)
                            Dim xqcn As QCN_Editor = New QCN_Editor
                            xqcn.Qcn = ImeiDotnet.QcnFile
                            xqcn.QCNread(xqcn.Qcn)
                            Dim imei_status_1 = xqcn.IMEI_fixing(xqcn.extra2, "000000000000000")
                            Dim status = True
                            Dim numbers As String = xqcn.IMEI_fixing(xqcn.extra1, "000000000000000")
                            For Each Chrt In numbers
                                If Not Char.IsNumber(Chrt) Then status = False
                            Next
                            Dim imei_status_2 = String.Empty
                            If status = False Then
                                imei_status_2 = "000000000000000"
                            Else
                                imei_status_2 = xqcn.IMEI_fixing(xqcn.extra1, "000000000000000")
                            End If
                            RichLogs("OK", Color.GreenYellow, True, True)
                            RichLogs(" ⦁ IMEI1 : ", Color.White, False, False)
                            RichLogs(imei_status_1, Color.DeepSkyBlue, True, False)
                            RichLogs("...", Color.White, False, False)
                            RichLogs(" ⦁ IMEI2 : ", Color.White, False, False)
                            RichLogs(imei_status_2, Color.DeepSkyBlue, True, False)
                            RichLogs("...", Color.White, False, False)
                            ProcessLog("Writing IMEI to QCN...")
                            RichLogs("Writing IMEI to QCN...", Color.White)
                            Dim lokasi = CurDir() & "/data/extension/backup/QCN"
                            Dim dir = New DirectoryInfo(lokasi)
                            If Not dir.Exists Then
                                dir.Create()
                            End If
                            ImeiDotnet.QcnFile = lokasi & "/generate.qcn"
                            If File.Exists(ImeiDotnet.QcnFile) Then
                                File.Delete(ImeiDotnet.QcnFile)
                            End If
                            If Ck_Imei1qc.Checked AndAlso Ck_Imei1qc.Checked Then
                                RichLogs("OK", Color.GreenYellow, True, True)
                                xqcn.DualSimReg(ImeiDotnet.QcnFile, True)
                            ElseIf Ck_Imei1qc.Checked Then
                                RichLogs("OK", Color.GreenYellow, True, True)
                                xqcn.SingleSimReg(ImeiDotnet.QcnFile, True)
                            ElseIf Ck_Imei2qc.Checked Then
                                RichLogs("OK", Color.GreenYellow, True, True)
                                xqcn.Sim2Only(ImeiDotnet.QcnFile, True)
                            Else
                                RichLogs("Failed", Color.Red, True, True)
                                Return
                            End If
                            RichLogs("Cheking Encoding Info...", Color.White, False, False)
                            If Not File.Exists(ImeiDotnet.QcnFile) Then
                                RichLogs("Failed", Color.Red, True, True)
                                Return
                            End If
                            RichLogs("OK", Color.GreenYellow, True, True)
                            Dim hasil = ImeiDotnet.QcnFile
                            handlercall.Read_WriteQcn(diagInfo, ImeiDotnet.QcnFile, True, False, True)
                            If handlercall.RebootNormal(10000) Then
                                RichLogs("OK", Color.GreenYellow, True, True)
                            Else
                                RichLogs("Failed", Color.Red, True, True)
                            End If
                        ElseIf ProcessQC = "Read Critical Data" Then
                            Dim lokasi = CurDir() & "/data/extension/backup/Critical_Data"
                            Dim dir = New DirectoryInfo(lokasi)
                            If Not dir.Exists Then
                                dir.Create()
                            End If
                            handlercall.Read_Writecrt(diagInfo, lokasi, True)
                            If handlercall.RebootNormal(10000) Then
                                RichLogs("OK", Color.GreenYellow, True, True)
                            Else
                                RichLogs("Failed", Color.Red, True, True)
                            End If
                        ElseIf ProcessQC = "Write Critical Data" Then
                            Dim lokasi = ImeiDotnet.QcnFile
                            handlercall.Read_Writecrt(diagInfo, lokasi, False)
                            If handlercall.RebootNormal(10000) Then
                                RichLogs("OK", Color.GreenYellow, True, True)
                            Else
                                RichLogs("Failed", Color.Red, True, True)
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

    Private Sub Cmb_Type_SelectedIndexChanged(sender As Object, e As EventArgs) Handles Cmb_Type.SelectedIndexChanged
        If Cmb_Type.SelectedIndex = 0 Then
            qualcom.TypeMemory = "emmc"
        Else
            qualcom.TypeMemory = "ufs"
        End If
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        If all_woker.worker.IsBusy Then
            Return
        End If
        If ServerLoader.Checked Then
            XtraMessageBox.Show("Firhose server was found", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return
        End If
        Dim openFileDialog As New OpenFileDialog With {
                .Title = "eMMC Program",
                .InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.MyComputer),
                .FileName = "*.mbn;*.elf",
                .Filter = "Any file |*.*;*.* | mbn elf file |*.mbn;*.elf",
                .FilterIndex = 2,
                .RestoreDirectory = True
            }
        If openFileDialog.ShowDialog() = DialogResult.OK Then
            qualcom.CustomFirhose = openFileDialog.FileName
            TextCustom.Text = openFileDialog.FileName
        End If
    End Sub

    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        CkboxPartition.Checked = False
        If Cmb_xml.SelectedItem = "Single XML" Then
            Dim fd As New OpenFileDialog With {
                    .Title = "Choice XML File !",
                    .InitialDirectory = System.Environment.GetFolderPath(Environment.SpecialFolder.MyComputer),
                    .Filter = "XML file  |*.xml",
                    .FilterIndex = 2,
                    .RestoreDirectory = True
                }
            fd.ShowDialog()
            If fd.FileName = "" Then
                Return
            End If
            rawxml.rows.Clear()
            qualcom.patchxml.Clear()
            qualcom.FolderPach = IO.Path.GetDirectoryName(fd.FileName)
            qualcom.Folderraw = IO.Path.GetDirectoryName(fd.FileName)
            TextFirmware.Text = fd.FileName
            DatalistView.Rows.Clear()
            Dim xmlReader As XmlReader = XmlReader.Create(fd.FileName)
            Do While xmlReader.Read()
                If xmlReader.NodeType = XmlNodeType.Element AndAlso xmlReader.Name = "program" Then
                    Dim filebin = $"{Path.Combine(qualcom.Folderraw, xmlReader.GetAttribute("label"))}.bin"
                    Dim fileimg = $"{Path.Combine(qualcom.Folderraw, xmlReader.GetAttribute("label"))}.img"
                    Dim filename = $"{Path.Combine(qualcom.Folderraw, xmlReader.GetAttribute("filename"))}"
                    Dim start = String.Empty
                    If xmlReader.GetAttribute("start_sector").Contains("NUM_DISK_SECTORS") Then
                        start = xmlReader.GetAttribute("start_sector")
                    Else
                        start = Passhex(Hex(xmlReader.GetAttribute("start_sector")))
                    End If
                    Dim num = Passhex(Hex(xmlReader.GetAttribute("num_partition_sectors")))
                    If File.Exists($"{filebin}".Replace("bak", "")) Then
                        DatalistView.Rows.Add(New Object() {False, xmlReader.GetAttribute("label"), Path.GetFileName(filebin.Replace("bak", "")), start, num, GetFileSize(xmlReader.GetAttribute("num_partition_sectors")), xmlReader.GetAttribute("physical_partition_number"), filebin.Replace("bak", ""), xmlReader.GetAttribute("start_sector"), xmlReader.GetAttribute("num_partition_sectors")})
                        rawxml.rows.Add(New rawxml(xmlReader.GetAttribute("SECTOR_SIZE_IN_BYTES"), Path.GetFileName(filebin.Replace("bak", "")), xmlReader.GetAttribute("label"), "...", xmlReader.GetAttribute("num_partition_sectors"), xmlReader.GetAttribute("physical_partition_number"), xmlReader.GetAttribute("start_sector"), filebin.Replace("bak", "")))
                    ElseIf File.Exists($"{fileimg}".Replace("bak", "")) Then
                        DatalistView.Rows.Add(New Object() {False, xmlReader.GetAttribute("label"), Path.GetFileName(fileimg.Replace("bak", "")), start, num, GetFileSize(xmlReader.GetAttribute("num_partition_sectors")), xmlReader.GetAttribute("physical_partition_number"), fileimg.Replace("bak", ""), xmlReader.GetAttribute("start_sector"), xmlReader.GetAttribute("num_partition_sectors")})
                        rawxml.rows.Add(New rawxml(xmlReader.GetAttribute("SECTOR_SIZE_IN_BYTES"), Path.GetFileName(fileimg.Replace("bak", "")), xmlReader.GetAttribute("label"), "...", xmlReader.GetAttribute("num_partition_sectors"), xmlReader.GetAttribute("physical_partition_number"), xmlReader.GetAttribute("start_sector"), fileimg.Replace("bak", "")))
                    ElseIf File.Exists(filename) Then
                        DatalistView.Rows.Add(New Object() {False, xmlReader.GetAttribute("label"), xmlReader.GetAttribute("filename"), start, num, GetFileSize(xmlReader.GetAttribute("num_partition_sectors")), xmlReader.GetAttribute("physical_partition_number"), filename, xmlReader.GetAttribute("start_sector"), xmlReader.GetAttribute("num_partition_sectors")})
                        rawxml.rows.Add(New rawxml(xmlReader.GetAttribute("SECTOR_SIZE_IN_BYTES"), xmlReader.GetAttribute("filename"), xmlReader.GetAttribute("label"), "...", xmlReader.GetAttribute("num_partition_sectors"), xmlReader.GetAttribute("physical_partition_number"), xmlReader.GetAttribute("start_sector"), filename))
                    ElseIf String.IsNullOrEmpty(xmlReader.GetAttribute("filename")) Then
                        rawxml.rows.Add(New rawxml(xmlReader.GetAttribute("SECTOR_SIZE_IN_BYTES"), xmlReader.GetAttribute("filename"), xmlReader.GetAttribute("label"), "...", xmlReader.GetAttribute("num_partition_sectors"), xmlReader.GetAttribute("physical_partition_number"), xmlReader.GetAttribute("start_sector"), String.Empty))
                    End If
                End If
                If xmlReader.NodeType = XmlNodeType.Element AndAlso xmlReader.Name = "program" Then
                    qualcom.sector_size = Integer.Parse(xmlReader.GetAttribute("SECTOR_SIZE_IN_BYTES"))
                    If qualcom.sector_size = 512 Then
                        BeginInvoke(CType(Sub()
                                              Cmb_Type.SelectedIndex = 0
                                          End Sub, Action))
                    ElseIf qualcom.sector_size = 4096 Then
                        BeginInvoke(CType(Sub()
                                              Cmb_Type.SelectedIndex = 1
                                          End Sub, Action))
                    End If
                End If
            Loop
        ElseIf Cmb_xml.SelectedItem = "Multi XML" Then
            Dim folderDlg As New FolderBrowserDialog With {
                    .ShowNewFolderButton = True
                }
            If folderDlg.ShowDialog() = DialogResult.OK Then
                qualcom.Folderraw = folderDlg.SelectedPath
                Form_XML.Show()
                TextFirmware.Text = qualcom.Folderraw
                DatalistView.Rows.Clear()
            End If
        ElseIf Cmb_xml.SelectedItem = "OFP File" Then
            Select_OPF()
        End If
        CkboxPartition.Checked = True
    End Sub
    Public Sub Select_OPF()
        Dim openFileDialog As New OpenFileDialog() With
                            {
                            .Title = "Select Qualcomm OFP",
                            .InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.MyComputer),
                            .Filter = "OFP file  |*.ofp",
                            .FilterIndex = 2,
                            .RestoreDirectory = True
                            }
        If openFileDialog.ShowDialog() = DialogResult.OK Then
            rawxml.rows.Clear()
            qualcom.patchxml.Clear()
            qualcom.FolderPach = IO.Path.GetDirectoryName(openFileDialog.FileName)
            qualcom.Folderraw = IO.Path.GetDirectoryName(openFileDialog.FileName)
            TextFirmware.Text = openFileDialog.FileName
            OFPExtractor.fname = openFileDialog.FileName
            DatalistView.Rows.Clear()
            RichTextBox1.Clear()
            OFPExtractor.LoadTabelKeyOFP()
            OFPExtractor.OPFWorkerQC = New BackgroundWorker With {
                .WorkerSupportsCancellation = True
            }
            AddHandler OFPExtractor.OPFWorkerQC.DoWork, AddressOf OFPExtractor.BruteKeyQcom
            AddHandler OFPExtractor.OPFWorkerQC.RunWorkerCompleted, AddressOf loadOfpXML
            OFPExtractor.OPFWorkerQC.RunWorkerAsync()
            OFPExtractor.OPFWorkerQC.Dispose()
        End If
    End Sub
    Private Sub loadOfpXML(sender As Object, e As RunWorkerCompletedEventArgs)
        Dim inputxml = "toke"
        Dim text As String = ""
        Dim xmlReader As XmlReader = XmlReader.Create(qualcom.Folderraw & "\profile.xml")
        While xmlReader.Read()
            If xmlReader.NodeType = XmlNodeType.Element AndAlso Operators.CompareString(xmlReader.Name, "config", False) = 0 Then
                If xmlReader.GetAttribute("filename").Contains("patch") Or xmlReader.GetAttribute("filename").Contains("rawprogram") Then
                    inputxml += "," & xmlReader.GetAttribute("filename")
                End If
            End If
        End While
        Console.WriteLine(inputxml)
        LoadXmlFolder(inputxml.Replace("toke,", ""))
    End Sub
    Public Sub Loadsss(xml As String)
        LoadXmlFolder(xml)
    End Sub
    Private Sub LoadXmlFolder(xml As String)
        CkboxPartition.Checked = False
        Dim attribute As String = ""
        Dim text As String = ""
        Dim strArrays As String() = xml.Split(New Char() {","c})
        Dim length As Integer = strArrays.Length - 1
        For i As Integer = 0 To length Step 1
            Dim str As String = strArrays(i)
            If Operators.CompareString(str, "", False) = 0 Then
                Exit For
            End If
            Dim xmlReader As XmlReader = XmlReader.Create(qualcom.Folderraw & "/" & str)
            Do While xmlReader.Read()
                If xmlReader.NodeType = XmlNodeType.Element AndAlso xmlReader.Name = "program" Then
                    Dim filebin = $"{Path.Combine(qualcom.Folderraw, xmlReader.GetAttribute("label"))}.bin"
                    Dim fileimg = $"{Path.Combine(qualcom.Folderraw, xmlReader.GetAttribute("label"))}.img"
                    Dim filename = $"{Path.Combine(qualcom.Folderraw, xmlReader.GetAttribute("filename"))}"
                    Dim start = String.Empty
                    If xmlReader.GetAttribute("start_sector").Contains("NUM_DISK_SECTORS") Then
                        start = xmlReader.GetAttribute("start_sector")
                    Else
                        start = Passhex(Hex(xmlReader.GetAttribute("start_sector")))
                    End If
                    Dim num = Passhex(Hex(xmlReader.GetAttribute("num_partition_sectors")))
                    If File.Exists($"{filebin}".Replace("bak", "")) Then
                        DatalistView.Rows.Add(New Object() {False, xmlReader.GetAttribute("label"), Path.GetFileName(filebin.Replace("bak", "")), start, num, GetFileSize(xmlReader.GetAttribute("num_partition_sectors")), xmlReader.GetAttribute("physical_partition_number"), filebin.Replace("bak", ""), xmlReader.GetAttribute("start_sector"), xmlReader.GetAttribute("num_partition_sectors")})
                        rawxml.rows.Add(New rawxml(xmlReader.GetAttribute("SECTOR_SIZE_IN_BYTES"), Path.GetFileName(filebin.Replace("bak", "")), xmlReader.GetAttribute("label"), "...", xmlReader.GetAttribute("num_partition_sectors"), xmlReader.GetAttribute("physical_partition_number"), xmlReader.GetAttribute("start_sector"), filebin.Replace("bak", "")))
                    ElseIf File.Exists($"{fileimg}".Replace("bak", "")) Then
                        DatalistView.Rows.Add(New Object() {False, xmlReader.GetAttribute("label"), Path.GetFileName(fileimg.Replace("bak", "")), start, num, GetFileSize(xmlReader.GetAttribute("num_partition_sectors")), xmlReader.GetAttribute("physical_partition_number"), fileimg.Replace("bak", ""), xmlReader.GetAttribute("start_sector"), xmlReader.GetAttribute("num_partition_sectors")})
                        rawxml.rows.Add(New rawxml(xmlReader.GetAttribute("SECTOR_SIZE_IN_BYTES"), Path.GetFileName(fileimg.Replace("bak", "")), xmlReader.GetAttribute("label"), "...", xmlReader.GetAttribute("num_partition_sectors"), xmlReader.GetAttribute("physical_partition_number"), xmlReader.GetAttribute("start_sector"), fileimg.Replace("bak", "")))
                    ElseIf File.Exists(filename) Then
                        DatalistView.Rows.Add(New Object() {False, xmlReader.GetAttribute("label"), xmlReader.GetAttribute("filename"), start, num, GetFileSize(xmlReader.GetAttribute("num_partition_sectors")), xmlReader.GetAttribute("physical_partition_number"), filename, xmlReader.GetAttribute("start_sector"), xmlReader.GetAttribute("num_partition_sectors")})
                        rawxml.rows.Add(New rawxml(xmlReader.GetAttribute("SECTOR_SIZE_IN_BYTES"), xmlReader.GetAttribute("filename"), xmlReader.GetAttribute("label"), "...", xmlReader.GetAttribute("num_partition_sectors"), xmlReader.GetAttribute("physical_partition_number"), xmlReader.GetAttribute("start_sector"), filename))
                    ElseIf String.IsNullOrEmpty(xmlReader.GetAttribute("filename")) Then
                        rawxml.rows.Add(New rawxml(xmlReader.GetAttribute("SECTOR_SIZE_IN_BYTES"), xmlReader.GetAttribute("filename"), xmlReader.GetAttribute("label"), "...", xmlReader.GetAttribute("num_partition_sectors"), xmlReader.GetAttribute("physical_partition_number"), xmlReader.GetAttribute("start_sector"), String.Empty))
                    End If
                End If
                If xmlReader.NodeType = XmlNodeType.Element AndAlso xmlReader.Name = "program" Then
                    qualcom.sector_size = Integer.Parse(xmlReader.GetAttribute("SECTOR_SIZE_IN_BYTES"))
                    If qualcom.sector_size = 512 Then
                        BeginInvoke(CType(Sub()
                                              Cmb_Type.SelectedIndex = 0
                                          End Sub, Action))
                    ElseIf qualcom.sector_size = 4096 Then
                        BeginInvoke(CType(Sub()
                                              Cmb_Type.SelectedIndex = 1
                                          End Sub, Action))
                    End If
                End If
            Loop
        Next
        CkboxPartition.Checked = True
    End Sub
    Private Sub SimpleButton2_Click(sender As Object, e As EventArgs) Handles SimpleButton2.Click
        If all_woker.worker.IsBusy Then
            Return
        End If
        ProcessQC = "Read GPT"
        qualcom.mode = modecmd.auto
        qualcom.cmd = command.readgpt
        DatalistView.Rows.Clear()
        RichTextBox1.Clear()
        Qualcomm_Woker.RunWorkerAsync()
        Qualcomm_Woker.Dispose()
    End Sub

    Private Sub SimpleButton5_Click(sender As Object, e As EventArgs) Handles SimpleButton5.Click
        If all_woker.worker.IsBusy Then
            Return
        End If
        xmlrows.xmlrow.Clear()
        Dim partlist As String = String.Empty
        For Each item As DataGridViewRow In DatalistView.Rows
            If DirectCast(item.Cells(0).Value, Boolean) = True Then
                xmlrows.xmlrow.Add(New xmlrows($"{qualcom.sector_size}", $"{item.Cells(DatalistView.Columns(2).Index).Value}", $"{item.Cells(DatalistView.Columns(1).Index).Value}", $"{item.Cells(DatalistView.Columns(9).Index).Value}", $"{item.Cells(DatalistView.Columns(6).Index).Value}", $"{item.Cells(DatalistView.Columns(8).Index).Value}"))
            End If
        Next item
        If DatalistView.Rows.Count <= 0 Or xmlrows.xmlrow.Count <= 0 Then
            XtraMessageBox.Show("Not Item partition Found Selected", Main.namesoftware, MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return
        End If
        If qualcom.sector_size = 512 Then
            partlist = "rawprogram0.xml"
        Else
            For row As Integer = 0 To qualcom.maxlun
                partlist &= $"""rawprogram{row}.xml"" "
            Next row
        End If
        Dim saveFiledialog As New SaveFileDialog() With {.FileName = partlist}
        If saveFiledialog.ShowDialog() = DialogResult.OK Then
            qualcom.cmd = command.bacup
            qualcom.Folderraw = $"{Path.GetDirectoryName(saveFiledialog.FileName)}"
        Else
            Return
        End If
        ProcessQC = "Read Partition"
        qualcom.mode = modecmd.flash
        RichTextBox1.Clear()
        Qualcomm_Woker.RunWorkerAsync()
        Qualcomm_Woker.Dispose()
    End Sub

    Private Sub SimpleButton4_Click(sender As Object, e As EventArgs) Handles SimpleButton4.Click
        If all_woker.worker.IsBusy Then
            Return
        End If
        xmlrows.xmlrow.Clear()
        qualcom.cmd = command.erase
        For Each item As DataGridViewRow In DatalistView.Rows
            If DirectCast(item.Cells(0).Value, Boolean) = True Then
                xmlrows.xmlrow.Add(New xmlrows($"{qualcom.sector_size}", $"{item.Cells(DatalistView.Columns(2).Index).Value}", $"{item.Cells(DatalistView.Columns(1).Index).Value}", $"{item.Cells(DatalistView.Columns(9).Index).Value}", $"{item.Cells(DatalistView.Columns(6).Index).Value}", $"{item.Cells(DatalistView.Columns(8).Index).Value}"))
            End If
        Next item
        If DatalistView.Rows.Count <= 0 Or xmlrows.xmlrow.Count <= 0 Then
            XtraMessageBox.Show("Read GPT fist Or load rawprogram ", Main.namesoftware, MessageBoxButtons.OK, MessageBoxIcon.Asterisk)
            Return
        End If
        ProcessQC = "Erase Partition"
        qualcom.mode = modecmd.flash
        RichTextBox1.Clear()
        Qualcomm_Woker.RunWorkerAsync()
        Qualcomm_Woker.Dispose()
    End Sub

    Private Sub SimpleButton3_Click(sender As Object, e As EventArgs) Handles SimpleButton3.Click
        If all_woker.worker.IsBusy Then
            Return
        End If
        xmlrows.xmlrow.Clear()
        qualcom.cmd = command.writein
        For Each item As DataGridViewRow In DatalistView.Rows
            If DirectCast(item.Cells(0).Value, Boolean) = True Then
                xmlrows.xmlrow.Add(New xmlrows($"{qualcom.sector_size}", $"{item.Cells(DatalistView.Columns(7).Index).Value}", $"{item.Cells(DatalistView.Columns(1).Index).Value}", $"{item.Cells(DatalistView.Columns(9).Index).Value}", $"{item.Cells(DatalistView.Columns(6).Index).Value}", $"{item.Cells(DatalistView.Columns(8).Index).Value}"))
            End If
        Next item
        If DatalistView.Rows.Count <= 0 Or xmlrows.xmlrow.Count <= 0 Then
            XtraMessageBox.Show("Please select partition to write ", Main.namesoftware, MessageBoxButtons.OK, MessageBoxIcon.Asterisk)
            Return
        End If
        ProcessQC = "Write Partition"
        qualcom.mode = modecmd.flash
        RichTextBox1.Clear()
        Qualcomm_Woker.RunWorkerAsync()
        Qualcomm_Woker.Dispose()
    End Sub

    Private Sub SimpleButton1_Click(sender As Object, e As EventArgs) Handles SimpleButton1.Click
        If all_woker.worker.IsBusy Then
            Return
        End If
        xmlrows.xmlrow.Clear()
        qualcom.cmd = command.flash
        For Each item As DataGridViewRow In DatalistView.Rows
            If DirectCast(item.Cells(0).Value, Boolean) = True Then
                xmlrows.xmlrow.Add(New xmlrows($"{qualcom.sector_size}", $"{item.Cells(DatalistView.Columns(7).Index).Value}", $"{item.Cells(DatalistView.Columns(1).Index).Value}", $"{item.Cells(DatalistView.Columns(9).Index).Value}", $"{item.Cells(DatalistView.Columns(6).Index).Value}", $"{item.Cells(DatalistView.Columns(8).Index).Value}"))
            End If
        Next item
        If DatalistView.Rows.Count <= 0 Or xmlrows.xmlrow.Count <= 0 Then
            XtraMessageBox.Show("Please choice correct [.xml] firmware and select write partition  ", Main.namesoftware, MessageBoxButtons.OK, MessageBoxIcon.Asterisk)
            Return
        End If
        ProcessQC = "Flash Partition"
        qualcom.mode = modecmd.flash
        RichTextBox1.Clear()
        Qualcomm_Woker.RunWorkerAsync()
        Qualcomm_Woker.Dispose()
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

    Private Sub mtp_info_Click(sender As Object, e As EventArgs) Handles mtp_info.Click
        Dim str As String = Conversions.ToString(NewLateBinding.LateGet(sender, Nothing, "text", New Object(-1) {}, Nothing, Nothing, Nothing))
        If all_woker.worker.IsBusy Then
            Return
        End If
        ProcessQC = str
        RichTextBox1.Clear()
        MTP_Woker.RunWorkerAsync()
        MTP_Woker.Dispose()
    End Sub

    Private Sub mtp_format_Click(sender As Object, e As EventArgs) Handles mtp_format.Click
        Dim str As String = Conversions.ToString(NewLateBinding.LateGet(sender, Nothing, "text", New Object(-1) {}, Nothing, Nothing, Nothing))
        If all_woker.worker.IsBusy Then
            Return
        End If
        ProcessQC = str
        RichTextBox1.Clear()
        MTP_Woker.RunWorkerAsync()
        MTP_Woker.Dispose()
    End Sub

    Private Sub mtp_frp_Click(sender As Object, e As EventArgs) Handles mtp_frp.Click
        Dim str As String = Conversions.ToString(NewLateBinding.LateGet(sender, Nothing, "text", New Object(-1) {}, Nothing, Nothing, Nothing))
        If all_woker.worker.IsBusy Then
            Return
        End If
        ProcessQC = str
        RichTextBox1.Clear()
        MTP_Woker.RunWorkerAsync()
        MTP_Woker.Dispose()
    End Sub

    Private Sub mtp_frp23_Click(sender As Object, e As EventArgs) Handles mtp_frp23.Click
        Dim str As String = Conversions.ToString(NewLateBinding.LateGet(sender, Nothing, "text", New Object(-1) {}, Nothing, Nothing, Nothing))
        If all_woker.worker.IsBusy Then
            Return
        End If
        ProcessQC = str
        RichTextBox1.Clear()
        MTP_Woker.RunWorkerAsync()
        MTP_Woker.Dispose()
    End Sub

    Private Sub mtp_andro16_Click(sender As Object, e As EventArgs) Handles mtp_andro16.Click
        Dim str As String = Conversions.ToString(NewLateBinding.LateGet(sender, Nothing, "text", New Object(-1) {}, Nothing, Nothing, Nothing))
        If all_woker.worker.IsBusy Then
            Return
        End If
        ProcessQC = str
        RichTextBox1.Clear()
        MTP_Woker.RunWorkerAsync()
        MTP_Woker.Dispose()
    End Sub

    Private Sub mtp_enableadb_Click(sender As Object, e As EventArgs) Handles mtp_enableadb.Click
        Dim str As String = Conversions.ToString(NewLateBinding.LateGet(sender, Nothing, "text", New Object(-1) {}, Nothing, Nothing, Nothing))
        If all_woker.worker.IsBusy Then
            Return
        End If
        ProcessQC = str
        RichTextBox1.Clear()
        MTP_Woker.RunWorkerAsync()
        MTP_Woker.Dispose()
    End Sub

    Private Sub mtp_reboot_Click(sender As Object, e As EventArgs) Handles mtp_reboot.Click
        Dim str As String = Conversions.ToString(NewLateBinding.LateGet(sender, Nothing, "text", New Object(-1) {}, Nothing, Nothing, Nothing))
        If all_woker.worker.IsBusy Then
            Return
        End If
        ProcessQC = str
        RichTextBox1.Clear()
        MTP_Woker.RunWorkerAsync()
        MTP_Woker.Dispose()
    End Sub

    Private Sub mtp_youtube_Click(sender As Object, e As EventArgs) Handles mtp_youtube.Click
        Dim str As String = Conversions.ToString(NewLateBinding.LateGet(sender, Nothing, "text", New Object(-1) {}, Nothing, Nothing, Nothing))
        If all_woker.worker.IsBusy Then
            Return
        End If
        ProcessQC = str
        RichTextBox1.Clear()
        MTP_Woker.RunWorkerAsync()
        MTP_Woker.Dispose()
    End Sub

    Private Sub mtp_samsungstore_Click(sender As Object, e As EventArgs) Handles mtp_samsungstore.Click
        Dim str As String = Conversions.ToString(NewLateBinding.LateGet(sender, Nothing, "text", New Object(-1) {}, Nothing, Nothing, Nothing))
        If all_woker.worker.IsBusy Then
            Return
        End If
        ProcessQC = str
        RichTextBox1.Clear()
        MTP_Woker.RunWorkerAsync()
        MTP_Woker.Dispose()
    End Sub

    Private Sub mtp_googlemap_Click(sender As Object, e As EventArgs) Handles mtp_googlemap.Click
        Dim str As String = Conversions.ToString(NewLateBinding.LateGet(sender, Nothing, "text", New Object(-1) {}, Nothing, Nothing, Nothing))
        If all_woker.worker.IsBusy Then
            Return
        End If
        ProcessQC = str
        RichTextBox1.Clear()
        MTP_Woker.RunWorkerAsync()
        MTP_Woker.Dispose()
    End Sub

    Private Sub CkboxPartition_CheckedChanged(sender As Object, e As EventArgs) Handles CkboxPartition.CheckedChanged
        If Not all_woker.worker.IsBusy Then
            If DatalistView.Rows.Count > 0 Then
                For Each item As DataGridViewRow In DatalistView.Rows
                    For i As Integer = 0 To item.Cells.Count - 1
                        If CkboxPartition.Checked Then
                            If item.Cells(7).Value = "" Then
                                item.Cells(0).Value = False
                            Else
                                item.Cells(0).Value = True
                            End If
                        Else
                            item.Cells(0).Value = False
                        End If
                    Next i
                Next item
            Else
                CkboxPartition.Checked = False
            End If
        End If
    End Sub

    Private Sub QC_IMEI1_EditValueChanged(sender As Object, e As EventArgs) Handles QC_IMEI1.EditValueChanged

    End Sub

    Private Sub QC_IMEI2_EditValueChanged(sender As Object, e As EventArgs) Handles QC_IMEI2.EditValueChanged

    End Sub

    Private Sub VScrollBarDataview_Scroll(sender As Object, e As ScrollEventArgs) Handles VScrollBarDataview.Scroll
        DatalistView.FirstDisplayedScrollingRowIndex = e.NewValue
    End Sub

    Private Sub DatalistView_RowsAdded(sender As Object, e As DataGridViewRowsAddedEventArgs) Handles DatalistView.RowsAdded
        VScrollBarDataview.Visible = DatalistView.Rows.Count > 15
        If DatalistView.Rows.Count > 15 Then
            VScrollBarDataview.LargeChange = DatalistView.Rows.Count - 15
            VScrollBarDataview.Maximum = DatalistView.Rows.Count - 15 + VScrollBarDataview.LargeChange - 1
            DatalistView.EndEdit()
        End If
    End Sub
    Private Sub DatalistView_Mousewheel(sender As Object, e As MouseEventArgs) Handles DatalistView.MouseWheel
        If DatalistView.Rows.Count > 15 Then
            If e.Delta > 0 AndAlso DatalistView.FirstDisplayedScrollingRowIndex > 0 Then
                DatalistView.FirstDisplayedScrollingRowIndex -= 1
            ElseIf e.Delta < 0 Then
                DatalistView.FirstDisplayedScrollingRowIndex += 1
            End If
            VScrollBarDataview.Value = DatalistView.FirstDisplayedScrollingRowIndex
            DatalistView.EndEdit()
        End If
    End Sub

    Private Sub XtraTabControl1_SelectedPageChanged(sender As Object, e As DevExpress.XtraTab.TabPageChangedEventArgs) Handles XtraTabControl1.SelectedPageChanged
        If XtraTabControl1.SelectedTabPage Is XtraTabPage2 Then
            ProcessQC = "Read Info"
            Rd_info.Checked = True
        End If
    End Sub

    Private Sub Lab_info_Click(sender As Object, e As EventArgs) Handles Lab_info.Click
        If CK_ImeiImfo.Checked Then
            CK_ImeiImfo.Checked = False
        Else
            CK_ImeiImfo.Checked = True
        End If
    End Sub

    Private Sub tab_xtra_SelectedPageChanged(sender As Object, e As DevExpress.XtraTab.TabPageChangedEventArgs) Handles tab_xtra.SelectedPageChanged
        If tab_xtra.SelectedTabPage Is XtraTabPage2 Then
            ProcessQC = "Read Info"
            Rd_info.Checked = True
        End If
    End Sub

    Private Sub SimpleButton7_Click(sender As Object, e As EventArgs) Handles SimpleButton7.Click
        If token_imei.Text = "" Then
            XtraMessageBox.Show("Please Insert IMEI")
            Return
        End If
        If token_stam.Text = "" Then
            XtraMessageBox.Show("Please Insert Time Stamp")
            Return
        End If
        RichTextBox1.Clear()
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
                    RichLog.RichLogs(" ⦁ Operation : ", Color.White)
                    RichLog.RichLogs("Checking Verification Code", Color.DeepSkyBlue, True, True)
                    ProcessLog("Checking Verification Code...")
                    RichLogs("Checking Verification Code...", Color.White)
                    User_Services.read_token(token_imei.Text, token_stam.Text)
                Else
                    RichLogs($"Failed", Color.Red, True, True)
                    RichLogs($"Info : Internet Is Low!", Color.Red, True, True)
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

    Private Sub SimpleButton6_Click(sender As Object, e As EventArgs) Handles SimpleButton6.Click
        If token_imei.Text = "" Then
            XtraMessageBox.Show("Please Insert IMEI")
            Return
        End If
        If token_stam.Text = "" Then
            XtraMessageBox.Show("Please Insert Time Stamp")
            Return
        End If
        RichTextBox1.Clear()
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
                    RichLog.RichLogs(" ⦁ Operation : ", Color.White)
                    RichLog.RichLogs("Generate Verification Code", Color.DeepSkyBlue, True, True)
                    RichLogs($"Request auth token use {prices_list.oppotoken.Item1} Credit...", Color.White)
                    Dim result As DialogResult = XtraMessageBox.Show($"This Method Uses Credit: {prices_list.oppotoken.Item1 & vbNewLine}Are you sure you want to continue?", Main.namesoftware, MessageBoxButtons.YesNo, MessageBoxIcon.Information)
                    If result = DialogResult.Yes Then
                        If User_Reg.Login.Credit > 0 AndAlso User_Reg.Login.Credit - prices_list.oppotoken.Item1 >= 0 Then
                            RichLogs($"OK", Color.GreenYellow, True, True)
                            ProcessLog("request to the server...")
                            RichLogs("request to the server...", Color.White)
                            User_Services.send_token(token_imei.Text, token_stam.Text)
                        Else
                            RichLogs("Failed", Color.Red, True, True)
                            RichLogs($"Info : Credit Balance Not Enough!", Color.Red, True, True)
                        End If
                    Else
                        RichLogs($"Failed", Color.Red, True, True)
                        RichLogs($"Info : User Canceled!", Color.Red, True, True)
                    End If
                Else
                    RichLogs($"Failed", Color.Red, True, True)
                    RichLogs($"Info : Internet Is Low!", Color.Red, True, True)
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

    Private Sub BarButtonItem1_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles BarButtonItem1.ItemClick
        RichLog.RichTextBox1.Copy()
    End Sub

    Private Sub BarButtonItem5_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles BarButtonItem5.ItemClick
        RichLog.RichTextBox1.Cut()
    End Sub

    Private Sub BarButtonItem2_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles BarButtonItem2.ItemClick
        RichLog.RichTextBox1.Paste()
    End Sub

    Private Sub BarButtonItem6_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles BarButtonItem6.ItemClick
        RichLog.RichTextBox1.Clear()
    End Sub
    Private Sub RichTextBox1_MouseDown(sender As Object, e As MouseEventArgs) Handles RichTextBox1.MouseDown
        If e.Button = System.Windows.Forms.MouseButtons.Right Then
            PopupMenu1.ShowPopup(Control.MousePosition)
        End If
    End Sub
    Private Sub BarButtonItem3_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles BarButtonItem3.ItemClick
        RichLog.RichTextBox1.SelectAll()
    End Sub
    Private Sub BarButtonItem4_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles BarButtonItem4.ItemClick
        Process.Start("https://www.google.com/search?q=" & RichLog.RichTextBox1.SelectedText)
    End Sub
End Class
