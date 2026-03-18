Imports System.Text
Imports AH_Tools.AH_Tools.usb
Imports AH_Tools.ColokToolUI
Public Class Form_Model
    Private Sub Form_Model_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Dim lv As New ListBox
        Cmb_brand.Properties.Items.Clear()
        User_Services.ComboListserver("brand.xml", lv, User_List.da_list)
        For kk = 0 To lv.Items.Count - 1
            Cmb_brand.Properties.Items.Add(lv.Items(kk))
        Next
        Cmb_brand.SelectedIndex = 0
    End Sub

    Private Sub Btn_Select_Click(sender As Object, e As EventArgs) Handles Btn_Select.Click
        User_Services.LoadAllPrices()
        For Each item As Object In List_Models.SelectedItems
            Dim list As User_List.Info = TryCast(item, User_List.Info)
            User_List.Devices = list.Devices
            User_List.Model = list.Models
            User_List.Platform = list.Platform.Replace(" - ", "")
            User_List.Soc = list.Soc
            User_List.Memory = list.Memory
            User_List.Patch = list.Patch
            User_List.EMI_server = list.EMI_server
        Next
        User_List.Brand = Cmb_brand.Text
        If User_List.Memory = "" Then
            User_List.Memory = "EMMC"
        End If
        If User_List.Soc = "MTK" Then
            Main.PNL_CELL.Controls.Clear()
            Main.PNL_CELL.Controls.Add(Main.Menu_Mtk)
            Main.Menu_Mtk.BringToFront()
            Main.Menu_Mtk.Dock = DockStyle.Fill
            Main.Menu_Mtk.Loadinglock()
            usbstate.ComboDeviceUsb = Main.Menu_Mtk.ComboDeviceUsb
        ElseIf User_List.Soc = "QCM" Then
            Main.PNL_CELL.Controls.Clear()
            Main.PNL_CELL.Controls.Add(Main.Menu_QC)
            Main.Menu_QC.BringToFront()
            Main.Menu_QC.Dock = DockStyle.Fill
            Main.Menu_QC.Loadinglock()
            Main.Menu_QC.Cmb_Type.SelectedItem = User_List.Memory
            If User_List.Memory = "UFS" Then
                Main.Menu_QC.Cmb_xml.SelectedItem = "Multi XML"
            Else
                Main.Menu_QC.Cmb_xml.SelectedItem = "Single XML"
            End If
            usbstate.ComboDeviceUsb = Main.Menu_QC.ComboDeviceUsb
        ElseIf User_List.Soc = "QCOLD" Then
            Main.PNL_CELL.Controls.Clear()
            Main.PNL_CELL.Controls.Add(Main.Menu_Sam)
            Main.Menu_Sam.BringToFront()
            Main.Menu_Sam.Dock = DockStyle.Fill
            Main.Menu_Sam.Loadinglock()
            usbstate.ComboDeviceUsb = Main.Menu_Sam.ComboDeviceUsb
        ElseIf User_List.Soc = "KIRIN" Then
            Main.PNL_CELL.Controls.Clear()
            Main.PNL_CELL.Controls.Add(Main.Menu_Kirin)
            Main.Menu_Kirin.BringToFront()
            Main.Menu_Kirin.Dock = DockStyle.Fill
            Main.Menu_Kirin.Loadinglock()
            usbstate.ComboDeviceUsb = Main.Menu_Kirin.ComboDeviceUsb
        ElseIf User_List.Soc = "SPD" Then
            Main.PNL_CELL.Controls.Clear()
            Main.PNL_CELL.Controls.Add(Main.Menu_SPD)
            Main.Menu_SPD.BringToFront()
            Main.Menu_SPD.Dock = DockStyle.Fill
            Main.Menu_SPD.Loadinglock()
            usbstate.ComboDeviceUsb = Main.Menu_SPD.ComboDeviceUsb
        ElseIf User_List.Soc = "Exynos" Then
            Main.PNL_CELL.Controls.Clear()
            Main.PNL_CELL.Controls.Add(Main.Menu_Sam)
            Main.Menu_Sam.BringToFront()
            Main.Menu_Sam.Dock = DockStyle.Fill
            Main.Menu_Sam.Loadinglock()
            usbstate.ComboDeviceUsb = Main.Menu_Sam.ComboDeviceUsb
        ElseIf User_List.Soc = "Exynos2" Then
            Main.PNL_CELL.Controls.Clear()
            Main.PNL_CELL.Controls.Add(Main.Menu_Sam)
            Main.Menu_Sam.BringToFront()
            Main.Menu_Sam.Dock = DockStyle.Fill
            Main.Menu_Sam.Loadinglock()
            usbstate.ComboDeviceUsb = Main.Menu_Sam.ComboDeviceUsb
        End If
        If User_List.Brand = "XIAOMI" Then
            RichLogs($"Device Select Information", Color.White, True, True)
            RichLogs(" ⦁ Brand : ", Color.White)
            RichLogs($"{User_List.Brand}", Color.DeepSkyBlue, True, True)
            RichLogs(" ⦁ Models : ", Color.White)
            RichLogs($"{User_List.Devices} - {User_List.Model}", Color.DeepSkyBlue, True, True)
            RichLogs(" ⦁ Platform : ", Color.White)
            RichLogs($"{User_List.Platform}", Color.DeepSkyBlue, True, True)
            RichLogs("Price List", Color.White, True, True)
            RichLogs(" ⦁ Qualcomm EDL Flash : ", Color.White)
            RichLogs($"{prices_list.edl.Item1} Credit", Color.DeepSkyBlue, True, True)
            RichLogs(" ⦁ Qualcomm EDL Unlock : ", Color.White)
            RichLogs($"{prices_list.edl.Item1} Credit", Color.DeepSkyBlue, True, True)
            RichLogs(" ⦁ Fastboot to Edl : ", Color.White)
            RichLogs($"{prices_list.fdl.Item1} credit", Color.DeepSkyBlue, True, True)
            RichLogs(" ⦁ Frp (Recovery/Sideload) : ", Color.White)
            RichLogs($"{prices_list.frp.Item1} credit", Color.DeepSkyBlue, True, True)
            RichLogs(" ⦁ Instan Unlock bootloader : ", Color.White)
            RichLogs($"{prices_list.ubl.Item1} credit", Color.DeepSkyBlue, True, True)
            RichLogs(" ⦁ Mediatek V5 Old Flash Unlock : ", Color.White)
            RichLogs($"{prices_list.mtkv5.Item1} credit", Color.DeepSkyBlue, True, True)
            RichLogs(" ⦁ Mediatek V5 New Flash Unlock : ", Color.White)
            RichLogs($"{prices_list.mtkv5new.Item1} credit", Color.DeepSkyBlue, True, True)
            RichLogs(" ⦁ Mediatek V6 Old Flash Unlock : ", Color.White)
            RichLogs($"{prices_list.mtkv6old.Item1} credit", Color.DeepSkyBlue, True, True)
            RichLogs(" ⦁ Mediatek MALACHITE OLD Flash Unlock : ", Color.White)
            RichLogs($"{prices_list.MALACHITE_OLD.Item1} credit", Color.DeepSkyBlue, True, True)
            RichLogs(" ⦁ Mediatek TANZANITE GOYA KLIMT Flash Unlock : ", Color.White)
            RichLogs($"{prices_list.TANZANITE.Item1} credit", Color.DeepSkyBlue, True, True)
            RichLogs(" ⦁ Mediatek NEW DEGAS ROTHKO Flash Unlock : ", Color.White)
            RichLogs($"{prices_list.DEGAS.Item1} credit", Color.DeepSkyBlue, True, True)
            'RichLogs("Server List", Color.White, True, True)
            ' User_Services.Server_List()
        ElseIf User_List.Brand = "OPPO" OrElse User_List.Brand = "REALME" OrElse User_List.Brand = "ONE PLUS" Then
            RichLogs($"Device Select Information", Color.White, True, True)
            RichLogs(" ⦁ Brand : ", Color.White)
            RichLogs($"{User_List.Brand}", Color.DeepSkyBlue, True, True)
            RichLogs(" ⦁ Models : ", Color.White)
            RichLogs($"{User_List.Devices} - {User_List.Model}", Color.DeepSkyBlue, True, True)
            RichLogs(" ⦁ Platform : ", Color.White)
            RichLogs($"{User_List.Platform}", Color.DeepSkyBlue, True, True)
            ' RichLogs("Price List", Color.White, True, True)
            ' RichLogs(" ⦁ OPPO_REALME_TOKEN : ", Color.White)
            ' RichLogs($"{prices_list.oppotoken.Item1} Credit", Color.DeepSkyBlue, True, True)
            ' RichLogs("Server List", Color.White, True, True)
            ' User_Services.Server_List()
        Else
            RichLogs($"Device Select Information", Color.White, True, True)
            RichLogs(" ⦁ Brand : ", Color.White)
            RichLogs($"{User_List.Brand}", Color.DeepSkyBlue, True, True)
            RichLogs(" ⦁ Models : ", Color.White)
            RichLogs($"{User_List.Devices} - {User_List.Model}", Color.DeepSkyBlue, True, True)
            RichLogs(" ⦁ Platform : ", Color.White)
            RichLogs($"{User_List.Platform}", Color.DeepSkyBlue, True, True)
            ' RichLogs("Server List", Color.White, True, True)
            'User_Services.Server_List()
        End If
        Main.SharedUI.IM1.Text = ""
        Main.SharedUI.IM2.Text = User_Reg.Login.Experied
        Main.usbstate = New usbstate(Main.libcom)
        Main.SharedUI.Menu_Btn.Enabled = True
        Main.SharedUI.Btn_set.Visible = True
        Main.SharedUI.SimpleButton1.Visible = True
        Main.Text = Main.namesoftware + " - " + Main.versonn & " - " & Encoding.UTF8.GetString(synchronize) & $" - [ Select : {User_List.Devices} - {User_List.Model} ]"
    End Sub

    Private Sub Cmb_brand_SelectedIndexChanged(sender As Object, e As EventArgs) Handles Cmb_brand.SelectedIndexChanged
        User_List.Brand = Cmb_brand.SelectedItem
        SearchControl1.Clear()
        List_Models.Items.Clear()
        User_Services.Programmodels(User_List.Brand, List_Models, User_List.Devicelist, User_List.buttonInfo, User_List.fixfile, User_List.File_Unisoc)
    End Sub
End Class
