Imports System.IO
Imports System.Text
Imports System.Text.RegularExpressions
Imports System.Threading
Imports AH_Tools.AH_Tools.Mediatek.library
Imports AH_Tools.AH_Tools.usb
Imports AH_Tools.ColokToolUI
Namespace AH_Tools.Mediatek.Meta
    Public Class META_CLI
        Public StorageType As String = "emmc"
        Public SectorSize As Integer = 512
        Public Function WriteMeta(input As Byte()) As (ACK As Boolean, Data As Byte())
            Dim i = 0
            While i <> 5
                winUsb.writeqc(input)
                Dim buff As Byte() = winUsb.readqc()
                Console.WriteLine("Read : " & BytesToHexString(buff))
                If buff.Length > 0 Then
                    Return (True, buff)
                End If
                i += 1
            End While
            Return (False, Nothing)
        End Function
        Public Function Set_Meta(port As String, bypass As Boolean) As Boolean
            RichLogs("Handshaking Device...", Color.White)
            If usbstate.isport = usb.port.mediatekmetaready Then
                Return True
            End If
            If Not winUsb.IsOpen(port) Then
                RichLogs("Failed", Color.Red, True, True)
                RichLogs("Failed to connect Port:" & port, Color.Red, True, True)
                winUsb.IsClose()
                Return False
            End If
            If usbstate.isport = usb.port.preloader Then
                winUsb.writeqc(Encoding.ASCII.GetBytes("METAMETA"))
                Dim status As String = Encoding.UTF8.GetString(winUsb.readqc())
                Console.WriteLine("status 1 : " & status)
                If status.Contains("READY") Then
                    status = Encoding.UTF8.GetString(winUsb.readqc())
                    Console.WriteLine("status 2 : " & status)
                End If
                Console.WriteLine("status 3 : " & status)
                If status.Contains("METASLA") Then
                    winUsb.writeqc(Encoding.ASCII.GetBytes("SLASTART."))
                    Dim resp = winUsb.readqc()
                    status = Encoding.UTF8.GetString(resp)
                    Console.WriteLine("status 4 : " & status)
                    Dim secret As Byte() = {}
                    If status.Contains("RANDOM") Then
                        Dim vendor As String = ""
                        If status.Contains("EXT") Then
                            vendor = "tecno"
                        Else
                            vendor = "infinix"
                        End If
                        If status.Contains("SHA") Then
                            Dim timeval = resp.Skip(6).Take(4).ToArray()
                            Dim keyid As Integer = BitConverter.ToInt32(resp, &HD)
                            If vendor = "infinix" Then
                                secret = New Byte() {
                                    &H7C, &H34, &HE1, &H89, &H12, &HE1, &HCD, &H3D,
                                    &H56, &H31, &HAD, &HB2, &H24, &H76, &HD3, &H12,
                                    &H34, &HE2, &HCA, &HFD, &H13, &H12, &H3D, &H2B,
                                    &H3B, &H13, &HE1, &H57, &H22, &HAD, &HC1, &H1D,
                                    &H3D, &H34, &HFD, &H3D, &H1A, &H57, &H46, &H1A,
                                    &H35, &H13, &HC4, &HAF, &H5A, &H86, &H22, &H45,
                                    &H9D, &H3D, &HD1, &H46, &H72, &H41, &H4F, &HAD,
                                    &H46, &HAD, &H53, &H11, &HC2, &H3B, &H3D, &H2D,
                                    &H1A, &H2F, &H3D, &HFA, &HDF, &H35, &H57, &H24,
                                    &HA7, &H4D, &H5E, &H4F, &H34, &HD3, &H4F, &H2D,
                                    &HDF, &H1F, &H13, &HD3, &HB2, &H91, &H41, &H3D,
                                    &H4F, &HD1, &H5D, &H91, &HFD, &H2E, &H4D, &H6F,
                                    &H3D, &H41, &H34, &H7F, &H45, &HF3, &H8A, &H26,
                                    &H1A, &H33, &H4F, &H3E, &H5E, &H64, &H36, &H8A,
                                    &HD1, &HF6, &H9F, &H35, &H6A, &H96, &H2A, &H5D
                                }
                            End If
                            Dim key = secret.Skip(&HC * keyid).Take(&HC).ToArray()
                            Dim sha = System.Security.Cryptography.SHA256.Create().ComputeHash(timeval.Concat(key).ToArray())
                            winUsb.writeqc(sha)
                        Else
                            Dim timeval = resp.Skip(6).Take(4).ToArray()
                            If vendor = "infinix" Then
                                secret = {&HC4, &H92, &HAD, &H3A, &H61, &HF9, &HCE, &HC3, &H13, &H7F, &HA9, &HCB}
                            ElseIf vendor = "tecno" OrElse vendor = "itel" Then
                                secret = {&H4C, &HEE, &HCB, &H1C, &HB4, &HB1, &H1D, &H2B, &H43, &H18, &H84, &H3F}
                            End If
                            Dim md5 = System.Security.Cryptography.MD5.Create().ComputeHash(timeval.Concat(secret).ToArray())
                            winUsb.writeqc(md5)
                        End If
                        resp = winUsb.readqc()
                        Console.WriteLine("status 5 : " & status)
                        If resp.SequenceEqual(System.Text.Encoding.ASCII.GetBytes("ATEM0001")) Then
                            winUsb.writeqc(HexToBytes("040000000100000003000000"))
                            resp = winUsb.readqc()
                            Console.WriteLine("status 6 : " & status)
                            If resp.SequenceEqual(System.Text.Encoding.ASCII.GetBytes("ATEM0002")) Then
                                winUsb.writeqc(HexToBytes("06000000010000000300000001000000"))
                                resp = winUsb.readqc()
                                Console.WriteLine("status 7 : " & status)
                                If resp.SequenceEqual(System.Text.Encoding.ASCII.GetBytes("ATEMATEX")) Then
                                    winUsb.writeqc(System.Text.Encoding.ASCII.GetBytes("DISCONNECT"))
                                    winUsb.IsClose()
                                    Return True
                                End If
                            End If
                        End If
                        winUsb.IsClose()
                    End If
                End If
                If status = "ATEMEVDX" OrElse status = "TOOBTSAF" OrElse status = "ATEMATEM" OrElse status = "TCAFTCAF" OrElse status = "MYROTCAF" OrElse status = "ATEMATEM" Then
                    winUsb.writeqc(HexToBytes("0400000001000000010000C0"))
                    winUsb.writeqc(HexToBytes("0400000001000000010000C0"))
                    winUsb.writeqc(HexToBytes("0600000001000000010000C000800000"))
                    Dim resp = winUsb.readqc(13)
                    Console.WriteLine("status univ : " & Encoding.UTF8.GetString(resp))
                    winUsb.writemtk(Encoding.ASCII.GetBytes("DISCONNECT"))
                    winUsb.IsClose()
                    Return True
                End If
            ElseIf usbstate.isport = usb.port.ets Then
                Return Main.Menu_Mtk.handlemtk.meta_ets(port, bypass)
            Else
                Return Main.Menu_Mtk.handlemtk.meta_brom(port, bypass)
            End If
            winUsb.IsClose()
            Return False
        End Function
        Public Function deteckpart(ByVal filename As String) As (value As Boolean, sector As Long, sectors As Long)
            If Main.Menu_Mtk.handlemtk.partentries.Item1 Is Nothing Then
                Return (False, -1, -1)
            End If
            For Each part In Main.Menu_Mtk.handlemtk.partentries.Item2.partentries
                If part.name = filename Then
                    Return (True, CLng(Math.Truncate(part.sector)), CLng(Math.Truncate(part.sectors)))
                End If
            Next part
            Return (False, -1, -1)
        End Function
        Public Function DisablePayjoy() As Boolean
            Dim promp = New String(17) {
                "settings put global setup_wizard_has_run 1",
                "nsettings put secure setup_wizard_has_run 1",
                "settings put global user_setup_complete 1",
                "settings put secure user_setup_complete 1",
                "settings put global device_provisioned 1",
                "settings put secure device_provisioned 1",
                "content insert --uri content://settings/secure --bind name:s:DEVICE_PROVISIONED --bind value:i:1",
                "content insert --uri content://settings/secure --bind name:s:user_setup_complete --bind value:i:1",
                "content insert --uri content://settings/secure --bind name:s:INSTALL_NON_MARKET_APPS --bind value:i:1",
                "dd if=/dev/zero of=/dev/block/by-name/proinfo bs=1 count=72 seek=2752512 conv=notrunc && printf ':' | dd of=/dev/block/by-name/proinfo bs=1 seek=2754550 conv=notrunc",
                "pm disable-user --user 0 com.payjoy.access",
                "pm uninstall com.payjoy.access",
                "pm uninstall --user 0 com.com.payjoy.access",
                "cmd package uninstall --user 0 com.payjoy.access",
                "pm disable-user --user 0 com.com.payjoy.permission",
                "pm uninstall com.payjoy.permission",
                "pm uninstall --user 0 com.payjoy.permission",
                "cmd package uninstall --user 0 com.payjoy.permission"
            }
            For Each txt In promp
                Dim cmd = "550418660C0008041500790000000000030000000004010000000100"
                cmd += StringToHex(txt)
                cmd = PadHexString(cmd, 1052) + CalcChecksumXOR(HexToBytes(cmd))
                Dim resp = ReadData(HexToBytes(cmd), needack:=False)
                If Not resp.ACK Then
                    Return False
                End If
            Next
            Return True
        End Function
        Public Function DisableSecurityPlugin() As Boolean
            Dim promp = New String(17) {
                "settings put global setup_wizard_has_run 1",
                "nsettings put secure setup_wizard_has_run 1",
                "settings put global user_setup_complete 1",
                "settings put secure user_setup_complete 1",
                "settings put global device_provisioned 1",
                "settings put secure device_provisioned 1",
                "content insert --uri content://settings/secure --bind name:s:DEVICE_PROVISIONED --bind value:i:1",
                "content insert --uri content://settings/secure --bind name:s:user_setup_complete --bind value:i:1",
                "content insert --uri content://settings/secure --bind name:s:INSTALL_NON_MARKET_APPS --bind value:i:1",
                "dd if=/dev/zero of=/dev/block/by-name/proinfo bs=1 count=72 seek=2752512 conv=notrunc && printf ':' | dd of=/dev/block/by-name/proinfo bs=1 seek=2754550 conv=notrunc",
                "pm disable-user --user 0 com.scorpio.securitycom",
                "pm uninstall com.scorpio.securitycom",
                "pm uninstall --user 0 com.scorpio.securitycom",
                "cmd package uninstall --user 0 com.scorpio.securitycom",
                "pm disable-user --user 0 com.scorpio.securitycom",
                "pm uninstall com.scorpio.securitycom",
                "pm uninstall --user 0 com.scorpio.securitycom",
                "cmd package uninstall --user 0 com.scorpio.securitycom"
            }
            For Each txt In promp
                Dim cmd = "550418660C0008041500790000000000030000000004010000000100"
                cmd += StringToHex(txt)
                cmd = PadHexString(cmd, 1052) + CalcChecksumXOR(HexToBytes(cmd))
                Dim resp = ReadData(HexToBytes(cmd), needack:=False)
                If Not resp.ACK Then
                    Return False
                End If
            Next
            Return True
        End Function
        Public Function TranssionFrp(Optional safeMethod As Boolean = False) As Boolean
            Dim frp = deteckpart("frp")
            If frp.value = False Then
                Return False
            End If
            Dim cmd = "550418660C0008041500790000000000030000000004010000000100"
            If Equals(StorageType, "emmc") Then
                cmd += StringToHex($"dd if=/dev/zero of=/dev/block/mmcblk0 bs=512 seek={frp.sector} count={If(safeMethod, 8, frp.sectors)} conv=fsync,notrunc 2>&1; echo EXIT:$?")
            Else
                cmd += StringToHex($"dd if=/dev/zero of=/dev/block/sdc bs=4096 seek={frp.sector} count={If(safeMethod, 1, frp.sectors)} conv=fsync,notrunc 2>&1; echo EXIT:$?")
            End If
            cmd = PadHexString(cmd, 1052) + CalcChecksumXOR(HexToBytes(cmd))
            Dim resp = ReadData(HexToBytes(cmd))
            If resp.ACK AndAlso resp.Data.Length > 21 Then
                Dim text = ExtractStrings(resp.Data, 11, 1)
                If text.Contains("EXIT:0") Then
                    Return True
                End If
            End If
            Return False
        End Function
        Public Function ReadGPT() As Boolean
            RichLogs("Device partition information...", Color.White, True)
            Main.Menu_Mtk.handlemtk.partentries = meta_partition(New GptSettings())
            If Main.Menu_Mtk.handlemtk.partentries.Item1 Is Nothing Then
                Return False
            End If
            Return True
        End Function
        Public Function Init_Meta(port As String, operation As String) As Boolean
            ProcessLog("Connect to SP_META mode...")
            RichLogs("Connect to SP_META mode...", Color.White)
            If Not MetaHandshake(port) Then
                winUsb.IsClose()
                Return False
            End If
            RichLogs("OK", Color.GreenYellow, True, True)
            PrintBuildinfo()
            Return True
        End Function
        Public Function meta_partition(ByVal settings As GptSettings) As (Byte(), gpt)
            Try
                Dim xx = getgpt_data(settings)
                Main.Menu_Mtk.handlemtk.partentries.Item1 = xx.Item1
                Main.Menu_Mtk.handlemtk.partentries.Item2 = xx.Item2
                If Main.Menu_Mtk.handlemtk.partentries.Item1 Is Nothing Then
                    RichLogs($"Failed", Color.Red, True, True)
                    RichLogs($"Info : Partition Not Found", Color.Red, True, True)
                    Return (Nothing, Nothing)
                End If
                For Each part In Main.Menu_Mtk.handlemtk.partentries.Item2.partentries
                    If part.name = "pgpt" Or part.name = "sgpt" Then
                    Else
                        Main.Menu_Mtk.handlemtk.newgpt.listguid.Add(New gprparse.guid(part.name, $"{part.unique.ToString().Replace("-", "")}"))
                    End If
                Next part
                RichLogs("[", Color.White, True)
                RichLogs(Main.Menu_Mtk.handlemtk.partentries.Item2.partentries.Count.ToString(), Color.GreenYellow, True)
                RichLogs("] ", Color.White, True)
                RichLogs("OK", Color.GreenYellow, True, True)
                Return Main.Menu_Mtk.handlemtk.partentries
            Catch ex As Exception
                RichLogs($"Failed", Color.Red, True, True)
                RichLogs($"Info : {ex.Message}", Color.Red, True, True)
                Return (Nothing, Nothing)
            End Try
        End Function
        Public Function SaveFormat(menthod As Integer) As Boolean
            Try
                ProcessLog("Formating DATA...")
                RichLogs("Formating ", Color.White, False, False)
                RichLogs("DATA", Color.DeepSkyBlue, True, False)
                Dim file = CurDir() & "\data\misc\emmc_para_1"
                If menthod = 1 Then
                    file = CurDir() & "\data\misc\emmc_para_1"
                    RichLogs("[wipe_data_only]", Color.DeepSkyBlue, True, False)
                Else
                    file = CurDir() & "\data\misc\emmc_para_3"
                    RichLogs("[wipe_data_app_only]", Color.DeepSkyBlue, True, False)
                End If
                RichLogs("...", Color.White, False, False)
                If MetaWriteFile(file, "para") Then
                    RichLogs($"OK", Color.GreenYellow, True, True)
                Else
                    RichLogs($"Failed", Color.Red, True, True)
                End If
                Return False
            Catch ex As Exception
                RichLogs($"Failed", Color.Red, True, True)
                RichLogs($"Info : {ex.Message}", Color.Red, True, True)
                Return False
            End Try
        End Function
        Public Function VivoFormat() As Boolean
            Try
                ProcessLog("Formating USERDATA...")
                RichLogs("Formating ", Color.White, False, False)
                RichLogs("USERDATA", Color.DeepSkyBlue, True, False)
                RichLogs(" ...", Color.White, False, False)
                Dim file = CurDir() & "\data\misc\vivo.bin"
                If MetaWriteFile(file, "para") Then
                    RichLogs($"OK", Color.GreenYellow, True, True)
                Else
                    RichLogs($"Failed", Color.Red, True, True)
                End If
                Return False
            Catch ex As Exception
                RichLogs($"Failed", Color.Red, True, True)
                RichLogs($"Info : {ex.Message}", Color.Red, True, True)
                Return False
            End Try
        End Function
        Public Function RemoveFRP() As Boolean
            Try
                ProcessLog("Formating FRP...")
                RichLogs("Formating ", Color.White, False, False)
                RichLogs("FRP", Color.DeepSkyBlue, True, False)
                RichLogs(" ...", Color.White, False, False)
                Dim file = CurDir() & "\data\misc\frp.bin"
                If MetaWriteFile(file, "frp") Then
                    RichLogs($"OK", Color.GreenYellow, True, True)
                Else
                    RichLogs($"Failed", Color.Red, True, True)
                End If
                Return False
            Catch ex As Exception
                RichLogs($"Failed", Color.Red, True, True)
                RichLogs($"Info : {ex.Message}", Color.Red, True, True)
                Return False
            End Try
        End Function
        Public Function FormatEFS() As Boolean
            Try

                Dim file = CurDir() & "\data\misc\frp.bin"
                ProcessLog("Formating NVDATA...")
                RichLogs("Formating ", Color.White, False, False)
                RichLogs("NVDATA", Color.DeepSkyBlue, True, False)
                RichLogs(" ...", Color.White, False, False)
                If MetaWriteFile(file, "nvdata") Then
                    RichLogs($"OK", Color.GreenYellow, True, True)
                Else
                    RichLogs($"Failed", Color.Red, True, True)
                End If
                ProcessLog("Formating NVRAM...")
                RichLogs("Formating ", Color.White, False, False)
                RichLogs("NVRAM", Color.DeepSkyBlue, True, False)
                RichLogs(" ...", Color.White, False, False)
                If MetaWriteFile(file, "nvram") Then
                    RichLogs($"OK", Color.GreenYellow, True, True)
                Else
                    RichLogs($"Failed", Color.Red, True, True)
                End If
                Return False
            Catch ex As Exception
                RichLogs($"Failed", Color.Red, True, True)
                RichLogs($"Info : {ex.Message}", Color.Red, True, True)
                Return False
            End Try
        End Function
        Public Function ReadEFS() As Boolean
            Try
                ProcessLog("Reading NVDATA...")
                RichLogs("Reading ", Color.White, False, False)
                RichLogs("NVDATA", Color.DeepSkyBlue, True, False)
                RichLogs(" ...", Color.White, False, False)
                If MetaReadFile("dev/block/by-name/nvdata").ACK Then
                    RichLogs($"OK", Color.GreenYellow, True, True)
                Else
                    If MetaReadFile("dev/block/platform/bootdevice/by-name/nvdata").ACK Then
                        RichLogs($"OK", Color.GreenYellow, True, True)
                    Else
                        RichLogs($"Failed", Color.Red, True, True)
                    End If
                End If
                ProcessLog("Reading NVRAM...")
                RichLogs("Reading ", Color.White, False, False)
                RichLogs("NVDATA", Color.DeepSkyBlue, True, False)
                RichLogs(" ...", Color.White, False, False)
                If MetaReadFile("dev/block/by-name/nvram").ACK Then
                    RichLogs($"OK", Color.GreenYellow, True, True)
                Else
                    If MetaReadFile("dev/block/platform/bootdevice/by-name/nvdata").ACK Then
                        RichLogs($"OK", Color.GreenYellow, True, True)
                    Else
                        RichLogs($"Failed", Color.Red, True, True)
                    End If
                End If
                Return False
            Catch ex As Exception
                RichLogs($"Failed", Color.Red, True, True)
                RichLogs($"Info : {ex.Message}", Color.Red, True, True)
                Return False
            End Try
        End Function
        Public Function GenerateWrite(sourcePath As String, filename As String) As Byte()
            Try
                Dim data = File.ReadAllBytes(sourcePath)
                Dim cmd = "55621466080208601200A30002000000"
                cmd += PadHexString(StringToHex($"{filename}"), 256)
                Dim hexsize = GenerateSize3ByteLE(data.Length)
                cmd += PadHexString(hexsize + "0003", 257)
                cmd += "60010000000000"
                cmd = cmd + BytesToHextring(data)
                Dim targetHexLength As Integer = 25112 * 2
                Dim potong As String
                If cmd.Length < targetHexLength Then
                    potong = cmd.PadRight(targetHexLength, "0"c)
                Else
                    potong = cmd.Substring(0, targetHexLength)
                End If
                cmd = potong & CalcChecksumXOR(HexToBytes(potong))
                Return HexToBytes(cmd)
            Catch ex As Exception
                Return Nothing
            End Try
        End Function
        Public Function GenerateSize3ByteLE(sizeBytes As Long) As String
            Dim hex8 As String = sizeBytes.ToString("X8")
            Dim be3 As String = hex8.Substring(2, 6)
            Dim le3 As String = be3.Substring(4, 2) & be3.Substring(2, 2) & be3.Substring(0, 2)
            Return le3
        End Function
        Public Function MetaWriteFile(filepath As String, filename As String) As Boolean
            Try
                Dim data = GenerateWrite(filepath, filename)
                Return WriteData(data)
            Catch ex As Exception
                RichLogs($"Failed", Color.Red, True, True)
                RichLogs($"Info : {ex.Message}", Color.Red, True, True)
                Return False
            End Try
        End Function
        Public Function MetaReadFile(sourcePath As String) As (ACK As Boolean, Data As Byte())
            Try
                Dim cmd = "55020C66080200001200A30003000000"
                cmd += StringToHex($"{sourcePath}")
                cmd = PadHexString(cmd, 1052) + CalcChecksumXOR(HexToBytes(cmd))
                Dim resp = ReadData(HexToBytes(cmd))
                Return resp
            Catch ex As Exception
                RichLogs($"Failed", Color.Red, True, True)
                RichLogs($"Info : {ex.Message}", Color.Red, True, True)
                Return (False, Nothing)
            End Try
        End Function
        Public Sub MetaReadExtCsd()
            RichLogs("Reading emmc info...", Color.White, False, True)
            Dim ret As Integer = 0
            Dim cid As Byte() = MetaReadFile("/proc/bootdevice/cid").Data
            If cid.Length > 0 Then
                RichLogs(" ⦁ CID : ", Color.White, False, False)
                RichLogs(Encoding.ASCII.GetString(cid).Trim(), Color.DeepSkyBlue, True, True)
            End If
            Dim name As Byte() = MetaReadFile("/proc/bootdevice/product_name").Data
            If name.Length > 0 Then
                RichLogs(" ⦁ Product name : ", Color.White, False, False)
                RichLogs(Encoding.ASCII.GetString(name).Trim(), Color.DeepSkyBlue, True, True)
            End If
            Dim size As Byte() = MetaReadFile("/proc/bootdevice/size").Data
            If size.Length > 0 Then
                RichLogs(" ⦁ Size : ", Color.White, False, False)
                RichLogs(GetFileSize(Encoding.ASCII.GetString(size).Trim() * 512UL), Color.DeepSkyBlue, True, True)
            End If
            Dim manfid As Byte() = MetaReadFile("/proc/bootdevice/manfid").Data
            If manfid.Length > 0 Then
                RichLogs(" ⦁ Manufacturer ID : ", Color.White, False, False)
                RichLogs(Encoding.ASCII.GetString(manfid).Trim().Replace("0x0000", "0x") & " (" & StorageID(Encoding.ASCII.GetString(manfid).Trim().Replace("0x0000", "")) & ")", Color.DeepSkyBlue, True, True)
            End If
            Dim fwver As Byte() = MetaReadFile("/proc/bootdevice/fw_version").Data
            If fwver.Length > 0 Then
                RichLogs(" ⦁ FWVer : ", Color.White, False, False)
                RichLogs(Encoding.ASCII.GetString(fwver).Trim(), Color.DeepSkyBlue, True, True)
            End If
            Dim preeol As Byte() = MetaReadFile("/proc/bootdevice/pre_eol_info").Data
            If preeol.Length > 0 Then
                RichLogs(" ⦁ Pre EOL Information : ", Color.White, False, False)
                RichLogs(oldstorage(Encoding.ASCII.GetString(preeol).Trim().Replace("0x", "")), Color.DeepSkyBlue, True, True)
            End If
            Dim ltA As Byte() = MetaReadFile("/proc/bootdevice/life_time_est_typ_a").Data
            If ltA.Length > 0 Then
                RichLogs(" ⦁ Estimation of the device lifetime (SLC) : ", Color.White, False, False)
                RichLogs(storagescl(Encoding.ASCII.GetString(ltA).Trim().Replace("0x", "")), Color.DeepSkyBlue, True, True)
            End If
            Dim ltB As Byte() = MetaReadFile("/proc/bootdevice/life_time_est_typ_b").Data
            If ltB.Length > 0 Then
                RichLogs(" ⦁ Estimation of the device lifetime (MLC) : ", Color.White, False, False)
                RichLogs(storagescl(Encoding.ASCII.GetString(ltB).Trim().Replace("0x", "")), Color.DeepSkyBlue, True, True)
            End If
            RichLogs("Reading ext_csd...", Color.White, False, False)
            Dim extcsd As Byte() = MetaReadFile("/proc/bootdevice/ext_csd").Data
            If extcsd.Length > 0 Then
                RichLogs("OK", Color.GreenYellow, True, True)
                Dim tmp As String = CurDir() & "/data/backup/EXTCSD_BACKUP"
                If Not Directory.Exists(tmp) Then
                    Directory.CreateDirectory(tmp)
                End If
                Dim save_path As String = Path.Combine(tmp, $"{Date.Now.ToString("yyyy_MM_dd_HH_mm_ss")}_EXT_CSD.bin")
                File.WriteAllBytes(save_path, extcsd)
                RichLogs("Backup ext_csd success!", Color.GreenYellow, True, True)
                RichLink("FILE:" & save_path, Color.DeepSkyBlue)
            Else
                RichLogs("failed", Color.Red, True, True)
            End If
        End Sub
        Public Sub MetaReadHealty()
            RichLogs("Reading emmc info...", Color.White, False, True)
            Dim ret As Integer = 0
            Dim cid As Byte() = MetaReadFile("/proc/bootdevice/cid").Data
            If cid.Length > 0 Then
                RichLogs(" ⦁ CID : ", Color.White, False, False)
                RichLogs(Encoding.ASCII.GetString(cid).Trim(), Color.DeepSkyBlue, True, True)
            End If
            Dim name As Byte() = MetaReadFile("/proc/bootdevice/product_name").Data
            If name.Length > 0 Then
                RichLogs(" ⦁ Product name : ", Color.White, False, False)
                RichLogs(Encoding.ASCII.GetString(name).Trim(), Color.DeepSkyBlue, True, True)
            End If
            Dim size As Byte() = MetaReadFile("/proc/bootdevice/size").Data
            If size.Length > 0 Then
                RichLogs(" ⦁ Size : ", Color.White, False, False)
                RichLogs(GetFileSize(Encoding.ASCII.GetString(size).Trim() * 512UL), Color.DeepSkyBlue, True, True)
            End If
            Dim manfid As Byte() = MetaReadFile("/proc/bootdevice/manfid").Data
            If manfid.Length > 0 Then
                RichLogs(" ⦁ Manufacturer ID : ", Color.White, False, False)
                RichLogs(Encoding.ASCII.GetString(manfid).Trim().Replace("0x0000", "0x") & " (" & StorageID(Encoding.ASCII.GetString(manfid).Trim().Replace("0x0000", "")) & ")", Color.DeepSkyBlue, True, True)
            End If
            Dim fwver As Byte() = MetaReadFile("/proc/bootdevice/fw_version").Data
            If fwver.Length > 0 Then
                RichLogs(" ⦁ FWVer : ", Color.White, False, False)
                RichLogs(Encoding.ASCII.GetString(fwver).Trim(), Color.DeepSkyBlue, True, True)
            End If
            Dim preeol As Byte() = MetaReadFile("/proc/bootdevice/pre_eol_info").Data
            If preeol.Length > 0 Then
                RichLogs(" ⦁ Pre EOL Information : ", Color.White, False, False)
                RichLogs(oldstorage(Encoding.ASCII.GetString(preeol).Trim().Replace("0x", "")), Color.DeepSkyBlue, True, True)
            End If
            Dim ltA As Byte() = MetaReadFile("/proc/bootdevice/life_time_est_typ_a").Data
            If ltA.Length > 0 Then
                RichLogs(" ⦁ Estimation of the device lifetime (SLC) : ", Color.White, False, False)
                RichLogs(storagescl(Encoding.ASCII.GetString(ltA).Trim().Replace("0x", "")), Color.DeepSkyBlue, True, True)
            End If
            Dim ltB As Byte() = MetaReadFile("/proc/bootdevice/life_time_est_typ_b").Data
            If ltB.Length > 0 Then
                RichLogs(" ⦁ Estimation of the device lifetime (MLC) : ", Color.White, False, False)
                RichLogs(storagescl(Encoding.ASCII.GetString(ltB).Trim().Replace("0x", "")), Color.DeepSkyBlue, True, True)
            End If

        End Sub
        Public Function StorageID(ByVal id As String) As String
            If id = "02" Then
                Return "SanDisk"
            ElseIf id = "11" Then
                Return "TOSHIBA"
            ElseIf id = "13" Then
                Return "MICRON"
            ElseIf id = "15" Then
                Return "Samsung"
            ElseIf id = "90" Then
                Return "SK Hynix"
            ElseIf id = "9B" Then
                Return "YMTC"
            ElseIf id = "70" Then
                Return "Kingston"
            End If
            Return "Unknown"
        End Function
        Public Shared Function oldstorage(ByVal val As String) As String
            If val = "01" Then
                Return "Normal"
            ElseIf val = "02" Then
                Return "Urgent! Consumed 80% of reversed block please take backup"
            ElseIf val = "03" Then
                Return "Dead! Please replace storage to continue"
            End If
            Return "Unknown"
        End Function
        Public Function storagescl(ByVal val As String) As String
            If val = "00" OrElse val = "01" Then
                Return "0% - 10% device life time used"
            ElseIf val = "02" Then
                Return "10% - 20% device life time used"
            ElseIf val = "03" Then
                Return "20% - 30% device life time used"
            ElseIf val = "04" Then
                Return "30% - 40% device life time used"
            ElseIf val = "05" Then
                Return "40% - 50% device life time used"
            ElseIf val = "06" Then
                Return "50% - 60% device life time used"
            ElseIf val = "07" Then
                Return "60% - 70% device life time used"
            ElseIf val = "08" Then
                Return "70% - 80% device life time used"
            ElseIf val = "09" Then
                Return "80% - 90% device life time used"
            ElseIf val = "0A" Then
                Return "90% - 100% device life time used"
            ElseIf val = "0B" Then
                Return "Exceeded maximum device life time used!"
            End If
            Return "Unknown"
        End Function
        Public Function MetaHandshake(port As String) As Boolean
            Try
                If Not winUsb.IsOpen(port) Then
                    RichLogs("Failed", Color.Red, True, True)
                    RichLogs("Failed to connect Port!" & port, Color.Red, True, True)
                    winUsb.IsClose()
                    Return False
                End If
                Dim cmd = "55000c660800000001000800000000003e" '55 00 0C 66 08 00 00 00 01 00 08 00 00 00 00 00 3E
                Dim resp = ReadData(HexToBytes(cmd))
                Return resp.ACK
            Catch ex As Exception
                RichLogs($"Failed", Color.Red, True, True)
                RichLogs($"Info : {ex.Message}", Color.Red, True, True)
                Return False
            End Try
        End Function
        Public Function SendEnableCmd2() As Boolean
            Try
                Dim cmd2 = "550071660C0061004200790000000000030000005900010000000100"
                cmd2 += StringToHex("echo 'YWRlYjZZmYjFiM2RhNDdmZZDk0YTZZjMzZZjYjdhNjdkNWE=' | base64 -d > /dev/block/by-name/para")
                cmd2 += CalcChecksumXOR(HexToBytes(cmd2))
                Return WriteData(HexToBytes(cmd2))
            Catch ex As Exception
                RichLogs($"Failed", Color.Red, True, True)
                RichLogs($"Info : {ex.Message}", Color.Red, True, True)
                Return False
            End Try
        End Function
        Public Function SendEnableCmd1() As Boolean
            Try
                Dim cmd1 = "550070660C0060004100790000000000030000005800010000000100"
                cmd1 += StringToHex("setprop  persist.sys.usb.config mtp,adb key YWRlYjZZmYjFiM2RhNDdmZZDk0YTZZjMzZZjYjdhNjdkNWE=")
                cmd1 += CalcChecksumXOR(HexToBytes(cmd1))
                Return WriteData(HexToBytes(cmd1))
            Catch ex As Exception
                RichLogs($"Failed", Color.Red, True, True)
                RichLogs($"Info : {ex.Message}", Color.Red, True, True)
                Return False
            End Try
        End Function
        Public Function GetStorageType() As String
            Dim cmd = "550418660C0008041500790000000000030000000004010000000100"
            cmd += StringToHex("cat /sys/block/mmcblk0/queue/physical_block_size")
            cmd = PadHexString(cmd, 1052) + CalcChecksumXOR(HexToBytes(cmd))
            Dim resp = ReadData(HexToBytes(cmd))
            If resp.ACK AndAlso resp.Data.Length > 21 Then
                Dim text = ExtractString(resp.Data, 21, 1)
                If text.Contains("512") Then
                    StorageType = "emmc"
                    Return "EMMC"
                End If
            End If
            Delay(10)
            cmd = "550418660C0008041500790000000000030000000004010000000100"
            cmd += StringToHex("cat /sys/block/sdc/queue/physical_block_size")
            cmd = PadHexString(cmd, 1052) + CalcChecksumXOR(HexToBytes(cmd))
            resp = ReadData(HexToBytes(cmd))
            If resp.ACK AndAlso resp.Data.Length > 21 Then
                Dim text = ExtractString(resp.Data, 21, 1)
                If text.Contains("4096") Then
                    StorageType = "ufs"
                    Return "UFS"
                End If
            End If
            Throw New Exception("Unknown Storage Type.")
        End Function
        Public Function getgpt_data(ByVal gpt_settings As GptSettings) As (Byte(), Object)
            GetStorageType()
            Dim cmd = "550418660C0008041500790000000000030000000004010000000100" '
            If Equals(StorageType, "emmc") Then
                cmd += StringToHex("dd if=/dev/block/mmcblk0 bs=512 count=34 of=/dev/block/by-name/para 2>/dev/null")
            Else
                cmd += StringToHex("dd if=/dev/block/sdc bs=4096 count=34 of=/dev/block/by-name/para 2>/dev/null")
            End If
            cmd = PadHexString(cmd, 1052) + CalcChecksumXOR(HexToBytes(cmd))
            If Not WriteData(HexToBytes(cmd)) Then
                Return (Nothing, Nothing)
            End If
            Dim data = CustomReadStream(&H0, &H0, 32768)
            Console.WriteLine("Readgpt : " & BytesToHexString(data))
            If data Is Nothing Then
                Throw New Exception("Read gpt failed.")
            End If
            Dim pgs = 512
            Dim guid_gpt = New gpt(gpt_settings.gpt_num_part_entries, gpt_settings.gpt_part_entry_size, gpt_settings.gpt_part_entry_start_lba)
            Dim header = guid_gpt.parseheader(data, Convert.ToInt32(pgs))
            Dim sectors = header.first_usable_lba
            If sectors = 0 Then
                pgs = 4096
                guid_gpt = New gpt()
                header = guid_gpt.parseheader(data, Convert.ToInt32(pgs))
                sectors = header.first_usable_lba
                If sectors = 0 Then
                    Throw New Exception("Can't find gpt header.")
                End If
            End If
            If Not guid_gpt.parse(data, Convert.ToInt32(pgs)) Then
                Return (Nothing, Nothing)
            End If
            Return (data, guid_gpt)
        End Function
        Public Function CustomReadStream(startAddress As Long, Skip As Long, sizeInByte As Long) As Byte()
            Dim blockSize = If(StorageType Is "ufs", 4096, 512)
            Dim device = If(StorageType Is "ufs", "/dev/block/sdc", "/dev/block/mmcblk0")
            Dim haling = If(StorageType Is "ufs", "status=none 2>/dev/null", "status=none")
            Dim startOffset = startAddress * blockSize + Skip
            Dim partSize = sizeInByte
            Dim maxTransfer = 384
            Dim totalWritten As Long = 0
            Using fs = New MemoryStream()
                Dim pos As Long = 0
                While pos < partSize
                    Dim remain = partSize - pos
                    Dim readBytes As Integer = Math.Min(maxTransfer, remain)
                    Dim offset = startOffset + pos
                    Dim cmd = "550418660C0008041500790000000000030000000004010000000100"
                    cmd += StringToHex($"dd if={device} bs=1 skip={offset} count={readBytes} {haling} | xxd -p -l {readBytes}")
                    cmd = PadHexString(cmd, 1052) + CalcChecksumXOR(HexToBytes(cmd))
                    Console.WriteLine("write:" & cmd)
                    Dim resp = ReadData(HexToBytes(cmd))
                    If resp.ACK AndAlso resp.Data.Length > 21 Then
                        Dim data = FilterBuffer(resp.Data, 27, 1)
                        If data Is Nothing Then
                            Return Nothing
                        End If
                        If data.Length > readBytes Then
                            data = data.Take(readBytes).ToArray()
                        End If
                        fs.WriteAsync(data, 0, data.Length)
                        totalWritten += data.Length
                        ProcessBar1(totalWritten, partSize)
                    Else
                        Throw New Exception($"Read failed at offset 0x{offset:X}")
                    End If
                    pos += maxTransfer
                End While
                Return fs.ToArray()
            End Using
        End Function
        Public Function RebuildProinfo(isEnable As Boolean) As Boolean
            Dim cmd = "55000c66080000003f0016003d00010022"
            Dim resp = ReadData(HexToBytes(cmd))
            If resp.ACK AndAlso resp.Data.Length >= 512 Then
                Dim data = UnpackProinfo(resp.Data)
                data = PatchProinfo(data, isEnable)
                If data Is Nothing Then
                    Return False
                End If
                data = PackProinfo(data)
                If data Is Nothing Then
                    Return False
                End If
                Return WriteData(data)
            End If
            Return False

        End Function
        Public Function BuildMetaShell(cmd As String) As Byte()
            Dim header = "550018660C0008041500790000000000030000000004010000000100"
            Dim hex = header & StringToHex(cmd)
            hex = PadHexString(hex, 1052)
            Dim bytes = HexToBytes(hex)
            Dim checksum = CalcChecksumXOR(bytes)
            Return HexToBytes(hex & checksum)
        End Function
        Public Function TranssionReset() As Boolean
            Dim cmd2 = "550018660c000800420079000000000001000000000001000000010015"
            Return WriteData(HexToBytes(cmd2))
        End Function
        Public Function Formatdata() As Boolean
            Dim cmd2 = "550010660C00000015008F00000000003000000085"
            Return WriteData(HexToBytes(cmd2))
        End Function
        Public Function Reboot() As Boolean
            ProcessLog("Rebooting Devices...")
            RichLogs("Rebooting Devices...", Color.White)
            Dim cmd = "55000c660800000043000a0002000000"
            cmd += cmd + CalcChecksumXOR(HexToBytes(cmd))
            WriteData(HexToBytes(cmd), ack:=False)
            Delay(1)
            RichLogs("OK", Color.GreenYellow, True, True)
            Return True
        End Function
        Public Function WriteData(input As Byte(), Optional ack As Boolean = True, Optional ackoffset As Integer = &H7) As Boolean
            If ack Then
                Dim i = 0
                While i <> 5
                    winUsb.writeqc(input)
                    Dim buff As Byte() = winUsb.readqc()
                    If buff.Length >= 7 Then
                        Dim resp = buff(ackoffset)
                        If resp = &H0 OrElse resp = &H1 OrElse resp = &H4 Then
                            Console.WriteLine("ACK")
                            Return True
                        End If
                    End If
                    i += 1
                End While
            Else
                winUsb.writeqc(input)
                Return True
            End If
            Return False
        End Function
        Public Function ReadData(input As Byte(), Optional ackoffset As Integer = &H7, Optional needack As Boolean = True) As (ACK As Boolean, Data As Byte())
            Dim i = 0
            While i <> 5
                winUsb.writeqc(input)
                Dim buff As Byte() = winUsb.readqc()
                Console.WriteLine("Read : " & BytesToHexString(buff))
                If buff.Length > 0 Then
                    Return (True, buff)
                End If
                i += 1
            End While
            Return (False, Nothing)
        End Function
        Public Sub ReadVerInfo()
            RichLogs("Reading Verson Info... ", Color.White, False, False)
            Dim list As List(Of Deviceinfo) = New List(Of Deviceinfo)()
            list.Clear()
            Dim cmd = "550008660400000001008500bb"
            Dim resp = ReadData(HexToBytes(cmd))
            If resp.ACK Then
                Dim data = ParseVersionInfo(resp.Data)
                Dim index = 0
                For Each txt In data
                    Console.WriteLine(txt)
                    If Not String.IsNullOrEmpty(txt) AndAlso Not Equals(txt, "") AndAlso Not txt.Contains("unknown") Then
                        list.Add(New Deviceinfo(Lisverinfo(index), txt))
                    End If
                    index += 1
                Next
            End If
            If list.Count <> 0 Then
                RichLogs("OK", Color.GreenYellow, True, True)
                For Each txt In list
                    RichLog.RichLogs(txt.Info, Color.White)
                    RichLog.RichLogs($"{txt.Detail}", Color.DeepSkyBlue, True, True)
                Next
            Else
                RichLogs("Failed", Color.Red, True, True)
            End If
        End Sub
        Public Sub PrintBuildinfo()
            RichLogs("Reading device information... ", Color.White, False, False)
            Dim list As List(Of Deviceinfo) = New List(Of Deviceinfo)()
            list.Clear()
            For Each txt In Lispartinfo
                Dim array2 = Regex.Split(txt, "#")
                Dim [string] = ReadSysProp(array2(1))
                If Not String.IsNullOrEmpty([string]) AndAlso Not Equals([string], "") AndAlso Not [string].Contains("unknown") Then
                    list.Add(New Deviceinfo(array2(0), [string]))
                End If
            Next
            If list.Count <> 0 Then
                RichLogs("OK", Color.GreenYellow, True, True)
                For Each item In list
                    RichLog.RichLogs(item.Info, Color.White)
                    RichLog.RichLogs($"{item.Detail}", Color.DeepSkyBlue, True, True)
                Next
            Else
                RichLogs("Failed", Color.Red, True, True)
            End If
        End Sub
        Public Class Deviceinfo
            Public Property Info As String
            Public Property Detail As String
            Public Sub New(Info As String, Info2 As String)
                Me.Info = Info
                Detail = Info2
            End Sub
        End Class
        Public Function ReadSysProp(input As String) As String
            Dim cmd = "55004866440000000F008900"
            cmd += StringToHex($"{input}")
            cmd = PadHexString(cmd, 76) + CalcChecksumXOR(HexToBytes(cmd))
            Dim resp = ReadData(HexToBytes(cmd))
            If resp.ACK Then
                Dim text As String = ExtractString(resp.Data, 11, 1)
                Return text
            End If
            Return Nothing
        End Function
        Public Lispartinfo As String() = New String(15) {
            " ⦁ Brand : #ro.product.brand",
            " ⦁ Model : #ro.product.model",
            " ⦁ Devices Name : #ro.product.device",
            " ⦁ Product Name : #ro.product.name",
            " ⦁ Device SN : #ro.boot.serialno",
            " ⦁ Android Version : #ro.build.version.release",
            " ⦁ Chipset : #ro.boot.hardware",
            " ⦁ SDK Version : #ro.build.version.sdk",
            " ⦁ Build ID : #ro.bootimage.build.date",
            " ⦁ Release : #ro.mediatek.version.release",
            " ⦁ Preloader : #ro.product.board",
            " ⦁ Platform : #ro.board.platform",
            " ⦁ CPU type : #ro.product.cpu.abi",
            " ⦁ Security : #ro.build.version.security_patch",
            " ⦁ Protection : #ro.frp.pst",
            " ⦁ Descriptions : #ro.build.description"
        }

        Public Lisverinfo As String() = New String(3) {
            " ⦁ BB_CHIP : ",
            " ⦁ SW_TIME : ",
            " ⦁ SW_VER : ",
            " ⦁ SW_BUILD : "
        }
    End Class
End Namespace

