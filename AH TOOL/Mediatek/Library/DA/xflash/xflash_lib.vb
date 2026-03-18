Imports System.IO
Imports System.Runtime.InteropServices
Imports System.Runtime.InteropServices.ComTypes
Imports System.Text
Imports adblib
Imports AH_Tools.AH_Tools.advanced
Imports AH_Tools.AH_Tools.Mediatek.config
Imports AH_Tools.AH_Tools.Mediatek.library.DA.xflash.extension
Imports AH_Tools.AH_Tools.Qualcomm.libary
Imports AH_Tools.AH_Tools.usb
Imports AH_Tools.ColokToolUI
Imports DevExpress.Office
Imports DevExpress.XtraEditors
Imports Newtonsoft.Json

Namespace AH_Tools.Mediatek.library.DA.xflash
#Region "exstention"
    Public Class EmmcInfo
        Public type As Long = 1
        Public block_size As Long = &H200
        Public boot1_size As Long = 0
        Public boot2_size As Long = 0
        Public rpmb_size As Long = 0
        Public gp1_size As Long = 0
        Public gp2_size As Long = 0
        Public gp3_size As Long = 0
        Public gp4_size As Long = 0
        Public user_size As Long = 0
        Public cid(-1) As Byte
        Public fwver As Long = 0
        Public lftime(-1) As Byte
        Public slc(-1) As Byte
        Public mlc(-1) As Byte
        Public vid(-1) As Byte
    End Class
    Public Class UfsInfo
        Public type As Integer = 1
        Public block_size As Long = 0
        Public lu0_size As Long = 0
        Public lu1_size As Long = 0
        Public lu2_size As Long = 0
        Public cid(-1) As Byte
        Public fwver(-1) As Byte
        Public serial(-1) As Byte
    End Class
    Public Class NandInfo
        Public type As Integer = 1
        Public page_size As Integer = 0
        Public block_size As Integer = &H200
        Public spare_size As Integer = 0
        Public total_size As Long = 0
        Public available_size As Long = 0
        Public nand_bmt_exist As Byte = 0
        Public nand_id(-1) As Byte
    End Class
    Public Class NorInfo
        Public type As Integer = 1
        Public page_size As Integer = 0
        Public available_size As Long = 0
    End Class
    Public Class Chipid
        Public hw_code As Integer = 0
        Public hw_sub_code As Integer = 0
        Public hw_version As Integer = 0
        Public sw_version As Integer = 0
        Public chip_evolution As Integer = 0
    End Class
    Public Class Packetlen
        Public write_packet_length As Long = 0
        Public read_packet_length As Long = 0
    End Class
    Public Class NandExtension
        Public cellusage As Integer = 0 ' uni=0, multi=1
        Public addr_type As Integer = 0 ' logical=0, physical=1, physical_pmt=2
        Public bin_type As Integer = 0 ' raw=0, ubi_img=1, ftl_img=2
        Public operation_type As Integer = 0 ' operation_type -> spare=0,page=1,page_ecc=2,page_spare_ecc=3,verify=4,page_spare_norandom,page_fdm
        Public sys_slc_percent As Integer = 0
        Public usr_slc_percent As Integer = 0
        Public phy_max_size As Integer = 0
    End Class
#End Region
    Public Class xflash_lib
        Public mtk As mtk_class
        Public daconfig As daconfig
        Public config As mtk_config
        Public xft As XFlashExt
        Public partition As partition
        Private thread As Thread_Handelmtk
        Public Sub New(ByVal thread As Thread_Handelmtk, ByVal mtk As mtk_class, ByVal daconfig As daconfig)
            Me.mtk = mtk
            Me.thread = thread
            Me.daconfig = daconfig
            Me.config = mtk.config
            xft = New XFlashExt(mtk, Me)
            partition = New partition(mtk, AddressOf read_gpt, AddressOf read_pmt)
        End Sub
        Public Function read_pmt(Optional ByVal arg1 As Boolean = False, Optional ByVal arg2 As String = "user") As (Byte(), List(Of Partf))
            Return partition.get_pmt(arg1, arg2)
        End Function
        Public emmc As EmmcInfo
        Public ufs As UfsInfo
        Public nor As NorInfo
        Public nand As NandInfo
        Public chipid As Chipid
        Public sram As RamInfo
        Public dram As RamInfo
        Public randomid() As Byte
        Public daversion() As Byte
        Public plen As Packetlen
        Public patch As Boolean = False
        Public plbypass As Boolean = False

        Public Function read_gpt(ByVal addr As Long, ByVal length As Long, ByVal parttype As Object, Optional ByVal display As Boolean = False) As Byte()
            Dim storage? As Integer = Nothing
            Dim partinfo = getstorage(parttype, length)
            If partinfo.Item2 = Nothing Then
                Return New Byte() {}
            End If
            Dim xnx = partinfo
            storage = xnx.Item1
            parttype = xnx.Item2
            length = xnx.Item3
            plen = get_packet_length()
            If plen Is Nothing Then
                Return New Byte() {}
            End If
            If Not cmd_read_data(addr, length, CInt(storage), DirectCast(parttype, Integer)) Then
                Return New Byte() {}
            End If
            Dim bytesread = 0
            Dim bytetoread = length
            Dim data = New Byte(length - 1) {}
            Do While bytetoread > 0
                Dim tmp = xread()
                tmp.CopyTo(data, bytesread)
                bytetoread -= tmp.Length
                bytesread += tmp.Length
                If ack() <> 0 Then
                    Exit Do
                End If
            Loop
            If data.Length = length Then
                Return data
            Else
                Return New Byte() {}
            End If
        End Function
        Public Function format_vivo(partname As String, data As Byte())
            Try
                winUsb.writemtk(New Byte() {&HEF, &HEE, &HEE, &HFE, &H1, &H0, &H0, &H0, &H4, &H0, &H0, &H0}) ' custom cmd format
                winUsb.writemtk(New Byte() {&H0, &H0, &H0, &H0}) ' device control
                winUsb.readmtk(16)
                Dim length As Long = &H0, offset As Long = &H0
                Dim chunk As Long = &H100, sizes As Long = &H148
                Dim fs As Stream
                If data IsNot Nothing Then
                    length = data.Length
                    fs = New MemoryStream(data)
                Else
                    Return False
                End If
                Using fs
                    fs.Seek(offset, SeekOrigin.Begin)
                    Dim Stopwatch = New Stopwatch()
                    Stopwatch.Start()
                    Do
                        If offset >= length Then Exit Do
                        winUsb.writemtk(New Byte() {&HEF, &HEE, &HEE, &HFE, &H1, &H0, &H0, &H0, &H4, &H0, &H0, &H0}) ' custom cmd format
                        winUsb.writemtk(New Byte() {&H9, &H0, &H1, &H0}) ' device control
                        winUsb.readmtk(16)
                        winUsb.writemtk(New Byte() {&HEF, &HEE, &HEE, &HFE, &H1, &H0, &H0, &H0, &H4, &H0, &H0, &H0}) ' custom cmd format
                        winUsb.writemtk(New Byte() {&HD, &H0, &H2, &H0}) ' custom cmd format
                        winUsb.readmtk(16)
                        winUsb.writemtk(New Byte() {&HEF, &HEE, &HEE, &HFE, &H1, &H0, &H0, &H0, &H48, &H1, &H0, &H0}) ' sign cmd format
                        Dim block As Byte() = New Byte(sizes - 1) {}
                        block(0) = CByte(offset And &HFF)
                        block(1) = CByte((offset >> 8) And &HFF)
                        block(2) = CByte((offset >> 16) And &HFF)
                        block(3) = CByte((offset >> 24) And &HFF)
                        For i As Integer = 4 To 7
                            block(i) = &H0
                        Next
                        Dim part_name As Byte() = Encoding.ASCII.GetBytes(partname)
                        Array.Copy(part_name, 0, block, 8, part_name.Length)
                        Dim dsize As Integer = Math.Min(chunk, length - offset)
                        Dim data2 As Byte() = New Byte(dsize - 1) {}
                        fs.Read(data2, 0, data2.Length)
                        Array.Copy(data2, 0, block, sizes - chunk, data2.Length)
                        If dsize < chunk Then
                            Dim rest As Long = chunk - dsize
                            data2 = New Byte(rest - 1) {}
                            Array.Copy(data2, 0, block, 8 + part_name.Length + rest, data2.Length)
                        End If
                        winUsb.writemtk(block)
                        winUsb.readmtk(16)
                        offset += dsize
                        ProcessBar1(offset, length)
                    Loop
                End Using
                Return True
            Catch ex As Exception
                Console.Write(ex.ToString())
            End Try
            Return False
        End Function
        Public Function format_flash(ByVal addr As Long, ByVal length As Long, Optional ByVal parttype As Object = Nothing) As Boolean
            Dim storage? As Integer = Nothing
            Dim part_info = getstorage(parttype, length)
            If part_info.Item2 = Nothing Then
                Return False
            End If
            Dim xnx = part_info
            storage = xnx.Item1
            parttype = xnx.Item2
            length = xnx.Item3
            If Not cmd_format_data(addr, length, CInt(storage), DirectCast(parttype, Integer)) Then
                Return False
            End If
            Dim status As Integer = Me.Status()
            Do While status = &H40040004
                System.Threading.Thread.Sleep(Me.Status() \ 1000)
                status = ack()
            Loop
            If status = &H40040005 Then
                Return True
            End If
            Return False
        End Function
        Private Function cmd_write_name(ByVal length As Long, ByVal filename As String) As Boolean
            If Not xsend(Cmd.DOWNLOAD) Then
                Return False
            End If
            If Status() <> 0 Then
                Return False
            End If
            Dim dparam = New List(Of Byte()) From {Encoding.UTF8.GetBytes(filename), BitConverter.GetBytes(length)}
            If Not send_param(dparam) Then
                Return False
            End If
            Return True
        End Function
        Private Function get_packet_length() As Packetlen
            Dim resp() As Byte = send_devctrl(Cmd.GET_PACKET_LENGTH) ' 07000400
            If resp.Length > 0 AndAlso Status() = 0 Then
                plen = New Packetlen With {
                    .write_packet_length = BitConverter.ToUInt32(resp, 0),
                    .read_packet_length = BitConverter.ToUInt32(resp, 4)
                }
                Return plen
            Else
                Return Nothing
            End If
        End Function
        Private Function cmd_write_names(ByVal length As Long, ByVal filename As String) As Boolean
            If Not xsend(Cmd.DOWNLOAD) Then
                Return False
            End If
            Dim status = winUsb.readmtk(16).BytesToString()
            If status.Substring(status.Length - 8) <> "00000000" Then
                Return False
            End If
            Dim data = Encoding.UTF8.GetBytes(filename)
            Dim sparam = BitConverter.GetBytes(Cmd.MAGIC).Concat(BitConverter.GetBytes(CInt(&H1))).Concat(BitConverter.GetBytes(data.Length)).ToArray()
            If Not winUsb.writemtk(sparam) Then
                Return False
            End If
            If Not winUsb.writemtk(data) Then
                Return False
            End If
            data = BitConverter.GetBytes(length)
            sparam = BitConverter.GetBytes(Cmd.MAGIC).Concat(BitConverter.GetBytes(CInt(&H1))).Concat(BitConverter.GetBytes(data.Length)).ToArray()
            If Not winUsb.writemtk(sparam) Then
                Return False
            End If
            If Not winUsb.writemtk(data) Then
                Return False
            End If
            status = winUsb.readmtk(16).BytesToString()
            If status.Substring(status.Length - 8) <> "00000000" Then
                Return False
            End If
            Return True

        End Function
        Public Function FlashDownload(ByVal addr As Long, ByVal length As Long, ByVal filename As String, ByVal filepath As Object, Optional ByVal parttype As Object = Nothing) As Boolean
            Dim stream As Stream = Nothing
            Dim tempVar As Boolean = TypeOf filepath Is String
            Dim str As String = If(tempVar, DirectCast(filepath, String), Nothing)
            If tempVar Then
                stream = New FileStream(str, FileMode.Open)
                length = (New FileInfo(str)).Length
            Else
                Dim tempVar2 As Boolean = TypeOf filepath Is Byte()
                Dim bytes() As Byte = If(tempVar2, DirectCast(filepath, Byte()), Nothing)
                If tempVar2 Then
                    stream = New MemoryStream(bytes)
                    length = bytes.Length
                End If
            End If
            stream.Seek(0, SeekOrigin.Begin)
            Dim storage? As Integer = Nothing
            Dim part_info = getstorage(parttype, length)
            If part_info.Item2 = Nothing Then
                stream.Close()
                Return False
            End If
            Dim xnx = part_info
            storage = xnx.Item1
            parttype = xnx.Item2
            length = xnx.Item3
            plen = get_packet_length()
            If plen Is Nothing Then
                stream.Close()
                Return False
            End If
            If cmd_write_name(length, filename) Then
                Dim bytestowrite = length
                Dim write_packet_size = plen.write_packet_length
                If bytestowrite <= write_packet_size Then
                    write_packet_size = bytestowrite
                End If
                Using stream
                    Dim pos As Long = 0
                    Do While bytestowrite > 0
                        If bytestowrite = pos Then
                            Exit Do
                        End If
                        If (bytestowrite - pos) < write_packet_size Then
                            write_packet_size = bytestowrite - pos
                            Dim buffer(write_packet_size - 1) As Byte
                            stream.Read(buffer, 0, CInt(write_packet_size))
                            Dim checksum = CUShort(buffer.Sum(Function(b) b) And &HFFFF)
                            Dim param() As Byte = BitConverter.GetBytes(&H0)
                            If Not winUsb.writemtk(BitConverter.GetBytes(Cmd.MAGIC).Concat(BitConverter.GetBytes(&H1)).Concat(BitConverter.GetBytes(param.Length)).ToArray()) Then
                                Return False
                            End If
                            If Not winUsb.writemtk(param) Then
                                Return False
                            End If
                            param = BitConverter.GetBytes(CInt(checksum))
                            If Not winUsb.writemtk(BitConverter.GetBytes(Cmd.MAGIC).Concat(BitConverter.GetBytes(&H1)).Concat(BitConverter.GetBytes(param.Length)).ToArray()) Then
                                Return False
                            End If
                            If Not winUsb.writemtk(param) Then
                                Return False
                            End If
                            If Not winUsb.writemtk(BitConverter.GetBytes(Cmd.MAGIC).Concat(BitConverter.GetBytes(&H1)).Concat(BitConverter.GetBytes(CInt(write_packet_size))).ToArray()) Then
                                Return False
                            End If
                            If Not winUsb.writemtk(buffer) Then
                                Return False
                            End If
                            pos += buffer.Length
                            ProcessBar1(pos, bytestowrite)
                            ProcessLog("Writing Block " & Passhex($"{pos:x}"))
                            Dim res As UInteger = CUInt(Status())
                            If res = &HC0010001UI Then
                                Continue Do
                            ElseIf res = &H0 Then
                                Continue Do
                            Else
                                Return False
                            End If
                        Else
                            Dim buffer(write_packet_size - 1) As Byte
                            stream.Read(buffer, 0, CInt(write_packet_size))
                            Dim checksum = CUShort(buffer.Sum(Function(b) b) And &HFFFF)
                            Dim param() As Byte = BitConverter.GetBytes(&H0)
                            Dim suram() As Byte = BitConverter.GetBytes(Cmd.MAGIC).Concat(BitConverter.GetBytes(&H1)).Concat(BitConverter.GetBytes(param.Length)).ToArray()
                            If Not winUsb.writemtk(suram) Then
                                Return False
                            End If
                            If Not winUsb.writemtk(param) Then
                                Return False
                            End If
                            param = BitConverter.GetBytes(CInt(checksum))
                            suram = BitConverter.GetBytes(Cmd.MAGIC).Concat(BitConverter.GetBytes(&H1)).Concat(BitConverter.GetBytes(param.Length)).ToArray()
                            If Not winUsb.writemtk(suram) Then
                                Return False
                            End If
                            If Not winUsb.writemtk(param) Then
                                Return False
                            End If
                            suram = BitConverter.GetBytes(Cmd.MAGIC).Concat(BitConverter.GetBytes(&H1)).Concat(BitConverter.GetBytes(CInt(write_packet_size))).ToArray()
                            If Not winUsb.writemtk(suram) Then
                                Return False
                            End If
                            If Not winUsb.writemtk(buffer) Then
                                Return False
                            End If
                            pos += buffer.Length
                            ProcessBar1(pos, bytestowrite)
                            ProcessLog("Writing Block " & Passhex($"{pos:x}"))
                            Dim res As UInteger = CUInt(Status())
                            If res = &HC0010001UI Then
                                Continue Do
                            ElseIf res = &H0 Then
                                Continue Do
                            Else
                                Return False
                            End If
                        End If
                    Loop
                    stream.Close()
                    Dim resp As UInteger = CUInt(Status())
                    If resp = &HC0010001UI Or resp = &H0 Then
                        send_devctrl(Cmd.CC_OPTIONAL_DOWNLOAD_ACT)
                        ProcessBar1(bytestowrite, bytestowrite)
                        Return True
                    End If
                End Using
            End If
            Return False
        End Function
        Public Function read_partition(ByVal addr As Long, ByVal length As Long, Optional ByVal filenam As String = "", Optional ByVal destination As String = "", Optional ByVal parttype As Object = Nothing) As Boolean
            Dim storage? As Integer = Nothing
            Dim part_info = getstorage(parttype, length)
            If part_info.Item2 = Nothing Then
                Return False
            End If
            Dim xnx = part_info
            storage = xnx.Item1
            parttype = xnx.Item2
            length = xnx.Item3
            If Not cmd_read_data(addr, length, CInt(storage), DirectCast(parttype, Integer)) Then
                Return False
            End If
            Dim stream = New FileStream(destination, FileMode.Append, FileAccess.Write)
            Using stream
                Dim bytesread As Integer = 0
                Dim bytestoread = length
                Do While bytestoread > 0
                    Dim async = winUsb.readmtk(12)
                    If &HC = async.Length Then
                        Dim magic = BitConverter.ToUInt32(async, 0) = &HFEEEEEEFUI
                        Dim datatype = BitConverter.ToInt32(async, 4) = &H1
                        If magic AndAlso datatype Then
                            Dim lengh = BitConverter.ToInt32(async, 8)
                            Dim tmp = winUsb.readmtk(lengh)
                            If lengh > 4 Then
                                stream.Write(tmp, 0, tmp.Length)
                                winUsb.writemtk(BitConverter.GetBytes(Cmd.MAGIC).Concat(BitConverter.GetBytes(&H1)).Concat(BitConverter.GetBytes(&H4)).ToArray())
                                winUsb.writemtk(BitConverter.GetBytes(&H0))
                                bytesread += tmp.Length
                                bytestoread -= tmp.Length
                                ProcessBar1(bytesread, length)
                                ProcessLog("Reading Block " & Passhex($"{bytesread:x}"))
                            ElseIf lengh = 4 AndAlso BitConverter.ToUInt32(tmp, 0) <> &H0 Then
                                Exit Do
                            End If
                        End If
                    End If
                Loop
                stream.Dispose()
                Return True
                Dim sync = xread()
                If sync.status() = &H0 Then
                    Return True
                End If
                Return False
            End Using
        End Function
        Public Function read_byte_name(ByVal addr As Long, ByVal length As Long, Optional ByVal parttype As Object = Nothing) As Byte()
            Dim storage? As Integer = Nothing
            Dim part_info = getstorage(parttype, length)
            If part_info.Item2 = Nothing Then
                Return New Byte() {}
            End If
            Dim xnx = part_info
            storage = xnx.Item1
            parttype = xnx.Item2
            length = xnx.Item3
            If Not cmd_read_data(addr, length, CInt(storage), DirectCast(parttype, Integer)) Then
                Return New Byte() {}
            End If
            Dim bytesread As Integer = 0
            Dim bytestoread = length
            Dim data = New Byte(length - 1) {}
            Do While bytestoread > 0
                Dim async = winUsb.readmtk(12)
                If &HC = async.Length Then
                    Dim magic = BitConverter.ToUInt32(async, 0) = &HFEEEEEEFUI
                    Dim datatype = BitConverter.ToInt32(async, 4) = &H1
                    If magic AndAlso datatype Then
                        Dim lengh = BitConverter.ToInt32(async, 8)
                        Dim tmp = winUsb.readmtk(lengh)
                        If lengh > 4 Then
                            Array.Copy(tmp, 0, data, bytesread, tmp.Length)
                            winUsb.writemtk(BitConverter.GetBytes(Cmd.MAGIC).Concat(BitConverter.GetBytes(&H1)).Concat(BitConverter.GetBytes(&H4)).ToArray())
                            winUsb.writemtk(BitConverter.GetBytes(&H0))
                            bytesread += tmp.Length
                            bytestoread -= tmp.Length
                            ProcessBar1(bytesread, length)
                            ProcessLog("Reading Block " & Passhex($"{bytesread:x}"))
                        ElseIf lengh = 4 AndAlso BitConverter.ToUInt32(tmp, 0) <> &H0 Then
                            Exit Do
                        End If
                    End If
                End If
            Loop
            Dim sync = xread()
            If sync.status() = &H0 Then
                Return data
            Else
                Return New Byte() {}
            End If
        End Function
        Private Function cmd_read_data(ByVal addr As Long, ByVal length As Long, ByVal storage As Integer, ByVal parttype As Integer) As Boolean
            If Not xsend(Cmd.READ_DATA) Then
                Return False
            End If
            If Status() <> 0 Then
                Return False
            End If
            Dim ne As New NandExtension()
            Dim param() As Byte = BitConverter.GetBytes(storage).Concat(BitConverter.GetBytes(parttype)).Concat(BitConverter.GetBytes(addr)).Concat(BitConverter.GetBytes(length)).ToArray()
            param = param.Concat(BitConverter.GetBytes(ne.cellusage)).Concat(BitConverter.GetBytes(ne.addr_type)).Concat(BitConverter.GetBytes(ne.bin_type)).Concat(BitConverter.GetBytes(ne.operation_type)).Concat(BitConverter.GetBytes(ne.sys_slc_percent)).Concat(BitConverter.GetBytes(ne.usr_slc_percent)).Concat(BitConverter.GetBytes(ne.phy_max_size)).Concat(BitConverter.GetBytes(&H0)).ToArray()
            send_param(param)
            If Status() <> 0 Then
                Return False
            End If
            Return True
        End Function
        Private Function cmd_wtite_vivo() As Boolean

        End Function
        Private Function cmd_format_data(ByVal addr As Long, ByVal length As Long, ByVal storage As Integer, ByVal parttype As Integer) As Boolean
            If Not xsend(Cmd.FORMAT) Then
                Return False
            End If
            If Status() <> 0 Then
                Return False
            End If
            Dim ne As New NandExtension()
            Dim param() As Byte = BitConverter.GetBytes(storage).Concat(BitConverter.GetBytes(parttype)).Concat(BitConverter.GetBytes(addr)).Concat(BitConverter.GetBytes(length)).ToArray()
            param = param.Concat(BitConverter.GetBytes(ne.cellusage)).Concat(BitConverter.GetBytes(ne.addr_type)).Concat(BitConverter.GetBytes(ne.bin_type)).Concat(BitConverter.GetBytes(ne.operation_type)).Concat(BitConverter.GetBytes(ne.sys_slc_percent)).Concat(BitConverter.GetBytes(ne.usr_slc_percent)).Concat(BitConverter.GetBytes(ne.phy_max_size)).Concat(BitConverter.GetBytes(&H0)).ToArray()
            If Not send_param(param) Then
                Return False
            End If
            Return True
        End Function
        Public Function ack(Optional ByVal rstatus As Boolean = True) As Integer
            Try
                Dim tmp() As Byte = BitConverter.GetBytes(Cmd.MAGIC).Concat(BitConverter.GetBytes(CInt(DataType.DT_PROTOCOL_FLOW)).Concat(BitConverter.GetBytes(4))).ToArray()
                Dim data() As Byte = BitConverter.GetBytes(&H0)
                winUsb.writemtk(tmp)
                winUsb.writemtk(data)
                Dim status As Integer = -1
                If rstatus Then
                    status = Me.Status()
                Else
                    status = 1
                End If
                Return status
            Catch e1 As Exception
                Return -1
            End Try
        End Function
        Public Function upload_da_preloader_auth(da_select As String, ByVal Plmode As String) As Boolean
            Dim m = 1
            If da_select = "AUTH_PRELOADER_V3" Then
                m = 2
            End If
            If da_select = "AUTH_PRELOADER_V2" Then
                m = 2
            End If
            If Not upload_da1_preloader_auth(m) Then
                RichLogs("Failed", Color.Red, False, True)
                Return False
            End If
            If mtk.config.is_brom Then
                set_reset_key(&H68)
                set_checksum_level(&H0)
                Dim connagent = get_connection_agent()
                If Plmode = 1 Then
                    ProcessLog("Reading preloader...")
                    RichLogs("Reading preloader...", Color.White)
                    Dim result = daconfig.m_extract_loader(thread.preloaderemi)
                    thread.emi_name = result.Item1
                    thread.preloadata = daconfig.extract_emi(thread.preloaderemi)
                ElseIf Plmode = 2 Then
                    ProcessLog("Reading preloader...")
                    RichLogs("Reading preloader...", Color.White)
                    Dim result = daconfig.m_extract_loader(thread.preloaderemi)
                    thread.emi_name = result.Item1
                    thread.preloadata = daconfig.extract_emi(thread.preloaderemi)
                ElseIf Plmode = 3 Then
                    ProcessLog("Downloading preloader...")
                    RichLogs("Downloading preloader...", Color.White)
                    thread.preloaderemi = User_Services.programsdata(User_List.Brand, User_List.Devices + " " + User_List.Model, "preloader.bin")
                    If thread.preloaderemi Is Nothing Then
                        RichLogs("Failed", Color.Red, True, True)
                        Return False
                    End If
                    Dim result = daconfig.m_extract_loader(thread.preloaderemi)
                    thread.emi_name = result.Item1
                    thread.preloadata = daconfig.extract_emi(thread.preloaderemi)
                End If
                RichLogs("OK", Color.GreenYellow, True, True)
                ProcessLog("Initiating EXT RAM...")
                RichLogs("Initiating EXT RAM...", Color.White)
                If daconfig.emi IsNot Nothing Then
                    If send_emi(daconfig.emi) Then
                        RichLogs("OK", Color.GreenYellow, True, True)
                    Else
                        RichLogs("Failed", Color.Red, True, True)
                        Return False
                    End If
                Else
                    RichLogs("Failed", Color.Red, True, True)
                    Return False
                End If
                ProcessLog("Sending 2nd DA...")
                RichLogs("Sending 2nd DA...", Color.White)
                If Not boot_to(daconfig.da_loader.region(2).m_start_addr, daconfig.da2) Then
                    RichLogs("Failed", Color.Red, True, True)
                    Return False
                End If
                RichLogs("OK", Color.GreenYellow, True, True)
                patch = True
            Else
                ProcessLog("Sending 2nd DA...")
                RichLogs("Sending 2nd DA...", Color.White)
                If da_select = "AUTH_PRELOADER_V1" Then
                    do2rdDA(DirectCast(config.hwcode, Integer), User_List.Brand)
                    If Not boot_to(daconfig.da_loader.region(2).m_start_addr, daconfig.da2) Then
                        RichLogs("Failed", Color.Red, True, True)
                        Return False
                    End If
                    RichLogs("OK", Color.GreenYellow, True, True)
                    patch = True
                Else
                    If da_select = "AUTH_PRELOADER_V3" Then
                        If Not boot_to(&H40000000, daconfig.da2) Then
                            RichLogs("Failed", Color.Red, True, True)
                            Return False
                        End If
                        RichLogs("OK", Color.GreenYellow, True, True)
                        RichLogs("Sending 3rd DA...", Color.White)
                        If Not boot_tov3(&H241E12, daconfig.da3) Then
                            RichLogs("Failed", Color.Red, True, True)
                            Return False
                        End If
                        RichLogs("OK", Color.GreenYellow, True, True)
                        Return reinit(True)
                    Else
                        If da_select = "AUTH_PRELOADER_V5_SEC2025" Then
                            If Not boot_to(daconfig.da_loader.region(2).m_start_addr, daconfig.da2) Then
                                RichLogs("Failed", Color.Red, True, True)
                                Return False
                            End If
                            RichLogs("OK", Color.GreenYellow, True, True)
                            Return reinit(True)
                        Else
                            If da_select = "AUTH_PRELOADER_TYPE_1" Then
                                do2rdDA(DirectCast(config.hwcode, Integer), User_List.Brand)
                                If Not boot_to(daconfig.da_loader.region(2).m_start_addr, daconfig.da2) Then
                                    RichLogs("Failed", Color.Red, True, True)
                                    Return False
                                End If
                                RichLogs("OK", Color.GreenYellow, True, True)
                                patch = True
                            ElseIf da_select = "AUTH_PRELOADER_TYPE_2" Then
                                do2rdDA(DirectCast(config.hwcode, Integer), User_List.Brand)
                                If Not boot_to(daconfig.da_loader.region(2).m_start_addr, daconfig.da2) Then
                                    RichLogs("Failed", Color.Red, True, True)
                                    Return False
                                End If
                                RichLogs("OK", Color.GreenYellow, True, True)
                                patch = True
                            Else
                                If da_select = "AUTH_PRELOADER_V2" Then
                                    Enable_v2(DirectCast(config.hwcode, Integer), User_List.Brand)
                                    If Not boot_to(&H40000000, daconfig.da2) Then
                                        RichLogs("Failed", Color.Red, True, True)
                                        Return False
                                    End If
                                    RichLogs("OK", Color.GreenYellow, True, True)
                                    patch = True
                                Else
                                    If Not boot_to(daconfig.da_loader.region(2).m_start_addr, daconfig.da2) Then
                                        RichLogs("Failed", Color.Red, True, True)
                                        Return False
                                    End If
                                    RichLogs("OK", Color.GreenYellow, True, True)
                                    patch = True
                                End If
                            End If
                        End If
                    End If
                End If
            End If
            If Not mtk.config.is_brom AndAlso config.target_config("sla") Then
                Dim sla_key() As Byte = Nothing
                Dim sla_signature(255) As Byte
                Dim status = get_sla_status()
                If plbypass = True Then
                    ProcessLog("Authorizing SLA...")
                    RichLogs($"Authorizing SLA...", Color.White)
                    sla_key = get_dev_token()
                    sla_signature = "2BB96A8F9CDC4FC3F870C4DFF7DED0C6E6CD4BCA3666CADDD4F585B3FE497941AE049DBFBCFB36267D7E0D3E6E491D5B070E6756E9C1439D637F92F41385583AF36B0A879097037BF3F1431A82E8639D695C89386034DB01D650A7D0215B7E1A3CCECE1EB3185C806B0935A0B964805C86B1AAF3C1C739EA73F9A6D8C55812270A1B550CF8BBF4A6F2C540DBCA6B965B4EA0DE1BBD3DDB19E270AD151381331D8CB761FF3127B4ABC9AF0014A45201739EEAC9C6ADFBC0A7842E13938907967ACBCDC1CCFD9B6CD99B78AE4C73AB8E0CA15E1A086020BB4C9B5B76AF891FD4BE0FA7F0655868D699C04350668226364D444BAAA1710CCADF3725BFADB0F54BA6".HexToBytes()
                    If set_remote_sec_policy(sla_signature) Then
                        RichLogs("OK", Color.GreenYellow, True, True)
                    Else
                        RichLogs("Failed", Color.Red, True, True)
                    End If
                End If
            End If
            If Main.Menu_Mtk.CK_DAX.Checked Then
                If patch = True Then
                    ProcessLog("Sending DA Extention...")
                    RichLogs("Sending DA Extention...", Color.White)
                    daconfig.da3 = xft.patch()
                    If daconfig.da3 Is Nothing Then
                        RichLogs("Failed", Color.Red, True, True)
                        Return False
                    End If
                    If Not boot_to(&H68000000, daconfig.da3) Then
                        RichLogs("Failed", Color.Red, True, True)
                        Return False
                    End If
                    Dim ret = send_devctrl(XCmd.CUSTOM_ACK)
                    If BitConverter.ToUInt32(ret, 0) <> &HA1A2A3A4UI Then
                        RichLogs("Failed", Color.Red, True, True)
                        Return False
                    End If
                    If Status() <> &H0 Then
                        RichLogs("Failed", Color.Red, True, True)
                        Return False
                    End If
                    RichLogs("OK", Color.GreenYellow, True, True)
                End If
            End If
            Return reinit(True)
        End Function
        Public Function Enable_v2(hwcodes As Integer, ByVal brand As String) As Boolean
            Dim addr As UInteger = 0
            Dim daData As Byte() = Nothing
            Select Case hwcodes
                Case &H766 ' mt6765
                    If brand = "VIVO" Then
                        addr = &H22B234
                        daData = StringToByteArray("A762C73355ABC5D980F3D2C8BCF916580AB0DA166B0D70C4600BF35C88E44BFE")
                    End If
                    If brand = "OPPO" Then
                        addr = &H22B274
                        daData = StringToByteArray("301150DF6FEAEB9F2B034C602CE6C57A550C0B3B2A26A45965954CB05BB1FC94")
                    End If
                    If brand = "REALME" Then
                        addr = &H22B274
                        daData = StringToByteArray("301150DF6FEAEB9F2B034C602CE6C57A550C0B3B2A26A45965954CB05BB1FC94")
                    End If
                    If brand = "ONE PLUS" Then
                        addr = &H22B274
                        daData = StringToByteArray("301150DF6FEAEB9F2B034C602CE6C57A550C0B3B2A26A45965954CB05BB1FC94")
                    End If
                    If brand = "SAMSUNG" Then
                        addr = &H22AD4C
                        daData = StringToByteArray("517B6AE475162D55A31A7DEBF58EF6D0CC875473BC02E0D9725985D12E359705")
                    End If
                    If brand = "INFINIX" Then
                        addr = &H22B214
                        daData = StringToByteArray("3B35B76FE8FC175565169030A507A0C8E3B02B3ACEB2A252DC3F24E7D31D80AC")
                    End If
                    If brand = "TECNO" Then
                        addr = &H22B214
                        daData = StringToByteArray("3B35B76FE8FC175565169030A507A0C8E3B02B3ACEB2A252DC3F24E7D31D80AC")
                    End If
                    If brand = "ITEL" Then
                        addr = &H22B214
                        daData = StringToByteArray("3B35B76FE8FC175565169030A507A0C8E3B02B3ACEB2A252DC3F24E7D31D80AC")
                    End If
                Case &H707 ' mt6768
                    If brand = "VIVO" Then
                        addr = &H22DEA4
                        daData = StringToByteArray("ED18BDC79EC5B4FE1CDFF339DC576558CE5FA698D28A4E99CF41B7D294AF11E7")
                    End If
                    If brand = "OPPO" Then
                        addr = &H22DEDC
                        daData = StringToByteArray("884457B964CE88E1AA7BCB00A95EAD3DA154E4A1FE2C1D8F698F3916F93E7625")
                    End If
                    If brand = "REALME" Then
                        addr = &H22DEDC
                        daData = StringToByteArray("884457B964CE88E1AA7BCB00A95EAD3DA154E4A1FE2C1D8F698F3916F93E7625")
                    End If
                    If brand = "ONE PLUS" Then
                        addr = &H22DEDC
                        daData = StringToByteArray("884457B964CE88E1AA7BCB00A95EAD3DA154E4A1FE2C1D8F698F3916F93E7625")
                    End If
                    If brand = "INFINIX" Then
                        addr = &H22DE6C
                        daData = StringToByteArray("279B46360ABE64113071EA1CCA88D59850B6723847898D7CC2329A54C7C5E724")
                    End If
                    If brand = "TECNO" Then
                        addr = &H22DE6C
                        daData = StringToByteArray("279B46360ABE64113071EA1CCA88D59850B6723847898D7CC2329A54C7C5E724")
                    End If
                    If brand = "ITEL" Then
                        addr = &H22DE6C
                        daData = StringToByteArray("279B46360ABE64113071EA1CCA88D59850B6723847898D7CC2329A54C7C5E724")
                    End If
                Case &H717 ' mt6761
                    If brand = "VIVO" Then
                        addr = &H22AC0C
                        daData = StringToByteArray("9F5FEAC0301AD3F0277B28EFE558407436E1365869F169F7ABE14495449E386B")
                    End If
                    If brand = "INFINIX" Then
                        addr = &H22AC0C
                        daData = StringToByteArray("061317F0B64337270B64FA06B98335FFC4919DDFBA0B09C4484B5CD74F02D917")
                    End If
                    If brand = "TECNO" Then
                        addr = &H22AC0C
                        daData = StringToByteArray("061317F0B64337270B64FA06B98335FFC4919DDFBA0B09C4484B5CD74F02D917")
                    End If
                    If brand = "ITEL" Then
                        addr = &H22AC0C
                        daData = StringToByteArray("061317F0B64337270B64FA06B98335FFC4919DDFBA0B09C4484B5CD74F02D917")
                    End If
                Case &H690 ' mt6763
                    If brand = "OPPO" Then
                        addr = &H22A861
                        daData = StringToByteArray("BDA08F0275A653B4292CCA2680732CF22D6D9A65")
                    End If
                    If brand = "REALME" Then
                        addr = &H22A861
                        daData = StringToByteArray("BDA08F0275A653B4292CCA2680732CF22D6D9A65")
                    End If
                    If brand = "ONE PLUS" Then
                        addr = &H22A861
                        daData = StringToByteArray("BDA08F0275A653B4292CCA2680732CF22D6D9A65")
                    End If
                Case &H1066 ' mt6781
                    If brand = "VIVO" Then
                        addr = &H229178
                        daData = StringToByteArray("D457E8005489FB23D70BFC90FD62CB6A62CF581A17093D5197280577A684571E")
                    End If
                Case &H788 ' mt6771
                    If brand = "VIVO" Then
                        addr = &H230710
                        daData = StringToByteArray("8D2381A2AE60FC526BEA1835765EF9CCE7BBE0EA")
                    End If
                    If brand = "OPPO" Then
                        addr = &H227381
                        daData = StringToByteArray("8D2381A2AE60FC526BEA1835765EF9CCE7BBE0EA")
                    End If
                    If brand = "REALME" Then
                        addr = &H227381
                        daData = StringToByteArray("8D2381A2AE60FC526BEA1835765EF9CCE7BBE0EA")
                    End If
                    If brand = "ONE PLUS" Then
                        addr = &H227381
                        daData = StringToByteArray("8D2381A2AE60FC526BEA1835765EF9CCE7BBE0EA")
                    End If
                Case &H989 ' mt6833
                    If brand = "VIVO" Then
                        addr = &H23B5C8
                        daData = StringToByteArray("DCA3DD65BBDF5248DD9C35F59117D15B54D72299D7969EAB179950BAAD46C926")
                    End If
                Case &H996 ' mt6853
                    If brand = "OPPO" Then
                        addr = &H238DBD
                        daData = StringToByteArray("04F7C127AA4F7B521BE127F50914FE721BDE084852170D9FAEED42E902C631BE")
                    End If
                    If brand = "REALME" Then
                        addr = &H238DBD
                        daData = StringToByteArray("04F7C127AA4F7B521BE127F50914FE721BDE084852170D9FAEED42E902C631BE")
                    End If
                    If brand = "ONE PLUS" Then
                        addr = &H238DBD
                        daData = StringToByteArray("04F7C127AA4F7B521BE127F50914FE721BDE084852170D9FAEED42E902C631BE")
                    End If
                Case &H959 ' mt6877
                    If brand = "VIVO" Then
                        addr = &H24A128
                        daData = StringToByteArray("156F419F6317C5102054DEF698935227C4B46E0BF3C33B2B83870C52FA18D6F7")
                    End If
            End Select
            If addr = 0 Then
                RichLogs("Failed", Color.Red, True, True)
                RichLogs("Failed Da Address Nothing", Color.Red, True, True)
                Return False
            End If
            Dim daArg = New DaArg() With {
                    .addr = addr,
                    .len = Convert.ToUInt64(daData.Length)
                }
            Dim result = New Byte(15) {}
            Dim bf = StructToBytes(daArg, Marshal.SizeOf(daArg))
            xflashCmd(&H10008, bf, bf.Length, daData, daData.Length, result, False, True, False)
            Return True
        End Function

        Public Function do2rdDA(hwcodes As Integer, ByVal brand As String) As Boolean
            Dim addr As UInteger = 0
            Dim daData As Byte() = Nothing
            Select Case hwcodes
                Case &H766 ' mt6765
                    If brand = "VIVO" Then
                        addr = &H22B234
                    End If
                    If brand = "AUTH_PRELOADER_TYPE_1" Then
                        addr = &H22B214
                    End If
                    If brand = "AUTH_PRELOADER_TYPE_2" Then
                        addr = &H22B214
                    End If
                    If brand = "OPPO" Then
                        addr = &H22B274
                    End If
                    If brand = "SAMSUNG" Then
                        If User_List.Model = "[SM-A037F]" Then
                            addr = &H22AD4C
                        ElseIf User_List.Model = "[SM-A045F]" Then
                            addr = &H22B214
                        Else
                            addr = &H22AD4C
                        End If
                    End If
                    If brand = "HUAWEI" Then
                        addr = &H22B214
                    End If
                    daData = StringToByteArray("301150DF6FEAEB9F2B034C602CE6C57A550C0B3B2A26A45965954CB05BB1FC94")
                    If brand = "MOTOROLA" Then
                        addr = &H22B214
                        daData = StringToByteArray("907E2009F1CA6701D5B7B94E7D4282ABEE75BCD808F3E07042BD6FA818F133E4")
                    End If
                Case &H707 ' mt6768
                    If brand = "VIVO" Then
                        addr = &H22DEA4
                    End If
                    If brand = "OPPO" Then
                        addr = &H22DEDC
                    End If
                    If brand = "AUTH_PRELOADER_TYPE_1" Then
                        addr = &H22DE6C
                    End If
                    If brand = "AUTH_PRELOADER_TYPE_2" Then
                        addr = &H22DEA4
                    End If
                    If brand = "HUAWEI" Then
                        addr = &H22DEA4
                    End If
                    If brand = "MOTOROLA" Then
                        addr = &H22DEA4
                    End If
                    daData = StringToByteArray("884457B964CE88E1AA7BCB00A95EAD3DA154E4A1FE2C1D8F698F3916F93E7625")
                Case &H717 ' mt6761
                    If brand = "VIVO" Then
                        addr = &H22AC0C
                    End If
                    daData = StringToByteArray("9F5FEAC0301AD3F0277B28EFE558407436E1365869F169F7ABE14495449E386B")
                Case &H788 ' mt6771
                    If brand = "VIVO" Then
                        addr = &H22AC0C
                    End If
                    daData = StringToByteArray("8D2381A2AE60FC526BEA1835765EF9CCE7BBE0EA")
                Case &H989 ' mt6833
                    If brand = "VIVO" Then
                        addr = &H23B5C8
                    End If
                    If brand = "OPPO" Then
                        addr = &H23B568
                    End If
                    If brand = "HUAWEI" Then
                        addr = &H23B528
                    End If
                    If brand = "AUTH_PRELOADER_TYPE_1" Then
                        addr = &H23B528
                    End If
                    If brand = "AUTH_PRELOADER_TYPE_2" Then
                        addr = &H23B528
                    End If
                    If brand = "SAMSUNG" Then
                        addr = &H23A674
                    End If
                    daData = StringToByteArray("C3A3EB7C2A7CF542979F3AE2394CD02CC82545083EC6B74963ACB86FD33666D1")
                Case &H996 ' mt6853
                    If brand = "VIVO" Then
                        addr = &H23CB3C
                    End If
                    If brand = "OPPO" Then
                        addr = &H238DBD
                    End If
                    daData = StringToByteArray("04F7C127AA4F7B521BE127F50914FE721BDE084852170D9FAEED42E902C631BE")
                Case &H959 ' mt6877
                    If brand = "OPPO" Then
                        addr = &H24A0A0
                    End If
                    daData = StringToByteArray("156F419F6317C5102054DEF698935227C4B46E0BF3C33B2B83870C52FA18D6F7")
                Case &H950 ' mt6893
                    If brand = "OPPO" Then
                        addr = &H23BDF0
                    End If
                    daData = StringToByteArray("CD0AAB864C858CFD75CF1882B8447A92EECE7DAD32CEA0E6457E4C1EA44CB891")
            End Select
            If addr = 0 Then
                RichLogs("Failed", Color.Red, True, True)
                RichLogs("Failed Da Address Nothing", Color.Red, True, True)
                Return False
            End If
            Dim daArg = New DaArg() With {
                    .addr = addr,
                    .len = Convert.ToUInt64(daData.Length)
                }
            Dim result = New Byte(15) {}
            Dim bf = StructToBytes(daArg, Marshal.SizeOf(daArg))
            xflashCmd(&H10008, bf, bf.Length, daData, daData.Length, result, False, True, False)
            Return True
        End Function
        Public Shared Function xflashCmd(ByVal cmds As UInteger, ByVal arg() As Byte, ByVal arglen As Integer, ByRef data() As Byte, ByVal datalen As Integer, ByRef result() As Byte, Optional ByVal skipDataStatus As Boolean = False, Optional ByVal skipArgStatus As Boolean = False, Optional ByVal skipCmdStatus As Boolean = False) As Boolean
            Dim rf() As Byte = Nothing
            If Not xflashCmd(cmds, arg, arglen, rf, skipArgStatus, skipCmdStatus) Then
                Return False
            End If
            Dim pkt1 = BitConverter.GetBytes(Cmd.MAGIC).Concat(BitConverter.GetBytes(CInt(DataType.DT_PROTOCOL_FLOW))).Concat(BitConverter.GetBytes(datalen)).ToArray()
            If Not winUsb.writemtk(pkt1) Then
                Return False
            End If
            If Not winUsb.writemtk(data) Then
                Return False
            End If
            If Not skipDataStatus Then
                Return xflashReadData(cmds, result, False)
            End If
            Return True
        End Function
        Public Shared m_code As UInteger
        Public Shared Function xflashCmd(ByVal cmds As UInteger, ByVal arg() As Byte, ByVal arglen As Integer, ByRef result() As Byte, Optional ByVal skipArgStatus As Boolean = False, Optional ByVal skipCmdStatus As Boolean = False) As Boolean
            Dim rf() As Byte = Nothing
            If Not xflashCmd(cmds, rf, skipCmdStatus) Then
                Return False
            End If
            Dim pkt1 = BitConverter.GetBytes(Cmd.MAGIC).Concat(BitConverter.GetBytes(CInt(DataType.DT_PROTOCOL_FLOW))).Concat(BitConverter.GetBytes(arglen)).ToArray()
            If Not winUsb.writemtk(pkt1) Then
                Return False
            End If
            If arg IsNot Nothing AndAlso Not winUsb.writemtk(arg) Then
                Return False
            End If

            If Not skipArgStatus Then
                Return xflashReadData(cmds, result, False)
            End If
            Return True
        End Function
        Public Shared Function xflashCmd(ByVal cmds As UInteger, ByRef result() As Byte, Optional ByVal skipStatus As Boolean = False) As Boolean
            Dim param = StructConverter.Pack("<I", New Object() {cmds})
            Dim pkt1 = BitConverter.GetBytes(Cmd.MAGIC).Concat(BitConverter.GetBytes(CInt(DataType.DT_PROTOCOL_FLOW)).Concat(BitConverter.GetBytes(4))).ToArray()
            winUsb.writemtk(pkt1)
            winUsb.writemtk(param)
            If Not skipStatus Then
                Return xflashReadData(cmds, result, False)
            End If
            Return True
        End Function

        Public Shared Function xflashReadData(ByVal cmd As UInteger, ByRef result() As Byte, ByVal mainCmd As Boolean) As Boolean
            Dim firstread As Boolean = False
            Dim readflag As Boolean = False
            Dim commflag As Boolean = False
            Dim checklen = 4
            Do
                Dim hdr = winUsb.readmtk(&HC)
                Dim unpackhdr = StructConverter.Unpack("<III", hdr)
                Dim magic = Convert.ToUInt32(unpackhdr(0))
                Dim datatype = Convert.ToUInt32(unpackhdr(1))
                Dim length = Convert.ToUInt32(unpackhdr(2))
                If length = 0 Then
                    If Not firstread Then
                        Return False
                    End If
                    Exit Do
                End If

                If datatype = 1 Then
                    If Not firstread AndAlso length = checklen Then
                        If readflag Then
                            hdr = winUsb.readmtk(CInt(checklen))
                            If hdr.Length = 0 Then
                                Return False
                            End If
                            Continue Do
                        End If

                        hdr = winUsb.readmtk(Convert.ToInt32(checklen))
                        m_code = Convert.ToUInt32(StructConverter.Unpack("<I", hdr)(0))
                        If m_code > 0 Then
                            If cmd = &H80005 Then
                                Exit Do
                            End If
                            Return False
                        End If

                        If Not mainCmd Then
                            If cmd = &H10005 AndAlso Not readflag Then
                                readflag = True
                                Continue Do
                            End If
                        End If
                        firstread = True
                        If result Is Nothing Then
                            Exit Do
                        End If
                    Else
                        If commflag Then
                            hdr = winUsb.readmtk(Convert.ToInt32(length))
                            If hdr.Length = 0 Then
                                Return False
                            End If
                            Exit Do
                        End If
                        Dim res = winUsb.readmtk(Convert.ToInt32(length))
                        If res.Length = 0 Then
                            Return False
                        End If
                        result = res
                        If cmd >= &H40001 AndAlso cmd <= &H40015 Then
                            commflag = True
                            Continue Do
                        End If
                        If cmd = &HF0000 Then
                            commflag = True
                            Continue Do
                        End If
                        Exit Do
                    End If
                Else
                    Dim log = winUsb.readmtk(Convert.ToInt32(length))
                    If log.Length = 0 Then
                        Return False
                    End If
                End If
            Loop
            Return True
        End Function
        Public Function StringToByteArray(ByVal hex As String) As Byte()
            If hex.Length Mod 2 > 0 Then
                Dim su As String = "0" & hex.Substring(hex.Length - 1)
                hex = hex.Substring(0, hex.Length - 1) & su
            End If
            Return Enumerable.Range(0, hex.Length).Where(Function(x) x Mod 2 = 0).Select(Function(x) Convert.ToByte(hex.Substring(x, 2), 16)).ToArray()
        End Function
        Public Function StructToBytes(ByVal structObj As Object, ByVal length As Integer) As Byte()
            Dim array(length - 1) As Byte
            Dim intPtr As IntPtr = Marshal.AllocHGlobal(length)
            Marshal.StructureToPtr(structObj, intPtr, fDeleteOld:=False)
            Marshal.Copy(intPtr, array, 0, length)
            Marshal.FreeHGlobal(intPtr)
            Return array
        End Function
        <StructLayout(LayoutKind.Sequential, Pack:=1)>
        Public Structure DaArg
            Public addr As ULong
            Public len As ULong
        End Structure
        Public Function upload_da(ByVal Plmode As Integer, Optional ByVal stage As Integer = 0) As Boolean
            If Not upload_da1() Then
                RichLogs("Failed", Color.Red, False, True)
                Return False
            End If
            If mtk.config.is_brom Then
                set_reset_key(&H68)
                set_checksum_level(&H0)
                Dim connagent = get_connection_agent()
                If Plmode = 1 Then
                    ProcessLog("Reading preloader...")
                    RichLogs("Reading preloader...", Color.White)
                    Dim result = daconfig.m_extract_loader(thread.preloaderemi)
                    thread.emi_name = result.Item1
                    thread.preloadata = daconfig.extract_emi(thread.preloaderemi)
                ElseIf Plmode = 2 Then
                    ProcessLog("Reading preloader...")
                    RichLogs("Reading preloader...", Color.White)
                    Dim result = daconfig.m_extract_loader(thread.preloaderemi)
                    thread.emi_name = result.Item1
                    thread.preloadata = daconfig.extract_emi(thread.preloaderemi)
                ElseIf Plmode = 3 Then
                    ProcessLog("Downloading preloader...")
                    RichLogs("Downloading preloader...", Color.White)
                    thread.preloaderemi = User_Services.programsdata(User_List.Brand, User_List.Devices + " " + User_List.Model, "preloader.bin")
                    If thread.preloaderemi Is Nothing Then
                        RichLogs("Failed", Color.Red, True, True)
                        Return False
                    End If
                    Dim result = daconfig.m_extract_loader(thread.preloaderemi)
                    thread.emi_name = result.Item1
                    thread.preloadata = daconfig.extract_emi(thread.preloaderemi)
                End If
                RichLogs("OK", Color.GreenYellow, True, True)
                ProcessLog("Initiating EXT RAM...")
                RichLogs("Initiating EXT RAM...", Color.White)
                If daconfig.emi IsNot Nothing Then
                    If send_emi(daconfig.emi) Then
                        stage = 1
                        RichLogs("OK", Color.GreenYellow, True, True)
                    Else
                        RichLogs("Failed", Color.Red, True, True)
                        Return False
                    End If
                Else
                    RichLogs("Failed", Color.Red, True, True)
                    Return False
                End If
            Else
                stage += 1
            End If
            If stage = 1 Then
                stage += 1
                ProcessLog("Sending 2nd DA...")
                RichLogs("Sending 2nd DA...", Color.White)
                If Not boot_to(daconfig.da_loader.region(stage).m_start_addr, daconfig.da2) Then
                    RichLogs("Failed", Color.Red, True, True)
                    Return False
                End If
                RichLogs("OK", Color.GreenYellow, True, True)
                If Not mtk.config.is_brom AndAlso config.target_config("sla") Then
                    Dim sla_key() As Byte = Nothing
                    Dim sla_signature(255) As Byte
                    Dim status = get_sla_status()
                    If plbypass = True Then
                        ProcessLog("Authorizing for access....")
                        RichLogs($"Authorizing for access...", Color.White)
                        If User_List.Patch = "auth-v1" Then
                            sla_key = get_dev_token()
                            sla_signature = "6D45077B9160CF31F943D4C91F9D26C5EA3094FB5273F31415BBF22DA47828D0B1D277D6A0F9DBE9199A3F0147C9EDBFA3B9C4BAD40042C6DE5C2E58FCA0F3E46F4F50559F0BD4BFAEBCB7BF2875E39CAECE5874D3204D23B09C20BFE4EDAE052D346B60E8797596F4DAC0D9877A0F1E4DC737258255398B2600F262AA8DA3911CB23B5D921AED5B566AC82008BFA53E03EB5C0E70D6253BE584233D17EA1AAB302EC73FE208BF5CF2640D3604AC44CB5D53CA05096AD2189658474428A0B94531E2A76042E2E2510E127139D622571DAEA1E4887E432E9E0A7430F216A1EAD3929F0AD5831854C58D9B367120FCBD393C8C59BC8DFDA4D4F007127A77ECE92A".HexToBytes()
                        End If
                        If set_remote_sec_policy(sla_signature) Then
                            RichLogs("OK", Color.GreenYellow, True, True)
                        Else
                            RichLogs("Failed", Color.Red, True, True) ' need official auth
                            RichLogs(" ⇥ Information: ", Color.White, True, True)
                            RichLogs(" - ", Color.White)
                            RichLogs($"Authorizing for access Need Official !!!", Color.FromArgb(105, 240, 174), True, True)
                            RichLogs(" - ", Color.White)
                            RichLogs($"Please uncheck Bypass auth !!!", Color.FromArgb(105, 240, 174), True, True)
                            Return False
                        End If
                    Else
                        ProcessLog("Generate Authenticating....")
                        RichLogs($"Generate Authenticating...", Color.White)
                        sla_key = get_dev_token()
                        If status = True AndAlso sla_key.Length > 0 Then
                            Dim token = Convert.ToBase64String(sla_key).UrlEncode()
                            Console.WriteLine(token)
                            ProcessLog("Authorizing for access With Server....")
                            RichLogs($"Authorizing for access With Server...", Color.White)
                            Dim result As DialogResult = XtraMessageBox.Show($"This Method Uses Credit: {prices_list.mtkv5.Item1 & vbNewLine}Are you sure you want to continue?", Main.namesoftware, MessageBoxButtons.YesNo, MessageBoxIcon.Information)
                            If result = DialogResult.No Then
                                RichLogs("Failed", Color.Red, True, True)
                                RichLogs("User Canceled", Color.Red, True, True)
                                Return False
                            End If
                            If User_Reg.Login.Credit > 0 AndAlso User_Reg.Login.Credit - prices_list.mtkv5.Item1 >= 0 Then
                                Dim xnx = OOps.loplop(token, "mtk_v5", prices_list.mtkv5.Item2)
                                Dim success = xnx.Item1
                                Dim Signature = xnx.Item2
                                If Not success Then
                                    Return False
                                End If
                                If Not set_remote_sec_policy(Signature) Then
                                    RichLogs("Failed Valid key", Color.Red, True, True)
                                    Return False
                                End If
                                RichLogs("OK", Color.GreenYellow, True, True)
                            Else
                                RichLogs("Failed", Color.Red, True, True)
                                RichLogs($"Info : Credit Balance Not Enough!", Color.Red, True, True)
                                Return False
                            End If
                        Else
                            RichLogs("Failed", Color.Red, True, True)
                            Return False
                        End If
                    End If
                End If
                If Main.Menu_Mtk.CK_DAX.Checked Then
                    If patch AndAlso mtk.config.is_brom Then
                        ProcessLog("Send Da Extention....")
                        RichLogs("Send Da Extention...", Color.White)
                        daconfig.da3 = xft.patch()
                        If daconfig.da3 Is Nothing Then
                            RichLogs("Failed", Color.Red, True, True)
                            Return False
                        End If
                        If Not boot_to(&H68000000, daconfig.da3) Then
                            RichLogs("Failed", Color.Red, True, True)
                            Return False
                        End If
                        Dim ret = send_devctrl(XCmd.CUSTOM_ACK)
                        If BitConverter.ToUInt32(ret, 0) <> &HA1A2A3A4UI Then
                            RichLogs("Failed", Color.Red, True, True)
                            Return False
                        End If
                        If Status() <> &H0 Then
                            RichLogs("Failed", Color.Red, True, True)
                            Return False
                        End If
                        RichLogs("OK", Color.GreenYellow, True, True)
                    End If
                End If
                Return reinit(True)
            End If
            Return False
        End Function

        Private Function get_dev_fw_info() As Byte()
            Dim res = send_devctrl(Cmd.GET_DEV_FW_INFO)
            If res.Length = 0 Then
                Return New Byte() {}
            End If
            If Status() = &H0 Then
                Return res
            Else
                Return New Byte() {}
            End If
        End Function
        Private Function get_dev_token() As Byte()
            Dim res = get_dev_fw_info()
            If res.Length > 0 Then
                Dim header = res.Take(4).ToArray()
                Dim keys = res.Skip(4).Take(16).ToArray()
                Dim sla = res.Skip(20).Take(16).ToArray()
                Dim signed = res.Skip(36).Take(16).ToArray()
                Dim unkown = res.Skip(52).ToArray()
                Dim sla_key = sla.Concat(keys).ToArray().BytesToString().HexToBytes()
                Return sla_key
            End If
            Return New Byte() {}
        End Function

        Private Function get_sla_status() As Boolean
            Dim param() As Byte = send_devctrl(cmd:=Cmd.SLA_ENABLED_STATUS)
            If param.Length > 0 Then
                Return Status() = &H0
            End If
            Return False
        End Function
        Private Function set_remote_sec_policy(ByVal data() As Byte) As Boolean
            Return BitConverter.ToBoolean(send_devctrl(Cmd.SET_REMOTE_SEC_POLICY, data), 0)
        End Function
        Public Function valid_key(ByVal key() As Byte) As Boolean
            Return BitConverter.ToBoolean(send_devctrl(Cmd.SET_REMOTE_SEC_POLICY, key), 0)
        End Function

        Public Function shutdown(Optional ByVal async_mode As Integer = 1) As Boolean
            If xsend(Cmd.SHUTDOWN) AndAlso Status() = &H0 Then
                Try
                    If xsend(BitConverter.GetBytes(async_mode).Concat(BitConverter.GetBytes(&HBB8)).Concat(BitConverter.GetBytes(&H0)).Concat(BitConverter.GetBytes(&H0)).Concat(BitConverter.GetBytes(&H0)).Concat(BitConverter.GetBytes(&H0)).ToArray()) Then
                        Return Status() = &H0
                    End If
                Catch
                End Try
            End If
            Return False
        End Function
        Public Function switch_usb_port() As Boolean
            Dim speed = get_usb_speed()
            If speed Is Nothing Then
                RichLogs("Switch to High Speed Port...", Color.White, True)
                Return False
            End If
            RichLogs("Switch to High Speed Port...", Color.White, True)
            If set_usb_speed() Then
                winUsb.IsClose()
                Delay(0.5)
                If usbstate.finderusb(New List(Of String)() From {"mediatek da"}, "mediatek da", 10) Then
                    If winUsb.IsOpen(usbstate.portcom, 20) Then
                        RichLogs("OK", Color.GreenYellow, True, True)
                        Return True
                    End If
                End If
            End If
            Return False
        End Function
        Private Function get_usb_speed() As Byte()
            Dim res() As Byte = send_devctrl(Cmd.GET_USB_SPEED)
            If res.Length <> 0 AndAlso Status() = &H0 Then
                Return res
            End If
            Return Nothing
        End Function
        Private Function set_usb_speed() As Boolean
            If Not xsend(Cmd.SWITCH_USB_SPEED) Then
                Return False
            End If
            If Status() <> 0 Then
                Return False
            End If
            If Not xsend(&HE8D2001) Then
                Return False
            End If
            If Status() <> 0 Then
                Return False
            End If
            Return True
        End Function
        Private Function upload_da1_preloader_auth(metod As Integer) As Boolean
            If metod = 2 Then
                If Not mtk.preloader.send_da(CInt(config.chipconfig.pl_payload_addr), CInt(daconfig.da1.Length), CInt(256), daconfig.da1) Then
                    Return False
                End If
                RichLogs("OK", Color.GreenYellow, True, True)
                RichLogs($"Jumping DA...", Color.White)
                If Not mtk.preloader.jump_da(CInt(config.chipconfig.pl_payload_addr)) Then
                    Return False
                End If
                Dim status = winUsb.readmtk(1)
                If status.status() <> &HC0 Then
                    Return False
                End If
                RichLogs("OK", Color.GreenYellow, True, True)
                RichLogs("Send SYNC signal...", Color.White)
                If Not sync() Then ' sync
                    Return False
                End If
                If Not setup_env() Then
                    Return False
                End If
                If Not setup_hw_init() Then
                    Return False
                End If
                Dim respres = xread()
                If respres Is Nothing Then
                    Return False
                End If
                If BitConverter.ToInt32(respres, 0) <> Cmd.SYNC_SIGNAL Then
                    Return False
                End If
                RichLogs("OK", Color.GreenYellow, True, True)
                Return True
            End If
            daconfig.da1 = Nothing
            daconfig.da2 = Nothing
            daconfig.m_da(1) = Nothing
            daconfig.m_da(0) = Nothing
            daconfig.m_da(2) = Nothing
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
                Dim da2 = New Byte((daconfig.da_loader.region(2).m_len) - 1) {}
                bootldr.Read(da2, 0, CInt(daconfig.da_loader.region(2).m_len))
                If patch Or Not mtk.config.target_config("sbc") Then
                    Dim st = patch_da(da1, da2)
                    da1 = st.Item1
                    da2 = st.Item2
                Else
                    daconfig.da2 = da2.Take(CInt(da2.Length - da2sig_len)).ToArray()
                End If
                daconfig.da1 = da1
                daconfig.m_da(0) = da1
                daconfig.m_da(1) = daconfig.da2
                If Not mtk.preloader.send_da(CInt(da1address), CInt(da1size), CInt(da1sig_len), daconfig.da1) Then
                    Return False
                End If
                RichLogs("OK", Color.GreenYellow, True, True)
                RichLogs($"Jumping DA...", Color.White)
                If Not mtk.preloader.jump_da(CInt(da1address)) Then
                    Return False
                End If
                Dim status = winUsb.readmtk(1)
                If status.status() <> &HC0 Then
                    Return False
                End If
                RichLogs("OK", Color.GreenYellow, True, True)
                RichLogs("Send SYNC signal...", Color.White)
                If Not sync() Then ' sync
                    Return False
                End If
                If Not setup_env() Then
                    Return False
                End If
                If Not setup_hw_init() Then
                    Return False
                End If
                Dim respres = xread()
                If respres Is Nothing Then
                    Return False
                End If
                If BitConverter.ToInt32(respres, 0) <> Cmd.SYNC_SIGNAL Then
                    Return False
                End If
                RichLogs("OK", Color.GreenYellow, True, True)
                bootldr.Close()
                Return True
            End Using
        End Function
        Private Function upload_da1() As Boolean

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
                Dim da2 = New Byte((daconfig.da_loader.region(2).m_len) - 1) {}
                bootldr.Read(da2, 0, CInt(daconfig.da_loader.region(2).m_len))
                If patch Or Not mtk.config.target_config("sbc") Then
                    Dim st = patch_da(da1, da2)
                    da1 = st.Item1
                    da2 = st.Item2
                Else
                    daconfig.da2 = da2.Take(CInt(da2.Length - da2sig_len)).ToArray()
                End If
                daconfig.da1 = da1
                If Not mtk.preloader.send_da(CInt(da1address), CInt(da1size), CInt(da1sig_len), daconfig.da1) Then
                    Return False
                End If
                RichLogs("OK", Color.GreenYellow, True, True)
                ProcessLog("Jumping DA....")
                RichLogs($"Jumping DA...", Color.White)
                If Not mtk.preloader.jump_da(CInt(da1address)) Then
                    Return False
                End If
                Dim status = winUsb.readmtk(1)
                If status.status() <> &HC0 Then
                    Return False
                End If
                RichLogs("OK", Color.GreenYellow, True, True)
                ProcessLog("Send SYNC signal....")
                RichLogs("Send SYNC signal...", Color.White)
                If Not sync() Then ' sync
                    Return False
                End If
                If Not setup_env() Then
                    Return False
                End If
                If Not setup_hw_init() Then
                    Return False
                End If
                Dim respres = xread()
                If respres Is Nothing Then
                    Return False
                End If
                If BitConverter.ToInt32(respres, 0) <> Cmd.SYNC_SIGNAL Then
                    Return False
                End If
                RichLogs("OK", Color.GreenYellow, True, True)
                bootldr.Close()
                Return True
            End Using
        End Function
        Private Function patch_da(ByVal da1() As Byte, ByVal da2() As Byte) As (Byte(), Byte())
            Dim da1sig_len = daconfig.da_loader.region(1).m_sig_len
            Dim da2sig_len = daconfig.da_loader.region(2).m_sig_len
            Dim xnx = mtk.daloader.compute_hash_pos(da1, da2, da1sig_len, da2sig_len, daconfig.da_loader.v6)
            Dim hashaddr = xnx.Item1
            Dim hashmode = xnx.Item2
            Dim hashlen = xnx.Item3
            If hashaddr <> 0 Then
                da1 = xft.patch_da1(da1)
                da2 = xft.patch_da2(da2)
                da1 = mtk.daloader.fix_hash(da1, da2, hashaddr, hashmode, hashlen)
                patch = True
                daconfig.da2 = da2.Take(hashlen).ToArray()
            Else
                patch = False
                daconfig.da2 = da2.Take(CInt(da2.Length - da2sig_len)).ToArray()
            End If
            Return (da1, da2)
        End Function
        Public Function readmem(addr As Integer, Optional dwords As Integer = 1) As List(Of Integer)
            Dim res As List(Of Integer) = New List(Of Integer)()
            If dwords < &H20 Then
                For pos = 0 To dwords - 1
                    Dim val = custom_read_register(addr + pos * 4)
                    If val.Length = 0 Then
                        Return New List(Of Integer)()
                    End If
                    Dim data = BitConverter.ToInt32(val, 0)
                    If dwords = 1 Then
                        Return New List(Of Integer) From {
                            data
                        }
                    End If
                    res.Add(data)
                Next
            Else
                Dim resdata = custom_read(addr, dwords * 4)
                res = Enumerable.Range(0, resdata.Length / 4).[Select](Function(i) BitConverter.ToInt32(resdata, i * 4)).ToList()
            End If
            Return res
        End Function
        Public Function custom_read_register(addr As Integer) As Byte()
            If Not cmds(XCmd.CUSTOM_READREGISTER) Then
                Return New Byte(-1) {}
            End If
            If Not xsend(BitConverter.GetBytes(addr)) Then
                Return New Byte(-1) {}
            End If
            Dim data = xread()
            If Not respstatus() Then
                Return New Byte(-1) {}
            End If
            Return data
        End Function
        Public Function custom_read(addr As Integer, length As Integer) As Byte()
            Dim pos = 0
            Dim data = New Byte(length - 1) {}
            While pos < length
                If cmds(XCmd.CUSTOM_READ) Then
                    xsend(addr + pos)
                    Dim sz = Math.Min(length, &H10000)
                    xsend(sz)
                    Dim tmp As Byte() = xread()
                    Array.Copy(tmp, 0, data, pos, tmp.Length)
                    pos += tmp.Length
                    If Not respstatus() Then
                        Exit While
                    End If
                End If
            End While
            Return data.Take(length).ToArray()
        End Function
        Public Function write_register(addr As Integer, dwords As List(Of Integer)) As Boolean
            Dim pos = 0
            If dwords.Count < &H20 Then
                For Each Vals In dwords
                    If Not custom_write_register(addr + pos, BitConverter.GetBytes(Vals)) Then
                        Return False
                    End If
                    pos += 4
                Next
            Else
                Dim dat = dwords.SelectMany(New Func(Of Integer, IEnumerable(Of Byte))(AddressOf BitConverter.GetBytes)).ToArray()
                custom_write(addr, dat)
            End If
            Return True
        End Function
        Public Function custom_write(addr As Integer, data As Byte()) As Boolean
            If cmds(XCmd.CUSTOM_WRITE) Then
                Return False
            End If
            If Not xsend(BitConverter.GetBytes(addr)) Then
                Return False
            End If
            If Not xsend(BitConverter.GetBytes(data.Length)) Then
                Return False
            End If
            If Not xsend(data) Then
                Return False
            End If
            If Not respstatus() Then
                Return False
            End If
            Return True
        End Function
        Public Function custom_write_register(addr As Integer, data As Byte()) As Boolean
            If Not cmds(XCmd.CUSTOM_WRITEREGISTER) Then
                Return False
            End If
            If Not xsend(BitConverter.GetBytes(addr)) Then
                Return False
            End If
            If Not xsend(data) Then
                Return False
            End If
            If Not respstatus() Then
                Return False
            End If
            Return True
        End Function
        Private Function respstatus() As Boolean
            Dim status = Me.Status()
            If status = &H0 Then
                Return True
            ElseIf status = &HC0010004UI Then
                Return True
            Else
                Return False
            End If
        End Function
        Public Function writemem(addr As Integer, data As Byte()) As Boolean
            For i = 0 To data.Length - 1 Step 4
                Dim value As Byte() = data.Skip(i).Take(4).ToArray()
                While value.Length < 4
                    value = value.Concat(New Byte() {&H0}).ToArray()
                End While
                write_register(addr + i, New List(Of Integer) From {
                    BitConverter.ToInt32(value, 0)
                })
            Next
            Return True
        End Function

        Const AVB_MAGIC As String = "AVB0"
        Const AVB_MAGIC_LEN As Integer = 4
        Const FLAGS_OFFSET As Long = 123
        ReadOnly FLAGS_TO_SET As Byte() = {&H3}
        Public Function PachingVbmeta(data As Byte()) As Byte()
            If data.Length = 0 Then
                RichLogs("Failed", Color.Red, True, True)
                RichLogs("Usage: patch_vbmeta.exe <vbmeta.img>", Color.Red, True, True)
                Return {}
            End If
            Try
                Using fs As New MemoryStream(data)
                    Dim magicBytes(AVB_MAGIC_LEN - 1) As Byte
                    fs.Read(magicBytes, 0, AVB_MAGIC_LEN)
                    Dim magicStr As String = Encoding.ASCII.GetString(magicBytes)
                    If magicStr <> AVB_MAGIC Then
                        RichLogs("Failed", Color.Red, True, True)
                        RichLogs("Error: The provided image is not a valid vbmeta image.", Color.Red, True, True)
                        Return {}
                    End If
                    fs.Seek(FLAGS_OFFSET, SeekOrigin.Begin)
                    fs.Write(FLAGS_TO_SET, 0, FLAGS_TO_SET.Length)
                    Return fs.ToArray
                End Using
            Catch ex As Exception
                RichLogs("Failed", Color.Red, True, True)
                Return {}
            End Try
        End Function
        Public Function Oppo_Seccfg(seccfg_data As Byte(), lockunlock As String) As (Boolean, Byte())
            Dim hwc = cryptosetup()
            Dim ret As Boolean = Nothing, writedata As Byte() = Nothing
            If seccfg_data.Take(&HC).SequenceEqual(Encoding.ASCII.GetBytes("AND_SECCFG_v")) Then
                Dim sc_org = New seccfgV3(hwc)
                If Not sc_org.parse(seccfg_data) Then
                    RichLogs("Failed", Color.Red, True, True)
                    Return (False, Nothing)
                End If
                Console.WriteLine("ok parse")
                Dim a = sc_org.create(lockunlock)
                ret = a.Item1
                writedata = a.Item2
                If ret Then
                    Return (True, writedata)
                Else
                    Return (False, writedata)
                End If
            ElseIf seccfg_data.Take(4).SequenceEqual(Encoding.ASCII.GetBytes("MMMM")) Then
                Dim sc_org = New seccfgV4(hwc)
                If Not sc_org.parse(seccfg_data) Then
                    RichLogs("Failed", Color.Red, True, True)
                    Return (False, Nothing)
                End If

                Dim a = sc_org.create_oppocfg(lockunlock)
                ret = a.Item1
                writedata = a.Item2
                If ret Then
                    Return (True, writedata)
                Else
                    Return (False, writedata)
                End If
            Else
                RichLogs("Failed", Color.Red, True, True)
            End If
            Return (False, Nothing)
        End Function

        Public Function seccfg(seccfg_data As Byte(), lockunlock As String) As (Boolean, Byte())
            Dim hwc = cryptosetup()
            Dim ret As Boolean = Nothing, writedata As Byte() = Nothing
            If seccfg_data.Take(&HC).SequenceEqual(Encoding.ASCII.GetBytes("AND_SECCFG_v")) Then
                Dim sc_org = New seccfgV3(hwc)
                If Not sc_org.parse(seccfg_data) Then
                    RichLogs("Failed", Color.Red, True, True)
                    Return (False, Nothing)
                End If
                Dim a = sc_org.create(lockunlock)
                ret = a.Item1
                writedata = a.Item2
                If ret Then
                    Return (True, writedata)
                Else
                    Return (False, writedata)
                End If
            ElseIf seccfg_data.Take(4).SequenceEqual(Encoding.ASCII.GetBytes("MMMM")) Then
                Dim sc_org = New seccfgV4(hwc)
                If Not sc_org.parse(seccfg_data) Then
                    RichLogs("Failed", Color.Red, True, True)
                    Return (False, Nothing)
                End If
                Dim a = sc_org.create(lockunlock)
                ret = a.Item1
                writedata = a.Item2
                If ret Then
                    Return (True, writedata)
                Else
                    Return (False, writedata)
                End If
            Else
                RichLogs("Failed", Color.Red, True, True)
            End If
            Return (False, Nothing)
        End Function
        Public Function cryptosetup() As hwcrypto
            Dim setup = New CryptoSetup With {
            .blacklist = config.chipconfig.blacklist,
            .hwcode = config.chipconfig.hw_code,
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
        Public Function ReadPubk() As Byte()
            If config.chipconfig.efuse_addr.ToString IsNot Nothing Then
                Dim base As Long = config.chipconfig.efuse_addr
                Dim addr As Long = base + &H90
                Dim data As Byte() = custom_read(addr:=addr, length:=&H30)
                Return data
            End If
            Return Nothing
        End Function
        Public Function custom_rpmb_init() As Boolean
            Dim cmd = 0
            Dim hwc = cryptosetup()
            If config.chipconfig.meid_addr.ToString IsNot Nothing Then
                Dim meidv = Imeimtk.MEID
                Dim Meid = HexStringToBytes(meidv)
                If meidv IsNot Nothing Then
                    Dim rpmbkey = hwc.aes_hwcrypt(mode:="rpmb", data:=Meid, btype:="sej")
                    If rpmbkey IsNot Nothing Then
                        If Not cmds(XCmd.CUSTOM_SET_RPMB_KEY) Then
                            Return False
                        End If
                        If Not xsendz(rpmbkey) Then
                            Return False
                        End If
                        Dim read_key As Byte() = xreadx()
                        If Not respstatus() Then
                            Return False
                        End If
                        If Not rpmbkey.SequenceEqual(read_key) Then
                            Return False
                        End If
                    End If
                End If
                If emmc.rpmb_size <> 0 Then
                    cmd = XCmd.CUSTOM_INIT_RPMB
                ElseIf ufs.block_size <> 0 Then
                    cmd = XCmd.CUSTOM_INIT_UFS_RPMB
                End If
                If cmds(cmd) Then
                    Dim derivedrpmb As Byte() = xreadx()
                    If BitConverter.ToInt32(derivedrpmb, 0) <> &HFF Then
                        If respstatus() Then
                            Return True
                        End If
                    End If
                End If
            End If
            Return False
        End Function
        Public Function write_imei(Optional imei1 As String = "", Optional imei2 As String = "", Optional display As Boolean = True) As Boolean
            Dim ufs As Boolean = False
            Dim sectors As Integer = 0
            If emmc.rpmb_size <> 0 Then
                sectors = emmc.rpmb_size \ &H100
                ufs = False
            Else
                sectors = (512 * 256)
                ufs = True
            End If
            Try
                RichLogs("Read imei form device... ", Color.White, False, True)
                Dim badsectore = 0
                Dim imei_1 = String.Empty
                Dim imei_2 = String.Empty
                Dim data = custom_rpmb_read(&HC2, ufs)
                If data IsNot Nothing Then
                    Dim idx As Integer = IndexOf(data, New Byte() {&H49, &H4D, &H45, &H49, &H3D})
                    If idx <> -1 Then
                        RichLogs(" ⦁ IMEI 1 : ", Color.White, False, False)
                        imei_1 = Encoding.UTF8.GetString(data.Skip(idx + 5).Take(15).ToArray())
                        RichLogs(imei_1, Color.DeepSkyBlue, True, True)
                        badsectore += 1
                    End If
                    idx = IndexOf(data, New Byte() {&H49, &H4D, &H45, &H49, &H32, &H3D})
                    If idx <> -1 Then
                        RichLogs(" ⦁ IMEI 2 : ", Color.White, False, False)
                        imei_2 = Encoding.UTF8.GetString(data.Skip(idx + 6).Take(15).ToArray())
                        RichLogs(imei_2, Color.DeepSkyBlue, True, True)
                        badsectore += 1
                    End If
                    If badsectore = 0 Then
                        If Main.Menu_Mtk.CK_Cert.Checked Then
                            RichLogs("Fix Bad Secore... ", Color.White, False, False)
                            Dim fixbad = vivorpmbbad
                            Array.Copy(fixbad, 0, data, idx, fixbad.Length)
                            RichLogs("OK", Color.GreenYellow, True, True)
                        Else
                            RichLogs("RPMB Imei Null Bad Sectore Detect. Please Checked Fix RPMB For Repair Imei ", Color.Yellow, True, True)
                            Return False
                        End If
                    Else
                        RichLogs("Read imei form device successfully ", Color.GreenYellow, True, True)
                    End If
                Else
                    RichLogs("RPMB Not Found!. Process Not Support", Color.Red, True, True)
                    Return False
                End If
                If Imeimtk.IMEI1_Checked = True AndAlso Imeimtk.IMEI2_Checked = True Then
                    RichLogs("Write imei to device... ", Color.White, False, True)
                    Dim pos = 0
                    Dim resetimei As Byte() = Nothing
                    While pos < 2
                        If pos = 0 Then
                            RichLogs(" ⦁ IMEI 1 : ", Color.White, False, False)
                            RichLogs(imei1, Color.DeepSkyBlue, True, False)
                            resetimei = imeiindex(data, imei1, imei_2)
                            RichLogs("...", Color.White, False, False)
                        ElseIf pos = 1 Then
                            RichLogs(" ⦁ IMEI 2 : ", Color.White, False, False)
                            RichLogs(imei2, Color.DeepSkyBlue, True, False)
                            resetimei = imeiindex(data, imei1, imei2)
                            RichLogs("...", Color.White, False, False)
                        End If
                        Using stream = New MemoryStream(resetimei)
                            Dim buffer = New Byte(255) {}
                            Dim bytesRead = stream.Read(buffer, 0, &H100)
                            If custom_rpmb_write(&HC2, buffer, ufs) Then
                                RichLogs("OK", Color.GreenYellow, True, True)
                            Else
                                RichLogs("Failed", Color.Red, True, True)
                            End If
                        End Using
                        pos += 1
                    End While
                    RichLogs("Write imei to device successfully ", Color.GreenYellow, True, True)
                    Return True
                ElseIf Imeimtk.IMEI1_Checked = True AndAlso Imeimtk.IMEI2_Checked = False Then
                    RichLogs("Write imei to device... ", Color.White, False, True)
                    RichLogs(" ⦁ IMEI 1 : ", Color.White, False, False)
                    RichLogs(imei1, Color.DeepSkyBlue, True, False)
                    RichLogs("...", Color.White, False, False)
                    Dim resetimei = imeiindex(data, imei1, imei_2)
                    Using stream = New MemoryStream(resetimei)
                        Dim buffer = New Byte(255) {}
                        Dim bytesRead = stream.Read(buffer, 0, &H100)
                        If custom_rpmb_write(&HC2, buffer, ufs) Then
                            RichLogs("OK", Color.GreenYellow, True, True)
                            RichLogs("Write imei to device successfully ", Color.GreenYellow, True, True)
                            Return True
                        Else
                            RichLogs("Failed", Color.Red, True, True)
                        End If
                    End Using
                ElseIf Imeimtk.IMEI2_Checked = True AndAlso Imeimtk.IMEI1_Checked = False Then
                    RichLogs("Write imei to device... ", Color.White, False, True)
                    RichLogs(" ⦁ IMEI 2 : ", Color.White, False, False)
                    RichLogs(imei2, Color.DeepSkyBlue, True, False)
                    RichLogs("...", Color.White, False, False)
                    Dim resetimei = imeiindex(data, imei_1, imei2)
                    Using stream = New MemoryStream(resetimei)
                        Dim buffer = New Byte(255) {}
                        Dim bytesRead = stream.Read(buffer, 0, &H100)
                        If custom_rpmb_write(&HC2, buffer, ufs) Then
                            RichLogs("OK", Color.GreenYellow, True, True)
                            RichLogs("Write imei to device successfully ", Color.GreenYellow, True, True)
                            Return True
                        Else
                            RichLogs("Failed", Color.Red, True, True)
                        End If
                    End Using
                End If
            Catch
            End Try
            RichLogs("Write imei to device failed ", Color.Red, True, True)
            Return False
        End Function
        Public Function Read_imei() As Boolean
            Dim ufs As Boolean = False
            Dim sectors As Integer = 0
            If emmc.rpmb_size <> 0 Then
                sectors = emmc.rpmb_size \ &H100
                ufs = False
            Else
                sectors = (512 * 256)
                ufs = True
            End If
            Try
                RichLogs("Read imei form device... ", Color.White, False, True)
                Dim imei_1 = String.Empty
                Dim imei_2 = String.Empty
                Dim data = custom_rpmb_read(&HC2, ufs)
                If data IsNot Nothing Then
                    Dim idx As Integer = IndexOf(data, New Byte() {&H49, &H4D, &H45, &H49, &H3D})
                    If idx <> -1 Then
                        RichLogs(" ⦁ IMEI 1 : ", Color.White, False, False)
                        imei_1 = Encoding.UTF8.GetString(data.Skip(idx + 5).Take(15).ToArray())
                        RichLogs(imei_1, Color.DeepSkyBlue, True, True)
                        '    Main.SharedUI.Ck_ImeiMeta1.Invoke(CType(Sub() Main.SharedUI.Ck_ImeiMeta1.Text = imei_1.Substring(0, 14), Action))
                    End If
                    idx = IndexOf(data, New Byte() {&H49, &H4D, &H45, &H49, &H32, &H3D})
                    If idx <> -1 Then
                        RichLogs(" ⦁ IMEI 2 : ", Color.White, False, False)
                        imei_2 = Encoding.UTF8.GetString(data.Skip(idx + 6).Take(15).ToArray())
                        RichLogs(imei_2, Color.DeepSkyBlue, True, True)
                        '    Main.SharedUI.Ck_ImeiMeta2.Invoke(CType(Sub() Main.SharedUI.Ck_ImeiMeta2.Text = imei_2.Substring(0, 14), Action))
                    End If
                    RichLogs("Read imei form device successfully ", Color.GreenYellow, True, True)
                Else
                    RichLogs("Failed", Color.Red, True, True)
                End If
            Catch

            End Try
            Return False
        End Function
        Public Function imeiindex(rpmb As Byte(), sim As String, sim2 As String) As Byte()
            Dim data = New Byte(rpmb.Length - 1) {}
            Array.Copy(rpmb, data, rpmb.Length)
            Dim idx = IndexOf(data, New Byte() {&H49, &H4D, &H45, &H49, &H3D})
            If idx <> -1 Then
                Dim patch = Encoding.UTF8.GetBytes($"IMEI={sim}")
                Array.Copy(patch, 0, data, idx, patch.Length)
            End If
            idx = IndexOf(data, New Byte() {&H49, &H4D, &H45, &H49, &H32, &H3D})
            If idx <> -1 Then
                Dim patch = Encoding.UTF8.GetBytes($"IMEI2={sim2}")
                Array.Copy(patch, 0, data, idx, patch.Length)
            End If
            Return data
        End Function
        Public Function IndexOf(data As Byte(), pattern As Byte(), Optional index As Integer = 0) As Integer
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
        Public Function read_rpmb(Optional filename As String = Nothing) As Boolean
            Dim sectors As Integer = 0
            Dim ufs As Boolean = False
            If emmc.rpmb_size <> 0 Then
                sectors = emmc.rpmb_size \ &H100
                ufs = False
            Else
                sectors = (512 * 256)
                ufs = True
            End If
            If filename Is Nothing Then
                filename = "rpmb.bin"
            End If
            If sectors > 0 Then
                Using wf As New FileStream(filename, FileMode.Create, FileAccess.Write)
                    For sector As Integer = 0 To sectors - 1
                        ProcessLog("Reading RPMB 0x0" & Passhex($"{sector:x}"))
                        ProcessBar1(sector, sectors)
                        Dim data As Byte() = custom_rpmb_read(sector:=sector, ufs:=ufs)
                        If data.Length = 0 Then
                            Return False
                        End If
                        wf.Write(data, 0, data.Length)
                    Next
                End Using
                Return True
            End If
            Return False
        End Function
        Public Function format_rpmb() As Boolean
            Dim ufs As Boolean = False
            Dim sectors As Integer = 0
            If emmc.rpmb_size <> 0 Then
                sectors = emmc.rpmb_size \ &H100
                ufs = False
            Else
                sectors = (512 * 256)
                ufs = True
            End If
            Dim st(&H100 - 1) As Byte
            If custom_rpmb_init() Then
                If sectors > 0 Then
                    For sector As Integer = 0 To sectors - 1
                        ProcessLog("Formating RPMB " & Passhex($"{sector:x}"))
                        ProcessBar1(sector, sectors)
                        If Not custom_rpmb_write(sector:=sector, data:=st, ufs:=ufs) Then
                            RichLogs("Failed", Color.Red, True, True)
                            RichLogs($"Couldn't Erase rpmb at sector {sector}.", Color.Red, True, True)
                            Return False
                        End If
                    Next
                    Return True
                End If
            End If
            RichLogs("Failed", Color.Red, True, True)
            Return False
        End Function
        Public Function get_random_id() As Byte()
            Dim res = Me.send_devctrl(Cmd.GET_RANDOM_ID)
            If res.Length <> 0 Then
                Dim statusnya = Status()
                If statusnya = 0 Then
                    Return res
                End If
            End If
            Return Nothing
        End Function
        Public Function get_hrid() As Byte()
            Dim res = Me.send_devctrl(Cmd.GET_HRID)
            If res.Length <> 0 Then
                Dim statusnya = Status()
                If statusnya = 0 Then
                    Return res
                End If
            End If
            Return Nothing
        End Function
        Public Function GenerateKeys() As Boolean
            RichLogs("OK", Color.GreenYellow, False, True)
            RichLogs("Generating keys...", Color.White, True, True)
            Dim hwc = cryptosetup()
            Dim meid As Byte() = New Byte() {}
            Dim meidv = loadsetting("meid")
            Dim hwcode = loadsetting("hwcode")
            Dim socidv = loadsetting("socid")
            Dim cid = loadsetting("cid")
            If hwcode IsNot Nothing Then
                RichLogs(" ⦁ HWCODE : ", Color.White, False, False)
                RichLogs(hwcode, Color.DeepSkyBlue, True, True)
            End If
            If meidv IsNot Nothing Then
                meid = HexStringToBytes(meidv.ToString())
                RichLogs(" ⦁ ME_ID : ", Color.White, False, False)
                RichLogs(meidv.ToString().ToUpper, Color.DeepSkyBlue, True, True)
            End If
            If socidv IsNot Nothing Then
                Dim socid As Byte() = HexStringToBytes(socidv.ToString())
                RichLogs(" ⦁ SOCID : ", Color.White, False, False)
                RichLogs(socidv.ToString().ToUpper, Color.DeepSkyBlue, True, True)
            End If
            If cid IsNot Nothing Then
                RichLogs(" ⦁ CID : ", Color.White, False, False)
                RichLogs(cid.ToString().ToUpper, Color.DeepSkyBlue, True, True)
            End If
            Dim pubk As Byte() = ReadPubk()
            If pubk IsNot Nothing Then
                Dim pubkey = hexlify(pubk)
                RichLogs(" ⦁ PUBK : ", Color.White, False, False)
                RichLogs(pubkey.ToUpper, Color.DeepSkyBlue, True, True)
                writesetting("pubkey", pubkey)
            End If
            If config.chipconfig.dxcc_base.ToString IsNot Nothing Then
                Console.WriteLine("checking rpmb...")
                Dim rpmbkey As Byte() = hwc.aes_hwcrypt(btype:="dxcc", mode:="rpmb")
                Console.WriteLine("checking fde...")
                Dim fdekey As Byte() = hwc.aes_hwcrypt(btype:="dxcc", mode:="fde")
                Console.WriteLine("checking rpmb2...")
                Dim rpmb2key As Byte() = hwc.aes_hwcrypt(btype:="dxcc", mode:="rpmb2")
                Console.WriteLine("checking km key...")
                Dim ikey As Byte() = hwc.aes_hwcrypt(btype:="dxcc", mode:="itrustee")
                If rpmbkey IsNot Nothing Then
                    RichLogs(" ⦁ RPMB : ", Color.White, False, False)
                    RichLogs(hexlify(rpmbkey).ToUpper, Color.DeepSkyBlue, True, True)
                    writesetting("rpmbkey", hexlify(rpmbkey))
                End If
                If rpmb2key IsNot Nothing Then
                    RichLogs(" ⦁ RPMB2 : ", Color.White, False, False)
                    RichLogs(hexlify(rpmb2key).ToUpper, Color.DeepSkyBlue, True, True)
                    writesetting("rpmb2key", hexlify(rpmb2key))
                End If
                If fdekey IsNot Nothing Then
                    RichLogs(" ⦁ FDE KEY : ", Color.White, False, False)
                    RichLogs(hexlify(fdekey).ToUpper, Color.DeepSkyBlue, True, True)
                    writesetting("fdekey", hexlify(fdekey))
                End If
                If ikey IsNot Nothing Then
                    RichLogs(" ⦁ iTrustee : ", Color.White, False, False)
                    RichLogs(hexlify(ikey).ToUpper, Color.DeepSkyBlue, True, True)
                    writesetting("kmkey", hexlify(ikey))
                End If
                If config.chipconfig.prov_addr Then
                    Dim provkey As Byte() = Me.custom_read(config.chipconfig.prov_addr, 16)
                    RichLogs(" ⦁ PROV : ", Color.White, False, False)
                    RichLogs(hexlify(provkey).ToUpper, Color.DeepSkyBlue, True, True)
                    writesetting("provkey", hexlify(provkey))
                End If
                Dim hrid = get_hrid()
                If hrid IsNot Nothing Then
                    RichLogs(" ⦁ HRID : ", Color.White, False, False)
                    RichLogs(hexlify(hrid).ToUpper, Color.DeepSkyBlue, True, True)
                    writesetting("hrid", hexlify(hrid))
                End If
                Dim random = get_random_id()
                If random IsNot Nothing Then
                    RichLogs(" ⦁ RANDOM ID : ", Color.White, False, False)
                    RichLogs(hexlify(random).ToUpper, Color.DeepSkyBlue, True, True)
                    writesetting("random", hexlify(random))
                End If
            ElseIf config.chipconfig.sej_base.ToString IsNot Nothing Then
                RichLogs("Generating sej rpmbkey...", Color.White, True, True)
                If meid.Length = 0 Then
                    If config.chipconfig.meid_addr Then
                        meid = Me.custom_read(config.chipconfig.meid_addr, 16)
                    End If
                End If
                If meid.Length > 0 Then
                    Me.SetOtp(hwc)
                    Dim rpmbkey As Byte() = hwc.aes_hwcrypt(mode:="rpmb", data:=meid, btype:="sej")
                    RichLogs(" ⦁ RPMB_SEJ :", Color.White, False, False)
                    RichLogs(hexlify(rpmbkey), Color.DeepSkyBlue, True, True)
                    writesetting("rpmbkey", hexlify(rpmbkey))
                    writesetting("rpmbkey", hexlify(rpmbkey))
                Else
                    RichLogs("SEJ Mode: No meid found. Are you in brom mode ?", Color.Red, True, True)
                End If
            End If
            Return True
        End Function
        Public Sub SetOtp(hwc As hwcrypto)
            Dim otp As Byte() = Nothing
            If thread.preloadata IsNot Nothing Then
                Dim preloaderBytes As Byte() = thread.preloadata
                Dim pattern As Byte() = {&H4D, &H4D, &H4D, &H1, &H30}
                Dim idx As Integer = -1
                For i As Integer = 0 To preloaderBytes.Length - pattern.Length
                    Dim found As Boolean = True
                    For j As Integer = 0 To pattern.Length - 1
                        If preloaderBytes(i + j) <> pattern(j) Then
                            found = False
                            Exit For
                        End If
                    Next
                    If found Then
                        idx = i
                        Exit For
                    End If
                Next
                If idx <> -1 Then
                    otp = New Byte(31) {}
                    Array.Copy(preloaderBytes, idx + &HC, otp, 0, 32)
                End If
            End If
            If otp Is Nothing Then
                otp = New Byte(31) {} ' 32 bytes of zeros
            End If
            hwc.sej.sej_set_otp(otp)
        End Sub
        Public Function write_rpmb(filename As String) As Boolean
            If filename Is Nothing Then
                RichLogs("Failed", Color.Red, True, True)
                RichLogs("Filename has to be given for writing to rpmb", Color.Red, True, True)
                Return False
            End If
            If Not IO.File.Exists(filename) Then
                RichLogs("Failed", Color.Red, True, True)
                RichLogs($"Couldn't find {filename} for writing to rpmb.", Color.Red, True, True)
                Return False
            End If
            Dim ufs As Boolean = False
            Dim sectors As Integer = 0
            If emmc.rpmb_size <> 0 Then
                sectors = emmc.rpmb_size \ &H100
                ufs = False
            Else
                sectors = (512 * 256)
                ufs = True
            End If
            If custom_rpmb_init() Then
                If sectors > 0 Then
                    Using rf As New FileStream(filename, FileMode.Open, FileAccess.Read)
                        For sector As Integer = 0 To sectors - 1
                            ProcessLog("Writing RPMB " & Passhex($"{sector:x}"))
                            ProcessBar1(sector, sectors)
                            Dim buffer(&H100 - 1) As Byte
                            rf.Read(buffer, 0, &H100)
                            If Not custom_rpmb_write(sector:=sector, data:=buffer, ufs:=ufs) Then
                                RichLogs("Failed", Color.Red, True, True)
                                RichLogs($"Couldn't write rpmb at sector {sector}.", Color.Red, True, True)
                                Return False
                            End If
                        Next
                    End Using
                    Return True
                End If
            End If
            RichLogs("Failed", Color.Red, True, True)
            Return False
        End Function
        Public Function custom_rpmb_read(sector As Integer, Optional ufs As Boolean = False) As Byte()
            Dim cmd = XCmd.CUSTOM_READ_RPMB
            If ufs Then
                cmd = XCmd.CUSTOM_READ_UFS_RPMB
            End If
            If cmds(cmd) Then
                xsendz(sector)
                Dim statusBytes As Byte() = xreadx()
                Dim status As UShort = BitConverter.ToUInt16(statusBytes, 0)
                If status = &H0 Then
                    Dim data As Byte() = xreadx()
                    Dim finalStatus = Me.Status()
                    If finalStatus = &H0 Then
                        Return data
                    End If
                End If
            End If
            Return New Byte() {}
        End Function
        Public Shared Function IsNumber(ByVal value As Object) As Boolean
            Return TypeOf value Is SByte OrElse TypeOf value Is Byte OrElse TypeOf value Is Short OrElse TypeOf value Is UShort OrElse TypeOf value Is Integer OrElse TypeOf value Is UInteger OrElse TypeOf value Is Long OrElse TypeOf value Is ULong OrElse TypeOf value Is Single OrElse TypeOf value Is Double OrElse TypeOf value Is Decimal
        End Function
        Public Shared Function xsendz(ByVal data As Object, Optional ByVal datatype As Integer = DataType.DT_PROTOCOL_FLOW) As Boolean
            Dim buffer() As Byte
            Dim length As Integer
            If IsNumber(data) Then
                buffer = StructConverter.Pack("<I", New Object() {data})
                length = 4
            Else
                buffer = DirectCast(data, Byte())
                length = buffer.Length
            End If
            Dim tmp = StructConverter.Pack("<III", New Object() {Cmd.MAGIC, datatype, length})
            If winUsb.writemtk(tmp) Then
                Dim write = winUsb.writemtk(buffer)
                Return write
            End If
            Return False
        End Function
        Public Function xreadx() As Byte()
            Try
                Dim hdr = winUsb.readmtk(4 + 4 + 4)
                Dim unpackhdr = StructConverter.Unpack("<III", hdr)
                Dim magic = CUInt(unpackhdr(0))
                Dim datatype = CUInt(unpackhdr(1))
                Dim length = CInt(unpackhdr(2))
                If magic <> &HFEEEEEEFUI Then
                    RichLogs("Wrong magic", Color.Red, True, True)
                    Return Nothing
                End If
                Return winUsb.readmtk(length)
            Catch
                Return Nothing
            End Try
        End Function
        Public Function custom_rpmb_write(sector As Integer, data As Byte(), Optional ufs As Boolean = False) As Boolean
            If data.Length <> &H100 Then
                RichLogs("Failed", Color.Red, True, True)
                RichLogs("Incorrect rpmb frame length. Aborting", Color.Red, True, True)
                Return False
            End If
            Dim cmd = XCmd.CUSTOM_WRITE_RPMB
            If ufs = True Then
                cmd = XCmd.CUSTOM_WRITE_UFS_RPMB
            End If
            If cmds(cmd) Then
                xsendz(sector)
                Dim dataToSend(&H100 - 1) As Byte
                Array.Copy(data, 0, dataToSend, 0, &H100)
                xsendz(dataToSend)
                Dim respBytes As Byte() = xreadx()
                Dim status As Integer = Me.Status()
                If status = 0 Then
                    Return True
                End If
            End If
            Return False
        End Function

        Public Function custom_rpmb_init(Optional ufs As Boolean = False) As Boolean
            Dim cmd = XCmd.CUSTOM_INIT_RPMB
            If ufs Then
                cmd = XCmd.CUSTOM_INIT_UFS_RPMB
            End If
            If cmds(cmd) Then
                Dim status As Integer = Me.Status()
                If status = 0 Then
                    Return True
                End If
            End If
            Return False
        End Function

        Public Function xread() As Byte()
            Dim async = winUsb.readmtk(&HC)
            If &HC = async.Length Then
                Dim magic = BitConverter.ToUInt32(async, 0) = &HFEEEEEEFUI
                Dim datatype = BitConverter.ToInt32(async, 4) = &H1
                If magic AndAlso datatype Then
                    Dim length As Integer = BitConverter.ToInt32(async, 8)
                    async = winUsb.readmtk(length)
                    If async.Length = length Then
                        Return async
                    End If
                End If
            End If
            Return New Byte() {}
        End Function
        Public Function xsend(ByVal databytes As Object, Optional ByVal datatype As DataType = DataType.DT_PROTOCOL_FLOW, Optional ByVal is64bit As Boolean = False) As Boolean
            If TypeOf databytes Is Integer Or TypeOf databytes Is Integer Then
                If is64bit Then
                    databytes = BitConverter.GetBytes(DirectCast(databytes, Long))
                Else
                    databytes = BitConverter.GetBytes(DirectCast(databytes, Integer))
                End If
            End If
            Dim param = TryCast(databytes, Byte())
            Dim magic = BitConverter.GetBytes(Cmd.MAGIC).Concat(BitConverter.GetBytes(CInt(datatype))).Concat(BitConverter.GetBytes(param.Length)).ToArray()
            If winUsb.writemtk(magic) Then
                Return winUsb.writemtk(param)
            End If
            Return False
        End Function
        Public Function xsendx(ByVal databytes As Object, Optional ByVal datatype As DataType = DataType.DT_PROTOCOL_FLOW, Optional ByVal is64bit As Boolean = False) As Boolean
            If TypeOf databytes Is Integer Or TypeOf databytes Is Integer Then
                If is64bit Then
                    databytes = BitConverter.GetBytes(DirectCast(databytes, Long))
                Else
                    databytes = BitConverter.GetBytes(DirectCast(databytes, Integer))
                End If
            End If
            Dim param = TryCast(databytes, Byte())
            Dim magic = BitConverter.GetBytes(Cmd.MAGIC).Concat(BitConverter.GetBytes(CInt(datatype))).Concat(BitConverter.GetBytes(param.Length)).ToArray()
            If Not winUsb.writemtk(magic) Then
                Return False
            End If
            If Not winUsb.writemtk(param) Then
                Return False
            End If
            Dim status As Integer = Me.Status()
            Return status = &H0
        End Function
        Public Function cmds(ByVal cmd_Conflict As Integer) As Boolean
            If xsendz(DEVICE_CTRL) Then
                Dim statusa = Me.Status()
                If statusa = 0 Then
                    If xsendz(cmd_Conflict) Then
                        statusa = Me.Status()
                        If statusa = 0 Then
                            Return True
                        End If
                    End If
                End If
            End If
            Return False
        End Function
        Public Function send_devctrl(ByVal cmd As Integer, Optional ByVal param() As Byte = Nothing) As Byte()
            Dim status = New UInteger(0) {}
            If xsend(library.DA.xflash.Cmd.DEVICE_CTRL) Then
                status(0) = CUInt(Me.Status())
                If status(0) = &H0 Then
                    If xsend(cmd) Then
                        status(0) = CUInt(Me.Status())
                        If status(0) = &H0 Then
                            If param Is Nothing Then
                                Return xread()
                            Else
                                Return BitConverter.GetBytes(send_param(param))
                            End If
                        End If
                    End If
                End If
            End If
            If status(0) <> &HC0010004UI Then

            End If
            Return New Byte() {0}
        End Function
        Private Function send_param(ByVal param As Object, Optional ByVal datatype As DataType = DataType.DT_PROTOCOL_FLOW) As Boolean ' , int packet = 0x100000
            Dim tempVar As Boolean = TypeOf param Is Byte()
            Dim bytes() As Byte = If(tempVar, DirectCast(param, Byte()), Nothing)
            If tempVar Then
                param = New List(Of Byte()) From {bytes}
            Else
                param = TryCast(param, List(Of Byte()))
            End If
            For Each data As Byte() In DirectCast(param, List(Of Byte()))
                Dim sparam = BitConverter.GetBytes(Cmd.MAGIC).Concat(BitConverter.GetBytes(CInt(datatype))).Concat(BitConverter.GetBytes(data.Length)).ToArray()
                If winUsb.writemtk(sparam) Then
                    Dim pos As Integer = 0
                    Dim length As Integer = data.Length
                    Do While length > 0
                        Dim size As Integer = Math.Min(length, winUsb.devices.max_to_write)
                        If Not winUsb.writemtk(data.Skip(pos).Take(size).ToArray()) Then
                            Return False
                        End If
                        pos += size
                        length -= size
                    Loop
                End If
            Next data
            Dim status As UInteger = CUInt(Me.Status())
            If status = &H0 OrElse status = &HC0010001UI Then
                Return True
            Else
                RichLogs($"Error At 0x{status:x}", Color.Red, True, True)
            End If
            Return False
        End Function
        Public Function Status5() As Integer
            Dim hdr() As Byte = winUsb.readmtk(&HC)
            If hdr.Length < 12 Then
                Return -1
            End If
            Dim magic As UInteger = BitConverter.ToUInt32(hdr, 0)
            Dim datatype As UInteger = BitConverter.ToUInt32(hdr, 4)
            Dim length As UInteger = BitConverter.ToUInt32(hdr, 8)

            If magic <> &HFEEEEEEFUI Then
                Return -1
            End If
            Dim tmp() As Byte = winUsb.readmtk(CInt(length))
            If tmp.Length < length Then
                Return -1
            End If
            Dim status As UInteger = 0
            If length = 2 Then
                status = BitConverter.ToUInt16(tmp, 0)
                If status = &H0 Then
                    Return 0
                End If
            ElseIf length = 4 Then
                status = BitConverter.ToUInt32(tmp, 0)
                If status = &HFEEEEEEFUI Then
                    Return 0
                ElseIf status = &HC0070004UI Then
                    Return 0
                End If
            Else
                status = BitConverter.ToUInt32(tmp, 0)
            End If
            Return CInt(status) 'if no conditions are met
        End Function
        Public Function Status() As Long
            Dim status_Conflict = 0UI
            Dim hdr() As Byte = winUsb.readmtk(&HC)
            Dim unpackhdr = StructConverter.Unpack("<III", hdr)
            Dim magic = CUInt(unpackhdr(0))
            Dim datatype = CUInt(unpackhdr(1))
            Dim length = CInt(unpackhdr(2))
            If magic <> &HFEEEEEEFUI Then
                Return -1
            End If
            Dim tmp() As Byte = winUsb.readmtk(CInt(length))
            If tmp.Length < length Then
                Return -1
            End If
            If length = 2 Then
                status_Conflict = CUInt(StructConverter.Unpack("<H", tmp)(0))
                If status_Conflict = &H0 Then
                    Return 0
                End If
            ElseIf length = 4 Then
                status_Conflict = CUInt(StructConverter.Unpack("<I", tmp)(0))
                If status_Conflict = &HFEEEEEEFUI Then
                    Return 0
                ElseIf status_Conflict = &HC0070004UI Then
                    Return 0
                End If
            Else
                Dim item = "<" & New String("I"c, length \ 4)
                status_Conflict = CUInt(StructConverter.Unpack(item, tmp)(0))
            End If
            Return status_Conflict
        End Function
        Private Function sync() As Boolean
            Return xsend(Cmd.SYNC_SIGNAL)
        End Function
        Private Function setup_env() As Boolean
            RichLogs("OK", Color.GreenYellow, True, True)
            ProcessLog("Setup device enviroment...")
            RichLogs("Setup device enviroment...", Color.White)
            If xsend(Cmd.SETUP_ENVIRONMENT) Then
                Return send_param(BitConverter.GetBytes(CInt(daconfig.uartloglevel)).Concat(BitConverter.GetBytes(&H0)).Concat(BitConverter.GetBytes(&H0)).Concat(BitConverter.GetBytes(&H0)).Concat(BitConverter.GetBytes(&H0)).ToArray())
            Else
                Return False
            End If
        End Function
        Public Function setup_hw_init() As Boolean
            RichLogs("OK", Color.GreenYellow, True, True)
            ProcessLog("Setup device parametres...")
            RichLogs("Setup device parametres...", Color.White)
            If xsend(Cmd.SETUP_HW_INIT_PARAMS) Then
                Return send_param(BitConverter.GetBytes(&H0))
            Else
                Return False
            End If
        End Function
        Private Function get_expire_date() As Byte()
            Dim res = send_devctrl(Cmd.GET_EXPIRE_DATE)
            If res.Length > 0 Then
                If Status() = 0 Then
                    Return res
                End If
            End If
            Return New Byte() {}
        End Function
        Private Function set_reset_key(Optional ByVal key As Integer = &H68) As Boolean
            Return BitConverter.ToBoolean(send_devctrl(Cmd.SET_RESET_KEY, BitConverter.GetBytes(key)), 0)
        End Function
        Public Function set_checksum_level(Optional ByVal level As Integer = &H0) As Boolean
            Return BitConverter.ToBoolean(send_devctrl(Cmd.SET_CHECKSUM_LEVEL, BitConverter.GetBytes(level)), 0)
        End Function
        Public Function get_connection_agent() As Byte()
            Dim res = send_devctrl(Cmd.GET_CONNECTION_AGENT)
            If res.Length > 0 Then
                If Status() = 0 Then
                    Return res
                End If
            End If
            Return New Byte() {}
        End Function
        Private Function send_emi(ByVal emi() As Byte) As Boolean
            If Not xsend(Cmd.INIT_EXT_RAM) Then
                Return False
            End If
            If Status() <> &H0 Then
                Return False
            End If
            If Not xsend(BitConverter.GetBytes(emi.Length)) Then
                Return False
            End If
            If Not send_param(emi) Then
                Return False
            End If
            Return True
        End Function
        Public Function boot_tov3(at_address As Long, da As Byte()) As Boolean
            Dim param As Byte() = BitConverter.GetBytes(at_address).Concat(BitConverter.GetBytes(CLng(da.Length))).ToArray()
            Dim pkt1 As Byte() = BitConverter.GetBytes(CUInt(Cmd.MAGIC)).Concat(BitConverter.GetBytes(&H1)).Concat(BitConverter.GetBytes(param.Length)).ToArray()
            If Not xsend(CInt(Cmd.BOOT_TO)) Then
                Return False
            End If
            If Not winUsb.writemtk(pkt1) Then
                Return False
            End If
            If Not winUsb.writemtk(param) Then
                Return False
            End If
            If Not send_datav3(da) Then
                Return False
            End If
            Return True
        End Function
        Public Function send_datav3(data As Byte(), Optional packetsize As Integer = &H200000) As Boolean
            Dim pkt2 As Byte() = BitConverter.GetBytes(CUInt(Cmd.MAGIC)).Concat(BitConverter.GetBytes(&H10)).Concat(BitConverter.GetBytes(data.Length)).ToArray()
            Console.WriteLine("usbwrite")
            If winUsb.writemtk(pkt2) Then
                Dim bytestowrite = data.Length
                Dim pos = 0
                While bytestowrite > 0
                    If winUsb.writemtk(data.Skip(pos).Take(Math.Min(64, bytestowrite)).ToArray()) Then
                        pos += 64
                        bytestowrite -= 64
                        ProcessBar1(pos, data.Length)
                    End If
                End While
                Delay(0.5)
                Return True
            End If
            Return False
        End Function
        Private Function boot_to(ByVal addr As Long, ByVal da() As Byte, Optional ByVal display As Boolean = True, Optional ByVal timeout As Double = 0.05) As Boolean
            If Not xsend(Cmd.BOOT_TO) Then
                Return False
            End If
            If Status() <> 0 Then
                Return False
            End If
            Dim param() As Byte = BitConverter.GetBytes(addr).Concat(BitConverter.GetBytes(CLng(da.Length))).ToArray()
            Dim magic() As Byte = BitConverter.GetBytes(Cmd.MAGIC).Concat(BitConverter.GetBytes(CInt(DataType.DT_PROTOCOL_FLOW))).Concat(BitConverter.GetBytes(param.Length)).ToArray()
            If Not winUsb.writemtk(magic) Then
                Return False
            End If
            If Not winUsb.writemtk(param) Then
                Return False
            End If
            If Not send_data(da) Then
                Return False
            End If
            Delay(timeout)
            Dim statuss As Integer = -1
            Try
                statuss = Me.Status()
            Catch
                If statuss = -1 Then
                    RichLogs("stage wasn't executed", Color.Red, False, True)
                Else
                    RichLogs(" error on boot:", Color.White)
                    RichLogs($"0x{statuss:X}", Color.Red, True, True)
                End If
                Return False
            End Try
            If statuss = &H434E5953 OrElse statuss = &H0 Then
                Return True
            End If
            Return False
        End Function
        Private Function send_data(ByVal data() As Byte) As Boolean
            Dim sdata = BitConverter.GetBytes(Cmd.MAGIC).Concat(BitConverter.GetBytes(CInt(DataType.DT_PROTOCOL_FLOW))).Concat(BitConverter.GetBytes(data.Length)).ToArray()
            If Not winUsb.writemtk(sdata) Then
                Return False
            End If
            Dim bytestowrite As Integer = data.Length
            Dim pos As Integer = 0
            Do While bytestowrite > 0
                Dim dsize As Integer = Math.Min(bytestowrite, winUsb.devices.max_to_write) '8192
                If Not winUsb.writemtk(data.Skip(pos).Take(dsize).ToArray()) Then
                    Return False
                End If
                pos += dsize
                bytestowrite -= dsize
            Loop
            Dim status As Integer = Me.Status()
            If status = 0 Then
                Return True
            Else
                Return False
            End If
        End Function
        Public Function reinit(Optional ByVal display As Boolean = False) As Boolean
            Dim fy = get_ram_info()
            daconfig.sram = fy.Item1
            daconfig.dram = fy.Item2
            emmc = get_emmc_info(display)
            If emmc IsNot Nothing AndAlso emmc.user_size <> 0 Then
                daconfig.flashtype = "emmc"
                daconfig.flashsize = emmc.user_size
                daconfig.rpmbsize = emmc.rpmb_size
                daconfig.boot1size = emmc.boot1_size
                daconfig.boot2size = emmc.boot2_size
                Return True
            End If
            nand = get_nand_info(display)
            If nand IsNot Nothing AndAlso nand.type <> 0 Then
                daconfig.flashtype = "nand"
                daconfig.flashsize = nand.total_size
                daconfig.rpmbsize = 0
                daconfig.boot1size = &H400000
                daconfig.boot2size = &H400000
                Return True
            End If
            nor = get_nor_info(display)
            If nor IsNot Nothing AndAlso nor.type <> 0 Then
                daconfig.flashtype = "nor"
                daconfig.flashsize = nor.available_size
                daconfig.rpmbsize = 0
                daconfig.boot1size = &H400000
                daconfig.boot2size = &H400000
                Return True
            End If
            ufs = get_ufs_info(display)
            If ufs IsNot Nothing AndAlso ufs.block_size <> 0 Then
                daconfig.flashtype = "ufs"
                daconfig.flashsize = ufs.lu0_size
                daconfig.rpmbsize = ufs.lu1_size
                daconfig.boot1size = ufs.lu1_size
                daconfig.boot2size = ufs.lu2_size
                Return True
            End If
            Return True
        End Function
        Private Function get_emmc_info(Optional ByVal display As Boolean = False) As EmmcInfo
            Dim resp = send_devctrl(Cmd.GET_EMMC_INFO)
            If resp.Length > 0 AndAlso Status() = &H0 Then
                emmc = New EmmcInfo() With {
                    .type = BitConverter.ToInt32(resp, 0),
                    .block_size = BitConverter.ToInt32(resp, 4),
                    .boot1_size = BitConverter.ToInt64(resp, 8),
                    .boot2_size = BitConverter.ToInt64(resp, 16),
                    .rpmb_size = BitConverter.ToInt64(resp, 24),
                    .gp1_size = BitConverter.ToInt64(resp, 32),
                    .gp2_size = BitConverter.ToInt64(resp, 40),
                    .gp3_size = BitConverter.ToInt64(resp, 48),
                    .gp4_size = BitConverter.ToInt64(resp, 56),
                    .user_size = BitConverter.ToInt64(resp, 64),
                    .cid = resp.Skip(72).Take(16).ToArray(),
                    .fwver = BitConverter.ToInt64(resp, 88),
                    .lftime = resp.Skip(96).Take(1).ToArray(),
                    .slc = resp.Skip(97).Take(1).ToArray(),
                    .mlc = resp.Skip(99).Take(1).ToArray(),
                    .vid = resp.Skip(72).Take(1).ToArray()
                }
                If emmc.type <> 0 AndAlso display Then
                    RichLogs("Hardware info", Color.White, True, True)
                    RichLogs(" ⦁ Storage type : ", Color.White)
                    RichLogs("EMMC", Color.DeepSkyBlue, True, True)
                    RichLogs(" ⦁ Manufacturer ID : ", Color.White)
                    RichLogs("0x" & emmc.vid.BytesToString().ToUpper, Color.DeepSkyBlue, True)
                    RichLogs(" - " & StorageID(emmc.vid.BytesToString().ToUpper), Color.DeepSkyBlue, True, True)
                    RichLogs(" ⦁ Product name : ", Color.White)
                    RichLogs(Encoding.UTF8.GetString(emmc.cid, 3, 6), Color.DeepSkyBlue, True, True)
                    RichLogs(" ⦁ Boot 1 : ", Color.White)
                    RichLogs(GetFileSize(emmc.boot1_size), Color.DeepSkyBlue, True, True)
                    RichLogs(" ⦁ Boot 2 : ", Color.White)
                    RichLogs(GetFileSize(emmc.boot2_size), Color.DeepSkyBlue, True, True)
                    RichLogs(" ⦁ RPMB : ", Color.White)
                    RichLogs(GetFileSize(emmc.rpmb_size), Color.DeepSkyBlue, True, True)
                    RichLogs(" ⦁ Userarea : ", Color.White)
                    RichLogs(GetFileSize(emmc.user_size), Color.DeepSkyBlue, True, True)
                    RichLogs(" ⦁ Emmc Cid : ", Color.White)
                    RichLogs(emmc.cid.BytesToString(), Color.DeepSkyBlue, True, True)
                    writesetting("cid", emmc.cid.BytesToString())
                    RichLogs("Emmc health info", Color.White, True, True)
                    RichLogs($" ⦁ Pre EOL Information : 0x{emmc.lftime.BytesToString()} ", Color.White, False, False)
                    RichLogs(oldstorage(emmc.lftime.BytesToString()), Color.DeepSkyBlue, True, True)
                    RichLogs($" ⦁ Estimation of the device lifetime (SLC) : 0x{emmc.slc.BytesToString()} ", Color.White)
                    RichLogs(storagescl(emmc.slc.BytesToString()), Color.DeepSkyBlue, True, True)
                    RichLogs($" ⦁ Estimation of the device lifetime (MLC) : 0x{emmc.mlc.BytesToString()} ", Color.White)
                    RichLogs(storagescl(emmc.mlc.BytesToString()), Color.DeepSkyBlue, True, True)
                End If
                mtk.config.pagesize = 512
                mtk.daloader.daconfig.pagesize = 512
                mtk.daloader.daconfig.flashsize = emmc.user_size
                Return emmc
            End If
            Return Nothing
        End Function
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
        Public Function get_ufs_info(Optional ByVal display As Boolean = False) As UfsInfo
            Dim resp = send_devctrl(Cmd.GET_UFS_INFO)
            If resp.Length > 0 AndAlso Status() = &H0 Then
                ufs = New UfsInfo With {
                    .type = BitConverter.ToInt32(resp, 0),
                    .block_size = BitConverter.ToInt32(resp, 4),
                    .lu2_size = BitConverter.ToInt64(resp, 8),
                    .lu1_size = BitConverter.ToInt64(resp, 16),
                    .lu0_size = BitConverter.ToInt64(resp, 24)
                }
                Dim buf() As Byte = resp.Skip(32).ToArray()
                ufs.cid = buf.Take(16).ToArray()
                ufs.fwver = buf.Skip(22).Take(4).ToArray()
                ufs.serial = buf.Skip(30).Take(12).ToArray()
                If ufs.type <> 0 AndAlso display Then
                    RichLogs("Hardware info", Color.White, True, True)
                    RichLogs(" ⦁ Storage type : ", Color.White)
                    RichLogs("UFS", Color.DeepSkyBlue, True, True)
                    RichLogs(" ⦁ Manufacturer ID : ", Color.White)
                    RichLogs($"0x{ufs.cid(0):x}", Color.DeepSkyBlue, True)
                    RichLogs(" - " & emmcid($"0x{ufs.cid(0):x}"), Color.DeepSkyBlue, True, True)
                    RichLogs(" ⦁ Product name : ", Color.White)
                    RichLogs(Encoding.UTF8.GetString(ufs.cid.Skip(2).ToArray()), Color.DeepSkyBlue, True, True)
                    RichLogs(" ⦁ UFS Serial : ", Color.White)
                    RichLogs($"0x{ufs.serial.BytesToString()}", Color.DeepSkyBlue, True, True)
                    RichLogs(" ⦁ UFS LUN 0 : ", Color.White)
                    RichLogs(GetFileSize(ufs.lu0_size), Color.DeepSkyBlue, True, True)
                    RichLogs(" ⦁ UFS LUN 1 : ", Color.White)
                    RichLogs(GetFileSize(ufs.lu1_size), Color.DeepSkyBlue, True, True)
                    RichLogs(" ⦁ UFS LUN 2 : ", Color.White)
                    RichLogs(GetFileSize(ufs.lu2_size), Color.DeepSkyBlue, True, True)
                    RichLogs(" ⦁ UFS Block : ", Color.White)
                    RichLogs($"0x{ufs.block_size:x}", Color.DeepSkyBlue, True, True)
                    RichLogs(" ⦁ UFS CID : ", Color.White)
                    RichLogs(ufs.cid.BytesToString(), Color.DeepSkyBlue, True, True)
                    writesetting("cid", ufs.cid.BytesToString())
                End If
                mtk.config.pagesize = 4096
                mtk.daloader.daconfig.pagesize = CInt(ufs.block_size)
                mtk.daloader.daconfig.flashsize = ufs.lu0_size
                Return ufs
            End If
            Return Nothing
        End Function
        Public Function emmcid(ByVal s As String) As String
            s = s.ToLowerInvariant()
            If s = "0xa8" Then
                Return "UNKOWN"
            ElseIf s = "0x15" Or s = "0x1ce" Or s = "0xce" Then
                Return "SAMSUNG"
            ElseIf s = "0x15" Or s = "0x11" Or s = "0x198" Then
                Return "Toshiba"
            ElseIf s = "0x90" Or s = "0x1ad" Then
                Return "SkHynix"
            ElseIf s = "0x88" Then
                Return "Foresee"
            ElseIf s = "0x9d" Then
                Return "ISSI"
            ElseIf s = "0xfe" Or s = "0x12c" Or s = "0x02c" Or s = "0x13" Then
                Return "Micron"
            ElseIf s = "0x02" Or s = "0x45" Then
                Return "SanDisk"
            ElseIf s = "0x70" Or s = "0x79" Then
                Return "Kingston"
            Else
                Return "Leahkinn"
            End If
        End Function
        Private Function get_ram_info() As (RamInfo, RamInfo)
            Console.WriteLine($"wait ram_info...")
            Dim respons = send_devctrl(Cmd.GET_RAM_INFO)
            If respons Is Nothing Then
                Return (Nothing, Nothing)
            End If
            If respons.Length > 0 AndAlso Status() = &H0 Then
                RichLogs("Get Ram info", Color.White, True, True)
                sram = New RamInfo()
                dram = New RamInfo()
                If respons.Length = 24 Then
                    Dim unpackmain = StructConverter.Unpack("<IIIIII", respons)
                    sram.Type = CUInt(unpackmain(0))
                    sram.BaseAddress = CUInt(unpackmain(1))
                    sram.Size_Conflict = CUInt(unpackmain(2))
                    dram.Type = CUInt(unpackmain(3))
                    dram.BaseAddress = CUInt(unpackmain(4))
                    dram.Size_Conflict = CUInt(unpackmain(5))
                ElseIf respons.Length = 48 Then
                    Dim unpackmain = StructConverter.Unpack("<QQQQQQ", respons)
                    sram.Type = Convert.ToUInt64(unpackmain(0))
                    sram.BaseAddress = Convert.ToUInt64(unpackmain(1))
                    sram.Size_Conflict = Convert.ToUInt64(unpackmain(2))
                    dram.Type = Convert.ToUInt64(unpackmain(3))
                    dram.BaseAddress = Convert.ToUInt64(unpackmain(4))
                    dram.Size_Conflict = Convert.ToUInt64(unpackmain(5))
                End If
                RichLogs(" ⦁ Int Sram : ", Color.White)
                RichLogs(GetFileSize(sram.Size_Conflict), Color.DeepSkyBlue, True, True)
                RichLogs(" ⦁ Int Dram : ", Color.White)
                RichLogs(GetFileSize(dram.Size_Conflict), Color.DeepSkyBlue, True, True)
                Return (sram, dram)
            End If
            Return (Nothing, Nothing)
        End Function
        Private Function get_nand_info(Optional ByVal display As Boolean = True) As NandInfo
            Console.WriteLine($"wait nand_info...")
            Dim respons = send_devctrl(Cmd.GET_NAND_INFO)
            If respons.Length > 0 AndAlso Status() = &H0 Then
                nand = New NandInfo With {
                    .type = BitConverter.ToInt32(respons, 0),
                    .page_size = BitConverter.ToInt32(respons, 4),
                    .block_size = BitConverter.ToInt32(respons, 8),
                    .spare_size = BitConverter.ToInt32(respons, 12),
                    .total_size = BitConverter.ToInt64(respons, 16),
                    .available_size = BitConverter.ToInt64(respons, 24),
                    .nand_bmt_exist = respons(32),
                    .nand_id = respons.Skip(33).Take(12).ToArray()
                }
                If nand.type <> 0 AndAlso display Then
                    Console.WriteLine($"NAND Pagesize: {nand.page_size:X}")
                    Console.WriteLine($"NAND Blocksize: {nand.block_size:X}")
                    Console.WriteLine($"NAND Sparesize: {nand.spare_size:X}")
                    Console.WriteLine($"NAND Total size: {nand.total_size:X}")
                    Console.WriteLine($"NAND Avail: {nand.available_size:X}")
                    Console.WriteLine($"NAND ID: {BitConverter.ToString(nand.nand_id).Replace("-", "")}")
                End If
                Return nand
            End If
            Return Nothing
        End Function
        Private Function get_nor_info(Optional ByVal display As Boolean = True) As NorInfo
            Console.WriteLine($"wait nor_info...")
            Dim respons = send_devctrl(Cmd.GET_NOR_INFO)
            If respons.Length > 0 AndAlso Status() = &H0 Then
                nor = New NorInfo With {
                    .type = BitConverter.ToInt32(respons, 0),
                    .page_size = BitConverter.ToInt32(respons, 4),
                    .available_size = BitConverter.ToInt64(respons, 8)
                }
                Return nor
            End If
            Return Nothing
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

        Public Function getstorage(ByVal parttype As Object, ByVal length As Long) As (Integer, Object, Long)
            Dim storage As Integer = 1
            If daconfig.flashtype = "nor" Then
                storage = DaStorage.MTK_DA_STORAGE_NOR
            ElseIf daconfig.flashtype = "nand" Then
                storage = DaStorage.MTK_DA_STORAGE_NAND
            ElseIf daconfig.flashtype = "ufs" Then
                storage = DaStorage.MTK_DA_STORAGE_UFS
                If parttype Is DirectCast(EmmcPartitionType.MTK_DA_EMMC_PART_USER, Object) Then
                    parttype = UFSPartitionType.UFS_LU3
                End If
            ElseIf daconfig.flashtype = "sdc" Then
                storage = DaStorage.MTK_DA_STORAGE_SDMMC
            Else
                storage = DaStorage.MTK_DA_STORAGE_EMMC
            End If
            Dim partInfo = partitiontype_and_size(storage, parttype, length)
            Return partInfo
        End Function
        Public Function partitiontype_and_size(Optional ByVal storage As Integer = 0, Optional ByVal parttype As Object = Nothing, Optional ByVal length As Long = 0) As (Integer, Object, Long)
            If storage = DaStorage.MTK_DA_STORAGE_EMMC OrElse storage = DaStorage.MTK_DA_STORAGE_SDMMC Then
                storage = 1
                If parttype Is Nothing OrElse DirectCast(parttype, String) = "user" Then
                    parttype = EmmcPartitionType.MTK_DA_EMMC_PART_USER
                ElseIf DirectCast(parttype, String) = "boot1" Then
                    parttype = EmmcPartitionType.MTK_DA_EMMC_PART_BOOT1
                    If daconfig.flashtype = "emmc" Then
                        length = Math.Min(length, emmc.boot1_size)
                    End If
                ElseIf DirectCast(parttype, String) = "boot2" Then
                    parttype = EmmcPartitionType.MTK_DA_EMMC_PART_BOOT2
                    If daconfig.flashtype = "emmc" Then
                        length = Math.Min(length, emmc.boot2_size)
                    End If
                ElseIf DirectCast(parttype, String) = "gp1" Then
                    parttype = EmmcPartitionType.MTK_DA_EMMC_PART_GP1
                    If daconfig.flashtype = "emmc" Then
                        length = Math.Min(length, emmc.gp1_size)
                    End If
                ElseIf DirectCast(parttype, String) = "gp2" Then
                    parttype = EmmcPartitionType.MTK_DA_EMMC_PART_GP2
                    If daconfig.flashtype = "emmc" Then
                        length = Math.Min(length, emmc.gp2_size)
                    End If
                ElseIf DirectCast(parttype, String) = "gp3" Then
                    parttype = EmmcPartitionType.MTK_DA_EMMC_PART_GP3
                    If daconfig.flashtype = "emmc" Then
                        length = Math.Min(length, emmc.gp3_size)
                    End If
                ElseIf DirectCast(parttype, String) = "gp4" Then
                    parttype = EmmcPartitionType.MTK_DA_EMMC_PART_GP4
                    If daconfig.flashtype = "emmc" Then
                        length = Math.Min(length, emmc.gp4_size)
                    End If
                ElseIf DirectCast(parttype, String) = "rpmb" Then
                    parttype = EmmcPartitionType.MTK_DA_EMMC_PART_RPMB
                    If daconfig.flashtype = "emmc" Then
                        length = Math.Min(length, emmc.rpmb_size)
                    End If
                Else
                    Return (0, Nothing, 0)
                End If
            ElseIf storage = DaStorage.MTK_DA_STORAGE_UFS Then
                If parttype Is Nothing OrElse DirectCast(parttype, String) = "lu3" OrElse DirectCast(parttype, String) = "user" Then
                    parttype = UFSPartitionType.UFS_LU3
                    length = Math.Min(length, ufs.lu0_size)
                ElseIf DirectCast(parttype, String) = "lu1" OrElse DirectCast(parttype, String) = "boot1" Then
                    parttype = UFSPartitionType.UFS_LU1
                    length = Math.Min(length, ufs.lu1_size)
                ElseIf DirectCast(parttype, String) = "lu2" OrElse DirectCast(parttype, String) = "boot2" Then
                    parttype = UFSPartitionType.UFS_LU2
                    length = Math.Min(length, ufs.lu2_size)
                ElseIf DirectCast(parttype, String) = "lu4" OrElse DirectCast(parttype, String) = "rpmb" Then
                    parttype = UFSPartitionType.UFS_LU4
                    length = Math.Min(length, ufs.lu2_size)
                Else
                    Return (0, Nothing, 0)
                End If
            ElseIf {DaStorage.MTK_DA_STORAGE_NAND, DaStorage.MTK_DA_STORAGE_NAND_MLC, DaStorage.MTK_DA_STORAGE_NAND_SLC, DaStorage.MTK_DA_STORAGE_NAND_TLC, DaStorage.MTK_DA_STORAGE_NAND_SPI, DaStorage.MTK_DA_STORAGE_NAND_AMLC}.Contains(storage) Then
                parttype = EmmcPartitionType.MTK_DA_EMMC_PART_USER
                length = Math.Min(length, CLng(nand.total_size))
            ElseIf {DaStorage.MTK_DA_STORAGE_NOR, DaStorage.MTK_DA_STORAGE_NOR_PARALLEL, DaStorage.MTK_DA_STORAGE_NOR_SERIAL}.Contains(storage) Then
                parttype = EmmcPartitionType.MTK_DA_EMMC_PART_USER
                length = Math.Min(length, CLng(nor.available_size))
            End If
            Return (storage, parttype, length)
        End Function
    End Class

End Namespace
Public Module Settings
    Public paramfile As String = CurDir() & "/data/misc/settings.json"
    Public logpath As String = CurDir() & "/data/misc"
    Public Function loadsetting(key As String) As String
        If IO.File.Exists(paramfile) Then
            Try
                Dim fileContent As String = IO.File.ReadAllText(paramfile)
                Dim paramsetting As Dictionary(Of String, String) = JsonConvert.DeserializeObject(Of Dictionary(Of String, String))(fileContent)
                If paramsetting IsNot Nothing AndAlso paramsetting.ContainsKey(key) Then
                    Return paramsetting(key)
                End If
            Catch ex As Exception

            End Try
        End If

        Return Nothing
    End Function
    Public Function writesetting(key As String, value As String) As Boolean
        Try
            Dim paramsetting As New Dictionary(Of String, String)()
            If Not Directory.Exists(logpath) Then
                Directory.CreateDirectory(logpath)
            End If
            If IO.File.Exists(paramfile) Then
                Try
                    Dim fileContent As String = IO.File.ReadAllText(paramfile)
                    Dim existingSettings As Dictionary(Of String, String) = JsonConvert.DeserializeObject(Of Dictionary(Of String, String))(fileContent)
                    If existingSettings IsNot Nothing Then
                        paramsetting = existingSettings
                    End If
                Catch ex As Exception
                End Try
            End If
            paramsetting(key) = value
            Dim jsonString As String = JsonConvert.SerializeObject(paramsetting)
            IO.File.WriteAllText(paramfile, jsonString)
            Return True

        Catch ex As Exception
            Return False
        End Try
    End Function
End Module
Public Module HexHelper
    Public Function hexlify(data As Byte()) As String
        If data Is Nothing Then
            Return ""
        End If
        Dim sb As New StringBuilder(data.Length * 2)
        For Each b As Byte In data
            sb.Append(b.ToString("x2"))
        Next
        Return sb.ToString()
    End Function
End Module
