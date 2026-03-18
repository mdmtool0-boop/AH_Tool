
Imports System.IO
Imports System.IO.Compression
Imports System.Runtime.InteropServices
Imports System.Runtime.InteropServices.ComTypes
Imports System.Text
Imports AH_Tools.AH_Tools.advanced
Imports AH_Tools.AH_Tools.Mediatek.config
Imports AH_Tools.AH_Tools.Mediatek.library
Imports AH_Tools.AH_Tools.Mediatek.library.DA
Imports AH_Tools.AH_Tools.Mediatek.library.DA.dalegacy
Imports AH_Tools.AH_Tools.Mediatek.library.DA.xflash
Imports AH_Tools.AH_Tools.Mediatek.library.DA.xml
Imports AH_Tools.AH_Tools.Mediatek.Meta
Imports AH_Tools.AH_Tools.usb
Imports AH_Tools.ColokToolUI
Imports DevExpress.Office
Imports DevExpress.XtraBars.Docking2010.Views.Widget
Imports DevExpress.XtraEditors
Imports libraryusb.libclass
Imports Newtonsoft.Json.Linq
Imports SharpExt4

Namespace AH_Tools.Mediatek
    Public Class Thread_Handelmtk
        Private gptrepair As Boolean = False
        Public download As New List(Of Byte())()
        Public preloader As mtk_preloader
        Public config As mtk_config
        Public mtk As mtk_class
        Public da_handle As mtk_da_handler
        Public daloader As mtk_daloader
        Public daconfig As daconfig
        Public daxflash As xflash_lib
        Public dalegacy As dalegacy_lib
        Public daxml As DAXML
        Public emi_name As String = String.Empty
        Public Property preloadata As Byte() = Nothing
        Public Property preloaderemi As Byte() = Nothing
        Public preloaderfile As String = String.Empty
        Public partentries As (Byte(), gpt)
        Public emiserver As String = String.Empty
        Public newgpt As gprparse
        Public scatter As generad_scatter
        Private [lib] As [lib]
        Public Sub New()
            Me.config = New mtk_config()
            Me.preloader = New mtk_preloader(config)
            Me.daloader = New mtk_daloader()
            Me.mtk = New mtk_class(Me)
            Me.daconfig = New daconfig(config)
            config.set_da_config(daconfig)
            Me.daloader.daconfig = daconfig
            Me.da_handle = New mtk_da_handler(mtk)
            daxflash = New xflash_lib(Me, mtk, daconfig)
            dalegacy = New dalegacy_lib(mtk, daconfig)
            Me.daxml = New DAXML(mtk, daconfig)
            newgpt = New gprparse()
            scatter = New generad_scatter()
            preloaderemi = Nothing
            emi_name = String.Empty
            [lib] = New [lib]()
        End Sub
        Public Sub set_da_config()
            Me.config = New mtk_config()
            Me.preloader = New mtk_preloader(config)
            Me.daloader = New mtk_daloader()
            Me.mtk = New mtk_class(Me)
            Me.daconfig = New daconfig(config)
            config.set_da_config(daconfig)
            Me.daloader.daconfig = daconfig
            Me.da_handle = New mtk_da_handler(mtk)
            daxflash = New xflash_lib(Me, mtk, daconfig)
            dalegacy = New dalegacy_lib(mtk, daconfig)
            Me.daxml = New DAXML(mtk, daconfig)
            [lib] = New [lib]()
        End Sub
        Public Function meta_ets(ByVal port As String, bypass As Boolean) As Boolean
            set_da_config()
            If Not winUsb.serial_handshake() Then
                RichLogs("Failed", Color.Red, True, True)
                RichLogs("Failed to handshake", Color.Red, True, True)
                Return False
            End If
            RichLogs("OK", Color.GreenYellow, True, True)
            ProcessLog("Reading hardware info...")
            RichLogs("Reading hardware info...", Color.White)
            If preloader.init(bypass).hasilnya Then
                If preloader.Send_MetaEts() Then
                    Return True
                End If
            End If
            RichLogs("Failed", Color.Red, True, True)
            Return False
        End Function
        Public Function meta_brom(ByVal port As String, bypass As Boolean) As Boolean
            set_da_config()
            If Not winUsb.serial_handshake() Then
                RichLogs("Failed", Color.Red, True, True)
                RichLogs("Failed to handshake", Color.Red, True, True)
                Return False
            End If
            RichLogs("OK", Color.GreenYellow, True, True)
            ProcessLog("Reading hardware info...")
            RichLogs("Reading hardware info...", Color.White)
            Dim initwach = preloader.init(bypass)
            If mtk.config.is_brom Then
                ProcessLog("BROM-Mode Bypass security...")
                RichLogs("BROM-Mode Bypass security... ", Color.White)
                Try
                    If Not bypaster(DirectCast(config.chipconfig.dacode, Integer)) Then
                        RichLogs("Failed", Color.Red, True, True)
                        Return False
                    End If
                Catch
                    [lib].IsClose()
                    RichLogs("Failed", Color.Red, True, True)
                    Return False
                End Try
                If Not usbstate.finderusb(New List(Of String)() From {"mediatek usb"}, "mediatek usb", 5) Then
                    RichLogs("Failed", Color.Red, True, True)
                    Return False
                End If
                If Not winUsb.IsOpen(usbstate.portcom) Then
                    RichLogs("Failed", Color.Red, True, True)
                    Return False
                End If
                If Not winUsb.serial_handshake() Then
                    RichLogs("Failed", Color.Red, True, True)
                    Return False
                End If
                RichLogs("OK", Color.GreenYellow, True, True)
                If preloader.Send_Meta() Then
                    Return True
                End If
            End If
            RichLogs("Failed", Color.Red, True, True)
            Return False
        End Function
        Public Function Uni_init(ByVal bypass As Boolean, ByVal usbspeed As Boolean, da_select As String, modepl As String) As Boolean
            daxflash.plbypass = bypass
            daxflash.patch = usbstate.isport = usb.port.brom
            daxml.patch = False
            Dim setting = daconfig.settings()
            If setting Is Nothing Then
                RichLogs($"Error at Da (0x{config.chipconfig.dacode:x}) With Models {User_List.Devices} {User_List.Model}", Color.Red, True, True)
                Return False
            End If
            RichLogs("OK", Color.GreenYellow, True, True)
            ProcessLog("Sending 1st DA...")
            RichLogs("Sending 1st DA...", Color.White)
            If DirectCast(config.chipconfig.damode, Integer) = DAmodes.XML Then
                If Not daxml.upload_da_multi(User_List.Brand) Then
                    RichLogs("Failed", Color.Red, False, True)
                    Return False
                End If
            ElseIf DirectCast(config.chipconfig.damode, Integer) = DAmodes.XFLASH Then
                If Not daxflash.upload_da_preloader_auth(da_select, modepl) Then
                    RichLogs("Failed", Color.Red, False, True)
                    Return False
                End If
                If usbspeed Then
                    If Not daxflash.switch_usb_port() Then
                        RichLogs("Failed", Color.Red, False, True)
                    End If
                End If
            ElseIf DirectCast(config.chipconfig.damode, Integer) = DAmodes.LEGACY Then
                If Not dalegacy.upload_da() Then
                    RichLogs("Failed", Color.Red, False, True)
                    Return False
                End If
                If usbspeed Then
                    If Not dalegacy.switch_usb_cmd Then
                        RichLogs("Failed", Color.Red, False, True)
                    End If
                End If
            End If
            Return True
        End Function
        Public Function Da_parse_v2(brand As String) As Boolean
            Try
                Dim type = config.chipconfig.name
                Dim download() = User_Services.programsdata("da", brand & "/V2", $"DA1_{type}.bin")
                If download.Length <= 0 Then
                    RichLogs("Info:failed to download DA1! ", Color.Red, True, True)
                    Return False
                End If
                daconfig.da1 = download
                download = User_Services.programsdata("da", brand & "/V2", $"DA2_{type}.bin")
                If download.Length <= 0 Then
                    RichLogs("Info:failed to download DA2! ", Color.Red, True, True)
                    Return False
                End If
                daconfig.da2 = download
                Return True
            Catch ex As Exception
                Return False
            End Try
        End Function
        Public Function Da_parse_v3(brand As String) As Boolean
            Try
                Dim type = config.chipconfig.name
                If type = "MT6765" Then
                    Dim download() = User_Services.programsdata("da", brand & "/V3", $"DA1_{type}.bin")
                    If download.Length <= 0 Then
                        RichLogs("Info:failed to download DA1! ", Color.Red, True, True)
                        Return False
                    End If
                    daconfig.da1 = download
                    download = User_Services.programsdata("da", brand & "/V3", $"DA2_{type}.bin")
                    If download.Length <= 0 Then
                        RichLogs("Info:failed to download DA2! ", Color.Red, True, True)
                        Return False
                    End If
                    daconfig.da2 = download
                    download = User_Services.programsdata("da", brand & "/V3", $"DA3_{type}.bin")
                    If download.Length <= 0 Then
                        RichLogs("Info:failed to download DA3! ", Color.Red, True, True)
                        Return False
                    End If
                    daconfig.da3 = download
                    daconfig.addresda3 = "A6267C00"
                    daconfig.addressDaloop = "C0F60440"
                    daconfig.addressDaloop2 = "1C570040"
                ElseIf type = "MT6768" Then
                    Dim download() = User_Services.programsdata("da", brand & "/V3", $"DA1_{type}.bin")
                    If download.Length <= 0 Then
                        RichLogs("Info:failed to download DA1! ", Color.Red, True, True)
                        Return False
                    End If
                    daconfig.da1 = download
                    download = User_Services.programsdata("da", brand & "/V3", $"DA2_{type}.bin")
                    If download.Length <= 0 Then
                        RichLogs("Info:failed to download DA2! ", Color.Red, True, True)
                        Return False
                    End If
                    daconfig.da2 = download
                    download = User_Services.programsdata("da", brand & "/V3", $"DA3_{type}.bin")
                    If download.Length <= 0 Then
                        RichLogs("Info:failed to download DA3! ", Color.Red, True, True)
                        Return False
                    End If
                    daconfig.da3 = download
                    daconfig.addresda3 = "A6267C00"
                    daconfig.addressDaloop = "C0F60440"
                    daconfig.addressDaloop2 = "1C570040"
                ElseIf type = "MT6781" Then
                    Dim download() = User_Services.programsdata("da", brand & "/V3", $"DA1_{type}.bin")
                    If download.Length <= 0 Then
                        RichLogs("Info:failed to download DA1! ", Color.Red, True, True)
                        Return False
                    End If
                    daconfig.da1 = download
                    download = User_Services.programsdata("da", brand & "/V3", $"DA2_{type}.bin")
                    If download.Length <= 0 Then
                        RichLogs("Info:failed to download DA2! ", Color.Red, True, True)
                        Return False
                    End If
                    daconfig.da2 = download
                    download = User_Services.programsdata("da", brand & "/V3", $"DA3_{type}.bin")
                    If download.Length <= 0 Then
                        RichLogs("Info:failed to download DA3! ", Color.Red, True, True)
                        Return False
                    End If
                    daconfig.da3 = download
                    daconfig.addresda3 = "A6267C00"
                    daconfig.addressDaloop = "C0F60440"
                    daconfig.addressDaloop2 = "1C570040"
                ElseIf type = "MT6853" Then
                    Dim download() = User_Services.programsdata("da", brand & "/V3", $"DA1_{type}.bin")
                    If download.Length <= 0 Then
                        RichLogs("Info:failed to download DA1! ", Color.Red, True, True)
                        Return False
                    End If
                    daconfig.da1 = download
                    download = User_Services.programsdata("da", brand & "/V3", $"DA2_{type}.bin")
                    If download.Length <= 0 Then
                        RichLogs("Info:failed to download DA2! ", Color.Red, True, True)
                        Return False
                    End If
                    daconfig.da2 = download
                    download = User_Services.programsdata("da", brand & "/V3", $"DA3_{type}.bin")
                    If download.Length <= 0 Then
                        RichLogs("Info:failed to download DA3! ", Color.Red, True, True)
                        Return False
                    End If
                    daconfig.da3 = download
                    daconfig.addresda3 = "A6267C00"
                    daconfig.addressDaloop = "C0F60440"
                    daconfig.addressDaloop2 = "1C570040"
                Else
                    Return False
                End If
                Return True
            Catch ex As Exception
                Return False
            End Try
        End Function
        Public Function process_init(ByVal port As String, ByVal bypass As Boolean, ByVal forcebroom As Boolean, ByVal usbspeed As Boolean, ByVal modepl As Integer, da_select As String) As Boolean
            Try
                ' RichLogs("debugs logs " & usbstate.isport, Color.White, True, True)
                ' RichLogs("debugs logs 1" & usb.port.mediatekda, Color.White, True, True)
                If Form_MTK_Universal.reconectDev = True Then
                    Return True
                End If
                If usbstate.isport = usb.port.mediatekda Then
                    Return True
                End If
                set_da_config()
                RichLogs("Handshaking Device...", Color.White)
                ProcessLog("Handshaking Device...")
                If Not winUsb.IsOpen(port) Then
                    RichLogs("Failed", Color.Red, True, True)
                    RichLogs("Failed to connect Port:" & port, Color.Red, True, True)
                    Return False
                End If
                If Not winUsb.serial_handshake() Then
                    RichLogs("Failed", Color.Red, True, True)
                    RichLogs("Failed to handshake", Color.Red, True, True)
                    Return False
                End If
                RichLogs("OK", Color.GreenYellow, True, True)
                RichLogs("Reading hardware info...", Color.White)
                ProcessLog("Reading hardware info...")
                Dim authinit = preloader.init(bypass:=bypass)
                If authinit.hasilnya Then
                    If forcebroom AndAlso usbstate.isport = usb.port.preloader AndAlso DirectCast(config.chipconfig.damode, Integer) <> DAmodes.XML Then
                        RichLogs("Exploiting device for BROM access... ", Color.White)
                        mtk.exploit.crash_preloader()
                        RichLogs("OK", Color.GreenYellow, True, True)
                        RichLogs("Connecting to device Options... ", Color.White)
                        If Not usbstate.finderusb(New List(Of String)() From {"mediatek usb"}, "mediatek usb", 5) Then
                            If all_woker.worker.CancellationPending Then
                                RichLogs($"Failed", Color.Red, True, True)
                                RichLogs($"Info : User Canceled!", Color.Red, True, True)
                            Else
                                RichLogs($"Failed", Color.Red, True, True)
                                RichLogs($"Info : Device Not Found!", Color.Red, True, True)
                            End If
                            Return False
                        End If
                        If Not winUsb.IsOpen(usbstate.portcom) Then
                            RichLogs("Failed", Color.Red, True, True)
                            RichLogs($"Info : Failed to open port {usbstate.portcom}!", Color.Red, True, True)
                            Return False
                        End If
                        If Not winUsb.serial_handshake() Then
                            RichLogs("Failed", Color.Red, True, True)
                            RichLogs($"Info : Failed to handshake!", Color.Red, True, True)
                            Return False
                        End If
                        RichLogs("OK", Color.GreenYellow, True, True)
                        If Not preloader.init(bypass:=bypass, display:=False).hasilnya Then
                            Return False
                        End If
                    End If
                End If
                If Not authinit.authstaus Then
                    Return False
                End If
                mtk.daloader.patch = False
                If mtk.config.is_brom AndAlso (mtk.config.target_config("sla") Or mtk.config.target_config("daa") Or mtk.config.target_config("sbc")) Then
                    mtk.daloader.patch = True
                End If
                If bypass AndAlso mtk.config.is_brom AndAlso mtk.daloader.patch AndAlso DirectCast(config.chipconfig.damode, Integer) <> DAmodes.XML Then
                    RichLogs("BROM-Mode Bypass security... ", Color.White)
                    ProcessLog("BROM-Mode Bypass security...")
                    Try
                        If Not bypaster(DirectCast(config.chipconfig.dacode, Integer)) Then
                            RichLogs("Failed", Color.Red, True, True)
                            RichLogs($"Info : Failed to Bypass!", Color.Red, True, True)
                            Return False
                        End If
                    Catch
                        [lib].IsClose()
                        RichLogs("Failed", Color.Red, True, True)
                        Return False
                    End Try
                    If Not usbstate.finderusb(New List(Of String)() From {"mediatek usb"}, "mediatek usb", 5) Then
                        If all_woker.worker.CancellationPending Then
                            RichLogs($"Failed", Color.Red, True, True)
                            RichLogs($"Info : User Canceled!", Color.Red, True, True)
                        Else
                            RichLogs($"Failed", Color.Red, True, True)
                            RichLogs($"Info : Device Not Found!", Color.Red, True, True)
                        End If
                        Return False
                    End If
                    If Not winUsb.IsOpen(usbstate.portcom) Then
                        RichLogs("Failed", Color.Red, True, True)
                        RichLogs($"Info : Failed to open port {usbstate.portcom}!", Color.Red, True, True)
                        Return False
                    End If
                    If Not winUsb.serial_handshake() Then
                        RichLogs("Failed", Color.Red, True, True)
                        RichLogs($"Info : Failed to handshake!", Color.Red, True, True)
                        Return False
                    End If
                    RichLogs("OK", Color.GreenYellow, True, True)
                    If mediaset.cmd = flashmode.bypass Then
                        winUsb.IsClose()
                        Return False
                    End If
                    If modepl = 2 Then
                        ProcessLog("Dumping Preloader...")
                        RichLogs("Dumping Preloader...", Color.White)
                        Dim pl = preloader.dump_preloader_ram()
                        preloaderemi = pl.Item1
                        If preloaderemi Is Nothing Then
                            RichLogs("Failed", Color.Red, True, True)
                            RichLogs($"Info : Failed Read preloader!", Color.Red, True, True)
                            RichLogs($"Info : Please select custom EMI or Select Emi Server!", Color.Red, True, True)
                            Return False
                        End If
                    End If
                End If
                If mediaset.useserver Then
                    ProcessLog("Downloading DA...")
                    Dim download() As Byte = Nothing
                    If da_select = "MTK_AllInOne_DA" Then
                        If File.Exists(CurDir() & "\data\da\MTK_AllInOne_DA.bin") Then
                            RichLogs("Reading DA...", Color.White)
                            ProcessLog("Reading DA...")
                            download = File.ReadAllBytes(CurDir() & "\data\da\MTK_AllInOne_DA.bin")
                        Else
                            RichLogs("Downloading DA...", Color.White)
                            download = User_Services.programsdata("da", "AUTO", "MTK_AllInOne_DA.bin")
                            If download.Length <= 0 Then
                                Return False
                            End If
                            File.WriteAllBytes(CurDir() & "\data\da\MTK_AllInOne_DA.bin", download)
                        End If
                    ElseIf da_select = "MTK_AllInOne_Server" Then
                        RichLogs("Downloading DA...", Color.White)
                        download = User_Services.programsdata(User_List.Brand, User_List.Devices + " " + User_List.Model, "download.bin")
                        If download.Length <= 0 Then
                            Return False
                        End If
                    ElseIf da_select = "DA_V6_BROM_G99_BYPASS" Then
                        RichLogs("Downloading DA...", Color.White)
                        download = User_Services.programsdata("da", User_List.Brand & "/G99_BYPASS", $"DA_BR_G99.bin")
                        If download.Length <= 0 Then
                            Return False
                        End If
                    ElseIf da_select = "DA_V6_PL_G99_BYPASS" Then
                        RichLogs("Downloading DA...", Color.White)
                        download = User_Services.programsdata("da", User_List.Brand & "/G99_BYPASS", $"DA_PL_G99.bin")
                        If download.Length <= 0 Then
                            Return False
                        End If
                    ElseIf da_select = "DA_V6_PRELOADER_SLA_BYPASS" Then
                        RichLogs("Downloading DA...", Color.White)
                        download = User_Services.programsdata("da", User_List.Brand & "/Transsion", config.chipconfig.name & ".bin")
                        If download.Length <= 0 Then
                            Return False
                        End If
                    ElseIf da_select = "DA_SAMSUNG_CUSTOM" Then
                        RichLogs("Downloading DA...", Color.White)
                        download = User_Services.programsdata(User_List.Brand, User_List.Devices + " " + User_List.Model, "download.bin")
                        If download.Length <= 0 Then
                            Return False
                        End If
                    ElseIf da_select = "DA_V6_ALL" Then
                        RichLogs("Downloading DA...", Color.White)
                        download = User_Services.programsdata("da", User_List.Brand & "/V6", "download.bin")
                        If download.Length <= 0 Then
                            Return False
                        End If
                    ElseIf da_select = "DA_V6_CUSTOM" Then
                        RichLogs("Downloading DA...", Color.White)
                        download = User_Services.programsdata("da", User_List.Brand & "/V6", "custom.bin")
                        If download.Length <= 0 Then
                            Return False
                        End If
                    ElseIf da_select = "AUTH_PRELOADER_TYPE_1" Then
                        RichLogs("Downloading DA...", Color.White)
                        download = User_Services.programsdata("da", User_List.Brand & "/TYPE_1", config.chipconfig.name & ".bin")
                        If download.Length <= 0 Then
                            Return False
                        End If
                    ElseIf da_select = "AUTH_PRELOADER_TYPE_2" Then
                        RichLogs("Downloading DA...", Color.White)
                        download = User_Services.programsdata("da", User_List.Brand & "/TYPE_2", config.chipconfig.name & ".bin")
                        If download.Length <= 0 Then
                            Return False
                        End If
                    ElseIf da_select = "AUTH_PRELOADER_V1" Then
                        RichLogs("Downloading DA...", Color.White)
                        If User_List.Model = "[SM-A037F]" Then
                            download = User_Services.programsdata("da", User_List.Brand & "/V1", config.chipconfig.name & "_A037F.bin")
                            If download.Length <= 0 Then
                                Return False
                            End If
                        ElseIf User_List.Model = "[SM-A042F]" Then
                            download = User_Services.programsdata("da", User_List.Brand & "/V1", config.chipconfig.name & "_A042F.bin")
                            If download.Length <= 0 Then
                                Return False
                            End If
                        ElseIf User_List.Model = "[SM-A045F]" Then
                            download = User_Services.programsdata("da", User_List.Brand & "/V1", config.chipconfig.name & "_A045F.bin")
                            If download.Length <= 0 Then
                                Return False
                            End If
                        ElseIf User_List.Model = "[SM-A226B]" Then
                            download = User_Services.programsdata("da", User_List.Brand & "/V1", config.chipconfig.name & "_A226B.bin")
                            If download.Length <= 0 Then
                                Return False
                            End If
                        Else
                            download = User_Services.programsdata("da", User_List.Brand & "/V1", config.chipconfig.name & ".bin")
                            If download.Length <= 0 Then
                                Return False
                            End If
                        End If
                    ElseIf da_select = "DA_OPPO_MT6768_2025" Then
                        download = User_Services.programsdata("da", User_List.Brand, "DA_OPPO_MT6768_2025.bin")
                        If download.Length <= 0 Then
                            Return False
                        End If
                    ElseIf da_select = "AUTH_PRELOADER_V2" Then
                        RichLogs("Downloading DA...", Color.White)
                        If Not Da_parse_v2(User_List.Brand) Then
                            RichLogs("Info:DA does not support this device, please select another DA.", Color.Red, True, True)
                            Return False
                        End If
                    ElseIf da_select = "AUTH_PRELOADER_V3" Then
                        RichLogs("Downloading DA...", Color.White)
                        If Not Da_parse_v3(User_List.Brand) Then
                            RichLogs("Info:DA does not support this device, please select another DA.", Color.Red, True, True)
                            Return False
                        End If
                    ElseIf da_select = "AUTH_PRELOADER_V5_SEC2025" Then
                        RichLogs("Downloading DA...", Color.White)
                        download = User_Services.programsdata("da", User_List.Brand & "/V5", "download.bin")
                        If download.Length <= 0 Then
                            Return False
                        End If
                    ElseIf da_select = "MTK_DA_SAMSUNG_ALL_SEC_BROM_2025" Then
                        RichLogs("Downloading DA...", Color.White)
                        download = User_Services.programsdata("da", User_List.Brand, "download.bin")
                        If download.Length <= 0 Then
                            Return False
                        End If
                    End If
                    mediaset.devicesname = $"{User_List.Devices} {User_List.Model}"
                    daconfig.setting_loaders(New List(Of Byte()) From {download})
                Else
                    RichLogs("Reading DA...", Color.White)
                    ProcessLog("Reading DA...")
                    If download.Count <= 0 Then
                        RichLogs("Failed", Color.Red, True, True)
                        RichLogs($"Info : Read Da External Failed Da Nothing!", Color.Red, True, True)
                        Return False
                    End If
                    daconfig.setting_loaders(download)
                End If
                If User_List.Brand = "XIAOMI" Then
                    Return Xiaomi_init(bypass, usbspeed, modepl)
                Else
                    Return Uni_init(bypass, usbspeed, da_select, modepl)
                End If
            Catch ex As Exception
                RichLogs($"Info : {ex.Message}", Color.Red, True, True)
                Return False
            End Try
        End Function
        Public Function Xiaomi_init(ByVal bypass As Boolean, ByVal usbspeed As Boolean, modepl As Integer) As Boolean
            daxflash.plbypass = bypass
            daxflash.patch = usbstate.isport = usb.port.brom
            daxml.patch = False
            Dim setting = daconfig.settings()
            If setting Is Nothing Then
                RichLogs($"Error at Da (0x{config.chipconfig.dacode:x}) With Models {User_List.Devices} {User_List.Model}", Color.Red, True, True)
                Return False
            End If
            RichLogs("OK", Color.GreenYellow, True, True)
            ProcessLog("Sending 1st DA....")
            RichLogs("Sending 1st DA...", Color.White)
            If DirectCast(config.chipconfig.damode, Integer) = DAmodes.XML Then
                If Not daxml.upload_da() Then
                    RichLogs("Failed", Color.Red, False, True)
                    Return False
                End If
            ElseIf DirectCast(config.chipconfig.damode, Integer) = DAmodes.XFLASH Then
                If Not daxflash.upload_da(modepl) Then
                    RichLogs("Failed", Color.Red, False, True)
                    Return False
                End If
                If usbspeed Then
                    If Not daxflash.switch_usb_port() Then
                        RichLogs("Failed", Color.Red, False, True)
                        Return False
                    End If
                End If
            ElseIf DirectCast(config.chipconfig.damode, Integer) = DAmodes.LEGACY Then
                If Not dalegacy.upload_da() Then
                    RichLogs("Failed", Color.Red, False, True)
                    Return False
                End If
                If usbspeed Then
                    If Not dalegacy.switch_usb_cmd Then
                        RichLogs("Failed", Color.Red, False, True)
                    End If
                End If
            End If
            Return True
        End Function
        Private Function bypaster(ByVal code As Integer) As Boolean
            If Not [lib].IsOpen() Then
                Return False
            End If
            Return mtk.exploit.run_payload_async(DirectCast(mtk.config.chipconfig.loader, String))
        End Function
        Public Function get_gpt_partition(ByVal settings As GptSettings, Optional ByVal parttype As String = "user") As (Byte(), gpt)
            RichLogs("Device partition information...", Color.White, True)
            'RichLogs("DEBUG LOGS...", Color.White, True)
            If DirectCast(config.chipconfig.damode, Integer) = DAmodes.XML Then



                Dim xx = daxml.partition.get_gpt(settings, parttype)
                partentries.Item1 = xx.Item1
                partentries.Item2 = xx.Item2


            ElseIf DirectCast(config.chipconfig.damode, Integer) = DAmodes.XFLASH Then
                Dim xx = daxflash.partition.get_gpt(settings, parttype)
                partentries.Item1 = xx.Item1
                partentries.Item2 = xx.Item2
            ElseIf DirectCast(config.chipconfig.damode, Integer) = DAmodes.LEGACY Then
                Dim xx = dalegacy.partition.get_gpt(settings, parttype)
                partentries.Item1 = xx.Item1
                partentries.Item2 = xx.Item2
            End If
            If partentries.Item1 Is Nothing Then
                Return (Nothing, Nothing)
            End If
            For Each part In partentries.Item2.partentries
                If part.name = "pgpt" Or part.name = "sgpt" Then
                Else
                    newgpt.listguid.Add(New gprparse.guid(part.name, $"{part.unique.ToString().Replace("-", "")}"))
                End If
            Next part
            RichLogs("[", Color.White, True)
            RichLogs(partentries.Item2.partentries.Count.ToString(), Color.GreenYellow, True)
            RichLogs("] ", Color.White, True)
            RichLogs("OK", Color.GreenYellow, True, True)
            Return partentries
        End Function
        Private Function deteckpartition(ByVal filename As String) As (Boolean, String, Long, Long)
            If partentries.Item1 Is Nothing Then
                Return (False, String.Empty, -1, -1)
            End If
            For Each part In partentries.Item2.partentries
                If part.name = filename Then
                    Return (True, part.name, CLng(Math.Truncate(part.sector)), CLng(Math.Truncate(part.sectors)))
                End If
            Next part
            Return (False, String.Empty, -1, -1)
        End Function
        Public Function read_sytem_info(Optional display As Boolean = True) As Boolean
            Dim romname As String = String.Join("_", DateTime.Parse(DateTime.Now.ToString()).ToString().Split(Path.GetInvalidFileNameChars()))
            If display Then
                RichLogs("Getting device Info...", Color.White, True)
            End If
            For Each partname As String In New List(Of String)() From {"boot_a", "recovery"}
                Dim tuple = deteckpartition(partname)
                Dim value As Boolean = tuple.Item1
                Dim sector As Long = tuple.Item3
                Dim sectors As Long = tuple.Item4
                'RichLogs("DEBUGS LOGS 1 " & sector, Color.White, True, True)
                'RichLogs("DEBUGS LOGS 2 " & sector, Color.White, True, True)
                If value Then
                    Dim databytes As Byte() = read_by_name(sector * daconfig.pagesize, sectors * daconfig.pagesize, partname, parttype:="user")
                    If databytes Is Nothing Then
                        RichLogs("failed", Color.Red, True, True)
                        Return False
                    End If
                    Dim bootstream As MemoryStream = New MemoryStream(databytes)
                    Using bootstream
                        Dim buffer As Byte() = New Byte(7) {}
                        bootstream.Read(buffer, 0, 8)
                        Dim boot_magic As String = Encoding.ASCII.GetString(buffer)
                        If boot_magic <> "ANDROID!" Then
                            RichLogs("failed", Color.Red, True, True)
                            Return False
                        End If
                        Console.WriteLine($"boot_magic: {boot_magic}")
                        Dim reader As BinaryReader = New BinaryReader(New MemoryStream(databytes))
                        Dim header As bootheader = unpack_reader(Of bootheader)(reader)
                        Console.WriteLine($"uuuuur=0x{header.kernel_addr:x}")

                        Dim baseAddr As UInteger = CUInt(header.kernel_addr - &H8000)


                        Console.WriteLine($"kernel_addr=0x{header.kernel_addr:x}")
                        Console.WriteLine($"ramdisk_addr=0x{header.ramdisk_addr:x}")
                        Console.WriteLine($"second_addr=0x{header.second_addr:x}")
                        Console.WriteLine($"tags_addr=0x{header.tags_addr:x}")
                        Console.WriteLine($"page_size={header.page_size}")
                        Console.WriteLine($"name=""{Encoding.UTF8.GetString(header.name).TrimEnd(Chr(0))}""")
                        Console.WriteLine($"cmdline=""{Encoding.UTF8.GetString(header.cmdline).TrimEnd(Chr(0))}""")
                        bootstream.Seek(header.page_size - Marshal.SizeOf(GetType(bootheader)), SeekOrigin.Current)
                        Dim size As Long = 0
                        While True
                            Dim pageBuffer As Byte() = reader.ReadBytes(header.page_size)
                            bootstream.Read(pageBuffer, 0, pageBuffer.Length)
                            If pageBuffer.SequenceEqual(New Byte(header.page_size - 1) {}) Then
                                Continue While
                            End If
                            reader.BaseStream.Seek(-header.page_size, SeekOrigin.Current)
                            size = bootstream.Position
                            Exit While
                        End While
                        Dim num_header_pages As Long = 1
                        Dim num_kernel_pages = get_number_of_pages(header.kernel_size, header.page_size)
                        Dim ramdisk_offset = header.page_size * (num_header_pages + num_kernel_pages)
                        bootstream.Seek(ramdisk_offset, SeekOrigin.Begin)
                        Dim ramdisk As Byte() = New Byte(header.ramdisk_size - 1) {}
                        bootstream.Read(ramdisk, 0, header.ramdisk_size)
                        Dim tsmigic = ramdisk.Take(3).ToArray()
                        If ramdisk(0) <> &H1F AndAlso ramdisk(1) <> &H8B AndAlso ramdisk(2) <> &H8 Then
                            RichLogs("failed", Color.Red, True, True)
                            Return False
                        End If
                        Dim listsprop = New List(Of String)()
                        Using inflater As New GZipStream(New MemoryStream(ramdisk), CompressionMode.Decompress)
                            Dim decompressed_bytes_read As Integer = 0
                            Dim decompressed_buffer = New Byte(ramdisk.Length - 1) {}
                            Using stream = New MemoryStream()
                                While True
                                    decompressed_bytes_read = inflater.Read(decompressed_buffer, 0, decompressed_buffer.Length)
                                    If decompressed_bytes_read <= 0 Then
                                        Exit While
                                    End If
                                    stream.Write(decompressed_buffer, 0, decompressed_bytes_read)
                                End While
                                Dim cpio As New parse_cpio(stream.ToArray())
                                listsprop = cpio.parsecpio()
                            End Using
                        End Using
                        RichLogs("OK", Color.GreenYellow, True, True)
                        If listsprop.Count > 0 Then
                            Dim filedata = Encoding.UTF8.GetString(My.Resources.qcbuild)
                            For Each kvp As KeyValuePair(Of String, JToken) In JObject.Parse(filedata)
                                Dim main_cmd As String = kvp.Key
                                For Each command As String In CType(kvp.Value, JArray)
                                    Dim info = infolist(listsprop, command)
                                    If Not String.IsNullOrEmpty(info) Then
                                        If main_cmd = " ⦁ Description " Then
                                            romname = String.Join("_", info.Split(Path.GetInvalidFileNameChars())).Replace("_user_release-keys", "").ToUpper() & "_" & romname
                                        End If
                                        If display Then
                                            If main_cmd = " ⦁ Android ver " Then
                                                RichLogs($"{main_cmd}: ", Color.White, False, False)
                                                RichLogs(androidver(info), Color.DeepSkyBlue, True, True)
                                            Else
                                                RichLogs($"{main_cmd}: ", Color.White, False, False)
                                                RichLogs(info, Color.DeepSkyBlue, True, True)
                                            End If
                                        End If
                                        Exit For
                                    End If
                                Next
                            Next
                        End If
                    End Using
                End If
            Next
            Return True
        End Function
        Public Function androidver(ver As String) As String
            Dim dev = "Android " & ver
            If ver = "5.0" Then
                dev = "5.0 [Lollipop]"
            End If
            If ver = "5.0.2" Then
                dev = "5.0.2 [Lollipop]"
            End If
            If ver = "5.1" Then
                dev = "5.1 [Lollipop]"
            End If
            If ver = "5.1.1" Then
                dev = "5.1.1 [Lollipop]"
            End If
            If ver = "6.0" Then
                dev = "6.0 [Marshmallow]"
            End If
            If ver = "6.0.1" Then
                dev = "6.0.1 [Marshmallow]"
            End If
            If ver = "7.1" Then
                dev = "7.1 [Nougat]"
            End If
            If ver = "7.1.0" Then
                dev = "7.1 [Nougat]"
            End If
            If ver = "7.1.2" Then
                dev = "7.1.2 [Nougat]"
            End If
            If ver = "8.0" Then
                dev = "8.0 [Oreo]"
            End If
            If ver = "8.1" Then
                dev = "8.1 [Oreo]"
            End If
            If ver = "8.1.0" Then
                dev = "8.1 [Oreo]"
            End If
            If ver = "8.2.0" Then
                dev = "8.1 [Oreo]"
            End If
            If ver = "9" Then
                dev = "7.1.2 [Pie]"
            End If
            Return dev
        End Function
        Public Function get_number_of_pages(imageSize As Long, pageSize As Long) As Long
            Return (imageSize + pageSize - 1) \ pageSize
        End Function
        Private Function unpack_reader(Of T)(reader As BinaryReader) As T
            Dim bytes() As Byte = reader.ReadBytes(Marshal.SizeOf(GetType(T)))
            Dim handle As GCHandle = GCHandle.Alloc(bytes, GCHandleType.Pinned)
            Dim theStructure As T = DirectCast(Marshal.PtrToStructure(handle.AddrOfPinnedObject(), GetType(T)), T)
            handle.Free()
            Return theStructure
        End Function
        Public Shared Function infolist(allinfolist As List(Of String), search As String) As String
            For Each infos As String In allinfolist
                If infos.StartsWith(search) Then
                    Return infos.Split("="c)(1)
                End If
            Next infos
            Return Nothing
        End Function
        <StructLayout(LayoutKind.Sequential, Pack:=1)>
        Public Structure bootheader
            <MarshalAs(UnmanagedType.ByValArray, SizeConst:=8)>
            Public magic() As Byte
            Public kernel_size As Integer
            Public kernel_addr As UInteger
            Public ramdisk_size As Integer
            Public ramdisk_addr As UInteger
            Public second_size As UInteger
            Public second_addr As UInteger
            Public tags_addr As UInteger
            Public page_size As Integer
            Public dt_size As UInteger
            Public os_version As Integer
            <MarshalAs(UnmanagedType.ByValArray, SizeConst:=16)>
            Public name() As Byte
            <MarshalAs(UnmanagedType.ByValArray, SizeConst:=512)>
            Public cmdline() As Byte
            <MarshalAs(UnmanagedType.ByValArray, SizeConst:=32)>
            Public id4x8() As Byte
        End Structure
        Private Function read_by_name(ByVal addr As Long, ByVal lengh As Long, ByVal filename As String, ByVal parttype As Object) As Byte()
            If DirectCast(config.chipconfig.damode, Integer) = DAmodes.XML Then
                Return daxml.read_by_name(addr, lengh, filename, parttype)
            ElseIf DirectCast(config.chipconfig.damode, Integer) = DAmodes.XFLASH Then
                Return daxflash.read_byte_name(addr, lengh, parttype)
            ElseIf DirectCast(config.chipconfig.damode, Integer) = DAmodes.LEGACY Then
                Return dalegacy.read_tobytes(addr, lengh, parttype)
            End If
            Return New Byte() {}
        End Function
        Private Function get_gpt(ByVal settings As GptSettings, Optional ByVal parttype As String = "user") As (Byte(), gpt)
            If DirectCast(config.chipconfig.damode, Integer) = DAmodes.XML Then
                Return daxml.partition.get_gpt(settings, parttype)
            ElseIf DirectCast(config.chipconfig.damode, Integer) = DAmodes.XFLASH Then
                Return daxflash.partition.get_gpt(settings, parttype)
            ElseIf DirectCast(config.chipconfig.damode, Integer) = DAmodes.LEGACY Then
                Return dalegacy.partition.get_gpt(settings, parttype)
            End If
            Return (Nothing, Nothing)
        End Function
        Private Function format_only(ByVal addr As Long, ByVal lengh As Long, Optional ByVal parttype As Object = Nothing) As Boolean
            If DirectCast(config.chipconfig.damode, Integer) = DAmodes.XML Then
                Return daxml.format_flash(addr, lengh, parttype)
            ElseIf DirectCast(config.chipconfig.damode, Integer) = DAmodes.XFLASH Then
                Return daxflash.format_flash(addr, lengh, parttype)
            ElseIf DirectCast(config.chipconfig.damode, Integer) = DAmodes.LEGACY Then
                Return dalegacy.format_flash(addr, lengh, parttype)
            End If
            Return False
        End Function
        Private Function format_vivo(partname As String, data As Byte()) As Boolean
            Return daxflash.format_vivo(partname, data)
        End Function
        Public Function Readselect(ByVal partlist As List(Of String), save As String, reboot As Boolean) As Boolean
            Dim filetype = mediaset.Scatterxml
            Dim pos = 0
            For i As Integer = 0 To partlist.Count - 1
                Dim xm = deteckpartition(partlist(i))
                Dim value = xm.Item1
                Dim partition = xm.Item2
                Dim sector = xm.Item3
                Dim sectors = xm.Item4
                If value Then
                    RichLogs($"Reading ", Color.White)
                    RichLogs($"{partition}", Color.DeepSkyBlue, True)
                    RichLogs("...", Color.White)
                    If read_partition(sector * daconfig.pagesize, sectors * daconfig.pagesize, partition, save & "/" & partition & ".img", "user") Then
                        scatter.get_partition_txt(daconfig.flashtype.ToUpper(), $"{pos}", partition, $"0x{sector * daconfig.pagesize:X}", $"0x{sectors * daconfig.pagesize:X}", $"{filetype}.txt")
                        If daconfig.flashtype = "ufs" Then
                            scatter.get_partition_xml(daconfig.flashtype.ToUpper(), $"{pos}", partition, $"0x{sector * daconfig.pagesize:X}", $"0x{sectors * daconfig.pagesize:X}", $"{filetype}.xml")
                        End If
                        pos += 1
                        RichLogs("OK", Color.GreenYellow, True, True)
                    Else
                        pos += 1
                        RichLogs("Failed", Color.Red, True, True)
                    End If
                End If
            Next i
            RichLogs("Saving : ", Color.White, False, False)
            RichLink("FILE:" & save & "/" & filetype, Color.DeepSkyBlue)
            If daconfig.flashtype = "ufs" AndAlso File.Exists($"{filetype}.xml") Then
                File.AppendAllText($"{filetype}.xml", "</root>")
            End If
            If reboot Then
                Return rebootNormal()
            End If
            Return reboot
        End Function
        Public Function read_partition(ByVal addr As Long, ByVal lengh As Long, ByVal filename As String, ByVal destination As String, Optional ByVal parttype As Object = Nothing) As Boolean
            If DirectCast(config.chipconfig.damode, Integer) = DAmodes.XML Then
                Return daxml.read_partition(addr, lengh, filename, destination, parttype)
            ElseIf DirectCast(config.chipconfig.damode, Integer) = DAmodes.XFLASH Then
                Return daxflash.read_partition(addr, lengh, filename, destination, parttype)
            ElseIf DirectCast(config.chipconfig.damode, Integer) = DAmodes.LEGACY Then
                Return dalegacy.read_firmware(addr, lengh, destination & "/" & filename, parttype)
            End If
            Return False
        End Function
        Private Function write_sprase(ByVal addr As Long, ByVal lengh As Long, ByVal partname As String, ByVal data As Object, ByVal parttype As Object) As Boolean
            If DirectCast(config.chipconfig.damode, Integer) = DAmodes.XML Then
                Return daxml.FlashDownload(addr, lengh, partname, data, parttype)
            ElseIf DirectCast(config.chipconfig.damode, Integer) = DAmodes.XFLASH Then
                Return daxflash.FlashDownload(addr, lengh, partname, data, parttype)
            ElseIf DirectCast(config.chipconfig.damode, Integer) = DAmodes.LEGACY Then
                Return dalegacy.write_sprase(addr, lengh, partname, data, parttype)
            End If
            Return False
        End Function

        Public Function rebootNormal(Optional ByVal reboot As Boolean = True) As Boolean
            If reboot Then
                RichLogs($"Rebooting devices...", Color.White)
                If DirectCast(config.chipconfig.damode, Integer) = DAmodes.XML Then
                    If daxml.shutdown() Then
                        RichLogs("OK", Color.GreenYellow, True, True)
                    Else
                        RichLogs("Failed", Color.Red, True, True)
                        Return False
                    End If
                ElseIf DirectCast(config.chipconfig.damode, Integer) = DAmodes.XFLASH Then
                    If daxflash.shutdown() Then
                        RichLogs("OK", Color.GreenYellow, True, True)
                    Else
                        RichLogs("Failed", Color.Red, True, True)
                        Return False
                    End If
                ElseIf DirectCast(config.chipconfig.damode, Integer) = DAmodes.LEGACY Then
                    If dalegacy.finish_cmd(1) Then
                        RichLogs("OK", Color.GreenYellow, True, True)
                    Else
                        RichLogs("Failed", Color.Red, True, True)
                        Return False
                    End If
                End If
            End If
            Return reboot
        End Function
        Public Function printpartition(ByVal DatalistView As DataGridView) As Boolean
            RichLogs($"Reading partition... ", Color.White)
            If partentries.Item1 Is Nothing Then
                RichLogs("Failed", Color.Red, True, True)
                Return False
            End If
            Dim partition = partentries.Item2.partentries
            For i As Integer = 0 To partition.Count - 1
                DatalistView.BeginInvoke(CType(Sub()
                                                   If i = 0 Then
                                                       If String.IsNullOrEmpty(emi_name) Then
                                                           DatalistView.Rows.Add(False, "preloader", $"preloader.bin", $"0x0", $"0x{daconfig.boot1size:x}", GetFileSize(daconfig.boot1size), "boot1", $"preloader.bin")
                                                       Else
                                                           DatalistView.Rows.Add(False, "preloader", $"{emi_name}.bin", $"0x0", $"0x{daconfig.boot1size:x}", GetFileSize(daconfig.boot1size), "boot1", $"{emi_name}.bin")
                                                       End If
                                                   End If
                                                   DatalistView.Rows.Add(False, partition(i).name, $"{partition(i).name}.img", $"0x{(partition(i).sector * CUInt(config.pagesize)):X}", $"0x{(partition(i).sectors * CUInt(config.pagesize)):X}", GetFileSize(partition(i).sectors * CUInt(config.pagesize)), "user", $"{partition(i).name}.img")
                                               End Sub, Action))
                ProcessBar1(i, partition.Count)
            Next i
            RichLogs("OK", Color.GreenYellow, True, True)
            Return True
        End Function



        Public Function eraseselect(ByVal partlist As List(Of partitionaddr), Optional ByVal parttype As String = "user") As Boolean

            For i As Integer = 0 To partlist.Count - 1
                If partlist(i).partname = "preloader" Then
                    RichLogs("Formatting ", Color.White, False, False)
                    RichLogs(partlist(i).startlba, Color.DeepSkyBlue, True, False)
                    RichLogs(" ...", Color.White, False, False)
                    If format_only(partlist(i).startlba.Hex(), partlist(i).lateslba.Hex(), "boot1") Then
                        RichLogs("OK", Color.GreenYellow, True, True)
                    Else
                        RichLogs("Failed", Color.Red, True, True)
                    End If
                Else
                    RichLogs("Formatting ", Color.White, False, False)
                    RichLogs(partlist(i).startlba, Color.DeepSkyBlue, True, False)
                    RichLogs(" ...", Color.White, False, False)
                    If format_only(partlist(i).startlba.Hex(), partlist(i).lateslba.Hex(), parttype) Then
                        RichLogs("OK", Color.GreenYellow, True, True)
                    Else
                        RichLogs("Failed", Color.Red, True, True)
                    End If
                End If
            Next i
            Return True
        End Function
        Public Shared Function patchver(dadata As Byte()) As Byte()
            Dim extrax As Byte() = dadata.ToArray()
            Dim patches = New List(Of Byte()) From {
            Encoding.UTF8.GetBytes("Orange State"),
            Encoding.UTF8.GetBytes("Your device has been unlocked And can't be trusted"),
            Encoding.UTF8.GetBytes("Your device has been unlocked and can't be trusted"),
            Encoding.UTF8.GetBytes("dm-verity error"),
            Encoding.UTF8.GetBytes("Android system on your device is corrupted"),
            Encoding.UTF8.GetBytes("Please confirm whether you want to boot in"),
            Encoding.UTF8.GetBytes("EIO mode or RESTART mode"),
            Encoding.UTF8.GetBytes("System will boot with"),
            Encoding.UTF8.GetBytes("RESTART mode automatically after 30 seconds"),
            Encoding.UTF8.GetBytes("(Volume UP)   : EIO mode"),
            Encoding.UTF8.GetBytes("(Volume Down) : RESTART mode"),
            Encoding.UTF8.GetBytes("Your device will shutdown in 5 seconds"),
            Encoding.UTF8.GetBytes("Your device shutdown failed"),
            Encoding.UTF8.GetBytes("Your device will boot in 5 seconds"),
            Encoding.UTF8.GetBytes("Red State"),
            Encoding.UTF8.GetBytes("Your device has failed verification and may not"),
            Encoding.UTF8.GetBytes("work properly"),
            Encoding.UTF8.GetBytes("No-Efuse State"),
            Encoding.UTF8.GetBytes("Your software is efuse, but your device is no-efuse"),
            Encoding.UTF8.GetBytes("Please efuse your device")
        }
            Dim i = 0
            For Each patchval In patches
                Dim idx As Integer = IndexOf(extrax, patchval.ToArray())
                If idx <> -1 Then
                    Dim patch = Enumerable.Repeat(CByte(&H0), patchval.Length).ToArray()
                    Array.Copy(patch, 0, extrax, idx, patch.Length)
                    i += 1
                End If
            Next
            If i = 0 Then
                Return dadata
            Else
                Return extrax
            End If
        End Function
        Public Shared Function IndexOf(data As Byte(), pattern As Byte(), Optional index As Integer = 0) As Integer
            For i = index To data.Length - pattern.Length + 1 - 1
                Dim found = True
                For j = 0 To pattern.Length - 1
                    If data(i + j) <> pattern(j) Then
                        found = False
                        Exit For
                    End If
                Next
                If found Then
                    Return i
                End If
            Next
            Return -1
        End Function
        Public Function SafeFormat(method As String) As Boolean
            Dim newsec As Boolean = False
            If Main.Menu_Mtk.Cmb_Da.Text = "AUTH_PRELOADER_V5_SEC2025" Then
                newsec = True
            Else
                newsec = False
            End If
            Try
                For Each partname As String In New List(Of String)() From {"frp", "persistent"}
                    Dim xm = deteckpartition(partname)
                    Dim value = xm.Item1
                    Dim partition = xm.Item2
                    Dim sector = xm.Item3
                    Dim sectors = xm.Item4
                    If value Then
                        If newsec Then
                            RichLogs($"Formating ", Color.White)
                            RichLogs($"{partition.Replace("frp", "FRP").Replace("persisten", "FRP").Replace("persist", "Account ID").Replace("userdata", "Userdata")}", Color.DeepSkyBlue, True)
                            RichLogs("...", Color.White)
                            Dim dataku = User_Services.programs_download("")
                            If format_vivo(partition, dataku) Then
                                RichLogs("OK", Color.GreenYellow, True, True)
                            Else
                                RichLogs("Failed", Color.Red, True, True)
                            End If
                        Else
                            RichLogs("Formating ", Color.White, False, False)
                            RichLogs("FRP", Color.DeepSkyBlue, True, False)
                            RichLogs("...", Color.White, False, False)
                            If format_only(sector * daconfig.pagesize, sectors * daconfig.pagesize, "user") Then
                                RichLogs("OK", Color.GreenYellow, True, True)
                                Exit For
                            Else
                                RichLogs("Failed", Color.Red, True, True)
                            End If
                        End If
                    End If
                Next
                Dim data(511) As Byte
                If method = 1 Then
                    Array.Clear(data, 0, data.Length)
                    Encoding.ASCII.GetBytes("--wipe_data_only").CopyTo(data, 0)
                    Encoding.ASCII.GetBytes("--reason=MasterClearConfirm").CopyTo(data, &H40)
                    Encoding.ASCII.GetBytes("--locale=en-US").CopyTo(data, &H91)
                Else
                    Array.Clear(data, 0, data.Length)
                    Encoding.ASCII.GetBytes("--wipe_data").CopyTo(data, 0)
                    Encoding.ASCII.GetBytes("--reason=MasterClearConfirm").CopyTo(data, &H40)
                    Encoding.ASCII.GetBytes("--locale=en-US").CopyTo(data, &H91)
                End If
                For Each partname As String In New List(Of String)() From {"para", "misc"}
                    Dim xm = deteckpartition(partname)
                    Dim value = xm.Item1
                    Dim partition = xm.Item2
                    Dim sector = xm.Item3
                    Dim sectors = xm.Item4
                    If value Then
                        If newsec Then
                            RichLogs("Format Data", Color.White, False, False)
                            RichLogs("[Safe]", Color.DeepSkyBlue, True, False)
                            RichLogs("...", Color.White, False, False)
                            If format_vivo(partition, data) Then
                                RichLogs("OK", Color.GreenYellow, True, True)
                            Else
                                RichLogs("Failed", Color.Red, True, True)
                            End If
                        Else
                            RichLogs("Format Data", Color.White, False, False)
                            RichLogs("[Safe]", Color.DeepSkyBlue, True, False)
                            RichLogs("...", Color.White, False, False)
                            If write_sprase(sector * daconfig.pagesize, sectors * daconfig.pagesize, partition, data, "user") Then
                                RichLogs("OK", Color.GreenYellow, True, True)
                                Exit For
                            Else
                                RichLogs("Failed", Color.Red, True, True)
                            End If
                        End If
                    End If
                Next
                Return rebootNormal()
            Catch ex As Exception
                RichLogs($"Failed", Color.Red, True, True)
                RichLogs($"Info : {ex.Message}", Color.Red, True, True)
                Return False
            End Try
        End Function
        Public Function Fixredstate() As Boolean
            Try
                RichLogs("Reading Security Data...", Color.White, False, False)
                For Each partname As String In New List(Of String)() From {"lk", "lk_a", "lk_b"}
                    Dim xm = deteckpartition(partname)
                    Dim value = xm.Item1
                    Dim partition = xm.Item2
                    Dim sector = xm.Item3
                    Dim sectors = xm.Item4
                    If value Then
                        Dim data = read_by_name(sector * daconfig.pagesize, sectors * daconfig.pagesize, partition, "user")
                        Dim databytes As Byte() = data
                        If databytes Is Nothing Then
                            RichLogs("failed", Color.Red, True, True)
                            Return rebootNormal()
                        End If
                        Dim paching = patchver(databytes)
                        If paching IsNot Nothing Then
                            RichLogs("OK", Color.GreenYellow, True, True)
                            RichLogs("Patching Red State... ", Color.White, False, False)
                            If write_sprase(sector * daconfig.pagesize, paching.Length, partition, paching, "user") Then
                                RichLogs("OK", Color.GreenYellow, True, True)
                                Exit For
                            Else
                                RichLogs("Failed", Color.Red, True, True)
                                Exit For
                            End If
                        End If
                    End If
                Next
                Return rebootNormal()
            Catch ex As Exception
                RichLogs($"Failed", Color.Red, True, True)
                RichLogs($"Info : {ex.Message}", Color.Red, True, True)
                Return False
            End Try
        End Function
        Public Function Write_RPMB(data As String) As Boolean
            Try
                RichLogs("Writing RPMB...", Color.White, False, False)
                If DirectCast(config.chipconfig.damode, Integer) = DAmodes.XFLASH Then
                    If Not daxflash.write_rpmb(data) Then
                        Return rebootNormal()
                    End If
                    RichLogs("OK", Color.GreenYellow, True, True)
                Else
                    RichLogs($"Failed", Color.Red, True, True)
                    RichLogs($"Info : Devicve Not Support MTKV6", Color.Red, True, True)
                End If
                Return rebootNormal()
            Catch ex As Exception
                RichLogs($"Failed", Color.Red, True, True)
                RichLogs($"Info : {ex.Message}", Color.Red, True, True)
                Return False
            End Try
        End Function
        Public Function GenerateKeys() As Boolean
            Try
                RichLogs("Checking Connection...", Color.White, False, False)
                If DirectCast(config.chipconfig.damode, Integer) = DAmodes.XFLASH Then
                    If Not daxflash.GenerateKeys() Then
                        RichLogs("Failed", Color.Red, True, True)
                        Return rebootNormal()
                    End If
                Else
                    RichLogs($"Failed", Color.Red, True, True)
                    RichLogs($"Info : Devicve Not Support MTKV6", Color.Red, True, True)
                End If
                Return rebootNormal()
            Catch ex As Exception
                RichLogs($"Failed", Color.Red, True, True)
                RichLogs($"Info : {ex.Message}", Color.Red, True, True)
                Return False
            End Try
        End Function
        Public Function Format_RPMB() As Boolean
            Try
                RichLogs("Formating RPMB...", Color.White, False, False)
                If DirectCast(config.chipconfig.damode, Integer) = DAmodes.XFLASH Then
                    If Not daxflash.format_rpmb() Then
                        RichLogs("Failed", Color.Red, True, True)
                        Return rebootNormal()
                    End If
                    RichLogs("OK", Color.GreenYellow, False, True)
                Else
                    RichLogs($"Failed", Color.Red, True, True)
                    RichLogs($"Info : Devicve Not Support MTKV6", Color.Red, True, True)
                End If
                Return rebootNormal()
            Catch ex As Exception
                RichLogs($"Failed", Color.Red, True, True)
                RichLogs($"Info : {ex.Message}", Color.Red, True, True)
                Return False
            End Try
        End Function
        Public Function Unlock_Bootloader() As Boolean
            Try
                RichLogs("Checking Bootloader...", Color.White, False, False)
                If DirectCast(config.chipconfig.damode, Integer) = DAmodes.XFLASH Then
                    RichLogs("OK", Color.GreenYellow, True, True)
                    If Not unlock_relock(True) Then
                        Return rebootNormal()
                    End If
                    DosableVBmeta()
                ElseIf DirectCast(config.chipconfig.damode, Integer) = DAmodes.LEGACY Then
                    RichLogs("OK", Color.GreenYellow, True, True)
                    If Not unlock_dalegacy(True) Then
                        Return rebootNormal()
                    End If
                    DosableVBmeta()
                Else
                    RichLogs($"Failed", Color.Red, True, True)
                    RichLogs($"Info : Devicve Not Support MTKV6", Color.Red, True, True)
                End If
                Return rebootNormal()
            Catch ex As Exception
                RichLogs($"Failed", Color.Red, True, True)
                RichLogs($"Info : {ex.Message}", Color.Red, True, True)
                Return False
            End Try
        End Function
        Public Function unlock_dalegacy(ByVal ads As Boolean) As Boolean
            Dim lockflag = "unlock"
            If Not ads Then
                lockflag = "lock"
            End If
            Dim hwc = dalegacy.cryptosetup()
            Dim partitions_name As String = String.Empty
            Dim partitions_sector As ULong = 0
            If partentries.Item1 IsNot Nothing Then
                Dim seccfg_data() As Byte = Nothing
                For Each rpartition In partentries.Item2.partentries
                    Select Case rpartition.name
                        Case "seccfg"
                            RichLogs("Reading Bootloader...", Color.White, False, False)
                            partitions_name = rpartition.name
                            partitions_sector = rpartition.sector
                            Dim databytes As Byte() = read_by_name(addr:=rpartition.sector * daconfig.pagesize, lengh:=rpartition.sectors * daconfig.pagesize, filename:="", parttype:="user")
                            seccfg_data = databytes
                            If seccfg_data IsNot Nothing Then
                                RichLogs("OK", Color.GreenYellow, True, True)
                            Else
                                RichLogs("Failed", Color.Red, True, True)
                            End If
                        Case "metadata", "md_udc", "userdata"
                            RichLogs("Formating ", Color.White, False, False)
                            RichLogs(rpartition.name, Color.DeepSkyBlue, True, False)
                            RichLogs("...", Color.White, False, False)
                            If format_only(addr:=rpartition.sector * daconfig.pagesize, lengh:=rpartition.sectors * daconfig.pagesize, "user") Then
                                RichLogs("OK", Color.GreenYellow, True, True)
                            Else
                                RichLogs("Failed", Color.Red, True, True)
                            End If
                    End Select
                Next rpartition
                If seccfg_data Is Nothing Then
                    RichLogs("Failed", Color.Red, True, True)
                    Return False
                End If
                RichLogs("Checking lockstate...", Color.White, False, False)
                Dim datas = dalegacy.seccfg(seccfg_data, lockflag)
                If datas.Item1 = True OrElse datas.Item2 IsNot Nothing Then
                    RichLogs("OK", Color.GreenYellow, True, True)
                    RichLogs(String.Format("{0}ing Bootloader...", lockflag), Color.White, False, False)
                    If write_sprase(Convert.ToUInt32(partitions_sector * daconfig.pagesize), CULng(datas.Item2.Length), partitions_name, datas.Item2, "user") Then
                        RichLogs("OK", Color.GreenYellow, True, True)
                        Return True
                    Else
                        RichLogs("Failed", Color.Red, True, True)
                        Return False
                    End If
                End If
                Return False
            Else
                RichLogs("Failed", Color.Red, True, True)
            End If
            Return False
        End Function
        Public Function Lock_Bootloader() As Boolean
            Try
                RichLogs("Checking Bootloader...", Color.White, False, False)
                If DirectCast(config.chipconfig.damode, Integer) = DAmodes.XFLASH Then
                    RichLogs("OK", Color.GreenYellow, True, True)
                    If Not unlock_relock(False) Then
                        Return rebootNormal()
                    End If
                    DosableVBmeta()
                ElseIf DirectCast(config.chipconfig.damode, Integer) = DAmodes.LEGACY Then
                    RichLogs("OK", Color.GreenYellow, True, True)
                    If Not unlock_dalegacy(False) Then
                        Return rebootNormal()
                    End If
                    DosableVBmeta()
                Else
                    RichLogs($"Failed", Color.Red, True, True)
                    RichLogs($"Info : Devicve Not Support MTKV6", Color.Red, True, True)
                End If
                Return rebootNormal()
            Catch ex As Exception
                RichLogs($"Failed", Color.Red, True, True)
                RichLogs($"Info : {ex.Message}", Color.Red, True, True)
                Return False
            End Try
        End Function
        Public Function RemovePayjoy() As Boolean
            Try
                RichLogs("Reading Security Data...", Color.White, False, False)
                For Each partname As String In New List(Of String)() From {"proinfo"}
                    Dim tuple = deteckpartition(partname)
                    Dim value As Boolean = tuple.Item1
                    Dim sector As Long = tuple.Item3
                    Dim sectors As Long = tuple.Item4
                    If value Then
                        Dim databytes As Byte() = read_by_name(addr:=sector * daconfig.pagesize, lengh:=sectors * daconfig.pagesize, filename:=partname, parttype:="user")
                        If databytes Is Nothing Then
                            Return rebootNormal()
                        End If
                        RichLogs("OK", Color.GreenYellow, True, True)
                        Dim src = CurDir() & "/data/extension/backup/PROINFO/" & User_List.Devices & "_" & User_List.Model & "_" & DateTime.Now.ToString("ddMMyyyy")
                        Dim dir = New DirectoryInfo(src)
                        If Not dir.Exists Then
                            dir.Create()
                        End If
                        Dim saved = src + "/proinfo.bin"
                        RichLogs("Saving : ", Color.White, False, False)
                        File.WriteAllBytes(saved, databytes)
                        RichLink("FILE:" & saved, Color.DeepSkyBlue)
                        RichLogs("Patching Security Data...", Color.White, False, False)
                        Dim satu = &H2A0000
                        Dim dua = &H2A074F
                        Dim tiga = &H2A07F6
                        For i = satu To dua
                            databytes(i) = &H0
                        Next
                        If databytes(tiga) = &H0 Then
                            databytes(tiga) = &H3A
                        End If
                        If write_sprase(addr:=sector * daconfig.pagesize, lengh:=CULng(databytes.Length), partname, databytes, "user") Then
                            RichLogs("OK", Color.GreenYellow, True, True)
                        Else
                            RichLogs("Failed", Color.Red, True, True)
                        End If
                    End If
                Next
                Return rebootNormal()
            Catch ex As Exception
                RichLogs($"Failed", Color.Red, True, True)
                RichLogs($"Info : {ex.Message}", Color.Red, True, True)
                Return False
            End Try
        End Function
        Public Function RemovePlugin() As Boolean
            Try
                RichLogs("Reading Security Data...", Color.White, False, False)
                For Each partname As String In New List(Of String)() From {"proinfo"}
                    Dim tuple = deteckpartition(partname)
                    Dim value As Boolean = tuple.Item1
                    Dim sector As Long = tuple.Item3
                    Dim sectors As Long = tuple.Item4
                    If value Then
                        Dim databytes As Byte() = read_by_name(addr:=sector * daconfig.pagesize, lengh:=sectors * daconfig.pagesize, filename:=partname, parttype:="user")
                        If databytes Is Nothing Then
                            Return rebootNormal()
                        End If
                        RichLogs("OK", Color.GreenYellow, True, True)
                        Dim src = CurDir() & "/data/extension/backup/PROINFO/" & User_List.Devices & "_" & User_List.Model & "_" & DateTime.Now.ToString("ddMMyyyy")
                        Dim dir = New DirectoryInfo(src)
                        If Not dir.Exists Then
                            dir.Create()
                        End If
                        Dim saved = src + "/proinfo.bin"
                        RichLogs("Saving : ", Color.White, False, False)
                        File.WriteAllBytes(saved, databytes)
                        RichLink("FILE:" & saved, Color.DeepSkyBlue)
                        RichLogs("Patching Security Data...", Color.White, False, False)
                        Dim hex = "25 55 7A 0D 06 00 00 00 58 01 00 00 75 71 39 6F 71 72 4A 77 7A 2F 43 34 46 38 56 67 30 4A 57 6A 4C 64 4A 4C 54 55 75 44 38 2F 4A 77 5A 4F 30 57 49 6F 31 36 30 4C 58 35 73 6E 48 58 78 31 30 59 35 5A 4D 65 34 50 68 4A 66 4B 56 58 37 47 4E 70 6C 63 36 70 55 55 4F 55 71 49 70 53 62 58 37 49 54 6E 4D 64 56 46 4B 7A 30 57 62 68 5A 4A 42 6A 36 69 6A 50 59 64 74 69 77 41 2F 4A 52 6C 78 57 4B 64 32 68 34 56 6B 6F 39 55 4D 65 75 52 30 36 41 30 75 4B 70 2F 4C 71 52 6B 65 6D 35 54 42 48 49 62 55 4D 5A 51 32 4B 4C 73 6B 71 57 50 6B 35 7A 72 50 70 42 77 64 4A 77 41 48 72 53 6B 4B 51 75 4B 46 53 52 66 30 37 37 68 4B 67 6D 50 4E 34 74 4F 38 41 63 32 4F 6B 62 67 57 4D 75 74 30 51 4D 42 6D 6B 44 37 4E 2B 6F 30 58 50 77 7A 53 64 36 61 64 79 6A 2B 42 72 75 79 73 64 33 49 6E 32 6A 56 44 78 4B 65 2F 6E 36 51 4A 66 61 2F 74 4A 77 71 54 74 43 75 69 71 71 62 63 6F 49 4C 54 32 6C 51 4F 4B 61 4D 4E 75 31 71 55 39 51 7A 52 6F 77 58 4E 37 79 73 76 56 65 68 58 62 69 4E 4E 48 6B 67 43 38 49 77 41 4A 65 4B 65 4F 78 76 78 56 48 34 35 5A 53 57 53 63 54 68 6B 47 75 47 62 66 33 41 3D 3D 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 36 35 30 61 37 35 32 61 31 61 37 64 66 66 64 38 64 33 32 36 34 64 37 39 63 61 36 61 34 33 32 37 36 35 30 33 34 63 36 63 35 66 38 66 34 65 33 62 64 61 62 65 36 38 65 62 65 63 33 32 63 39 31 65 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00"
                        Dim patch As Byte() = HexStringToBytes(hex)
                        Dim satu = &H220200
                        Dim dua = &H22060F
                        Dim tiga = satu - dua + 1
                        Array.Copy(patch, 0, databytes, satu, tiga)
                        If write_sprase(addr:=sector * daconfig.pagesize, lengh:=CULng(databytes.Length), partname, databytes, "user") Then
                            RichLogs("OK", Color.GreenYellow, True, True)
                        Else
                            RichLogs("Failed", Color.Red, True, True)
                        End If
                    End If
                Next
                Return rebootNormal()
            Catch ex As Exception
                RichLogs($"Failed", Color.Red, True, True)
                RichLogs($"Info : {ex.Message}", Color.Red, True, True)
                Return False
            End Try
        End Function
        Public Function FixVBmeta() As Boolean
            Try
                DosableVBmeta()
                Return rebootNormal()
            Catch ex As Exception
                RichLogs($"Failed", Color.Red, True, True)
                RichLogs($"Info : {ex.Message}", Color.Red, True, True)
                Return False
            End Try
        End Function
        Public Function DosableVBmeta() As Boolean
            Dim index As Integer = 1
            For Each rpartition In partentries.Item2.partentries
                Select Case rpartition.name
                    Case "vbmeta"
                        RichLogs("Reading Security Data " & index & "...", Color.White, False, False)
                        Dim databytes As Byte() = read_by_name(addr:=rpartition.sector * daconfig.pagesize, lengh:=rpartition.sectors * daconfig.pagesize, filename:="", parttype:="user")
                        If databytes Is Nothing Then
                            RichLogs("failed", Color.Red, True, True)
                            index += 1
                            Continue For
                        End If
                        Dim paching = daxflash.PachingVbmeta(databytes)
                        If paching IsNot Nothing Then
                            RichLogs("OK", Color.GreenYellow, True, True)
                            RichLogs("Patching vbmeta... ", Color.White, False, False)
                            If write_sprase(addr:=CULng(rpartition.sector * daconfig.pagesize), lengh:=CULng(paching.Length), rpartition.name, paching, parttype:="user") Then
                                RichLogs("OK", Color.GreenYellow, True, True)
                            Else
                                RichLogs("Failed", Color.Red, True, True)
                            End If
                        Else
                            RichLogs("Failed", Color.Red, True, True)
                        End If
                        index += 1
                    Case "vbmeta_a"
                        RichLogs("Reading Security Data " & index & "...", Color.White, False, False)
                        Dim databytes As Byte() = read_by_name(addr:=rpartition.sector * daconfig.pagesize, lengh:=rpartition.sectors * daconfig.pagesize, filename:="", parttype:="user")
                        If databytes Is Nothing Then
                            RichLogs("failed", Color.Red, True, True)
                            index += 1
                            Continue For
                        End If
                        Dim paching = daxflash.PachingVbmeta(databytes)
                        If paching IsNot Nothing Then
                            RichLogs("OK", Color.GreenYellow, True, True)
                            RichLogs("Patching vbmeta... ", Color.White, False, False)
                            If write_sprase(addr:=CULng(rpartition.sector * daconfig.pagesize), lengh:=CULng(paching.Length), rpartition.name, paching, parttype:="user") Then
                                RichLogs("OK", Color.GreenYellow, True, True)
                            Else
                                RichLogs("Failed", Color.Red, True, True)
                            End If
                        Else
                            RichLogs("Failed", Color.Red, True, True)
                        End If
                        index += 1
                    Case "lk"
                        RichLogs("Reading Security Data " & index & "...", Color.White, False, False)
                        Dim databytes As Byte() = read_by_name(addr:=rpartition.sector * daconfig.pagesize, lengh:=rpartition.sectors * daconfig.pagesize, filename:="", parttype:="user")
                        If databytes Is Nothing Then
                            RichLogs("failed", Color.Red, True, True)
                            index += 1
                            Continue For
                        End If
                        Dim paching = patchver(databytes)
                        If paching IsNot Nothing Then
                            RichLogs("OK", Color.GreenYellow, True, True)
                            RichLogs("Patching Orange State... ", Color.White, False, False)
                            If write_sprase(addr:=CULng(rpartition.sector * daconfig.pagesize), lengh:=CULng(paching.Length), rpartition.name, paching, parttype:="user") Then
                                RichLogs("OK", Color.GreenYellow, True, True)
                            Else
                                RichLogs("Failed", Color.Red, True, True)
                            End If
                        Else
                            RichLogs("Failed", Color.Red, True, True)
                        End If
                        index += 1
                    Case "lk_a"
                        RichLogs("Reading Security Data " & index & "...", Color.White, False, False)
                        Dim databytes As Byte() = read_by_name(addr:=rpartition.sector * daconfig.pagesize, lengh:=rpartition.sectors * daconfig.pagesize, filename:="", parttype:="user")
                        If databytes Is Nothing Then
                            RichLogs("failed", Color.Red, True, True)
                            index += 1
                            Continue For
                        End If
                        Dim paching = patchver(databytes)
                        If paching IsNot Nothing Then
                            RichLogs("OK", Color.GreenYellow, True, True)
                            RichLogs("Patching Orange State... ", Color.White, False, False)
                            If write_sprase(addr:=CULng(rpartition.sector * daconfig.pagesize), lengh:=CULng(paching.Length), rpartition.name, paching, parttype:="user") Then
                                RichLogs("OK", Color.GreenYellow, True, True)
                            Else
                                RichLogs("Failed", Color.Red, True, True)
                            End If
                        Else
                            RichLogs("Failed", Color.Red, True, True)
                        End If
                        index += 1
                    Case "lk_b"
                        RichLogs("Reading Security Data " & index & "...", Color.White, False, False)
                        Dim databytes As Byte() = read_by_name(addr:=rpartition.sector * daconfig.pagesize, lengh:=rpartition.sectors * daconfig.pagesize, filename:="", parttype:="user")
                        If databytes Is Nothing Then
                            RichLogs("failed", Color.Red, True, True)
                            index += 1
                            Continue For
                        End If
                        Dim paching = patchver(databytes)
                        If paching IsNot Nothing Then
                            RichLogs("OK", Color.GreenYellow, True, True)
                            RichLogs("Patching Orange State... ", Color.White, False, False)
                            If write_sprase(addr:=CULng(rpartition.sector * daconfig.pagesize), lengh:=CULng(paching.Length), rpartition.name, paching, parttype:="user") Then
                                RichLogs("OK", Color.GreenYellow, True, True)
                            Else
                                RichLogs("Failed", Color.Red, True, True)
                            End If
                        Else
                            RichLogs("Failed", Color.Red, True, True)
                        End If
                        index += 1
                End Select
            Next
            Return True
        End Function
        Public Function unlock_oppo(seccfg_data() As Byte) As Boolean
            Dim lockflag = "unlock"
            Dim hwc = daxflash.cryptosetup()
            Dim partitions_name As String = String.Empty
            Dim partitions_sector As ULong = 0
            If partentries.Item1 IsNot Nothing Then
                For Each rpartition In partentries.Item2.partentries
                    Select Case rpartition.name
                        Case "seccfg"
                            partitions_sector = rpartition.sector
                    End Select
                Next rpartition
                If seccfg_data Is Nothing Then
                    RichLogs("Failed to Read seccfg", Color.Red, True, True)
                    Return False
                End If
                Dim datas = daxflash.Oppo_Seccfg(seccfg_data, lockflag)
                If datas.Item1 = True OrElse datas.Item2 IsNot Nothing Then
                    If write_sprase(Convert.ToUInt32(partitions_sector * daconfig.pagesize), datas.Item2.Length, partitions_name, datas.Item2, "user") Then
                        RichLogs("OK", Color.GreenYellow, True, True)
                        Return True
                    Else
                        RichLogs("Failed", Color.Red, True, True)
                        Return False
                    End If
                End If
                Return False
            Else
                RichLogs("Failed", Color.Red, True, True)
            End If
            Return False
        End Function
        Public Function unlock_relock(ByVal ads As Boolean) As Boolean
            Dim lockflag = "unlock"
            If Not ads Then
                lockflag = "lock"
            End If
            Dim hwc = daxflash.cryptosetup()
            Dim partitions_name As String = String.Empty
            Dim partitions_sector As ULong = 0
            If partentries.Item1 IsNot Nothing Then
                Dim seccfg_data() As Byte = Nothing
                For Each rpartition In partentries.Item2.partentries
                    Select Case rpartition.name
                        Case "seccfg"
                            RichLogs("Reading Bootloader...", Color.White, False, False)
                            partitions_name = rpartition.name
                            partitions_sector = rpartition.sector
                            Dim databytes As Byte() = read_by_name(addr:=rpartition.sector * daconfig.pagesize, lengh:=rpartition.sectors * daconfig.pagesize, filename:="", parttype:="user")
                            seccfg_data = databytes
                            If seccfg_data IsNot Nothing Then
                                RichLogs("OK", Color.GreenYellow, True, True)
                            Else
                                RichLogs("Failed", Color.Red, True, True)
                            End If
                        Case "metadata", "md_udc", "userdata"
                            RichLogs("Formating ", Color.White, False, False)
                            RichLogs(rpartition.name, Color.DeepSkyBlue, True, False)
                            RichLogs("...", Color.White, False, False)
                            If format_only(addr:=rpartition.sector * daconfig.pagesize, lengh:=rpartition.sectors * daconfig.pagesize, "user") Then
                                RichLogs("OK", Color.GreenYellow, True, True)
                            Else
                                RichLogs("Failed", Color.Red, True, True)
                            End If
                    End Select
                Next rpartition
                If seccfg_data Is Nothing Then
                    RichLogs("Failed", Color.Red, True, True)
                    Return False
                End If
                RichLogs("Checking lockstate...", Color.White, False, False)
                Dim datas = daxflash.seccfg(seccfg_data, lockflag)
                If datas.Item1 = True OrElse datas.Item2 IsNot Nothing Then
                    RichLogs("OK", Color.GreenYellow, True, True)
                    RichLogs(String.Format("{0}ing Bootloader...", lockflag), Color.White, False, False)
                    If write_sprase(Convert.ToUInt32(partitions_sector * daconfig.pagesize), CULng(datas.Item2.Length), partitions_name, datas.Item2, "user") Then
                        RichLogs("OK", Color.GreenYellow, True, True)
                        Return True
                    Else
                        RichLogs("Failed", Color.Red, True, True)
                        Return False
                    End If
                End If
                Return False
            Else
                RichLogs("Failed", Color.Red, True, True)
            End If
            Return False
        End Function
        Public Function Read_Critical() As Boolean
            Try
                RichLogs("Reading Security Data...", Color.White, False, False)
                For Each partname As String In New List(Of String)() From {"nvdata", "nvdata_a"}
                    Dim xm = deteckpartition(partname)
                    Dim value = xm.Item1
                    Dim partition = xm.Item2
                    Dim sector = xm.Item3
                    Dim sectors = xm.Item4
                    If value Then
                        Dim databytes As Byte() = read_by_name(addr:=sector * daconfig.pagesize, lengh:=sectors * daconfig.pagesize, filename:="", parttype:="user")
                        If databytes Is Nothing Then
                            RichLogs("failed", Color.Red, True, True)
                            Return True
                        End If
                        Dim saved = CurDir() & "/data/extension/backup/CRITICAL_DATA/" & User_List.Brand & "/" & User_List.Devices
                        Dim dir = New DirectoryInfo(saved)
                        If Not dir.Exists Then
                            dir.Create()
                        End If
                        File.WriteAllBytes(saved & "/nvdata.img", databytes)
                        RichLogs("OK", Color.GreenYellow, True, True)
                        Dim paching = InjectCritical(saved & "/nvdata.img")
                        RichLogs("Reading Critical Data... ", Color.White, False, False)
                        If paching IsNot Nothing Then
                            If write_sprase(addr:=CULng(sector * daconfig.pagesize), lengh:=CULng(paching.Length), partname, paching, "user") Then
                                RichLogs("OK", Color.GreenYellow, True, True)
                                rebootNormal()
                                RichLogs("Saving : ", Color.White, False, False)
                                RichLink("FILE:" & saved & "/nvdata.img", Color.DeepSkyBlue)
                                Exit For
                            Else
                                RichLogs($"Failed", Color.Red, True, True)
                                rebootNormal()
                                RichLogs("Saving : ", Color.White, False, False)
                                RichLink("FILE:" & saved & "/nvdata.img", Color.DeepSkyBlue)
                                Exit For
                            End If
                        Else
                            RichLogs($"Failed", Color.Red, True, True)
                            rebootNormal()
                            RichLogs("Saving : ", Color.White, False, False)
                            RichLink("FILE:" & saved & "/nvdata.img", Color.DeepSkyBlue)
                        End If
                    End If
                Next
                Return True
            Catch ex As Exception
                RichLogs($"Failed", Color.Red, True, True)
                RichLogs($"Info : {ex.Message}", Color.Red, True, True)
                Return False
            End Try
        End Function
        Public Function Write_Critical(filecritical As String) As Boolean
            Try
                RichLogs("Reading Security Data...", Color.White, False, False)
                For Each partname As String In New List(Of String)() From {"nvdata", "nvdata_a"}
                    Dim xm = deteckpartition(partname)
                    Dim value = xm.Item1
                    Dim partition = xm.Item2
                    Dim sector = xm.Item3
                    Dim sectors = xm.Item4
                    If value Then
                        Dim databytes As Byte() = read_by_name(addr:=sector * daconfig.pagesize, lengh:=sectors * daconfig.pagesize, filename:="", parttype:="user")
                        If databytes Is Nothing Then
                            RichLogs("failed", Color.Red, True, True)
                            Return True
                        End If
                        Dim saved = CurDir() & "/data/extension/backup/CRITICAL_DATA/" & User_List.Brand & "/" & User_List.Devices
                        Dim dir = New DirectoryInfo(saved)
                        If Not dir.Exists Then
                            dir.Create()
                        End If
                        File.WriteAllBytes(saved & "/nvdata.img", databytes)
                        RichLogs("OK", Color.GreenYellow, True, True)
                        Dim paching = GenCritical(saved & "/nvdata.img", filecritical)
                        RichLogs("Writing Critical Data... ", Color.White, False, False)
                        If paching IsNot Nothing Then
                            If write_sprase(addr:=CULng(sector * daconfig.pagesize), lengh:=CULng(paching.Length), partname, paching, "user") Then
                                RichLogs("OK", Color.GreenYellow, True, True)
                                rebootNormal()
                                RichLogs("Saving : ", Color.White, False, False)
                                RichLink("FILE:" & saved & "/nvdata.img", Color.DeepSkyBlue)
                                Exit For
                            Else
                                RichLogs($"Failed", Color.Red, True, True)
                                rebootNormal()
                                RichLogs("Saving : ", Color.White, False, False)
                                RichLink("FILE:" & saved & "/nvdata.img", Color.DeepSkyBlue)
                                Exit For
                            End If
                        Else
                            RichLogs($"Failed", Color.Red, True, True)
                            rebootNormal()
                            RichLogs("Saving : ", Color.White, False, False)
                            RichLink("FILE:" & saved & "/nvdata.img", Color.DeepSkyBlue)
                        End If
                    End If
                Next
                Return True
            Catch ex As Exception
                RichLogs($"Failed", Color.Red, True, True)
                RichLogs($"Info : {ex.Message}", Color.Red, True, True)
                Return False
            End Try
        End Function
        Public Function InjectCritical(nvdataImagePath As String) As Byte()
            Try
                Using disk As ExtDisk = ExtDisk.Open(nvdataImagePath)
                    Using fs As ExtFileSystem = ExtFileSystem.Open(disk)
                        Dim bin5 As Byte() = Nothing
                        Dim CSSD_000 As String = "/md/NVRAM/NVD_IMEI/CSSD_000"
                        Dim CRITICAL_DATA As String = "/md/NVRAM/CRITICAL_DATA"
                        If fs.FileExists(CRITICAL_DATA) Then
                            Using extStream As ExtFileStream = fs.OpenFile(CRITICAL_DATA, FileMode.Open, FileAccess.Read)
                                Dim datafile(extStream.Length - 1) As Byte
                                extStream.Read(datafile, 0, datafile.Length)
                                bin5 = datafile
                            End Using
                        End If
                        If bin5 Is Nothing Then
                            If fs.FileExists(CSSD_000) Then
                                Using extStream As ExtFileStream = fs.OpenFile(CSSD_000, FileMode.Open, FileAccess.Read)
                                    Dim datafile(extStream.Length - 1) As Byte
                                    extStream.Read(datafile, 0, datafile.Length)
                                    bin5 = datafile
                                End Using
                            End If
                            bin5 = DevPubKeyBlock(bin5)
                        End If
                        If bin5 Is Nothing Then
                            Return Nothing
                        End If
                        Dim saved = CurDir() & "/data/extension/backup/CRITICAL_DATA/" & User_List.Brand & "/" & User_List.Devices
                        Dim dir = New DirectoryInfo(saved)
                        If Not dir.Exists Then
                            dir.Create()
                        End If
                        Dim imei = CriticalDataHexParser.ParseCPID(bin5)
                        If imei Is String.Empty Then
                            imei = "CRITICAL_DATA"
                        End If
                        File.WriteAllBytes($"{saved}/{User_List.Model.Replace("[", "").Replace("]", "").ToLower}_MT{DirectCast(config.chipconfig.dacode, Integer):X}_{imei}.bin", bin5)
                        Return bin5
                    End Using
                End Using
                Return Nothing
            Catch ex As Exception
                RichLogs("failed", Color.Red, True, True)
                Return Nothing
            End Try
            Return Nothing
        End Function
        Public Function GenCritical(nvdataImagePath As String, CRTFile As String) As Byte()
            Try
                Using disk As ExtDisk = ExtDisk.Open(nvdataImagePath)
                    Using fs As ExtFileSystem = ExtFileSystem.Open(disk)
                        Dim bin5 As Byte() = File.ReadAllBytes(CRTFile)
                        Dim CSSD_000 As String = "/md/NVRAM/NVD_IMEI/CSSD_000"
                        Dim CRITICAL_DATA As String = "/md/NVRAM/CRITICAL_DATA"
                        If fs.FileExists(CRITICAL_DATA) Then
                            Using extStream As ExtFileStream = fs.OpenFile(CRITICAL_DATA, FileMode.Open, FileAccess.Write)
                                extStream.Write(bin5, 0, bin5.Length)
                            End Using
                        Else
                            Using extStream As ExtFileStream = fs.OpenFile(CRITICAL_DATA, FileMode.Create, FileAccess.Write)
                                extStream.Write(bin5, 0, bin5.Length)
                            End Using
                        End If
                        'gen
                        Dim imei = CriticalDataHexParser.ParseCPID(bin5)
                    End Using
                End Using
                Return File.ReadAllBytes(nvdataImagePath)
            Catch ex As Exception
                RichLogs("failed", Color.Red, True, True)
                Return Nothing
            End Try
            Return Nothing
        End Function
        Public Function DevPubKeyBlock(data As Byte()) As Byte()
            Dim startPattern As Byte() = Encoding.ASCII.GetBytes("devPubKeyModulus:")
            Dim endPattern As Byte() = Enumerable.Repeat(CByte(0), 34).ToArray()
            Dim startIndex As Integer = IndexOf(data, startPattern)
            If startIndex < 0 Then
                RichLogs("failed", Color.Red, True, True)
                RichLogs("Info : Pattern devPubKeyModulus Not Found.", Color.Red, True, True)
                Return Nothing
            End If
            Dim endIndex As Integer = IndexOf(data, endPattern, startIndex)
            If endIndex < 0 Then
                RichLogs("failed", Color.Red, True, True)
                RichLogs("Info : Pattern 34x 00 Not Found.", Color.Red, True, True)
                Return Nothing
            End If
            Dim length As Integer = endIndex + endPattern.Length - startIndex
            Dim block(length - 1) As Byte
            Array.Copy(data, startIndex, block, 0, length)
            Return block
        End Function
        Public Function Read_RPMB() As Boolean
            Try
                RichLogs("Reading RPMB...", Color.White, False, False)
                If DirectCast(config.chipconfig.damode, Integer) = DAmodes.XFLASH Then
                    Dim src = CurDir() & "/data/extension/backup/RPMB/" & User_List.Devices & "_" & User_List.Model & "_" & DateTime.Now.ToString("ddMMyyyy")
                    Dim dir = New DirectoryInfo(src)
                    If Not dir.Exists Then
                        dir.Create()
                    End If
                    Dim piles = src + "/rpmb.bin"
                    If Not daxflash.read_rpmb(piles) Then
                        RichLogs("Failed", Color.Red, True, True)
                        Return rebootNormal()
                    End If
                    RichLogs("OK", Color.GreenYellow, True, True)
                    rebootNormal()
                    RichLogs("Saving : ", Color.White, False, False)
                    RichLink("FILE:" & piles, Color.DeepSkyBlue)
                Else
                    RichLogs($"Failed", Color.Red, True, True)
                    RichLogs($"Info : Devicve Not Support MTKV6", Color.Red, True, True)
                End If
                Return True
            Catch ex As Exception
                RichLogs($"Failed", Color.Red, True, True)
                RichLogs($"Info : {ex.Message}", Color.Red, True, True)
                Return False
            End Try
        End Function
        Public Sub Fixubloppo()
            Try
                RichLogs("Reading Dm-Verity...", Color.White, False, False)
                For Each partname As String In New List(Of String)() From {"lk", "lk_a"}
                    Dim tuple = deteckpartition(partname)
                    Dim value As Boolean = tuple.Item1
                    Dim sector As Long = tuple.Item3
                    Dim sectors As Long = tuple.Item4
                    If value Then
                        Dim databytes As Byte() = read_by_name(addr:=sector * daconfig.pagesize, lengh:=sectors * daconfig.pagesize, filename:="", parttype:="user")
                        If databytes Is Nothing Then
                            RichLogs("failed", Color.Red, True, True)
                            Return
                        End If
                        Dim paching = patchver(databytes)
                        If paching IsNot Nothing Then
                            RichLogs("OK", Color.GreenYellow, True, True)
                            RichLogs("Patching Dm-Verity... ", Color.White, False, False)
                            If write_sprase(addr:=CULng(sector * daconfig.pagesize), lengh:=CULng(paching.Length), partname, paching, "user") Then
                                RichLogs("OK", Color.GreenYellow, True, True)
                                Exit For
                            Else
                                RichLogs("SKIP", Color.GreenYellow, True, True)
                                Exit For
                            End If
                        End If
                    End If
                Next
                Return
            Catch ex As Exception
                RichLogs($"Failed", Color.Red, True, True)
                RichLogs($"Info : {ex.Message}", Color.Red, True, True)
                Return
            End Try
        End Sub
        Public Function PatchMd1(data As Byte()) As Byte()
            Dim idx = IndexOf(data, New Byte() {&HC5, &H64, &H2, &H6A, &H6})
            If idx <> -1 Then
                Dim patch = New Byte() {&H20, &HE8, &H1, &H6A, &H6}
                Array.Copy(patch, 0, data, idx, patch.Length)
            End If
            idx = IndexOf(data, New Byte() {&HFF, &H30, &H91, &H20, &HE8, &H0, &H6A})
            If idx <> -1 Then
                Dim patch = New Byte() {&HFF, &H30, &H91, &H20, &HE8, &H1, &H6A}
                Array.Copy(patch, 0, data, idx, patch.Length)
            End If
            Return data
        End Function
        Public Function Cek_Patch(data As Byte()) As Integer
            Dim sec = 0
            Dim idx = IndexOf(data, New Byte() {&HC5, &H64, &H2, &H6A, &H6})
            If idx <> -1 Then
                sec += 1
            End If
            idx = IndexOf(data, New Byte() {&HFF, &H30, &H91, &H20, &HE8, &H0, &H6A})
            If idx <> -1 Then
                sec += 1
            End If
            Return sec
        End Function
        Public Function ReadNvItems() As Boolean
            Dim saved = CurDir() & "/data/extension/backup/NVDATA/" & User_List.Brand & "/" & User_List.Devices
            Dim dir = New DirectoryInfo(saved)
            If Not dir.Exists Then
                dir.Create()
            End If
            RichLogs("Reading Efs For Backup...", Color.White, False, False)
            If partentries.Item1 IsNot Nothing Then
                RichLogs("OK", Color.GreenYellow, True, True)
                For Each rpartition In partentries.Item2.partentries
                    Select Case rpartition.name
                        Case "nvdata"
                            RichLogs("Reading ", Color.White, False, False)
                            RichLogs(rpartition.name.ToUpper, Color.DeepSkyBlue, True, False)
                            RichLogs("...", Color.White, False, False)
                            NVIMEI.NVDATA = read_by_name(addr:=rpartition.sector * daconfig.pagesize, lengh:=rpartition.sectors * daconfig.pagesize, rpartition.name, parttype:="user")
                            If NVIMEI.NVDATA IsNot Nothing Then
                                RichLogs("OK", Color.GreenYellow, True, True)
                            Else
                                RichLogs("Failed", Color.Red, True, True)
                            End If
                        Case "nvram"
                            RichLogs("Reading ", Color.White, False, False)
                            RichLogs(rpartition.name.ToUpper, Color.DeepSkyBlue, True, False)
                            RichLogs("...", Color.White, False, False)
                            NVIMEI.NVRAM = read_by_name(addr:=rpartition.sector * daconfig.pagesize, lengh:=rpartition.sectors * daconfig.pagesize, rpartition.name, parttype:="user")
                            If NVIMEI.NVRAM IsNot Nothing Then
                                RichLogs("OK", Color.GreenYellow, True, True)
                            Else
                                RichLogs("Failed", Color.Red, True, True)
                            End If
                        Case "nvdata_a"
                            RichLogs("Reading ", Color.White, False, False)
                            RichLogs(rpartition.name.ToUpper, Color.DeepSkyBlue, True, False)
                            RichLogs("...", Color.White, False, False)
                            NVIMEI.NVDATA = read_by_name(addr:=rpartition.sector * daconfig.pagesize, lengh:=rpartition.sectors * daconfig.pagesize, rpartition.name, parttype:="user")
                            If NVIMEI.NVDATA IsNot Nothing Then
                                RichLogs("OK", Color.GreenYellow, True, True)
                            Else
                                RichLogs("Failed", Color.Red, True, True)
                            End If
                        Case "nvram_a"
                            RichLogs("Reading ", Color.White, False, False)
                            RichLogs(rpartition.name.ToUpper, Color.DeepSkyBlue, True, False)
                            RichLogs("...", Color.White, False, False)
                            NVIMEI.NVRAM = read_by_name(addr:=rpartition.sector * daconfig.pagesize, lengh:=rpartition.sectors * daconfig.pagesize, rpartition.name, parttype:="user")
                            If NVIMEI.NVRAM IsNot Nothing Then
                                RichLogs("OK", Color.GreenYellow, True, True)
                            Else
                                RichLogs("Failed", Color.Red, True, True)
                            End If

                    End Select
                Next rpartition
                RichLogs("Saving : ", Color.White, False, False)
                Dim hasil = saved & "\NV_" & User_List.Model.ToUpper.Replace("[", "").Replace("]", "") & "_" & DateTime.Now.ToString("ddMMyyyy") & ".zip"
                Using zipStream As New ICSharpCode.SharpZipLib.Zip.ZipOutputStream(File.Create(hasil))
                    zipStream.SetLevel(4)
                    Dim entry As New ICSharpCode.SharpZipLib.Zip.ZipEntry("nvdata")
                    entry.DateTime = DateTime.Now
                    zipStream.PutNextEntry(entry)
                    Using nvdata As MemoryStream = New MemoryStream(NVIMEI.NVDATA)
                        Dim sourceBytes As Integer
                        Do
                            sourceBytes = nvdata.Read(NVIMEI.NVDATA, 0, NVIMEI.NVDATA.Length)
                            zipStream.Write(NVIMEI.NVDATA, 0, sourceBytes)
                        Loop While sourceBytes > 0
                    End Using
                    zipStream.SetLevel(4)
                    Dim entry2 As New ICSharpCode.SharpZipLib.Zip.ZipEntry("nvram")
                    entry2.DateTime = DateTime.Now
                    zipStream.PutNextEntry(entry2)
                    Using nvram As MemoryStream = New MemoryStream(NVIMEI.NVRAM)
                        Dim sourceBytes As Integer
                        Do
                            sourceBytes = nvram.Read(NVIMEI.NVRAM, 0, NVIMEI.NVRAM.Length)
                            zipStream.Write(NVIMEI.NVRAM, 0, sourceBytes)
                        Loop While sourceBytes > 0
                    End Using
                    zipStream.Finish()
                    zipStream.Close()
                    zipStream.Dispose()
                End Using
                RichLink("FILE:" & hasil, Color.DeepSkyBlue)
                Return True
            Else
                RichLogs("Failed", Color.Red, True, True)
                Return False
            End If
        End Function
        Public Function ReadOppoItems() As Boolean
            Dim saved = CurDir() & "/data/extension/backup/NVDATA/" & User_List.Brand & "/" & User_List.Devices
            Dim dir = New DirectoryInfo(saved)
            If Not dir.Exists Then
                dir.Create()
            End If
            Dim hasil = saved & "/SECURITY_" & User_List.Model.ToUpper.Replace("[", "").Replace("]", "") & "_" & DateTime.Now.ToString("ddMMyyyy") & ".zip"
            RichLogs("Reading Partion...", Color.White, False, False)
            If partentries.Item1 IsNot Nothing Then
                RichLogs("OK", Color.GreenYellow, True, True)
                Using zipStream As New ICSharpCode.SharpZipLib.Zip.ZipOutputStream(File.Create(hasil))
                    For Each rpartition In partentries.Item2.partentries
                        If FileOPPOMTK(rpartition.name) Then
                            RichLogs(" Reading ", Color.White, False, False)
                            RichLogs(rpartition.name, Color.DeepSkyBlue, True, False)
                            RichLogs(" ...", Color.White, False, False)
                            Dim datas = read_by_name(addr:=rpartition.sector * daconfig.pagesize, lengh:=rpartition.sectors * daconfig.pagesize, rpartition.name, parttype:="user")
                            If rpartition.name = "nvdata" Then
                                NVIMEI.NVDATA = datas
                            End If
                            If rpartition.name = "nvram" Then
                                NVIMEI.NVRAM = datas
                            End If
                            If rpartition.name = "nvdata_a" Then
                                NVIMEI.NVDATA = datas
                            End If
                            If rpartition.name = "nvram_a" Then
                                NVIMEI.NVRAM = datas
                            End If
                            If rpartition.name = "seccfg" Then
                                NVIMEI.SECCFG = datas
                            End If
                            If rpartition.name = "md1img" Then
                                NVIMEI.MD1IMG = datas
                            End If
                            If rpartition.name = "md1img_a" Then
                                NVIMEI.MD1IMG = datas
                            End If
                            If datas.status Then
                                RichLogs("OK", Color.GreenYellow, True, True)
                                Dim databytes As Byte() = datas
                                zipStream.SetLevel(4)
                                Dim buffer As Byte() = databytes
                                Dim entry As New ICSharpCode.SharpZipLib.Zip.ZipEntry(rpartition.name)
                                entry.DateTime = DateTime.Now
                                zipStream.PutNextEntry(entry)
                                Using fs As MemoryStream = New MemoryStream(databytes)
                                    Dim sourceBytes As Integer
                                    Do
                                        sourceBytes = fs.Read(buffer, 0, buffer.Length)
                                        zipStream.Write(buffer, 0, sourceBytes)
                                    Loop While sourceBytes > 0
                                End Using
                            Else
                                Exit For
                            End If
                        End If
                    Next
                    zipStream.Finish()
                    zipStream.Close()
                    zipStream.Dispose()
                    RichLogs("Saving : ", Color.White, False, False)
                    RichLink("FILE:" & hasil, Color.DeepSkyBlue)
                    Return True
                End Using
            End If
            Return False
        End Function
        Public Function Write_Imei(rpmb_mode As Boolean) As Boolean
            Try
                If rpmb_mode Then
                    RichLogs("Reading RPMB Partition...", Color.White, False, False)
                    If Not daxflash.custom_rpmb_init() Then
                        RichLogs("Failed", Color.Red, True, True)
                        Return rebootNormal()
                    End If
                    RichLogs("OK", Color.GreenYellow, True, True)
                    If daxflash.write_imei(Imeimtk.IMEI1, Imeimtk.IMEI2) Then
                    End If
                Else
                    Dim Returtbis = False
                    If Main.Menu_Mtk.IMEI_Method = "Oppo/Realme" Then
                        If Not ReadOppoItems() Then
                            Return rebootNormal()
                        End If
                        RichLogs("Checking lockstate...", Color.White, False, False)
                        Dim lockstate = BytesToHextring(NVIMEI.SECCFG.Skip(12).Take(1).ToArray)
                        Console.WriteLine("lockstate: " & lockstate)
                        If lockstate.ToLower = "01" Then
                            RichLogs("LOCKED", Color.Red, True, True)
                            RichLogs("Unlocking bootloader...", Color.White, False, False)
                            If Not unlock_oppo(NVIMEI.SECCFG) Then
                                Return rebootNormal()
                            End If
                            Fixubloppo()
                        ElseIf lockstate.ToLower = "03" Then
                            RichLogs("UNLOCKED", Color.GreenYellow, True, True)
                        Else
                            Return rebootNormal()
                        End If
                        RichLogs("Checking CERT...", Color.White, False, False)
                        If NVIMEI.MD1IMG IsNot Nothing Then
                            Dim paching = Cek_Patch(NVIMEI.MD1IMG)
                            RichLogs("[" & paching & "]", Color.GreenYellow, True, True)
                        Else
                            RichLogs("failed", Color.Red, True, True)
                        End If
                        If NVIMEI.NVDATA IsNot Nothing Then
                            Dim cek As Integer = IndexOf(NVIMEI.NVDATA, New Byte() {&H4C, &H44, &H49, &H0, &H10, &HEF, &HA, &H0})
                            If cek <> -1 Then
                                RichLogs("Reading IMEI NVDATA...", Color.White, False, True)
                                Dim idx As Integer = IndexOf(NVIMEI.NVDATA, New Byte() {&H4C, &H44, &H49, &H0, &H10, &HEF, &HA, &H0})
                                Console.WriteLine(idx)
                                Dim anu = BytesToHexString(NVIMEI.NVDATA.Skip(idx + 64).Take(32).ToArray())
                                Console.WriteLine(anu)
                                If idx <> -1 Then
                                    RichLogs(" ⦁ IMEI 1  ", Color.White, False, False)
                                    Dim imei_1 = User_Services.Dec_Imei(BytesToHexString(NVIMEI.NVDATA.Skip(idx + 64).Take(32).ToArray()))
                                    RichLogs(imei_1.Item1, Color.DeepSkyBlue, True, True)
                                    RichLogs(" ⦁ IMEI 2  ", Color.White, False, False)
                                    Dim imei_2 = User_Services.Dec_Imei(BytesToHexString(NVIMEI.NVDATA.Skip(idx + 64 + 32).Take(32).ToArray()))
                                    RichLogs(imei_2.Item1, Color.DeepSkyBlue, True, True)
                                    Returtbis = True
                                End If
                            End If
                        End If
                    Else
                        If Not ReadNvItems() Then
                            Return rebootNormal()
                        End If
                        RichLogs("Reading IMEI...", Color.White, False, False)
                        Dim cek As Integer = IndexOf(NVIMEI.NVDATA, New Byte() {&H4C, &H44, &H49, &H0, &H10, &HEF, &HA, &H0})
                        Console.WriteLine(cek)
                        If cek <> -1 Then
                            RichLogs("OK", Color.GreenYellow, True, True)
                            Dim idx As Integer = IndexOf(NVIMEI.NVDATA, New Byte() {&H4C, &H44, &H49, &H0, &H10, &HEF, &HA, &H0})
                            Console.WriteLine(idx)
                            Dim anu = BytesToHexString(NVIMEI.NVDATA.Skip(idx + 64).Take(32).ToArray())
                            Console.WriteLine(anu)
                            If idx <> -1 Then
                                RichLogs(" ⦁ IMEI 1 : ", Color.White, False, False)
                                Dim imei_1 = User_Services.Dec_Imei(BytesToHexString(NVIMEI.NVDATA.Skip(idx + 64).Take(32).ToArray()))
                                RichLogs(imei_1.Item1, Color.DeepSkyBlue, True, True)
                                RichLogs(" ⦁ IMEI 2 : ", Color.White, False, False)
                                Dim imei_2 = User_Services.Dec_Imei(BytesToHexString(NVIMEI.NVDATA.Skip(idx + 64 + 32).Take(32).ToArray()))
                                RichLogs(imei_2.Item1, Color.DeepSkyBlue, True, True)
                            End If
                        Else
                            RichLogs("failed", Color.Red, True, True)
                            RichLogs("Info : failed nv data coruft", Color.Red, True, True)
                            Return rebootNormal()
                        End If
                    End If
                    RichLogs("IMEI to write", Color.White, False, True)
                    If Imeimtk.IMEI1_Checked = True Then
                        RichLogs(" ⦁ IMEI 1 : ", Color.White, False, False)
                        RichLogs(Imeimtk.IMEI1, Color.DeepSkyBlue, True, True)
                    End If
                    If Imeimtk.IMEI2_Checked = True Then
                        RichLogs(" ⦁ IMEI 2 : ", Color.White, False, False)
                        RichLogs(Imeimtk.IMEI2, Color.DeepSkyBlue, True, True)
                    End If
                    If Main.Menu_Mtk.IMEI_Method = "Oppo/Realme" Then
                        If Returtbis Then
                            If Not WriteNvoppo2() Then
                                Return rebootNormal()
                            End If
                        Else
                            If Not WriteNvoppo() Then
                                Return rebootNormal()
                            End If
                        End If
                        RichLogs("Patching CERT...", Color.White, False, False)
                        Dim Cert = PatchMd1(NVIMEI.MD1IMG)
                        For Each partname As String In New List(Of String)() From {"md1img", "md1img_a"}
                            Dim xm = deteckpartition(partname)
                            Dim value = xm.Item1
                            Dim partition = xm.Item2
                            Dim sector = xm.Item3
                            Dim sectors = xm.Item4
                            If value Then
                                If write_sprase(sector * daconfig.pagesize, Cert.Length, partname, Cert, "user") Then
                                    RichLogs("OK", Color.GreenYellow, True, True)
                                Else
                                    RichLogs("failed", Color.Red, True, True)
                                End If
                                Exit For
                            End If
                        Next
                    ElseIf Main.Menu_Mtk.IMEI_Method = "Vivo" Then
                        WriteNvGeneric()
                    ElseIf Main.Menu_Mtk.IMEI_Method = "Generic 4G" Then
                        WriteNvGeneric()
                    ElseIf Main.Menu_Mtk.IMEI_Method = "XIAOMI" Then
                        If Not WriteNvXiaomiItem() Then
                            Return False
                        End If
                    End If
                End If
                Return rebootNormal()
            Catch ex As Exception
                RichLogs($"Failed", Color.Red, True, True)
                RichLogs($"Info : {ex.Message}", Color.Red, True, True)
                Return False
            End Try
        End Function
        Public Function WriteNvXiaomiItem() As Boolean
            RichLogs("Calculating...", Color.White, False, False)
            Dim filefix = CurDir() & "/data/extension/backup/temp.bin"
            File.WriteAllBytes(filefix, NVIMEI.NVDATA)
            Dim LDOB = Create_LDOB()
            If LDOB Is Nothing Then
                RichLogs("failed", Color.Red, True, True)
                Return False
            End If
            If Not InjectLD0B33(filefix, LDOB) Then
                Return False
            End If
            NVIMEI.NVDATA = File.ReadAllBytes(filefix)
            RichLogs("OK", Color.GreenYellow, True, True)
            If partentries.Item1 IsNot Nothing Then
                For Each rpartition In partentries.Item2.partentries
                    Select Case rpartition.name
                        Case "nvdata"
                            RichLogs("Writing ", Color.White, False, False)
                            RichLogs(rpartition.name.ToUpper, Color.DeepSkyBlue, True, False)
                            RichLogs("...", Color.White, False, False)
                            If write_sprase(addr:=CULng(rpartition.sector * daconfig.pagesize), lengh:=CULng(NVIMEI.NVDATA.Length), rpartition.name, NVIMEI.NVDATA, "user") Then
                                RichLogs("OK", Color.GreenYellow, True, True)
                            Else
                                RichLogs("Failed", Color.Red, True, True)
                            End If
                        Case "nvram"
                            RichLogs("Writing ", Color.White, False, False)
                            RichLogs(rpartition.name.ToUpper, Color.DeepSkyBlue, True, False)
                            RichLogs("...", Color.White, False, False)
                            If format_only(addr:=CULng(rpartition.sector * daconfig.pagesize), lengh:=CULng(rpartition.sectors * daconfig.pagesize), parttype:="user") Then
                                RichLogs("OK", Color.GreenYellow, True, True)
                            Else
                                RichLogs("Failed", Color.Red, True, True)
                            End If
                        Case "nvdata_a"
                            RichLogs("Writing ", Color.White, False, False)
                            RichLogs(rpartition.name.ToUpper, Color.DeepSkyBlue, True, False)
                            RichLogs("...", Color.White, False, False)
                            If write_sprase(addr:=CULng(rpartition.sector * daconfig.pagesize), lengh:=CULng(NVIMEI.NVDATA.Length), rpartition.name, NVIMEI.NVDATA, "user") Then
                                RichLogs("OK", Color.GreenYellow, True, True)
                            Else
                                RichLogs("Failed", Color.Red, True, True)
                            End If
                        Case "nvram_a"
                            RichLogs("Writing ", Color.White, False, False)
                            RichLogs(rpartition.name.ToUpper, Color.DeepSkyBlue, True, False)
                            RichLogs("...", Color.White, False, False)
                            If format_only(addr:=CULng(rpartition.sector * daconfig.pagesize), lengh:=CULng(rpartition.sectors * daconfig.pagesize), parttype:="user") Then
                                RichLogs("OK", Color.GreenYellow, True, True)
                            Else
                                RichLogs("Failed", Color.Red, True, True)
                            End If
                    End Select
                Next rpartition
                File.Delete(filefix)
                Return True
            Else
                Return False
            End If
        End Function
        Public Function WriteNvItem() As Boolean
            If partentries.Item1 IsNot Nothing Then
                For Each rpartition In partentries.Item2.partentries
                    Select Case rpartition.name
                        Case "nvdata"
                            RichLogs("Writing ", Color.White, False, False)
                            RichLogs(rpartition.name.ToUpper, Color.DeepSkyBlue, True, False)
                            RichLogs("...", Color.White, False, False)
                            If Imeimtk.IMEI1_Checked = True Then
                                Dim hasilenc = User_Services.Enc_Imei(Imeimtk.IMEI1)
                                If hasilenc.Item2 = False Then
                                    RichLogs("failed", Color.Red, True, True)
                                    RichLogs(hasilenc.Item1, Color.Red, True, True)
                                    rebootNormal()
                                    Return False
                                End If
                                Dim byteimei1 = HexStringToBytes(hasilenc.Item1)
                                Dim indexnya As Integer = IndexOf(NVIMEI.NVDATA, New Byte() {&H4C, &H44, &H49, &H0, &H10, &HEF, &HA, &H0})
                                If indexnya <> -1 Then
                                    Array.Copy(byteimei1, 0, NVIMEI.NVDATA, indexnya + 64, byteimei1.Length)
                                End If
                            End If
                            If Imeimtk.IMEI2_Checked = True Then
                                Dim hasilenc2 = User_Services.Enc_Imei(Imeimtk.IMEI2)
                                If hasilenc2.Item2 = False Then
                                    RichLogs("failed", Color.Red, True, True)
                                    RichLogs(hasilenc2.Item1, Color.Red, True, True)
                                    rebootNormal()
                                    Return False
                                End If
                                Dim byteimei2 = HexStringToBytes(hasilenc2.Item1)
                                Dim indexnya2 As Integer = IndexOf(NVIMEI.NVDATA, New Byte() {&H4C, &H44, &H49, &H0, &H10, &HEF, &HA, &H0})
                                If indexnya2 <> -1 Then
                                    Array.Copy(byteimei2, 0, NVIMEI.NVDATA, indexnya2 + 64 + 32, byteimei2.Length)
                                End If
                            End If
                            If write_sprase(addr:=CULng(rpartition.sector * daconfig.pagesize), lengh:=CULng(NVIMEI.NVDATA.Length), rpartition.name, NVIMEI.NVDATA, "user") Then
                                RichLogs("OK", Color.GreenYellow, True, True)
                            Else
                                RichLogs("Failed", Color.Red, True, True)
                            End If
                        Case "nvram"
                            RichLogs("Writing ", Color.White, False, False)
                            RichLogs(rpartition.name.ToUpper, Color.DeepSkyBlue, True, False)
                            RichLogs("...", Color.White, False, False)
                            If Imeimtk.IMEI1_Checked = True Then
                                Dim hasilenc = User_Services.Enc_Imei(Imeimtk.IMEI1)
                                If hasilenc.Item2 = False Then
                                    RichLogs("failed", Color.Red, True, True)
                                    RichLogs(hasilenc.Item1, Color.Red, True, True)
                                    rebootNormal()
                                    Return False
                                End If
                                Dim byteimei1 = HexStringToBytes(hasilenc.Item1)
                                Dim indexnya As Integer = IndexOf(NVIMEI.NVRAM, New Byte() {&H4C, &H44, &H49, &H0, &H10, &HEF, &HA, &H0})
                                If indexnya <> -1 Then
                                    Array.Copy(byteimei1, 0, NVIMEI.NVRAM, indexnya + 64, byteimei1.Length)
                                End If
                            End If
                            If Imeimtk.IMEI2_Checked = True Then
                                Dim hasilenc2 = User_Services.Enc_Imei(Imeimtk.IMEI2)
                                If hasilenc2.Item2 = False Then
                                    RichLogs("failed", Color.Red, True, True)
                                    RichLogs(hasilenc2.Item1, Color.Red, True, True)
                                    rebootNormal()
                                    Return False
                                End If
                                Dim byteimei2 = HexStringToBytes(hasilenc2.Item1)
                                Dim indexnya2 As Integer = IndexOf(NVIMEI.NVRAM, New Byte() {&H4C, &H44, &H49, &H0, &H10, &HEF, &HA, &H0})
                                If indexnya2 <> -1 Then
                                    Array.Copy(byteimei2, 0, NVIMEI.NVRAM, indexnya2 + 64 + 32, byteimei2.Length)
                                End If
                            End If
                            If write_sprase(addr:=CULng(rpartition.sector * daconfig.pagesize), lengh:=CULng(NVIMEI.NVRAM.Length), rpartition.name, NVIMEI.NVRAM, "user") Then
                                RichLogs("OK", Color.GreenYellow, True, True)
                            Else
                                RichLogs("Failed", Color.Red, True, True)
                            End If
                        Case "nvdata_a"
                            RichLogs("Writing ", Color.White, False, False)
                            RichLogs(rpartition.name.ToUpper, Color.DeepSkyBlue, True, False)
                            RichLogs("...", Color.White, False, False)
                            If Imeimtk.IMEI1_Checked = True Then
                                Dim hasilenc = User_Services.Enc_Imei(Imeimtk.IMEI1)
                                If hasilenc.Item2 = False Then
                                    RichLogs("failed", Color.Red, True, True)
                                    RichLogs(hasilenc.Item1, Color.Red, True, True)
                                    rebootNormal()
                                    Return False
                                End If
                                Dim byteimei1 = HexStringToBytes(hasilenc.Item1)
                                Dim indexnya As Integer = IndexOf(NVIMEI.NVDATA, New Byte() {&H4C, &H44, &H49, &H0, &H10, &HEF, &HA, &H0})
                                If indexnya <> -1 Then
                                    Array.Copy(byteimei1, 0, NVIMEI.NVDATA, indexnya + 64, byteimei1.Length)
                                End If
                            End If
                            If Imeimtk.IMEI2_Checked = True Then
                                Dim hasilenc2 = User_Services.Enc_Imei(Imeimtk.IMEI2)
                                If hasilenc2.Item2 = False Then
                                    RichLogs("failed", Color.Red, True, True)
                                    RichLogs(hasilenc2.Item1, Color.Red, True, True)
                                    rebootNormal()
                                    Return False
                                End If
                                Dim byteimei2 = HexStringToBytes(hasilenc2.Item1)
                                Dim indexnya2 As Integer = IndexOf(NVIMEI.NVDATA, New Byte() {&H4C, &H44, &H49, &H0, &H10, &HEF, &HA, &H0})
                                If indexnya2 <> -1 Then
                                    Array.Copy(byteimei2, 0, NVIMEI.NVDATA, indexnya2 + 64 + 32, byteimei2.Length)
                                End If
                            End If
                            If write_sprase(addr:=CULng(rpartition.sector * daconfig.pagesize), lengh:=CULng(NVIMEI.NVDATA.Length), rpartition.name, NVIMEI.NVDATA, "user") Then
                                RichLogs("OK", Color.GreenYellow, True, True)
                            Else
                                RichLogs("Failed", Color.Red, True, True)
                            End If
                        Case "nvram_a"
                            RichLogs("Writing ", Color.White, False, False)
                            RichLogs(rpartition.name.ToUpper, Color.DeepSkyBlue, True, False)
                            RichLogs("...", Color.White, False, False)
                            If Imeimtk.IMEI1_Checked = True Then
                                Dim hasilenc = User_Services.Enc_Imei(Imeimtk.IMEI1)
                                If hasilenc.Item2 = False Then
                                    RichLogs("failed", Color.Red, True, True)
                                    RichLogs(hasilenc.Item1, Color.Red, True, True)
                                    rebootNormal()
                                    Return False
                                End If
                                Dim byteimei1 = HexStringToBytes(hasilenc.Item1)
                                Dim indexnya As Integer = IndexOf(NVIMEI.NVRAM, New Byte() {&H4C, &H44, &H49, &H0, &H10, &HEF, &HA, &H0})
                                If indexnya <> -1 Then
                                    Array.Copy(byteimei1, 0, NVIMEI.NVRAM, indexnya + 64, byteimei1.Length)
                                End If
                            End If
                            If Imeimtk.IMEI2_Checked = True Then
                                Dim hasilenc2 = User_Services.Enc_Imei(Imeimtk.IMEI2)
                                If hasilenc2.Item2 = False Then
                                    RichLogs("failed", Color.Red, True, True)
                                    RichLogs(hasilenc2.Item1, Color.Red, True, True)
                                    rebootNormal()
                                    Return False
                                End If
                                Dim byteimei2 = HexStringToBytes(hasilenc2.Item1)
                                Dim indexnya2 As Integer = IndexOf(NVIMEI.NVRAM, New Byte() {&H4C, &H44, &H49, &H0, &H10, &HEF, &HA, &H0})
                                If indexnya2 <> -1 Then
                                    Array.Copy(byteimei2, 0, NVIMEI.NVRAM, indexnya2 + 64 + 32, byteimei2.Length)
                                End If
                            End If
                            If write_sprase(addr:=CULng(rpartition.sector * daconfig.pagesize), lengh:=CULng(NVIMEI.NVRAM.Length), rpartition.name, NVIMEI.NVRAM, "user") Then
                                RichLogs("OK", Color.GreenYellow, True, True)
                            Else
                                RichLogs("Failed", Color.Red, True, True)
                            End If
                    End Select
                Next rpartition
                Return True
            Else
                Return False
            End If
        End Function
        Public Function WriteNvoppo2() As Boolean
            If partentries.Item1 IsNot Nothing Then
                For Each rpartition In partentries.Item2.partentries
                    Select Case rpartition.name
                        Case "nvdata"
                            RichLogs("Writing ", Color.White, False, False)
                            RichLogs(rpartition.name.ToUpper, Color.DeepSkyBlue, True, False)
                            RichLogs("...", Color.White, False, False)
                            If Imeimtk.IMEI1_Checked = True Then
                                Dim hasilenc = User_Services.Enc_Imei(Imeimtk.IMEI1)
                                If hasilenc.Item2 = False Then
                                    RichLogs("failed", Color.Red, True, True)
                                    RichLogs("Info : " & hasilenc.Item1, Color.Red, True, True)
                                    rebootNormal()
                                    Return False
                                End If
                                Dim byteimei1 = HexStringToBytes(hasilenc.Item1)
                                Dim indexnya As Integer = IndexOf(NVIMEI.NVDATA, New Byte() {&H4C, &H44, &H49, &H0, &H10, &HEF, &HA, &H0})
                                If indexnya <> -1 Then
                                    Array.Copy(byteimei1, 0, NVIMEI.NVDATA, indexnya + 64, byteimei1.Length)
                                End If
                            End If
                            If Imeimtk.IMEI2_Checked = True Then
                                Dim hasilenc2 = User_Services.Enc_Imei(Imeimtk.IMEI2)
                                If hasilenc2.Item2 = False Then
                                    RichLogs("failed", Color.Red, True, True)
                                    RichLogs("Info : " & hasilenc2.Item1, Color.Red, True, True)
                                    rebootNormal()
                                    Return False
                                End If
                                Dim byteimei2 = HexStringToBytes(hasilenc2.Item1)
                                Dim indexnya2 As Integer = IndexOf(NVIMEI.NVDATA, New Byte() {&H4C, &H44, &H49, &H0, &H10, &HEF, &HA, &H0})
                                If indexnya2 <> -1 Then
                                    Array.Copy(byteimei2, 0, NVIMEI.NVDATA, indexnya2 + 64 + 32, byteimei2.Length)
                                End If
                            End If
                            If write_sprase(addr:=CULng(rpartition.sector * daconfig.pagesize), lengh:=CULng(NVIMEI.NVDATA.Length), rpartition.name, NVIMEI.NVDATA, "user") Then
                                RichLogs("OK", Color.GreenYellow, True, True)
                            Else
                                RichLogs("Failed", Color.Red, True, True)
                            End If
                        Case "nvram"
                            RichLogs("Writing ", Color.White, False, False)
                            RichLogs(rpartition.name.ToUpper, Color.DeepSkyBlue, True, False)
                            RichLogs("...", Color.White, False, False)
                            If write_sprase(addr:=CULng(rpartition.sector * daconfig.pagesize), lengh:=CULng(NVIMEI.NVRAM.Length), rpartition.name, NVIMEI.NVRAM, "user") Then
                                RichLogs("OK", Color.GreenYellow, True, True)
                            Else
                                RichLogs("Failed", Color.Red, True, True)
                            End If
                        Case "nvdata_a"
                            RichLogs("Writing ", Color.White, False, False)
                            RichLogs(rpartition.name.ToUpper, Color.DeepSkyBlue, True, False)
                            RichLogs("...", Color.White, False, False)
                            If Imeimtk.IMEI1_Checked = True Then
                                Dim hasilenc = User_Services.Enc_Imei(Imeimtk.IMEI1)
                                If hasilenc.Item2 = False Then
                                    RichLogs("failed", Color.Red, True, True)
                                    RichLogs("Info : " & hasilenc.Item1, Color.Red, True, True)
                                    rebootNormal()
                                    Return False
                                End If
                                Dim byteimei1 = HexStringToBytes(hasilenc.Item1)
                                Dim indexnya As Integer = IndexOf(NVIMEI.NVDATA, New Byte() {&H4C, &H44, &H49, &H0, &H10, &HEF, &HA, &H0})
                                If indexnya <> -1 Then
                                    Array.Copy(byteimei1, 0, NVIMEI.NVDATA, indexnya + 64, byteimei1.Length)
                                End If
                            End If
                            If Imeimtk.IMEI2_Checked = True Then
                                Dim hasilenc2 = User_Services.Enc_Imei(Imeimtk.IMEI2)
                                If hasilenc2.Item2 = False Then
                                    RichLogs("failed", Color.Red, True, True)
                                    RichLogs("Info : " & hasilenc2.Item1, Color.Red, True, True)
                                    rebootNormal()
                                    Return False
                                End If
                                Dim byteimei2 = HexStringToBytes(hasilenc2.Item1)
                                Dim indexnya2 As Integer = IndexOf(NVIMEI.NVDATA, New Byte() {&H4C, &H44, &H49, &H0, &H10, &HEF, &HA, &H0})
                                If indexnya2 <> -1 Then
                                    Array.Copy(byteimei2, 0, NVIMEI.NVDATA, indexnya2 + 64 + 32, byteimei2.Length)
                                End If
                            End If
                            If write_sprase(addr:=CULng(rpartition.sector * daconfig.pagesize), lengh:=CULng(NVIMEI.NVDATA.Length), rpartition.name, NVIMEI.NVDATA, "user") Then
                                RichLogs("OK", Color.GreenYellow, True, True)
                            Else
                                RichLogs("Failed", Color.Red, True, True)
                            End If
                        Case "nvram_a"
                            RichLogs("Writing ", Color.White, False, False)
                            RichLogs(rpartition.name.ToUpper, Color.DeepSkyBlue, True, False)
                            RichLogs("...", Color.White, False, False)
                            If write_sprase(addr:=CULng(rpartition.sector * daconfig.pagesize), lengh:=CULng(NVIMEI.NVRAM.Length), rpartition.name, NVIMEI.NVRAM, "user") Then
                                RichLogs("OK", Color.GreenYellow, True, True)
                            Else
                                RichLogs("Failed", Color.Red, True, True)
                            End If
                    End Select
                Next rpartition
                Return True
            Else
                Return False
            End If
        End Function
        Public Function WriteNvoppo() As Boolean
            RichLogs("Calculating...", Color.White, False, False)
            Dim filefix = CurDir() & "/data/extension/backup/temp.bin"
            File.WriteAllBytes(filefix, NVIMEI.NVDATA)
            NVIMEI.NVRAM = Generate_NVRAM(NVIMEI.NVRAM, filefix)
            Dim LDOB = Create_LDOB()
            If LDOB Is Nothing Then
                RichLogs("failed", Color.Red, True, True)
                Return False
            End If
            If Not InjectLD0B22(filefix, LDOB) Then
                Return False
            End If
            NVIMEI.NVDATA = File.ReadAllBytes(filefix)
            RichLogs("OK", Color.GreenYellow, True, True)
            If partentries.Item1 IsNot Nothing Then
                For Each rpartition In partentries.Item2.partentries
                    Select Case rpartition.name
                        Case "nvdata"
                            RichLogs("Writing ", Color.White, False, False)
                            RichLogs(rpartition.name.ToUpper, Color.DeepSkyBlue, True, False)
                            RichLogs("...", Color.White, False, False)
                            If write_sprase(addr:=CULng(rpartition.sector * daconfig.pagesize), lengh:=CULng(NVIMEI.NVDATA.Length), rpartition.name, NVIMEI.NVDATA, "user") Then
                                RichLogs("OK", Color.GreenYellow, True, True)
                            Else
                                RichLogs("Failed", Color.Red, True, True)
                            End If
                        Case "nvram"
                            RichLogs("Writing ", Color.White, False, False)
                            RichLogs(rpartition.name.ToUpper, Color.DeepSkyBlue, True, False)
                            RichLogs("...", Color.White, False, False)
                            If write_sprase(addr:=CULng(rpartition.sector * daconfig.pagesize), lengh:=CULng(NVIMEI.NVRAM.Length), rpartition.name, NVIMEI.NVRAM, "user") Then
                                RichLogs("OK", Color.GreenYellow, True, True)
                            Else
                                RichLogs("Failed", Color.Red, True, True)
                            End If
                        Case "nvdata_a"
                            RichLogs("Writing ", Color.White, False, False)
                            RichLogs(rpartition.name.ToUpper, Color.DeepSkyBlue, True, False)
                            RichLogs("...", Color.White, False, False)
                            If write_sprase(addr:=CULng(rpartition.sector * daconfig.pagesize), lengh:=CULng(NVIMEI.NVDATA.Length), rpartition.name, NVIMEI.NVDATA, "user") Then
                                RichLogs("OK", Color.GreenYellow, True, True)
                            Else
                                RichLogs("Failed", Color.Red, True, True)
                            End If
                        Case "nvram_a"
                            RichLogs("Writing ", Color.White, False, False)
                            RichLogs(rpartition.name.ToUpper, Color.DeepSkyBlue, True, False)
                            RichLogs("...", Color.White, False, False)
                            If write_sprase(addr:=CULng(rpartition.sector * daconfig.pagesize), lengh:=CULng(NVIMEI.NVRAM.Length), rpartition.name, NVIMEI.NVRAM, "user") Then
                                RichLogs("OK", Color.GreenYellow, True, True)
                            Else
                                RichLogs("Failed", Color.Red, True, True)
                            End If
                    End Select
                Next rpartition
                File.Delete(filefix)
                Return True
            Else
                Return False
            End If
        End Function
        Public Function WriteNvGeneric() As Boolean
            RichLogs("Calculating...", Color.White, False, False)
            Dim filefix = CurDir() & "/data/extension/backup/temp.bin"
            If File.Exists(filefix) Then
                File.Delete(filefix)
            End If
            File.WriteAllBytes(filefix, NVIMEI.NVDATA)
            NVIMEI.NVRAM = Generate_NVRAM(NVIMEI.NVRAM, filefix)
            Dim LDOB = Create_LDOB()
            If LDOB Is Nothing Then
                RichLogs("failed", Color.Red, True, True)
                Return False
            End If
            If Not Protocol_generic1(filefix) Then
                Return False
            End If
            If Not Protocol_generic2(filefix, LDOB) Then
                Return False
            End If
            NVIMEI.NVDATA = File.ReadAllBytes(filefix)
            RichLogs("OK", Color.GreenYellow, True, True)
            If partentries.Item1 IsNot Nothing Then
                For Each rpartition In partentries.Item2.partentries
                    Select Case rpartition.name
                        Case "nvdata"
                            RichLogs("Writing ", Color.White, False, False)
                            RichLogs(rpartition.name.ToUpper, Color.DeepSkyBlue, True, False)
                            RichLogs("...", Color.White, False, False)
                            If write_sprase(addr:=CULng(rpartition.sector * daconfig.pagesize), lengh:=CULng(NVIMEI.NVDATA.Length), rpartition.name, NVIMEI.NVDATA, "user") Then
                                RichLogs("OK", Color.GreenYellow, True, True)
                            Else
                                RichLogs("Failed", Color.Red, True, True)
                            End If
                        Case "nvram"
                            RichLogs("Writing ", Color.White, False, False)
                            RichLogs(rpartition.name.ToUpper, Color.DeepSkyBlue, True, False)
                            RichLogs("...", Color.White, False, False)
                            If write_sprase(addr:=CULng(rpartition.sector * daconfig.pagesize), lengh:=CULng(NVIMEI.NVRAM.Length), rpartition.name, NVIMEI.NVRAM, "user") Then
                                RichLogs("OK", Color.GreenYellow, True, True)
                            Else
                                RichLogs("Failed", Color.Red, True, True)
                            End If
                        Case "nvdata_a"
                            RichLogs("Writing ", Color.White, False, False)
                            RichLogs(rpartition.name.ToUpper, Color.DeepSkyBlue, True, False)
                            RichLogs("...", Color.White, False, False)
                            If write_sprase(addr:=CULng(rpartition.sector * daconfig.pagesize), lengh:=CULng(NVIMEI.NVDATA.Length), rpartition.name, NVIMEI.NVDATA, "user") Then
                                RichLogs("OK", Color.GreenYellow, True, True)
                            Else
                                RichLogs("Failed", Color.Red, True, True)
                            End If
                        Case "nvram_a"
                            RichLogs("Writing ", Color.White, False, False)
                            RichLogs(rpartition.name.ToUpper, Color.DeepSkyBlue, True, False)
                            RichLogs("...", Color.White, False, False)
                            If write_sprase(addr:=CULng(rpartition.sector * daconfig.pagesize), lengh:=CULng(NVIMEI.NVRAM.Length), rpartition.name, NVIMEI.NVRAM, "user") Then
                                RichLogs("OK", Color.GreenYellow, True, True)
                            Else
                                RichLogs("Failed", Color.Red, True, True)
                            End If
                    End Select
                Next rpartition
                File.Delete(filefix)
                Return True
            Else
                Return False
            End If
        End Function
        Public Class NVIMEI
            Public Shared Property NVDATA As Byte()
            Public Shared Property NVRAM As Byte()
            Public Shared Property SECCFG As Byte()
            Public Shared Property MD1IMG As Byte()
            Public Shared Property OLD_IMEI0 As String
            Public Shared Property OLD_IMEI1 As String

        End Class
        Public Function Generate_allmap(allmap As Byte(), file_NVDATA As String) As Byte()
            Dim Buff_Copy = allmap
            Dim disk As ExtDisk = ExtDisk.Open(file_NVDATA)
            Dim fs As ExtFileSystem = ExtFileSystem.Open(disk)
            Dim listnvram As String() = fs.GetFiles("/", "*", SearchOption.AllDirectories)
            fs.Dispose()
            disk.Dispose()
            If listnvram Is Nothing Then
                Return Nothing
            End If
            Dim mount As String
            Dim key = Encoding.UTF8.GetBytes("/mnt/vendor/nvdata")
            Dim ss = IndexOf(Buff_Copy, key)
            If ss > 0 Then
                mount = "/mnt/vendor/nvdata"
            Else
                mount = "/vendor/nvdata"
            End If
            Dim count = 0
            Using writer As New BinaryWriter(New MemoryStream(Buff_Copy))
                For Each fz In listnvram
                    ProcessBar1(count, listnvram.Count)
                    Dim A1 = mount & fz
                    Console.Write(A1)
                    Dim data As Byte() = Nothing
                    If A1 = mount + "/APCFG/APRDEB/WIFI" Then
                        Dim dd = Encoding.UTF8.GetBytes(A1)
                        Dim uu = Xtra_Mod.BytesToHextring(dd) + "00"
                        data = HexStringToBytes(uu)
                        Console.WriteLine(Xtra_Mod.BytesToHextring(data))
                    ElseIf A1 = mount + "/APCFG/APRDEB/WIFI_CUSTOM" Then
                        data = Encoding.UTF8.GetBytes(A1)
                    Else
                        data = Encoding.UTF8.GetBytes(A1)
                    End If
                    Dim result = IndexOf(Buff_Copy, data)
                    If result > 0 Then
                        Console.Write(" offsite=" & result)
                        Dim ByteZero_size = Math.Max(0, 128 - data.Length)
                        Console.Write(" ByteZero_size=" & ByteZero_size)
                        writer.BaseStream.Seek(result, SeekOrigin.Begin)
                        writer.Write(data)
                        writer.Write(New Byte(ByteZero_size - 1) {})
                    End If
                    count += 1
                Next
            End Using
            Return Buff_Copy
        End Function
        Public Function Generate_NVRAM(nvram As Byte(), file_NVDATA As String) As Byte()
            Dim ofset = IndexOf(nvram, New Byte() {&HFF, &HFF, &HFF, &HFF, &HFF, &HFF, &HFF, &HFF, &HFF, &HFF, &HFF, &HFF, &HFF, &HFF, &HFF, &HFF})
            Dim Buff_Copy = nvram.Take(ofset).ToArray
            Dim disk As ExtDisk = ExtDisk.Open(file_NVDATA)
            Dim fs As ExtFileSystem = ExtFileSystem.Open(disk)
            Dim listnvram As String() = fs.GetFiles("/", "*", SearchOption.AllDirectories)
            fs.Dispose()
            disk.Dispose()
            If listnvram Is Nothing Then
                Return Nothing
            End If
            Dim mount As String
            Dim key = Encoding.UTF8.GetBytes("/mnt/vendor/nvdata")
            Dim ss = IndexOf(Buff_Copy, key)
            If ss > 0 Then
                mount = "/mnt/vendor/nvdata"
            Else
                mount = "/vendor/nvdata"
            End If
            Dim count = 0
            Using writer As New BinaryWriter(New MemoryStream(Buff_Copy))
                For Each fz In listnvram
                    ProcessBar1(count, listnvram.Count)
                    Dim A1 = mount & fz
                    Console.Write(A1)
                    Dim data As Byte() = Nothing
                    If A1 = mount + "/APCFG/APRDEB/WIFI" Then
                        Dim dd = Encoding.UTF8.GetBytes(A1)
                        Dim uu = Xtra_Mod.BytesToHextring(dd) + "00"
                        data = HexStringToBytes(uu)
                        Console.WriteLine(Xtra_Mod.BytesToHextring(data))
                    ElseIf A1 = mount + "/APCFG/APRDEB/WIFI_CUSTOM" Then
                        data = Encoding.UTF8.GetBytes(A1)
                    Else
                        data = Encoding.UTF8.GetBytes(A1)
                    End If
                    Dim result = IndexOf(Buff_Copy, data)
                    If result > 0 Then
                        Console.Write(" offsite=" & result)
                        Dim ByteZero_size = Math.Max(0, 128 - data.Length)
                        Console.Write(" ByteZero_size=" & ByteZero_size)
                        writer.BaseStream.Seek(result, SeekOrigin.Begin)
                        writer.Write(data)
                        writer.Write(New Byte(ByteZero_size - 1) {})
                    End If
                    count += 1
                Next
            End Using
            Return Buff_Copy
        End Function
        Public Sub CALIBRAT_OPPO(nvdataImagePath As String)
            Dim disk As ExtDisk = ExtDisk.Open(nvdataImagePath)
            Dim fs As ExtFileSystem = ExtFileSystem.Open(disk)
            Try
                Dim INFO_FILE As String = "/md/NVRAM/INFO_FILE"
                Dim LD0B_001 As String = "/md/NVRAM/NVD_IMEI/LD0B_001"
                Dim FILELIST As String = "/md/NVRAM/NVD_IMEI/FILELIST"
                Dim OEM1_000 As String = "/md/NVRAM/CALIBRAT/OEM1_000"
                Dim ULT1_000 As String = "/md/NVRAM/CALIBRAT/ULT1_000"
                Dim data As Byte() = User_Services.programs_download("data_id/Mediatek/Extra/LD0B_001")
                If Not fs.FileExists(LD0B_001) Then
                    If fs.FileExists(FILELIST) Then
                        fs.RenameFile(FILELIST, LD0B_001)
                        Console.WriteLine("rename FILELIST to LD0B_001")
                        Using extStream As ExtFileStream = fs.OpenFile(LD0B_001, FileMode.Open, FileAccess.Write)
                            extStream.Write(data, 0, data.Length)
                        End Using
                    Else
                        Using extStream As ExtFileStream = fs.OpenFile(LD0B_001, FileMode.Create, FileAccess.Write)
                            extStream.Write(data, 0, data.Length)
                        End Using
                    End If
                Else
                    Using extStream As ExtFileStream = fs.OpenFile(LD0B_001, FileMode.Open, FileAccess.Write)
                        extStream.Write(data, 0, data.Length)
                    End Using
                End If
                Console.WriteLine("write LD0B_001 ok")
                If fs.FileExists(OEM1_000) Then
                    fs.RenameFile(OEM1_000, ULT1_000)
                    Console.WriteLine("rename OEM1_000 to ULT1_000")
                End If
                If fs.FileExists(INFO_FILE) Then
                    fs.DeleteFile(INFO_FILE)
                    Console.WriteLine("FILELIST ok delete")
                End If
                fs.Dispose()
                disk.Dispose()
            Catch ex As Exception
                fs.Dispose()
                disk.Dispose()
            End Try
        End Sub
        Public Function Protocol_generic1(nvdataImagePath As String) As Boolean
            Try
                Dim data As Byte() = Nothing
                Dim disk As ExtDisk = ExtDisk.Open(nvdataImagePath)
                Dim fs As ExtFileSystem = ExtFileSystem.Open(disk)
                Dim AllMap As String = "AllMap"
                If fs.FileExists(AllMap) Then
                    Console.WriteLine("allmap ok read")
                    Using extStream As ExtFileStream = fs.OpenFile(AllMap, FileMode.Open, FileAccess.Read)
                        Dim datafile(extStream.Length - 1) As Byte
                        extStream.Read(datafile, 0, datafile.Length)
                        data = datafile
                    End Using
                End If
                fs.Dispose()
                disk.Dispose()
                If Not data Is Nothing Then
                    data = Generate_allmap(data, nvdataImagePath)
                End If
                Console.WriteLine("data:" & BytesToHextring(data))
                disk = ExtDisk.Open(nvdataImagePath)
                fs = ExtFileSystem.Open(disk)
                Using extStream As ExtFileStream = fs.OpenFile(AllMap, FileMode.Open, FileAccess.Write)
                    extStream.Write(data, 0, data.Length)
                End Using
                Console.WriteLine("writedataok")
                fs.Dispose()
                disk.Dispose()
                Return True
            Catch ex As Exception
                RichLogs("failed", Color.Red, True, True)
                Return False
            End Try
            Return False
        End Function
        Public Function Protocol_generic2(nvdataImagePath As String, LDO_Byte As Byte()) As Boolean
            Try
                Using disk As ExtDisk = ExtDisk.Open(nvdataImagePath)
                    Using fs As ExtFileSystem = ExtFileSystem.Open(disk)
                        'allfile
                        Dim AllFile As String = "AllFile"
                        Dim bin5 = Nothing
                        Using extStream As ExtFileStream = fs.OpenFile(AllFile, FileMode.Open, FileAccess.Read)
                            Dim datafile(extStream.Length - 1) As Byte
                            extStream.Read(datafile, 0, datafile.Length)
                            bin5 = datafile
                        End Using
                        Dim indexnya As Integer = IndexOf(bin5, New Byte() {&H4C, &H44, &H49, &H0, &H10, &HEF, &HA, &H0})
                        If indexnya <> -1 Then
                            Array.Copy(LDO_Byte, 0, bin5, indexnya, LDO_Byte.Length)
                        End If
                        Using extStream As ExtFileStream = fs.OpenFile(AllFile, FileMode.Open, FileAccess.Write)
                            extStream.Write(bin5, 0, bin5.Length)
                        End Using
                        'cert
                        Dim targetPath As String = "/md/NVRAM/NVD_IMEI/LD0B_001"
                        Dim LD32_000 = "/md/NVRAM/NVD_DATA/LD32_000"
                        Dim DH1M_000 = "/md/NVRAM/NVD_DATA/DH1M_000"
                        Dim DH0Y_003 = "/md/NVRAM/NVD_DATA/DH0Y_003"
                        Dim DH1K_000 = "/md/NVRAM/NVD_DATA/DH1K_000"
                        If fs.FileExists(LD32_000) Then
                            fs.DeleteFile(LD32_000)
                        End If
                        If fs.FileExists(DH1M_000) Then
                            fs.DeleteFile(DH1M_000)
                        End If
                        If fs.FileExists(DH0Y_003) Then
                            fs.DeleteFile(DH0Y_003)
                        End If
                        If fs.FileExists(DH1K_000) Then
                            fs.DeleteFile(DH1K_000)
                        End If
                        Dim INFO_FILE = "/md/NVRAM/INFO_FILE"
                        If fs.FileExists(INFO_FILE) Then
                            fs.DeleteFile(INFO_FILE)
                        End If
                        Dim buff As Byte() = LDO_Byte
                        Using extStream As ExtFileStream = fs.OpenFile(targetPath, FileMode.Create, FileAccess.Write)
                            extStream.Write(buff, 0, buff.Length)
                        End Using
                    End Using
                End Using
                Return True
            Catch ex As Exception
                RichLogs("failed", Color.Red, True, True)
                Return False
            End Try
            Return False
        End Function
        Public Function InjectLD0B33(nvdataImagePath As String, LDO_Byte As Byte()) As Boolean
            Try
                Using disk As ExtDisk = ExtDisk.Open(nvdataImagePath)

                    Using fs As ExtFileSystem = ExtFileSystem.Open(disk)
                        Dim INFO_FILE = "/md/NVRAM/INFO_FILE"
                        If fs.FileExists(INFO_FILE) Then
                            Using extStream As ExtFileStream = fs.OpenFile(INFO_FILE, FileMode.Open, FileAccess.Write)
                                extStream.Write(New Byte() {&H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0}, 0, 8)
                            End Using
                        End If

                        Dim CSSD_000 = "/md/NVRAM/NVD_IMEI/CSSD_000"
                        If fs.FileExists(CSSD_000) Then
                            Using extStream As ExtFileStream = fs.OpenFile(CSSD_000, FileMode.Open, FileAccess.Write)
                                Dim CS_Length = CInt(extStream.Length)
                                Dim New_Byte0 As Byte() = New Byte(CS_Length - 72) {}
                                extStream.Seek(64, SeekOrigin.Begin)
                                extStream.Write(New_Byte0, 0, New_Byte0.Length)

                                extStream.Seek(CS_Length - 8, SeekOrigin.Begin)
                                extStream.Write(New Byte() {&HEF, &HCD, &H0, &H0, &H0, &H0, &H0, &H0}, 0, 8)
                            End Using
                        End If
                        Dim buff As Byte() = LDO_Byte
                        Dim targetPath As String = "/md/NVRAM/NVD_IMEI/LD0B_001"
                        Using extStream As ExtFileStream = fs.OpenFile(targetPath, FileMode.Create, FileAccess.Write)
                            extStream.Write(buff, 0, buff.Length)
                        End Using
                    End Using
                End Using
                Return True
            Catch ex As Exception
                RichLogs("failed", Color.Red, True, True)
                Return False
            End Try
            Return False
        End Function
        Public Function InjectLD0B22(nvdataImagePath As String, LDO_Byte As Byte()) As Boolean
            Try
                Using disk As ExtDisk = ExtDisk.Open(nvdataImagePath)
                    Using fs As ExtFileSystem = ExtFileSystem.Open(disk)
                        Dim Origin_name = "/md/NVRAM/NVD_IMEI/FILELIST"
                        Dim targetPath As String = "/md/NVRAM/NVD_IMEI/LD0B_001"
                        If fs.FileExists(Origin_name) Then
                            If fs.FileExists(targetPath) Then
                                fs.DeleteFile(targetPath)
                            End If
                            fs.RenameFile(Origin_name, targetPath)
                        End If
                        Dim A1 = "/md/NVRAM/CALIBRAT/OEM1_000"
                        Dim A2 = "/md/NVRAM/CALIBRAT/ULT1_000"
                        If fs.FileExists(A1) Then
                            If fs.FileExists(A2) Then
                                fs.DeleteFile(A2)
                            End If
                            fs.RenameFile(A1, A2)
                        End If
                        Dim INFO_FILE = "/md/NVRAM/INFO_FILE"
                        If fs.FileExists(INFO_FILE) Then
                            fs.DeleteFile(INFO_FILE)
                        End If
                        Dim buff As Byte() = LDO_Byte
                        Using extStream As ExtFileStream = fs.OpenFile(targetPath, FileMode.Create, FileAccess.Write)
                            extStream.Write(buff, 0, buff.Length)
                        End Using
                    End Using
                End Using
                Return True
            Catch ex As Exception
                RichLogs("failed", Color.Red, True, True)
                Return False
            End Try
            Return False
        End Function
        Private Function Create_LDOB() As Byte()
            Dim LDOB_Byte As Byte()
            Try
                Dim IMEI1_str = User_Services.Enc_Imei(Imeimtk.IMEI1)
                Dim IMEI2_str = User_Services.Enc_Imei(Imeimtk.IMEI2)
                If IMEI1_str.Item2 = False Then
                    RichLogs("failed", Color.Red, True, True)
                    RichLogs(IMEI1_str.Item1, Color.Red, True, True)
                    Return {}
                End If
                Dim IMEI1_32 = HexStringToBytes(IMEI1_str.Item1)
                Dim IMEI2_32 = HexStringToBytes(IMEI2_str.Item1)
                Using ms As New MemoryStream()
                    Using writer As New BinaryWriter(ms)
                        Dim Header_awal_64 = HexStringToBytes("4C 44 49 00 10 EF 0A 00 0A 00 00 00 0A 40 00 00 00 20 00 00 00 00 00 00 00 00 00 00 00 00 A2 44 00 00 00 00 00 00 00 00 00 00 00 00 01 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00")
                        Dim Header_akhir_32 = HexStringToBytes("4A B9 6D 2F 1A 79 25 C7 00 DB 7E 7F 21 77 56 79 3F 08 6B AD D5 6D 9F A3 8E BF 88 56 D4 AE A0 A7")
                        writer.Write(Header_awal_64)
                        writer.Write(IMEI1_32)
                        writer.Write(IMEI2_32)
                        For i = 0 To 7
                            writer.Write(Header_akhir_32)
                        Next
                    End Using
                    LDOB_Byte = ms.ToArray()
                End Using
            Catch ex As Exception
                RichLogs("failed", Color.Red, True, True)
                Return Nothing
            End Try
            Return LDOB_Byte
        End Function
        Public Function Fixdl() As Boolean
            Try
                Dim filez = User_List.fixfile
                Dim data = String.Empty
                RichLogs("Reading Database...", Color.White, False, False)
                For Each info As User_List.Fixdl In filez
                    If info.Devices.Contains($"{User_List.Devices} {User_List.Model}") Then
                        data = info.oppocustom.ToString() & vbLf + info.ocdt.ToString()
                    End If
                Next
                If data = String.Empty Then
                    RichLogs("Failed", Color.Red, True, True)
                    RichLogs("File Not Found!", Color.Red, True, True)
                End If
                RichLogs("OK", Color.GreenYellow, True, True)
                Using stringReader As StringReader = New StringReader(data)
                    While stringReader.Peek() <> -1
                        Dim text As String = stringReader.ReadLine()
                        If Not Equals(text, String.Empty) Then
                            Dim xm = deteckpartition(text.Replace(".bin", "").Replace(".img", ""))
                            Dim value = xm.Item1
                            Dim partition = xm.Item2
                            Dim sector = xm.Item3
                            Dim sectors = xm.Item4
                            If value Then
                                RichLogs("Downloding Filedata...", Color.White, False, False)
                                Dim fildata = User_Services.programsdata(User_List.Brand, $"{User_List.Devices} {User_List.Model}", text)
                                If fildata Is Nothing Then
                                    RichLogs("Failed", Color.Red, True, True)
                                    Return False
                                End If
                                RichLogs("OK", Color.GreenYellow, True, True)
                                RichLogs("Writing ", Color.White, False, False)
                                RichLogs(text, Color.DeepSkyBlue, True, False)
                                RichLogs("...", Color.White, False, False)
                                If write_sprase(sector * daconfig.pagesize, sectors * daconfig.pagesize, partition, fildata, "user") Then
                                    RichLogs("OK", Color.GreenYellow, True, True)
                                Else
                                    RichLogs("Failed", Color.Red, True, True)
                                End If
                            End If
                        End If
                    End While
                End Using
                Return rebootNormal()
            Catch ex As Exception
                RichLogs($"Failed", Color.Red, True, True)
                RichLogs($"Info : {ex.Message}", Color.Red, True, True)
                Return False
            End Try
        End Function
        Public Function eraseonly(ByVal partlist As List(Of String), Optional ByVal reboot As Boolean = True, Optional ByVal parttype As String = "user") As Boolean
            Dim newsec As Boolean = False
            If Main.Menu_Mtk.Cmb_Da.Text = "AUTH_PRELOADER_V5_SEC2025" Then
                newsec = True
            Else
                newsec = False
            End If
            For i As Integer = 0 To partlist.Count - 1
                Console.WriteLine("detect:" & partlist(i))
                Dim xm = deteckpartition(partlist(i))
                Dim value = xm.Item1
                Dim partition = xm.Item2
                Dim sector = xm.Item3
                Dim sectors = xm.Item4
                If value Then
                    If newsec Then
                        RichLogs($"Formating ", Color.White)
                        RichLogs($"{partition.Replace("frp", "FRP").Replace("persisten", "FRP").Replace("persist", "Account ID").Replace("userdata", "Userdata")}", Color.DeepSkyBlue, True)
                        RichLogs("...", Color.White)
                        Dim dataku = User_Services.programs_download("")
                        If format_vivo(partition, dataku) Then
                            RichLogs("OK", Color.GreenYellow, True, True)
                        Else
                            RichLogs("Failed", Color.Red, True, True)
                        End If
                    Else
                        RichLogs($"Formating ", Color.White)
                        RichLogs($"{partition.Replace("frp", "FRP").Replace("persisten", "FRP").Replace("persist", "Account ID").Replace("userdata", "Userdata")}", Color.DeepSkyBlue, True)
                        RichLogs("...", Color.White)
                        If format_only(sector * daconfig.pagesize, sectors * daconfig.pagesize, parttype) Then
                            RichLogs("OK", Color.GreenYellow, True, True)
                        Else
                            RichLogs("Failed", Color.Red, True, True)
                        End If
                    End If
                End If
            Next i
            If reboot Then
                Return rebootNormal()
            End If
            Return reboot
        End Function
        Public Function nvdataerase(ByVal partlist As List(Of String), ByVal destination As String, Optional ByVal bacup As Boolean = False, Optional ByVal reboot As Boolean = False) As Boolean
            listpartition.listspart.Clear()
            If bacup Then
                For i As Integer = 0 To partlist.Count - 1
                    Dim xm = deteckpartition(partlist(i))
                    Dim value = xm.Item1
                    Dim partition = xm.Item2
                    Dim sector = xm.Item3
                    Dim sectors = xm.Item4
                    If value Then
                        listpartition.listspart.Add(New listpartition(i, partition, $"{partition}.img", sector * config.pagesize, sectors * config.pagesize))
                    End If
                Next i
            End If
            Return eraseonly(partlist, reboot)
        End Function
        Public Function nvdatawrite(ByVal partlist As List(Of String), ByVal destination As String, Optional ByVal bacup As Boolean = False, Optional ByVal reboot As Boolean = False) As Boolean
            listpartition.listspart.Clear()
            If bacup Then
                For i As Integer = 0 To partlist.Count - 1
                    Dim xm = deteckpartition(partlist(i))
                    Dim value = xm.Item1
                    Dim partition = xm.Item2
                    Dim sector = xm.Item3
                    Dim sectors = xm.Item4
                    If value Then
                        listpartition.listspart.Add(New listpartition(i, partition, $"{partition}.img", sector * config.pagesize, sectors * config.pagesize))
                    End If
                Next i
                read_scatter(listpartition.listspart, destination)
            End If
            Return eraseonly(partlist, reboot)
        End Function
        Public Function Flashfactory(ByVal partlist As List(Of String), Optional ByVal bacup As Boolean = False, Optional ByVal rebbot As Boolean = False) As Boolean

            If bacup Then
                Dim ploader = read_by_name(&H0, daconfig.boot1size, partlist(0), "boot1")
                File.WriteAllBytes("data/preloader.bin", ploader)
                Dim result = daconfig.m_extract_loader(ploader)
                If result.Item2.Length > 0 Then
                    emi_name = result.Item1
                    RichLogs(" Reading ", Color.White, False, False)
                    RichLogs(partlist(0), Color.DeepSkyBlue, True, False)
                    RichLogs(" ...", Color.White, False, False)
                    File.WriteAllBytes($"{mediaset.Scatterxml}/{result.Item1}", result.Item2)
                    RichLogs("OK", Color.GreenYellow, True, True)
                Else
                    emi_name = String.Empty
                    RichLogs(" Reading ", Color.White, False, False)
                    RichLogs(partlist(0), Color.DeepSkyBlue, True, False)
                    RichLogs(" ...", Color.White, False, False)
                    RichLogs("Failed", Color.Red, True, True)
                End If
                Dim pgpt = read_by_name(&H0, daconfig.boot1size \ &H80, "pgpt", "boot1")
                File.WriteAllBytes($"{mediaset.Scatterxml}/pgpt.bin", pgpt)
                pgpt = read_by_name(&H0, daconfig.boot1size \ &H80, "sgpt", "user")
                File.WriteAllBytes($"{mediaset.Scatterxml}/sgpt.bin", pgpt)
            End If
            If String.IsNullOrEmpty(emi_name) Then
                RichLogs("Request preloader Eng Server....", Color.White)
            Else
                RichLogs($"Request {emi_name} Eng Server...", Color.White)
            End If
            Dim loader = User_Services.programsdata(User_List.Brand, User_List.Devices + " " + User_List.Model, "preloader.bin")
            If loader.Length > 0 Then
                RichLogs("OK", Color.GreenYellow, True, True)
                Dim emi = daconfig.m_extract_loader(loader)
                RichLogs(" Writing ", Color.White, False, False)
                RichLogs(partlist(0), Color.DeepSkyBlue, True, False)
                RichLogs(" ...", Color.White, False, False)
                If write_sprase(0, loader.Length, partlist(0), loader, "boot1") Then
                    RichLogs("OK", Color.GreenYellow, True, True)
                Else
                    RichLogs("Failed", Color.Red, True, True)
                End If
                RichLogs(" Writing ", Color.White, False, False)
                RichLogs(partlist(0) & "_backup", Color.DeepSkyBlue, True, False)
                RichLogs(" ...", Color.White, False, False)
                If write_sprase(0, loader.Length, $"{partlist(0)}_backup", loader, "boot2") Then
                    RichLogs("OK", Color.GreenYellow, True, True)
                Else
                    RichLogs("Failed", Color.Red, True, True)
                End If
            Else
                RichLogs("Failed", Color.Red, True, True)
            End If
            If rebbot Then
                Return rebootNormal()
            End If
            Return rebbot
        End Function
        Public Function read_scatter(ByVal address As List(Of listpartition), ByVal filetype As String, Optional ByVal parttype As String = "user") As Boolean
            RichLogs(String.Empty, Color.Transparent, True, True)
            Dim destination As String = Path.GetDirectoryName(filetype)
            '  RichLogs("debugs los " & destination, Color.Red, True, True)
            For i As Integer = 0 To address.Count - 1
                If i = 0 Then
                    scatter.scatter_txt($"{config.chipconfig.name}", daconfig.flashtype.ToUpper(), $"{filetype}.txt")
                    If daconfig.flashtype = "ufs" Then
                        scatter.scatter_xml($"{config.chipconfig.name}", daconfig.flashtype.ToUpper(), $"{filetype}.xml")
                    End If
                End If
                If address(i).partname = "preloader" Then
                    Dim ploader = read_by_name(address(i).start, address(i).size, address(i).partname, "boot1")
                    Dim result = daconfig.m_extract_loader(ploader)
                    If result.Item2.Length > 0 Then
                        emi_name = result.Item1
                        RichLogs("Reading ", Color.White, False, False)
                        RichLogs(address(i).partname, Color.DeepSkyBlue, True, False)
                        RichLogs(" ...", Color.White, False, False)
                        File.WriteAllBytes($"{destination}/{result.Item1}", result.Item2)
                        scatter.preloader_txt(daconfig.flashtype.ToUpper(), $"{address(i).value}", address(i).partname, emi_name, CInt(daconfig.boot1size), $"{filetype}.txt")
                        If daconfig.flashtype = "ufs" Then
                            scatter.preloader_xml(daconfig.flashtype.ToUpper(), $"{address(i).value}", address(i).partname, emi_name, CInt(daconfig.boot1size), $"{filetype}.xml")
                        End If
                        RichLogs("OK", Color.GreenYellow, True, True)
                    Else
                        RichLogs("Reading ", Color.White, False, False)
                        RichLogs(address(i).partname, Color.DeepSkyBlue, True, False)
                        RichLogs(" ...", Color.White, False, False)
                        RichLogs("Failed", Color.Red, True, True)
                    End If
                Else
                    RichLogs("Reading ", Color.White, False, False)
                    RichLogs(address(i).partname, Color.DeepSkyBlue, True, False)
                    RichLogs(" ...", Color.White, False, False)
                    Console.WriteLine($"read_firmware: {address(i).start:X}  {address(i).size:X}  {destination}/{address(i).filename}")
                    If read_partition(address(i).start, address(i).size, address(i).partname, $"{destination}/{address(i).filename}", parttype) Then
                        scatter.get_partition_txt(daconfig.flashtype.ToUpper(), $"{address(i).value}", address(i).partname, $"0x{address(i).start:X}", $"0x{address(i).size:X}", $"{filetype}.txt")
                        If daconfig.flashtype = "ufs" Then
                            scatter.get_partition_xml(daconfig.flashtype.ToUpper(), $"{address(i).value}", address(i).partname, $"0x{address(i).start:X}", $"0x{address(i).size:X}", $"{filetype}.xml")
                        End If
                        RichLogs("OK", Color.GreenYellow, True, True)
                    Else
                        RichLogs("Failed", Color.Red, True, True)
                    End If
                End If
                If all_woker.worker.CancellationPending Then
                    Exit For
                End If
            Next i
            If daconfig.flashtype = "ufs" AndAlso File.Exists($"{filetype}.xml") Then
                File.AppendAllText($"{filetype}.xml", "</root>")
            End If
            Return True
        End Function
        Public Function FlashDownloadMode(ByVal partlist As List(Of partitionaddr), Optional ByVal parttype As String = "user") As Boolean
            Dim preloader_backup As Boolean = False
            For i As Integer = 0 To partlist.Count - 1
                If partlist(i).partname = "preloader_backup" Then
                    preloader_backup = True
                    Exit For
                End If
            Next i
            For i As Integer = 0 To partlist.Count - 1
                If partlist(i).partname = "preloader" OrElse partlist(i).partname = "preloader_a" AndAlso File.Exists(partlist(i).filepath) Then
                    RichLogs(" Writing ", Color.White, False, False)
                    RichLogs(partlist(i).partname, Color.DeepSkyBlue, True, False)
                    RichLogs(" ...", Color.White, False, False)

                    ' RichLogs("DEBUGS " & partlist(i).startlba.Hex(), Color.GreenYellow, True, True)
                    ' RichLogs("DEBUGS " & partlist(i).lateslba.Hex(), Color.GreenYellow, True, True)

                    If daxml.FlashDownload(partlist(i).startlba.Hex(), (New FileInfo(partlist(i).filepath)).Length, partlist(i).partname, partlist(i).filepath, "boot1") Then
                        RichLogs("OK", Color.GreenYellow, True, True)
                    Else
                        RichLogs("Failed", Color.Red, True, True)
                    End If
                    If Not preloader_backup Then
                        RichLogs(" Writing ", Color.White, False, False)
                        RichLogs(partlist(i).partname & "_backup", Color.DeepSkyBlue, True, False)
                        RichLogs(" ...", Color.White, False, False)
                        If daxml.FlashDownload(partlist(i).startlba.Hex(), (New FileInfo(partlist(i).filepath)).Length, partlist(i).partname, partlist(i).filepath, "boot2") Then
                            RichLogs("OK", Color.GreenYellow, True, True)
                        Else
                            RichLogs("Failed", Color.Red, True, True)
                        End If
                    End If
                ElseIf partlist(i).partname = "preloader_backup" AndAlso File.Exists(partlist(i).filepath) Then
                    RichLogs(" Writing ", Color.White, False, False)
                    RichLogs(partlist(i).partname, Color.DeepSkyBlue, True, False)
                    RichLogs(" ...", Color.White, False, False)
                    If write_sprase(partlist(i).startlba.Hex(), (New FileInfo(partlist(i).filepath)).Length, partlist(i).partname, partlist(i).filepath, "boot2") Then
                        RichLogs("OK", Color.GreenYellow, True, True)
                    Else
                        RichLogs("Failed", Color.Red, True, True)
                    End If
                Else
                    RichLogs(" Writing ", Color.White, False, False)
                    RichLogs(partlist(i).partname, Color.DeepSkyBlue, True, False)
                    RichLogs(" ...", Color.White, False, False)



                    If write_sprase(partlist(i).startlba.Hex(), partlist(i).lateslba.Hex(), partlist(i).partname, partlist(i).filepath, parttype) Then
                        RichLogs("OK", Color.GreenYellow, True, True)
                    Else
                        RichLogs("Failed", Color.Red, True, True)
                    End If
                End If
            Next i
            Return True
        End Function
        Private Function FlashUpgradeMode(ByVal partlist As List(Of partitionaddr), Optional ByVal parttype As String = "user") As Boolean
            partbacup.bacups = New List(Of partbacup)()
            RichLogs($"Rebuilding partition table... ", Color.White)
            If partentries.Item1 IsNot Nothing Then
                For Each partname In New List(Of String) From {"pgpt", "sgpt"}
                    Dim xm = deteckpartition(partname)
                    Dim value = xm.Item1
                    Dim partition = xm.Item2
                    Dim sector = xm.Item3
                    Dim sectors = xm.Item4
                    If value Then
                        Dim data = daxml.read_by_name(sector * daconfig.pagesize, sectors * daconfig.pagesize, partition)
                        If data IsNot Nothing Then
                            partbacup.bacups.Add(New partbacup(partition, sector * daconfig.pagesize, sectors * daconfig.pagesize, data))
                        End If
                    End If
                Next partname
            End If
            If partbacup.bacups.Count = 2 Then
                RichLogs("OK", Color.GreenYellow, True, True)
            Else
                RichLogs("Failed", Color.Red, True, True)
            End If
            RichLogs($"Pre-Formatting the partitions... ", Color.White)
            For Each part In mtkx.listmtk
                If part.operation_type = "INVISIBLE" AndAlso part.Partition_name <> "pgpt" AndAlso part.Partition_name <> "sgpt" AndAlso part.Partition_name <> "nvcfg" AndAlso part.Partition_name <> "nvdata" AndAlso part.Partition_name <> "protect1" AndAlso part.Partition_name <> "protect2" AndAlso part.Partition_name <> "nvram" Then
                    Dim xm = deteckpartition(part.Partition_name)
                    Dim value = xm.Item1
                    Dim partition = xm.Item2
                    Dim sector = xm.Item3
                    Dim sectors = xm.Item4
                    If value Then
                        Console.WriteLine($"FormaFlash -> {partition} {part.Partition_name}   0x{&H0:X6}{sector * daconfig.pagesize:X}  0x{&H0:X10}{sectors * daconfig.pagesize:X}")
                        format_only(sector * daconfig.pagesize, sectors * daconfig.pagesize, parttype)
                    End If
                End If
            Next part
            RichLogs("OK", Color.GreenYellow, True, True)
            Return FlashDownloadMode(partlist, parttype)
        End Function
        Public Function FlashUpgrade(ByVal partitions As List(Of partitionaddr)) As Boolean
            Return daxml.FlashUpgrade(partitions, mediaset.Scatterxml)
        End Function
        Private Function FormatFlashModexml(ByVal partitions As List(Of partitionaddr), Optional ByVal parttype As String = "user") As Boolean
            Return daxml.FlashformatAll(partitions, mediaset.Scatterxml)
        End Function
        Public Function eraseflash(ByVal partlist As List(Of String), Optional ByVal reboot As Boolean = True, Optional ByVal parttype As String = "user") As Boolean
            RichLogs("Performating the partition...", Color.White)
            Dim pos = 0
            For i As Integer = 0 To partlist.Count - 1
                Dim xm = deteckpartition(partlist(i))
                Dim value = xm.Item1
                Dim partition = xm.Item2
                Dim sector = xm.Item3
                Dim sectors = xm.Item4
                If value Then
                    If format_only(sector * daconfig.pagesize, sectors * daconfig.pagesize, parttype) Then
                        pos += 1
                    End If
                End If
            Next i
            RichLogs("OK", Color.GreenYellow, True, True)
            If reboot Then
                Return rebootNormal()
            End If
            Return reboot
        End Function
        Public Function writeFlashmode(ByVal partlist As List(Of partitionaddr), ByVal reboot As Boolean, Optional ByVal mode As DlmMode = DlmMode.DownloadOnly) As Boolean
            If DirectCast(config.chipconfig.damode, Integer) = DAmodes.XML Then
                If mode = DlmMode.DownloadOnly Then
                    If Not FlashDownloadMode(partlist) Then
                        Return False
                    End If
                ElseIf mode = DlmMode.DownloadUpgrade Then
                    If Not FlashUpgradeMode(partlist) Then
                        Return False
                    End If
                ElseIf mode = DlmMode.DownloadFormat Then
                    If Not FormatFlashModexml(partlist) Then
                        Return False
                    End If
                End If
            ElseIf DirectCast(config.chipconfig.damode, Integer) = DAmodes.XFLASH Then
                If mode = DlmMode.DownloadOnly Then
                    If Not FlashDownload(partlist) Then
                        Return False
                    End If
                ElseIf mode = DlmMode.DownloadUpgrade Then
                    If Not FlashUpgradev5(partlist) Then
                        Return False
                    End If
                ElseIf mode = DlmMode.DownloadFormat Then
                    If Not FlashFormatDownload(partlist) Then
                        Return False
                    End If
                End If
            ElseIf DirectCast(config.chipconfig.damode, Integer) = DAmodes.LEGACY Then
                If mode = DlmMode.DownloadOnly Then
                    If Not FlashDownload(partlist) Then
                        Return False
                    End If
                ElseIf mode = DlmMode.DownloadUpgrade Then
                    If Not FlashUpgradev5(partlist) Then
                        Return False
                    End If
                ElseIf mode = DlmMode.DownloadFormat Then
                    If Not FlashFormatDownload(partlist) Then
                        Return False
                    End If
                End If
            End If
            Return rebootNormal(reboot)
        End Function
        Public Function Writeisselect(ByVal partlist As List(Of partitionaddr), Optional ByVal parttype As String = "user") As Boolean
            Dim preloader_backup As Boolean = False
            For i As Integer = 0 To partlist.Count - 1
                If partlist(i).partname = "preloader_backup" Then
                    preloader_backup = True
                    Exit For
                End If
            Next i
            For i As Integer = 0 To partlist.Count - 1
                If partlist(i).partname = "preloader" AndAlso File.Exists(partlist(i).filepath) Then
                    Dim pldata = File.ReadAllBytes(partlist(i).filepath)
                    RichLogs(" Writing ", Color.White, False, False)
                    RichLogs(partlist(i).partname, Color.DeepSkyBlue, True, False)
                    RichLogs(" ...", Color.White, False, False)
                    If write_sprase(partlist(i).startlba.Hex(), pldata.Length, partlist(i).partname, pldata, "boot1") Then
                        RichLogs("OK", Color.GreenYellow, True, True)
                    Else
                        RichLogs("Failed", Color.Red, True, True)
                    End If
                    If Not preloader_backup Then
                        RichLogs(" Writing ", Color.White, False, False)
                        RichLogs(partlist(i).partname & "_backup", Color.DeepSkyBlue, True, False)
                        RichLogs(" ...", Color.White, False, False)
                        If write_sprase(partlist(i).startlba.Hex(), pldata.Length, $"{partlist(i).partname}_backup", pldata, "boot2") Then
                            RichLogs("OK", Color.GreenYellow, True, True)
                        Else
                            RichLogs("Failed", Color.Red, True, True)
                        End If
                    End If
                ElseIf partlist(i).partname = "preloader_backup" AndAlso File.Exists(partlist(i).filepath) Then
                    Dim pldata = File.ReadAllBytes(partlist(i).filepath)
                    RichLogs(" Writing ", Color.White, False, False)
                    RichLogs(partlist(i).partname, Color.DeepSkyBlue, True, False)
                    RichLogs(" ...", Color.White, False, False)
                    If write_sprase(partlist(i).startlba.Hex(), pldata.Length, partlist(i).partname, pldata, "boot2") Then
                        RichLogs("OK", Color.GreenYellow, True, True)
                    Else
                        RichLogs("Failed", Color.Red, True, True)
                    End If
                Else
                    RichLogs(" Writing ", Color.White, False, False)
                    RichLogs(partlist(i).partname, Color.DeepSkyBlue, True, False)
                    RichLogs(" ...", Color.White, False, False)
                    If write_sprase(partlist(i).startlba.Hex(), partlist(i).lateslba.Hex(), partlist(i).partname, partlist(i).filepath, parttype) Then
                        RichLogs("OK", Color.GreenYellow, True, True)
                    Else
                        RichLogs("Failed", Color.Red, True, True)
                    End If
                End If
            Next i
            Return True
        End Function
        Public Function FlashDownload(ByVal partlist As List(Of partitionaddr), Optional ByVal parttype As String = "user") As Boolean
            Dim bacup As Boolean = False
            For i As Integer = 0 To partlist.Count - 1
                If partlist(i).partname = "preloader_backup" Then
                    bacup = True
                    Exit For
                End If
            Next i
            For i As Integer = 0 To partlist.Count - 1
                If partlist(i).partname = "preloader" AndAlso File.Exists(partlist(i).filepath) Then
                    If User_List.Patch <> "auth-v1" Then
                        Dim pldata = File.ReadAllBytes(partlist(i).filepath)
                        RichLogs(" Writing ", Color.White, False, False)
                        RichLogs(partlist(i).partname, Color.DeepSkyBlue, True, False)
                        RichLogs(" ...", Color.White, False, False)
                        If write_sprase(partlist(i).startlba.Hex(), pldata.Length, partlist(i).partname, pldata, "boot1") Then
                            RichLogs("OK", Color.GreenYellow, True, True)
                        Else
                            RichLogs("Failed", Color.Red, True, True)
                        End If
                        If Not bacup Then 'not bacc
                            RichLogs(" Writing ", Color.White, False, False)
                            RichLogs(partlist(i).partname & "_backup", Color.DeepSkyBlue, True, False)
                            RichLogs(" ...", Color.White, False, False)
                            If write_sprase(partlist(i).startlba.Hex(), pldata.Length, $"{partlist(i).partname}_backup", pldata, "boot2") Then
                                RichLogs("OK", Color.GreenYellow, True, True)
                            Else
                                RichLogs("Failed", Color.Red, True, True)
                            End If
                        End If
                    End If
                ElseIf partlist(i).partname = "preloader_backup" AndAlso File.Exists(partlist(i).filepath) Then
                    If User_List.Patch <> "auth-v1" Then
                        Dim pldata = File.ReadAllBytes(partlist(i).filepath)
                        RichLogs(" Writing ", Color.White, False, False)
                        RichLogs(partlist(i).partname & "_backup", Color.DeepSkyBlue, True, False)
                        RichLogs(" ...", Color.White, False, False)
                        If write_sprase(partlist(i).startlba.Hex(), pldata.Length, partlist(i).partname, pldata, "boot2") Then
                            RichLogs("OK", Color.GreenYellow, True, True)
                        Else
                            RichLogs("Failed", Color.Red, True, True)
                        End If
                    End If
                Else
                    RichLogs(" Writing ", Color.White, False, False)
                    RichLogs(partlist(i).partname, Color.DeepSkyBlue, True, False)
                    RichLogs(" ...", Color.White, False, False)
                    If write_sprase(partlist(i).startlba.Hex(), partlist(i).lateslba.Hex(), partlist(i).partname, partlist(i).filepath, parttype) Then
                        RichLogs("OK", Color.GreenYellow, True, True)
                    Else
                        RichLogs("Failed", Color.Red, True, True)
                    End If
                End If
            Next i
            If User_List.Patch = "auth-v1" Then
                For i As Integer = 0 To partlist.Count - 1
                    If partlist(i).partname = "preloader" AndAlso File.Exists(partlist(i).filepath) Then
                        Dim pldata = File.ReadAllBytes(partlist(i).filepath)
                        RichLogs(" Writing ", Color.White, False, False)
                        RichLogs(partlist(i).partname, Color.DeepSkyBlue, True, False)
                        RichLogs(" ...", Color.White, False, False)
                        If write_sprase(partlist(i).startlba.Hex(), pldata.Length, partlist(i).partname, pldata, "boot1") Then
                            RichLogs("OK", Color.GreenYellow, True, True)
                        Else
                            RichLogs("Failed", Color.Red, True, True)
                        End If
                        If Not bacup Then 'not bacc
                            RichLogs(" Writing ", Color.White, False, False)
                            RichLogs(partlist(i).partname & "_backup", Color.DeepSkyBlue, True, False)
                            RichLogs(" ...", Color.White, False, False)
                            If write_sprase(partlist(i).startlba.Hex(), pldata.Length, $"{partlist(i).partname}_backup", pldata, "boot2") Then
                                RichLogs("OK", Color.GreenYellow, True, True)
                            Else
                                RichLogs("Failed", Color.Red, True, True)
                            End If
                        End If
                    ElseIf partlist(i).partname = "preloader_backup" AndAlso File.Exists(partlist(i).filepath) Then
                        Dim pldata = File.ReadAllBytes(partlist(i).filepath)
                        RichLogs(" Writing ", Color.White, False, False)
                        RichLogs(partlist(i).partname, Color.DeepSkyBlue, True, False)
                        RichLogs(" ...", Color.White, False, False)
                        If write_sprase(partlist(i).startlba.Hex(), pldata.Length, partlist(i).partname, pldata, "boot2") Then
                            RichLogs("OK", Color.GreenYellow, True, True)
                        Else
                            RichLogs("Failed", Color.Red, True, True)
                        End If
                    End If
                Next i
            End If
            Return True
        End Function
        Public Function FlashFormatDownload(ByVal partlist As List(Of partitionaddr), Optional ByVal parttype As String = "user") As Boolean
            Dim bacup As Boolean = False
            For i As Integer = 0 To partlist.Count - 1
                If partlist(i).partname = "preloader_backup" Then
                    bacup = True
                    Exit For
                End If
            Next i
            For i As Integer = 0 To partlist.Count - 1
                If partlist(i).partname = "preloader" AndAlso File.Exists(partlist(i).filepath) Then
                    If User_List.Patch <> "auth-v1" Then
                        Dim pldata = File.ReadAllBytes(partlist(i).filepath)
                        RichLogs(" Writing ", Color.White, False, False)
                        RichLogs(partlist(i).partname, Color.DeepSkyBlue, True, False)
                        RichLogs(" ...", Color.White, False, False)
                        If write_sprase(partlist(i).startlba.Hex(), pldata.Length, partlist(i).partname, pldata, "boot1") Then
                            RichLogs("OK", Color.GreenYellow, True, True)
                        Else
                            RichLogs("Failed", Color.Red, True, True)
                        End If
                        If Not bacup Then 'not bacc
                            RichLogs(" Writing ", Color.White, False, False)
                            RichLogs(partlist(i).partname & "_backup", Color.DeepSkyBlue, True, False)
                            RichLogs(" ...", Color.White, False, False)
                            If write_sprase(partlist(i).startlba.Hex(), pldata.Length, $"{partlist(i).partname}_backup", pldata, "boot2") Then
                                RichLogs("OK", Color.GreenYellow, True, True)
                            Else
                                RichLogs("Failed", Color.Red, True, True)
                            End If
                        End If
                    End If
                ElseIf partlist(i).partname = "preloader_backup" AndAlso File.Exists(partlist(i).filepath) Then
                    If User_List.Patch <> "auth-v1" Then
                        Dim pldata = File.ReadAllBytes(partlist(i).filepath)
                        RichLogs(" Writing ", Color.White, False, False)
                        RichLogs(partlist(i).partname & "_backup", Color.DeepSkyBlue, True, False)
                        RichLogs(" ...", Color.White, False, False)
                        If write_sprase(partlist(i).startlba.Hex(), pldata.Length, partlist(i).partname, pldata, "boot2") Then
                            RichLogs("OK", Color.GreenYellow, True, True)
                        Else
                            RichLogs("Failed", Color.Red, True, True)
                        End If
                    End If
                Else
                    RichLogs(" Writing ", Color.White, False, False)
                    RichLogs(partlist(i).partname, Color.DeepSkyBlue, True, False)
                    RichLogs(" ...", Color.White, False, False)
                    If write_sprase(partlist(i).startlba.Hex(), partlist(i).lateslba.Hex(), partlist(i).partname, partlist(i).filepath, parttype) Then
                        RichLogs("OK", Color.GreenYellow, True, True)
                    Else
                        RichLogs("Failed", Color.Red, True, True)
                    End If
                End If
            Next i
            If User_List.Patch = "auth-v1" Then
                For i As Integer = 0 To partlist.Count - 1
                    If partlist(i).partname = "preloader" AndAlso File.Exists(partlist(i).filepath) Then
                        Dim pldata = File.ReadAllBytes(partlist(i).filepath)
                        RichLogs(" Writing ", Color.White, False, False)
                        RichLogs(partlist(i).partname, Color.DeepSkyBlue, True, False)
                        RichLogs(" ...", Color.White, False, False)
                        If write_sprase(partlist(i).startlba.Hex(), pldata.Length, partlist(i).partname, pldata, "boot1") Then
                            RichLogs("OK", Color.GreenYellow, True, True)
                        Else
                            RichLogs("Failed", Color.Red, True, True)
                        End If
                        If Not bacup Then 'not bacc
                            RichLogs(" Writing ", Color.White, False, False)
                            RichLogs(partlist(i).partname & "_backup", Color.DeepSkyBlue, True, False)
                            RichLogs(" ...", Color.White, False, False)
                            If write_sprase(partlist(i).startlba.Hex(), pldata.Length, $"{partlist(i).partname}_backup", pldata, "boot2") Then
                                RichLogs("OK", Color.GreenYellow, True, True)
                            Else
                                RichLogs("Failed", Color.Red, True, True)
                            End If
                        End If
                    ElseIf partlist(i).partname = "preloader_backup" AndAlso File.Exists(partlist(i).filepath) Then
                        Dim pldata = File.ReadAllBytes(partlist(i).filepath)
                        RichLogs(" Writing ", Color.White, False, False)
                        RichLogs(partlist(i).partname, Color.DeepSkyBlue, True, False)
                        RichLogs(" ...", Color.White, False, False)
                        If write_sprase(partlist(i).startlba.Hex(), pldata.Length, partlist(i).partname, pldata, "boot2") Then
                            RichLogs("OK", Color.GreenYellow, True, True)
                        Else
                            RichLogs("Failed", Color.Red, True, True)
                        End If
                    End If
                Next i
            End If
            Return True
        End Function
        Private Function FlashUpgradev5(ByVal partlist As List(Of partitionaddr), Optional ByVal parttype As String = "user") As Boolean
            Dim preloader_backup As Boolean = False
            eraseflash(New List(Of String)() From {"lk", "lk_a", "efuse", "sec1", "seccfg", "boot_para"}, False)
            For i As Integer = 0 To partlist.Count - 1
                If partlist(i).partname = "preloader_backup" Then
                    preloader_backup = True
                    Exit For
                End If
            Next i
            For i As Integer = 0 To partlist.Count - 1
                If partlist(i).partname = "preloader" AndAlso File.Exists(partlist(i).filepath) Then
                    If User_List.Patch <> "auth-v1" Then
                        Dim pldata = File.ReadAllBytes(partlist(i).filepath)
                        RichLogs(" Writing ", Color.White, False, False)
                        RichLogs(partlist(i).partname, Color.DeepSkyBlue, True, False)
                        RichLogs(" ...", Color.White, False, False)
                        If write_sprase(partlist(i).startlba.Hex(), pldata.Length, partlist(i).partname, pldata, "boot1") Then
                            RichLogs("OK", Color.GreenYellow, True, True)
                        Else
                            RichLogs("Failed", Color.Red, True, True)
                        End If
                        If Not preloader_backup Then 'not bacc
                            RichLogs(" Writing ", Color.White, False, False)
                            RichLogs(partlist(i).partname & "_backup", Color.DeepSkyBlue, True, False)
                            RichLogs(" ...", Color.White, False, False)
                            If write_sprase(partlist(i).startlba.Hex(), pldata.Length, $"{partlist(i).partname}_backup", pldata, "boot2") Then
                                RichLogs("OK", Color.GreenYellow, True, True)
                            Else
                                RichLogs("Failed", Color.Red, True, True)
                            End If
                        End If
                    End If
                ElseIf partlist(i).partname = "preloader_backup" AndAlso File.Exists(partlist(i).filepath) Then
                    If User_List.Patch <> "auth-v1" Then
                        Dim pldata = File.ReadAllBytes(partlist(i).filepath)
                        RichLogs(" Writing ", Color.White, False, False)
                        RichLogs(partlist(i).partname & "_backup", Color.DeepSkyBlue, True, False)
                        RichLogs(" ...", Color.White, False, False)
                        If write_sprase(partlist(i).startlba.Hex(), pldata.Length, partlist(i).partname, pldata, "boot2") Then
                            RichLogs("OK", Color.GreenYellow, True, True)
                        Else
                            RichLogs("Failed", Color.Red, True, True)
                        End If
                    End If
                Else
                    RichLogs(" Writing ", Color.White, False, False)
                    RichLogs(partlist(i).partname, Color.DeepSkyBlue, True, False)
                    RichLogs(" ...", Color.White, False, False)
                    If write_sprase(partlist(i).startlba.Hex(), partlist(i).lateslba.Hex(), partlist(i).partname, partlist(i).filepath, parttype) Then
                        RichLogs("OK", Color.GreenYellow, True, True)
                    Else
                        RichLogs("Failed", Color.Red, True, True)
                    End If
                End If
            Next i
            If User_List.Patch = "auth-v1" Then
                For i As Integer = 0 To partlist.Count - 1
                    If partlist(i).partname = "preloader" AndAlso File.Exists(partlist(i).filepath) Then
                        Dim pldata = File.ReadAllBytes(partlist(i).filepath)
                        RichLogs(" Writing ", Color.White, False, False)
                        RichLogs(partlist(i).partname, Color.DeepSkyBlue, True, False)
                        RichLogs(" ...", Color.White, False, False)
                        If write_sprase(partlist(i).startlba.Hex(), pldata.Length, "preloader", partlist(i).filepath, "boot1") Then
                            RichLogs("OK", Color.GreenYellow, True, True)
                        Else
                            RichLogs("Failed", Color.Red, True, True)
                        End If
                        If Not preloader_backup Then
                            RichLogs(" Writing ", Color.White, False, False)
                            RichLogs(partlist(i).partname & "_backup", Color.DeepSkyBlue, True, False)
                            RichLogs(" ...", Color.White, False, False)
                            If write_sprase(partlist(i).startlba.Hex(), pldata.Length, "preloader_bacup", partlist(i).filepath, "boot2") Then
                                RichLogs("OK", Color.GreenYellow, True, True)
                            Else
                                RichLogs("Failed", Color.Red, True, True)
                            End If
                        End If
                    ElseIf partlist(i).partname = "preloader_backup" AndAlso File.Exists(partlist(i).filepath) Then
                        Dim pldata = File.ReadAllBytes(partlist(i).filepath)
                        RichLogs(" Writing ", Color.White, False, False)
                        RichLogs(partlist(i).partname, Color.DeepSkyBlue, True, False)
                        RichLogs(" ...", Color.White, False, False)
                        If write_sprase(partlist(i).startlba.Hex(), pldata.Length, partlist(i).partname, pldata, "boot2") Then
                            RichLogs("OK", Color.GreenYellow, True, True)
                        Else
                            RichLogs("Failed", Color.Red, True, True)
                        End If
                    End If
                Next i
            End If
            Return True
        End Function
    End Class
End Namespace
