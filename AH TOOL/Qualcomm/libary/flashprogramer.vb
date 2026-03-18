Imports System.Globalization
Imports System.IO
Imports System.Runtime.InteropServices
Imports System.Text
Imports System.Xml
Imports AH_Tools.AH_Tools.advanced
Imports AH_Tools.AH_Tools.Qualcomm.config
Imports AH_Tools.AH_Tools.usb
Imports AH_Tools.ColokToolUI
Imports DevExpress.XtraEditors

Namespace AH_Tools.Qualcomm.libary
    Public Class flashprogramer
        Public xml As xmlparse
        Public pkt As firehose_pkt
        Private Const SPARSE_MAGIC As Long = &HEED26FF3AL
        Private Const SPARSE_RAW_CHUNK As Long = &HECAC1
        Private Const SPARSE_FILL_CHUNK As Long = &HECAC2
        Private Const SPARSE_DONT_CARE As Long = &HECAC3
        Private sparseheader As SPARSE_HEADER
        Private chunkheader As CHUNK_HEADER
        Private totalchunk As Integer
        Public Sub New(ByVal xml As xmlparse, ByVal pkt As firehose_pkt)
            Me.xml = xml
            Me.pkt = pkt
        End Sub
        Private Function readbuffer() As Byte()
            Return winUsb.readqc()
        End Function
        Public Function writefile(ByVal typedata As Object) As Boolean
            Dim dataBytes(-1) As Byte
            Dim tempVar As Boolean = TypeOf typedata Is String
            Dim xml As String = If(tempVar, DirectCast(typedata, String), Nothing)
            If tempVar Then
                dataBytes = Encoding.UTF8.GetBytes(xml)
            Else
                Dim tempVar2 As Boolean = TypeOf typedata Is Byte()
                Dim data() As Byte = If(tempVar2, DirectCast(typedata, Byte()), Nothing)
                If tempVar2 Then
                    dataBytes = data
                End If
            End If
            Return winUsb.writeqc(dataBytes)
        End Function
        Public Function writefast(ByVal datatype As Object) As Boolean
            If writefile(datatype) Then
                Dim pos = 0
                Do
                    Dim buffer = readbuffer()
                    'Console.WriteLine($"writefast: {buffer.GetString()}");
                    If buffer.Length > 0 Then
                        Dim respons = xml.xmlrespons(buffer)
                        If respons Is Nothing Then
                            Return False
                        End If
                        If respons.ContainsKey("value") AndAlso respons("value") = "ACK" Then
                            Return True
                        ElseIf respons.ContainsKey("value") AndAlso respons("value") = "NAK" Then
                            Return False
                        End If
                    End If
                    If all_woker.worker.CancellationPending Then
                        Return False
                    End If
                    pos += 1
                Loop While pos < 3
            End If
            Return False
        End Function
        Public Function IsAck(ByVal datatype As Object) As (Boolean, String)
            If writefile(datatype) Then
                Dim pos = 0
                Do
                    Dim buffer = readbuffer()
                    If buffer.Length > 0 Then
                        Dim respons = buffer.GetString()
                        If respons.Contains("""ACK""") Then
                            Return (True, """ACK""")
                        ElseIf respons.Contains("""NAK""") Then
                            Return (False, respons)
                        End If
                    End If
                    If all_woker.worker.CancellationPending Then
                        Return (False, "error timeout")
                    End If
                    pos += 1
                Loop While pos < 3
            End If
            Return (False, "error")
        End Function
        Public Function Ack(Optional ByVal pos As Integer = 0) As Boolean
            Do
                Dim buffer = readbuffer()
                If buffer.Length > 0 Then
                    Dim respons = xml.xmlrespons(buffer)
                    If respons Is Nothing Then
                        Return False
                    End If
                    If respons.ContainsKey("value") AndAlso respons("value") = "ACK" Then
                        Return True
                    ElseIf respons.ContainsKey("value") AndAlso respons("value") = "NAK" Then
                        Return False
                    End If
                End If
                If all_woker.worker.CancellationPending Then
                    Return False
                End If
                pos += 1
            Loop While pos < 3
            Return False
        End Function
        Public Function Ackfast(Optional ByVal pos As Integer = 0) As Boolean
            Do
                Dim buffer = readbuffer()
                If buffer.Length > 0 Then
                    Dim respons = buffer.GetString()
                    Return True
                End If
                If all_woker.worker.CancellationPending Then
                    Return False
                End If
                pos += 1
            Loop While pos < 3
            Return False
        End Function
        Private Function bulat(ByVal number As Double) As Long
            Return CLng(Math.Truncate(Math.Round(-Math.Floor(-number))))
        End Function
        Public Function reboot() As Boolean
            If writefile(pkt.pkt_sendreset()) Then
                Dim buffer = readbuffer()
                Dim respons = buffer.GetString()
                Console.WriteLine($"reboot: {respons}")
                If respons.Contains("""ACK""") Then
                    Return True
                ElseIf respons.Contains("""NAK""") Then
                    Return False
                End If
            End If
            Return False
        End Function
        Public Function flashing_loader() As Boolean
            If qualcom.mode = modecmd.oneclick Then
                RichLogs("Downloading for data...", Color.White)
                Dim Stringxml = User_Services.programsdata(User_List.Brand, User_List.Devices & " " & User_List.Model, qualcom.process)
                If Stringxml.Length > 1 Then
                    qualcom.Stringxml = Stringxml.GetString()
                    Dim xmlTextReader As New XmlTextReader(New StringReader(qualcom.Stringxml))
                    Do While xmlTextReader.Read()
                        If xmlTextReader.NodeType = XmlNodeType.Element AndAlso xmlTextReader.Name.ToLower() = "program" Or xmlTextReader.Name.ToLower() = "erase" Or xmlTextReader.Name.ToLower() = "patch" Then
                            qualcom.sector_size = Integer.Parse(xmlTextReader.GetAttribute("SECTOR_SIZE_IN_BYTES"))
                            If qualcom.sector_size = 512 Then
                                Main.Menu_QC.Cmb_Type.SelectedIndex = 0
                            ElseIf qualcom.sector_size = 4096 Then
                                Main.Menu_QC.Cmb_Type.SelectedIndex = 1
                            End If
                            Exit Do
                        End If
                    Loop
                    RichLogs("OK", Color.GreenYellow, True, True)
                Else
                    RichLogs("Failed", Color.Red, True, True)
                    Return False
                End If
            Else
                If User_List.Brand = "XIAOMI" Then
                    ProcessLog("Sending Ping...")
                    RichLogs("Sending Ping...", Color.White)
                    If Not SENDING_PING() Then
                        RichLogs("Failed", Color.Red, True, True)
                    Else
                        RichLogs("OK", Color.GreenYellow, True, True)
                    End If
                Else
                    If Main.Menu_QC.Cmb_Type.SelectedIndex = 0 Then
                        qualcom.sector_size = 512
                    Else
                        qualcom.sector_size = 4096
                    End If
                End If
            End If
            RichLogs("Checking Config... ", Color.White, False, False)
            RichLogs(qualcom.TypeMemory.ToUpper, Color.DeepSkyBlue, True, False)
            RichLogs(" [CFG" & qualcom.sector_size & "]", Color.Silver, True, True)
            ProcessLog("Loading configurations..")
            RichLogs("Loading configurations...", Color.White)
            Dim respons As String = responsstorage(qualcom.TypeMemory)
            If respons = "failed" Then
                RichLogs("Failed", Color.Red, True, True)
                Return False
            ElseIf respons = "auth" Then
                RichLogs("Auth", Color.GreenYellow, True, True)
                ProcessLog("Authentication Loader...")
                RichLogs("Authentication Loader...", Color.White)
                If User_List.Patch = "auth_v1" Then
                    If Not auth(pkt.sign()) Then
                        RichLogs("Failed", Color.Red, True, True)
                        Dim mode As String = "edl"
                        Dim credit As Double = prices_list.edl.Item1
                        RichLogs("Authentication With Server...", Color.White)
                        Dim result As DialogResult = XtraMessageBox.Show($"This Method Uses Credit: {prices_list.edl.Item1 & vbNewLine}Are you sure you want to continue?", Main.namesoftware, MessageBoxButtons.YesNo, MessageBoxIcon.Information)
                        If result = DialogResult.No Then
                            RichLogs($"Failed", Color.Red, True, True)
                            RichLogs($"Info : User Canceled!", Color.Red, True, True)
                            Return False
                        End If
                        If User_Reg.Login.Credit > 0 AndAlso User_Reg.Login.Credit - credit >= 0 Then
                            Console.WriteLine($"register.auth - credit :{User_Reg.Login.Credit}  {User_Reg.Login.Credit - credit}")
                            Dim blob = getingblob(pkt.reqauth())
                            Dim sucess = blob.Item1
                            Dim authkey = blob.Item2
                            If Not sucess Then
                                RichLogs($"Failed", Color.Red, True, True)
                                RichLogs($"Info : Failed Generate Token auth!", Color.Red, True, True)
                                Return False
                            End If
                            Dim lops = OOps.loplop(authkey.UrlEncode(), "edl", prices_list.edl.Item2)
                            Dim success = lops.Item1
                            Dim looping = lops.Item2
                            If Not success Then
                                Return False
                            End If
                            RichLogs("OK", Color.GreenYellow, True, True)
                            RichLogs("Writing Auth data...", Color.White)
                            If Not auth(pkt.sign(), looping) Then
                                RichLogs("Failed", Color.Red, True, True)
                                RichLogs($"Info : Failed to disable auth!", Color.Red, True, True)
                                Return False
                            End If
                        Else
                            RichLogs("Failed", Color.Red, True, True)
                            RichLogs($"Info : Credit Balance Not Enough!", Color.Red, True, True)
                            Return False
                        End If
                    End If
                    If Not writefast(pkt.pkt_fhConfig(qualcom.TypeMemory)) Then
                        RichLogs("Failed", Color.Red, True, True)
                        Return False
                    End If
                ElseIf User_List.Patch = "auth_v2" Then
                    If Not writefast(pkt.pkt_tag()) Then
                        RichLogs("Failed", Color.Red, True, True)
                        RichLogs($"Info : unauthorized tag!", Color.Red, True, True)
                        Return False
                    End If
                ElseIf User_List.Patch = "auth_v3" Then

                End If
                RichLogs("OK", Color.GreenYellow, True, True)
            ElseIf respons = "ack" Then
                If User_List.Patch = "auth_v2" Then
                    If Not writefast(pkt.pkt_tag()) Then
                        RichLogs("Failed", Color.Red, True, True)
                        RichLogs($"Info : unauthorized tag!", Color.Red, True, True)
                        Return False
                    End If
                End If
                RichLogs("OK", Color.GreenYellow, True, True)
            ElseIf respons = "vip" Then
                If User_List.Patch = "auth_v3" Then

                ElseIf User_List.Patch = "auth_v4" Then
                    ProcessOppoA71()
                    RichLogs("Reboting...", Color.White, False, False)
                    writefast(pkt.pkt_sendreset())
                    RichLogs("OK", Color.GreenYellow, True, True)
                    Return True
                End If
                RichLogs("OK", Color.GreenYellow, True, True)
            End If
            setstoragedrive()
            Return True
        End Function
        Public Sub ProcessOppoA71()
            RichLogs("Validation Sign...", Color.White, False, False)
            Dim digest As Byte() = User_Services.programsdata(User_List.Brand, User_List.Devices & " " & User_List.Model, "DigestsToSign")
            If digest.Length <> 0 Then
                writefile(digest)
                If Ack() Then
                    RichLogs("OK", Color.GreenYellow, True, True)
                Else
                    RichLogs("Failed", Color.Red, True, True)
                    Return
                End If
            End If
            RichLogs("Ping to Server...", Color.White, False, False)
            digest = New Byte(-1) {}
            digest = User_Services.programsdata(User_List.Brand, User_List.Devices & " " & User_List.Model, "xping")
            If digest.Length <> 0 Then
                writefile(digest)
                If Ack() Then
                    RichLogs("OK", Color.GreenYellow, True, True)
                Else
                    RichLogs("Failed", Color.Red, True, True)
                    Return
                End If
            End If
            RichLogs("Send boot config...", Color.White, False, False)
            digest = New Byte(-1) {}
            digest = User_Services.programsdata(User_List.Brand, User_List.Devices & " " & User_List.Model, "xconf")
            If digest.Length <> 0 Then
                writefile(digest)
                If Ack() Then
                    RichLogs("OK", Color.GreenYellow, True, True)
                Else
                    RichLogs("Failed", Color.Red, True, True)
                    Return
                End If
            End If
            RichLogs("Send imei config...", Color.White, False, False)
            digest = New Byte(-1) {}
            digest = User_Services.programsdata(User_List.Brand, User_List.Devices & " " & User_List.Model, "ximei")
            If digest.Length <> 0 Then
                writefile(digest)
                If Ack() Then
                    RichLogs("OK", Color.GreenYellow, True, True)
                Else
                    RichLogs("Failed", Color.Red, True, True)
                    Return
                End If
            End If
            RichLogs("Send config...", Color.White, False, False)
            digest = New Byte(-1) {}
            digest = User_Services.programsdata(User_List.Brand, User_List.Devices & " " & User_List.Model, "xcdr")
            If digest.Length <> 0 Then
                writefile(digest)
                If Ack() Then
                    RichLogs("OK", Color.GreenYellow, True, True)
                Else
                    RichLogs("Failed", Color.Red, True, True)
                    Return
                End If
            End If
            RichLogs("Patch program...", Color.White, False, False)
            digest = New Byte(-1) {}
            digest = User_Services.programsdata(User_List.Brand, User_List.Devices & " " & User_List.Model, "xpatch")
            If digest.Length <> 0 Then
                writefile(digest)
                If Ack() Then
                    RichLogs("OK", Color.GreenYellow, True, True)
                Else
                    RichLogs("Failed", Color.Red, True, True)
                    Return
                End If
            End If
            If Main.Menu_QC.ProcessQC = "Format Data" Then
                RichLogs(" Formating ", Color.White, False, False)
                RichLogs("USERDATA", Color.DeepSkyBlue, True)
                RichLogs("...", Color.White, False, False)
                digest = New Byte(-1) {}
                digest = User_Services.programsdata(User_List.Brand, User_List.Devices & " " & User_List.Model, qualcom.process)
                If digest.Length <> 0 Then
                    writefile(digest)
                    If Ack() Then
                        RichLogs("OK", Color.GreenYellow, True, True)
                    Else
                        RichLogs("Failed", Color.Red, True, True)
                        Return
                    End If
                End If
            End If
            If Main.Menu_QC.ProcessQC = "Reset FRP" Then
                RichLogs(" Formating ", Color.White, False, False)
                RichLogs("FRP", Color.DeepSkyBlue, True)
                RichLogs("...", Color.White, False, False)
                digest = New Byte(-1) {}
                digest = User_Services.programsdata(User_List.Brand, User_List.Devices & " " & User_List.Model, qualcom.process)
                If digest.Length <> 0 Then
                    writefile(digest)
                    If Ack() Then
                        RichLogs("OK", Color.GreenYellow, True, True)
                    Else
                        RichLogs("Failed", Color.Red, True, True)
                        Return
                    End If
                End If
            End If
        End Sub
        Private Function auth(ByVal sign As String, ByVal auth_Conflict() As Byte) As Boolean
            If writefast(sign) Then
                Delay(0.1)
                Return writefast(auth_Conflict)
            Else
                Return False
            End If
        End Function
        Private Function auth(ByVal sign As String) As Boolean
            For i = 0 To 33
                If Not writefast(sign) Then
                    Return False
                End If
                Dim databytes As Byte() = User_Services.programsdata("AUTH", "QC", "MiAuth" & i & ".bin")
                If writefast(databytes) Then
                    RichLogs("[CFG" & i & "]", Color.Silver, True, False)
                    Return True
                End If
            Next
            Return False
        End Function
        Private Function getingblob(ByVal reqauth As String) As (Boolean, String)
            If Not writefile(reqauth) Then
                Return (False, String.Empty)
            End If
            Dim respons() As Byte = readbuffer()
            If respons.Length <= 0 Then
                Return (False, String.Empty)
            Else
                Return xml.siglog(respons)
            End If
        End Function
        Private Function SENDING_PING() As Boolean
            If Not writefile(pkt.pkt_ping()) Then
                Return False
            End If
            Dim buffer = readbuffer()
            If buffer.Length <= 0 Then
                Return False
            End If
            Dim respons = buffer.GetString()
            If respons.Contains("INFO: ") AndAlso qualcom.TypeMemory = "emmc" Then
                qualcom.maxlun = 6
                qualcom.sector_size = 4096
                qualcom.TypeMemory = "ufs"
            End If
            If respons.ToUpper().Contains("""ACK""") Then
                Return True
            Else
                Return False
            End If

        End Function
        Public Function responsstorage(ByVal memory As String) As String
            If writefile(pkt.pkt_fhConfig(memory)) Then
                Dim response_packet As New FIREHOSE_RESPONSE_PACKET()
                Dim buffer = readbuffer()
                If buffer.Length > 0 Then
                    Dim respons = buffer.GetString()
                    If respons.Contains("INFO: ") AndAlso qualcom.TypeMemory = "emmc" Then
                        qualcom.maxlun = 6
                        qualcom.sector_size = 4096
                        qualcom.TypeMemory = "ufs"
                        Return responsstorage(qualcom.TypeMemory)
                    End If
                    If respons.ToUpper().Contains("""ACK""") Then
                        Return "ack"
                    ElseIf respons.Contains("Validation is enabled") Then
                        Return "vip"
                    ElseIf respons.Contains("Only nop and sig tag") Then
                        Return "auth"
                    ElseIf respons.ToUpper().Contains("""NAK""") Then
                        Return respons
                    End If
                End If
            End If
            Return "failed"
        End Function
        Public Function gpt_buffer(ByVal physical_partition_number As Integer, ByVal start_sector As String, ByVal num_partition_sectors As Integer) As Byte()
            Dim bytestoread As Integer = qualcom.sector_size
            Dim pkts = pkt.pkt_read(bytestoread, num_partition_sectors, physical_partition_number, start_sector)
            If Not writefile(pkts) Then
                Return New Byte() {}
            End If
            Dim byteread As Integer = 0
            Dim data As New List(Of Byte)()
            Do While byteread < bytestoread
                Try
                    Dim temp = readbuffer()
                    If temp.Length = 0 Then
                        Return New Byte() {}
                    End If
                    If temp.GetString().Contains("""NAK""") Then
                        Return New Byte() {}
                    End If
                    data.AddRange(temp)
                    byteread += temp.Length
                Catch err As Exception
                    Console.WriteLine($"read gpt err:{err.Message}")
                    Return New Byte() {}
                End Try
            Loop
            Return xml.findxml(data.ToArray())
        End Function

        Public Function get_gpt(ByVal lun As Integer, ByVal settings As gptsettings) As (Byte(), gpt)
            Dim guid_gpt = New gpt(settings.gpt_num_part_entries, settings.gpt_part_entry_size, settings.gpt_part_entry_start_lba)
            Dim sectorsize = qualcom.sector_size
            Dim data() As Byte = gpt_buffer(lun, "0", 2)
            If data.Length <= 0 Then
                Return (Nothing, Nothing)
            End If
            Dim header = guid_gpt.parseheader(data, sectorsize)
            If Not header.signature.SequenceEqual(Encoding.ASCII.GetBytes("EFI PART")) Then
                Return (Nothing, Nothing)
            End If
            Dim part_table_size = header.num_part_entries * header.part_entry_size
            Dim sectors = part_table_size \ sectorsize
            If part_table_size Mod sectorsize <> 0 Then
                sectors += 1
            End If
            If sectors = 0 Then
                Return (Nothing, Nothing)
            End If
            If sectors > 64 Then
                sectors = 64
            End If
            ' Console.WriteLine($" gptget {header.part_entry_start_lba}  {(int)sectors}");
            data = data.Concat(gpt_buffer(lun, $"{header.part_entry_start_lba}", CInt(sectors))).ToArray()
            If data.Length <= 0 Then
                Return (Nothing, Nothing)
            End If
            If guid_gpt.parse(data, lun, qualcom.sector_size) Then
                Return (data, guid_gpt)
            Else
                Return (Nothing, Nothing)
            End If
        End Function
        Public Function cmd_read_buffer(ByVal physical_partition_number As Integer, ByVal start_sector As String, ByVal num_partition_sectors As Integer) As Byte()
            Dim i As Integer = 0
            Dim fileOffset As Long = 0
            Dim BYTES_TO_READ = CLng(Math.Truncate(Math.Round(CDbl(num_partition_sectors) * qualcom.sector_size)))
            Dim pkts As String = pkt.pkt_read(qualcom.sector_size, num_partition_sectors, physical_partition_number, start_sector)
            If Not writefile(pkts) Then
                Return New Byte() {}
            End If
            Dim buffer() As Byte
            Dim result = New List(Of Byte)()
            Do
                If i = 0 Then
                    buffer = xml.finddata(readbuffer())
                    If buffer.Length <= 0 Or all_woker.worker.CancellationPending Then
                        Return buffer
                    End If
                    fileOffset += buffer.Length
                    If fileOffset >= BYTES_TO_READ Then
                        result.AddRange(buffer)
                        ProcessBar1(BYTES_TO_READ, BYTES_TO_READ)
                        ProcessLog("Reading Block " & Passhex(BYTES_TO_READ.ToString("X2")))
                        Exit Do
                    End If
                Else
                    buffer = readbuffer()
                    If buffer.Length <= 0 Or all_woker.worker.CancellationPending Then
                        Return buffer
                    End If
                    fileOffset += buffer.Length
                    If fileOffset > BYTES_TO_READ Then
                        Dim bytesLeft As Long = fileOffset - BYTES_TO_READ
                        Dim zkipt As Long = buffer.Length - bytesLeft
                        Dim skipresp() As Byte = buffer.Take(CInt(zkipt)).ToArray()
                        result.AddRange(skipresp)
                        ProcessBar1(fileOffset - bytesLeft, BYTES_TO_READ)
                        ProcessLog("Reading Block " & Passhex((fileOffset - bytesLeft).ToString("X2")))
                        Exit Do
                    End If
                End If
                result.AddRange(buffer)
                ProcessBar1(fileOffset, BYTES_TO_READ)
                ProcessLog("Reading Block " & Passhex(fileOffset.ToString("X2")))
                i += 1
            Loop While True
            Return result.ToArray()
        End Function
        Public Function cmd_read_part(ByVal filename As String, ByVal physical_partition_number As Integer, ByVal start_sector As String, ByVal num_partition_sectors As Integer) As Boolean
            Dim i As Integer = 0
            Dim fileOffset As Long = 0
            Dim BYTES_TO_READ = CLng(Math.Truncate(Math.Round(CDbl(num_partition_sectors) * qualcom.sector_size)))
            Dim pkts As String = pkt.pkt_read(qualcom.sector_size, num_partition_sectors, physical_partition_number, start_sector)
            If Not writefile(pkts) Then
                Return False
            End If
            Dim stream As New FileStream(filename, FileMode.Append, FileAccess.Write)
            Using stream
                Dim buffer(-1) As Byte
                Do
                    If i = 0 Then
                        buffer = xml.finddata(readbuffer())
                        If buffer.Length <= 0 Or all_woker.worker.CancellationPending Then
                            Return False
                        End If
                        fileOffset += buffer.Length
                        If fileOffset >= BYTES_TO_READ Then
                            stream.Write(buffer, 0, CInt(BYTES_TO_READ))
                            ProcessBar1(BYTES_TO_READ, BYTES_TO_READ)
                            Exit Do
                        End If
                    Else
                        buffer = readbuffer()
                        If buffer.Length <= 0 Or all_woker.worker.CancellationPending Then
                            Return False
                        End If
                        fileOffset += buffer.Length
                        If fileOffset > BYTES_TO_READ Then
                            Dim bytesLeft As Long = fileOffset - BYTES_TO_READ
                            Dim zkipt As Long = buffer.Length - bytesLeft
                            Dim skipresp() As Byte = buffer.Take(CInt(zkipt)).ToArray()
                            stream.Write(skipresp, 0, skipresp.Length)
                            ProcessBar1(fileOffset - bytesLeft, BYTES_TO_READ)
                            ProcessLog("Reading Block " & Passhex(fileOffset.ToString("X2")))
                            Exit Do
                        End If
                    End If
                    stream.Write(buffer, 0, buffer.Length)
                    ProcessBar1(fileOffset, BYTES_TO_READ)
                    ProcessLog("Reading Block " & Passhex(fileOffset.ToString("X2")))
                    i += 1
                Loop While True
                stream.Close()
                Return True
            End Using
        End Function
        Public Function cmd_erase_part(ByVal sector_size As String, ByVal physical_partition_number As String, ByVal start_sector As String, ByVal num_partition_sectors As String) As Boolean
            Dim bytesector As Long = 0
            Dim totallenght As Integer = 1048576
            Dim packetsize As Integer = 16384
            If Convert.ToDouble(num_partition_sectors) * Convert.ToDouble(sector_size) >= totallenght Then
                bytesector = CLng(Math.Truncate(Math.Round(CDbl(totallenght) / Convert.ToDouble(sector_size))))
            Else
                bytesector = Convert.ToInt64(num_partition_sectors)
            End If
            If Convert.ToDouble(num_partition_sectors) = 0.0 Then
                bytesector = CLng(Math.Truncate(Math.Round(CDbl(totallenght) / Convert.ToDouble(sector_size))))
            End If
            Dim filelenght As Double = Convert.ToDouble(bytesector) * Convert.ToDouble(sector_size)
            Dim pkts As String = pkt.pkt_program(sector_size, $"{bytesector}", physical_partition_number, start_sector)
            Dim gov = IsAck(pkts)
            Dim respons As Boolean = gov.Item1
            Dim status As String = gov.Item2
            If respons Then
                Dim pos As Long = 0
                Dim bytestowrite As Long = 0
                Do
                    Try
                        If all_woker.worker.CancellationPending Then
                            Exit Do
                        End If
                        If CDbl(bytestowrite) = filelenght Then
                            Return Ack()
                        End If
                        If filelenght - CDbl(bytestowrite) < CDbl(packetsize) Then
                            packetsize = CInt(Math.Truncate(Math.Round(filelenght - CDbl(bytestowrite)))) '/ (int)(filelenght - (double)bytestowrite);
                        End If
                        Dim bytes(packetsize - 1) As Byte
                        writefile(bytes)
                        bytestowrite += bytes.Length
                        pos += bytes.Length
                        ProcessBar1(bytestowrite, CLng(Math.Truncate(filelenght)))
                        ProcessLog("Formating Block " & Passhex(Hex(bytestowrite)))
                    Catch err As Exception
                        Console.WriteLine($"cmd_erase_part err: {err}")
                        Exit Do
                    End Try
                Loop While True
            Else
                Console.WriteLine($"*****: {status}")
                If status.ToLower().Contains("unauthorized tag") AndAlso writefast(pkt.pkt_tag()) Then
                    Return cmd_erase_part(sector_size, physical_partition_number, start_sector, num_partition_sectors)
                End If
            End If
            Return False
        End Function
        Public Function cmd_write_file(ByVal Filename As Object, ByVal sector_size As String, ByVal physical_partition_number As String, ByVal start_sector As String) As Boolean
            Dim sectorsize = Convert.ToDouble(sector_size)
            Dim databytes(16383) As Byte
            Dim stream As Stream = New MemoryStream(databytes)
            Dim filesize As Long = 0
            Dim tempVar As Boolean = TypeOf Filename Is String
            Dim filename_Conflict As String = If(tempVar, DirectCast(Filename, String), Nothing)
            If tempVar Then
                stream = New FileStream(filename_Conflict, FileMode.Open, FileAccess.Read)
                stream.Read(databytes, 0, databytes.Length)
                filesize = (New FileInfo(filename_Conflict)).Length
            Else
                Dim tempVar2 As Boolean = TypeOf Filename Is Byte()
                Dim file() As Byte = If(tempVar2, DirectCast(Filename, Byte()), Nothing)
                If tempVar2 Then
                    stream = New MemoryStream(file)
                    stream.Read(databytes, 0, databytes.Length)
                    filesize = file.Length
                End If
            End If
            stream.Seek(0, SeekOrigin.Begin)
            If CekSparse(databytes) Then
                Dim type As Short
                Dim hexchunk As Double
                Dim totalsizechunk As Integer
                Dim sizechunk As Long
                Dim sectorsizeCunk As Long
                Dim offsset As Long = 0
                Dim offsetdisk As Long = 0
                Dim su As Integer = 0
                Dim kunyukasu As Long = 0
                If totalchunk <= 0 Then
                    Return False
                Else
                    Dim i As Integer = 0
                    Dim pos As Long = 0
                    Using reader As New BinaryReader(stream)
                        Dim buffer(1023) As Byte
                        chunkheader = New CHUNK_HEADER()
                        Do
                            If all_woker.worker.CancellationPending Then
                                Return False
                            End If
                            If i = 0 Then
                                reader.BaseStream.Seek(28, SeekOrigin.Begin)
                                reader.Read(buffer, 0, 12)
                                chunkheader.wChunkType = BitConverter.ToInt16(buffer.Skip(0).Take(2).ToArray(), 0)
                                chunkheader.dwChunkSize = BitConverter.ToInt32(buffer.Skip(4).Take(4).ToArray(), 0)
                                chunkheader.dwTotalSize = BitConverter.ToInt32(buffer.Skip(8).Take(4).ToArray(), 0)
                                type = chunkheader.wChunkType
                                hexchunk = Long.Parse($"E{type:X}", NumberStyles.AllowHexSpecifier, CultureInfo.CurrentCulture)
                                totalsizechunk = chunkheader.dwTotalSize
                                sizechunk = chunkheader.dwChunkSize
                                sectorsizeCunk = sizechunk * sparseheader.dwBlockSize
                                offsset += chunkheader.dwTotalSize
                                offsetdisk = 0
                            Else
                                reader.BaseStream.Seek(offsset + 28, SeekOrigin.Begin)
                                reader.Read(buffer, 0, 12)
                                chunkheader.wChunkType = BitConverter.ToInt16(buffer.Skip(0).Take(12).ToArray(), 0)
                                chunkheader.dwChunkSize = BitConverter.ToInt32(buffer.Skip(4).Take(4).ToArray(), 0)
                                chunkheader.dwTotalSize = BitConverter.ToInt32(buffer.Skip(8).Take(4).ToArray(), 0)
                                type = chunkheader.wChunkType
                                hexchunk = Long.Parse($"E{type:X}", NumberStyles.AllowHexSpecifier, CultureInfo.CurrentCulture)
                                totalsizechunk = chunkheader.dwTotalSize
                                offsset += chunkheader.dwTotalSize
                                sizechunk = chunkheader.dwChunkSize
                                sectorsizeCunk = sizechunk * sparseheader.dwBlockSize
                                offsetdisk = CLng(Math.Truncate(Math.Round(CDbl(offsetdisk) + CDbl(sectorsizeCunk) / sectorsize)))
                            End If
                            If hexchunk = SPARSE_RAW_CHUNK Then
                                su += 1
                                Dim PacketSize As Integer = 524288
                                Dim NumSec = CLng(Math.Truncate(Math.Round(CDbl(sectorsizeCunk) / sectorsize)))
                                Dim bytesWritten As Long = 0
                                If sectorsizeCunk <= PacketSize Then
                                    PacketSize = CInt(sectorsizeCunk)
                                End If
                                Dim xmlpkt As String = pkt.pkt_program(sector_size, $"{NumSec}", physical_partition_number, $"{Convert.ToDouble(start_sector) + CDbl(kunyukasu)}")
                                kunyukasu += NumSec
                                If Not writefast(xmlpkt) Then
                                    Return False
                                Else
                                    Do
                                        If all_woker.worker.CancellationPending Then
                                            Return False
                                        End If
                                        If sectorsizeCunk - bytesWritten < PacketSize Then
                                            PacketSize = CInt(sectorsizeCunk - bytesWritten)
                                        End If
                                        If bytesWritten = sectorsizeCunk Then
                                            If Ackfast() Then
                                                Exit Do
                                            End If
                                        End If
                                        Dim bytes(PacketSize - 1) As Byte
                                        reader.Read(bytes, 0, PacketSize)
                                        writefile(bytes)
                                        bytesWritten += bytes.Length
                                        pos += bytes.Length
                                    Loop While True
                                End If
                            ElseIf hexchunk = SPARSE_FILL_CHUNK Then
                                Dim NumSec As Long = CLng(Math.Truncate(Math.Round(CDbl(sectorsizeCunk) / sectorsize)))
                                kunyukasu += NumSec
                            ElseIf hexchunk = SPARSE_DONT_CARE Then
                                Dim NumSec As Long = CLng(Math.Truncate(Math.Round(CDbl(sectorsizeCunk) / sectorsize)))
                                kunyukasu += NumSec
                            End If
                            i += 1
                            ProcessBar1(i, totalchunk)
                            ProcessLog("Writing Block " & Passhex(i.ToString("X2")))
                            If i = totalchunk Then
                                stream.Close()
                                reader.Close()
                                Return True
                            End If
                        Loop While True
                    End Using
                End If
            Else
                stream.Seek(0, SeekOrigin.Begin)
                Dim PacketSize As Integer = 8192
                If filesize >= 16777216 Then
                    PacketSize = 524288 * 2
                End If
                Dim RealsectorSizeToBeWrite As Long = bulat(CDbl(filesize) / sectorsize)
                Dim RealBesarNyaFile = CDbl(RealsectorSizeToBeWrite) * sectorsize
                If filesize < sectorsize Then
                    RealsectorSizeToBeWrite = 1
                    RealBesarNyaFile = sectorsize
                    PacketSize = 512
                End If
                Dim xmlpkt = pkt.pkt_program(sector_size, $"{RealsectorSizeToBeWrite}", physical_partition_number, start_sector)
                Dim gov = IsAck(xmlpkt)
                Dim respons As Boolean = gov.Item1
                Dim status As String = gov.Item2
                If respons Then
                    Dim totalwrite As Long = 0
                    Using reader As New BinaryReader(stream)
                        Do
                            If all_woker.worker.CancellationPending Then
                                Return False
                            End If
                            If RealBesarNyaFile = totalwrite Then
                                Return Ack()
                            End If
                            If (RealBesarNyaFile - totalwrite) < PacketSize Then
                                PacketSize = CInt(Math.Truncate(Math.Round(RealBesarNyaFile - CDbl(totalwrite))))
                                Dim buffer(PacketSize - 1) As Byte
                                reader.Read(buffer, 0, PacketSize)
                                writefile(buffer)
                                totalwrite += buffer.Length
                                ProcessLog("Writing Block " & Passhex(totalwrite.ToString("X2")))
                            Else
                                Dim buffer(PacketSize - 1) As Byte
                                reader.Read(buffer, 0, PacketSize)
                                writefile(buffer)
                                totalwrite += buffer.Length
                                ProcessBar1(totalwrite, CLng(Math.Truncate(Math.Round(RealBesarNyaFile))))
                                ProcessLog("Writing Block " & Passhex(totalwrite.ToString("X2")))
                            End If
                        Loop While True
                    End Using
                Else
                    Console.WriteLine($"*****: {status}")
                    If status.ToLower().Contains("unauthorized tag") AndAlso writefast(pkt.pkt_tag()) Then
                        Return cmd_write_file(Filename, sector_size, physical_partition_number, start_sector)
                    End If
                    Return False
                End If
            End If
        End Function
        Public Function CekSparse(ByVal DataFiles() As Byte) As Boolean
            If DataFiles.Length = 0 Then
                Return False
            End If
            Dim header_magic As Long
            Using stream As Stream = New MemoryStream(DataFiles)
                Dim buffer(1023) As Byte
                Using reader As New BinaryReader(stream)
                    reader.Read(buffer, 0, 28)
                    sparseheader = parsingheader(buffer)
                    Dim magic As Integer = sparseheader.dwMagic
                    header_magic = Long.Parse($"E{magic:X}", NumberStyles.AllowHexSpecifier, CultureInfo.CurrentCulture)
                    If header_magic = SPARSE_MAGIC Then
                        totalchunk = sparseheader.dwTotalChunks
                        Return True
                    Else
                        Return False
                    End If
                End Using
            End Using
        End Function
        Private Function parsingheader(ByVal bytes() As Byte) As SPARSE_HEADER
            Dim stuff As SPARSE_HEADER
            Dim handle As GCHandle = GCHandle.Alloc(bytes, GCHandleType.Pinned)
            Try
                stuff = DirectCast(Marshal.PtrToStructure(handle.AddrOfPinnedObject(), GetType(SPARSE_HEADER)), SPARSE_HEADER)
            Finally
                handle.Free()
            End Try
            Return stuff
        End Function
#Region "toragedrive"
        Public Function setstoragedrive(Optional ByVal pos As Integer = 0) As Boolean
            Dim SectorSize = 0
            Dim intSectorB1 = 0
            Dim intSectorB2 = 0
            Dim intSectorB3 = 0
            Dim intSectorB4 = 0
            Dim intSectorB5 = 0
            Dim intSectorB6 = 0
            Dim intSectorB0 = 0
            writefile(pkt.pkt_storage(pos))
            Dim buffer As Byte() = readbuffer()
            Dim str = Encoding.UTF8.GetString(buffer, 0, buffer.Length)
            If str.ToUpper().Contains("HANDLE_STORAGE_INFO_FAILURE") Then
                RichLogs(" Handle_storage_info: ", Color.White, False, False)
                RichLogs("Failed", Color.Red, True, True)
                Return False
            End If
            If str.Contains("""ACK""") Then
                Dim text As String = "<firehose-response>" & str & vbLf & "</firehose-response>"
                Dim tr = text.Replace(CStr("<?xml version=""1.0"" encoding=""UTF-8"" ?>"), CStr(vbLf)).Replace("<data>", "").Replace("</data>", "").Replace("{", "").Replace("}", "").Replace("INFO: ", "").Replace("&quot;", "")
                If tr.Contains("log") OrElse Not tr.Contains(";") Then
                    Console.WriteLine(tr)
                    Dim xmlTextReader As XmlTextReader = New XmlTextReader(New StringReader(tr))
                    While xmlTextReader.Read()
                        If xmlTextReader.NodeType = XmlNodeType.Element AndAlso Equals(xmlTextReader.Name.ToLower(), "log") Then
                            Dim valu = xmlTextReader.GetAttribute("value")
                            If valu.Contains("SECTOR_SIZE_IN_BYTES") Then
                                RichLogs(" ⦁ Storage type : ", Color.White, False, False)
                                If Convert.ToInt64(valu.Substring(valu.IndexOf("=") + 1)) = 512 Then
                                    qualcom.TypeMemory = "emmc"
                                    SectorSize = "512"
                                    qualcom.sector_size = 512
                                    RichLogs("eMMC", Color.DeepSkyBlue, True, True)
                                Else
                                    qualcom.TypeMemory = "ufs"
                                    SectorSize = "4096"
                                    qualcom.sector_size = 4096
                                    RichLogs("UFS", Color.DeepSkyBlue, True, True)
                                End If
                            End If
                            If qualcom.TypeMemory = "emmc" Then
                                If valu.Contains("num_partition_sectors") Then
                                    intSectorB0 = CInt(Convert.ToInt64(valu.Substring(valu.IndexOf("=") + 1)))
                                End If
                                If valu.Contains("MFR") Then
                                    RichLogs(" ⦁ Manufacturer ID : ", Color.White, False, False)
                                    RichLogs("0x" & Convert.ToInt64(valu.Substring(valu.IndexOf("=") + 1)).ToString("X"), Color.DeepSkyBlue, True, True)
                                    RichLogs(" ⦁ Storage Name : ", Color.White, False, False)
                                    RichLogs(Emmcid("0x" & Convert.ToInt64(valu.Substring(valu.IndexOf("=") + 1)).ToString("X")), Color.DeepSkyBlue, True, True)
                                End If
                                If valu.Contains("Product name") Then
                                    RichLogs(" ⦁ Product name : ", Color.White, False, False)
                                    RichLogs(valu.Substring(valu.IndexOf("=") + 1), Color.DeepSkyBlue, True, True)
                                End If
                                If valu.Contains("storage_info:") Then
                                    Dim g As String = valu.Substring(valu.IndexOf("storage_info:") + 1)
                                    If g.Contains("fw_version:") Then
                                        RichLogs(" ⦁ Fw Verson : ", Color.White, False, False)
                                        RichLogs("0x" & Hex(g.Substring(g.IndexOf("fw_version:") + 11).Replace(g.Substring(g.LastIndexOf(",mem_type")), "")), Color.DeepSkyBlue, True, True)
                                    End If
                                    If valu.Contains("serial_num:") Then
                                        RichLogs(" ⦁ Serial Number : ", Color.White, False, False)
                                        Console.WriteLine(g.Substring(g.IndexOf("serial_num:") + 11).Replace(g.Substring(g.LastIndexOf(", fw_v")), ""))
                                        RichLogs("0x00" & Hex(g.Substring(g.IndexOf("serial_num:") + 11).Replace(g.Substring(g.LastIndexOf(", fw_v")), "")), Color.DeepSkyBlue, True, True)
                                    End If
                                End If
                                If intSectorB0 = 0 Then
                                    If valu.Contains("storage_info") Then
                                        Dim version = valu.Replace("""", "").Replace("storage_info: ", "").Replace(", ", vbLf).Replace(",", vbLf)
                                        If Not String.IsNullOrEmpty(version) Then
                                            Dim line = version.Split(New Char() {ChrW(10)}, StringSplitOptions.RemoveEmptyEntries)
                                            For Each ars In line
                                                If ars.Contains("total_blocks") Then
                                                    intSectorB0 = CInt(Convert.ToInt64(ars.Remove(0, ars.IndexOf(":") + 1)))
                                                End If
                                            Next
                                        End If
                                    End If
                                End If
                            Else
                                If valu.Contains("storage_info") Then
                                    Dim version = valu.Replace(CStr(""""), CStr("")).Replace(CStr("storage_info: "), CStr("")).Replace(CStr(", "), CStr(vbLf)).Replace(",", vbLf)
                                    If Not String.IsNullOrEmpty(version) Then
                                        Dim line = version.Split(New Char() {ChrW(10)}, StringSplitOptions.RemoveEmptyEntries)
                                        For Each ars In line
                                            If ars.Contains("total_blocks") Then
                                                intSectorB0 = CInt(Convert.ToInt64(ars.Remove(0, ars.IndexOf(":") + 1)))
                                            End If
                                            If ars.Contains("block_size") Then
                                                RichLogs(" ⦁ Storage type : ", Color.White, False, False)
                                                If Convert.ToInt64(ars.Remove(0, ars.IndexOf(":") + 1)) = 512 Then
                                                    qualcom.TypeMemory = "emmc"
                                                    SectorSize = "512"
                                                    SectorSize = 512
                                                    RichLogs("eMMC", Color.DeepSkyBlue, True, True)
                                                Else
                                                    qualcom.TypeMemory = "ufs"
                                                    SectorSize = "4096"
                                                    SectorSize = 4096
                                                    RichLogs("UFS", Color.DeepSkyBlue, True, True)
                                                End If
                                            End If
                                            If ars.Contains("manufacturer_id") Then
                                                RichLogs(" ⦁ Manufacturer ID : ", Color.White, False, False)
                                                RichLogs("0x" & Convert.ToInt64(ars.Remove(0, ars.IndexOf(":") + 1)).ToString("X"), Color.DeepSkyBlue, True, True)
                                                RichLogs(" ⦁ Storage Name : ", Color.White, False, False)
                                                RichLogs(Emmcid("0x" & Convert.ToInt64(ars.Remove(0, ars.IndexOf(":") + 1)).ToString("X")), Color.DeepSkyBlue, True, True)
                                            End If
                                            If ars.Contains("fw_version") Then
                                                RichLogs(" ⦁ Fw Verson : ", Color.White, False, False)
                                                Dim fwrev = "0x" & Convert.ToInt64(ars.Remove(0, ars.IndexOf(":") + 1)).ToString("X")
                                                RichLogs(fwrev, Color.DeepSkyBlue, True, True)
                                            End If
                                            If ars.Contains("serial_num:") Then
                                                RichLogs(" ⦁ Serial Number : ", Color.White, False, False)
                                                Dim serialnumber = "0x" & Convert.ToInt64(ars.Remove(0, ars.IndexOf(":") + 1)).ToString("X")
                                                RichLogs(serialnumber, Color.DeepSkyBlue, True, True)
                                            End If
                                            If ars.Contains("prod_name") Then
                                                RichLogs(" ⦁ Product name : ", Color.White, False, False)
                                                RichLogs(ars.Remove(0, ars.IndexOf(":") + 1), Color.DeepSkyBlue, True, True)
                                            End If
                                        Next
                                    End If
                                End If
                            End If
                            If valu.Contains("UFS Inquiry Command Output") Then
                                RichLogs(" ⦁ UFS ID : ", Color.White, False, False)
                                RichLogs(valu.Substring(valu.IndexOf(":") + 1), Color.DeepSkyBlue, True, True)
                            End If
                        End If
                    End While
                End If
            End If
            writefile(pkt.pkt_storage(1))
            buffer = readbuffer()
            str = Encoding.UTF8.GetString(buffer, 0, buffer.Length)
            If str.Contains("""ACK""") Then
                Dim text As String = "<firehose-response>" & str & vbLf & "</firehose-response>"
                Dim tr = text.Replace(CStr("<?xml version=""1.0"" encoding=""UTF-8"" ?>"), CStr(vbLf)).Replace("<data>", "").Replace("</data>", "").Replace("{", "").Replace("}", "").Replace("INFO: ", "")
                If tr.Contains("log") OrElse Not tr.Contains(";") Then
                    Dim xmlTextReader As XmlTextReader = New XmlTextReader(New StringReader(tr))
                    While xmlTextReader.Read()
                        If xmlTextReader.NodeType = XmlNodeType.Element AndAlso Equals(xmlTextReader.Name.ToLower(), "log") Then
                            Dim valu = xmlTextReader.GetAttribute("value")
                            If valu.Contains("num_partition_sectors") Then intSectorB2 = CInt(Convert.ToInt64(valu.Substring(valu.IndexOf("=") + 1)))
                            If intSectorB2 = 0 Then
                                If valu.Contains("storage_info") Then
                                    Dim version = valu.Replace(CStr(""""), CStr("")).Replace(CStr("storage_info: "), CStr("")).Replace(CStr(", "), CStr(vbLf)).Replace(",", vbLf)
                                    If Not String.IsNullOrEmpty(version) Then
                                        Dim line = version.Split(New Char() {ChrW(10)}, StringSplitOptions.RemoveEmptyEntries)
                                        For Each ars In line
                                            If ars.Contains("total_blocks") Then intSectorB2 = CInt(Convert.ToInt64(ars.Remove(0, ars.IndexOf(":") + 1)))
                                        Next
                                    End If
                                End If
                            End If
                        End If
                    End While
                End If
            End If
            writefile(pkt.pkt_storage(2))
            buffer = readbuffer()
            str = Encoding.UTF8.GetString(buffer, 0, buffer.Length)
            If str.Contains("""ACK""") Then
                Dim text As String = "<firehose-response>" & str & vbLf & "</firehose-response>"
                Dim tr = text.Replace(CStr("<?xml version=""1.0"" encoding=""UTF-8"" ?>"), CStr(vbLf)).Replace("<data>", "").Replace("</data>", "").Replace("{", "").Replace("}", "").Replace("INFO: ", "")
                If tr.Contains("log") Or Not tr.Contains(";") Then
                    Dim xmlTextReader As XmlTextReader = New XmlTextReader(New StringReader(tr))
                    While xmlTextReader.Read()
                        If xmlTextReader.NodeType = XmlNodeType.Element AndAlso Equals(xmlTextReader.Name.ToLower(), "log") Then
                            Dim valu = xmlTextReader.GetAttribute("value")
                            If valu.Contains("num_partition_sectors") Then intSectorB1 = CInt(Convert.ToInt64(valu.Substring(valu.IndexOf("=") + 1)))
                            If intSectorB1 = 0 Then
                                If valu.Contains("storage_info") Then
                                    Dim version = valu.Replace(CStr(""""), CStr("")).Replace(CStr("storage_info: "), CStr("")).Replace(CStr(", "), CStr(vbLf)).Replace(",", vbLf)
                                    If Not String.IsNullOrEmpty(version) Then
                                        Dim line = version.Split(New Char() {ChrW(10)}, StringSplitOptions.RemoveEmptyEntries)
                                        For Each ars In line
                                            If ars.Contains("total_blocks") Then intSectorB1 = CInt(Convert.ToInt64(ars.Remove(0, ars.IndexOf(":") + 1)))
                                        Next
                                    End If
                                End If
                            End If
                        End If
                    End While
                End If
            End If
            writefile(pkt.pkt_storage(3))
            buffer = readbuffer()
            str = Encoding.UTF8.GetString(buffer, 0, buffer.Length)
            If str.Contains("""ACK""") Then
                Dim text As String = "<firehose-response>" & str & vbLf & "</firehose-response>"
                Dim tr = text.Replace(CStr("<?xml version=""1.0"" encoding=""UTF-8"" ?>"), CStr(vbLf)).Replace("<data>", "").Replace("</data>", "").Replace("{", "").Replace("}", "").Replace("INFO: ", "")
                If tr.Contains("log") Or Not tr.Contains(";") Then
                    Dim xmlTextReader As XmlTextReader = New XmlTextReader(New StringReader(tr))
                    While xmlTextReader.Read()
                        If xmlTextReader.NodeType = XmlNodeType.Element AndAlso Equals(xmlTextReader.Name.ToLower(), "log") Then
                            Dim valu = xmlTextReader.GetAttribute("value")
                            If valu.Contains("num_partition_sectors") Then intSectorB3 = CInt(Convert.ToInt64(valu.Substring(valu.IndexOf("=") + 1)))
                            If intSectorB3 = 0 Then
                                If valu.Contains("storage_info") Then
                                    Dim version = valu.Replace(CStr(""""), CStr("")).Replace(CStr("storage_info: "), CStr("")).Replace(CStr(", "), CStr(vbLf)).Replace(",", vbLf)
                                    If Not String.IsNullOrEmpty(version) Then
                                        Dim line = version.Split(New Char() {ChrW(10)}, StringSplitOptions.RemoveEmptyEntries)
                                        For Each ars In line
                                            If ars.Contains("total_blocks") Then intSectorB3 = CInt(Convert.ToInt64(ars.Remove(0, ars.IndexOf(":") + 1)))
                                        Next
                                    End If
                                End If
                            End If
                        End If
                    End While
                End If
            End If
            writefile(pkt.pkt_storage(4))
            buffer = readbuffer()
            str = Encoding.UTF8.GetString(buffer, 0, buffer.Length)
            If str.Contains("""ACK""") Then
                Dim text As String = "<firehose-response>" & str & vbLf & "</firehose-response>"
                Dim tr = text.Replace(CStr("<?xml version=""1.0"" encoding=""UTF-8"" ?>"), CStr(vbLf)).Replace("<data>", "").Replace("</data>", "").Replace("{", "").Replace("}", "").Replace("INFO: ", "")
                If tr.Contains("log") Or Not tr.Contains(";") Then
                    Dim xmlTextReader As XmlTextReader = New XmlTextReader(New StringReader(tr))
                    While xmlTextReader.Read()
                        If xmlTextReader.NodeType = XmlNodeType.Element AndAlso Equals(xmlTextReader.Name.ToLower(), "log") Then
                            Dim valu = xmlTextReader.GetAttribute("value")
                            If valu.Contains("num_partition_sectors") Then intSectorB4 = CInt(Convert.ToInt64(valu.Substring(valu.IndexOf("=") + 1)))
                            If intSectorB4 = 0 Then
                                If valu.Contains("storage_info") Then
                                    Dim version = valu.Replace(CStr(""""), CStr("")).Replace(CStr("storage_info: "), CStr("")).Replace(CStr(", "), CStr(vbLf)).Replace(",", vbLf)
                                    If Not String.IsNullOrEmpty(version) Then
                                        Dim line = version.Split(New Char() {ChrW(10)}, StringSplitOptions.RemoveEmptyEntries)
                                        For Each ars In line
                                            If ars.Contains("total_blocks") Then intSectorB4 = CInt(Convert.ToInt64(ars.Remove(0, ars.IndexOf(":") + 1)))
                                        Next
                                    End If
                                End If
                            End If
                        End If
                    End While
                End If
            End If
            writefile(pkt.pkt_storage(5))
            buffer = readbuffer()
            str = Encoding.UTF8.GetString(buffer, 0, buffer.Length)
            If str.Contains("""ACK""") Then
                Dim text As String = "<firehose-response>" & str & vbLf & "</firehose-response>"
                Dim tr = text.Replace(CStr("<?xml version=""1.0"" encoding=""UTF-8"" ?>"), CStr(vbLf)).Replace("<data>", "").Replace("</data>", "").Replace("{", "").Replace("}", "").Replace("INFO: ", "")
                If tr.Contains("log") Or Not tr.Contains(";") Then
                    Dim xmlTextReader As XmlTextReader = New XmlTextReader(New StringReader(tr))
                    While xmlTextReader.Read()
                        If xmlTextReader.NodeType = XmlNodeType.Element AndAlso Equals(xmlTextReader.Name.ToLower(), "log") Then
                            Dim valu = xmlTextReader.GetAttribute("value")
                            If valu.Contains("num_partition_sectors") Then intSectorB5 = CInt(Convert.ToInt64(valu.Substring(valu.IndexOf("=") + 1)))
                            If intSectorB5 = 0 Then
                                If valu.Contains("storage_info") Then
                                    Dim version = valu.Replace(CStr(""""), CStr("")).Replace(CStr("storage_info: "), CStr("")).Replace(CStr(", "), CStr(vbLf)).Replace(",", vbLf)
                                    If Not String.IsNullOrEmpty(version) Then
                                        Dim line = version.Split(New Char() {ChrW(10)}, StringSplitOptions.RemoveEmptyEntries)
                                        For Each ars In line
                                            If ars.Contains("total_blocks") Then intSectorB5 = CInt(Convert.ToInt64(ars.Remove(0, ars.IndexOf(":") + 1)))
                                        Next
                                    End If
                                End If
                            End If
                        End If
                    End While
                End If
            End If
            If qualcom.TypeMemory = "emmc" Then
                If intSectorB0 <> 0 AndAlso intSectorB1 <> 0 AndAlso intSectorB2 <> 0 Then
                    RichLogs(" ⦁ Boot 1 : ", Color.White, False, False)
                    RichLogs(GetFileSize(intSectorB1 * SectorSize), Color.DeepSkyBlue, True, True)
                    RichLogs(" ⦁ Boot 2 : ", Color.White, False, False)
                    RichLogs(GetFileSize(intSectorB2 * SectorSize), Color.DeepSkyBlue, True, True)
                    RichLogs(" ⦁ RPMB : ", Color.White, False, False)
                    RichLogs(GetFileSize(intSectorB2 * SectorSize), Color.DeepSkyBlue, True, True)
                    RichLogs(" ⦁ Userarea : ", Color.White, False, False)
                    Dim diskdrive As Long = Math.Round(Convert.ToDouble(intSectorB0) * SectorSize + Convert.ToDouble(intSectorB1) * SectorSize + Convert.ToDouble(intSectorB1) * SectorSize + Convert.ToDouble(intSectorB1) * SectorSize)
                    RichLogs(GetFileSize(diskdrive), Color.DeepSkyBlue, True, True)
                End If
            Else
                If intSectorB0 <> 0 AndAlso intSectorB1 <> 0 AndAlso intSectorB2 <> 0 AndAlso intSectorB3 <> 0 AndAlso intSectorB4 <> 0 AndAlso intSectorB5 <> 0 Then
                    RichLogs(" ⦁ Lun 0 : ", Color.White, False, False)
                    Dim diskdrive As Long = Math.Round(Convert.ToDouble(intSectorB0) * SectorSize + Convert.ToDouble(intSectorB1) * SectorSize + Convert.ToDouble(intSectorB1) * SectorSize + Convert.ToDouble(intSectorB1) * SectorSize)
                    RichLogs(GetFileSize(diskdrive), Color.DeepSkyBlue, True, True)
                    RichLogs(" ⦁ Lun 1 : ", Color.White, False, False)
                    RichLogs(GetFileSize(intSectorB1 * SectorSize), Color.DeepSkyBlue, True, True)
                    RichLogs(" ⦁ Lun 2 : ", Color.White, False, False)
                    RichLogs(GetFileSize(intSectorB2 * SectorSize), Color.DeepSkyBlue, True, True)
                    RichLogs(" ⦁ Lun 3 : ", Color.White, False, False)
                    RichLogs(GetFileSize(intSectorB3 * SectorSize), Color.DeepSkyBlue, True, True)
                    RichLogs(" ⦁ Lun 4 : ", Color.White, False, False)
                    RichLogs(GetFileSize(intSectorB4), Color.DeepSkyBlue, True, True)
                    RichLogs(" ⦁ Lun 5 : ", Color.White, False, False)
                    RichLogs(GetFileSize(intSectorB5 * SectorSize), Color.DeepSkyBlue, True, True)
                End If
            End If
            Return True
        End Function
        Public Function Emmcid(ByVal s As String) As String
            If s = "0xA8" Then
                Return "UNKOWN"
            ElseIf s = "0x15" Or s = "0x1CE" Then
                Return "SAMSUNG"
            ElseIf s = "0x15" Or s = "0x11" Then
                Return "Toshiba"
            ElseIf s = "0x90" Or s = "0x1AD" Then
                Return "SkHynix"
            ElseIf s = "0x13" Then
                Return "Micron"
            ElseIf s = "0x88" Then
                Return "Foresee"
            ElseIf s = "0x9D" Then
                Return "ISSI"
            ElseIf s = "0xFE" Then
                Return "Micron"
            ElseIf s = "0x02" Or s = "0x45" Then
                Return "SanDisk"
            ElseIf s = "0x70" Or s = "0x79" Then
                Return "Kingston"
            Else
                Return "Leahkinn"
            End If
        End Function
#End Region ' toragedrive
    End Class
End Namespace
