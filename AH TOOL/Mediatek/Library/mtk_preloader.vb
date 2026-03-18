Imports System.IO
Imports System.Text
Imports adblib
Imports AH_Tools.AH_Tools.advanced
Imports AH_Tools.AH_Tools.Mediatek.config
Imports AH_Tools.AH_Tools.usb
Imports AH_Tools.ColokToolUI
Imports DevExpress.Data
Imports DevExpress.XtraEditors
Imports libraryusb.libclass

Namespace AH_Tools.Mediatek.library
    Public Class mtk_preloader
        Public Enum Rsp
            NONE = &H0
            CONF = &H69
            [STOP] = &H96
            ACK = &H5A
            NACK = &HA5
        End Enum

        Public Enum Cap
            PL_CAP0_XFLASH_SUPPORT = (1 << 0)
            PL_CAP0_MEID_SUPPORT = (1 << 1)
            PL_CAP0_SOCID_SUPPORT = (1 << 2)
        End Enum

        Public Enum Cmd As Integer
            SEND_PARTITION_DATA = &H70
            JUMP_TO_PARTITION = &H71
            CHECK_USB_CMD = &H72
            STAY_STILL = &H80
            CMD_88 = &H88
            CMD_READ16_A2 = &HA2
            I2C_INIT = &HB0
            I2C_DEINIT = &HB1
            I2C_WRITE8 = &HB2
            I2C_READ8 = &HB3
            I2C_SET_SPEED = &HB4
            I2C_INIT_EX = &HB6
            I2C_DEINIT_EX = &HB7
            I2C_WRITE8_EX = &HB8
            I2C_READ8_EX = &HB9
            I2C_SET_SPEED_EX = &HBA
            GET_MAUI_FW_VER = &HBF
            OLD_SLA_SEND_AUTH = &HC1
            OLD_SLA_GET_RN = &HC2
            OLD_SLA_VERIFY_RN = &HC3
            PWR_INIT = &HC4
            PWR_DEINIT = &HC5
            PWR_READ16 = &HC6
            PWR_WRITE16 = &HC7
            CMD_C8 = &HC8
            READ16 = &HD0
            READ32 = &HD1
            WRITE16 = &HD2
            WRITE16_NO_ECHO = &HD3
            WRITE32 = &HD4
            JUMP_DA = &HD5
            JUMP_BL = &HD6
            SEND_DA = &HD7
            GET_TARGET_CONFIG = &HD8
            SEND_ENV_PREPARE = &HD9
            brom_register_access = &HDA
            UART1_LOG_EN = &HDB
            UART1_SET_BAUDRATE = &HDC
            BROM_DEBUGLOG = &HDD
            JUMP_DA64 = &HDE
            GET_BROM_LOG_NEW = &HDF
            SEND_CERT = &HE0
            GET_ME_ID = &HE1
            SEND_AUTH = &HE2
            SLA = &HE3
            CMD_02 = &H2
            CMD_E4 = &HE4
            CMD_E5 = &HE5
            CMD_E6 = &HE6
            GET_SOC_ID = &HE7
            CMD_E8 = &HE8
            CMD_E9 = &HE9
            ZEROIZATION = &HF0
            GET_PL_CAP = &HFB
            CMD_FA = &HFA
            GET_HW_SW_VER = &HFC
            GET_HW_CODE = &HFD
            GET_BL_VER = &HFE
            GET_VERSION = &HFF
            ASYNC_DA = &HC0
        End Enum
        Public config As mtk_config
        Public Sub New(ByVal config As mtk_config)
            Me.config = config
        End Sub

        Public Function cmdversion(Optional ByVal display As Boolean = True) As Boolean
            Try
                winUsb.writemtk(New Byte() {CInt(Cmd.GET_BL_VER)})
                Dim blstatus = winUsb.readmtk(1)
                If blstatus(0) = CByte(Cmd.GET_BL_VER) Then
                    Console.WriteLine("broom")
                    config.is_brom = True
                    config.blver = blstatus.status()
                    winUsb.writemtk(New Byte() {CInt(Cmd.GET_VERSION)})
                    config.bromver = winUsb.readmtk(1).status()
                Else
                    Console.WriteLine("preloader")
                    config.is_brom = False
                End If
                Return True
            Catch
                Return False
            End Try
        End Function
        Public Function Send_MetaEts() As Boolean
            ProcessLog("Entering ETS into (Meta)...")
            RichLogs("Entering ETS into (Meta)...", Color.White, False, False)
            Dim data() As Byte = HexToBytes("00C20100000000")
            winUsb.writemtk(data)
            Delay(20)
            winUsb.writemtk(data)
            Delay(20)
            winUsb.writemtk(data)
            Delay(20)
            winUsb.writemtk(data)
            Delay(20)
            data = HexToBytes("ACDBCFE5")
            winUsb.writemtk(data)
            Delay(20)
            winUsb.writemtk(data)
            Delay(20)
            winUsb.writemtk(data)
            Delay(20)
            winUsb.writemtk(data)
            Delay(200)
            RichLogs("OK", Color.GreenYellow, True, True)
            RichLogs("Disconnect serial...", Color.White, False, False)
            winUsb.IsClose()
            Return True
        End Function
        Public Function Send_Meta() As Boolean
            ProcessLog("Send Boot Switch Request...")
            RichLogs("Send Boot Switch Request...", Color.White, False, False)
            If Not winUsb.echo_meta(StructConverter.Pack(">I", New Object() {&HDA})) Then
                RichLogs("Failed", Color.Red, True, True)
                RichLogs("Info : Failed to Write 0x000DA", Color.Red, True, True)
                Return False
            End If
            Console.WriteLine("brom_register_access 1")
            If Not winUsb.echo_meta(StructConverter.Pack(">I", New Object() {&H3})) Then
                RichLogs("Failed", Color.Red, True, True)
                RichLogs("Info : Failed to Write 0x00003", Color.Red, True, True)
                Return False
            End If
            If Not winUsb.echo_meta(StructConverter.Pack(">I", New Object() {&H0})) Then
                RichLogs("Failed", Color.Red, True, True)
                RichLogs("Info : Failed to Write 0x00003", Color.Red, True, True)
                Return False
            End If
            If Not winUsb.echo_meta(StructConverter.Pack(">I", New Object() {&H1})) Then
                RichLogs("Failed", Color.Red, True, True)
                RichLogs("Info : Failed to Write 0x00003", Color.Red, True, True)
                Return False
            End If
            Dim status As UShort = winUsb.ReadWordAsync(True)
            Console.WriteLine("status 1 : " & status)
            If status <> 0 Then
                RichLogs("Failed", Color.Red, True, True)
                RichLogs("Info : Failed to read 0x" & $"{status:x}", Color.Red, True, True)
                Return False
            End If
            Dim META_BOOT As Byte() = New Byte() {1}
            winUsb.writemtk(META_BOOT)
            status = winUsb.ReadWordAsync(True)
            Console.WriteLine("status 2 : " & status)
            If status <> 0 Then
                RichLogs("Failed", Color.Red, True, True)
                RichLogs("Info : Failed to read 0x" & $"{status:x}", Color.Red, True, True)
                Return False
            End If
            If Not winUsb.echo_meta(StructConverter.Pack(">I", New Object() {&HDA})) Then
                RichLogs("Failed", Color.Red, True, True)
                RichLogs("Info : Failed to Write 0x000DA", Color.Red, True, True)
                Return False
            End If
            Console.WriteLine("brom_register_access 2")
            If Not winUsb.echo_meta(StructConverter.Pack(">I", New Object() {&H2})) Then
                RichLogs("Failed", Color.Red, True, True)
                RichLogs("Info : Failed to Write 0x00003", Color.Red, True, True)
                Return False
            End If
            If Not winUsb.echo_meta(StructConverter.Pack(">I", New Object() {&H0})) Then
                RichLogs("Failed", Color.Red, True, True)
                RichLogs("Info : Failed to Write 0x00003", Color.Red, True, True)
                Return False
            End If
            If Not winUsb.echo_meta(StructConverter.Pack(">I", New Object() {&H1})) Then
                RichLogs("Failed", Color.Red, True, True)
                RichLogs("Info : Failed to Write 0x00003", Color.Red, True, True)
                Return False
            End If
            status = winUsb.ReadWordAsync(True)
            Console.WriteLine("status 3 : " & status)
            If status <> 0 Then
                RichLogs("Failed", Color.Red, True, True)
                RichLogs("Info : Failed to read 0x" & $"{status:x}", Color.Red, True, True)
                Return False
            End If
            RichLogs("OK", Color.GreenYellow, True, True)
            ProcessLog("Switching to META mode...")
            RichLogs("Switching to META mode...", Color.White, False, False)
            META_BOOT = New Byte() {1}
            winUsb.writemtk(META_BOOT)
            status = winUsb.ReadWordAsync(True)
            Console.WriteLine("status 4: " & status)
            If status <> 256 Then
                RichLogs("Failed", Color.Red, True, True)
                RichLogs("Info : Failed to read 0x" & $"{status:x}", Color.Red, True, True)
                Return False
            End If
            winUsb.echo_meta(StructConverter.Pack(">I", New Object() {&HD6}))
            status = winUsb.ReadWordAsync(True)
            Console.WriteLine("status 5: " & status)
            If status <> &HD6 Then
                RichLogs("Failed", Color.Red, True, True)
                RichLogs("Info : Failed to read 0x" & $"{status:x}", Color.Red, True, True)
                Return False
            End If
            winUsb.IsClose()
            Return True
        End Function
        Public Function init(ByVal bypass As Boolean, Optional ByVal display As Boolean = True) As (hasilnya As Boolean, authstaus As Boolean)
            Try
                If Not winUsb.echo(CInt(Cmd.GET_HW_CODE)) Then
                    If Not winUsb.echo(CInt(Cmd.GET_HW_CODE)) Then
                        RichLogs("Failed", Color.Red, True, True)
                        RichLogs($"Info : Failed Write GET_HW_CODE!", Color.Red, True, True)
                        Return (False, False)
                    End If
                End If
                Dim hwcode = winUsb.readmtk(2)
                Dim hwvers = winUsb.readmtk(2)
                config.hwcode = Convert.ToInt32(hwcode.BytesToString(), 16)
                config.hwver = Convert.ToInt32(hwvers.BytesToString(), 16)
                If DirectCast(config.hwcode, Integer) = &H0 Then
                    RichLogs("Failed", Color.Red, True, True)
                    RichLogs($"Info : Failed read GET_HW_CODE! status : 0x{DirectCast(config.hwcode, Integer)}", Color.Red, True, True)
                    Return (False, False)
                End If
                config.init_hwcode(DirectCast(config.hwcode, Integer))
                setreg_disablewatchdogtimer(DirectCast(config.chipconfig.watchdog, Integer))
                config.target_config = get_target_config(display)
                winUsb.writemtk(New Byte() {CInt(Cmd.GET_BL_VER)})
                Dim blstatus = winUsb.readmtk(1)
                If blstatus(0) = CByte(Cmd.GET_BL_VER) Then
                    config.is_brom = True
                    config.blver = blstatus.status()
                    winUsb.writemtk(New Byte() {CInt(Cmd.GET_VERSION)})
                    config.bromver = winUsb.readmtk(1).status()
                Else
                    config.is_brom = False
                End If
                winUsb.echo(CInt(Cmd.GET_HW_SW_VER))
                Dim hwsub() As Byte = winUsb.readmtk(2)
                Dim hwver() As Byte = winUsb.readmtk(2)
                Dim swver() As Byte = winUsb.readmtk(2)
                Dim hwstatus() As Byte = winUsb.readmtk(2)
                config.hw_sub_code = hwsub.status()
                config.hwver = hwver.status()
                config.swver = swver.status()
                winUsb.writemtk(New Byte() {CInt(Cmd.GET_ME_ID)})
                Dim idstatus() As Byte = winUsb.readmtk(1)
                If idstatus.status() = CInt(Cmd.GET_ME_ID) Then
                    Dim respons() As Byte = winUsb.readmtk(4)
                    Dim length As Integer = respons.status()
                    respons = winUsb.readmtk(length)
                    idstatus = winUsb.readmtk(2)
                    If idstatus.status() = 0 Then
                        config.meid = respons.BytesToString()
                    Else
                        config.meid = Nothing
                    End If
                End If
                If config.chipconfig.socid_addr IsNot Nothing Then
                    winUsb.writemtk(New Byte() {CInt(Cmd.GET_SOC_ID)})
                    Dim socstatus() As Byte = winUsb.readmtk(1)
                    If socstatus.status() = CInt(Cmd.GET_SOC_ID) Then
                        Dim respons() As Byte = winUsb.readmtk(4)
                        Dim length As Integer = respons.status()
                        respons = winUsb.readmtk(length)
                        socstatus = winUsb.readmtk(2)
                        If socstatus.status() = 0 Then
                            config.socid = respons.BytesToString()
                        Else
                            config.socid = String.Empty
                        End If
                    End If
                End If
                If display Then
                    Console.WriteLine($"hwcode ----------: {config.chipconfig.hw_code} 0x{DirectCast(config.hwcode, Integer):x}")
                    Try
                        RichLogs(" ⦁ Chip Type : ", Color.White, False, False)
                        If config.chipconfig.name <> "" Then
                            RichLogs($"{config.chipconfig.name}", Color.DeepSkyBlue, True, True)
                            User_List.Platform = $"{config.chipconfig.name}"
                        Else
                            RichLogs($"Unknown 0x{DirectCast(config.hwcode, Integer):X}", Color.DeepSkyBlue, True, True)
                        End If
                        RichLogs(" ⦁ Chip Verson : ", Color.White, False, False)
                        If config.chipconfig.description <> "" Then
                            RichLogs($"{config.chipconfig.description.ToString().Replace("/", "_")}", Color.DeepSkyBlue, True, True)
                        Else
                            RichLogs($"Unknown 0x{DirectCast(config.hwcode, Integer):X}", Color.DeepSkyBlue, True, True)
                        End If
                    Catch
                        RichLogs($"Unknown", Color.DeepSkyBlue, True, True)
                    End Try
                    RichLogs(" ⦁ HW code : ", Color.White)
                    RichLogs($"0x{DirectCast(config.hwcode, Integer):x}", Color.DeepSkyBlue, True, True)
                    RichLogs(" ⦁ HW sub : ", Color.White)
                    RichLogs($"0x{DirectCast(config.hwver, Integer):x}", Color.DeepSkyBlue, True, True)
                    RichLogs(" ⦁ Hw Verson : ", Color.White)
                    RichLogs($"0x{DirectCast(config.hwver, Integer):x}", Color.DeepSkyBlue, True, True)
                    RichLogs(" ⦁ Sw Verson : ", Color.White)
                    RichLogs($"0x{DirectCast(config.swver, Integer):x}", Color.DeepSkyBlue, True, True)
                    RichLogs(" ⦁ Security Flags : ", Color.White)
                    If sbc Then
                        RichLogs("SCB ", Color.DeepSkyBlue, True, False)
                    End If
                    If sla Then
                        RichLogs("SLA ", Color.DeepSkyBlue, True, False)
                    End If
                    If daa Then
                        RichLogs("DAA ", Color.DeepSkyBlue, True, False)
                    End If
                    RichLogs("", Color.DeepSkyBlue, True, True)
                    If config.meid IsNot Nothing Then
                        RichLogs(" ⦁ ME_ID : ", Color.White)
                        RichLogs(DirectCast(config.meid, String), Color.DeepSkyBlue, True, True)
                        writesetting("meid", DirectCast(config.meid, String))
                    End If
                    If config.socid IsNot Nothing Then
                        RichLogs(" ⦁ SOCID[0] : ", Color.White)
                        RichLogs(DirectCast(config.socid, String).Substring(0, 32), Color.DeepSkyBlue, True, True)
                        RichLogs(" ⦁ SOCID[1] : ", Color.White)
                        RichLogs(DirectCast(config.socid, String).Substring(DirectCast(config.socid, String).Length - 32, 32), Color.DeepSkyBlue, True, True)
                        writesetting("socid", DirectCast(config.socid, String))
                    End If
                End If
                If config.authv5 IsNot Nothing AndAlso config.authv6 IsNot Nothing AndAlso config.is_brom AndAlso config.target_config("daa") Then
                    Console.WriteLine($"Patch version:{User_List.Patch}")
                    If User_List.Patch = "auth-v2" OrElse User_List.Patch = "auth-v12" OrElse User_List.Patch = "auth-v22" Then
                        ProcessLog("Sending Authorizing Files...")
                        RichLogs("Sending Authorizing Files...", Color.White)
                        Dim download = User_Services.programsdata("da", User_List.Brand, "auth.auth")
                        If download.Length <= 0 Then
                            RichLogs("Failed", Color.Red, True, True)
                        Else
                            If Not send_auth(download) Then
                                RichLogs("Failed", Color.Red, True, True)
                            Else
                                RichLogs("OK", Color.GreenYellow, True, True)
                            End If
                        End If
                    ElseIf User_List.Patch = "auth" Then
                        ProcessLog("Sending Authorizing Files...")
                        RichLogs("Sending Authorizing Files...", Color.White)
                        If Not send_auth(config.authv5) Then
                            RichLogs("Failed", Color.Red, True, True)
                        Else
                            RichLogs("OK", Color.GreenYellow, True, True)
                        End If
                    ElseIf User_List.Patch = "auth-v3" Then
                        ProcessLog("Sending Authorizing Files...")
                        RichLogs("Sending Authorizing Files...", Color.White)
                        If Not send_auth(config.authv6) Then
                            RichLogs("Failed", Color.Red, True, True)
                        Else
                            RichLogs("OK", Color.GreenYellow, True, True)
                        End If
                    ElseIf User_List.Patch = "auth-v6" Then
                        ProcessLog("Sending Authorizing Files...")
                        RichLogs("Sending Authorizing Files...", Color.White)
                        Dim download As Byte() = Nothing
                        If config.chipconfig.name.Contains("MT6835") Then
                            download = User_Services.programsdata("da", User_List.Brand & "/Transsion", "MT6835_AUTH.bin")
                        Else
                            download = config.authv6
                        End If
                        If download.Length <= 0 Then
                            RichLogs("Failed", Color.Red, True, True)
                        Else
                            If Not send_auth(download) Then
                                RichLogs("Failed", Color.Red, True, True)
                            Else
                                RichLogs("OK", Color.GreenYellow, True, True)
                            End If
                        End If
                    ElseIf User_List.Patch = "auth-v7" Then
                        ProcessLog("Sending Authorizing Files...")
                        RichLogs("Sending Authorizing Files...", Color.White)
                        Dim download = User_Services.programsdata("da", User_List.Brand & "/G99_BYPASS", "G99_AUTH.bin")
                        If download.Length <= 0 Then
                            RichLogs("Failed", Color.Red, True, True)
                        Else
                            If Not send_auth(download) Then
                                RichLogs("Failed", Color.Red, True, True)
                            Else
                                RichLogs("OK", Color.GreenYellow, True, True)
                            End If
                        End If
                    ElseIf User_List.Patch = "auth-v8" Then
                        ProcessLog("Sending Authorizing Files...")
                        RichLogs("Sending Authorizing Files...", Color.White)
                        Dim download = User_Services.programsdata(User_List.Brand, User_List.Devices + " " + User_List.Model, "auth.auth")
                        If download.Length <= 0 Then
                            RichLogs("Failed", Color.Red, True, True)
                        Else
                            If Not send_auth(download) Then
                                RichLogs("Failed", Color.Red, True, True)
                            Else
                                RichLogs("OK", Color.GreenYellow, True, True)
                            End If
                        End If
                    End If
                ElseIf config.is_brom AndAlso config.target_config("daa") Then
                    Console.WriteLine("Auth file is required. Use --auth option.")
                End If
                If config.is_brom AndAlso config.target_config("sla") AndAlso DirectCast(config.chipconfig.damode, Integer) = DAmodes.XML AndAlso bypass Then
                    bypass = False
                End If
                If config.is_brom AndAlso config.target_config("sla") AndAlso Not bypass Then '  && (int)config.chipconfig.damode == DAmodes.XML
                    Console.WriteLine($"Patch version:{User_List.Patch}")
                    If User_List.Patch = "auth-v2" OrElse User_List.Patch = "auth-v12" OrElse User_List.Patch = "auth-v22" Then
                        If Not sla_readnew(config.is_brom) Then
                            Return (False, False)
                        End If
                    ElseIf User_List.Patch = "auth" Then
                        If Not handle_sla(config.is_brom) Then
                            Return (False, False)
                        End If
                    ElseIf User_List.Patch = "auth-v8" Then
                        If Not handle_sla_Other(config.is_brom) Then
                            Return (False, False)
                        End If
                    ElseIf User_List.Patch = "auth-v7" Then
                        If Not handle_sla_Other(config.is_brom) Then
                            Return (False, False)
                        End If
                    ElseIf User_List.Patch = "auth-v6" Then
                        If Not handle_sla_Other(config.is_brom) Then
                            Return (False, False)
                        End If
                    End If
                End If
                Return (True, True)
            Catch
                Return (False, False)
            End Try
        End Function
        Private Function setreg_disablewatchdogtimer(ByVal hwcode As Integer) As Boolean
            Dim res As Boolean = False
            Dim xnx = config.get_watchdog_addr(hwcode)
            Dim addr = xnx.Item1
            Dim value = xnx.Item2
            If hwcode = &H6261 Then
                read32(&HA01C0108UI)
                write16(&HA0700F00UI, New List(Of Integer) From {&H41})
                write16(&HA0700F00UI, New List(Of Integer) From {&H51})
                write16(&HA0700F00UI, New List(Of Integer) From {&H41})
                write16(&HA0700A28UI, New List(Of Integer) From {read16(&HA0700A28UI)(0) Or &H4000})
                write16(&HA0700A00UI, New List(Of Integer) From {read16(&HA0700A00UI, 1)(0) Or &H10})
                write16(&HA0030000UI, New List(Of Integer) From {&H2200})
                read16(&HA0710000UI, 1)
                read16(&HA0710050UI, 1)
                read16(&HA0710054UI, 1)
                write16(&HA0710010UI, New List(Of Integer) From {0})
                write16(&HA0710008UI, New List(Of Integer) From {0})
                write16(&HA071000CUI, New List(Of Integer) From {0})
                write16(&HA0710074UI, New List(Of Integer) From {0})
                Dim val2 As Integer = read16(&HA0710000UI, 1)(0)
                write16(&HA0710050UI, New List(Of Integer) From {&HA357})
                write16(&HA0710054UI, New List(Of Integer) From {&H67D2})
                read16(&HA0710074UI, 1)
                val2 = read16(&HA0710000UI, 1)(0)
                write16(&HA0710068UI, New List(Of Integer) From {&H586A})
                write16(&HA0710074UI, New List(Of Integer) From {1})
                read16(&HA0710000UI, 1)
                write16(&HA0710068UI, New List(Of Integer) From {&H9136})
                write16(&HA0710074UI, New List(Of Integer) From {1})
                read16(&HA0710000UI, 1)
                write16(&HA0710074UI, New List(Of Integer) From {1})
                read16(&HA0710000UI, 1)
                write32(&HA0510000UI, New List(Of Integer) From {read32(&HA0510000UI, 1)(0) Or 2})
                write32(&HA0510000UI, New List(Of Integer) From {read32(&HA0510000UI, 1)(0) Or 2})
                res = True
            ElseIf New List(Of Integer) From {&H6575, &H6577}.Contains(hwcode) Then
                res = write16(CInt(Math.Truncate(addr)), New List(Of Integer) From {CInt(Math.Truncate(value))})
            Else
                res = write32(CInt(Math.Truncate(addr)), New List(Of Integer) From {CInt(Math.Truncate(value))})
            End If
            If res AndAlso hwcode = &H6592 Then
                res = write32(&H10000500, New List(Of Integer) From {&H22000000})
            End If
            Return res
        End Function
        Public sbc As Boolean = False
        Public sla As Boolean = False
        Public daa As Boolean = False
        Public Function get_target_config(Optional ByVal display As Boolean = True) As Dictionary(Of String, Boolean)
            If winUsb.echo(CInt(Cmd.GET_TARGET_CONFIG)) Then
                Dim target_config As Byte = winUsb.readmtk(4).Reverse().ToArray()(0)
                Dim status = winUsb.readmtk(2).status()
                If status <> &HFF Then
                    sbc = (target_config And &H1) <> 0
                    sla = (target_config And &H2) <> 0
                    daa = (target_config And &H4) <> 0
                    Dim swjtag As Boolean = (target_config And &H6) <> 0
                    Dim epp As Boolean = (target_config And &H8) <> 0
                    Dim cert As Boolean = (target_config And &H10) <> 0
                    Dim memread As Boolean = (target_config And &H20) <> 0
                    Dim memwrite As Boolean = (target_config And &H40) <> 0
                    Dim cmd_c8 As Boolean = (target_config And &H80) <> 0
                    If display Then
                        RichLogs("OK", Color.GreenYellow, True, True)
                    End If
                    Return New Dictionary(Of String, Boolean)() From {
                        {"sbc", sbc},
                        {"sla", sla},
                        {"daa", daa},
                        {"epp", epp},
                        {"cert", cert},
                        {"memread", memread},
                        {"memwrite", memwrite},
                        {"cmdC8", cmd_c8}
                    }
                Else
                    If display Then
                        RichLogs("Failed", Color.Red, True, True)
                    Else
                        RichLogs(" get Target Config: ", Color.White)
                        RichLogs("Error", Color.Red, True, True)
                    End If
                End If
            End If
            Return New Dictionary(Of String, Boolean)() From {
                {"sbc", False},
                {"sla", False},
                {"daa", False},
                {"epp", False},
                {"cert", False},
                {"memread", False},
                {"memwrite", False}
            }
        End Function
        Public Function read16(ByVal addr As Object, Optional ByVal dwords As Integer = 1) As List(Of Integer)
            Return read(DirectCast(addr, Integer), dwords, 16)
        End Function
        Public Function read32(ByVal addr As Object, Optional ByVal dwords As Integer = 1) As List(Of Integer)
            Return read(DirectCast(addr, Integer), dwords, 32)
        End Function
        Public Function dump_preloader_ram() As (Byte(), String)
            Dim responsbyte = read32(&H200000, &H10000 / 4)
            If responsbyte Is Nothing Then Return (Nothing, String.Empty)
            Dim data As Byte() = responsbyte.SelectMany(Function(val) CType(BitConverter.GetBytes(val), Byte())).ToArray()
            Dim multiplier = 4096
            Dim idx = data.IndexOf(Encoding.ASCII.GetBytes("MMM" & ChrW(1) & "8" & vbNullChar & vbNullChar & vbNullChar))
            If idx = -1 Then Return (Nothing, String.Empty)
            data = data.Skip(idx).ToArray()
            Dim length = BitConverter.ToInt32(data, &H20)
            data = New Byte() {}
            Dim startidx = idx
            While True
                responsbyte = read32(&H200000 + idx, multiplier)
                If responsbyte Is Nothing Then Return (Nothing, String.Empty)
                data = data.Concat(responsbyte.SelectMany(Function(val) BitConverter.GetBytes(val))).ToArray()
                idx += 4 * multiplier
                ProcessBar1(idx - startidx, length)
                If idx - startidx > length Then Exit While
            End While
            Dim preloader = data.Take(length).ToArray()
            idx = data.IndexOf(Encoding.ASCII.GetBytes("MTK_BLOADER_INFO"))
            If idx = -1 Then Return (Nothing, String.Empty)
            RichLogs("OK", Color.GreenYellow, True, True)
            Dim pathnya = CurDir() & "\data\extension\preloader\"
            Dim dic As DirectoryInfo = New DirectoryInfo(pathnya)
            If Not dic.Exists Then
                dic.Create()
            End If
            Dim filename = Encoding.ASCII.GetString(Enumerable.ToArray(Enumerable.Take(Enumerable.Skip(data, idx + &H1B), &H30))).TrimEnd(ChrW(0))
            File.WriteAllBytes(pathnya & filename, preloader)
            Return (preloader, filename)
        End Function

        Public Function read(ByVal addr As Integer, Optional ByVal dwords As Integer = 1, Optional ByVal length As Integer = 32) As List(Of Integer)
            Dim result As New List(Of Integer)()
            Dim cmd As Cmd = If(length = 16, Cmd.READ16, Cmd.READ32)
            If Not winUsb.echo(CInt(cmd)) Then
                Return Nothing
            End If
            If Not winUsb.echo(addr, 4) Then
                Return Nothing
            End If
            If winUsb.echo(dwords, 4) AndAlso winUsb.readmtk(2).status() <= &HFF Then
                Dim pos As Integer = 0
                Do
                    If pos >= dwords Then
                        Exit Do
                    End If
                    Dim usbread = winUsb.readmtk(4)
                    If usbread Is Nothing Then
                        Return Nothing
                    End If
                    If length = 32 Then
                        result.Add(BitConverter.ToInt32(usbread.Reverse().ToArray(), 0))
                    Else
                        result.Add(BitConverter.ToInt16(usbread.Reverse().ToArray(), 0))
                    End If
                    pos += 1
                Loop While True
                Dim respon() As Byte = winUsb.readmtk(2)
                If respon.status() <= &HFF Then
                    Return result
                End If
            End If
            Return Nothing
        End Function
        Public Function write16(ByVal addr As Object, ByVal dwords As List(Of Integer)) As Boolean
            Return write(DirectCast(addr, Integer), dwords, 16)
        End Function
        Public Function write32(ByVal addr As Object, ByVal dwords As List(Of Integer)) As Boolean
            Return write(DirectCast(addr, Integer), dwords, 32)
        End Function
        Private Function write(ByVal addr As Integer, ByVal values As List(Of Integer), Optional ByVal length As Integer = 32) As Boolean
            Dim cmd As Cmd = If(length = 16, Cmd.WRITE16, Cmd.WRITE32)
            If Not winUsb.echo(CInt(cmd)) Then
                Return False
            End If
            If Not winUsb.echo(addr, 4) Then
                Return False
            End If
            Dim ack = winUsb.echo(values.Count, 4)
            Dim status = winUsb.readmtk(2).status()
            If status > &HFF Then
                Return False
            End If
            If ack AndAlso status <= &H3 Then
                For Each val As Integer In values
                    If Not winUsb.echo(val, 4) Then
                        Exit For
                    End If
                Next val
                status = winUsb.readmtk(2).status()
                If status <= &HFF Then '1
                    Return True
                End If
            End If
            Return False
        End Function
        Private Shared Function prepare_data(ByVal data() As Byte, Optional ByVal sigdata() As Byte = Nothing, Optional ByVal maxsize As Integer = 0) As (Integer, Byte())
            Dim gen_chksum As Integer = 0
            data = data.Take(maxsize).Concat(If(sigdata, New Byte() {})).ToArray()
            If (data.Length + If(sigdata?.Length, 0)) Mod 2 <> 0 Then
                data = data.Concat(New Byte() {0}).ToArray()
            End If
            Dim x As Integer = 0
            Do While x < data.Length
                gen_chksum = gen_chksum Xor BitConverter.ToUInt16(data, x)
                x += 2
            Loop
            If data.Length Mod 2 <> 0 Then
                gen_chksum = gen_chksum Xor data(data.Length - 1)
            End If
            Return (gen_chksum, data)
        End Function
        Public Function jump_da(ByVal addr As Integer) As Boolean
            If Not winUsb.echo(CInt(Cmd.JUMP_DA)) Then
                RichLogs($"Failed", Color.Red, True, True)
                RichLogs($"Info : CMD_JUMP_DA_FAIL!", Color.Red, True, True)
                Return False
            End If
            If Not winUsb.echo(addr, 4) Then
                RichLogs($"Failed", Color.Red, True, True)
                RichLogs($"Info : Write addr Status Code : 0x{addr:X}", Color.Red, True, True)
                Return False
            End If
            If winUsb.readmtk(2).status() <> 0 Then
                RichLogs($"Failed", Color.Red, True, True)
                RichLogs($"Info : Failed ACK!", Color.Red, True, True)
                Return False
            End If
            Return True
        End Function
        ' ----------------------------------------------------------------- Form lib.dll----------------------------------------------------
#Region ""
        Public Function Write32_Conflict(ByVal addr As Object, ByVal dwords As List(Of Integer)) As Boolean
            Return Write_Conflict(DirectCast(addr, Integer), dwords, 32)
        End Function
        Private Function Write_Conflict(ByVal addr As Integer, ByVal values As List(Of Integer), Optional ByVal length As Integer = 32) As Boolean
            Dim cmd As Cmd = If(length = 16, Cmd.WRITE16, Cmd.WRITE32)
            If Not [lib].echo(CInt(cmd)) Then
                Return False
            End If
            If Not [lib].echo(addr, 4) Then
                Return False
            End If
            Dim ack = [lib].echo(values.Count, 4)
            Dim respons = [lib].usbread(2)
            Dim status = respons.status()
            If status > &HFF Then
                Return False
            End If
            If ack AndAlso status <= &H3 Then
                For Each val As Integer In values
                    If Not [lib].echo(val, 4) Then
                        Exit For
                    End If
                Next val
                respons = [lib].usbread(2)
                status = respons.status()
                If status <= &HFF Then '1
                    Return True
                End If
            End If
            Return False
        End Function
        Public Function Read32_Conflict(ByVal addr As Object, Optional ByVal dwords As Integer = 1) As List(Of Integer)
            Return Read_Conflict(DirectCast(addr, Integer), dwords, 32)
        End Function
        Private Function Read_Conflict(ByVal addr As Integer, Optional ByVal dwords As Integer = 1, Optional ByVal length As Integer = 32) As List(Of Integer)
            Dim result As New List(Of Integer)()
            Dim cmd As Cmd = If(length = 16, Cmd.READ16, Cmd.READ32)
            If Not [lib].echo(CInt(cmd)) Then
                Return Nothing
            End If
            If Not [lib].echo(addr, 4) Then
                Return Nothing
            End If
            If Not [lib].echo(dwords, 4) Then
                Return Nothing
            End If
            Dim statusbyte = [lib].usbread(2)
            If statusbyte.status() <= &HFF Then
                Dim pos As Integer = 0
                Do
                    If pos >= dwords Then
                        Exit Do
                    End If
                    Dim readstatus = [lib].usbread(4)
                    If readstatus Is Nothing Then
                        Return Nothing
                    End If
                    If length = 32 Then
                        result.Add(BitConverter.ToInt32(readstatus.Reverse().ToArray(), 0))
                    Else
                        result.Add(BitConverter.ToInt16(readstatus.Reverse().ToArray(), 0))
                    End If
                    pos += 1
                Loop While True
                statusbyte = [lib].usbread(2)
                If statusbyte.status() <= &HFF Then
                    Return result
                End If
            End If
            Return Nothing
        End Function
        Public Function brom_register_access(ByVal address As Integer, ByVal length As Integer, Optional ByVal data() As Byte = Nothing, Optional ByVal check_status As Boolean = True) As Byte()
            Dim mode As Integer = If(data Is Nothing, 0, 1)
            If Not [lib].echo(CInt(Cmd.brom_register_access)) Then
                Return Nothing
            End If
            If Not [lib].echo(mode, 4) Then
                Return Nothing
            End If
            If Not [lib].echo(address, 4) Then
                Return Nothing
            End If
            If Not [lib].echo(length, 4) Then
                Return Nothing
            End If
            Dim statusbytes = [lib].usbread(2)
            Dim status As UShort = BitConverter.ToUInt16(statusbytes, 0)
            If status <> 0 Then
                Return Nothing
            End If
            If mode = 0 Then
                data = [lib].usbread(length)
            Else
                [lib].usbwrite(data.Take(length).ToArray())
            End If
            If check_status Then
                statusbytes = [lib].usbread(2)
                status = BitConverter.ToUInt16(statusbytes, 0)
                If status <> 0 Then
                    Return Nothing
                End If
            End If
            Return data
        End Function
        Public Function jump_da_async(ByVal addr As Integer) As Boolean
            If Not [lib].echo(CInt(Cmd.JUMP_DA)) Then
                Return False
            End If
            If Not [lib].echo(addr, 4) Then
                Return False
            End If
            Dim status = [lib].usbread(2)
            If status.status() <> 0 Then
                Return False
            End If
            status = [lib].usbread(1)
            If status.status() <> CInt(Cmd.ASYNC_DA) Then
                Return False
            End If
            Return True
        End Function
        Public Function send_da_async(ByVal address As Integer, ByVal sizeda As Integer, ByVal sig_len As Integer, ByVal dadata() As Byte) As Boolean
            Dim xnx = prepare_data(dadata.Take(dadata.Length - sig_len).ToArray(), dadata.Skip(dadata.Length - sig_len).ToArray(), sizeda)
            Dim gen_chksum = xnx.Item1
            Dim Data = xnx.Item2
            If Not [lib].echo(CInt(Cmd.SEND_DA)) Then
                Return False
            End If
            If Not [lib].echo(address, 4) Then
                Return False
            End If
            If Not [lib].echo(Data.Length, 4) Then
                Return False
            End If
            If Not [lib].echo(sig_len, 4) Then
                Return False
            End If
            Dim status = [lib].usbread(2)
            If status.status() <> &H0 Then
                Return False
            End If
            Dim pos As Integer = 0
            Dim bytestowrite As Integer = Data.Length
            Do While bytestowrite > 0
                Dim size = Math.Min(bytestowrite, &H20000)
                If Not [lib].usbwrite(Data.Skip(pos).Take(size).ToArray()) Then
                    Return False
                End If
                pos += size
                bytestowrite -= size
            Loop
            status = [lib].usbread(2)
            Dim chk_sum = status.status()
            If gen_chksum <> chk_sum AndAlso chk_sum <> &H0 Then
                Return False
            End If
            status = [lib].usbread(2)
            If status.status() <> &H0 Then
                Return False
            End If
            Return True
        End Function
#End Region ';
        ' ----------------------------------------------------------------- Form lib.dll---------------------------------------------------- 
        Public Function send_root_cert(ByVal cert() As Byte) As Boolean
            Dim xnx = prepare_data(cert, New Byte() {}, cert.Length)
            Dim gen_chksum = xnx.Item1
            Dim Data = xnx.Item2
            If Not winUsb.echo(CInt(Cmd.SEND_CERT)) Then
                Return False
            End If
            winUsb.writemtk(BitConverter.GetBytes(Data.Length).Reverse().ToArray())
            Dim status = winUsb.readmtk(4).status()
            If &H0 <= status AndAlso status <= &HFF Then
                Dim pos As Integer = 0
                Dim bytestowrite As Integer = Data.Length
                Do While bytestowrite > 0
                    Dim size = Math.Min(bytestowrite, &H20000)
                    If Not winUsb.writemtk(Data.Skip(pos).Take(size).ToArray()) Then
                        Return False
                    End If
                    pos += size
                    bytestowrite -= size
                Loop
                Dim chk_sum = winUsb.readmtk(2).status()
                If gen_chksum <> chk_sum AndAlso chk_sum <> &H0 Then
                    Return False
                End If
                If winUsb.readmtk(2).status() <> &H0 Then
                    Return False
                End If
                Return True
            End If
            Return False
        End Function

        Public Function send_auth(ByVal auth() As Byte) As Boolean
            Dim xnx = prepare_data(auth, New Byte() {}, auth.Length)
            Dim gen_chksum = xnx.Item1
            Dim Data = xnx.Item2
            If Not winUsb.echo(CInt(Cmd.SEND_AUTH)) Then
                Return False
            End If
            winUsb.writemtk(BitConverter.GetBytes(Data.Length).Reverse().ToArray())
            Dim status = winUsb.readmtk(4).status()
            If status <> Data.Length Then
                Return False
            End If
            status = winUsb.readmtk(2).status()
            If status < &HFF Then
                Dim pos As Integer = 0
                Dim bytestowrite As Integer = Data.Length
                Do While bytestowrite > 0
                    Dim size = Math.Min(bytestowrite, &H10000)
                    If Not winUsb.writemtk(Data.Skip(pos).Take(size).ToArray()) Then
                        Return False
                    End If
                    pos += size
                    bytestowrite -= size
                Loop
                Dim chk_sum = winUsb.readmtk(2).status()
                If gen_chksum <> chk_sum AndAlso chk_sum <> &H0 Then
                    Return False
                End If
                If winUsb.readmtk(2).status() <> &H0 Then
                    Return False
                End If
                Console.WriteLine("auth accepted")
                Return True
            ElseIf status = &H1D0C Then
                Console.WriteLine("No auth needed.")
            Else
                Console.WriteLine($"Send auth error: {status}")
            End If
            Return False
        End Function

        Public Function preloader_crash_da(ByVal address As Integer, ByVal sizeda As Integer, ByVal sig_len As Integer, ByVal dadata() As Byte) As Boolean
            Dim xnx = prepare_data(dadata.Take(dadata.Length - sig_len).ToArray(), dadata.Skip(dadata.Length - sig_len).ToArray(), sizeda)
            Dim gen_chksum = xnx.Item1
            Dim Data = xnx.Item2
            If Not winUsb.echo(CInt(Cmd.SEND_DA)) Then
                Return False
            End If
            If Not winUsb.echo(address, 4) Then
                Return False
            End If
            If Not winUsb.echo(Data.Length, 4) Then
                Return False
            End If
            If Not winUsb.echo(sig_len, 4) Then
                Return False
            End If
            If winUsb.readmtk(2).status() <> &H0 Then
                Return False
            End If
            Dim pos As Integer = 0
            Dim bytestowrite As Integer = Data.Length
            Do While bytestowrite > 0
                Dim size = Math.Min(bytestowrite, &H10000)
                If Not winUsb.writemtk(Data.Skip(pos).Take(size).ToArray()) Then
                    Return False
                End If
                pos += size
                bytestowrite -= size
            Loop
            Dim chk_sum = winUsb.readmtk(2).status()
            If gen_chksum <> chk_sum AndAlso chk_sum <> &H0 Then
                Return False
            End If
            If winUsb.readmtk(2).status() <> &H0 Then
                Return False
            End If
            Return True
        End Function
        Public Function send_da(ByVal address As Integer, ByVal sizeda As Integer, ByVal sig_len As Integer, ByVal dadata() As Byte) As Boolean
            Dim xnx = prepare_data(dadata.Take(dadata.Length - sig_len).ToArray(), dadata.Skip(dadata.Length - sig_len).ToArray(), sizeda)
            Dim gen_chksum = xnx.Item1
            Dim Data = xnx.Item2
            If Not winUsb.echo(CInt(Cmd.SEND_DA)) Then
                RichLogs("Failed", Color.Red, True, True)
                RichLogs($"Info : CMD_SEND_DA_FAIL", Color.Red, True, True)
                Return False
            End If
            If Not winUsb.echo(address, 4) Then
                RichLogs("Failed", Color.Red, True, True)
                RichLogs($"Info : Failed to to write address Status Code : 0x{address:X}", Color.Red, True, True)
                Return False
            End If
            If Not winUsb.echo(Data.Length, 4) Then
                RichLogs("Failed", Color.Red, True, True)
                RichLogs($"Info : Failed to to write Length Status Code : 0x{Data.Length:X}", Color.Red, True, True)
                Return False
            End If
            If Not winUsb.echo(sig_len, 4) Then
                RichLogs("Failed", Color.Red, True, True)
                RichLogs($"Info : Failed to to write sig_len Status Code : 0x{sig_len:X}", Color.Red, True, True)
                Return False
            End If
            Dim status = winUsb.readmtk(2)
            Console.WriteLine($"send_da: {status.status()} {status.status():x} {status.BytesToString()}")
            If status.status() = &H1D0D Then
                RichLogs("Failed", Color.Red, True, True)
                If Not handle_sla(isbrom:=config.is_brom) Then
                    Return False
                End If
                status = BitConverter.GetBytes(0)
            End If
            Dim hs = status.status()
            Console.WriteLine($"send_da: {hs}")
            If hs <> &H0 Then
                RichLogs("Failed", Color.Red, True, True)
                RichLogs($"Info : Failed to Ack Status Code : 0x{hs:X}", Color.Red, True, True)
                Return False
            End If
            Dim pos As Integer = 0
            Dim bytestowrite As Integer = Data.Length
            Do While bytestowrite > 0
                Dim size = Math.Min(bytestowrite, winUsb.devices.max_to_write)
                If Not winUsb.writemtk(Data.Skip(pos).Take(size).ToArray()) Then
                    RichLogs("Failed", Color.Red, True, True)
                    RichLogs($"Info : Failed to Write Status Code : 0x{bytestowrite:X}", Color.Red, True, True)
                    Return False
                End If
                pos += size
                bytestowrite -= size
                Console.WriteLine($"final: {pos} {pos:x}")
            Loop
            Dim chk_sum = winUsb.readmtk(2).status()
            If gen_chksum <> chk_sum AndAlso chk_sum <> &H0 Then
                RichLogs("Failed", Color.Red, True, True)
                RichLogs($"Info : DA checksum mismatched Status Code : 0x{chk_sum:X}", Color.Red, True, True)
                Return False
            End If
            Data = winUsb.readmtk(2)
            Console.WriteLine($"send_da: {Data.status()}")
            If Data.status() <> &H0 Then
                RichLogs("Failed", Color.Red, True, True)
                RichLogs($"Info : Send DA Verifed Status Code : 0x{Data.status():X}", Color.Red, True, True)
                Return False
            End If
            Return True
        End Function
        Public Function sla_readnew(Optional ByVal isbrom As Boolean = True) As Boolean
            If Not winUsb.echo(CInt(Cmd.CMD_E9)) Then
                RichLogs("Failed", Color.Red, True, True)
                RichLogs($"Info : Failed to to write : 0xE9", Color.Red, True, True)
                Return False
            End If
            If Not winUsb.echo(CInt(Cmd.CMD_02)) Then
                RichLogs("Failed", Color.Red, True, True)
                RichLogs($"Info : Failed to to write : 0xE9", Color.Red, True, True)
                Return False
            End If
            Dim status = winUsb.readmtk(2).status()
            Console.WriteLine($"sla_status: {status} {status:X}")
            If status = &H7017 Then
                RichLogs($"Checking for BROM Settings...", Color.White)
                RichLogs("OK", Color.GreenYellow, True, True)
                Return True
            End If
            Dim length = winUsb.readmtk(4).status()
            Dim challenge = winUsb.readmtk(length)
            Dim token = Convert.ToBase64String($"0200000001340220{config.socid}0310{challenge.Take(16).ToArray().BytesToString()}".HexToBytes()).UrlEncode()
            Console.WriteLine($"token: 0200000001340220{config.socid}0310{challenge.Take(16).ToArray().BytesToString()}")
            Dim name = "SLA_NEW"
            Dim mtk As Integer = 8
            Dim credit = prices_list.mtkv5.Item1
            If User_List.Patch = "auth-v2" Then
                mtk = 8
                credit = prices_list.TANZANITE.Item1
                name = "FLASH_UNLOCK_TANZANITE_GOYA_KLIMT"
            ElseIf User_List.Patch = "auth-v22" Then
                mtk = 10
                credit = prices_list.MALACHITE_OLD.Item1
                name = "FLASH_UNLOCK_MALACHITE_OLD"
            ElseIf User_List.Patch = "auth-v12" Then
                mtk = 8
                credit = prices_list.DEGAS.Item1
                name = "FLASH_UNLOCK_DEGAS_ROTHKO"
            End If
            RichLogs(" ⦁ Service Name : ", Color.White)
            RichLogs($" {name}", Color.DeepSkyBlue, True, True)
            RichLogs(" ⦁ Service ID : ", Color.White)
            RichLogs($" {mtk}", Color.DeepSkyBlue, True, True)
            RichLogs(" ⦁ Price : ", Color.White)
            RichLogs($" {credit}", Color.DeepSkyBlue, True, True)
            RichLogs(" ⦁ Project Name : ", Color.White)
            RichLogs($" {User_List.Model.Replace("[", "").Replace("]", "")}", Color.DeepSkyBlue, True, True)
            RichLogs(" ⦁ Platfrom Name : ", Color.White)
            RichLogs($" {User_List.Platform}", Color.DeepSkyBlue, True, True)
            RichLogs($"Authorizing for BROM Settings...", Color.White)
            Dim result As DialogResult = XtraMessageBox.Show($"This Method Uses Credit: {credit & vbNewLine}Are you sure you want to continue?", Main.namesoftware, MessageBoxButtons.YesNo, MessageBoxIcon.Information)
            If result = DialogResult.No Then
                RichLogs($"Failed", Color.Red, True, True)
                RichLogs($"Info : User Canceled!", Color.Red, True, True)
                Return False
            End If
            If User_Reg.Login.Credit > 0 AndAlso User_Reg.Login.Credit - credit >= 0 Then
                Dim crow = OOps.loplop(token, name, mtk)
                Dim success = crow.Item1
                Dim auth = crow.Item2
                If Not success Then
                    Return False
                End If
                Dim resplen = auth.Length
                If Not winUsb.writemtk(BitConverter.GetBytes(resplen).Reverse().ToArray()) Then
                    RichLogs("Failed", Color.Red, True, True)
                    RichLogs($"Info : Failed to write resplen : Auth!", Color.Red, True, True)
                    Return False
                End If
                Dim rlen = winUsb.readmtk(4).status()
                If resplen = rlen Then
                    status = winUsb.readmtk(2).status()
                Else
                    RichLogs("Failed", Color.Red, True, True)
                    RichLogs($"Info : Failed to read resplen : 0x{status:x}", Color.Red, True, True)
                    Return False
                End If
                If status <> &H0 Then
                    RichLogs("Failed", Color.Red, True, True)
                    RichLogs($"Info : Failed to ack resplen : 0x{status:x}", Color.Red, True, True)
                    Return False
                End If
                Dim pos As Integer = 0
                Do
                    If Not winUsb.writemtk(auth) Then
                        RichLogs("Failed", Color.Red, True, True)
                        RichLogs($"Info : Failed to write auth data", Color.Red, True, True)
                        Return False
                    End If
                    status = winUsb.readmtk(2).status()
                    pos += 1
                    If status = &H0 Or pos = 3 Then
                        Exit Do
                    End If
                    Delay(2.5)
                    Console.WriteLine($"status: {status:x}")
                Loop While True
                If status <> &H0 Then
                    RichLogs("Failed", Color.Red, True, True)
                    RichLogs($"Info : Failed to Write Auth data Respon : 0x{status:x}", Color.Red, True, True)
                    Return False
                End If
                RichLogs("OK", Color.GreenYellow, True, True)
                Return True
            Else
                RichLogs("Failed", Color.Red, True, True)
                RichLogs($"Info : Credit Balance Not Enough!", Color.Red, True, True)
                Return False
            End If
        End Function
        Public Function handle_sla_Other(Optional ByVal isbrom As Boolean = True) As Boolean
            RichLogs($"Checking for BROM Settings...", Color.White)
            If Not winUsb.echo(CInt(Cmd.SLA)) Then
                RichLogs("Failed", Color.Red, True, True)
                RichLogs($"Info : Failed to to write : 0xE3", Color.Red, True, True)
                Return False
            End If
            Dim status = winUsb.readmtk(2).status()
            Console.WriteLine($"sla_status: {status} {status:X}")
            If status = &H7017 Then
                RichLogs("OK", Color.GreenYellow, True, True)
                Return True
            End If
            RichLogs($"Authorizing for BROM Settings...", Color.White)
            Dim length = winUsb.readmtk(4).status()
            Dim challenge = winUsb.readmtk(length)
            Dim auth As Byte() = "2BB96A8F9CDC4FC3F870C4DFF7DED0C6E6CD4BCA3666CADDD4F585B3FE497941AE049DBFBCFB36267D7E0D3E6E491D5B070E6756E9C1439D637F92F41385583AF36B0A879097037BF3F1431A82E8639D695C89386034DB01D650A7D0215B7E1A3CCECE1EB3185C806B0935A0B964805C86B1AAF3C1C739EA73F9A6D8C55812270A1B550CF8BBF4A6F2C540DBCA6B965B4EA0DE1BBD3DDB19E270AD151381331D8CB761FF3127B4ABC9AF0014A45201739EEAC9C6ADFBC0A7842E13938907967ACBCDC1CCFD9B6CD99B78AE4C73AB8E0CA15E1A086020BB4C9B5B76AF891FD4BE0FA7F0655868D699C04350668226364D444BAAA1710CCADF3725BFADB0F54BA6".HexToBytes()
            If User_List.Patch = "auth-v7" Then
                auth = "554E4C4F434B544F4F4C5A51363734384852464639313547364A3556353048574D42365343575959464E47545A4C5841324832554C4D303343375347314E504D574A35384D5947504A5943553436353754524B524B574248365A4D4A58535657565552424255304A4B5842514C394B563931574533414B504C31454853454E504E354E30554A4C3342534D42504830375A4351425A4138454E4559534531464E4E5A55424B3656565A5531485351475242424E333742545754304E4D5650354C564E44415838334A35324B564757323753464C544E4743554E595550424448525654345A4156374841594C374C43465A375A413141504D534E38000000000000".HexToBytes()
            ElseIf User_List.Patch = "auth-v6" Then
                auth = "46177D7539E98DF6D6FF46C2E5BB459A059F91E5100EA9AE5908804F009E339372BD94D937C366B0320CD58ED905997D2D529E6285E3358EDE178C33BDD067295F4B18E701C39B96A7B6F4C8B8CE3DAC115BAF30254561CC5A64FB9FDCD45A28F7058EBC0A707EC5146C296FF72E7C33C0CC254A2F2A78F6C7BD9D2692B2145C2334A10BEE6D8B9303D8F368E630B49AA2C783A170A5449F7E9DCFF8C8EA8690F05B6F3ED4D3DED5B1FAB30A82E93FBFC91D3B4F03728597AB27E3A4F06600D76FA0D50DE3D8BAD6E0CF45654DBA23121F601130C2AB61B3F4C867E5BC0FD6B25C3F9FEBCD1B3393EF6406AF8C440CE3454C3689AE88405F8A2B875EC0C32A9B".HexToBytes()
            End If
            Dim resplen = auth.Length
            If Not winUsb.writemtk(BitConverter.GetBytes(resplen).Reverse().ToArray()) Then
                RichLogs("Failed", Color.Red, True, True)
                RichLogs($"Info : Failed to to write resplen Auth!", Color.Red, True, True)
                Return False
            End If
            Dim rlen = winUsb.readmtk(4).status()
            If resplen = rlen Then
                status = winUsb.readmtk(2).status()
            Else
                RichLogs("Failed", Color.Red, True, True)
                RichLogs($"Info : Failed to to read resplen Auth!", Color.Red, True, True)
                Return False
            End If
            If status <> &H0 Then
                RichLogs("Failed", Color.Red, True, True)
                RichLogs($"Info : Failed to to read resplen Auth!", Color.Red, True, True)
                Return False
            End If
            Dim pos As Integer = 0
            Do
                If Not winUsb.writemtk(auth) Then
                    RichLogs("Failed", Color.Red, True, True)
                    RichLogs($"Info : Failed to to Write auth data", Color.Red, True, True)
                    Return False
                End If
                status = winUsb.readmtk(2).status()
                pos += 1
                If status = &H0 Or pos = 3 Then
                    Exit Do
                End If
                Delay(2.5)
                Console.WriteLine($"status: {status:x}")
            Loop While True
            If status <> &H0 Then
                RichLogs("Failed", Color.Red, True, True)
                RichLogs($"Info : Send SLA Failed!", Color.Red, True, True)
                Return False
            End If
            RichLogs("OK", Color.GreenYellow, True, True)
            Return True
        End Function
        Public Function handle_sla(Optional ByVal isbrom As Boolean = True) As Boolean
            If Not winUsb.echo(CInt(Cmd.SLA)) Then
                RichLogs("Failed", Color.Red, True, True)
                RichLogs($"Info : Failed to to write : 0xE3", Color.Red, True, True)
                Return False
            End If
            Dim status = winUsb.readmtk(2).status()
            Console.WriteLine($"sla_status: {status} {status:X}")
            If status = &H7017 Then
                RichLogs($"Checking for BROM Settings...", Color.White)
                RichLogs("OK", Color.GreenYellow, True, True)
                Return True
            End If
            Dim length = winUsb.readmtk(4).status()
            Dim challenge = winUsb.readmtk(length)
            Console.WriteLine($"token: 0200000001340220{config.socid}0310{challenge.BytesToString()}")
            Dim token = Convert.ToBase64String($"0200000001340220{config.socid}0310{challenge.BytesToString()}".HexToBytes()).UrlEncode()
            Dim mtk As String = "mtk_v5"
            Dim credit As Double = prices_list.mtkv5.Item1
            If DirectCast(config.chipconfig.damode, Integer) = DAmodes.XML Then
                mtk = "mtk_v6old"
                credit = prices_list.mtkv6old.Item1
            End If
            RichLogs($"Authorizing for BROM Settings...", Color.White)
            Dim result As DialogResult = XtraMessageBox.Show($"This Method Uses Credit: {credit & vbNewLine}Are you sure you want to continue?", Main.namesoftware, MessageBoxButtons.YesNo, MessageBoxIcon.Information)
            If result = DialogResult.No Then
                RichLogs($"Failed", Color.Red, True, True)
                RichLogs($"Info : User Canceled!", Color.Red, True, True)
                Return False
            End If
            If User_Reg.Login.Credit > 0 AndAlso User_Reg.Login.Credit - credit >= 0 Then
                Console.WriteLine($"token lengh: {token.Length}")
                Dim crow = OOps.loplop(token, mtk, prices_list.mtkv5.Item2)
                Dim success = crow.Item1
                Dim auth = crow.Item2
                If Not success Then
                    Return False
                End If
                Dim resplen = auth.Length
                If Not winUsb.writemtk(BitConverter.GetBytes(resplen).Reverse().ToArray()) Then
                    RichLogs("Failed", Color.Red, True, True)
                    RichLogs($"Info : Failed to to write resplen Auth!", Color.Red, True, True)
                    Return False
                End If
                Dim rlen = winUsb.readmtk(4).status()
                If resplen = rlen Then
                    status = winUsb.readmtk(2).status()
                Else
                    RichLogs("Failed", Color.Red, True, True)
                    RichLogs($"Info : Failed to to read resplen Auth! Status:0x{rlen:x}", Color.Red, True, True)
                    Return False
                End If
                If status <> &H0 Then
                    RichLogs("Failed", Color.Red, True, True)
                    RichLogs($"Info : Failed to to ack resplen Status:0x{status:x}", Color.Red, True, True)
                    Return False
                End If
                Dim pos As Integer = 0
                Do
                    If Not winUsb.writemtk(auth) Then
                        RichLogs("Failed", Color.Red, True, True)
                        RichLogs($"Info : Failed to to Write auth data", Color.Red, True, True)
                        Return False
                    End If
                    status = winUsb.readmtk(2).status()
                    pos += 1
                    If status = &H0 Or pos = 3 Then
                        Exit Do
                    End If
                    Delay(2.5)
                    Console.WriteLine($"status: {status:x}")
                Loop While True
                If status <> &H0 Then
                    RichLogs("Failed", Color.Red, True, True)
                    RichLogs($"Info : Failed to Write Auth data Respon : 0x{status:x}", Color.Red, True, True)
                    Return False
                End If
                RichLogs("OK", Color.GreenYellow, True, True)
                Return True
            Else
                RichLogs("Failed", Color.Red, True, True)
                RichLogs($"Info : Credit Balance Not Enough!", Color.Red, True, True)
                Return False
            End If
        End Function
    End Class
End Namespace
