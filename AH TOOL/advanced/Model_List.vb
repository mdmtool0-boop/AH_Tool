Imports System.IO
Imports DevExpress.XtraEditors

Public Class Model_List
    Public Shared Sub Buttonlist_Qualcomm(brand As String, ControlButton As PanelControl, buttons As List(Of User_List.ButtonInfoType))
        ControlButton.Controls.Clear()
        Dim num = 4
        Dim data = String.Empty
        For Each info As User_List.ButtonInfoType In buttons
            If info.Devices.Contains(brand) Then
                data = info.M1.ToString() & vbLf + info.M2.ToString() & vbLf + info.M3.ToString() & vbLf + info.M4.ToString() & vbLf + info.M5.ToString() & vbLf + info.M6.ToString() & vbLf + info.M7.ToString() & vbLf + info.M8.ToString & vbLf + info.M9.ToString() & vbLf + info.M10
            End If
        Next
        Using stringReader As StringReader = New StringReader(data)
            While stringReader.Peek() <> -1
                Dim text As String = stringReader.ReadLine()
                If Not Equals(text, String.Empty) Then
                    Dim Simplebutton As New SimpleButton()
                    Simplebutton.Appearance.Font = New Font("Tahoma", 8.25F)
                    Simplebutton.Appearance.Options.UseFont = True
                    Simplebutton.Appearance.ForeColor = Color.White
                    Simplebutton.Appearance.Options.UseFont = True
                    Simplebutton.Appearance.Options.UseForeColor = True
                    Simplebutton.AllowFocus = False
                    Dim logos As Boolean = False
                    If Equals(text, "Format Data") Then
                        Simplebutton.ImageOptions.Image = My.Resources.reload
                        logos = True
                    End If
                    If Equals(text, "Format data") Then
                        Simplebutton.ImageOptions.Image = My.Resources.reload
                        logos = True
                    End If
                    If Equals(text, "Reset FRP") Then
                        Simplebutton.ImageOptions.Image = My.Resources.google
                        logos = True
                    End If
                    If Equals(text, "Reset FRP 2") Then
                        Simplebutton.ImageOptions.Image = My.Resources.google
                        logos = True
                    End If
                    If Equals(text, "Reset EFS") Then
                        Simplebutton.ImageOptions.Image = My.Resources.clear_format
                        logos = True
                    End If
                    If Equals(text, "Reset EFS 2") Then
                        Simplebutton.ImageOptions.Image = My.Resources.clear_format
                        logos = True
                    End If
                    If Equals(text, "Reset EFS - Oxygen") Then
                        Simplebutton.ImageOptions.Image = My.Resources.clear_format
                        logos = True
                    End If
                    If Equals(text, "Safe Format") Then
                        Simplebutton.ImageOptions.Image = My.Resources.document
                        logos = True
                    End If
                    If Equals(text, "Safe Format 1") Then
                        Simplebutton.ImageOptions.Image = My.Resources.document
                        logos = True
                    End If
                    If Equals(text, "Safe Format 2") Then
                        Simplebutton.ImageOptions.Image = My.Resources.document
                        logos = True
                    End If
                    If Equals(text, "Relock Bootloader") Then
                        Simplebutton.ImageOptions.Image = My.Resources.locked
                        logos = True
                    End If
                    If Equals(text, "Unlock Bootloader") Then
                        Simplebutton.ImageOptions.Image = My.Resources.unlock
                        logos = True
                    End If
                    If Equals(text, "Decrypt Token") Then
                        Simplebutton.ImageOptions.Image = My.Resources.shield
                        logos = True
                    End If
                    If Equals(text, "Remove Demo") Then
                        Simplebutton.ImageOptions.Image = My.Resources.face_recognition
                        logos = True
                    End If
                    If logos = False Then
                        Simplebutton.ImageOptions.Image = My.Resources.locked_folder
                        logos = True
                    End If
                    Simplebutton.ImageOptions.ImageToTextAlignment = ImageAlignToText.LeftCenter
                    Simplebutton.Location = New Point(1, num)
                    Simplebutton.ShowFocusRectangle = DevExpress.Utils.DefaultBoolean.[False]
                    Simplebutton.Text = text
                    ControlButton.Controls.Add(Simplebutton)
                    Simplebutton.Size = New Size(ControlButton.Size.Width - 3, 32)
                    Simplebutton.Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right
                    num += 35
                    AddHandler Simplebutton.Click, AddressOf Main.Menu_QC.QC_Unlock_Univ
                End If
            End While
        End Using
    End Sub
    Public Shared Sub Buttonlist_Meta(ControlButton As PanelControl)
        ControlButton.Controls.Clear()
        Dim num = 4
        Dim data = SelectmetaKey(User_List.Brand)
        Using stringReader As StringReader = New StringReader(data)
            While stringReader.Peek() <> -1
                Dim text As String = stringReader.ReadLine()
                If Not Equals(text, String.Empty) Then
                    Dim Simplebutton As New SimpleButton()
                    Simplebutton.Appearance.Font = New Font("Tahoma", 8.25F)
                    Simplebutton.Appearance.Options.UseFont = True
                    Simplebutton.Appearance.ForeColor = Color.White
                    Simplebutton.Appearance.Options.UseFont = True
                    Simplebutton.Appearance.Options.UseForeColor = True
                    Simplebutton.AllowFocus = False
                    Dim logos As Boolean = False
                    If Equals(text, "Read Info") Then
                        Simplebutton.ImageOptions.Image = My.Resources.information
                        logos = True
                    End If
                    If Equals(text, "Format Data") Then
                        Simplebutton.ImageOptions.Image = My.Resources.reload
                        logos = True
                    End If
                    If Equals(text, "Format Userdata") Then
                        Simplebutton.ImageOptions.Image = My.Resources.reload
                        logos = True
                    End If
                    If Equals(text, "Factory Reset [NEW]") Then
                        Simplebutton.ImageOptions.Image = My.Resources.reload
                        logos = True
                    End If
                    If Equals(text, "Factory Reset") Then
                        Simplebutton.ImageOptions.Image = My.Resources.reload
                        logos = True
                    End If
                    If Equals(text, "Reset FRP") Then
                        Simplebutton.ImageOptions.Image = My.Resources.google
                        logos = True
                    End If
                    If Equals(text, "Reset FRP [NEW]") Then
                        Simplebutton.ImageOptions.Image = My.Resources.google
                        logos = True
                    End If
                    If logos = False Then
                        Simplebutton.ImageOptions.Image = My.Resources.shield
                        logos = True
                    End If
                    Simplebutton.ImageOptions.ImageToTextAlignment = ImageAlignToText.LeftCenter
                    Simplebutton.Location = New Point(1, num)
                    Simplebutton.ShowFocusRectangle = DevExpress.Utils.DefaultBoolean.[False]
                    Simplebutton.Text = text
                    ControlButton.Controls.Add(Simplebutton)
                    Simplebutton.Size = New Size(ControlButton.Size.Width - 3, 32)
                    Simplebutton.Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right
                    num += 35
                    AddHandler Simplebutton.Click, AddressOf Main.Menu_Mtk.Meta_Unlock
                End If
            End While
        End Using
    End Sub
    Public Shared Sub Buttonlist_Xiaomi(ControlButton As PanelControl)
        ControlButton.Controls.Clear()
        Dim num = 4
        Dim data = "Read Info" & vbLf + "Format Data" & vbLf + "Reset FRP" & vbLf + "Remove Micloud [ MIUI,HyperOS ]" & vbLf + "Remove Micloud Disable[ MIUI,HyperOS ]" & vbLf + "Enable Micloud Account"
        Using stringReader As StringReader = New StringReader(data)
            While stringReader.Peek() <> -1
                Dim text As String = stringReader.ReadLine()
                If Not Equals(text, String.Empty) Then
                    Dim Simplebutton As New SimpleButton()
                    Simplebutton.Appearance.Font = New Font("Tahoma", 8.25F)
                    Simplebutton.Appearance.Options.UseFont = True
                    Simplebutton.Appearance.ForeColor = Color.White
                    Simplebutton.Appearance.Options.UseFont = True
                    Simplebutton.Appearance.Options.UseForeColor = True
                    Simplebutton.AllowFocus = False
                    Dim logos As Boolean = False
                    If Equals(text, "Read Info") Then
                        Simplebutton.ImageOptions.Image = My.Resources.information
                        logos = True
                    End If
                    If Equals(text, "Format Data") Then
                        Simplebutton.ImageOptions.Image = My.Resources.reload
                        logos = True
                    End If
                    If Equals(text, "Reset FRP") Then
                        Simplebutton.ImageOptions.Image = My.Resources.google
                        logos = True
                    End If
                    If Equals(text, "Remove Micloud [ MIUI,HyperOS ]") Then
                        Simplebutton.ImageOptions.Image = My.Resources.xiaomi
                        logos = True
                    End If
                    If Equals(text, "Remove Micloud Disable[ MIUI,HyperOS ]") Then
                        Simplebutton.ImageOptions.Image = My.Resources.xiaomi
                        logos = True
                    End If
                    If Equals(text, "Enable Micloud Account") Then
                        Simplebutton.ImageOptions.Image = My.Resources.xiaomi
                        logos = True
                    End If
                    If Equals(text, "Formating EFS") Then
                        Simplebutton.ImageOptions.Image = My.Resources.xiaomi
                        logos = True
                    End If
                    If logos = False Then
                        Simplebutton.ImageOptions.Image = My.Resources.locked_folder
                        logos = True
                    End If
                    Simplebutton.ImageOptions.ImageToTextAlignment = ImageAlignToText.LeftCenter
                    Simplebutton.Location = New Point(1, num)
                    Simplebutton.ShowFocusRectangle = DevExpress.Utils.DefaultBoolean.[False]
                    Simplebutton.Text = text
                    ControlButton.Controls.Add(Simplebutton)
                    Simplebutton.Size = New Size(ControlButton.Size.Width - 3, 32)
                    Simplebutton.Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right
                    num += 35
                    AddHandler Simplebutton.Click, AddressOf Main.Menu_QC.QC_Unlock
                End If
            End While
        End Using
    End Sub
    Public Shared Sub Buttonlist_fb(brand As String, ControlButton As PanelControl)
        ControlButton.Controls.Clear()
        Dim num = 4
        Dim data = String.Empty
        data = Selectfastbootkey(brand)
        If data Is Nothing Then
            Return
        End If
        Using stringReader As StringReader = New StringReader(data)
            While stringReader.Peek() <> -1
                Dim text As String = stringReader.ReadLine()
                If Not Equals(text, String.Empty) Then
                    Dim Simplebutton As New SimpleButton()
                    Simplebutton.Appearance.Font = New Font("Tahoma", 8.25F)
                    Simplebutton.Appearance.Options.UseFont = True
                    Simplebutton.Appearance.ForeColor = Color.White
                    Simplebutton.Appearance.Options.UseFont = True
                    Simplebutton.Appearance.Options.UseForeColor = True
                    Simplebutton.AllowFocus = False
                    Dim logos As Boolean = False
                    If Equals(text, "Read Info") Then
                        Simplebutton.ImageOptions.Image = My.Resources.information
                        logos = True
                    End If
                    If Equals(text, "Reset FRP") Then
                        Simplebutton.ImageOptions.Image = My.Resources.google
                        logos = True
                    End If
                    If Equals(text, "Reset FRP (UBL Only)") Then
                        Simplebutton.ImageOptions.Image = My.Resources.google
                        logos = True
                    End If
                    If Equals(text, "Format Data") Then
                        Simplebutton.ImageOptions.Image = My.Resources.clear_format
                        logos = True
                    End If
                    If Equals(text, "Format Data (UBL Only)") Then
                        Simplebutton.ImageOptions.Image = My.Resources.clear_format
                        logos = True
                    End If
                    If Equals(text, "Format Micloud (UBL Only)") Then
                        Simplebutton.ImageOptions.Image = My.Resources.xiaomi
                        logos = True
                    End If
                    If Equals(text, "Unlock Bootloader") Then
                        Simplebutton.ImageOptions.Image = My.Resources.unlock
                        logos = True
                    End If
                    If Equals(text, "Lock bootloader") Then
                        Simplebutton.ImageOptions.Image = My.Resources.locked
                        logos = True
                    End If
                    If Equals(text, "Instan Unlock bootloader") Then
                        Simplebutton.ImageOptions.Image = My.Resources.unlock
                        logos = True
                    End If
                    If Equals(text, "Format EFS") Then
                        Simplebutton.ImageOptions.Image = My.Resources.close
                        logos = True
                    End If
                    If Equals(text, "Fix SoftBrix") Then
                        Simplebutton.ImageOptions.Image = My.Resources.warning
                        logos = True
                    End If
                    If Equals(text, "Reboot Normal") Then
                        Simplebutton.ImageOptions.Image = My.Resources.reload
                        logos = True
                    End If
                    If Equals(text, "Reboot EDL") Then
                        Simplebutton.ImageOptions.Image = My.Resources.reload
                        logos = True
                    End If
                    If Equals(text, "Enable ADB") Then
                        Simplebutton.ImageOptions.Image = My.Resources.flash
                        logos = True
                    End If
                    If logos = False Then
                        Simplebutton.ImageOptions.Image = My.Resources.shield
                        logos = True
                    End If
                    Simplebutton.ImageOptions.ImageToTextAlignment = ImageAlignToText.LeftCenter
                    Simplebutton.Location = New Point(1, num)
                    Simplebutton.ShowFocusRectangle = DevExpress.Utils.DefaultBoolean.[False]
                    Simplebutton.Text = text
                    ControlButton.Controls.Add(Simplebutton)
                    Simplebutton.Size = New Size(ControlButton.Size.Width - 3, 32)
                    Simplebutton.Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right
                    num += 35
                    If User_List.Soc = "QCM" Then
                        AddHandler Simplebutton.Click, AddressOf Main.Menu_QC.fasboot_Unlock
                    ElseIf User_List.Soc = "MTK" Then
                        AddHandler Simplebutton.Click, AddressOf Main.Menu_Mtk.fasboot_Unlock
                    End If
                End If
            End While
        End Using
    End Sub
    Public Shared Sub Buttonlist_odin(ControlButton As PanelControl)
        ControlButton.Controls.Clear()
        Dim num = 4
        Dim data = String.Empty
        If User_List.Soc = "QCOLD" Then
            data = "Read Info" & vbLf + "Reset FRP" & vbLf + "Fix Softbrick" & vbLf + "Download To Normal"
        End If
        If User_List.Soc = "MTK" Then
            data = "Read Info" & vbLf + "Reset FRP 2024" & vbLf + "Fix Softbrick" & vbLf + "Download To Normal"
        End If
        If User_List.Soc = "Exynos" Then
            data = "Read Info" & vbLf + "Reset FRP" & vbLf + "Fix Softbrick" & vbLf + "Download To Normal"
        End If
        If User_List.Soc = "Exynos2" Then
            data = "Read Info" & vbLf + "Fix Softbrick" & vbLf + "Download To Normal"
        End If
        If User_List.Soc = "QCM" Then
            data = "Read Info" & vbLf + "Fix Softbrick" & vbLf + "Download To Normal"
        End If
        If data Is Nothing Then
            Return
        End If
        Using stringReader As StringReader = New StringReader(data)
            While stringReader.Peek() <> -1
                Dim text As String = stringReader.ReadLine()
                If Not Equals(text, String.Empty) Then
                    Dim Simplebutton As New SimpleButton()
                    Simplebutton.Appearance.Font = New Font("Tahoma", 8.25F)
                    Simplebutton.Appearance.Options.UseFont = True
                    Simplebutton.Appearance.ForeColor = Color.White
                    Simplebutton.Appearance.Options.UseFont = True
                    Simplebutton.Appearance.Options.UseForeColor = True
                    Simplebutton.AllowFocus = False
                    Dim logos As Boolean = False
                    If Equals(text, "Read Info") Then
                        Simplebutton.ImageOptions.Image = My.Resources.information
                        logos = True
                    End If
                    If Equals(text, "Reset FRP") Then
                        Simplebutton.ImageOptions.Image = My.Resources.google
                        logos = True
                    End If
                    If Equals(text, "Reset FRP 2025") Then
                        Simplebutton.ImageOptions.Image = My.Resources.google
                        logos = True
                    End If
                    If Equals(text, "Fix Softbrick") Then
                        Simplebutton.ImageOptions.Image = My.Resources.warning
                        logos = True
                    End If
                    If logos = False Then
                        Simplebutton.ImageOptions.Image = My.Resources.reload
                        logos = True
                    End If
                    Simplebutton.ImageOptions.ImageToTextAlignment = ImageAlignToText.LeftCenter
                    Simplebutton.Location = New Point(1, num)
                    Simplebutton.ShowFocusRectangle = DevExpress.Utils.DefaultBoolean.[False]
                    Simplebutton.Text = text
                    ControlButton.Controls.Add(Simplebutton)
                    Simplebutton.Size = New Size(ControlButton.Size.Width - 3, 32)
                    Simplebutton.Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right
                    num += 35
                    AddHandler Simplebutton.Click, AddressOf Main.Menu_odin.Odin_Unlock
                End If
            End While
        End Using
    End Sub
    Public Shared Sub Buttonlist_Adb(brand As String, ControlButton As PanelControl)
        ControlButton.Controls.Clear()
        Dim num = 4
        Dim data = String.Empty
        data = Selectadbkey(brand)
        If data Is Nothing Then
            Return
        End If
        Using stringReader As StringReader = New StringReader(data)
            While stringReader.Peek() <> -1
                Dim text As String = stringReader.ReadLine()
                If Not Equals(text, String.Empty) Then
                    Dim Simplebutton As New SimpleButton()
                    Simplebutton.Appearance.Font = New Font("Tahoma", 8.25F)
                    Simplebutton.Appearance.Options.UseFont = True
                    Simplebutton.Appearance.ForeColor = Color.White
                    Simplebutton.Appearance.Options.UseFont = True
                    Simplebutton.Appearance.Options.UseForeColor = True
                    Simplebutton.AllowFocus = False
                    Dim logos As Boolean = False
                    If Equals(text, "Read Info") Then
                        Simplebutton.ImageOptions.Image = My.Resources.information
                        logos = True
                    End If
                    If Equals(text, "Reset FRP") Then
                        Simplebutton.ImageOptions.Image = My.Resources.google
                        logos = True
                    End If
                    If Equals(text, "Reset FRP - Sideload") Then
                        Simplebutton.ImageOptions.Image = My.Resources.google
                        logos = True
                    End If
                    If Equals(text, "Format Data - Sideload") Then
                        Simplebutton.ImageOptions.Image = My.Resources.clear_format
                        logos = True
                    End If
                    If Equals(text, "Disable OTA") Then
                        Simplebutton.ImageOptions.Image = My.Resources.updated
                        logos = True
                    End If
                    If Equals(text, "Bypass Mi Account - ADB") Then
                        Simplebutton.ImageOptions.Image = My.Resources.xiaomi
                        logos = True
                    End If
                    If Equals(text, "Disable Mi Account - ADB") Then
                        Simplebutton.ImageOptions.Image = My.Resources.xiaomi
                        logos = True
                    End If
                    If Equals(text, "Remove MDM (O-Guard)") Then
                        Simplebutton.ImageOptions.Image = My.Resources.shield
                        logos = True
                    End If
                    If Equals(text, "Remove Demo") Then
                        Simplebutton.ImageOptions.Image = My.Resources.face_recognition
                        logos = True
                    End If
                    If Equals(text, "Oppo Swith Carrier Mode") Then
                        Simplebutton.ImageOptions.Image = My.Resources.warning
                        logos = True
                    End If
                    If logos = False Then
                        Simplebutton.ImageOptions.Image = My.Resources.shield
                        logos = True
                    End If
                    Simplebutton.ImageOptions.ImageToTextAlignment = ImageAlignToText.LeftCenter
                    Simplebutton.Location = New Point(1, num)
                    Simplebutton.ShowFocusRectangle = DevExpress.Utils.DefaultBoolean.[False]
                    Simplebutton.Text = text
                    ControlButton.Controls.Add(Simplebutton)
                    Simplebutton.Size = New Size(ControlButton.Size.Width - 3, 32)
                    Simplebutton.Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right
                    num += 35
                    AddHandler Simplebutton.Click, AddressOf Android_Process.adb_Unlock
                End If
            End While
        End Using
    End Sub
    Public Shared Sub Buttonlist_Mediatek(brand As String, ControlButton As PanelControl, buttons As List(Of User_List.ButtonInfoType), data As String)
        ControlButton.Controls.Clear()
        Dim num = 4
        If data Is Nothing Then
            Return
        End If
        Using stringReader As StringReader = New StringReader(data)
            While stringReader.Peek() <> -1
                Dim text As String = stringReader.ReadLine()
                If Not Equals(text, String.Empty) Then
                    Dim Simplebutton As New SimpleButton()
                    Simplebutton.Appearance.Font = New Font("Tahoma", 8.25F)
                    Simplebutton.Appearance.Options.UseFont = True
                    Simplebutton.Appearance.ForeColor = Color.White
                    Simplebutton.Appearance.Options.UseFont = True
                    Simplebutton.Appearance.Options.UseForeColor = True
                    Simplebutton.AllowFocus = False
                    Dim logos As Boolean = False
                    If Equals(text, "Read Info") Then
                        Simplebutton.ImageOptions.Image = My.Resources.information
                        logos = True
                    End If
                    If Equals(text, "Format Data") Then
                        Simplebutton.ImageOptions.Image = My.Resources.reload
                        logos = True
                    End If
                    If Equals(text, "Reset FRP") Then
                        Simplebutton.ImageOptions.Image = My.Resources.google
                        logos = True
                    End If
                    If Equals(text, "Format FRP") Then
                        Simplebutton.ImageOptions.Image = My.Resources.google
                        logos = True
                    End If
                    If Equals(text, "Reset Micloud") Then
                        Simplebutton.ImageOptions.Image = My.Resources.xiaomi
                        logos = True
                    End If
                    If Equals(text, "Disable Micloud") Then
                        Simplebutton.ImageOptions.Image = My.Resources.xiaomi
                        logos = True
                    End If
                    If Equals(text, "Safe Format") Then
                        Simplebutton.ImageOptions.Image = My.Resources.document
                        logos = True
                    End If
                    If Equals(text, "Safe Format 1") Then
                        Simplebutton.ImageOptions.Image = My.Resources.document
                        logos = True
                    End If
                    If Equals(text, "Safe Format 2") Then
                        Simplebutton.ImageOptions.Image = My.Resources.document
                        logos = True
                    End If
                    If Equals(text, "Remove Demo") Then
                        Simplebutton.ImageOptions.Image = My.Resources.face_recognition
                        logos = True
                    End If
                    If Equals(text, "Fix DL Image Error") Then
                        Simplebutton.ImageOptions.Image = My.Resources.warning
                        logos = True
                    End If
                    If Equals(text, "Flash Eng Preloader") Then
                        Simplebutton.ImageOptions.Image = My.Resources.flash
                        logos = True
                    End If
                    If Equals(text, "Reset Huawei ID") Then
                        Simplebutton.ImageOptions.Image = My.Resources.huawei
                        logos = True
                    End If
                    If logos = False Then
                        Simplebutton.ImageOptions.Image = My.Resources.shield
                        logos = True
                    End If
                    Simplebutton.ImageOptions.ImageToTextAlignment = ImageAlignToText.LeftCenter
                    Simplebutton.Location = New Point(1, num)
                    Simplebutton.ShowFocusRectangle = DevExpress.Utils.DefaultBoolean.[False]
                    Simplebutton.Text = text
                    ControlButton.Controls.Add(Simplebutton)
                    Simplebutton.Size = New Size(ControlButton.Size.Width - 3, 32)
                    Simplebutton.Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right
                    num += 35
                    AddHandler Simplebutton.Click, AddressOf Main.Menu_Mtk.Mtk_Unlock
                End If
            End While
        End Using
    End Sub
    Public Shared Function Selectadbkey(text As String) As String
        If text = "OPPO" Then
            Return "Read Info" & vbLf + "Reset FRP" & vbLf + "Disable OTA" & vbLf + "Remove MDM (O-Guard)" & vbLf + "Oppo Swith Carrier Mode"
        End If
        If text = "ONE PLUS" Then
            Return "Read Info" & vbLf + "Reset FRP" & vbLf + "Disable OTA" & vbLf + "Remove MDM (O-Guard)" & vbLf + "Oppo Swith Carrier Mode"
        End If
        If text = "REALME" Then
            Return "Read Info" & vbLf + "Reset FRP" & vbLf + "Disable OTA" & vbLf + "Remove MDM (O-Guard)" & vbLf + "Oppo Swith Carrier Mode"
        End If
        If text = "VIVO" Then
            Return "Read Info" & vbLf + "Reset FRP" & vbLf + "Disable OTA" & vbLf + "Disable Daemon Service" & vbLf + "Remove Demo"
        End If
        If text = "INFINIX" Then
            Return "Read Info" & vbLf + "Reset FRP" & vbLf + "Disable OTA" & vbLf + "Remove Security Plugin" & vbLf + "Remove Payjoy"
        End If
        If text = "TECNO" Then
            Return "Read Info" & vbLf + "Reset FRP" & vbLf + "Disable OTA" & vbLf + "Remove Security Plugin" & vbLf + "Remove Payjoy"
        End If
        If text = "ITEL" Then
            Return "Read Info" & vbLf + "Reset FRP" & vbLf + "Disable OTA" & vbLf + "Remove Security Plugin" & vbLf + "Remove Payjoy"
        End If
        If text = "SAMSUNG" Then
            Return "Read Info" & vbLf + "Reset FRP" & vbLf + "Disable OTA" & vbLf + "Remove Screen Lock" & vbLf + "Disable Sytem UI" & vbLf + "Remove Samsung Account NEW" & vbLf + "Remove Samsung Account Save Data" & vbLf + "Remove Samsung Account Lost Data" & vbLf + "Reboot Download Mode"
        End If
        If text = "HUAWEI" Then
            Return "Read Info" & vbLf + "Reset FRP" & vbLf + "Disable OTA" & vbLf + "Reset Huawei ID"
        End If
        If text = "XIAOMI" Then
            Return "Read Info" & vbLf + "Reset FRP - Sideload" & vbLf + "Format Data - Sideload" & vbLf + "Disable OTA" & vbLf + "Disable Mi Account - ADB" & vbLf + "Bypass Mi Account - ADB"
        End If
        Return "Read Info" & vbLf + "Reset FRP"
    End Function
    Public Shared Function Selectfastbootkey(text As String) As String
        If text = "XIAOMI" Then
            If User_List.Soc = "MTK" Then
                Return "Read Info" & vbLf + "Format Data (UBL Only)" & vbLf + "Reset FRP (UBL Only)" & vbLf + "Format Micloud (UBL Only)" & vbLf + "Instan Unlock bootloader" & vbLf + "Fix SoftBrix" & vbLf + "Reboot Normal"
            Else
                Return "Read Info" & vbLf + "Format Data (UBL Only)" & vbLf + "Reset FRP (UBL Only)" & vbLf + "Format Micloud (UBL Only)" & vbLf + "Reboot EDL" & vbLf + "Instan Unlock bootloader" & vbLf + "Fix SoftBrix" & vbLf + "Reboot Normal"
            End If
        End If
        If text = "HUAWEI" Then
            Return "Read Info" & vbLf + "Format Data" & vbLf + "Reset FRP" & vbLf + "Reset Huawei ID" & vbLf + "Reboot Normal"
        End If
        If text = "ASUS" Then
            Return "Read Info" & vbLf + "Format Data" & vbLf + "Reset FRP" & vbLf + "Enable ADB" & vbLf + "Fix SoftBrix" & vbLf + "Reboot Normal"
        End If
        If text = "VIVO" Then
            Return "Read Info" & vbLf + "Format Data" & vbLf + "Reset FRP" & vbLf + "Format EFS" & vbLf + "Unlock Bootloader" & vbLf + "Lock bootloader" & vbLf + "Reboot Normal"
        End If
        If text = "OPPO" Then
            Return "Read Info" & vbLf + "Format Data" & vbLf + "Reset FRP" & vbLf + "Format EFS" & vbLf + "Unlock Bootloader" & vbLf + "Lock bootloader" & vbLf + "Reboot Normal"
        End If
        Return "Read Info" & vbLf + "Format Data" & vbLf + "Reset FRP" & vbLf + "Fix SoftBrix" & vbLf + "Reboot Normal"
    End Function
    Public Shared Function SelectmetaKey(text As String) As String
        If text = "VIVO" Then
            Return "Read Info" & vbLf + "Format Data 1" & vbLf + "Format Data 2" & vbLf + "Reset FRP" & vbLf + "Remove Demo" & vbLf + "Safe Format 1" & vbLf + "Safe Format 2"
        End If
        If text = "OPPO" Then
            Return "Read Info" & vbLf + "Format Userdata" & vbLf + "Reset FRP" & vbLf + "Safe Format 1" & vbLf + "Safe Format 2" & vbLf + "Remove Demo"
        End If
        If text = "ITEL" Then
            Return "Read Info" & vbLf + "Format Userdata [OLD]" & vbLf + "Reset FRP [OLD]" & vbLf + "Transsion Factory Reset" & vbLf + "Transsion Reset FRP" & vbLf + "Transsion Remove Payjoy" & vbLf + "Remove Security Plugin [Beta]" & vbLf + "Transsion Enable ADB" & vbLf + "Transsion Disable ADB"
        End If
        If text = "INFINIX" Then
            Return "Read Info" & vbLf + "Format Userdata [OLD]" & vbLf + "Reset FRP [OLD]" & vbLf + "Transsion Factory Reset" & vbLf + "Transsion Reset FRP" & vbLf + "Transsion Remove Payjoy" & vbLf + "Remove Security Plugin [Beta]" & vbLf + "Transsion Enable ADB" & vbLf + "Transsion Disable ADB"
        End If
        If text = "TECNO" Then
            Return "Read Info" & vbLf + "Format Userdata [OLD]" & vbLf + "Reset FRP [OLD]" & vbLf + "Transsion Factory Reset" & vbLf + "Transsion Reset FRP" & vbLf + "Transsion Remove Payjoy" & vbLf + "Remove Security Plugin [Beta]" & vbLf + "Transsion Enable ADB" & vbLf + "Transsion Disable ADB"
        End If
        Return "Read Info" & vbLf + "Factory Reset" & vbLf + "Reset FRP" & vbLf + "Safe Format 1" & vbLf + "Safe Format 2"
    End Function
    Public Shared Function SelectKey(text As String) As String
        If text = "VIVO" Then
            Return "Read Info" & vbLf + "Format Data" & vbLf + "Reset FRP" & vbLf + "Remove Demo" & vbLf + "Safe Format 1" & vbLf + "Safe Format 2"
        End If
        If text = "OPPO" Then
            Return "Read Info" & vbLf + "Format Data" & vbLf + "Reset FRP" & vbLf + "Safe Format 1" & vbLf + "Safe Format 2" & vbLf + "Remove Demo" & vbLf + "Reset Oppo ID"
        End If
        If text = "ITEL" Then
            Return "Read Info" & vbLf + "Format Data" & vbLf + "Reset FRP" & vbLf + "Safe Format 1" & vbLf + "Safe Format 2" & vbLf + "Remove Payjoy" & vbLf + "Remove Security Plugin"
        End If
        If text = "TECNO" Then
            Return "Read Info" & vbLf + "Format Data" & vbLf + "Reset FRP" & vbLf + "Safe Format 1" & vbLf + "Safe Format 2" & vbLf + "Remove Payjoy" & vbLf + "Remove Security Plugin"
        End If
        If text = "INFINIX" Then
            Return "Read Info" & vbLf + "Format Data" & vbLf + "Reset FRP" & vbLf + "Safe Format 1" & vbLf + "Safe Format 2" & vbLf + "Remove Payjoy" & vbLf + "Remove Security Plugin"
        End If
        If text = "XIAOMI" Then
            Return "Read Info" & vbLf + "Format Data" & vbLf + "Reset FRP" & vbLf + "Reset Micloud" & vbLf + "Disable Micloud" & vbLf + "Flash Eng Preloader"
        End If
        If text = "REALME" Then
            Return "Read Info" & vbLf + "Format Data" & vbLf + "Reset FRP" & vbLf + "Safe Format 1" & vbLf + "Safe Format 2" & vbLf + "Safe Format 2" & vbLf + "Remove Demos"
        End If
        If text = "HUAWEI" Then
            Return "Read Info" & vbLf + "Format Data" & vbLf + "Reset FRP" & vbLf + "Safe Format 1" & vbLf + "Safe Format 2" & vbLf + "Safe Format 2" & vbLf + "Reset Huawei ID"
        End If
        If text = "SAMSUNG" Then
            Return "Read Info" & vbLf + "Format Data" & vbLf + "Format FRP"
        End If
        Return "Read Info" & vbLf + "Format Data" & vbLf + "Format FRP" & vbLf + "Safe Format"
    End Function
End Class
