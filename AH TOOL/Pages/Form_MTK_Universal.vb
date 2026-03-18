
Imports System.ComponentModel
Imports System.Drawing.Imaging
Imports System.IO
Imports System.Text
Imports System.Threading
Imports System.Xml
Imports adblib.Fastbootlib
Imports adblib.libadb
Imports AH_Tools.AH_Tools
Imports AH_Tools.AH_Tools.advanced
Imports AH_Tools.AH_Tools.Mediatek
Imports AH_Tools.AH_Tools.Mediatek.library
Imports AH_Tools.AH_Tools.Mediatek.library.DA.xml
Imports AH_Tools.AH_Tools.Mediatek.Meta
Imports AH_Tools.AH_Tools.Samsung
Imports AH_Tools.AH_Tools.usb
Imports AH_Tools.ColokToolUI
Imports DevExpress.Office
Imports DevExpress.XtraBars.Docking2010.Views.Widget
Imports DevExpress.XtraEditors
Imports Microsoft.VisualBasic.CompilerServices

Public Class Form_MTK_Universal
    Private fastboot As New fastboot()
    Private adbc As New AdbClient()
    Public handlemtk As New Thread_Handelmtk()
    Public ProcessMTK As String = "Read Info"
    Public IMEI_Method = String.Empty
    Public pl_mode As Integer = 1
    Private Sub Form_MTK_Universal_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        mediaset.download = DlmMode.DownloadOnly
    End Sub
    Public Sub Loadinglock()
        RichLog.RichTextBox1 = RichTextBox1
        ProgresBar_UI.ProcessBars1 = ProgressBarControl1
        Rd_info.Checked = True
        RichTextBox1.Clear()
        Dim buttonInfos = Model_List.SelectKey(User_List.Brand)
        If User_List.Brand = "SAMSUNG" Then
            XtraTabPage11.PageVisible = False
            XtraTabPage10.PageVisible = True
            XtraTabPage8.PageVisible = True
            CK_VivoRPMB.Visible = False
            CK_VivoRPMB.Checked = False
            IMEI_Method = "Generic 4G"
            Pnl_odin.Controls.Clear()
            Pnl_odin.Controls.Add(Main.Menu_odin)
            Main.Menu_odin.BringToFront()
            Main.Menu_odin.Dock = DockStyle.Fill
            Main.Menu_odin.Loadinglock()
            rd_metareadcreat.Visible = False
            rd_metawritecrit.Visible = False
            rd_rebootets.Visible = False
            Ck_ATMode.Visible = False
            CK_FlashMode.Checked = True
            Rd_writecrt.Visible = False
            Rd_readcreat.Visible = False
            XtraTabPage12.PageVisible = False
            Pnl_MI.Controls.Clear()
        ElseIf User_List.Brand = "XIAOMI" Then
            XtraTabPage11.PageVisible = True
            XtraTabPage10.PageVisible = False
            XtraTabPage8.PageVisible = False
            CK_VivoRPMB.Visible = False
            rd_metareadcreat.Visible = True
            rd_metawritecrit.Visible = True
            rd_rebootets.Visible = True
            IMEI_Method = "XIAOMI"
            CK_VivoRPMB.Checked = False
            Ck_ATMode.Visible = False
            CK_FlashMode.Checked = True
            Rd_readcreat.Visible = True
            Rd_writecrt.Visible = True
            XtraTabPage12.PageVisible = True
            Pnl_MI.Controls.Clear()
            Pnl_MI.Controls.Add(Main.Menu_MiFlash)
            Main.Menu_MiFlash.BringToFront()
            Main.Menu_MiFlash.Dock = DockStyle.Fill
            Main.Menu_MiFlash.Loadinglock()
        ElseIf User_List.Brand = "OPPO" OrElse User_List.Brand = "REALME" OrElse User_List.Brand = "ONE PLUS" Then
            XtraTabPage11.PageVisible = True
            XtraTabPage10.PageVisible = False
            XtraTabPage8.PageVisible = False
            CK_VivoRPMB.Visible = False
            Ck_ATMode.Visible = True
            Dim filez = User_List.fixfile
            Dim datas = String.Empty
            For Each info As User_List.Fixdl In filez
                If info.Devices.Contains(User_List.Devices + " " + User_List.Model) Then
                    datas = info.oppocustom.ToString() & vbLf + info.ocdt.ToString()
                End If
            Next
            If Not datas = String.Empty Then
                buttonInfos += vbLf + "Fix DL Image Error"
            End If
            IMEI_Method = "Oppo/Realme"
            rd_metareadcreat.Visible = False
            rd_metawritecrit.Visible = False
            rd_rebootets.Visible = False
            CK_VivoRPMB.Checked = False
            CK_FlashMode.Checked = True
            Rd_writecrt.Visible = False
            Rd_readcreat.Visible = False
            XtraTabPage12.PageVisible = False
            Pnl_MI.Controls.Clear()
        ElseIf User_List.Brand = "VIVO" Then
            XtraTabPage11.PageVisible = True
            XtraTabPage10.PageVisible = False
            XtraTabPage8.PageVisible = False
            IMEI_Method = "Vivo"
            rd_metareadcreat.Visible = False
            rd_metawritecrit.Visible = False
            rd_rebootets.Visible = False
            CK_VivoRPMB.Checked = True
            CK_VivoRPMB.Visible = True
            Ck_ATMode.Visible = False
            CK_FlashMode.Checked = False
            Rd_writecrt.Visible = False
            Rd_readcreat.Visible = False
            XtraTabPage12.PageVisible = False
            Pnl_MI.Controls.Clear()
        ElseIf User_List.Brand = "HUAWEI" Then
            XtraTabPage11.PageVisible = True
            XtraTabPage10.PageVisible = False
            XtraTabPage8.PageVisible = False
            CK_VivoRPMB.Visible = False
            IMEI_Method = "Generic 4G"
            rd_metareadcreat.Visible = False
            rd_metawritecrit.Visible = False
            rd_rebootets.Visible = False
            CK_VivoRPMB.Checked = False
            Ck_ATMode.Visible = False
            CK_FlashMode.Checked = True
            Rd_writecrt.Visible = False
            Rd_readcreat.Visible = False
            XtraTabPage12.PageVisible = False
            Pnl_MI.Controls.Clear()
        ElseIf User_List.Brand = "ASUS" Then
            XtraTabPage11.PageVisible = True
            XtraTabPage10.PageVisible = False
            XtraTabPage8.PageVisible = False
            CK_VivoRPMB.Visible = False
            IMEI_Method = "Generic 4G"
            rd_metareadcreat.Visible = False
            rd_metawritecrit.Visible = False
            rd_rebootets.Visible = False
            CK_VivoRPMB.Checked = False
            Ck_ATMode.Visible = False
            CK_FlashMode.Checked = True
            Rd_writecrt.Visible = False
            Rd_readcreat.Visible = False
            XtraTabPage12.PageVisible = False
            Pnl_MI.Controls.Clear()
        Else
            XtraTabPage11.PageVisible = True
            XtraTabPage10.PageVisible = False
            XtraTabPage8.PageVisible = False
            CK_VivoRPMB.Visible = False
            IMEI_Method = "Generic 4G"
            rd_metareadcreat.Visible = False
            rd_metawritecrit.Visible = False
            rd_rebootets.Visible = False
            CK_VivoRPMB.Checked = False
            Ck_ATMode.Visible = False
            CK_FlashMode.Checked = True
            Rd_writecrt.Visible = False
            Rd_readcreat.Visible = False
            XtraTabPage12.PageVisible = False
            Pnl_MI.Controls.Clear()
        End If
        Model_List.Buttonlist_Mediatek(User_List.Brand, Main.Menu_Mtk.MTK_Control, User_List.buttonInfo, buttonInfos)
        Model_List.Buttonlist_Adb(User_List.Brand, Main.Menu_Mtk.ADB_Control)
        Model_List.Buttonlist_fb(User_List.Brand, Main.Menu_Mtk.FB_Control)
        Model_List.Buttonlist_Meta(Main.Menu_Mtk.Meta_Control)
        XtraTabControl1.SelectedTabPage = XtraTabPage1
        tab_xtra.SelectedTabPage = XtraTabPage3
        CkboxPartition.Checked = False
        Da_Server.Checked = True
        DatalistMtkn.Rows.Clear()
        TextMtkFirmware.Text = ""
        Cmb_EMI.Properties.Items.Clear()
        Cmb_EMI.Properties.Items.Add("Use Emi Preloader Costume From Folder")
        Cmb_EMI.Properties.Items.Add("Use Emi Preloader From Boot Dump")
        If User_List.EMI_server = "yes" Then
            Cmb_EMI.Properties.Items.Add("Use Emi Preloader From Server")
            Cmb_EMI.SelectedItem = "Use Emi Preloader From Server"
        Else
            Cmb_EMI.SelectedItem = "Use Emi Preloader From Boot Dump"
        End If
        Dim data = String.Empty
        Cmb_Da.Properties.Items.Clear()
        mediaset.useserver = True
        For Each info As User_List.DA_Type In User_List.da_list
            If info.Devices.Contains(User_List.Brand) Then
                data = info.M1.ToString() & vbLf + info.M2.ToString() & vbLf + info.M3.ToString() & vbLf + info.M4.ToString() & vbLf + info.M5.ToString() & vbLf + info.M6.ToString() & vbLf + info.M7.ToString() & vbLf + info.M8
            End If
        Next
        Using stringReader As StringReader = New StringReader(data)
            While stringReader.Peek() <> -1
                Dim text As String = stringReader.ReadLine()
                If Not Equals(text, String.Empty) Then
                    Cmb_Da.Properties.Items.Add(text)
                End If
            End While
        End Using
        If User_List.Patch = "auth-v8" Then
            Cmb_Da.Properties.Items.Clear()
            Cmb_Da.Properties.Items.Add("DA_SAMSUNG_CUSTOM")
            Cmb_Da.SelectedItem = "DA_SAMSUNG_CUSTOM"
        ElseIf User_List.Patch = "auth-v7" Then
            Cmb_Da.Properties.Items.Clear()
            Cmb_Da.Properties.Items.Add("DA_V6_PRELOADER_SLA_BYPASS")
            Cmb_Da.Properties.Items.Add("DA_V6_BROM_G99_BYPASS")
            Cmb_Da.Properties.Items.Add("DA_V6_PL_G99_BYPASS")
            Cmb_Da.SelectedItem = "DA_V6_BROM_G99_BYPASS"
        ElseIf User_List.Patch = "auth-v6" Then
            Cmb_Da.Properties.Items.Clear()
            Cmb_Da.Properties.Items.Add("DA_V6_PRELOADER_SLA_BYPASS")
            Cmb_Da.SelectedItem = "DA_V6_PRELOADER_SLA_BYPASS"
        ElseIf User_List.Patch = "auth-v3" Then
            Cmb_Da.Properties.Items.Clear()
            Cmb_Da.Properties.Items.Add("DA_V6_ALL")
            Cmb_Da.Properties.Items.Add("DA_V6_CUSTOM")
            Cmb_Da.SelectedItem = "DA_V6_ALL"
        ElseIf User_List.Patch = "OPPO6768" Then
            Cmb_Da.Properties.Items.Add("DA_OPPO_MT6768_2025")
            Cmb_Da.SelectedIndex = 0
        Else
            Cmb_Da.SelectedIndex = 0
        End If
    End Sub
    Public Sub Mtk_Unlock(sender As Object, e As EventArgs)
        Dim str As String = Conversions.ToString(NewLateBinding.LateGet(sender, Nothing, "text", New Object(-1) {}, Nothing, Nothing, Nothing))
        If all_woker.worker.IsBusy Then
            Return
        End If
        ProcessMTK = str
        RichTextBox1.Clear()
        mediaset.mode = mode.unlock
        mediaset.cmd = flashmode.none
        Mediatek_woker.RunWorkerAsync()
        Mediatek_woker.Dispose()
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
    Public Sub fasboot_Unlock(sender As Object, e As EventArgs)
        Dim str As String = Conversions.ToString(NewLateBinding.LateGet(sender, Nothing, "text", New Object(-1) {}, Nothing, Nothing, Nothing))
        If all_woker.worker.IsBusy Then
            Return
        End If
        ProcessMTK = str
        RichTextBox1.Clear()
        mediaset.mode = mode.unlock
        mediaset.cmd = flashmode.none
        Fastboot_Woker.RunWorkerAsync()
        Fastboot_Woker.Dispose()
    End Sub
    Public Sub Meta_Unlock(sender As Object, e As EventArgs)
        Dim str As String = Conversions.ToString(NewLateBinding.LateGet(sender, Nothing, "text", New Object(-1) {}, Nothing, Nothing, Nothing))
        If all_woker.worker.IsBusy Then
            Return
        End If
        ProcessMTK = str
        RichTextBox1.Clear()
        Meta_Woker.RunWorkerAsync()
        Meta_Woker.Dispose()
    End Sub
    Private Sub Btn_job_univ_Click(sender As Object, e As EventArgs) Handles Btn_job_univ.Click
        If all_woker.worker.IsBusy Then
            Return
        End If
        If Ck_ATMode.Checked Then
            If Not Rd_imei.Checked Then
                Ck_ATMode.Checked = False
            End If
        End If
        If ProcessMTK = "Write IMEI" Then
            If CK_ImeiImfo.Checked = False Then
                XtraMessageBox.Show("Please check the IMEI and tick the announcement first.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information)
                Return
            End If
            If CK_Imei1Flash.Checked Then
                Imeimtk.IMEI1 = Txt_Imei1Flash.Text
            End If
            If CK_Imei2Flash.Checked Then
                Imeimtk.IMEI2 = Txt_Imei2Flash.Text
            End If
            If CK_Imei1Flash.Checked AndAlso Imeimtk.IMEI1.Length < 15 Or Imeimtk.IMEI1 Is "000000000000000" Then
                XtraMessageBox.Show("Incorrect entry: IMEI must be (15 characters).")
                Return
            End If
            If CK_Imei2Flash.Checked AndAlso Imeimtk.IMEI2.Length < 15 Or Imeimtk.IMEI2 Is "000000000000000" Then
                XtraMessageBox.Show("Incorrect entry: IMEI must be (15 characters).")
                Return
            End If
        End If
        If ProcessMTK = "Replace EFS" Then
            Dim saveFiledialog As New SaveFileDialog() With {.Title = "EFS File !"}
            If saveFiledialog.ShowDialog() = DialogResult.OK Then
                mediaset.Scatterxml = $"{Path.GetDirectoryName(saveFiledialog.FileName)}"
            Else
                Return
            End If
        End If
        If ProcessMTK = "Write RPMB" Then
            Dim openFileDialog As New OpenFileDialog With {
                   .Title = "RPMB File !"
               }
            If openFileDialog.ShowDialog().Equals(DialogResult.OK) Then
                Imeimtk.RPMB_Save = openFileDialog.FileName
            Else
                Return
            End If
        End If
        If ProcessMTK = "Write Critical Data" Then
            Dim openFileDialog As New OpenFileDialog With {
                   .Title = "CRITICAL_DATA File !"
               }
            If openFileDialog.ShowDialog().Equals(DialogResult.OK) Then
                mediaset.CRITICAL_DATA = openFileDialog.FileName
            Else
                Return
            End If
        End If
        If Ck_ATMode.Checked Then
            RichTextBox1.Clear()
            mediaset.mode = mode.unlock
            mediaset.cmd = flashmode.none
            ATWoker.RunWorkerAsync()
            ATWoker.Dispose()
        Else
            RichTextBox1.Clear()
            mediaset.mode = mode.unlock
            mediaset.cmd = flashmode.none
            Mediatek_woker.RunWorkerAsync()
            Mediatek_woker.Dispose()
        End If
    End Sub

    Private Sub Rd_info_CheckedChanged(sender As Object, e As EventArgs) Handles Rd_info.CheckedChanged
        If Rd_info.Checked Then
            ProcessMTK = DirectCast(sender, CheckEdit).Text
            Rd_info.Checked = True
            Rd_efsbak.Checked = False
            Rd_efsformat.Checked = False
            Rd_efswrite.Checked = False
            Rd_imei.Checked = False
            Rd_rpmbformat.Checked = False
            Rd_rpmbread.Checked = False
            Rd_rpmbwrite.Checked = False
            Rd_redstate.Checked = False
            Rd_verity.Checked = False
            Rd_unlock.Checked = False
            Rd_lock.Checked = False
            Rd_rpmbkey.Checked = False
            Rd_readcreat.Checked = False
            Rd_writecrt.Checked = False
        Else
            Rd_info.Checked = False
        End If
    End Sub

    Private Sub Rd_imei_CheckedChanged(sender As Object, e As EventArgs) Handles Rd_imei.CheckedChanged
        If Rd_imei.Checked Then
            ProcessMTK = DirectCast(sender, CheckEdit).Text
            Rd_info.Checked = False
            Rd_efsbak.Checked = False
            Rd_efsformat.Checked = False
            Rd_efswrite.Checked = False
            Rd_imei.Checked = True
            Rd_rpmbformat.Checked = False
            Rd_rpmbread.Checked = False
            Rd_rpmbwrite.Checked = False
            Rd_redstate.Checked = False
            Rd_verity.Checked = False
            Rd_unlock.Checked = False
            Rd_lock.Checked = False
            Rd_rpmbkey.Checked = False
            Rd_readcreat.Checked = False
            Rd_writecrt.Checked = False
        Else
            Rd_imei.Checked = False
        End If
    End Sub

    Private Sub Rd_efsbak_CheckedChanged(sender As Object, e As EventArgs) Handles Rd_efsbak.CheckedChanged
        If Rd_efsbak.Checked Then
            ProcessMTK = DirectCast(sender, CheckEdit).Text
            Rd_info.Checked = False
            Rd_efsbak.Checked = True
            Rd_efsformat.Checked = False
            Rd_efswrite.Checked = False
            Rd_imei.Checked = False
            Rd_rpmbformat.Checked = False
            Rd_rpmbread.Checked = False
            Rd_rpmbwrite.Checked = False
            Rd_redstate.Checked = False
            Rd_verity.Checked = False
            Rd_unlock.Checked = False
            Rd_lock.Checked = False
            Rd_rpmbkey.Checked = False
            Rd_readcreat.Checked = False
            Rd_writecrt.Checked = False
        Else
            Rd_efsbak.Checked = False
        End If
    End Sub

    Private Sub Rd_efsformat_CheckedChanged(sender As Object, e As EventArgs) Handles Rd_efsformat.CheckedChanged
        If Rd_efsformat.Checked Then
            ProcessMTK = DirectCast(sender, CheckEdit).Text
            Rd_info.Checked = False
            Rd_efsbak.Checked = False
            Rd_efsformat.Checked = True
            Rd_efswrite.Checked = False
            Rd_imei.Checked = False
            Rd_rpmbformat.Checked = False
            Rd_rpmbread.Checked = False
            Rd_rpmbwrite.Checked = False
            Rd_redstate.Checked = False
            Rd_verity.Checked = False
            Rd_unlock.Checked = False
            Rd_lock.Checked = False
            Rd_rpmbkey.Checked = False
            Rd_readcreat.Checked = False
            Rd_writecrt.Checked = False
        Else
            Rd_efsformat.Checked = False
        End If
    End Sub

    Private Sub Rd_efswrite_CheckedChanged(sender As Object, e As EventArgs) Handles Rd_efswrite.CheckedChanged
        If Rd_efswrite.Checked Then
            ProcessMTK = DirectCast(sender, CheckEdit).Text
            Rd_info.Checked = False
            Rd_efsbak.Checked = False
            Rd_efsformat.Checked = False
            Rd_efswrite.Checked = True
            Rd_imei.Checked = False
            Rd_rpmbformat.Checked = False
            Rd_rpmbread.Checked = False
            Rd_rpmbwrite.Checked = False
            Rd_redstate.Checked = False
            Rd_verity.Checked = False
            Rd_unlock.Checked = False
            Rd_lock.Checked = False
            Rd_rpmbkey.Checked = False
            Rd_readcreat.Checked = False
            Rd_writecrt.Checked = False
        Else
            Rd_efswrite.Checked = False
        End If
    End Sub

    Private Sub Rd_rpmbread_CheckedChanged(sender As Object, e As EventArgs) Handles Rd_rpmbread.CheckedChanged
        If Rd_rpmbread.Checked Then
            ProcessMTK = DirectCast(sender, CheckEdit).Text
            Rd_info.Checked = False
            Rd_efsbak.Checked = False
            Rd_efsformat.Checked = False
            Rd_efswrite.Checked = False
            Rd_imei.Checked = False
            Rd_rpmbformat.Checked = False
            Rd_rpmbread.Checked = True
            Rd_rpmbwrite.Checked = False
            Rd_redstate.Checked = False
            Rd_verity.Checked = False
            Rd_unlock.Checked = False
            Rd_lock.Checked = False
            Rd_rpmbkey.Checked = False
            Rd_readcreat.Checked = False
            Rd_writecrt.Checked = False
        Else
            Rd_rpmbread.Checked = False
        End If
    End Sub

    Private Sub Rd_rpmbformat_CheckedChanged(sender As Object, e As EventArgs) Handles Rd_rpmbformat.CheckedChanged
        If Rd_rpmbformat.Checked Then
            ProcessMTK = DirectCast(sender, CheckEdit).Text
            Rd_info.Checked = False
            Rd_efsbak.Checked = False
            Rd_efsformat.Checked = False
            Rd_efswrite.Checked = False
            Rd_imei.Checked = False
            Rd_rpmbformat.Checked = True
            Rd_rpmbread.Checked = False
            Rd_rpmbwrite.Checked = False
            Rd_redstate.Checked = False
            Rd_verity.Checked = False
            Rd_unlock.Checked = False
            Rd_lock.Checked = False
            Rd_rpmbkey.Checked = False
            Rd_readcreat.Checked = False
            Rd_writecrt.Checked = False
        Else
            Rd_rpmbformat.Checked = False
        End If
    End Sub

    Private Sub Rd_rpmbwrite_CheckedChanged(sender As Object, e As EventArgs) Handles Rd_rpmbwrite.CheckedChanged
        If Rd_rpmbwrite.Checked Then
            ProcessMTK = DirectCast(sender, CheckEdit).Text
            Rd_info.Checked = False
            Rd_efsbak.Checked = False
            Rd_efsformat.Checked = False
            Rd_efswrite.Checked = False
            Rd_imei.Checked = False
            Rd_rpmbformat.Checked = False
            Rd_rpmbread.Checked = False
            Rd_rpmbwrite.Checked = True
            Rd_redstate.Checked = False
            Rd_verity.Checked = False
            Rd_unlock.Checked = False
            Rd_lock.Checked = False
            Rd_rpmbkey.Checked = False
            Rd_readcreat.Checked = False
            Rd_writecrt.Checked = False
        Else
            Rd_rpmbwrite.Checked = False
        End If
    End Sub

    Private Sub Rd_redstate_CheckedChanged(sender As Object, e As EventArgs) Handles Rd_redstate.CheckedChanged
        If Rd_redstate.Checked Then
            ProcessMTK = DirectCast(sender, CheckEdit).Text
            Rd_info.Checked = False
            Rd_efsbak.Checked = False
            Rd_efsformat.Checked = False
            Rd_efswrite.Checked = False
            Rd_imei.Checked = False
            Rd_rpmbformat.Checked = False
            Rd_rpmbread.Checked = False
            Rd_rpmbwrite.Checked = False
            Rd_redstate.Checked = True
            Rd_verity.Checked = False
            Rd_unlock.Checked = False
            Rd_lock.Checked = False
            Rd_rpmbkey.Checked = False
            Rd_readcreat.Checked = False
            Rd_writecrt.Checked = False
        Else
            Rd_redstate.Checked = False
        End If
    End Sub

    Private Sub Rd_verity_CheckedChanged(sender As Object, e As EventArgs) Handles Rd_verity.CheckedChanged
        If Rd_verity.Checked Then
            ProcessMTK = DirectCast(sender, CheckEdit).Text
            Rd_info.Checked = False
            Rd_efsbak.Checked = False
            Rd_efsformat.Checked = False
            Rd_efswrite.Checked = False
            Rd_imei.Checked = False
            Rd_rpmbformat.Checked = False
            Rd_rpmbread.Checked = False
            Rd_rpmbwrite.Checked = False
            Rd_redstate.Checked = False
            Rd_verity.Checked = True
            Rd_unlock.Checked = False
            Rd_lock.Checked = False
            Rd_rpmbkey.Checked = False
            Rd_readcreat.Checked = False
            Rd_writecrt.Checked = False
        Else
            Rd_verity.Checked = False
        End If
    End Sub

    Private Sub Rd_unlock_CheckedChanged(sender As Object, e As EventArgs) Handles Rd_unlock.CheckedChanged
        If Rd_unlock.Checked Then
            ProcessMTK = DirectCast(sender, CheckEdit).Text
            Rd_info.Checked = False
            Rd_efsbak.Checked = False
            Rd_efsformat.Checked = False
            Rd_efswrite.Checked = False
            Rd_imei.Checked = False
            Rd_rpmbformat.Checked = False
            Rd_rpmbread.Checked = False
            Rd_rpmbwrite.Checked = False
            Rd_redstate.Checked = False
            Rd_verity.Checked = False
            Rd_unlock.Checked = True
            Rd_lock.Checked = False
            Rd_rpmbkey.Checked = False
            Rd_readcreat.Checked = False
            Rd_writecrt.Checked = False
        Else
            Rd_unlock.Checked = False
        End If
    End Sub

    Private Sub Rd_lock_CheckedChanged(sender As Object, e As EventArgs) Handles Rd_lock.CheckedChanged
        If Rd_lock.Checked Then
            ProcessMTK = DirectCast(sender, CheckEdit).Text
            Rd_info.Checked = False
            Rd_efsbak.Checked = False
            Rd_efsformat.Checked = False
            Rd_efswrite.Checked = False
            Rd_imei.Checked = False
            Rd_rpmbformat.Checked = False
            Rd_rpmbread.Checked = False
            Rd_rpmbwrite.Checked = False
            Rd_redstate.Checked = False
            Rd_verity.Checked = False
            Rd_unlock.Checked = False
            Rd_lock.Checked = True
            Rd_rpmbkey.Checked = False
            Rd_readcreat.Checked = False
            Rd_writecrt.Checked = False
        Else
            Rd_lock.Checked = False
        End If
    End Sub

    Private Sub Mediatek_woker_DoWork(sender As Object, e As DoWorkEventArgs) Handles Mediatek_woker.DoWork
        Main.Watch.Reset()
        Main.Watch.Start()
        all_woker.thread(Mediatek_woker, e)
        mediaset.useserver = Da_Server.Checked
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
                    RichLog.RichLogs(ProcessMTK, Color.DeepSkyBlue, True, True)
                    ProcessLog("Waiting for device...")
                    RichLogs("Waiting for device...", Color.White)

                    If usbstate.finderusb(New List(Of String)() From {"mediatek"}, "mediatek") Then
                        RichLogs($"{usbstate.portcom}", Color.GreenYellow, True, True)
                        RichLogs(" ⦁ USB Devices : ", Color.White)
                        RichLogs($" {usbstate.usbFriendly}", Color.DeepSkyBlue, True, True)
                        RichLogs(" ⦁ USB Id : ", Color.White)
                        RichLogs($" {usbstate.hardwareId}", Color.DeepSkyBlue, True, True)
                        If handlemtk.process_init(port:=usbstate.portcom, bypass:=bypass.Checked, forcebroom:=forcebroom.Checked, usbspeed:=usbspeed.Checked, pl_mode, Cmb_Da.Text) Then
                            If mediaset.mode = mode.flash Then
                                settflash(mediaset.cmd)
                                If mediaset.cmd = flashmode.readgpt Then
                                    reconectDev = True
                                End If
                            ElseIf mediaset.mode = mode.unlock Then
                                sett_unlock(ProcessMTK)
                            End If
                        Else
                            winUsb.IsClose()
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
    Public Shared reconectDev As Boolean = False
    Private Sub settflash(ByVal mode As flashmode)
        handlemtk.partentries = handlemtk.get_gpt_partition(New GptSettings())
        '   If handlemtk.read_scatter(listpartition.listspart, mediaset.Scatterxml) Then
        '   End If
        If mode = flashmode.readgpt Then
            ' RichLogs($"DEBUGS LOGS", Color.Red, True, True)
            If handlemtk.partentries.Item1 Is Nothing Then
                RichLogs($"Failed", Color.Red, True, True)
                RichLogs($"Info : Partition Not Found", Color.Red, True, True)
            End If
            handlemtk.read_sytem_info()
            If handlemtk.printpartition(DatalistMtkn) Then
            End If
        ElseIf mode = flashmode.readfirmware Then
            If handlemtk.read_scatter(listpartition.listspart, mediaset.Scatterxml) Then
            End If
        ElseIf mode = flashmode.flashfirware Then
            '  RichLogs("part " & partitionaddr.partaddr(0).partname, Color.Red, True, True)
            '  RichLogs("part " & partitionaddr.partaddr(0).startlba, Color.Red, True, True)
            '  RichLogs("part " & partitionaddr.partaddr(0).lateslba, Color.Red, True, True)
            If handlemtk.writeFlashmode(partitionaddr.partaddr, Mtkreboot.Checked, mediaset.download) Then
            End If
        ElseIf mode = flashmode.write Then
            If handlemtk.Writeisselect(partitionaddr.partaddr) Then
            End If
        ElseIf mode = flashmode.erase Then
            If handlemtk.eraseselect(partitionaddr.partaddr) Then
            End If
        ElseIf mode = flashmode.reboot Then
            handlemtk.rebootNormal(True)
        End If
    End Sub

    Private m_index As Integer = 0
    Private Sub sett_unlock(ByVal cmd As String)
        mediaset.partlist = New List(Of String)()
        handlemtk.partentries = handlemtk.get_gpt_partition(New GptSettings())
        If handlemtk.partentries.Item1 Is Nothing Then
            RichLogs($"Failed", Color.Red, True, True)
            RichLogs($"Info : Partition Not Found", Color.Red, True, True)
        End If
        handlemtk.read_sytem_info()
        If cmd = "Read Info" Then
        ElseIf cmd = "Format Data" Then
            mediaset.partlist.AddRange(New String() {"userdata", "frp"})
            If handlemtk.eraseonly(mediaset.partlist, Mtkreboot.Checked) Then
            End If
        ElseIf cmd = "Reset FRP" Then
            mediaset.partlist.AddRange(New String() {"frp"})
            If handlemtk.eraseonly(mediaset.partlist, Mtkreboot.Checked) Then
            End If
        ElseIf cmd = "Reset Micloud" Then
            mediaset.partlist.AddRange(New String() {"frp", "persist", "userdata"})
            If handlemtk.eraseonly(mediaset.partlist, Mtkreboot.Checked) Then
            End If
        ElseIf cmd = "Disable Micloud" Then
            mediaset.partlist.AddRange(New String() {"frp", "persist", "userdata"})
            If handlemtk.eraseonly(mediaset.partlist, Mtkreboot.Checked) Then
            End If
        ElseIf cmd = "Safe Format" Then
            handlemtk.SafeFormat(1)
        ElseIf cmd = "Safe Format 1" Then
            handlemtk.SafeFormat(1)
        ElseIf cmd = "Safe Format 2" Then
            handlemtk.SafeFormat(2)
        ElseIf cmd = "Remove Demo" Then
            If User_List.Brand = "OPPO" Then
                mediaset.partlist.AddRange(New String() {"userdata"})
                If handlemtk.eraseonly(mediaset.partlist, Mtkreboot.Checked) Then
                End If
            Else
                mediaset.partlist.AddRange(New String() {"backup"})
                If handlemtk.eraseonly(mediaset.partlist, Mtkreboot.Checked) Then
                End If
            End If
        ElseIf cmd = "Fix DL Image Error" Then
            handlemtk.Fixdl()
        ElseIf cmd = "Flash Eng Preloader" Then
            mediaset.partlist.AddRange(New String() {"preloader"})
            If handlemtk.Flashfactory(mediaset.partlist, True, Mtkreboot.Checked) Then
            End If
        ElseIf cmd = "Format FRP" Then
            mediaset.partlist.AddRange(New String() {"persistent"})
            If handlemtk.eraseonly(mediaset.partlist, Mtkreboot.Checked) Then
            End If
        ElseIf cmd = "Remove Payjoy" Then
            handlemtk.RemovePayjoy()
        ElseIf cmd = "Remove Security Plugin" Then
            handlemtk.RemovePlugin()
        ElseIf cmd = "Reset Oppo ID" Then
            mediaset.partlist.AddRange(New String() {"frp", "persist"})
            If handlemtk.eraseonly(mediaset.partlist, Mtkreboot.Checked) Then
            End If
        ElseIf cmd = "Reset Huawei ID" Then
            mediaset.partlist.AddRange(New String() {"frp", "persist"})
            If handlemtk.eraseonly(mediaset.partlist, Mtkreboot.Checked) Then
            End If
        ElseIf cmd = "Write IMEI" Then
            handlemtk.Write_Imei(CK_VivoRPMB.Checked)
        ElseIf cmd = "Backup EFS" Then
            Dim destination As String = CurDir() & "/data/extension/backup/EFS/" & User_List.Brand & "/" & User_List.Devices & "_" & User_List.Model
            Dim dir = New DirectoryInfo(destination)
            If Not dir.Exists Then
                dir.Create()
            End If
            mediaset.partlist.AddRange(New String() {"nvdata", "nvram", "nvdata_a", "nvram_a"})
            If handlemtk.Readselect(mediaset.partlist, destination, Mtkreboot.Checked) Then
            End If
        ElseIf cmd = "Format EFS" Then
            mediaset.partlist.AddRange(New String() {"nvram", "nvdata", "nvdata_a", "nvram_a"})
            If handlemtk.nvdataerase(mediaset.partlist, mediaset.Scatterxml, True, Mtkreboot.Checked) Then
            End If
        ElseIf cmd = "Replace EFS" Then
            mediaset.partlist.AddRange(New String() {"nvram", "nvdata", "nvdata_a", "nvram_a"})
            If handlemtk.nvdatawrite(mediaset.partlist, mediaset.Scatterxml, True, Mtkreboot.Checked) Then
            End If
        ElseIf cmd = "Unlock Bootloader" Then
            handlemtk.Unlock_Bootloader()
        ElseIf cmd = "Lock Bootloader" Then
            handlemtk.Lock_Bootloader()
        ElseIf cmd = "Read RPMB" Then
            handlemtk.Read_RPMB()
        ElseIf cmd = "Format RPMB" Then
            handlemtk.Format_RPMB()
        ElseIf cmd = "Read RPMB Key" Then
            handlemtk.GenerateKeys()
        ElseIf cmd = "Write RPMB" Then
            handlemtk.Write_RPMB(Imeimtk.RPMB_Save)
        ElseIf cmd = "Fix Red State" Then
            handlemtk.Fixredstate()
        ElseIf cmd = "Fix DM Verity" Then
            handlemtk.FixVBmeta()
        ElseIf cmd = "Read Critical Data" Then
            handlemtk.Read_Critical()
        ElseIf cmd = "Write Critical Data" Then
            handlemtk.Write_Critical(mediaset.CRITICAL_DATA)
        End If
    End Sub
    Private Sub Mediatek_woker_RunWorkerCompleted(sender As Object, e As RunWorkerCompletedEventArgs) Handles Mediatek_woker.RunWorkerCompleted
        Main.Watch.Stop()
        Elapseddone(Main.Watch)
    End Sub
    Private Sub RichTextBox1_MouseDown(sender As Object, e As MouseEventArgs) Handles RichTextBox1.MouseDown
        If e.Button = System.Windows.Forms.MouseButtons.Right Then
            Main.Menu_QC.PopupMenu1.ShowPopup(Control.MousePosition)
        End If
    End Sub
    Private Sub Btn_stop_Click(sender As Object, e As EventArgs) Handles Btn_stop.Click
        If all_woker.worker.IsBusy Then
            winUsb.devices.Dispose()
            all_woker.canceled()
        End If
    End Sub

    Private Sub Btn_da_Click(sender As Object, e As EventArgs) Handles Btn_da.Click
        If all_woker.worker.IsBusy Then
            Return
        End If
        Dim extraOpen As New OpenFileDialog() With {
            .Title = "MTK_AllInOne !",
            .Filter = "MTK_AllInOne|*.img;*.bin"
        }
        If extraOpen.ShowDialog() = DialogResult.OK Then
            handlemtk.download.Clear()
            Text_da.Text = extraOpen.FileName
            mediaset.useserver = False
            handlemtk.download.AddRange(New Byte()() {File.ReadAllBytes(extraOpen.FileName)})
        End If
    End Sub

    Private Sub Meta_Woker_RunWorkerCompleted(sender As Object, e As RunWorkerCompletedEventArgs) Handles Meta_Woker.RunWorkerCompleted
        Main.Watch.Stop()
        Elapseddone(Main.Watch)
    End Sub
    Private Sub Fastboot_Woker_RunWorkerCompleted(sender As Object, e As RunWorkerCompletedEventArgs) Handles Fastboot_Woker.RunWorkerCompleted
        Main.Watch.Stop()
        Elapseddone(Main.Watch)
    End Sub
    Private Sub Fastboot_Woker_DoWork(sender As Object, e As DoWorkEventArgs) Handles Fastboot_Woker.DoWork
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
                    RichLog.RichLogs(ProcessMTK, Color.DeepSkyBlue, True, True)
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
                        If ProcessMTK = "Read Info" Then
                            RichLogs(String.Format("{0}... ", ProcessMTK), Color.White)
                            RichLogs($"OK", Color.GreenYellow, True, True)
                        ElseIf ProcessMTK = "Reset FRP" Then
                            RichLogs(String.Format("{0}... ", ProcessMTK), Color.White)
                            If flashfastboot(fastboot, "erase:frp") Then
                            End If
                            RichLogs("Reboting device... ", Color.White)
                            fastboot.Fastbootcmd($"reboot")
                            RichLogs("OK", Color.GreenYellow, True, True)
                        ElseIf ProcessMTK = "Format Data" Then
                            RichLogs(String.Format("{0}... ", ProcessMTK), Color.White)
                            If flashfastboot(fastboot, "erase:userdata") Then
                            End If
                            RichLogs("Reset FRP... ", Color.White)
                            If flashfastboot(fastboot, "erase:frp") Then
                            End If
                            RichLogs("Reboting device... ", Color.White)
                            fastboot.Fastbootcmd($"reboot")
                            RichLogs("OK", Color.GreenYellow, True, True)
                        ElseIf ProcessMTK = "Fix SoftBrix" Then
                            Dim s = String.Empty
                            If slot.ToLower() = "a" Then
                                s = "b"
                            Else
                                s = "a"
                            End If
                            RichLogs(String.Format("{0}... ", ProcessMTK), Color.White)
                            If flashfastboot(fastboot, $"set_active:{s}") Then
                            End If
                            RichLogs("Reboting device... ", Color.White)
                            fastboot.Fastbootcmd($"reboot")
                            RichLogs("OK", Color.GreenYellow, True, True)
                        ElseIf ProcessMTK = "Reboot Normal" Then
                            RichLogs(String.Format("{0}... ", ProcessMTK), Color.White)
                            flashfastboot(fastboot, "reboot")
                        ElseIf ProcessMTK = "Reboot EDL" Then
                            RichLogs($"Request auth token use {prices_list.fdl.Item1} Credit...", Color.White)
                            Console.WriteLine($"product:{product} token {token}")
                            If Not String.IsNullOrEmpty(product) AndAlso Not String.IsNullOrEmpty(token) Then
                                Dim result As DialogResult = XtraMessageBox.Show($"This Method Uses Credit: {prices_list.fdl.Item1 & vbNewLine}Are you sure you want to continue?", Main.namesoftware, MessageBoxButtons.YesNo, MessageBoxIcon.Information)
                                If result = DialogResult.Yes Then
                                    RichLogs("OK", Color.GreenYellow, True, True)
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
                                    RichLogs($"Info : User Canceled!", Color.Red, True, True)
                                End If
                            Else
                                RichLogs($"Failed", Color.Red, True, True)
                                RichLogs($"Info : Failed Generate Token auth!", Color.Red, True, True)
                            End If
                        ElseIf ProcessMTK = "Instan Unlock bootloader" Then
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
                        ElseIf ProcessMTK = "Format EFS" Then
                            RichLogs("Reset NVDATA... ", Color.White)
                            If flashfastboot(fastboot, "erase:nvdata") Then
                            End If
                            RichLogs("Reset NVRAM... ", Color.White)
                            If flashfastboot(fastboot, "erase:nvram") Then
                            End If
                            RichLogs("Reboting device... ", Color.White)
                            fastboot.Fastbootcmd($"reboot")
                            RichLogs("OK", Color.GreenYellow, True, True)
                        ElseIf ProcessMTK = "Unlock Bootloader" Then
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
                        ElseIf ProcessMTK = "Lock bootloader" Then
                            RichLogs("Lock Bootloader... ", Color.White)
                            fastboot.Fastbootcmd($"flashing unlock")
                            RichLogs("OK", Color.GreenYellow, True, True)
                            RichLogs("Reboting device... ", Color.White)
                            fastboot.Fastbootcmd($"reboot")
                            RichLogs("OK", Color.GreenYellow, True, True)
                        ElseIf ProcessMTK = "Format Data (UBL Only)" Then
                            RichLogs(String.Format("{0}... ", ProcessMTK), Color.White)
                            If flashfastboot(fastboot, "erase:userdata") Then
                            End If
                            RichLogs("Reset FRP... ", Color.White)
                            If flashfastboot(fastboot, "erase:frp") Then
                            End If
                            RichLogs("Reboting device... ", Color.White)
                            fastboot.Fastbootcmd($"reboot")
                            RichLogs("OK", Color.GreenYellow, True, True)
                        ElseIf ProcessMTK = "Reset FRP (UBL Only)" Then
                            RichLogs(String.Format("{0}... ", ProcessMTK), Color.White)
                            If flashfastboot(fastboot, "erase:frp") Then
                            End If
                            RichLogs("Reboting device... ", Color.White)
                            fastboot.Fastbootcmd($"reboot")
                            RichLogs("OK", Color.GreenYellow, True, True)
                        ElseIf ProcessMTK = "Format Micloud (UBL Only)" Then
                            RichLogs(String.Format("{0}... ", ProcessMTK), Color.White)
                            If flashfastboot(fastboot, "erase:persist") Then
                            End If
                            RichLogs("Reboting device... ", Color.White)
                            fastboot.Fastbootcmd($"reboot")
                            RichLogs("OK", Color.GreenYellow, True, True)
                        ElseIf ProcessMTK = "Reset Huawei ID" Then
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
                        ElseIf ProcessMTK = "Enable ADB" Then
                            RichLogs(String.Format("{0}... ", ProcessMTK), Color.White)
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
    Private Sub CK_meta_imei_CheckedChanged(sender As Object, e As EventArgs) Handles CK_meta_imei.CheckedChanged
        If CK_meta_imei.Checked Then
            Metalab.ForeColor = Color.Red
            GroupControl3.Enabled = True
        Else
            Metalab.ForeColor = Color.Silver
            GroupControl3.Enabled = False
        End If
    End Sub
    Private Sub MTP_Woker_RunWorkerCompleted(sender As Object, e As RunWorkerCompletedEventArgs) Handles MTP_Woker.RunWorkerCompleted
        Main.Watch.Stop()
        Elapseddone(Main.Watch)
    End Sub
    Private Sub MTP_Woker_DoWork(sender As Object, e As DoWorkEventArgs) Handles MTP_Woker.DoWork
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
                    RichLog.RichLogs(ProcessMTK, Color.DeepSkyBlue, True, True)
                    ProcessLog("Waiting for device...")
                    RichLogs("Waiting for device...", Color.White)
                    If usbstate.finderusb(New List(Of String)() From {"modem"}, "modem") Then
                        RichLogs($"{usbstate.portcom}", Color.GreenYellow, True, True)
                        RichLogs(" ⦁ USB Devices : ", Color.White)
                        RichLogs($" {usbstate.usbFriendly}", Color.DeepSkyBlue, True, True)
                        RichLogs(" ⦁ USB Id : ", Color.White)
                        RichLogs($" {usbstate.hardwareId}", Color.DeepSkyBlue, True, True)
                        Samsung_MTP.sett_mtp(usbstate.portcom, ProcessMTK)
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
        ProcessMTK = str
        RichTextBox1.Clear()
        MTP_Woker.RunWorkerAsync()
        MTP_Woker.Dispose()
    End Sub

    Private Sub mtp_format_Click(sender As Object, e As EventArgs) Handles mtp_format.Click
        Dim str As String = Conversions.ToString(NewLateBinding.LateGet(sender, Nothing, "text", New Object(-1) {}, Nothing, Nothing, Nothing))
        If all_woker.worker.IsBusy Then
            Return
        End If
        ProcessMTK = str
        RichTextBox1.Clear()
        MTP_Woker.RunWorkerAsync()
        MTP_Woker.Dispose()
    End Sub

    Private Sub mtp_frp_Click(sender As Object, e As EventArgs) Handles mtp_frp.Click
        Dim str As String = Conversions.ToString(NewLateBinding.LateGet(sender, Nothing, "text", New Object(-1) {}, Nothing, Nothing, Nothing))
        If all_woker.worker.IsBusy Then
            Return
        End If
        ProcessMTK = str
        RichTextBox1.Clear()
        MTP_Woker.RunWorkerAsync()
        MTP_Woker.Dispose()
    End Sub

    Private Sub mtp_frp23_Click(sender As Object, e As EventArgs) Handles mtp_frp23.Click
        Dim str As String = Conversions.ToString(NewLateBinding.LateGet(sender, Nothing, "text", New Object(-1) {}, Nothing, Nothing, Nothing))
        If all_woker.worker.IsBusy Then
            Return
        End If
        ProcessMTK = str
        RichTextBox1.Clear()
        MTP_Woker.RunWorkerAsync()
        MTP_Woker.Dispose()
    End Sub

    Private Sub mtp_andro16_Click(sender As Object, e As EventArgs) Handles mtp_andro16.Click
        Dim str As String = Conversions.ToString(NewLateBinding.LateGet(sender, Nothing, "text", New Object(-1) {}, Nothing, Nothing, Nothing))
        If all_woker.worker.IsBusy Then
            Return
        End If
        ProcessMTK = str
        RichTextBox1.Clear()
        MTP_Woker.RunWorkerAsync()
        MTP_Woker.Dispose()
    End Sub

    Private Sub mtp_enableadb_Click(sender As Object, e As EventArgs) Handles mtp_enableadb.Click
        Dim str As String = Conversions.ToString(NewLateBinding.LateGet(sender, Nothing, "text", New Object(-1) {}, Nothing, Nothing, Nothing))
        If all_woker.worker.IsBusy Then
            Return
        End If
        ProcessMTK = str
        RichTextBox1.Clear()
        MTP_Woker.RunWorkerAsync()
        MTP_Woker.Dispose()
    End Sub

    Private Sub mtp_reboot_Click(sender As Object, e As EventArgs) Handles mtp_reboot.Click
        Dim str As String = Conversions.ToString(NewLateBinding.LateGet(sender, Nothing, "text", New Object(-1) {}, Nothing, Nothing, Nothing))
        If all_woker.worker.IsBusy Then
            Return
        End If
        ProcessMTK = str
        RichTextBox1.Clear()
        MTP_Woker.RunWorkerAsync()
        MTP_Woker.Dispose()
    End Sub

    Private Sub mtp_youtube_Click(sender As Object, e As EventArgs) Handles mtp_youtube.Click
        Dim str As String = Conversions.ToString(NewLateBinding.LateGet(sender, Nothing, "text", New Object(-1) {}, Nothing, Nothing, Nothing))
        If all_woker.worker.IsBusy Then
            Return
        End If
        ProcessMTK = str
        RichTextBox1.Clear()
        MTP_Woker.RunWorkerAsync()
        MTP_Woker.Dispose()
    End Sub

    Private Sub mtp_samsungstore_Click(sender As Object, e As EventArgs) Handles mtp_samsungstore.Click
        Dim str As String = Conversions.ToString(NewLateBinding.LateGet(sender, Nothing, "text", New Object(-1) {}, Nothing, Nothing, Nothing))
        If all_woker.worker.IsBusy Then
            Return
        End If
        ProcessMTK = str
        RichTextBox1.Clear()
        MTP_Woker.RunWorkerAsync()
        MTP_Woker.Dispose()
    End Sub

    Private Sub mtp_googlemap_Click(sender As Object, e As EventArgs) Handles mtp_googlemap.Click
        Dim str As String = Conversions.ToString(NewLateBinding.LateGet(sender, Nothing, "text", New Object(-1) {}, Nothing, Nothing, Nothing))
        If all_woker.worker.IsBusy Then
            Return
        End If
        ProcessMTK = str
        RichTextBox1.Clear()
        MTP_Woker.RunWorkerAsync()
        MTP_Woker.Dispose()
    End Sub
    Private Sub loadOfpScatter(sender As Object, e As RunWorkerCompletedEventArgs)
        Try
            RichLogs("Loading Scatter File...", Color.White, False, False)
            Dim directory As New DirectoryInfo(mediaset.Scatterxml)
            For Each files As FileInfo In directory.EnumerateFiles()
                If files.Name.Contains("Android_scatter") Then
                    RichLogs("OK", Color.GreenYellow, True, True)
                    If txt_xmlsucces(mediaset.Scatterxml & "/" & files.Name) Then
                        CkboxPartition.Checked = False
                        DatalistMtkn.Rows.Clear()
                        mtkx.listmtk = New List(Of mtkx)()
                        gptaddr.address = New List(Of gptaddr)()
                        mtkx.listmtk = mtkxml.ScatterTable(mediaset.Scatterxml)
                        mtkx.pathscatter = Path.GetDirectoryName($"{mediaset.Scatterxml}")
                        For Each item As mtkx In mtkx.listmtk
                            gptaddr.address.Add(New gptaddr(item.Partition_name, item.Linear_start_addr.Hex(), item.Partition_size.Hex()))
                            If item.Is_download.ToLower() = "true" Then
                                Dim verified As String = Path.Combine(mtkx.pathscatter, item.File_name.Replace(".bin", "-verified.bin").Replace(".img", "-verified.img"))
                                Dim notverified As String = Path.Combine(mtkx.pathscatter, item.File_name)
                                If File.Exists(verified) Then
                                    DatalistMtkn.Rows.Add(False, item.Partition_name, Path.GetFileName(verified), Passhex(item.Linear_start_addr.Replace("0x", "")), Passhex(item.Partition_size.Replace("0x", "")), GetFileSize(HexToDec(item.Partition_size.Replace("0x", ""))), item.Region, verified)
                                ElseIf File.Exists(notverified) Then
                                    DatalistMtkn.Rows.Add(False, item.Partition_name, item.File_name, Passhex(item.Linear_start_addr.Replace("0x", "")), Passhex(item.Partition_size.Replace("0x", "")), GetFileSize(HexToDec(item.Partition_size.Replace("0x", ""))), item.Region, notverified)
                                End If
                            End If
                        Next

                    End If
                End If
            Next
            For Each File As FileInfo In directory.EnumerateFiles()
                If File.Name.Contains("preloader") Then
                    mediaset.PreloaderPath = File.FullName
                End If
            Next
            If mediaset.PreloaderPath Is Nothing Then
                Return
            End If
            Using fs As New FileStream(mediaset.PreloaderPath, FileMode.Open, FileAccess.Read)
                Dim parser As New preloader_parser()
                parser.PrasePreloader(fs)
            End Using
        Catch ex As Exception
            RichLogs(ex.Message, Color.Yellow, True, True)
        End Try
    End Sub
    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        RichTextBox1.Clear()
        Dim openFileDialog As New OpenFileDialog() With {
            .Title = "Choice Scatter File,XML File or OFP File !"
        }
        If openFileDialog.ShowDialog() = DialogResult.OK Then
            TextMtkFirmware.Text = openFileDialog.FileName
            If openFileDialog.FileName.ToLower.Contains("ofp") Then
                OFPExtractor.fname = openFileDialog.FileName
                CkboxPartition.Checked = False
                DatalistMtkn.Rows.Clear()
                RichTextBox1.Clear()
                mediaset.Scatterxml = IO.Path.GetDirectoryName(openFileDialog.FileName)
                OFPExtractor.LoadTabelKeyOFP()
                OFPExtractor.OPFWorkerQC = New BackgroundWorker With {
                        .WorkerSupportsCancellation = True
                    }
                AddHandler OFPExtractor.OPFWorkerQC.DoWork, AddressOf OFPExtractor.BruteKeyMtk
                AddHandler OFPExtractor.OPFWorkerQC.RunWorkerCompleted, AddressOf loadOfpScatter
                OFPExtractor.OPFWorkerQC.RunWorkerAsync()
                OFPExtractor.OPFWorkerQC.Dispose()
            Else
                mediaset.PreloaderPath = ""
                Dim directory As New DirectoryInfo(openFileDialog.FileName.Replace("\" & openFileDialog.SafeFileName.ToString(), ""))
                For Each File In directory.EnumerateFiles()
                    If File.Name.Contains("preloader") Then
                        mediaset.PreloaderPath = File.FullName
                    End If
                Next
                If txt_xmlsucces(openFileDialog.FileName) Then
                    CkboxPartition.Checked = False
                    DatalistMtkn.Rows.Clear()
                    mtkx.listmtk = New List(Of mtkx)()
                    gptaddr.address = New List(Of gptaddr)()
                    mtkx.listmtk = mtkxml.ScatterTable(mediaset.Scatterxml)
                    mtkx.pathscatter = Path.GetDirectoryName($"{mediaset.Scatterxml}")
                    For Each item As mtkx In mtkx.listmtk
                        gptaddr.address.Add(New gptaddr(item.Partition_name, item.Linear_start_addr.Hex(), item.Partition_size.Hex()))
                        If item.Is_download.ToLower() = "true" Then
                            Dim verified As String = Path.Combine(mtkx.pathscatter, item.File_name.Replace(".bin", "-verified.bin").Replace(".img", "-verified.img"))
                            Dim notverified As String = Path.Combine(mtkx.pathscatter, item.File_name)
                            If File.Exists(verified) Then
                                DatalistMtkn.Rows.Add(True, item.Partition_name, Path.GetFileName(verified), Passhex(item.Linear_start_addr.Replace("0x", "")), Passhex(item.Partition_size.Replace("0x", "")), GetFileSize(HexToDec(item.Partition_size.Replace("0x", ""))), item.Region, verified)
                            ElseIf File.Exists(notverified) Then
                                DatalistMtkn.Rows.Add(True, item.Partition_name, item.File_name, Passhex(item.Linear_start_addr.Replace("0x", "")), Passhex(item.Partition_size.Replace("0x", "")), GetFileSize(HexToDec(item.Partition_size.Replace("0x", ""))), item.Region, notverified)

                            End If
                        End If
                    Next
                    CkboxPartition.Checked = DatalistMtkn.Rows.Count > 0
                    If mediaset.PreloaderPath = "" Then
                        Return
                    End If
                    Console.WriteLine(mediaset.PreloaderPath)
                    Using fs As New FileStream(mediaset.PreloaderPath, FileMode.Open, FileAccess.Read)
                        Dim parser As New preloader_parser()
                        parser.PrasePreloader(fs)
                    End Using
                End If
            End If
        End If
    End Sub
    Private Sub ParseFlashMode(xmlPath As String)
        Thread.Sleep(1000)
        Dim doc As XDocument = XDocument.Load(xmlPath)
        Dim root = doc.Element("flash-mode")
        If Not root Is Nothing Then
            RichLogs("MTK Flash Info", Color.White, True, True)
            For Each el In root.Elements()
                Console.WriteLine($"{el.Name.LocalName} : {el.Value.Trim()}")
                RichLogs($" ⦁ {el.Name.LocalName.ToUpper} : ", Color.White, False, False)
                RichLogs(el.Value.Trim().ToUpper, Color.DeepSkyBlue, True, True)
            Next
        End If
        root = doc.Element("config_version")
        If Not root Is Nothing Then
            RichLogs("MTK Config Verson", Color.White, True, True)
            For Each el In root.Elements()
                Console.WriteLine($"{el.Name.LocalName} : {el.Value.Trim()}")
                RichLogs($" ⦁ {el.Name.LocalName.ToUpper} : ", Color.White, False, False)
                RichLogs(el.Value.Trim().ToUpper, Color.DeepSkyBlue, True, True)
            Next
        End If
        Return
    End Sub
    Private Function txt_xmlsucces(ByVal fileopen As String) As Boolean
        Try
            Dim dir = New DirectoryInfo(Path.GetDirectoryName(fileopen))
            Dim files = dir.GetFiles("flash.xml", SearchOption.AllDirectories)
            If files.Count() > 0 Then
                Console.WriteLine("1:" & files(0).FullName)
                ParseFlashMode($"{files(0).FullName}")
                Dim xmlnya = New DirectoryInfo(dir.Parent.FullName)
                files = xmlnya.GetFiles("preloader*", SearchOption.AllDirectories)
                If files.Count() > 0 Then
                    Console.WriteLine("3:" & files(0).FullName)
                    mediaset.PreloaderPath = files(0).FullName
                End If
                files = xmlnya.GetFiles("*scatter.xml", SearchOption.AllDirectories)
                If files.Count() > 0 Then
                    Console.WriteLine("3:" & files(0).FullName)
                    mediaset.Scatterxml = files(0).FullName
                    Return True
                End If
            End If
            files = dir.GetFiles("*scatter.xml", SearchOption.AllDirectories)
            If files.Count() > 0 Then
                ParseFlashMode($"{files(0).FullName}")
                mediaset.Scatterxml = files(0).FullName
                Console.WriteLine(files(0).FullName)
                Return True
            End If
            files = dir.GetFiles("*scatter.txt", SearchOption.AllDirectories)
            If files.Count() > 0 Then
                mediaset.Scatterxml = files(0).FullName
                Console.WriteLine(files(0).FullName)
                Return True
            End If
            dir = New DirectoryInfo(dir.Parent.FullName)
            files = dir.GetFiles("*scatter.xml", SearchOption.AllDirectories)
            If files.Count() > 0 Then
                mediaset.Scatterxml = files(0).FullName
                Console.WriteLine(files(0).FullName)
                Return True
            End If
            files = dir.GetFiles("*scatter.txt", SearchOption.AllDirectories)
            If files.Count() > 0 Then
                mediaset.Scatterxml = files(0).FullName
                Console.WriteLine(files(0).FullName)
                Return True
            End If
            Return False
        Catch ex As Exception
            Return False
        End Try
    End Function

    Private Sub CkboxPartition_CheckedChanged(sender As Object, e As EventArgs) Handles CkboxPartition.CheckedChanged
        If Not all_woker.worker.IsBusy Then
            If DatalistMtkn.Rows.Count > 0 Then
                For Each item As DataGridViewRow In DatalistMtkn.Rows

                    If CkboxPartition.Checked Then
                        If item.Cells(7).Value = "" Then
                            item.Cells(0).Value = False
                        Else
                            item.Cells(0).Value = True
                        End If
                    Else
                        item.Cells(0).Value = False
                    End If

                Next item
            Else
                CkboxPartition.Checked = False
            End If
        End If
    End Sub

    Private Sub Cmb_EMI_SelectedIndexChanged(sender As Object, e As EventArgs) Handles Cmb_EMI.SelectedIndexChanged
        If Cmb_EMI.SelectedItem = "Use Emi Preloader Costume From Folder" Then
            Dim extraOpen As New OpenFileDialog() With {
            .Title = "preloader File !",
            .Filter = "preloader|*.img;*.bin"
        }
            If extraOpen.ShowDialog() = DialogResult.OK Then
                Cmb_EMI.Text = extraOpen.SafeFileName
                handlemtk.preloaderemi = File.ReadAllBytes(extraOpen.FileName)
            End If
            Cmb_EMI.ForeColor = Color.White
            pl_mode = 1
        ElseIf Cmb_EMI.SelectedItem = "Use Emi Preloader From Boot Dump" Then
            Cmb_EMI.ForeColor = Color.DeepSkyBlue
            pl_mode = 2
        ElseIf Cmb_EMI.SelectedItem = "Use Emi Preloader From Server" Then
            Cmb_EMI.ForeColor = Color.GreenYellow
            pl_mode = 3
        End If
    End Sub

    Private Sub Meta_Woker_DoWork(sender As Object, e As DoWorkEventArgs) Handles Meta_Woker.DoWork
        Main.Watch.Reset()
        Main.Watch.Start()
        all_woker.thread(Meta_Woker, e)
        RichLogs("Checking Connection...", Color.White)
        Dim meta As New META_CLI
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
                    RichLog.RichLogs(ProcessMTK, Color.DeepSkyBlue, True, True)
                    ProcessLog("Waiting for device...")
                    RichLogs("Waiting for device...", Color.White)
                    If usbstate.finderusb(New List(Of String)() From {"mediatek"}, "mediatek") Then
                        RichLogs($"{usbstate.portcom}", Color.GreenYellow, True, True)
                        RichLogs(" ⦁ USB Devices : ", Color.White)
                        RichLogs($" {usbstate.usbFriendly}", Color.DeepSkyBlue, True, True)
                        RichLogs(" ⦁ USB Id : ", Color.White)
                        RichLogs($" {usbstate.hardwareId}", Color.DeepSkyBlue, True, True)
                        If meta.Set_Meta(port:=usbstate.portcom, bypass.Checked) Then
                            RichLogs($"OK", Color.GreenYellow, True, True)
                            ProcessLog("Waiting for device...")
                            RichLogs("Waiting for device...", Color.White)
                            Delay(7)
                            If usbstate.finderusb(New List(Of String)() From {"mediatek"}, "mediatek") Then
                                RichLogs($"{usbstate.portcom}", Color.GreenYellow, True, True)
                                RichLogs(" ⦁ USB Devices : ", Color.White)
                                RichLogs($" {usbstate.usbFriendly}", Color.DeepSkyBlue, True, True)
                                RichLogs(" ⦁ USB Id : ", Color.White)
                                RichLogs($" {usbstate.hardwareId}", Color.DeepSkyBlue, True, True)
                                If meta.Init_Meta(usbstate.portcom, ProcessMTK) Then
                                    If ProcessMTK = "Read Info" Then
                                        'meta.ReadGPT()
                                    End If
                                    If ProcessMTK = "Factory Reset" Then
                                        ProcessLog("Formating USERDATA...")
                                        RichLogs("Formating ", Color.White, False, False)
                                        RichLogs("USERDATA", Color.DeepSkyBlue, True, False)
                                        RichLogs(" ...", Color.White, False, False)
                                        meta.Formatdata()
                                        RichLogs($"OK", Color.GreenYellow, True, True)
                                        meta.RemoveFRP()
                                        meta.Reboot()
                                    End If
                                    If ProcessMTK = "Format Userdata [OLD]" Then
                                        ProcessLog("Formating USERDATA...")
                                        RichLogs("Formating ", Color.White, False, False)
                                        RichLogs("USERDATA", Color.DeepSkyBlue, True, False)
                                        RichLogs(" ...", Color.White, False, False)
                                        meta.Formatdata()
                                        RichLogs($"OK", Color.GreenYellow, True, True)
                                        meta.RemoveFRP()
                                        meta.Reboot()
                                    End If
                                    If ProcessMTK = "Reset FRP [OLD]" Then
                                        meta.RemoveFRP()
                                        meta.Reboot()
                                    End If
                                    If ProcessMTK = "Format Data 1" Then
                                        meta.VivoFormat()
                                        RichLogs($"OK", Color.GreenYellow, True, True)
                                        meta.RemoveFRP()
                                        meta.Reboot()
                                    End If
                                    If ProcessMTK = "Format Data 2" Then
                                        ProcessLog("Formating USERDATA...")
                                        RichLogs("Formating ", Color.White, False, False)
                                        RichLogs("USERDATA", Color.DeepSkyBlue, True, False)
                                        RichLogs(" ...", Color.White, False, False)
                                        meta.Formatdata()
                                        RichLogs($"OK", Color.GreenYellow, True, True)
                                        meta.RemoveFRP()
                                        meta.Reboot()
                                    End If
                                    If ProcessMTK = "Format Userdata" Then
                                        ProcessLog("Formating USERDATA...")
                                        RichLogs("Formating ", Color.White, False, False)
                                        RichLogs("USERDATA", Color.DeepSkyBlue, True, False)
                                        RichLogs(" ...", Color.White, False, False)
                                        meta.Formatdata()
                                        RichLogs($"OK", Color.GreenYellow, True, True)
                                        meta.RemoveFRP()
                                        meta.Reboot()
                                    End If
                                    If ProcessMTK = "Reset FRP" Then
                                        meta.RemoveFRP()
                                        meta.Reboot()
                                    End If
                                    If ProcessMTK = "Remove Demo" Then
                                        meta.Reboot()
                                    End If
                                    If ProcessMTK = "Safe Format 1" Then
                                        meta.SaveFormat(1)
                                        meta.RemoveFRP()
                                        meta.Reboot()
                                    End If
                                    If ProcessMTK = "Safe Format 2" Then
                                        meta.SaveFormat(2)
                                        meta.RemoveFRP()
                                        meta.Reboot()
                                    End If
                                    If ProcessMTK = "Transsion Factory Reset" Then
                                        If Not meta.ReadGPT() Then
                                            meta.Reboot()
                                            Return
                                        End If
                                        ProcessLog("Transsion Reset FRP...")
                                        RichLogs("Transsion Reset FRP...", Color.White)
                                        If meta.TranssionFrp(True) Then
                                            RichLogs($"OK", Color.GreenYellow, True, True)
                                        Else
                                            RichLogs($"Failed", Color.Red, True, True)
                                        End If
                                        ProcessLog("Transsion Factory Reset...")
                                        RichLogs("Transsion Factory Reset...", Color.White)
                                        If meta.TranssionReset() Then
                                            RichLogs($"OK", Color.GreenYellow, True, True)
                                        Else
                                            RichLogs($"Failed", Color.Red, True, True)
                                        End If
                                        meta.Reboot()
                                    End If
                                    If ProcessMTK = "Transsion Reset FRP" Then
                                        If Not meta.ReadGPT() Then
                                            meta.Reboot()
                                            Return
                                        End If
                                        ProcessLog("Transsion Reset FRP...")
                                        RichLogs("Transsion Reset FRP...", Color.White)
                                        If meta.TranssionFrp(True) Then
                                            RichLogs($"OK", Color.GreenYellow, True, True)
                                        Else
                                            RichLogs($"Failed", Color.Red, True, True)
                                        End If
                                        meta.Reboot()
                                    End If
                                    If ProcessMTK = "Transsion Remove Payjoy" Then
                                        ProcessLog("Transsion Remove Payjoy...")
                                        RichLogs("Transsion Remove Payjoy...", Color.White)
                                        If meta.DisablePayjoy() Then
                                            RichLogs($"OK", Color.GreenYellow, True, True)
                                        Else
                                            RichLogs($"Failed", Color.Red, True, True)
                                        End If
                                        meta.Reboot()
                                    End If
                                    If ProcessMTK = "Remove Security Plugin [Beta]" Then
                                        ProcessLog("Remove Security Plugin [Beta]...")
                                        RichLogs("Remove Security Plugin [Beta]...", Color.White)
                                        If meta.DisableSecurityPlugin() Then
                                            RichLogs($"OK", Color.GreenYellow, True, True)
                                        Else
                                            RichLogs($"Failed", Color.Red, True, True)
                                        End If
                                        meta.Reboot()
                                    End If
                                    If ProcessMTK = "Transsion Enable ADB" Then
                                        ProcessLog("Transsion Enable ADB...")
                                        RichLogs("Transsion Enable ADB...", Color.White)
                                        If meta.RebuildProinfo(True) Then
                                            RichLogs($"OK", Color.GreenYellow, True, True)
                                        Else
                                            RichLogs($"Failed", Color.Red, True, True)
                                        End If
                                        meta.Reboot()
                                    End If
                                    If ProcessMTK = "Transsion Disable ADB" Then
                                        ProcessLog("Transsion Disable ADB...")
                                        RichLogs("Transsion Disable ADB...", Color.White)
                                        If meta.RebuildProinfo(False) Then
                                            RichLogs($"OK", Color.GreenYellow, True, True)
                                        Else
                                            RichLogs($"Failed", Color.Red, True, True)
                                        End If
                                        meta.Reboot()
                                    End If
                                    If ProcessMTK = "Reboot to normal" Then
                                        meta.Reboot()
                                    End If
                                    If ProcessMTK = "Read CSD" Then
                                        meta.MetaReadExtCsd()
                                        meta.Reboot()
                                    End If
                                    If ProcessMTK = "Read Storage Helth" Then
                                        meta.MetaReadHealty()
                                        meta.Reboot()
                                    End If
                                    If ProcessMTK = "Backup EFS" Then
                                        meta.ReadEFS()
                                        meta.Reboot()
                                    End If
                                    If ProcessMTK = "Format EFS" Then
                                        meta.FormatEFS()
                                        meta.Reboot()
                                    End If
                                    winUsb.IsClose()
                                Else
                                    winUsb.IsClose()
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
            winUsb.IsClose()
        End Try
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
    Private Sub SimpleButton2_Click(sender As Object, e As EventArgs) Handles SimpleButton2.Click
        If all_woker.worker.IsBusy Then
            Return
        End If
        ProcessMTK = "Read GPT"
        mediaset.mode = mode.flash
        mediaset.cmd = flashmode.readgpt
        RichTextBox1.Clear()
        DatalistMtkn.Rows.Clear()
        Mediatek_woker.RunWorkerAsync()
        Mediatek_woker.Dispose()
    End Sub

    Private Sub tab_xtra_SelectedPageChanged(sender As Object, e As DevExpress.XtraTab.TabPageChangedEventArgs) Handles tab_xtra.SelectedPageChanged
        If tab_xtra.SelectedTabPage Is XtraTabPage5 Then
            ProcessMTK = "Read Info"
            Rd_info.Checked = True
        End If
    End Sub

    Private Sub Da_Server_CheckedChanged(sender As Object, e As EventArgs) Handles Da_Server.CheckedChanged
        mediaset.useserver = Da_Server.Checked
        If Da_Server.Checked = True Then
            Cmb_Da.Visible = True
            Text_da.Visible = False
            Btn_da.Visible = False
        Else
            Cmb_Da.Visible = False
            Text_da.Visible = True
            Btn_da.Visible = True
        End If
    End Sub

    Private Sub Btn_jobMeta_Click(sender As Object, e As EventArgs) Handles Btn_jobMeta.Click
        If all_woker.worker.IsBusy Then
            Return
        End If
        If ProcessMTK = "Replace EFS" Then
            Dim saveFiledialog As New SaveFileDialog() With {.Title = "EFS File !"}
            If saveFiledialog.ShowDialog() = DialogResult.OK Then
                mediaset.Scatterxml = $"{Path.GetDirectoryName(saveFiledialog.FileName)}"
            Else
                Return
            End If
        End If
        If ProcessMTK = "Write RPMB" Then
            Dim openFileDialog As New OpenFileDialog With {
                  .Title = "RPMB File !"
              }
            If openFileDialog.ShowDialog().Equals(DialogResult.OK) Then
                Imeimtk.RPMB_Save = openFileDialog.FileName
            Else
                Return
            End If
        End If
        If ProcessMTK = "Write Critical Data" Then
            Dim openFileDialog As New OpenFileDialog With {
                   .Title = "CRITICAL_DATA File !"
               }
            If openFileDialog.ShowDialog().Equals(DialogResult.OK) Then
                mediaset.CRITICAL_DATA = openFileDialog.FileName
            Else
                Return
            End If
        End If
        RichTextBox1.Clear()
        Meta_Woker.RunWorkerAsync()
        Meta_Woker.Dispose()
    End Sub

    Private Sub SimpleButton1_Click(sender As Object, e As EventArgs) Handles SimpleButton1.Click
        If all_woker.worker.IsBusy Then
            Return
        End If
        partitionaddr.partaddr = New List(Of partitionaddr)()
        Dim foundpartition As Boolean = False
        For Each row As DataGridViewRow In DatalistMtkn.Rows
            If DirectCast(row.Cells(0).Value, Boolean) = True AndAlso File.Exists(DirectCast(row.Cells(DatalistMtkn.Columns(7).Index).Value, String)) Then
                If DirectCast(row.Cells(DatalistMtkn.Columns(1).Index).Value, String) = "preloader" Then
                    mediaset.emiserver = False
                    handlemtk.preloaderemi = File.ReadAllBytes(DirectCast(row.Cells(DatalistMtkn.Columns(7).Index).Value, String))
                    foundpartition = True
                End If
                partitionaddr.partaddr.Add(New partitionaddr(DirectCast(row.Cells(DatalistMtkn.Columns(1).Index).Value, String), DirectCast(row.Cells(DatalistMtkn.Columns(2).Index).Value, String), DirectCast(row.Cells(DatalistMtkn.Columns(3).Index).Value, String), DirectCast(row.Cells(DatalistMtkn.Columns(4).Index).Value, String), DirectCast(row.Cells(DatalistMtkn.Columns(7).Index).Value, String)))
                If Not foundpartition Then
                    mediaset.emiserver = True
                    handlemtk.preloaderemi = Nothing
                End If
            End If
        Next row
        If partitionaddr.partaddr.Count <= 0 Then
            XtraMessageBox.Show("No't Item partition Select !!!", Main.namesoftware, MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return
        End If
        ProcessMTK = "Flash Scatter"
        mediaset.mode = mode.flash
        mediaset.cmd = flashmode.flashfirware
        RichTextBox1.Clear()
        Mediatek_woker.RunWorkerAsync()
        Mediatek_woker.Dispose()
    End Sub

    Private Sub ComboMode_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ComboMode.SelectedIndexChanged
        If Not all_woker.worker.IsBusy Then
            If ComboMode.SelectedIndex = 0 Then
                mediaset.download = DlmMode.DownloadOnly
            ElseIf ComboMode.SelectedIndex = 1 Then
                mediaset.download = DlmMode.DownloadUpgrade
            ElseIf ComboMode.SelectedIndex = 2 Then
                mediaset.download = DlmMode.DownloadFormat
            End If
        End If
    End Sub

    Private Sub Lab_info_Click(sender As Object, e As EventArgs) Handles Lab_info.Click
        If CK_ImeiImfo.Checked Then
            CK_ImeiImfo.Checked = False
        Else
            CK_ImeiImfo.Checked = True
        End If
    End Sub
    Private Sub VScrollBarDataview_Scroll(sender As Object, e As ScrollEventArgs) Handles VScrollBarDataview.Scroll
        DatalistMtkn.FirstDisplayedScrollingRowIndex = e.NewValue
    End Sub

    Private Sub DatalistMtkn_RowsAdded(sender As Object, e As DataGridViewRowsAddedEventArgs) Handles DatalistMtkn.RowsAdded
        VScrollBarDataview.Visible = DatalistMtkn.Rows.Count > 15
        If DatalistMtkn.Rows.Count > 15 Then
            VScrollBarDataview.LargeChange = DatalistMtkn.Rows.Count - 15
            VScrollBarDataview.Maximum = DatalistMtkn.Rows.Count - 15 + VScrollBarDataview.LargeChange - 1
            DatalistMtkn.EndEdit()
        End If
    End Sub
    Private Sub DatalistMtkn_Mousewheel(sender As Object, e As MouseEventArgs) Handles DatalistMtkn.MouseWheel
        If DatalistMtkn.Rows.Count > 15 Then
            If e.Delta > 0 AndAlso DatalistMtkn.FirstDisplayedScrollingRowIndex > 0 Then
                DatalistMtkn.FirstDisplayedScrollingRowIndex -= 1
            ElseIf e.Delta < 0 Then
                DatalistMtkn.FirstDisplayedScrollingRowIndex += 1
            End If
            VScrollBarDataview.Value = DatalistMtkn.FirstDisplayedScrollingRowIndex
            DatalistMtkn.EndEdit()
        End If
    End Sub

    Private Sub Metalab_Click(sender As Object, e As EventArgs) Handles Metalab.Click
        If CK_meta_imei.Checked Then
            CK_meta_imei.Checked = False
        Else
            CK_meta_imei.Checked = True
        End If
    End Sub

    Private Sub rd_metainfo_CheckedChanged(sender As Object, e As EventArgs) Handles rd_metainfo.CheckedChanged
        If rd_metainfo.Checked Then
            ProcessMTK = DirectCast(sender, CheckEdit).Text
            rd_metainfo.Checked = True
            rd_metaimei.Checked = False
            rd_metaefsbak.Checked = False
            rd_metaefsformat.Checked = False
            rd_metaefswrite.Checked = False
            rd_metacsd.Checked = False
            rd_metastor.Checked = False
            rd_metareadcreat.Checked = False
            rd_metawritecrit.Checked = False
            rd_rebootets.Checked = False
            rd_reboot.Checked = False
        Else
            rd_metainfo.Checked = False
        End If
    End Sub

    Private Sub XtraTabControl3_SelectedPageChanged(sender As Object, e As DevExpress.XtraTab.TabPageChangedEventArgs) Handles XtraTabControl3.SelectedPageChanged
        If XtraTabControl1.SelectedTabPage Is XtraTabPage2 Then
            ProcessMTK = "Read Info"
            rd_metainfo.Checked = True
        End If
    End Sub

    Private Sub rd_metaimei_CheckedChanged(sender As Object, e As EventArgs) Handles rd_metaimei.CheckedChanged
        If rd_metaimei.Checked Then
            ProcessMTK = DirectCast(sender, CheckEdit).Text
            rd_metainfo.Checked = False
            rd_metaimei.Checked = True
            rd_metaefsbak.Checked = False
            rd_metaefsformat.Checked = False
            rd_metaefswrite.Checked = False
            rd_metacsd.Checked = False
            rd_metastor.Checked = False
            rd_metareadcreat.Checked = False
            rd_metawritecrit.Checked = False
            rd_rebootets.Checked = False
            rd_reboot.Checked = False
        Else
            rd_metaimei.Checked = False
        End If
    End Sub

    Private Sub rd_metaefsbak_CheckedChanged(sender As Object, e As EventArgs) Handles rd_metaefsbak.CheckedChanged
        If rd_metaefsbak.Checked Then
            ProcessMTK = DirectCast(sender, CheckEdit).Text
            rd_metainfo.Checked = False
            rd_metaimei.Checked = False
            rd_metaefsbak.Checked = True
            rd_metaefsformat.Checked = False
            rd_metaefswrite.Checked = False
            rd_metacsd.Checked = False
            rd_metastor.Checked = False
            rd_metareadcreat.Checked = False
            rd_metawritecrit.Checked = False
            rd_rebootets.Checked = False
            rd_reboot.Checked = False
        Else
            rd_metaefsbak.Checked = False
        End If
    End Sub

    Private Sub rd_metaefsformat_CheckedChanged(sender As Object, e As EventArgs) Handles rd_metaefsformat.CheckedChanged
        If rd_metaefsformat.Checked Then
            ProcessMTK = DirectCast(sender, CheckEdit).Text
            rd_metainfo.Checked = False
            rd_metaimei.Checked = False
            rd_metaefsbak.Checked = False
            rd_metaefsformat.Checked = True
            rd_metaefswrite.Checked = False
            rd_metacsd.Checked = False
            rd_metastor.Checked = False
            rd_metareadcreat.Checked = False
            rd_metawritecrit.Checked = False
            rd_rebootets.Checked = False
            rd_reboot.Checked = False
        Else
            rd_metaefsformat.Checked = False
        End If
    End Sub

    Private Sub rd_metaefswrite_CheckedChanged(sender As Object, e As EventArgs) Handles rd_metaefswrite.CheckedChanged
        If rd_metaefswrite.Checked Then
            ProcessMTK = DirectCast(sender, CheckEdit).Text
            rd_metainfo.Checked = False
            rd_metaimei.Checked = False
            rd_metaefsbak.Checked = False
            rd_metaefsformat.Checked = False
            rd_metaefswrite.Checked = True
            rd_metacsd.Checked = False
            rd_metastor.Checked = False
            rd_metareadcreat.Checked = False
            rd_metawritecrit.Checked = False
            rd_rebootets.Checked = False
            rd_reboot.Checked = False
        Else
            rd_metaefswrite.Checked = False
        End If
    End Sub

    Private Sub rd_metacsd_CheckedChanged(sender As Object, e As EventArgs) Handles rd_metacsd.CheckedChanged
        If rd_metacsd.Checked Then
            ProcessMTK = DirectCast(sender, CheckEdit).Text
            rd_metainfo.Checked = False
            rd_metaimei.Checked = False
            rd_metaefsbak.Checked = False
            rd_metaefsformat.Checked = False
            rd_metaefswrite.Checked = False
            rd_metacsd.Checked = True
            rd_metastor.Checked = False
            rd_metareadcreat.Checked = False
            rd_metawritecrit.Checked = False
            rd_rebootets.Checked = False
            rd_reboot.Checked = False
        Else
            rd_metacsd.Checked = False
        End If
    End Sub

    Private Sub rd_metastor_CheckedChanged(sender As Object, e As EventArgs) Handles rd_metastor.CheckedChanged
        If rd_metastor.Checked Then
            ProcessMTK = DirectCast(sender, CheckEdit).Text
            rd_metainfo.Checked = False
            rd_metaimei.Checked = False
            rd_metaefsbak.Checked = False
            rd_metaefsformat.Checked = False
            rd_metaefswrite.Checked = False
            rd_metacsd.Checked = False
            rd_metastor.Checked = True
            rd_metareadcreat.Checked = False
            rd_metawritecrit.Checked = False
            rd_rebootets.Checked = False
            rd_reboot.Checked = False
        Else
            rd_metastor.Checked = False
        End If
    End Sub

    Private Sub rd_metareadcreat_CheckedChanged(sender As Object, e As EventArgs) Handles rd_metareadcreat.CheckedChanged
        If rd_metareadcreat.Checked Then
            ProcessMTK = DirectCast(sender, CheckEdit).Text
            rd_metainfo.Checked = False
            rd_metaimei.Checked = False
            rd_metaefsbak.Checked = False
            rd_metaefsformat.Checked = False
            rd_metaefswrite.Checked = False
            rd_metacsd.Checked = False
            rd_metastor.Checked = False
            rd_metareadcreat.Checked = True
            rd_metawritecrit.Checked = False
            rd_rebootets.Checked = False
            rd_reboot.Checked = False
        Else
            rd_metareadcreat.Checked = False
        End If
    End Sub

    Private Sub rd_metawritecrit_CheckedChanged(sender As Object, e As EventArgs) Handles rd_metawritecrit.CheckedChanged
        If rd_metawritecrit.Checked Then
            ProcessMTK = DirectCast(sender, CheckEdit).Text
            rd_metainfo.Checked = False
            rd_metaimei.Checked = False
            rd_metaefsbak.Checked = False
            rd_metaefsformat.Checked = False
            rd_metaefswrite.Checked = False
            rd_metacsd.Checked = False
            rd_metastor.Checked = False
            rd_metareadcreat.Checked = False
            rd_metawritecrit.Checked = True
            rd_rebootets.Checked = False
            rd_reboot.Checked = False
        Else
            rd_metawritecrit.Checked = False
        End If
    End Sub

    Private Sub rd_rebootets_CheckedChanged(sender As Object, e As EventArgs) Handles rd_rebootets.CheckedChanged
        If rd_rebootets.Checked Then
            ProcessMTK = DirectCast(sender, CheckEdit).Text
            rd_metainfo.Checked = False
            rd_metaimei.Checked = False
            rd_metaefsbak.Checked = False
            rd_metaefsformat.Checked = False
            rd_metaefswrite.Checked = False
            rd_metacsd.Checked = False
            rd_metastor.Checked = False
            rd_metareadcreat.Checked = False
            rd_metawritecrit.Checked = False
            rd_rebootets.Checked = True
            rd_reboot.Checked = False
        Else
            rd_rebootets.Checked = False
        End If
    End Sub

    Private Sub rd_reboot_CheckedChanged(sender As Object, e As EventArgs) Handles rd_reboot.CheckedChanged
        If rd_reboot.Checked Then
            ProcessMTK = DirectCast(sender, CheckEdit).Text
            rd_metainfo.Checked = False
            rd_metaimei.Checked = False
            rd_metaefsbak.Checked = False
            rd_metaefsformat.Checked = False
            rd_metaefswrite.Checked = False
            rd_metacsd.Checked = False
            rd_metastor.Checked = False
            rd_metareadcreat.Checked = False
            rd_metawritecrit.Checked = False
            rd_rebootets.Checked = False
            rd_reboot.Checked = True
        Else
            rd_reboot.Checked = False
        End If
    End Sub

    Private Sub SimpleButton5_Click(sender As Object, e As EventArgs) Handles SimpleButton5.Click
        If all_woker.worker.IsBusy Then
            Return
        End If
        Dim index As Integer = 0
        listpartition.listspart.Clear()

        MsgBox(DatalistMtkn.Rows(0).Cells(0).Value)

        For Each row As DataGridViewRow In DatalistMtkn.Rows

            ' MsgBox(row.Cells(0).Value)

            If DirectCast(row.Cells(0).Value, Boolean) = True Then
                listpartition.listspart.Add(New listpartition(index, DirectCast(row.Cells(1).Value, String), DirectCast(row.Cells(2).Value, String), DirectCast(row.Cells(3).Value, String).Hex(), DirectCast(row.Cells(4).Value, String).Hex()))

            End If


            index += 1
        Next row
        If listpartition.listspart.Count <= 0 Then
            XtraMessageBox.Show(" No't Item partition Found Selected", Main.namesoftware, MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return
        End If
        If handlemtk.mtk.config.chipconfig.dacode Is Nothing Then
            XtraMessageBox.Show(" Please Read gpt first", Main.namesoftware, MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return
        End If
        Dim saveFileDialog As New SaveFileDialog With {.FileName = $"{handlemtk.config.chipconfig.name.Replace("/", "_")}_Android_scatter"}
        If saveFileDialog.ShowDialog() = DialogResult.OK Then
            ProcessMTK = "Read Parition"
            mediaset.mode = mode.flash
            mediaset.cmd = flashmode.readfirmware
            mediaset.Scatterxml = saveFileDialog.FileName
            RichTextBox1.Clear()
            Mediatek_woker.RunWorkerAsync()
            Mediatek_woker.Dispose()
        End If
    End Sub

    Private Sub SimpleButton4_Click(sender As Object, e As EventArgs) Handles SimpleButton4.Click
        If all_woker.worker.IsBusy Then
            Return
        End If
        partitionaddr.partaddr = New List(Of partitionaddr)()
        Dim foundpartition As Boolean = False
        For Each row As DataGridViewRow In DatalistMtkn.Rows
            If DirectCast(row.Cells(0).Value, Boolean) = True AndAlso File.Exists(DirectCast(row.Cells(DatalistMtkn.Columns(7).Index).Value, String)) Then
                If DirectCast(row.Cells(DatalistMtkn.Columns(1).Index).Value, String) = "preloader" Then
                    mediaset.emiserver = False
                    handlemtk.preloaderemi = File.ReadAllBytes(DirectCast(row.Cells(DatalistMtkn.Columns(7).Index).Value, String))
                    foundpartition = True
                End If
                partitionaddr.partaddr.Add(New partitionaddr(DirectCast(row.Cells(DatalistMtkn.Columns(1).Index).Value, String), DirectCast(row.Cells(DatalistMtkn.Columns(2).Index).Value, String), DirectCast(row.Cells(DatalistMtkn.Columns(3).Index).Value, String), DirectCast(row.Cells(DatalistMtkn.Columns(4).Index).Value, String), DirectCast(row.Cells(DatalistMtkn.Columns(7).Index).Value, String)))
                If Not foundpartition Then
                    mediaset.emiserver = True
                    handlemtk.preloaderemi = Nothing
                End If
            End If
        Next row
        If partitionaddr.partaddr.Count <= 0 Then
            XtraMessageBox.Show("No't Item partition Select !!!", Main.namesoftware, MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return
        End If
        ProcessMTK = "Erase Partition"
        mediaset.mode = mode.flash
        mediaset.cmd = flashmode.erase
        RichTextBox1.Clear()
        Mediatek_woker.RunWorkerAsync()
        Mediatek_woker.Dispose()
    End Sub

    Private Sub SimpleButton3_Click(sender As Object, e As EventArgs) Handles SimpleButton3.Click
        If all_woker.worker.IsBusy Then
            Return
        End If
        partitionaddr.partaddr = New List(Of partitionaddr)()
        Dim foundpartition As Boolean = False
        For Each row As DataGridViewRow In DatalistMtkn.Rows
            If DirectCast(row.Cells(0).Value, Boolean) = True AndAlso File.Exists(DirectCast(row.Cells(DatalistMtkn.Columns(7).Index).Value, String)) Then
                If DirectCast(row.Cells(DatalistMtkn.Columns(1).Index).Value, String) = "preloader" Then
                    mediaset.emiserver = False
                    handlemtk.preloaderemi = File.ReadAllBytes(DirectCast(row.Cells(DatalistMtkn.Columns(7).Index).Value, String))
                    foundpartition = True
                End If
                partitionaddr.partaddr.Add(New partitionaddr(DirectCast(row.Cells(DatalistMtkn.Columns(1).Index).Value, String), DirectCast(row.Cells(DatalistMtkn.Columns(2).Index).Value, String), DirectCast(row.Cells(DatalistMtkn.Columns(3).Index).Value, String), DirectCast(row.Cells(DatalistMtkn.Columns(4).Index).Value, String), DirectCast(row.Cells(DatalistMtkn.Columns(7).Index).Value, String)))
                If Not foundpartition Then
                    mediaset.emiserver = True
                    handlemtk.preloaderemi = Nothing
                End If
            End If
        Next row
        If partitionaddr.partaddr.Count <= 0 Then
            XtraMessageBox.Show("No't Item partition Select !!!", Main.namesoftware, MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return
        End If
        ProcessMTK = "Write Parition"
        mediaset.mode = mode.flash
        mediaset.cmd = flashmode.write
        RichTextBox1.Clear()
        Mediatek_woker.RunWorkerAsync()
        Mediatek_woker.Dispose()
    End Sub

    Private Sub Rd_rpmbkey_CheckedChanged(sender As Object, e As EventArgs) Handles Rd_rpmbkey.CheckedChanged
        If Rd_rpmbkey.Checked Then
            ProcessMTK = DirectCast(sender, CheckEdit).Text
            Rd_info.Checked = False
            Rd_efsbak.Checked = False
            Rd_efsformat.Checked = False
            Rd_efswrite.Checked = False
            Rd_imei.Checked = False
            Rd_rpmbformat.Checked = False
            Rd_rpmbread.Checked = False
            Rd_rpmbwrite.Checked = False
            Rd_redstate.Checked = False
            Rd_verity.Checked = False
            Rd_unlock.Checked = False
            Rd_lock.Checked = False
            Rd_rpmbkey.Checked = True
            Rd_readcreat.Checked = False
            Rd_writecrt.Checked = False
        Else
            Rd_rpmbkey.Checked = False
        End If
    End Sub

    Private Sub ATWoker_DoWork(sender As Object, e As DoWorkEventArgs) Handles ATWoker.DoWork
        Main.Watch.Reset()
        Main.Watch.Start()
        all_woker.thread(ATWoker, e)
        mediaset.useserver = Da_Server.Checked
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
                    RichLog.RichLogs(ProcessMTK, Color.DeepSkyBlue, True, True)
                    ProcessLog("Waiting for device...")
                    RichLogs("Waiting for device...", Color.White)
                    If usbstate.finderusb(New List(Of String)() From {"mediatek"}, "mediatek") Then
                        RichLogs($"{usbstate.portcom}", Color.GreenYellow, True, True)
                        RichLogs(" ⦁ USB Devices : ", Color.White)
                        RichLogs($" {usbstate.usbFriendly}", Color.DeepSkyBlue, True, True)
                        RichLogs(" ⦁ USB Id : ", Color.White)
                        RichLogs($" {usbstate.hardwareId}", Color.DeepSkyBlue, True, True)
                        Samsung_MTP.IMEIAT(usbstate.portcom)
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

    Private Sub CK_FlashMode_CheckedChanged(sender As Object, e As EventArgs) Handles CK_FlashMode.CheckedChanged
        If CK_FlashMode.Checked Then
            CK_FlashMode.Checked = True
            Ck_ATMode.Checked = False
            CK_VivoRPMB.Checked = False
        Else
            CK_FlashMode.Checked = False
        End If
    End Sub

    Private Sub CK_VivoRPMB_CheckedChanged(sender As Object, e As EventArgs) Handles CK_VivoRPMB.CheckedChanged
        If CK_VivoRPMB.Checked Then
            CK_FlashMode.Checked = False
            Ck_ATMode.Checked = False
            CK_VivoRPMB.Checked = True
        Else
            CK_VivoRPMB.Checked = False
        End If
    End Sub

    Private Sub Ck_ATMode_CheckedChanged(sender As Object, e As EventArgs) Handles Ck_ATMode.CheckedChanged
        If Ck_ATMode.Checked Then
            CK_FlashMode.Checked = False
            Ck_ATMode.Checked = True
            CK_VivoRPMB.Checked = False
        Else
            Ck_ATMode.Checked = False
        End If
    End Sub

    Private Sub Rd_readcreat_CheckedChanged(sender As Object, e As EventArgs) Handles Rd_readcreat.CheckedChanged
        If Rd_readcreat.Checked Then
            ProcessMTK = DirectCast(sender, CheckEdit).Text
            Rd_info.Checked = False
            Rd_efsbak.Checked = False
            Rd_efsformat.Checked = False
            Rd_efswrite.Checked = False
            Rd_imei.Checked = False
            Rd_rpmbformat.Checked = False
            Rd_rpmbread.Checked = False
            Rd_rpmbwrite.Checked = False
            Rd_redstate.Checked = False
            Rd_verity.Checked = False
            Rd_unlock.Checked = False
            Rd_lock.Checked = False
            Rd_rpmbkey.Checked = False
            Rd_readcreat.Checked = True
            Rd_writecrt.Checked = False
        Else
            Rd_readcreat.Checked = False
        End If
    End Sub

    Private Sub Rd_writecrt_CheckedChanged(sender As Object, e As EventArgs) Handles Rd_writecrt.CheckedChanged
        If Rd_writecrt.Checked Then
            ProcessMTK = DirectCast(sender, CheckEdit).Text
            Rd_info.Checked = False
            Rd_efsbak.Checked = False
            Rd_efsformat.Checked = False
            Rd_efswrite.Checked = False
            Rd_imei.Checked = False
            Rd_rpmbformat.Checked = False
            Rd_rpmbread.Checked = False
            Rd_rpmbwrite.Checked = False
            Rd_redstate.Checked = False
            Rd_verity.Checked = False
            Rd_unlock.Checked = False
            Rd_lock.Checked = False
            Rd_rpmbkey.Checked = False
            Rd_readcreat.Checked = False
            Rd_writecrt.Checked = True
        Else
            Rd_writecrt.Checked = False
        End If
    End Sub
End Class
