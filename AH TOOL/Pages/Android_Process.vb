Imports System.ComponentModel
Imports System.Text
Imports adblib.libadb
Imports AH_Tools.AH_Tools.advanced
Imports AH_Tools.ColokToolUI
Imports AH_Tools.ColokToolUI.Xtra_Mod
Imports DevExpress.XtraEditors
Imports Microsoft.VisualBasic.CompilerServices
Public Class Android_Process
    Public Shared AdbBGWoker As New BackgroundWorker
    Public Shared adbc As New AdbClient()
    Public Shared AdbProcess = ""
    Public Shared Sub Adb_Process(sender As Object, e As System.ComponentModel.DoWorkEventArgs)
        Main.Watch.Reset()
        Main.Watch.Start()
        all_woker.thread(AdbBGWoker, e)
        RichLogs("Checking Connection...", Color.White)
        Dim product As String = String.Empty
        Dim device As String = String.Empty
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
                    RichLog.RichLogs(AdbProcess, Color.DeepSkyBlue, True, True)
                    RichLogs("Starting Adb Server... ", Color.White)
                    If adbc.StartServer($"data\platform\adb.exe") = True Then
                        RichLogs($"OK", Color.GreenYellow, True, True)
                        RichLogs("Waiting adb devices... ", Color.White)
                        If adbc.IsOpen(60, all_woker.worker) Then
                            RichLogs($"OK", Color.GreenYellow, True, True)
                            RichLogs(" ⦁ SN : ", Color.White)
                            RichLogs($"{adbc.SerialNumber}", Color.GreenYellow, True, True)
                            RichLogs(" ⦁ Connection : ", Color.White)
                            RichLogs($"{adbc.Connection}", Color.GreenYellow, True, True)
                            RichLogs("Read Device info... ", Color.White, True, True)
                            Dim deviceslist As List(Of AdbClient.deviceinfo) = adbc.info(adbc.xiaomi)
                            If deviceslist.Count > 3 Then
                                For Each devices As AdbClient.deviceinfo In deviceslist
                                    RichLogs($" ⦁ {devices.Info.ToUpper.Replace(":", " : ")}", Color.White)
                                    RichLogs($"{devices.Found.ToUpper}", Color.DeepSkyBlue, True, True)
                                Next devices
                            End If
                            If AdbProcess = "Read Info" Then
                                RichLogs($"Read Info...", Color.White)
                                RichLogs("OK", Color.GreenYellow, True, True)
                            ElseIf AdbProcess = "Reset FRP" Then
                                RichLogs($"Removing FRP...", Color.White)
                                adbc.shell("am start -n com.google.android.gsf.login/")
                                adbc.shell("am start -n com.google.android.gsf.register.LoginActivity")
                                adbc.shell("content insert --uri content://settings/secure --bind name:s:user_setup_complete --bind value:s:1")
                                RichLogs("OK", Color.GreenYellow, True, True)
                                RichLogs($"Rebooting devices...", Color.White)
                                If adbc.command("reboot:") Then
                                    RichLogs("OK", Color.GreenYellow, True, True)
                                Else
                                    RichLogs("Failed", Color.Red, True, True)
                                End If
                            ElseIf AdbProcess = "Reset Huawei ID" Then
                                RichLogs("Remove Huawei ID ... ", Color.White, False, False)
                                adbc.shell("pm uninstall -k --user 0 com.huawei.hwid")
                                adbc.shell("pm uninstall -k --user 0 com.huawei.hidisk")
                                adbc.shell("pm uninstall -k --user 0 com.huawei.hicloud")
                                adbc.shell("pm uninstall -k --user 0 com.huawei.hifolder")
                                RichLogs("OK", Color.GreenYellow, True, True)
                                RichLogs("Rebooting... ", Color.White, False, False)
                                adbc.shell("reboot")
                                RichLogs("OK", Color.GreenYellow, True, True)
                            ElseIf AdbProcess = "Remove Payjoy" Then
                                RichLogs("Remove Payjoy... ", Color.White, False, False)
                                adbc.shell("settings put global setup_wizard_has_run 1")
                                adbc.shell("nsettings put secure setup_wizard_has_run 1")
                                adbc.shell("settings put global user_setup_complete 1")
                                adbc.shell("settings put secure user_setup_complete 1")
                                adbc.shell("settings put global device_provisioned 1")
                                adbc.shell("settings put secure device_provisioned 1")
                                adbc.shell("content insert --uri content://settings/secure --bind name:s:DEVICE_PROVISIONED --bind value:i:1")
                                adbc.shell("content insert --uri content://settings/secure --bind name:s:user_setup_complete --bind value:i:1")
                                adbc.shell("content insert --uri content://settings/secure --bind name:s:INSTALL_NON_MARKET_APPS --bind value:i:1")
                                adbc.shell("dd if=/dev/zero of=/dev/block/by-name/proinfo bs=1 count=72 seek=2752512 conv=notrunc")
                                adbc.shell("pm disable-user --user 0 com.payjoy.access")
                                adbc.shell("pm uninstall -k --user 0 com.payjoy.access")
                                adbc.shell("pm uninstall com.payjoy.access")
                                adbc.shell("pm uninstall --user 0 com.payjoy.access")
                                adbc.shell("pm disable-user --user 0 com.payjoy.permission")
                                adbc.shell("pm uninstall -k --user 0 com.payjoy.permission")
                                adbc.shell("pm uninstall com.payjoy.permission")
                                adbc.shell("pm uninstall --user 0 com.payjoy.permission")
                                RichLogs("OK", Color.GreenYellow, True, True)
                                RichLogs("Rebooting... ", Color.White, False, False)
                                adbc.shell("reboot")
                                RichLogs("OK", Color.GreenYellow, True, True)
                            ElseIf AdbProcess = "Remove Security Plugin" Then
                                RichLogs("Remove Security Plugin... ", Color.White, False, False)
                                adbc.shell("settings put global setup_wizard_has_run 1")
                                adbc.shell("nsettings put secure setup_wizard_has_run 1")
                                adbc.shell("settings put global user_setup_complete 1")
                                adbc.shell("settings put secure user_setup_complete 1")
                                adbc.shell("settings put global device_provisioned 1")
                                adbc.shell("settings put secure device_provisioned 1")
                                adbc.shell("content insert --uri content://settings/secure --bind name:s:DEVICE_PROVISIONED --bind value:i:1")
                                adbc.shell("content insert --uri content://settings/secure --bind name:s:user_setup_complete --bind value:i:1")
                                adbc.shell("content insert --uri content://settings/secure --bind name:s:INSTALL_NON_MARKET_APPS --bind value:i:1")
                                adbc.shell("dd if=/dev/zero of=/dev/block/by-name/proinfo bs=1 count=72 seek=2752512 conv=notrunc")
                                adbc.shell("pm disable-user --user 0 com.scorpio.securitycom")
                                adbc.shell("pm uninstall com.scorpio.securitycom")
                                adbc.shell("pm uninstall --user 0 com.scorpio.securitycom")
                                adbc.shell("pm disable-user --user 0 com.scorpio.securitycom")
                                adbc.shell("pm uninstall com.scorpio.securitycom")
                                adbc.shell("pm uninstall --user 0 com.scorpio.securitycom")
                                RichLogs("OK", Color.GreenYellow, True, True)
                                RichLogs("Rebooting... ", Color.White, False, False)
                                adbc.shell("reboot")
                                RichLogs("OK", Color.GreenYellow, True, True)
                            ElseIf AdbProcess = "Reset FRP - Sideload" Then
                                deviceslist = adbc.mitoken(adbc.gettoken)
                                If deviceslist.Count > 3 Then
                                    For Each devices As AdbClient.deviceinfo In deviceslist
                                        If devices.Info = "codename:" Then
                                            device = devices.Found
                                        End If
                                        If devices.Info = "version:" Then
                                            product = devices.Found
                                        End If
                                        If devices.Info = "token:" Then
                                            token = devices.Found
                                        End If
                                        RichLogs($" ⦁ {devices.Info.ToUpper.Replace(":", " : ")}", Color.White)
                                        RichLogs($" {devices.Found.ToUpper}", Color.FromArgb(0, 120, 212), True, True)
                                    Next devices
                                Else
                                    RichLogs($"Failed", Color.Red, True, True)
                                End If
                                RichLogs($"Request auth token use {prices_list.frp.Item1} Credit...", Color.White)
                                Dim result As DialogResult = XtraMessageBox.Show($"This Method Uses Credit: {prices_list.fdl.Item1 & vbNewLine}Are you sure you want to continue?", Main.namesoftware, MessageBoxButtons.YesNo, MessageBoxIcon.Information)
                                If result = DialogResult.Yes Then
                                    RichLogs("OK", Color.GreenYellow, True, True)
                                    RichLogs($"Request Authenticating from Server...", Color.White)
                                    If Not String.IsNullOrEmpty(product) AndAlso Not String.IsNullOrEmpty(device) AndAlso Not String.IsNullOrEmpty(token) Then
                                        If User_Reg.Login.Credit > 0 AndAlso User_Reg.Login.Credit - prices_list.frp.Item1 >= 0 Then
                                            Dim configs = "{" & $"""productName"" : ""{product}"", ""deviceName"" : ""{device}"", ""token"" : ""{token}""" & "}"
                                            Dim c64 = Convert.ToBase64String(Encoding.UTF8.GetBytes(configs))
                                            Dim giv = OOps.loping(c64, adbc.SerialNumber, "2")
                                            Dim success = giv.Item1
                                            Dim looping = giv.Item2
                                            If success Then
                                                RichLogs("OK", Color.GreenYellow, True, True)
                                                RichLogs(String.Format("Erase Frp & Userdata..."), Color.White)
                                                If adbc.format("format-frp", looping) Then
                                                    RichLogs("OK", Color.GreenYellow, True, True)
                                                Else
                                                    RichLogs("Failed", Color.Red, True, True)
                                                End If
                                                RichLogs($"Rebooting devices...", Color.White)
                                                If adbc.command("reboot:") Then
                                                    RichLogs("OK", Color.GreenYellow, True, True)
                                                Else
                                                    RichLogs("Failed", Color.Red, True, True)
                                                End If
                                            End If
                                        Else
                                            RichLogs($"Failed", Color.Red, True, True)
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
                            ElseIf AdbProcess = "Format Data - Sideload" Then
                                deviceslist = adbc.mitoken(adbc.gettoken)
                                If deviceslist.Count > 3 Then
                                    For Each devices As AdbClient.deviceinfo In deviceslist
                                        If devices.Info = "codename:" Then
                                            device = devices.Found
                                        End If
                                        If devices.Info = "version:" Then
                                            product = devices.Found
                                        End If
                                        If devices.Info = "token:" Then
                                            token = devices.Found
                                        End If
                                        RichLogs($" ⦁ {devices.Info.ToUpper}", Color.White)
                                        RichLogs($" {devices.Found.ToUpper}", Color.FromArgb(0, 120, 212), True, True)
                                    Next devices
                                Else
                                    RichLogs($"Failed", Color.Red, True, True)
                                End If
                                RichLogs(String.Format("Formating Userdata..."), Color.White)
                                If adbc.command("format-data") Then
                                    RichLogs("OK", Color.GreenYellow, True, True)
                                Else
                                    RichLogs("Failed", Color.Red, True, True)
                                End If
                                RichLogs($"Rebooting devices...", Color.White)
                                If adbc.command("reboot:") Then
                                    RichLogs("OK", Color.GreenYellow, True, True)
                                Else
                                    RichLogs("Failed", Color.Red, True, True)
                                End If
                            ElseIf AdbProcess = "Disable OTA" Then
                                RichLogs("Disable OTA Updates... ", Color.White, False, False)
                                If User_List.Brand = "OPPO" Then
                                    adbc.shell("pm uninstall --user 0 com.oppo.ota")
                                    adbc.shell("pm uninstall --user 0 com.oppo.otaui")
                                    adbc.shell("pm uninstall --user 0 com.coloros.sauhelper")
                                    adbc.shell("pm uninstall --user 0 com.coloros.sau")
                                    adbc.shell("pm uninstall --user 0 com.oplus.ota")
                                    RichLogs("OK", Color.GreenYellow, True, True)
                                    RichLogs("Rebooting... ", Color.White, False, False)
                                    adbc.shell("reboot")
                                    RichLogs("OK", Color.GreenYellow, True, True)
                                ElseIf User_List.Brand = "REALME" Then
                                    adbc.shell("pm uninstall --user 0 com.oppo.ota")
                                    adbc.shell("pm uninstall --user 0 com.oppo.otaui")
                                    adbc.shell("pm uninstall --user 0 com.coloros.sauhelper")
                                    adbc.shell("pm uninstall --user 0 com.coloros.sau")
                                    adbc.shell("pm uninstall --user 0 com.oplus.ota")
                                    adbc.shell("pm uninstall --user 0 com.google.android.configupdater")
                                    adbc.shell("pm uninstall --user 0 com.android.dynsystem")
                                    adbc.shell("pm uninstall --user 0 com.nearme.romupdate")
                                    RichLogs("OK", Color.GreenYellow, True, True)
                                    RichLogs("Rebooting... ", Color.White, False, False)
                                    adbc.shell("reboot")
                                    RichLogs("OK", Color.GreenYellow, True, True)
                                ElseIf User_List.Brand = "ONE PLUS" Then
                                    adbc.shell("pm uninstall --user 0 com.oppo.ota")
                                    adbc.shell("pm uninstall --user 0 com.oppo.otaui")
                                    adbc.shell("pm uninstall --user 0 com.coloros.sauhelper")
                                    adbc.shell("pm uninstall --user 0 com.coloros.sau")
                                    adbc.shell("pm uninstall --user 0 com.oplus.ota")
                                    RichLogs("OK", Color.GreenYellow, True, True)
                                    RichLogs("Rebooting... ", Color.White, False, False)
                                    adbc.shell("reboot")
                                    RichLogs("OK", Color.GreenYellow, True, True)
                                ElseIf User_List.Brand = "XIAOMI" Then
                                    adbc.shell("am set-debug-app -w --persistent com.android.updater")
                                    RichLogs("OK", Color.GreenYellow, True, True)
                                    RichLogs("Rebooting... ", Color.White, False, False)
                                    adbc.shell("reboot")
                                    RichLogs("OK", Color.GreenYellow, True, True)
                                ElseIf User_List.Brand = "VIVO" Then
                                    adbc.shell("pm uninstall --user 0 com.bbk.updater")
                                    RichLogs("OK", Color.GreenYellow, True, True)
                                    RichLogs("Rebooting... ", Color.White, False, False)
                                    adbc.shell("reboot")
                                    RichLogs("OK", Color.GreenYellow, True, True)
                                ElseIf User_List.Brand = "HUAWEI" Then
                                    adbc.shell("pm disable-user com.huawei.android.hwouc")
                                    RichLogs("OK", Color.GreenYellow, True, True)
                                    RichLogs("Rebooting... ", Color.White, False, False)
                                    adbc.shell("reboot")
                                    RichLogs("OK", Color.GreenYellow, True, True)
                                ElseIf User_List.Brand = "SAMSUNG" Then
                                    adbc.shell("pm uninstall --user 0 com.wssyncmldm")
                                    adbc.shell("pm uninstall --user 0 com.sec.android.soagent")
                                    adbc.shell("pm disable-user com.samsung.ssu")
                                    adbc.shell("pm disable-user com.samsung.android.app.clockpackage")
                                    adbc.shell("pm disable-user com.sec.enterprise.knox.cloudmdm.smdms")
                                    adbc.shell("pm disable-user com.sec.android.app.setupwizard")
                                    adbc.shell("pm disable-user com.samsung.android.fmm")
                                    adbc.shell("pm disable-user com.sec.android.app.SecSetupWizard")
                                    adbc.shell("pm disable-user com.sec.android.app.samsungapps")
                                    RichLogs("OK", Color.GreenYellow, True, True)
                                    RichLogs("Rebooting... ", Color.White, False, False)
                                    adbc.shell("reboot")
                                    RichLogs("OK", Color.GreenYellow, True, True)
                                ElseIf User_List.Brand = "INFINIX" Then
                                    adbc.shell("pm uninstall --user 0 com.google.android.as")
                                    adbc.shell("pm uninstall --user 0 com.transsion.notebook")
                                    adbc.shell("pm uninstall --user 0 com.google.android.apps.turbo")
                                    adbc.shell("pm uninstall --user 0 com.transsion.kolun.assistant")
                                    adbc.shell("pm uninstall --user 0 com.android.providers.userdictionary")
                                    adbc.shell("pm uninstall --user 0 com.google.android.apps.wellbeing")
                                    adbc.shell("pm uninstall --user 0 com.transsion.plat.appupdate")
                                    adbc.shell("pm uninstall --user 0 com.transsion.dtsaudio")
                                    adbc.shell("pm uninstall --user 0 com.transsion.aivoiceassistant")
                                    adbc.shell("pm uninstall --user 0 com.transsion.batterylab")
                                    adbc.shell("pm uninstall --user 0 com.transsion.childmode")
                                    adbc.shell("pm uninstall --user 0 com.google.android.adservices.api")
                                    adbc.shell("pm uninstall --user 0 com.android.traceur")
                                    RichLogs("OK", Color.GreenYellow, True, True)
                                    RichLogs("Rebooting... ", Color.White, False, False)
                                    adbc.shell("reboot")
                                    RichLogs("OK", Color.GreenYellow, True, True)
                                ElseIf User_List.Brand = "TECNO" Then
                                    adbc.shell("pm uninstall --user 0 com.google.android.as")
                                    adbc.shell("pm uninstall --user 0 com.transsion.notebook")
                                    adbc.shell("pm uninstall --user 0 com.google.android.apps.turbo")
                                    adbc.shell("pm uninstall --user 0 com.transsion.kolun.assistant")
                                    adbc.shell("pm uninstall --user 0 com.android.providers.userdictionary")
                                    adbc.shell("pm uninstall --user 0 com.google.android.apps.wellbeing")
                                    adbc.shell("pm uninstall --user 0 com.transsion.plat.appupdate")
                                    adbc.shell("pm uninstall --user 0 com.transsion.dtsaudio")
                                    adbc.shell("pm uninstall --user 0 com.transsion.aivoiceassistant")
                                    adbc.shell("pm uninstall --user 0 com.transsion.batterylab")
                                    adbc.shell("pm uninstall --user 0 com.transsion.childmode")
                                    adbc.shell("pm uninstall --user 0 com.google.android.adservices.api")
                                    adbc.shell("pm uninstall --user 0 com.android.traceur")
                                    RichLogs("OK", Color.GreenYellow, True, True)
                                    RichLogs("Rebooting... ", Color.White, False, False)
                                    adbc.shell("reboot")
                                    RichLogs("OK", Color.GreenYellow, True, True)
                                ElseIf User_List.Brand = "ITEL" Then
                                    adbc.shell("pm uninstall --user 0 com.google.android.as")
                                    adbc.shell("pm uninstall --user 0 com.transsion.notebook")
                                    adbc.shell("pm uninstall --user 0 com.google.android.apps.turbo")
                                    adbc.shell("pm uninstall --user 0 com.transsion.kolun.assistant")
                                    adbc.shell("pm uninstall --user 0 com.android.providers.userdictionary")
                                    adbc.shell("pm uninstall --user 0 com.google.android.apps.wellbeing")
                                    adbc.shell("pm uninstall --user 0 com.transsion.plat.appupdate")
                                    adbc.shell("pm uninstall --user 0 com.transsion.dtsaudio")
                                    adbc.shell("pm uninstall --user 0 com.transsion.aivoiceassistant")
                                    adbc.shell("pm uninstall --user 0 com.transsion.batterylab")
                                    adbc.shell("pm uninstall --user 0 com.transsion.childmode")
                                    adbc.shell("pm uninstall --user 0 com.google.android.adservices.api")
                                    adbc.shell("pm uninstall --user 0 com.android.traceur")
                                    RichLogs("OK", Color.GreenYellow, True, True)
                                    RichLogs("Rebooting... ", Color.White, False, False)
                                    adbc.shell("reboot")
                                    RichLogs("OK", Color.GreenYellow, True, True)
                                Else
                                    RichLogs("Failed", Color.Red, True, True)
                                    RichLogs("Sorry Device Not support For Disable Ota Update", Color.Red, True, True)
                                End If
                            ElseIf AdbProcess = "Bypass Mi Account - ADB" Then
                                RichLogs("Reading Sec Info...", Color.White, False, False)
                                Dim mi As String = adbc.shell("settings get --user 0 global debug_app")
                                If mi.Contains("com.xiaomi.IndexOfdevice") Then
                                    RichLogs("OK", Color.Lime, True, True)
                                    mi = adbc.shell("am clear-debug-app com.xiaomi.IndexOfdevice")
                                    RichLogs("Bypass micloud...", Color.White, False, False)
                                    mi = adbc.shell("settings get --user 0 global wait_for_debugger")
                                    If mi.Contains("0") Then
                                        RichLogs("OK", Color.GreenYellow, True, True)
                                        RichLogs("Rebooting... ", Color.White, False, False)
                                        adbc.shell("reboot")
                                        RichLogs("OK", Color.GreenYellow, True, True)
                                    Else
                                        RichLogs("Failed", Color.Red, True, True)
                                    End If
                                Else
                                    RichLogs("Failed", Color.Red, True, True)
                                    RichLogs("Disable micloud...", Color.White, False, False)
                                    mi = adbc.shell("am clear-debug-app com.xiaomi.IndexOfdevice")
                                    RichLogs("OK", Color.Lime, True, True)
                                    RichLogs(" Rebuild  data : ", Color.White, False, False)
                                    mi = adbc.shell("settings get --user 0 global debug_app")
                                    mi = adbc.shell("settings get --user 0 global wait_for_debugger")
                                    If mi.Contains("com.xiaomi.IndexOfdevice") AndAlso mi.Contains("1") Then
                                        RichLogs("OK", Color.GreenYellow, True, True)
                                        RichLogs("Rebooting... ", Color.White, False, False)
                                        adbc.shell("reboot")
                                        RichLogs("OK", Color.GreenYellow, True, True)
                                    Else
                                        RichLogs("Failed", Color.Red, True, True)
                                    End If
                                End If
                            ElseIf AdbProcess = "Disable Mi Account - ADB" Then
                                RichLogs("Xiaomi Disable Mi Account...", Color.White, False, False)
                                adbc.shell("pm disable-user com.miui.android.fashiongallery")
                                adbc.shell("am set-debug-app -w --persistent com.xiaomi.IndexOfdevice")
                                adbc.shell("am settings get --user 0 global wait_for_debugger")
                                adbc.shell("pm hide com.miui.securitycenter")
                                adbc.shell("pm hide com.miui.securityadd")
                                RichLogs("OK", Color.GreenYellow, True, True)
                                RichLogs("Rebooting... ", Color.White, False, False)
                                adbc.shell("reboot")
                                RichLogs("OK", Color.GreenYellow, True, True)
                            ElseIf AdbProcess = "Remove MDM (O-Guard)" Then
                                RichLogs("Reading Data... ", Color.White, False, False)
                                RichLogs("OK", Color.GreenYellow, True, True)
                                RichLogs("Remove MDM (O-Guard)[Wifi-data]... ", Color.White, False, False)
                                adbc.shell($"push {CurDir()}\data\misc\MDM64.bin /data/local/tmp/")
                                adbc.shell("chmod +x /data/local/tmp/")
                                adbc.shell("/data/local/tmp/")
                                RichLogs("OK", Color.GreenYellow, True, True)
                            ElseIf AdbProcess = "Oppo Swith Carrier Mode" Then
                                Dim prd As String = adbc.shell("getprop ro.product.manufacturer")
                                RichLogs(prd.ToUpper() & " Switch carier ... ", Color.White, False, False)
                                adbc.shell("am start -a android.intent.action.DIAL")
                                adbc.shell("am start -a android.intent.action.DIAL tel:%2A%233954391")
                                adbc.shell("input keyevent 18")
                                adbc.shell("am start -a android.intent.action.DIAL tel:%2A%23391")
                                adbc.shell("input keyevent 18")
                                RichLogs("OK", Color.GreenYellow, True, True)
                            ElseIf AdbProcess = "Disable Daemon Service" Then
                                RichLogs("Vivo Disable Daemon Service... ", Color.White, False, False)
                                Dim rsp As String = adbc.shell("pm uninstall --user 0 com.vivo.daemonService")
                                If rsp.ToLower().Contains("success") Then
                                    RichLogs("OK", Color.GreenYellow, True, True)
                                Else
                                    RichLogs("Failed", Color.Red, True, True)
                                End If
                                RichLogs("Rebooting... ", Color.White, False, False)
                                adbc.shell("reboot")
                                RichLogs("OK", Color.GreenYellow, True, True)
                            ElseIf AdbProcess = "Remove Demo" Then
                                RichLogs("Vivo Remove Demo Mode... ", Color.White, False, False)
                                Dim rsp As String = adbc.shell("pm uninstall --user 0 com.vivo.demovideo")
                                If rsp.ToLower().Contains("success") Then
                                    RichLogs("OK", Color.GreenYellow, True, True)
                                Else
                                    RichLogs("Failed", Color.Red, True, True)
                                End If
                                RichLogs("Rebooting... ", Color.White, False, False)
                                adbc.shell("reboot")
                                RichLogs("OK", Color.GreenYellow, True, True)
                            ElseIf AdbProcess = "Remove Samsung Account NEW" Then
                                RichLogs("Removing Samsung Account ... ", Color.White, False, False)
                                adbc.shell("pm clear com.samsung.android.mobileservice")
                                adbc.shell("pm clear com.samsung.android.scloud")
                                adbc.shell("pm clear com.osp.app.signin")
                                RichLogs("OK", Color.GreenYellow, True, True)
                                RichLogs("Rebooting... ", Color.White, False, False)
                                adbc.shell("reboot")
                                RichLogs("OK", Color.GreenYellow, True, True)
                            ElseIf AdbProcess = "Remove Samsung Account Save Data" Then
                                RichLogs("Removing Samsung Account ... ", Color.White, False, False)
                                adbc.shell("pm uninstall -k --user 0 com.osp.app.signin")
                                adbc.shell("pm install-existing com.osp.app.signin")
                                RichLogs("OK", Color.GreenYellow, True, True)
                                RichLogs("Rebooting... ", Color.White, False, False)
                                adbc.shell("reboot")
                                RichLogs("OK", Color.GreenYellow, True, True)
                            ElseIf AdbProcess = "Remove Samsung Account Lost Data" Then
                                RichLogs("Removing Samsung Account ... ", Color.White, False, False)
                                adbc.shell("pm uninstall -k --user 0 com.osp.app.signin")
                                RichLogs("OK", Color.GreenYellow, True, True)
                                RichLogs("Rebooting... ", Color.White, False, False)
                                adbc.shell("reboot")
                                RichLogs("OK", Color.GreenYellow, True, True)
                            ElseIf AdbProcess = "Reboot Download Mode" Then
                                RichLogs("Reboot to Download ... ", Color.White, False, False)
                                adbc.shell("reboot download")
                                RichLogs("OK", Color.GreenYellow, True, True)
                            ElseIf AdbProcess = "Disable Sytem UI" Then
                                RichLogs("Disable System UI ... ", Color.White, False, False)
                                adbc.shell("pm disable-user --user 0 com.android.systemui")
                                RichLogs("OK", Color.GreenYellow, True, True)
                                RichLogs("Rebooting... ", Color.White, False, False)
                                adbc.shell("reboot")
                                RichLogs("OK", Color.GreenYellow, True, True)
                            ElseIf AdbProcess = "Remove Screen Lock" Then
                                RichLogs("Erase Screen Lock ... ", Color.White, False, False)
                                adbc.shell("mount - o remount, rw /data/system")
                                adbc.shell("rm -f /data/system/gesture.key")
                                adbc.shell("rm -f /data/system/signature.key")
                                adbc.shell("rm -f /data/system/personal.key")
                                adbc.shell("rm -f /data/system/password.key")
                                adbc.shell("rm -f /data/system/fmmpassword.key")
                                adbc.shell("rm -f /data/system/Sparepassword.key")
                                adbc.shell("rm -f /data/system/gatekeeper.backuppin.key")
                                adbc.shell("rm -f /data/system/gatekeeper.password.key")
                                adbc.shell("rm -f /data/system/gatekeeper.pattern.key")
                                adbc.shell("rm -f /data/system/fingerprintpassword.key")
                                adbc.shell("rm -f /data/system/locksettings.db")
                                adbc.shell("rm -f /data/system/locksettings.db-wal")
                                adbc.shell("rm -f /data/system/locksettings.db-shm")
                                RichLogs("OK", Color.GreenYellow, True, True)
                                RichLogs("Rebooting... ", Color.White, False, False)
                                adbc.shell("reboot")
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
                    Else
                        RichLogs($"Failed", Color.Red, True, True)
                        RichLogs($"Info : Adb Server Not running!", Color.Red, True, True)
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
    Public Shared Sub AllDone(sender As Object, e As RunWorkerCompletedEventArgs)
        Main.Watch.Stop()
        Elapseddone(Main.Watch)
    End Sub
    Public Shared Sub adb_Unlock(sender As Object, e As EventArgs)
        Dim str As String = Conversions.ToString(NewLateBinding.LateGet(sender, Nothing, "text", New Object(-1) {}, Nothing, Nothing, Nothing))
        If all_woker.worker.IsBusy Then
            Return
        End If
        AdbProcess = str
        RichTextBox1.Clear()
        AdbBGWoker = New BackgroundWorker With {
                   .WorkerSupportsCancellation = True
               }
        AddHandler AdbBGWoker.DoWork, AddressOf Adb_Process
        AddHandler AdbBGWoker.RunWorkerCompleted, AddressOf AllDone
        AdbBGWoker.RunWorkerAsync()
        AdbBGWoker.Dispose()
    End Sub
End Class
