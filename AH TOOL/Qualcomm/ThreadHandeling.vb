Imports System.IO
Imports System.IO.Compression
Imports System.Runtime.InteropServices
Imports System.Text
Imports System.Xml
Imports AH_Tools.AH_Tools.Qualcomm.config
Imports AH_Tools.AH_Tools.Qualcomm.gptdata
Imports AH_Tools.AH_Tools.Qualcomm.libary
Imports AH_Tools.AH_Tools.usb
Imports AH_Tools.ColokToolUI
Imports Newtonsoft.Json.Linq
Imports gpt = AH_Tools.AH_Tools.Qualcomm.libary.gpt
Imports gptsettings = AH_Tools.AH_Tools.Qualcomm.libary.gptsettings

Namespace AH_Tools.Qualcomm
    Public Class ThreadHandeling
        Public sahara As sahara
        Public xml As xmlparse
        Public pkt As firehose_pkt
        Public flash As flashprogramer
        Private partentries As (Byte(), gpt)
        Private generat As GeneratXml
        Public Sub New()
            xml = New xmlparse()
            pkt = New firehose_pkt()
            flash = New flashprogramer(xml, pkt)
            generat = New GeneratXml()
        End Sub
        Private portcom As String
        Private Function sett_usbport(ByVal port As String, ByVal time As Integer) As Boolean
            winUsb.IsClose()
            If winUsb.Open(port, time) Then
                Return True
            Else
                RichLogs("Failed", Color.Red, True, False)
                Return False
            End If
        End Function
        Public Sub set_configs(ByVal pbl As SAHARA_PBL_INFO, Optional ByVal skip As Boolean = False)
            sahara = New sahara(skip)
        End Sub
        Public Function Get_gpt()
            gptlist.active_a = 0
            gptlist.active_b = 0
            gptefi.uefi = New List(Of gptefi)()
            gptlist.gptpartlist = New List(Of gptlist)()
            RichLogs($"Getting Partition List...", Color.White)
            For lun As Integer = 0 To qualcom.maxlun - 1
                partentries = get_gpt_partition(lun, New gptsettings())
                If partentries.Item1 Is Nothing And partentries.Item2 Is Nothing Then
                    RichLogs("Failed", Color.Red, True, True)
                    Exit For
                Else
                    gptlist.gptpartlist.Add(New gptlist(gptefi.uefi))
                    ProcessBar1(lun, qualcom.maxlun - 1)
                End If
            Next lun
            If partentries.Item1 Is Nothing And partentries.Item2 Is Nothing Then
                Return False
            End If
            If qualcom.sector_size = 512 Then
                RichLogs("OK ", Color.GreenYellow, True)
                RichLogs("[", Color.White)
                RichLogs(partentries.Item2.partentries.Count, Color.White)
                RichLogs("] ", Color.White, False, True)
            Else
                RichLogs("OK ", Color.GreenYellow, True)
                RichLogs("[", Color.White)
                RichLogs("128", Color.White)
                RichLogs("] ", Color.White, False, True)
            End If
            Return True
        End Function
        Public Function getconfiguration(ByVal portcom As String) As Boolean
            Me.portcom = portcom
            set_configs(New SAHARA_PBL_INFO())
            ProcessLog("Connect to Device...")
            RichLogs($"Connect to Device...", Color.White)
            If Not winUsb.Open(portcom, 10) Then
                RichLogs("Failed", Color.Red, True, True)
                Return False
            End If
            RichLogs("OK", Color.GreenYellow, True, True)
            If sahara.sahara_start() Then
                If Not sett_usbport(portcom, 20) Then
                    Return False
                End If
                If flash.flashing_loader() Then
                    Return sett_usbport(portcom, 50) '100
                End If
            End If
            Return False
        End Function
        Public Function get_gpt_partition(ByVal lun As Integer, ByVal settings As gptsettings) As (Byte(), gpt)
            partentries = flash.get_gpt(lun, settings)
            If partentries.Item1 Is Nothing And partentries.Item2 Is Nothing Then
                Return (Nothing, Nothing)
            Else
                Return partentries
            End If
        End Function
        Private Function deteckpartition(ByVal partname As String) As (Boolean, String, Long, Integer, Long)
            If partentries.Item1 Is Nothing And partentries.Item2 Is Nothing Then
                Return (False, String.Empty, -1, -1, -1)
            End If
            For Each partlist In gptlist.gptpartlist
                For Each pa In partlist.partition
                    If pa.label = partname Then
                        Return (True, pa.label, Long.Parse(pa.start_sector), pa.physical_partition_number, Long.Parse(pa.num_partition_sectors))
                    End If
                Next pa
            Next partlist
            Return (False, String.Empty, -1, -1, -1)
        End Function
        Public Function read_sytem_info(Optional display As Boolean = True) As Boolean
            Dim romname As String = String.Join("_", DateTime.Parse(DateTime.Now.ToString()).ToString().Split(Path.GetInvalidFileNameChars()))
            If display Then
                RichLogs("Getting device Info...", Color.White, False, False)
            End If
            Try
                For Each partname As String In New List(Of String)() From {"boot_a", "recovery"}
                    Dim tuple = deteckpartition(partname)
                    Dim value As Boolean = tuple.Item1
                    Dim sector As Long = tuple.Item3
                    Dim sectors As Long = tuple.Item5
                    Dim ps As Integer = tuple.Item4
                    If value Then
                        Dim readf = flash.cmd_read_buffer(ps, $"{sector}", sectors)
                        Dim databytes As Byte() = readf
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
                            'Dim baseAddr As UInteger = CUInt(header.kernel_addr - &H8000)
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
            Catch ex As Exception
                RichLogs("failed", Color.Red, True, True)
                Return False
            End Try
        End Function
        Public Shared Function androidver(ver As String) As String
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
        Public Shared Function get_number_of_pages(imageSize As Long, pageSize As Long) As Long
            Return (imageSize + pageSize - 1) \ pageSize
        End Function
        Private Shared Function unpack_reader(Of T)(reader As BinaryReader) As T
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
        Public Function printpartition(ByVal DatalistView As DataGridView) As Boolean
            RichLogs($"Loading partition table... ", Color.White)
            If partentries.Item1 Is Nothing And partentries.Item2 Is Nothing Then
                RichLogs("Failed", Color.Red, True, True)
                Return False
            End If
            For Each partlist In gptlist.gptpartlist
                For Each partition As gptefi In partlist.partition
                    DatalistView.BeginInvoke(CType(Sub()
                                                       DatalistView.Rows.Add(False, partition.label, partition.filename, Passhex(Hex(partition.start_sector)), Passhex(Hex(partition.num_partition_sectors)), GetFileSize(partition.start_sector), partition.physical_partition_number, partition.filename, partition.start_sector, partition.num_partition_sectors)
                                                   End Sub, Action))
                Next partition
                Exit For
            Next partlist
            RichLogs("OK", Color.GreenYellow, True, True)
            Return True
        End Function
        Public Function oneclicker(ByVal xml As String, ByVal autoreboot As Boolean) As Boolean
            Dim lastpatch As Integer = 0
            Dim fistpatch As Integer = 0
            Dim xmlTextReader As New XmlTextReader(New StringReader(xml))
            Do While xmlTextReader.Read()
                If xmlTextReader.NodeType = XmlNodeType.Element AndAlso xmlTextReader.Name = "patch" Then
                    Dim filename As String = xmlTextReader.GetAttribute("filename")
                    If filename.ToUpper() = "DISK" Then
                        lastpatch += 1
                    End If
                End If
            Loop
            xmlTextReader = New XmlTextReader(New StringReader(xml))
            Do While xmlTextReader.Read()
                If xmlTextReader.NodeType = XmlNodeType.Element AndAlso xmlTextReader.Name = "patch" Then
                    Dim sector_size As String = xmlTextReader.GetAttribute("SECTOR_SIZE_IN_BYTES")
                    Dim byte_offset As String = xmlTextReader.GetAttribute("byte_offset")
                    Dim filename As String = xmlTextReader.GetAttribute("filename")
                    Dim physical_partition_number As String = xmlTextReader.GetAttribute("physical_partition_number")
                    Dim size_in_bytes As String = xmlTextReader.GetAttribute("size_in_bytes")
                    Dim start_sector As String = xmlTextReader.GetAttribute("start_sector")
                    Dim value As String = xmlTextReader.GetAttribute("value")
                    Dim what As String = xmlTextReader.GetAttribute("what")
                    If filename.ToUpper() = "DISK" Then
                        Dim pkts As String = flash.pkt.pkt_patch(sector_size, byte_offset, filename, physical_partition_number, size_in_bytes, start_sector, value, what)
                        fistpatch += 1
                        If fistpatch = 1 Then
                            RichLogs(qualcom.process & "... ", Color.White)
                        End If
                        If flash.writefast(pkts) Then
                            ProcessBar1(fistpatch, lastpatch)
                        Else
                            RichLogs("Failed", Color.Red, True, True)
                            Exit Do
                        End If
                        If fistpatch = lastpatch Then
                            RichLogs("OK", Color.GreenYellow, True, True)
                        End If
                    End If
                ElseIf xmlTextReader.NodeType = XmlNodeType.Element AndAlso xmlTextReader.Name = "erase" Then
                    Dim sector_size As String = xmlTextReader.GetAttribute("SECTOR_SIZE_IN_BYTES")
                    Dim num_partition_sectors As String = xmlTextReader.GetAttribute("num_partition_sectors")
                    Dim physical_partition_number As String = xmlTextReader.GetAttribute("physical_partition_number")
                    Dim start_sector As String = xmlTextReader.GetAttribute("start_sector")
                    Dim label As String = xmlTextReader.GetAttribute("label")
                    Dim pkterase As String = flash.pkt.pkt_erase(sector_size, num_partition_sectors, physical_partition_number, start_sector)
                    RichLogs($"Formating ", Color.White)
                    RichLogs($"{label}", Color.DeepSkyBlue, True)
                    RichLogs("...", Color.White)
                    If flash.writefast(pkterase) Then
                        RichLogs("OK", Color.GreenYellow, True, True)
                    Else
                        RichLogs("Failed", Color.Red, True, True)
                    End If
                ElseIf xmlTextReader.NodeType = XmlNodeType.Element AndAlso xmlTextReader.Name = "program" Then
                    Dim sector_size As String = xmlTextReader.GetAttribute("SECTOR_SIZE_IN_BYTES")
                    Dim num_partition_sectors As String = xmlTextReader.GetAttribute("num_partition_sectors")
                    Dim filename As String = xmlTextReader.GetAttribute("filename")
                    Dim physical_partition_number As String = xmlTextReader.GetAttribute("physical_partition_number")
                    Dim label As String = xmlTextReader.GetAttribute("label")
                    Dim start_sector As String = xmlTextReader.GetAttribute("start_sector")
                    If String.IsNullOrEmpty(filename) Then
                        RichLogs($"Formating ", Color.White)
                        RichLogs($"{label}", Color.DeepSkyBlue, True)
                        RichLogs("...", Color.White)
                        If flash.cmd_erase_part(sector_size, physical_partition_number, $"{start_sector}", num_partition_sectors) Then
                            RichLogs("OK", Color.GreenYellow, True, True)
                        Else
                            RichLogs("Failed", Color.Red, True, True)
                        End If
                    Else
                        RichLogs($"Writing ", Color.White)
                        RichLogs($"{label}", Color.DeepSkyBlue, False)
                        RichLogs("...", Color.White)
                        Dim filedata() As Byte = User_Services.programsdata(User_List.Brand, User_List.Devices & " " & User_List.Model, filename)
                        If filedata.Length > 1 Then
                            If flash.cmd_write_file(filedata, sector_size, physical_partition_number, start_sector) Then
                                RichLogs("OK", Color.GreenYellow, True, True)
                            Else
                                RichLogs("Failed", Color.Red, True, True)
                            End If
                        Else
                            RichLogs("Failed", Color.Red, True, True)
                        End If
                    End If
                End If
            Loop
            If autoreboot Then
                Return rebbot()
            Else
                Return True
            End If
        End Function
        Public Function erasepartition(ByVal partlist As List(Of String), Optional ByVal reboot As Boolean = False) As Boolean
            RichLogs(Environment.NewLine, Color.Transparent)
            For i As Integer = 0 To partlist.Count - 1
                Dim vx = deteckpartition(partlist(i))
                Dim value As Boolean = vx.Item1
                Dim Partition As String = vx.Item2
                Dim sector As Long = vx.Item3
                Dim lun As Integer = vx.Item4
                Dim sectors As Long = vx.Item5
                If value Then
                    RichLogs($"Formating ", Color.White)
                    RichLogs($"{Partition}", Color.DeepSkyBlue, True)
                    RichLogs("...", Color.White)
                    If flash.cmd_erase_part($"{qualcom.sector_size}", $"{lun}", $"{sector}", $"{sectors}") Then
                        RichLogs("OK", Color.GreenYellow, True, True)
                    Else
                        RichLogs("Failed", Color.Red, True, True)
                    End If

                End If
            Next i
            If reboot Then
                Return rebbot()
            Else
                Return True
            End If
        End Function
        Public Function erasepartition(ByVal xml As String, Optional ByVal reboot As Boolean = False) As Boolean
            RichLogs(Environment.NewLine, Color.Transparent)
            Dim xmlTextReader As New XmlTextReader(New StringReader(xml))
            Do While xmlTextReader.Read()
                If xmlTextReader.NodeType = XmlNodeType.Element AndAlso xmlTextReader.Name = "program" Then
                    Dim sector_size As String = xmlTextReader.GetAttribute("SECTOR_SIZE_IN_BYTES")
                    Dim num_partition_sectors As String = xmlTextReader.GetAttribute("num_partition_sectors")
                    Dim filename As String = xmlTextReader.GetAttribute("filename")
                    Dim physical_partition_number As String = xmlTextReader.GetAttribute("physical_partition_number")
                    Dim label As String = xmlTextReader.GetAttribute("label").ToLower()
                    Dim start_sector As String = xmlTextReader.GetAttribute("start_sector")
                    RichLogs($"Formating ", Color.White)
                    RichLogs($"{label}", Color.DeepSkyBlue, True)
                    RichLogs("...", Color.White)
                    If flash.cmd_erase_part(sector_size, physical_partition_number, start_sector, num_partition_sectors) Then
                        RichLogs("OK", Color.GreenYellow, True, True)
                    Else
                        RichLogs("Failed", Color.Red, True, True)
                    End If
                End If
            Loop
            Return reboot
        End Function
        Public Function performpartition(ByVal sector_size As Integer, ByVal maxlun As Integer) As Boolean
            If sector_size = 512 Then
            End If
            For lun As Integer = 0 To maxlun - 1

            Next lun
            Return False
        End Function
        Public Function need_partition(ByVal partlist As List(Of String), ByVal sourcedir As String, Optional ByVal needbacup As Boolean = False, Optional ByVal reboot As Boolean = False) As Boolean
            RichLogs(Environment.NewLine, Color.Transparent)
            For i As Integer = 0 To partlist.Count - 1
                Dim vx = deteckpartition(partlist(i))
                Dim value As Boolean = vx.Item1
                Dim Partition As String = vx.Item2
                Dim sector As Long = vx.Item3
                Dim lun As Integer = vx.Item4
                Dim sectors As Long = vx.Item5
                If value Then
                    If needbacup Then
                        RichLogs($"Reading ", Color.White)
                        RichLogs($"{Partition}", Color.DeepSkyBlue)
                        RichLogs("...", Color.White)
                        If flash.cmd_read_part($"{sourcedir}/{Partition}.img", lun, $"{sector}", CInt(Math.Truncate(sectors))) Then
                            RichLogs("OK", Color.GreenYellow, True, True)
                        Else
                            RichLogs("Failed", Color.Red, True, True)
                        End If
                    End If
                    RichLogs($"Formating ", Color.White)
                    RichLogs($"{Partition}", Color.DeepSkyBlue, True)
                    RichLogs("...", Color.White)
                    If flash.cmd_erase_part($"{qualcom.sector_size}", $"{lun}", $"{sector}", $"{sectors}") Then
                        RichLogs("OK", Color.GreenYellow, True, True)
                    Else
                        RichLogs("Failed", Color.Red, True, True)
                    End If
                End If
            Next i
            If reboot Then
                Return rebbot()
            Else
                Return True
            End If
        End Function
        Public Function micloud(ByVal partlist As List(Of String), ByVal enable As Boolean, ByVal reboot As Boolean) As Boolean
            RichLogs(Environment.NewLine, Color.Transparent)
            For i As Integer = 0 To partlist.Count - 1
                Dim vx = deteckpartition(partlist(i))
                Dim value As Boolean = vx.Item1
                Dim Partition As String = vx.Item2
                Dim sector As Long = vx.Item3
                Dim lun As Integer = vx.Item4
                Dim sectors As Long = vx.Item5
                If value Then
                    If Partition = "frp" Or Partition = "config" Or Partition = "userdata" Then
                        RichLogs($"Formating ", Color.White)
                        RichLogs($"{Partition}", Color.DeepSkyBlue, True)
                        RichLogs("...", Color.White)
                        If flash.cmd_erase_part($"{qualcom.sector_size}", $"{lun}", $"{sector}", $"{sectors}") Then
                            RichLogs("OK", Color.GreenYellow, True, True)
                        Else
                            RichLogs("Failed", Color.Red, True, True)
                        End If
                    Else
                        RichLogs($"Reading ", Color.White)
                        RichLogs($"{Partition}", Color.DeepSkyBlue)
                        RichLogs("...", Color.White)
                        Dim databytes = flash.cmd_read_buffer(lun, $"{sector}", CInt(Math.Truncate(sectors)))
                        If databytes Is Nothing Then
                            RichLogs("Failed", Color.Red, True, True)
                        Else
                            RichLogs("OK", Color.GreenYellow, True, True)
                            RichLogs($"Patching ", Color.White)
                            RichLogs($"{Partition}", Color.DeepSkyBlue)
                            RichLogs("...", Color.White)
                            Dim findpach As Boolean = False
                            Dim datafind As Byte() = Nothing
                            If Partition = "modem" Then
                                Dim fx = databytes.modemmicloud(New List(Of (String, String)) From {("CARDAPP", "FARDAPP")}, enable)
                                findpach = fx.Item1
                                datafind = fx.Item2
                                If findpach Then
                                    If enable Then
                                        RichLogs("Lock", Color.DeepSkyBlue, True, True)
                                    Else
                                        RichLogs("OK", Color.GreenYellow, True, True)
                                    End If
                                Else
                                    If enable Then
                                        RichLogs("Unlock", Color.DeepSkyBlue, True, True)
                                    Else
                                        RichLogs("Failed", Color.Red, True, True)
                                    End If
                                End If
                            ElseIf Partition = "modem_a" Then
                                Dim fx = databytes.find_micloud(New List(Of (String, String)) From {("46T6GQ~2B0", "FARDAPP B0"), ("GGP2M5~2B0", "FARDAPP B0"), ("CILBGY~2B0", "FARDAPP B0"), ("FFHAND~2B0", "FARDAPP B0"), ("4AZJED~2B0", "FARDAPP B0"), ("RT4FMF~2B0", "FARDAPP B0"), ("TMTCXU~2B0", "FARDAPP B0"), ("GLN47I~2B0", "FARDAPP B0")}, enable)
                                findpach = fx.Item1
                                datafind = fx.Item2
                                If findpach Then
                                    If enable Then
                                        RichLogs("Lock", Color.DeepSkyBlue, True, True)
                                    Else
                                        RichLogs("OK", Color.GreenYellow, True, True)
                                    End If
                                Else
                                    If enable Then
                                        RichLogs("Unlock", Color.DeepSkyBlue, True, True)
                                    Else
                                        RichLogs("Failed", Color.Red, True, True)
                                    End If
                                End If
                            ElseIf Partition = "modem_b" Then
                                Dim fx = databytes.find_micloud(New List(Of (String, String)) From {("CARDAPP", "FARDAPP"), ("46T6GQ~2B0", "FARDAPP B0"), ("GGP2M5~2B0", "FARDAPP B0"), ("CILBGY~2B0", "FARDAPP B0"), ("FFHAND~2B0", "FARDAPP B0"), ("4AZJED~2B0", "FARDAPP B0"), ("RT4FMF~2B0", "FARDAPP B0"), ("TMTCXU~2B0", "FARDAPP B0"), ("GLN47I~2B0", "FARDAPP B0")}, enable)
                                findpach = fx.Item1
                                datafind = fx.Item2
                                If findpach Then
                                    If enable Then
                                        RichLogs("Lock", Color.DeepSkyBlue, True, True)
                                    Else
                                        RichLogs("OK", Color.GreenYellow, True, True)
                                    End If
                                Else
                                    If enable Then
                                        RichLogs("Unlock", Color.DeepSkyBlue, True, True)
                                    Else
                                        RichLogs("Failed", Color.Red, True, True)
                                    End If
                                End If
                            ElseIf Partition = "persist" Or Partition = "persistbak" Then
                                Dim fx = databytes.modemmicloud(New List(Of (String, String)) From {("fdsd", "ftst")}, enable)
                                findpach = fx.Item1
                                datafind = fx.Item2
                                If findpach Then
                                    If enable Then
                                        RichLogs("Lock", Color.DeepSkyBlue, True, True)
                                    Else
                                        RichLogs("OK", Color.GreenYellow, True, True)
                                    End If
                                Else
                                    If enable Then
                                        RichLogs("Unlock", Color.DeepSkyBlue, True, True)
                                    Else
                                        RichLogs("Failed", Color.Red, True, True)
                                    End If
                                End If
                            End If
                            If findpach Then
                                If enable Then
                                    RichLogs($"Patching", Color.White)
                                Else
                                    RichLogs($"Writing", Color.White)
                                End If
                                RichLogs($"{Partition}", Color.DeepSkyBlue)
                                RichLogs("...", Color.White)
                                If flash.cmd_write_file(datafind, $"{qualcom.sector_size}", $"{lun}", $"{sector}") Then
                                    RichLogs("OK", Color.GreenYellow, True, True)
                                Else
                                    RichLogs("Failed", Color.Red, True, True)
                                End If
                            End If
                        End If
                    End If
                End If
            Next i
            If reboot Then
                Return rebbot()
            Else
                Return True
            End If
        End Function
        Public Function readpartition(ByVal rowxml As List(Of xmlrows)) As Boolean
            RichLogs($"Processing Read Partition...", Color.White, False, True)
            Dim stream As StreamWriter = Nothing
            For Each item In rowxml
                Dim rawprogram As String = Path.Combine(qualcom.Folderraw, $"rawprogram{item.physical_partition_number}.xml")
                If Not File.Exists(rawprogram) Then
                    If Integer.Parse(item.physical_partition_number) > 0 AndAlso File.Exists(Path.Combine(qualcom.Folderraw, $"rawprogram{Integer.Parse(item.physical_partition_number) - 1}.xml")) Then
                        stream.WriteLine("</data>")
                        stream.Close()
                    End If
                    stream = New StreamWriter(Path.Combine(qualcom.Folderraw, $"rawprogram{item.physical_partition_number}.xml"), True, Encoding.UTF8)
                    stream.WriteLine("<?xml version=""1.0"" ?>")
                    stream.WriteLine("<data>")
                    stream.WriteLine(vbTab & "<!--NOTE: genererate by AH_Tools **-->")
                    stream.WriteLine(String.Format(vbTab & "<!--NOTE: Sector size is {0} bytes-->", item.sector_size))
                End If
                RichLogs($" Reading ", Color.White)
                RichLogs($"{item.label}", Color.DeepSkyBlue, True, False)
                RichLogs("...", Color.White)
                If all_woker.worker.CancellationPending Then
                    stream.WriteLine("</data>")
                    RichLogs("Failed", Color.Red, True, True)
                    Return False
                End If
                If flash.cmd_read_part($"{qualcom.Folderraw}\{item.filename}", Integer.Parse(item.physical_partition_number), item.start_sector, Integer.Parse(item.num_partition_sectors)) Then
                    For Each partition As gptefi In gptlist.gptpartlist(Integer.Parse(item.physical_partition_number)).partition
                        If item.physical_partition_number = $"{partition.physical_partition_number}" AndAlso item.label.ToLower() = partition.label.ToLower() Then
                            stream.WriteLine(String.Format(vbTab & "<program SECTOR_SIZE_IN_BYTES=""{0}"" file_sector_offset=""0"" filename=""{1}"" label=""{2}"" num_partition_sectors=""{3}"" partofsingleimage=""{4}"" physical_partition_number=""{5}"" readbackverify=""{6}"" size_in_KB=""{7}"" sparse=""{8}"" start_byte_hex=""{9}"" start_sector=""{10}"" />", partition.sector_size, item.filename, item.label, partition.num_partition_sectors, partition.partofsingleimage, partition.physical_partition_number, partition.readbackverify, partition.size_in_KB, partition.sparse, partition.start_byte_hex, partition.start_sector))
                            Exit For
                        End If
                    Next partition
                    RichLogs("OK", Color.GreenYellow, True, True)
                Else
                    stream.WriteLine("</data>")
                    RichLogs("Failed", Color.Red, True, True)
                    Return False
                End If
            Next item
            stream.WriteLine("</data>")
            stream.Close()
            RichLogs("Saving : ", Color.White, False, False)
            RichLink("FILE:" & qualcom.Folderraw & "\rawprogram0.xml", Color.DeepSkyBlue)
            Return True
        End Function
        Public Function patch_partition(ByVal partlist As List(Of String), ByVal reboot As Boolean) As Boolean
            RichLogs(Environment.NewLine, Color.Transparent)
            For i As Integer = 0 To partlist.Count - 1
                Dim qw = deteckpartition(partlist(i))
                Dim success As Boolean = qw.Item1
                Dim Partition As String = qw.Item2
                Dim sector As Long = qw.Item3
                Dim lun As Integer = qw.Item4
                Dim sectors As Long = qw.Item5
                If success Then
                    Dim lastpatch As Integer = 0
                    Dim fistpatch As Integer = 0
                    Dim Stringxml = generat.GenerateXml(qualcom.sector_size, Partition, lun, $"{sector}", If(qualcom.sector_size = 512, 1, 8))
                    Dim xmlTextReader As New XmlTextReader(New StringReader(Stringxml))
                    Do While xmlTextReader.Read()
                        If xmlTextReader.NodeType = XmlNodeType.Element AndAlso xmlTextReader.Name = "patch" Then
                            Dim filename As String = xmlTextReader.GetAttribute("filename")
                            If filename.ToUpper() = "DISK" Then
                                lastpatch += 1
                            End If
                        End If
                    Loop
                    xmlTextReader = New XmlTextReader(New StringReader(Stringxml))
                    Do While xmlTextReader.Read()
                        If xmlTextReader.NodeType = XmlNodeType.Element AndAlso xmlTextReader.Name = "patch" Then
                            Dim sector_size As String = xmlTextReader.GetAttribute("SECTOR_SIZE_IN_BYTES")
                            Dim byte_offset As String = xmlTextReader.GetAttribute("byte_offset")
                            Dim filename As String = xmlTextReader.GetAttribute("filename")
                            Dim physical_partition_number As String = xmlTextReader.GetAttribute("physical_partition_number")
                            Dim size_in_bytes As String = xmlTextReader.GetAttribute("size_in_bytes")
                            Dim start_sector As String = xmlTextReader.GetAttribute("start_sector")
                            Dim value As String = xmlTextReader.GetAttribute("value")
                            Dim what As String = xmlTextReader.GetAttribute("what")
                            If filename.ToUpper() = "DISK" Then
                                Dim pkts As String = flash.pkt.pkt_patch(sector_size, byte_offset, filename, physical_partition_number, size_in_bytes, start_sector, value, what)
                                fistpatch += 1
                                If fistpatch = 1 Then
                                    RichLogs($"Formating ", Color.White)
                                    RichLogs($"{Partition}", Color.DeepSkyBlue, True)
                                    RichLogs("...", Color.White)
                                End If
                                If flash.writefast(pkts) Then
                                    ProcessBar1(fistpatch, lastpatch)
                                Else
                                    RichLogs("Failed", Color.Red, True, True)
                                    Exit Do
                                End If
                                If fistpatch = lastpatch Then
                                    RichLogs("OK", Color.GreenYellow, True, True)
                                End If
                            End If
                        End If
                    Loop
                End If
            Next i
            If reboot Then
                Return rebbot()
            Else
                Return True
            End If
        End Function
        Public Function writeselected(ByVal xml As String, Optional ByVal autoreboot As Boolean = False) As Boolean
            Dim xmlTextReader As New XmlTextReader(New StringReader(xml))
            Do While xmlTextReader.Read()
                If xmlTextReader.NodeType = XmlNodeType.Element AndAlso xmlTextReader.Name = "program" Then
                    Dim sector_size As String = xmlTextReader.GetAttribute("SECTOR_SIZE_IN_BYTES")
                    Dim num_partition_sectors As String = xmlTextReader.GetAttribute("num_partition_sectors")
                    Dim filename As String = xmlTextReader.GetAttribute("filename")
                    Dim physical As String = xmlTextReader.GetAttribute("physical_partition_number")
                    Dim label As String = xmlTextReader.GetAttribute("label").ToLower()
                    Dim sector As String = xmlTextReader.GetAttribute("start_sector")
                    If all_woker.worker.CancellationPending Then
                        Return False
                    End If
                    If File.Exists(filename) Then
                        RichLogs($"Writing ", Color.White)
                        RichLogs($"{label}", Color.DeepSkyBlue, False)
                        RichLogs("...", Color.White)
                        If flash.cmd_write_file(filename, sector_size, physical, sector) Then
                            RichLogs("OK", Color.GreenYellow, True, True)
                        Else
                            RichLogs("Failed", Color.Red, True, True)
                        End If
                    End If
                End If
            Loop
            If autoreboot AndAlso Not all_woker.worker.CancellationPending Then
                Return rebbot()
            Else
                Return True
            End If
        End Function
        Private Function skiptefs(ByVal label As String) As Boolean
            For Each name In New List(Of String) From {"modemst1", "modemst2", "fsg", "fsc"}
                If name = label Then
                    Return False
                End If
            Next name
            Return True
        End Function
        Public Function writepartition(ByVal xml As String, ByVal skipefs As Boolean, Optional ByVal autoreboot As Boolean = False) As Boolean
            Dim xmlTextReader As New XmlTextReader(New StringReader(xml))
            Do While xmlTextReader.Read()
                If xmlTextReader.NodeType = XmlNodeType.Element AndAlso xmlTextReader.Name = "program" Then
                    Dim sector_size As String = xmlTextReader.GetAttribute("SECTOR_SIZE_IN_BYTES")
                    Dim num_partition_sectors As String = xmlTextReader.GetAttribute("num_partition_sectors")
                    Dim filename As String = xmlTextReader.GetAttribute("filename")
                    Dim physical As String = xmlTextReader.GetAttribute("physical_partition_number")
                    Dim label As String = xmlTextReader.GetAttribute("label").ToLower()
                    Dim sector As String = xmlTextReader.GetAttribute("start_sector")
                    If all_woker.worker.CancellationPending Then
                        Return False
                    End If
                    If skipefs Then
                        If Not skiptefs(label) Then
                            Continue Do
                        End If
                    End If
                    If File.Exists(filename) Then
                        RichLogs($"Writing ", Color.White)
                        RichLogs($"{label}", Color.DeepSkyBlue, False)
                        RichLogs("...", Color.White)
                        If flash.cmd_write_file(filename, sector_size, physical, sector) Then
                            RichLogs("OK", Color.GreenYellow, True, True)
                        Else
                            RichLogs("Failed", Color.Red, True, True)
                        End If
                    End If
                End If
            Loop
            If qualcom.patchxml.Count > 0 AndAlso Not all_woker.worker.CancellationPending Then
                Dim text As String = String.Join(vbLf, qualcom.patchxml.ToArray())
                Dim array() As String = text.Split(New Char() {ControlChars.Cr, ControlChars.Lf}, StringSplitOptions.RemoveEmptyEntries)
                For i As Integer = 0 To array.Length - 1
                    Dim startdisk As Integer = 0, totaldisk As Integer = 0
                    xmlTextReader = New XmlTextReader(New StringReader(File.ReadAllText(array(i))))
                    Do While xmlTextReader.Read()
                        If xmlTextReader.NodeType = XmlNodeType.Element AndAlso xmlTextReader.Name = "patch" AndAlso xmlTextReader.GetAttribute("filename").ToUpper() = "DISK" Then
                            startdisk += 1
                        End If
                    Loop
                    RichLogs($"Applying patch{i}: ", Color.White)
                    xmlTextReader = New XmlTextReader(New StringReader(File.ReadAllText(array(i))))
                    Do While xmlTextReader.Read()
                        If xmlTextReader.NodeType = XmlNodeType.Element AndAlso xmlTextReader.Name = "patch" Then
                            Dim sector_size As String = xmlTextReader.GetAttribute("SECTOR_SIZE_IN_BYTES")
                            Dim byte_offset As String = xmlTextReader.GetAttribute("byte_offset")
                            Dim filename As String = xmlTextReader.GetAttribute("filename")
                            Dim physical_partition_number As String = xmlTextReader.GetAttribute("physical_partition_number")
                            Dim size_in_bytes As String = xmlTextReader.GetAttribute("size_in_bytes")
                            Dim start_sector As String = xmlTextReader.GetAttribute("start_sector")
                            Dim value As String = xmlTextReader.GetAttribute("value")
                            Dim what As String = xmlTextReader.GetAttribute("what")
                            If filename.ToUpper() = "DISK" Then
                                Dim pkts = flash.pkt.pkt_patch(sector_size, byte_offset, filename, physical_partition_number, size_in_bytes, start_sector, value, what)
                                If flash.writefast(pkts) Then
                                    totaldisk += 1
                                Else
                                    totaldisk -= 1
                                End If
                                ProcessBar1(totaldisk, startdisk)
                            End If
                        End If
                    Loop
                    If startdisk = totaldisk Then
                        RichLogs("OK", Color.GreenYellow, True, True)
                    Else
                        RichLogs("Failed", Color.Red, True, True)
                    End If
                Next i
                If qualcom.sector_size = 4096 AndAlso Not all_woker.worker.CancellationPending Then
                    RichLogs($"Set partition...", Color.White)
                    For lun As Integer = 0 To qualcom.maxlun - 1
                        partentries = get_gpt_partition(lun, New gptsettings())
                        If partentries.Item1 Is Nothing And partentries.Item2 Is Nothing Then
                            RichLogs("Failed", Color.Red, True, True)
                            Exit For
                        End If
                    Next lun
                    If partentries.Item1 IsNot Nothing And partentries.Item2 IsNot Nothing Then
                        If gptlist.active_a > gptlist.active_b Then
                            If flash.writefast(pkt.setbootablestorage(0)) Then
                                RichLogs("OK", Color.GreenYellow, True, True)
                            Else
                                RichLogs("Failed", Color.Red, True, True)
                            End If
                        Else
                            If flash.writefast(pkt.setbootablestorage(1)) Then
                                RichLogs("OK", Color.GreenYellow, True, True)
                            Else
                                RichLogs("Failed", Color.Red, True, True)
                            End If
                        End If
                    End If
                End If
            End If
            If autoreboot AndAlso Not all_woker.worker.CancellationPending Then
                Return rebbot()
            Else
                Return True
            End If
        End Function
        Public Function rebbot() As Boolean
            If Not sett_usbport(portcom, 10) Then
                Return False
            End If
            RichLogs($"Rebooting devices...", Color.White)
            If flash.reboot() Then
                RichLogs("OK", Color.GreenYellow, True, True)
                Return True
            Else
                RichLogs("Failed", Color.Red, True, True)
                Return False
            End If
        End Function
    End Class
End Namespace

