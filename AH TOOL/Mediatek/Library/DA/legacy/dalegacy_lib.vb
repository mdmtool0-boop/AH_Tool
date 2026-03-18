Imports System.IO
Imports System.Text
Imports System.Threading
Imports adblib
Imports AH_Tools.AH_Tools.Mediatek.config
Imports AH_Tools.AH_Tools.Mediatek.library.DA.dalegacy.extension
Imports AH_Tools.AH_Tools.usb
Imports AH_Tools.ColokToolUI

Namespace AH_Tools.Mediatek.library.DA.dalegacy
    Public Class dalegacy_lib
        Public config As mtk_config
        Private mtk As mtk_class
        Private daconfig As daconfig
        Private lft As legacy
        Private patch As Boolean = False
        Public nor As NorInfo
        Public emmc As EmmcInfo
        Public sdc As sdcinfo
        Public flashconfig As configinfo
        Private nand As (nandinfo64, nandinfo32, nandinfo_iot)
        Private packetsize As Integer = &H0
        Public partition As partition
        Public Sub New(mtk As mtk_class, daconfig As daconfig)
            Me.mtk = mtk
            Me.daconfig = daconfig
            config = mtk.config
            lft = New legacy()
            partition = New partition(mtk, AddressOf read_gpt, AddressOf read_pmt)
        End Sub
        Public Function read_pmt(Optional arg1 As Boolean = False, Optional arg2 As String = "user") As (Byte(), List(Of Partf))
            Return partition.get_pmt(arg1, arg2)
        End Function

        Public Function read_gpt(addr As Long, length As Long, Optional parttype As Object = Nothing, Optional display As Boolean = False) As Byte()
            Dim result = getparttype(length, parttype)
            length = result.Item1
            parttype = result.Item2
            If Not config.iot Then
                check_usb_cmd()
            End If
            If Not cmd_read_data(addr, length, parttype) Then Return Nothing
            Dim bytestoread = length
            Dim buffer = New List(Of Byte)()
            While bytestoread > 0
                Try
                    Dim size = bytestoread
                    If bytestoread > packetsize Then
                        size = packetsize
                    End If
                    Dim respons = winUsb.readmtk(size)
                    buffer.AddRange(respons)
                    bytestoread -= size
                    winUsb.readmtk(2)
                    winUsb.writemtk(Rsp.ACK)
                Catch
                    Return Nothing
                End Try
            End While
            Return buffer.ToArray()
        End Function
        Public Function read_tobytes(addr As Long, length As Long, Optional parttype As Object = Nothing) As Byte()
            Dim result = getparttype(length, parttype)
            If result.Item2 = Nothing Then
                Return Nothing
            End If
            length = result.Item1
            parttype = result.Item2
            If Not config.iot Then
                check_usb_cmd()
            End If
            Dim bytesread As Long = 0
            If Not cmd_read_data(addr, length, parttype) Then Return Nothing
            Dim stream = New MemoryStream(New Byte(length - 1) {})
            Using stream
                Dim bytestoread = length
                While bytestoread > 0
                    Try
                        Dim size = bytestoread
                        If bytestoread > packetsize Then
                            size = packetsize
                        End If
                        Dim resp = winUsb.readmtk(size)
                        If resp Is Nothing Then Exit While
                        stream.Write(resp, 0, resp.Length)
                        bytestoread -= size
                        bytesread += resp.Length
                        Dim checksum = BitConverter.ToUInt16(winUsb.readmtk(CInt(1)).Concat(winUsb.readmtk(CInt(1))).Reverse().ToArray(), 0)
                        winUsb.writemtk(Rsp.ACK)
                        Dim rpos = length - bytestoread
                        If length > bytestoread Then
                            rpos = length - bytestoread
                        Else
                            rpos = 0
                        End If
                        ProcessBar1(rpos, length)
                    Catch
                        stream.Close()
                        Return Nothing
                    End Try
                End While
            End Using
            stream.Close()
            Return stream.ToArray()
        End Function
        Public Function format_flash(addr As Long, length As Long, Optional parttype As Object = Nothing) As Boolean
            Dim result = getparttype(length, parttype)
            length = result.Item1
            parttype = result.Item2
            Dim checkusb = check_usb_cmd()
            If checkusb IsNot Nothing Then
                If daconfig.flashtype Is "emmc" Then
                    sdmmc_switch_part(parttype)
                    winUsb.writemtk(Cmd.FORMAT_CMD)
                    winUsb.writemtk(New Byte() {&H2})
                    winUsb.writemtk(New Byte() {&H0})
                    winUsb.writemtk(New Byte() {&H0})
                    winUsb.writemtk(New Byte() {&H0})
                    winUsb.writemtk(BitConverter.GetBytes(addr).Reverse().ToArray())
                    winUsb.writemtk(BitConverter.GetBytes(length).Reverse().ToArray())
                    Dim progress = 0
                    While progress <> 100
                        Dim ack As Byte = winUsb.readmtk(1)(0)
                        If ack <> Rsp.ACK(0) Then
                            Console.WriteLine($"Error on sending emmc format command, response: {ack:X}")
                            Exit While
                        End If
                        ack = winUsb.readmtk(1)(0)
                        If ack <> Rsp.ACK(0) Then
                            Console.WriteLine($"Error on sending emmc format command, response: {ack:X}")
                            Exit While
                        End If
                        ack = winUsb.readmtk(4)(0)
                        progress = winUsb.readmtk(1)(0)
                        winUsb.writemtk(New Byte() {&H5A})
                        If progress = &H64 Then
                            ack = winUsb.readmtk(1)(0)
                            If ack <> Rsp.ACK(0) Then
                                Console.WriteLine($"Error on sending emmc format command, response: {ack:X}")
                                Exit While
                            End If
                            ack = winUsb.readmtk(1)(0)
                            If ack <> Rsp.ACK(0) Then
                                Console.WriteLine($"Error on sending emmc format command, response: {ack:X}")
                                Exit While
                            End If
                            Return True
                        End If
                    End While
                End If
            End If
            Return False
        End Function
        Public Function write_sprase(addr As Long, length As Long, filename As String, filepath As Object, Optional parttype As Object = Nothing) As Boolean
            Dim fill As Long = 0
            Dim fsize As Long = 0
            Dim stream As Stream = Nothing
            Dim tempVar As Boolean = TypeOf filepath Is String
            Dim str As String = If(tempVar, DirectCast(filepath, String), Nothing)
            If tempVar Then
                stream = New FileStream(str, FileMode.Open)
                fsize = (New FileInfo(str)).Length
            Else
                Dim tempVar2 As Boolean = TypeOf filepath Is Byte()
                Dim bytes() As Byte = If(tempVar2, DirectCast(filepath, Byte()), Nothing)
                If tempVar2 Then
                    stream = New MemoryStream(bytes)
                    fsize = bytes.Length
                End If
            End If
            Dim data = New Byte(2097151) {} '16384
            length = Math.Min(fsize, length)
            If length Mod 512 <> 0 Then
                fill = 512 - length Mod 512
                length += fill
            End If
            Console.WriteLine(length)
            stream.Seek(0, SeekOrigin.Begin)
            Dim result = getparttype(length, parttype)
            If result.Item2 = Nothing Then
                Return False
            End If
            length = result.Item1
            parttype = result.Item2
            Dim storage = getstorage()
            If cmd_write_data(addr, length, storage, parttype) Then
                Try
                    Dim offset = 0
                    While offset < length
                        winUsb.writemtk(Rsp.ACK)
                        Dim count = Math.Min(&H200000, CInt(length) - offset)
                        data = New Byte(count - 1) {}
                        Dim bytesread = stream.Read(data, 0, count)
                        If bytesread < count Then
                            Dim fillData = New Byte(fill - 1) {}
                            Array.Copy(fillData, 0, data, bytesread, fill)
                        End If
                        winUsb.writemtk(data)
                        Dim checksum As UShort = data.Sum(Function(b) b) And &HFFFF
                        winUsb.writemtk(BitConverter.GetBytes(checksum).Reverse().ToArray())
                        If winUsb.readmtk(1) IsNot Rsp.CONT_CHAR Then
                            Console.WriteLine($"failed sdmmc_write_data")
                            stream.Close()
                            Return False
                        End If
                        ProcessBar1(offset, length)
                        offset += count
                    End While

                Catch
                    stream.Close()
                    Return False
                End Try
            End If
            stream.Close()
            ProcessBar1(length, length)
            Return True
        End Function
        Public Function write_data(addr As Long, length As Long, filename As Object, Optional offset As Integer = 0, Optional parttype As Object = Nothing) As Boolean

            Dim fill As Long = 0 '16384
            Dim stream As Stream = Nothing
            Dim data = New Byte(2097151) {}
            Dim fsize As Long = 0
            Dim tempVar As Boolean = TypeOf filename Is String
            Dim str As String = If(tempVar, DirectCast(filename, String), Nothing)
            If tempVar Then
                stream = New FileStream(str, FileMode.Open, FileAccess.Read)
                stream.Read(data, 0, data.Length)
                fsize = New FileInfo(str).Length
            Else
                Dim tempVar2 As Boolean = TypeOf filename Is Byte()
                Dim bytes() As Byte = If(tempVar2, DirectCast(filename, Byte()), Nothing)
                If tempVar2 Then
                    stream = New MemoryStream(bytes)
                    stream.Read(data, 0, data.Length)
                    fsize = bytes.Length
                End If
            End If
            length = Math.Min(fsize, length)
            If length Mod 512 <> 0 Then
                fill = 512 - length Mod 512
                length += fill
            End If
            Console.WriteLine(length)
            stream.Seek(offset, SeekOrigin.Begin)
            Dim result = getparttype(length, parttype)
            If result.Item2 = Nothing Then
                Return False
            End If
            length = result.Item1
            parttype = result.Item2
            Dim storage = getstorage()
            If cmd_write_data(addr, length, storage, parttype) Then
                Try
                    offset = 0
                    While offset < length
                        winUsb.writemtk(Rsp.ACK)
                        Dim count = Math.Min(&H200000, CInt(length) - offset)
                        data = New Byte(count - 1) {}
                        Dim bytesread = stream.Read(data, 0, count)
                        If bytesread < count Then
                            Dim fillData = New Byte(fill - 1) {}
                            Array.Copy(fillData, 0, data, bytesread, fill)
                        End If
                        winUsb.writemtk(data)
                        Dim checksum As UShort = data.Sum(Function(b) b) And &HFFFF
                        winUsb.writemtk(BitConverter.GetBytes(checksum).Reverse().ToArray())
                        If winUsb.readmtk(1) IsNot Rsp.CONT_CHAR Then
                            Console.WriteLine($"failed sdmmc_write_data")
                            stream.Close()
                            Return False
                        End If
                        ProcessBar1(offset, length)
                        offset += count
                    End While

                Catch
                    stream.Close()
                    Return False
                End Try
            End If
            ProcessBar1(length, length)
            stream.Close()
            Return True
        End Function

        Public Function read_firmware(addr As Long, length As Long, filename As String, Optional parttype As Object = Nothing) As Boolean
            Dim result = getparttype(length, parttype)
            length = CInt(result.Item1)
            parttype = result.Item2
            If Not config.iot Then
                check_usb_cmd()
            End If
            If cmd_read_data(addr, length, parttype) Then
                Try
                    Dim pos As Long = 0
                    Dim bytestoread = length
                    Using stream As FileStream = New FileStream(filename, FileMode.Append, FileAccess.Write)
                        While bytestoread > 0
                            Dim size = bytestoread
                            If bytestoread > packetsize Then
                                size = packetsize
                            End If
                            Dim data = winUsb.readmtk(size)
                            If data Is Nothing Then Exit While
                            stream.Write(data, 0, data.Length)
                            bytestoread -= size
                            pos += data.Length
                            Dim checksum = BitConverter.ToUInt16(winUsb.readmtk(CInt(1)).Concat(winUsb.readmtk(CInt(1))).Reverse().ToArray(), 0)
                            winUsb.writemtk(Rsp.ACK)
                            Dim rpos = length - bytestoread
                            If length > bytestoread Then
                                rpos = length - bytestoread
                            Else
                                rpos = 0
                            End If
                            ProcessBar1(rpos, length)
                        End While
                        ProcessBar1(length, length)
                        stream.Close()
                    End Using
                    Return True
                Catch
                    ProcessBar1(length, length)
                End Try
            End If
            Return False
        End Function
        Public Function finish_cmd(value As Integer) As Boolean
            winUsb.writemtk(Cmd.FINISH_CMD)
            Dim ack = winUsb.readmtk(1)
            If ack Is Rsp.ACK Then
                winUsb.writemtk(BitConverter.GetBytes(value).Reverse().ToArray())
                ack = winUsb.readmtk(1)
                If ack Is Rsp.ACK Then
                    Return True
                End If
            End If
            Return False
        End Function
        Public Function upload_da() As Boolean
            If upload() Then
                Console.WriteLine(flashconfig)
                If daconfig.flashtype Is "emmc" Then
                    Console.WriteLine(emmc)
                ElseIf daconfig.flashtype Is "nand" Then
                    Console.WriteLine(nand)
                ElseIf daconfig.flashtype Is "nor" Then
                    Console.WriteLine(nor)
                ElseIf daconfig.flashtype Is "sdc" Then
                    Console.WriteLine(sdc)
                End If
                Return True
            End If
            Return False
        End Function
        Public Function upload() As Boolean
            If Not config.iot Then
                daconfig.da1 = Nothing
                daconfig.da2 = Nothing
                If daconfig.download Is Nothing Then
                    RichLogs("Failed", Color.Red, True, True)
                    Return False
                End If
                Using bootldr = New MemoryStream(daconfig.download)
                    bootldr.Seek(0, SeekOrigin.Begin)
                    Dim da1offset = daconfig.da_loader.region(1).m_buf
                    Dim da1size = daconfig.da_loader.region(1).m_len
                    Dim da1address = daconfig.da_loader.region(1).m_start_addr
                    Dim da2address = daconfig.da_loader.region(1).m_start_addr
                    Dim da1sig_len = daconfig.da_loader.region(1).m_sig_len
                    bootldr.Seek(da1offset, SeekOrigin.Begin)
                    Dim da1 = New Byte(da1size - 1) {}
                    bootldr.Read(da1, 0, CInt(da1size))
                    Dim da2offset = daconfig.da_loader.region(2).m_buf
                    Dim da2sig_len = daconfig.da_loader.region(2).m_sig_len
                    bootldr.Seek(da2offset, SeekOrigin.Begin)
                    Dim da2 = New Byte(daconfig.da_loader.region(2).m_len - 1) {}
                    bootldr.Read(da2, 0, CInt(daconfig.da_loader.region(CInt(2)).m_len))
                    patch = False
                    If mtk.config.is_brom OrElse Not mtk.config.target_config("sbc") Then
                        Dim hash_pos = mtk.daloader.compute_hash_pos(da1, da2, da1sig_len, da2sig_len, daconfig.da_loader.v6)
                        If hash_pos.Item1 <> 0 Then
                            Dim da2patched = lft.patch_da2(da2)
                            If Not da2patched.SequenceEqual(da2) Then
                                da1 = lft.fix_hash(da1, da2patched, hash_pos.Item1, hash_pos.Item2, hash_pos.Item3)
                                daconfig.da2 = da2patched.Take(hash_pos.Item3).Concat(da2.Skip(hash_pos.Item3).Take(CInt(CInt(da2sig_len)))).ToArray()
                                patch = True
                            Else
                                daconfig.da2 = da2.Take(hash_pos.Item3).Concat(da2.Skip(hash_pos.Item3).Take(CInt(CInt(da2sig_len)))).ToArray()
                            End If
                        Else
                            daconfig.da2 = da2
                        End If
                    Else
                        daconfig.da2 = da2
                    End If
                    If Not mtk.preloader.send_da(CInt(da1address), CInt(da1size), CInt(da1sig_len), da1) Then
                        RichLog.RichLogs("Failed", Color.Red, True, True)
                        Return False
                    End If
                    RichLogs("OK", Color.GreenYellow, True, True)
                    RichLogs($"Jumping DA...", Color.White)
                    If Not mtk.preloader.jump_da(CInt(da1address)) Then
                        RichLog.RichLogs("Failed", Color.Red, True, True)
                        Return False
                    End If
                    bootldr.Close()
                End Using
                winUsb.readmtk(4).Reverse().ToArray()
                Dim ids As Byte() = winUsb.readmtk(2).Reverse().ToArray()
                Dim nandids As List(Of Short) = New List(Of Short)()
                For i = 0 To BitConverter.ToInt16(ids, 0) - 1
                    Dim tmp As Byte() = winUsb.readmtk(2).Reverse().ToArray()
                    nandids.Add(BitConverter.ToInt16(tmp, 0))
                Next
                winUsb.readmtk(4).Reverse().ToArray()
                Dim emmcids As List(Of Integer) = New List(Of Integer)()
                For i = 0 To 3
                    Dim tmp As Byte() = winUsb.readmtk(4).Reverse().ToArray()
                    emmcids.Add(BitConverter.ToInt32(tmp, 0))
                Next
                If nandids(0) <> 0 Then
                    daconfig.flashtype = "nand"
                ElseIf emmcids(0) <> 0 Then
                    daconfig.flashtype = "emmc"
                Else
                    daconfig.flashtype = "nor"
                End If
                RichLogs("OK", Color.GreenYellow, True, True)
                RichLogs("Send SYNC signal...", Color.White)
                winUsb.writemtk(Rsp.ACK)
                Dim ackval As Byte() = winUsb.readmtk(1).Concat(winUsb.readmtk(1)).Concat(winUsb.readmtk(1)).ToArray()
                If ackval Is Nothing Then
                    RichLog.RichLogs("Failed", Color.Red, True, True)
                    Return False
                End If
                RichLogs("OK", Color.GreenYellow, True, True)
                ProcessLog("Initiating EXT RAM...")
                RichLogs("Initiating EXT RAM...", Color.White)
                If Not Me.set_stage2_config(CInt(mtk.config.hwcode)) Then
                    RichLog.RichLogs("Failed", Color.Red, True, True)
                    Return False
                End If
                RichLogs("OK", Color.GreenYellow, False, True)
                ProcessLog("Sending 2nd DA...")
                RichLogs("Sending 2nd DA...", Color.White)
                If Not brom_send(daconfig.da2, 2) Then
                    RichLog.RichLogs("Failed", Color.Red, True, True)
                    Return False
                End If
                RichLogs("OK", Color.GreenYellow, False, True)
                ProcessLog("Sending DA Extention...")
                RichLogs("Sending DA Extention...", Color.White)
                If Not read_flash_info() Then
                    RichLog.RichLogs("Failed", Color.Red, True, True)
                    Return False
                End If
                RichLogs("OK", Color.GreenYellow, False, True)
                If daconfig.flashtype Is "nand" Then
                    daconfig.flashsize = nand.Item1.m_nand_flash_size
                ElseIf daconfig.flashtype Is "emmc" OrElse emmc.m_emmc_ua_size <> 0 Then
                    RichLogs("Hardware info", Color.White, True, True)
                    RichLogs(" ⦁ Storage type : ", Color.White)
                    RichLogs("EMMC", Color.DeepSkyBlue, True, True)
                    daconfig.flashsize = emmc.m_emmc_ua_size
                    daconfig.flashtype = "emmc"
                    If daconfig.flashsize = 0 Then daconfig.flashsize = sdc.m_sdmmc_ua_size
                    RichLog.RichLogs(" ⦁ EMMC CID : ", Color.White, False)
                    Dim cid = BitConverter.GetBytes(emmc.m_emmc_cid(CInt(0))).Concat(BitConverter.GetBytes(emmc.m_emmc_cid(CInt(1)))).ToArray()
                    RichLog.RichLogs(cid.BytesToString().ToLower(), Color.DeepSkyBlue, False, True)
                    RichLog.RichLogs(" ⦁ EMMC FW : ", Color.White, False)
                    RichLog.RichLogs($"0x0{BitConverter.ToInt32(emmc.m_emmc_fwver, 0):x}", Color.DeepSkyBlue, False)
                    RichLog.RichLogs(" ⦁ RAM : ", Color.White, False)
                    RichLog.RichLogs(GetFileSize(flashconfig.m_ext_ram_size), Color.DeepSkyBlue, False, True)
                    RichLog.RichLogs(" ⦁ BOOT1 : ", Color.White, False)
                    RichLog.RichLogs(GetFileSize(emmc.m_emmc_boot1_size), Color.DeepSkyBlue, False)
                    RichLog.RichLogs(" ⦁ BOOT2 : ", Color.White, False)
                    RichLog.RichLogs(GetFileSize(emmc.m_emmc_boot2_size), Color.DeepSkyBlue, False)
                    RichLog.RichLogs(" ⦁ RPMB : ", Color.White, False)
                    RichLog.RichLogs(GetFileSize(emmc.m_emmc_rpmb_size), Color.DeepSkyBlue, False)
                    RichLog.RichLogs(" ⦁ USERAREA : ", Color.White, False)
                    RichLog.RichLogs(GetFileSize(emmc.m_emmc_ua_size), Color.DeepSkyBlue, False, True)
                ElseIf daconfig.flashtype Is "nor" Then
                    daconfig.flashsize = nor.m_nor_flash_size
                End If
                Return True
            Else
                Return False
            End If
        End Function
        Public Function read_flash_info() As Boolean
            nor = New NorInfo(winUsb.readmtk(&H1C))
            Dim data = winUsb.readmtk(&H11)
            nand = (New nandinfo64(data), Nothing, New nandinfo_iot(Nothing))
            Dim nandcount = nand.Item1.m_nand_flash_id_count
            Dim nc As Byte() = Nothing
            If nandcount = 0 Then
                nand = (Nothing, New nandinfo32(data), New nandinfo_iot(Nothing))
                nandcount = BitConverter.GetBytes(nand.Item2.m_nand_flash_id_count)(1)
                nc = data.Skip(data.Length - 4).Concat(winUsb.readmtk(nandcount * 2 - 4)).ToArray()
            Else
                nc = winUsb.readmtk(nandcount * 2)
            End If
            Dim m_nand_dev_code = New UShort(nandcount - 1) {}
            For i As Integer = 0 To nandcount - 1
                m_nand_dev_code(i) = BitConverter.ToUInt16(nc, i * 2)
            Next
            nand.Item3.m_nand_flash_dev_code = m_nand_dev_code
            nand.Item3.info2 = New nandinfo2(winUsb.readmtk(9))
            emmc = New EmmcInfo(winUsb.readmtk(&H5C), daconfig)
            sdc = New sdcinfo(winUsb.readmtk(&H1C))
            flashconfig = New configinfo(winUsb.readmtk(&H26))
            Dim pi = New PassInfo(winUsb.readmtk(&HA))
            If pi.ack.SequenceEqual(New Byte() {&H5A}) Then
                Return True
            ElseIf pi.m_download_status = &H5A Then
                winUsb.readmtk(1)
                Return True
            End If
            Return False
        End Function
        Private Function brom_send(dadata As Byte(), stage As Integer, Optional packetsize As Integer = &H200000) As Boolean '0x1000
            Dim pos = 0
            Dim offset = daconfig.da_loader.region(stage).m_buf
            Dim dasize = dadata.Length
            Dim size = daconfig.da_loader.region(stage).m_len
            Dim address = daconfig.da_loader.region(stage).m_start_addr
            winUsb.writemtk(BitConverter.GetBytes(address).Reverse().ToArray())
            winUsb.writemtk(BitConverter.GetBytes(size).Reverse().ToArray())
            winUsb.writemtk(BitConverter.GetBytes(packetsize).Reverse().ToArray())
            Dim buffer As Byte = winUsb.readmtk(1)(0)
            If buffer = Rsp.ACK(0) Then
                pos = 0

                While pos < size
                    If winUsb.writemtk(dadata.Skip(pos).Take(packetsize).ToArray()) Then
                        buffer = winUsb.readmtk(1)(0)
                        If buffer <> Rsp.ACK(0) Then
                            Console.WriteLine($"Error on sending brom stage {stage} addr {pos:X}: {buffer:x}")
                            Exit While
                        End If
                    End If

                    pos += packetsize
                End While
                Thread.Sleep(500)
                winUsb.writemtk(Rsp.ACK)
                If winUsb.readmtk(1) Is Rsp.ACK Then
                    Console.WriteLine($"Successfully uploaded stage {stage}")
                    Return True
                End If
            End If
            Return False
        End Function

        Public Function set_stage2_config(hwcode As Integer) As Boolean
            config.set_da_config(daconfig)
            winUsb.writemtk(New Byte() {CByte(config.bromver)})
            winUsb.writemtk(New Byte() {CByte(config.blver)})
            Dim m_nor_chip = CUShort(&H8)
            winUsb.writemtk(BitConverter.GetBytes(m_nor_chip).Reverse().ToArray())
            Dim m_nor_chip_select = CByte(&H0)
            winUsb.writemtk(New Byte() {m_nor_chip_select})
            Dim m_nand_acccon = CUInt(&H7007FFFF)
            winUsb.writemtk(BitConverter.GetBytes(m_nand_acccon).Reverse().ToArray())
            config.bmtsettings(CInt(config.hwcode))
            winUsb.writemtk(New Byte() {CByte(config.bmtflag)})
            winUsb.writemtk(BitConverter.GetBytes(config.bmtpartsize).Reverse().ToArray())
            Dim force_charge = CByte(&H2)
            winUsb.writemtk(New Byte() {force_charge})
            Dim resetkeys = CByte(&H1)
            If hwcode = &H6583 Then
                resetkeys = 0
            End If
            winUsb.writemtk(New Byte() {resetkeys})
            Dim extclock = CByte(&H2)
            winUsb.writemtk(New Byte() {extclock})
            Dim msdc_boot_ch = CByte(0)
            winUsb.writemtk(New Byte() {msdc_boot_ch})
            Dim toread = 4
            If hwcode = &H6592 Then
                Dim is_gpt_solution = CUInt(0)
                winUsb.writemtk(BitConverter.GetBytes(is_gpt_solution).Reverse().ToArray())
            ElseIf hwcode = &H6580 OrElse hwcode = &H8163 Then
                Dim slc_percent = CUInt(&H1)
                winUsb.writemtk(BitConverter.GetBytes(slc_percent).Reverse().ToArray())
                Dim unk = New Byte() {&H46, &H46, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &HFF, &H0, &H0, &H0}
                winUsb.writemtk(unk)
            ElseIf hwcode = &H6583 OrElse hwcode = &H6589 Then
                Dim forcedram = 0
                If hwcode = &H6583 Then
                    forcedram = 0
                ElseIf hwcode = &H6589 Then
                    forcedram = 1
                End If
                winUsb.writemtk(BitConverter.GetBytes(forcedram).Reverse().ToArray())
            ElseIf hwcode = &H8127 Then
                Dim skipdl = 0
                winUsb.writemtk(BitConverter.GetBytes(skipdl).Reverse().ToArray())
            ElseIf hwcode = &H6582 Then
                Dim newcombo = 1
                winUsb.writemtk(BitConverter.GetBytes(newcombo).Reverse().ToArray())
            End If
            Dim buffer = winUsb.readmtk(toread)
            If buffer.Length = 0 Then
                Console.WriteLine("Didn't receive Stage2 dram info, please check usb cable/hub and retry.")
                Return False
            End If
            If toread = 4 AndAlso buffer.SequenceEqual(BitConverter.GetBytes(&HBC3).Reverse().ToArray()) Then
                buffer = buffer.Concat(winUsb.readmtk(4)).ToArray()
                Dim pdram = New Byte()() {New Byte(-1) {}, New Byte(-1) {}}
                Dim draminfo = winUsb.readmtk(16)
                pdram(0) = draminfo.Take(9).ToArray()
                draminfo = draminfo.Take(4).Reverse().Concat(draminfo.Skip(4).Take(4).Reverse()).Concat(draminfo.Skip(8).Take(4).Reverse()).Concat(draminfo.Skip(12).Take(4).Reverse()).ToArray()
                pdram(1) = draminfo.Take(9).ToArray()
                If daconfig.emi Is Nothing Then
                    Dim found = False
                    Dim files() As String = IO.Directory.GetFiles(CurDir() & "\data\preloader")
                    For Each filenya As String In files
                        Dim data As Byte() = File.ReadAllBytes(filenya)
                        If data.BytesToString().Contains(pdram(0).BytesToString()) OrElse data.BytesToString().Contains(pdram(1).BytesToString()) Then
                            daconfig.extract_emi(data)
                            found = True
                            Exit For
                        End If
                        If found Then
                            Exit For
                        End If
                    Next
                    If Not found Then
                        RichLog.RichLogs("Failed", Color.Red, True, True)
                        Return False
                    End If
                End If
                If winUsb.readmtk(4).SequenceEqual(BitConverter.GetBytes(&HBC4).Reverse().ToArray()) Then
                    Dim nand_id_count = BitConverter.ToUInt16(winUsb.readmtk(CInt(2)).Reverse().ToArray(), 0)
                    Dim nand_ids = New List(Of UShort)()
                    For i = 0 To nand_id_count - 1
                        nand_ids.AddRange(New UShort() {BitConverter.ToUInt16(winUsb.readmtk(CInt(2)).Reverse().ToArray(), 0)})
                    Next
                    If daconfig.emi IsNot Nothing Then
                        Console.WriteLine(Cmd.ENABLE_DRAM.BytesToString())
                        winUsb.writemtk(Cmd.ENABLE_DRAM)
                        If daconfig.emiver = 0 Then
                            winUsb.writemtk(BitConverter.GetBytes(&HFFFFFFFFUI).Reverse().ToArray())
                        Else
                            winUsb.writemtk(BitConverter.GetBytes(daconfig.emiver).Reverse().ToArray())
                        End If
                        Dim ret As Byte = winUsb.readmtk(1)(0)
                        If ret = Rsp.NACK(0) Then
                            Console.WriteLine("EMI Config not accepted")
                            Return False
                        End If
                        If ret = Rsp.ACK(0) Then
                            Dim dramlength = daconfig.emi.Length
                            If daconfig.emiver = &HF OrElse daconfig.emiver = &H10 OrElse daconfig.emiver = &H14 OrElse daconfig.emiver = &H15 Then
                                dramlength = BitConverter.ToInt32(winUsb.readmtk(CInt(4)).Reverse().ToArray(), 0)
                                winUsb.writemtk(Rsp.ACK)
                                Dim lendram = daconfig.emi.Length
                                winUsb.writemtk(BitConverter.GetBytes(lendram).Reverse().ToArray())
                            ElseIf daconfig.emiver = &HB Then
                                Dim info = winUsb.readmtk(&H10)
                                dramlength = BitConverter.ToInt32(winUsb.readmtk(CInt(4)).Reverse().ToArray(), 0)
                                winUsb.writemtk(Rsp.ACK)
                            ElseIf daconfig.emiver = &HC OrElse daconfig.emiver = &HD Then
                                dramlength = BitConverter.ToInt32(winUsb.readmtk(CInt(4)).Reverse().ToArray(), 0)
                                daconfig.emi = daconfig.emi.Take(dramlength).ToArray()
                                winUsb.writemtk(Rsp.ACK)
                                winUsb.writemtk(daconfig.emi)
                                Dim check_sum = BitConverter.ToUInt16(winUsb.readmtk(CInt(2)).Reverse().ToArray(), 0)
                                winUsb.writemtk(Rsp.ACK)
                                winUsb.writemtk(BitConverter.GetBytes(&H80000001UI).Reverse().ToArray())
                                Dim m_ext_ram_ret = BitConverter.ToUInt32(winUsb.readmtk(CInt(4)).Reverse().ToArray(), 0)
                                If m_ext_ram_ret <> 0 Then
                                    Console.WriteLine("Preloader error: 0x" & m_ext_ram_ret.ToString("X").ToString().ToString() & " => " + m_ext_ram_ret.ToString())
                                    winUsb.IsClose()
                                    Return False
                                End If
                                Dim m_ext_ram_type = winUsb.readmtk(1)(0)
                                Dim m_ext_ram_chip_select = winUsb.readmtk(1)(0)
                                Dim m_ext_ram_size = BitConverter.ToUInt64(winUsb.readmtk(CInt(8)).Reverse().ToArray(), 0)
                                If daconfig.emiver = &HD Then
                                    winUsb.readmtk(4)
                                    winUsb.readmtk(4)
                                    winUsb.readmtk(4)
                                    winUsb.readmtk(4)
                                    winUsb.readmtk(4)
                                End If
                            ElseIf daconfig.emiver = &H0 Then
                                dramlength = BitConverter.ToInt32(winUsb.readmtk(CInt(4)).Reverse().ToArray(), 0)
                                winUsb.writemtk(Rsp.ACK)
                                Dim lendram = daconfig.emi.Length
                                daconfig.emi = daconfig.emi.Take(dramlength).ToArray()
                                winUsb.writemtk(BitConverter.GetBytes(dramlength).Reverse().ToArray())
                            Else
                                Console.WriteLine("Unknown emi version: " & daconfig.emiver.ToString())
                            End If
                            winUsb.writemtk(daconfig.emi)
                            Dim checksum = BitConverter.ToUInt16(winUsb.readmtk(CInt(2)).Reverse().ToArray(), 0)
                            winUsb.writemtk(Rsp.ACK)
                            winUsb.writemtk(BitConverter.GetBytes(&H80000001UI).Reverse().ToArray())
                            Dim m_ext_rams_ret = BitConverter.ToUInt32(winUsb.readmtk(CInt(4)).Reverse().ToArray(), 0)
                            If m_ext_rams_ret <> 0 Then
                                Console.WriteLine("Preloader error: 0x" & m_ext_rams_ret.ToString("X").ToString().ToString() & " => " + m_ext_rams_ret.ToString())
                                winUsb.IsClose()
                                Return False
                            End If
                            Dim m_ext_rams_type = winUsb.readmtk(1)(0)
                            Dim m_ext_ram_chips_select = winUsb.readmtk(1)(0)
                            Dim m_ext_rams_size = BitConverter.ToUInt64(winUsb.readmtk(CInt(8)).Reverse().ToArray(), 0)
                            If daconfig.emiver = &HD Then
                                winUsb.readmtk(4)
                                winUsb.readmtk(4)
                                winUsb.readmtk(4)
                                winUsb.readmtk(4)
                                winUsb.readmtk(4)
                            End If
                        End If
                    Else
                        Console.WriteLine("Preloader needed due to dram config")
                        winUsb.IsClose()
                        Return False
                    End If
                End If
            End If
            Return True
        End Function
        Public Function getstorage() As Integer
            Dim storage = 0
            If daconfig.flashtype Is "nor" Then
                storage = DaStorage.MTK_DA_STORAGE_NOR
            ElseIf daconfig.flashtype Is "nand" Then
                storage = DaStorage.MTK_DA_STORAGE_NAND
            ElseIf daconfig.flashtype Is "ufs" Then
                storage = DaStorage.MTK_DA_STORAGE_UFS
            ElseIf daconfig.flashtype Is "sdc" Then
                storage = DaStorage.MTK_DA_STORAGE_SDMMC
            Else
                storage = DaStorage.MTK_DA_STORAGE_EMMC
            End If
            Return storage
        End Function
        Public Function getparttype(length As Long, parttype As Object) As (Long, Object)
            If daconfig.flashtype Is "emmc" Then
                If parttype Is Nothing Or Equals(CStr(parttype), "user") Then
                    length = Math.Min(length, emmc.m_emmc_ua_size)
                    parttype = EmmcPartitionType.MTK_DA_EMMC_PART_USER
                ElseIf Equals(CStr(parttype), "boot1") Then
                    length = Math.Min(length, emmc.m_emmc_boot1_size)
                    parttype = EmmcPartitionType.MTK_DA_EMMC_PART_BOOT1
                ElseIf Equals(CStr(parttype), "boot2") Then
                    length = Math.Min(length, emmc.m_emmc_boot2_size)
                    parttype = EmmcPartitionType.MTK_DA_EMMC_PART_BOOT2
                ElseIf Equals(CStr(parttype), "gp1") Then
                    length = Math.Min(length, emmc.m_emmc_gp_size(0))
                    parttype = EmmcPartitionType.MTK_DA_EMMC_PART_GP1
                ElseIf Equals(CStr(parttype), "gp2") Then
                    length = Math.Min(length, emmc.m_emmc_gp_size(1))
                    parttype = EmmcPartitionType.MTK_DA_EMMC_PART_GP2
                ElseIf Equals(CStr(parttype), "gp3") Then
                    length = Math.Min(length, emmc.m_emmc_gp_size(2))
                    parttype = EmmcPartitionType.MTK_DA_EMMC_PART_GP3
                ElseIf Equals(CStr(parttype), "gp4") Then
                    length = Math.Min(length, emmc.m_emmc_gp_size(3))
                    parttype = EmmcPartitionType.MTK_DA_EMMC_PART_GP4
                ElseIf Equals(CStr(parttype), "rpmb") Then
                    parttype = EmmcPartitionType.MTK_DA_EMMC_PART_RPMB
                End If
            ElseIf daconfig.flashtype Is "nand" Then
                parttype = EmmcPartitionType.MTK_DA_EMMC_PART_USER
                length = Math.Min(length, nand.Item2.m_nand_flash_size)
            ElseIf daconfig.flashtype Is "nor" Then
                parttype = EmmcPartitionType.MTK_DA_EMMC_PART_USER
                length = Math.Min(length, nor.m_nor_flash_size)
            Else
                parttype = EmmcPartitionType.MTK_DA_EMMC_PART_USER
                length = Math.Min(length, sdc.m_sdmmc_ua_size)
            End If
            Return (length, parttype)
        End Function
        Public Function sdmmc_switch_part(Optional partition As Integer = &H8) As Boolean
            If winUsb.writemtk(Cmd.SDMMC_SWITCH_PART_CMD) Then
                Dim ack As Byte() = winUsb.readmtk(1)
                If ack.SequenceEqual(Rsp.ACK) Then
                    winUsb.writemtk(BitConverter.GetBytes(partition))
                    ack = winUsb.readmtk(1)
                    If ack.SequenceEqual(Rsp.ACK) Then
                        Return True
                    End If
                End If
            End If
            Return False
        End Function
        Private Function check_usb_cmd() As Byte()
            If winUsb.writemtk(Cmd.USB_CHECK_STATUS) Then
                If winUsb.readmtk(1) Is Rsp.ACK Then
                    Return winUsb.readmtk(1)
                End If
            End If
            Return Nothing
        End Function
        Private Function set_usb_cmd() As Boolean
            If Not winUsb.writemtk(Cmd.USB_SETUP_PORT) Then Return False
            If Not winUsb.writemtk(New Byte() {&H1}) Then Return False
            Dim res = winUsb.readmtk(1)
            If res.Length > 0 Then
                If res.SequenceEqual(Rsp.ACK) Then
                    Return True
                End If
            End If
            Return False
        End Function
        Public Function switch_usb_cmd() As Boolean
            RichLogs("Switch to High Speed Port...", Color.White, True)
            If check_usb_cmd()(0) = 0 Then
                If set_usb_cmd() Then
                    winUsb.IsClose()
                    Delay(0.5)
                    If usbstate.finderusb(New List(Of String)() From {"mediatek da"}, "mediatek da", 10) Then
                        If winUsb.IsOpen(usbstate.portcom, 20) Then
                            RichLogs("OK", Color.GreenYellow, True, True)
                            Return True
                        End If
                    End If
                End If
            End If
            Return False
        End Function
        Private Function cmd_write_data(addr As Long, length As Long, storage As Object, parttype As Object) As Boolean
            winUsb.writemtk(Cmd.SDMMC_WRITE_DATA_CMD)
            winUsb.writemtk(New Byte() {CInt(storage)}.Reverse().ToArray())
            winUsb.writemtk(New Byte() {CInt(parttype)}.Reverse().ToArray())
            winUsb.writemtk(BitConverter.GetBytes(addr).Reverse().ToArray())
            winUsb.writemtk(BitConverter.GetBytes(length).Reverse().ToArray())
            winUsb.writemtk(BitConverter.GetBytes(&H200000).Reverse().ToArray())
            Dim ack = winUsb.readmtk(1)
            If ack Is Rsp.ACK Then
                Return True
            End If
            Return False
        End Function

        Private Function cmd_read_data(addr As Long, length As Long, parttype As Integer) As Boolean
            If daconfig.flashtype Is "emmc" Then
                sdmmc_switch_part(parttype)
                packetsize = &H100000
                winUsb.writemtk(Cmd.READ_CMD)
                winUsb.writemtk(New Byte() {&HC})
                winUsb.writemtk(New Byte() {&H2})
                winUsb.writemtk(BitConverter.GetBytes(addr).Reverse().ToArray())
                winUsb.writemtk(BitConverter.GetBytes(length).Reverse().ToArray())
                winUsb.writemtk(BitConverter.GetBytes(packetsize).Reverse().ToArray())
                Dim ack As Byte = winUsb.readmtk(1)(0)
                If ack <> Rsp.ACK(0) Then
                    winUsb.writemtk(New Byte() {&HA5})
                    Dim res As Integer = BitConverter.ToInt32(winUsb.readmtk(CInt(4)).Reverse().ToArray(), 0)
                    Console.WriteLine("Error on sending emmc read command, response: " & ack.ToString("X") & ", status: " & res.ToString("X"))
                    Return False
                End If
                daconfig.readsize = daconfig.flashsize
            ElseIf daconfig.flashtype Is "nand" Then
                winUsb.writemtk(Cmd.NAND_READPAGE_CMD)
                winUsb.writemtk(New Byte() {&HC})
                winUsb.writemtk(New Byte() {&H0})
                winUsb.writemtk(New Byte() {&H1})
                winUsb.writemtk(BitConverter.GetBytes(addr).Reverse().ToArray())
                winUsb.writemtk(BitConverter.GetBytes(length).Reverse().ToArray())
                winUsb.writemtk(BitConverter.GetBytes(0).Reverse().ToArray())
                Dim ack As Byte = winUsb.readmtk(1)(0)
                If ack <> Rsp.ACK(0) Then
                    Console.WriteLine($"Error on sending nand read command, response: {CInt(ack):x}")
                    Return False
                End If
                daconfig.pagesize = BitConverter.ToInt32(winUsb.readmtk(4), 0)
                daconfig.sparesize = BitConverter.ToInt32(winUsb.readmtk(4), 0)
                packetsize = BitConverter.ToInt32(winUsb.readmtk(4), 0)
                winUsb.writemtk(BitConverter.GetBytes(&H1).Reverse().ToArray())
                winUsb.readmtk(4)
                daconfig.readsize = daconfig.flashsize / daconfig.pagesize * (daconfig.pagesize + daconfig.sparesize)
            ElseIf daconfig.flashtype Is "nor" Then
                packetsize = &H400
                winUsb.writemtk(Cmd.READ_CMD)
                If Not config.iot Then
                    winUsb.writemtk(New Byte() {&HC})
                End If
                winUsb.writemtk(New Byte() {&H0})
                If config.iot Then
                    winUsb.writemtk(BitConverter.GetBytes(addr).Reverse().ToArray())
                    winUsb.writemtk(BitConverter.GetBytes(length).Reverse().ToArray())
                    winUsb.writemtk(BitConverter.GetBytes(packetsize).Reverse().ToArray())
                Else
                    winUsb.writemtk(BitConverter.GetBytes(addr).Reverse().ToArray())
                    winUsb.writemtk(BitConverter.GetBytes(length).Reverse().ToArray())
                    winUsb.writemtk(BitConverter.GetBytes(packetsize).Reverse().ToArray())
                End If
                Dim ack As Byte = winUsb.readmtk(1)(0)
                If ack <> Rsp.ACK(0) Then
                    winUsb.writemtk(New Byte() {&HA5})
                    Dim res = BitConverter.ToInt32(winUsb.readmtk(4), 0)
                    Console.WriteLine($"Error on sending emmc read command, response: {CInt(ack):x}, status: {res:x}")
                    Return False
                End If
                daconfig.readsize = daconfig.flashsize
            End If
            Return True
        End Function


        Public Function read_reg32(addr As Integer) As Integer
            If winUsb.writemtk(Cmd.READ_REG32_CMD) Then
                winUsb.writemtk(BitConverter.GetBytes(addr))
                Dim value = BitConverter.ToInt32(winUsb.readmtk(4), 0)
                Dim ack As Byte() = winUsb.readmtk(1)
                If ack.SequenceEqual(Rsp.ACK) Then
                    Return value
                End If
            End If
            Return 0
        End Function
        Public Function write_reg32(addr As Integer, data As Integer) As Boolean
            winUsb.writemtk(Cmd.WRITE_REG32_CMD)
            winUsb.writemtk(BitConverter.GetBytes(addr))
            winUsb.writemtk(BitConverter.GetBytes(data))
            Dim ack As Byte() = winUsb.readmtk(1)
            If ack.SequenceEqual(Rsp.ACK) Then
                Return True
            End If
            Return False
        End Function
        Public Function custom_write(addr As Integer, data As Byte()) As Boolean
            Return writemem(addr, data)
        End Function
        Public Function writemem(addr As Integer, data As Byte()) As Boolean
            For i = 0 To data.Length - 1 Step 4
                Dim value = data.Skip(i).Take(4).Concat((New Byte(4 - (data.Length - i) - 1) {})).ToArray()
                write_register(addr + i, New List(Of Integer) From {
                    BitConverter.ToInt32(value, 0)
                })
            Next
            Return True
        End Function

        Public Function readmem(addr As Integer, dwords As Integer) As List(Of Integer)
            Dim res As List(Of Integer) = New List(Of Integer)()
            For pos = 0 To dwords - 1
                Dim data = read_reg32(addr + pos * 4)
                If data = 0 Then
                    Return Nothing
                End If
                If dwords = 1 Then
                    Return New List(Of Integer) From {
                        data
                    }
                End If
                res.Add(data)
            Next
            Return res
        End Function
        Public Function write_register(addr As Integer, dwords As List(Of Integer)) As Boolean
            If dwords.Count = 1 Then
                dwords = New List(Of Integer)() From {
                    dwords(0)
                }
            End If
            Dim pos = 0
            If dwords.Count < &H20 Then
                For Each Vals In dwords
                    If Not write_reg32(addr + pos, Vals) Then
                        Return False
                    End If
                    pos += 4
                Next
            Else
                Dim dat = New Byte(dwords.Count * 4 - 1) {}
                For i = 0 To dwords.Count - 1
                    Dim bytes = BitConverter.GetBytes(dwords(i))
                    Array.Copy(bytes, 0, dat, i * 4, bytes.Length)
                Next
                custom_write(addr, dat)
            End If
            Return True
        End Function

        Public Function cryptosetup() As hwcrypto 'my baby
            Dim setup = New CryptoSetup With {
                .hwcode = CInt(config.hwcode),
                .dxcc_base = CInt(config.chipconfig.dxcc_base),
                .gcpu_base = CInt(config.chipconfig.gcpu_base),
                .da_payload_addr = CInt(config.chipconfig.da_payload_addr),
                .sej_base = CInt(config.chipconfig.sej_base),
                .read32 = AddressOf readmem,
                .write32 = AddressOf write_register,
                .writemem = AddressOf writemem
            }
            Return New hwcrypto(setup)
        End Function
        Public Function seccfg(seccfg_data As Byte(), lockunlock As String) As (Boolean, Byte())
            Dim hwc = cryptosetup()
            Dim ret As Boolean = Nothing, writedata As Byte() = Nothing
            If seccfg_data.Take(&HC).SequenceEqual(Encoding.ASCII.GetBytes("AND_SECCFG_v")) Then
                Dim sc_org = New seccfgV3(hwc)
                If Not sc_org.parse(seccfg_data) Then
                    RichLog.RichLogs("Failed", Color.Red, True, True)
                    RichLog.RichLogs($" DEVICES ALREADY: ", Color.Black)
                    RichLog.RichLogs("UNLOCK", Color.FromArgb(255, 160, 0), False, True)
                    Return (False, Nothing)
                End If
                Dim Dataunlock = sc_org.create(lockunlock)
                ret = Dataunlock.Item1
                writedata = Dataunlock.Item2
                If ret Then
                    Return (True, writedata)
                Else
                    Return (False, writedata)
                End If
            ElseIf seccfg_data.Take(4).SequenceEqual(Encoding.ASCII.GetBytes("MMMM")) Then
                Dim sc_org = New seccfgV4(hwc)
                If Not sc_org.parse(seccfg_data) Then
                    RichLog.RichLogs("Failed", Color.Red, True, True)
                    RichLog.RichLogs($" DEVICES ALREADY: ", Color.Black)
                    RichLog.RichLogs("UNLOCK", Color.FromArgb(255, 160, 0), False, True)
                    Return (False, Nothing)
                End If
                Dim Dataunlock = sc_org.create(lockunlock)
                ret = Dataunlock.Item1
                writedata = Dataunlock.Item2
                If ret Then
                    Return (True, writedata)
                Else
                    Return (False, writedata)
                End If
            Else
                RichLog.RichLogs("Failed", Color.Red, True, True)
            End If
            Return (False, Nothing)
        End Function
    End Class

End Namespace

