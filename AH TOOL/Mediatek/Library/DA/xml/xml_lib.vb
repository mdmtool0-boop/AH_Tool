Imports System.IO
Imports System.Text
Imports adblib
Imports AH_Tools.AH_Tools.advanced
Imports AH_Tools.AH_Tools.Mediatek.config
Imports AH_Tools.AH_Tools.Mediatek.library.DA.xml.extension
Imports AH_Tools.AH_Tools.Qualcomm
Imports AH_Tools.AH_Tools.usb
Imports AH_Tools.ColokToolUI
Imports DevExpress.XtraBars.Ribbon
Imports DevExpress.XtraEditors

Namespace AH_Tools.Mediatek.library.DA.xml
    Public Class StorageInfo
        Public storagetype As String
        Public block_size As Long
        Public cid As String
        ' UFS specific properties
        Public lua0_size As Long
        Public lua1_size As Long
        Public lua2_size As Long
        Public lua3_size As Long
        Public ram_size As String
        Public vendor_id As String
        Public fwver As String
        Public battery_voltage As String
        Public random_id As String
        ' EMMC specific properties
        Public boot1_size As Long
        Public boot2_size As Long
        Public rpmb_size As Long
        Public user_size As Long
        Public gp1_size As Long
        Public gp2_size As Long
        Public gp3_size As Long
        Public gp4_size As Long

        ' NAND specific properties
        Public page_size As Long
        Public spare_size As Long
        Public total_size As Long
        Public page_parity_size As Long
        Public sub_type As String
    End Class
    Friend Class FileSysOp
        Public key As String
        Public file_path As String

        Public Sub New(ByVal key As String, ByVal file_path As String)
            Me.key = key
            Me.file_path = file_path
        End Sub
    End Class
    Friend Class DwnFile
        Public checksum As String
        Public info As String
        Public source_file As String
        Public packet_length As Long
        Public Sub New(ByVal checksum As String, ByVal info As String, ByVal source_file As String, ByVal packet_length As Long)
            Me.checksum = checksum
            Me.info = info
            Me.source_file = source_file
            Me.packet_length = packet_length
        End Sub
    End Class
    Friend Class UpFile
        Public checksum As String
        Public info As String
        Public target_file As String
        Public packet_length As Long

        Public Sub New(ByVal checksum As String, ByVal info As String, ByVal target_file As String, ByVal packet_length As Long)
            Me.checksum = checksum
            Me.info = info
            Me.target_file = target_file
            Me.packet_length = packet_length

        End Sub
    End Class
    Public Class DAXML
        Public mtk As mtk_class
        Public daconfig As daconfig
        Public config As mtk_config
        Public xmlft As XmlFlashExt
        Public cmd As XMLCmd
        Public partition As partition
        Public patch As Boolean = False
        Private storage As StorageInfo
        Private emmc As EmmcInfo
        Public ufs As UfsInfo
        Private nand As NandInfo
        Private nor As NorInfo
        Public Sub New(ByVal mtk As mtk_class, ByVal daconfig As daconfig)
            Me.mtk = mtk
            Me.daconfig = daconfig
            Me.config = mtk.config
            xmlft = New XmlFlashExt(mtk, Me)
            cmd = New XMLCmd(mtk)
            partition = New partition(mtk, AddressOf read_gpt, AddressOf read_pmt)
        End Sub
        Private Function get_field(ByVal data As Object, ByVal fieldname As String) As String
            If TypeOf data Is Byte() OrElse TypeOf data Is Byte() Then
                data = Encoding.UTF8.GetString(DirectCast(data, Byte()))
            End If
            Dim str As String = TryCast(data, String)
            Dim start As Integer = str.IndexOf($"<{fieldname}>")
            If start <> -1 Then
                Dim [end] As Integer = str.IndexOf($"</{fieldname}>", start + fieldname.Length + 2)
                If start <> -1 AndAlso [end] <> -1 Then
                    Return str.Substring(start + fieldname.Length + 2, [end] - start - fieldname.Length - 2)
                End If
            End If
            Return String.Empty
        End Function
        Public Function read_pmt(Optional ByVal arg1 As Boolean = False, Optional ByVal arg2 As String = "user") As (Byte(), List(Of Partf))
            Return partition.get_pmt(arg1, arg2)
        End Function
        Public Function read_gpt(ByVal addr As Long, ByVal length As Long, ByVal parttype As Object, Optional ByVal display As Boolean = False) As Byte()




            Dim storage? As Integer = Nothing
            If parttype Is Nothing Then
                parttype = If(daconfig.flashtype = "emmc", "user", "lu3")
            End If
            Dim partinfo = getstorage(parttype, length)
            If partinfo.Item2 = Nothing Then
                Return Nothing
            End If
            Dim wow = partinfo
            storage = wow.Item1
            parttype = wow.Item2
            '   length = wow.Item2
            Dim success = send_command(cmd.cmd_read_flash(partition:=$"{parttype}", offset:=CInt(addr), length:=CInt(length)), noack:=True)
            If CBool(success) Then
                Dim go1 = get_command_result()
                Dim scmd1 = go1.Item1
                Dim result1 = go1.Item2
                If scmd1 = "CMD:UPLOAD-FILE" Then
                    Dim data = DownloadUpFileRaw(CType(result1, UpFile))
                    Dim go2 = get_command_result()
                    Dim scmd2 = go2.Item1
                    Dim result2 = go2.Item2
                    If $"{result2}" = "START" Then
                        Return data
                    End If
                End If
            End If
            sendack()
            Dim go = get_command_result()
            Dim scmd = go.Item1
            Dim result = go.Item2
            Return New Byte() {}
        End Function
        Public Function shutdown(Optional ByVal disconnect As Boolean = False) As Boolean
            Dim success As Boolean = xsend(cmd.cmd_reboot(disconnect:=disconnect))
            If success Then
                Dim result = get_response()
                If result = "OK" Then
                    result = get_response()
                    If get_field(result, "command") = "CMD:END" Then
                        If sendack() Then
                            success = True
                        Else
                            success = False
                        End If
                    End If
                End If
            End If
            winUsb.IsClose()
            Return success
        End Function
        Public Function read_by_name(ByVal addr As Long, ByVal length As Long, ByVal filename As String, Optional ByVal parttype As Object = Nothing) As Byte()
            Dim storage? As Integer = Nothing
            If parttype Is Nothing Then
                parttype = If(daconfig.flashtype = "emmc", "user", "lu3")
            End If
            Dim partinfo = getstorage(parttype, length)
            If partinfo.Item2 = Nothing Then
                Return Nothing
            End If
            Dim wow = partinfo
            storage = wow.Item1
            parttype = wow.Item2
            '  length = wow.Item2
            Console.WriteLine($"read by name -> filename: {filename} parttype: {parttype} addr: {addr}  leng: {length}")
            If Convert.ToBoolean(send_command(cmd.cmd_read_partition(filename), True)) = True Then
                Dim go = get_command_result()
                Dim scmd = go.Item1
                Dim result = go.Item2
                Dim tempVar As Boolean = TypeOf result Is UpFile
                Dim file As UpFile = If(tempVar, CType(result, UpFile), Nothing)
                If tempVar Then
                    Dim data = DownloadUpFileRaw(result:=file)
                    Dim go1 = get_command_result()
                    Dim scmd1 = go1.Item1
                    Dim result1 = go1.Item2
                    If $"{result1}" = "START" Then
                        Return data
                    End If
                End If
            End If
            Return Nothing
        End Function
        Public Function read_partition(ByVal addr As Long, ByVal length As Long, ByVal filename As String, ByVal destination As String, Optional ByVal parttype As Object = Nothing) As Boolean
            Dim storage? As Integer = Nothing
            parttype = If(daconfig.flashtype = "emmc", "user", "lu3")
            Dim partinfo = getstorage(parttype, length)
            If partinfo.Item2 = Nothing Then
                Return False
            End If
            Dim wow = partinfo
            storage = wow.Item1
            parttype = wow.Item2
            '  length = wow.Item2
            Console.WriteLine($"readflash -> filename: {filename} parttype: {parttype} addr: {addr}  leng: {length}")
            Dim success = send_command(cmd.cmd_read_partition(filename), True)
            If DirectCast(success, Boolean) Then
                Dim res = get_command_result()
                Dim tempVar As Boolean = TypeOf res.Item2 Is UpFile
                Dim file As UpFile = If(tempVar, CType(res.Item2, UpFile), Nothing)
                If tempVar Then
                    Call (New FileInfo(destination)).Delete()
                    If DownloadUpFile(result:=file, destination) Then
                        Dim go = get_command_result()
                        Dim scmd = go.Item1
                        Dim result = go.Item2
                        If $"{result}" = "START" Then
                            Return scmd = "CMD:START"
                        End If
                    End If
                End If
            End If
            Return False
        End Function
        Public Function read_partitionGPT() As Boolean
            Dim storage? As Integer = Nothing



            Dim success = send_command(cmd.cmd_read_partition("PGPT"), True)
            If DirectCast(success, Boolean) Then
                Dim res = get_command_result()
                Dim tempVar As Boolean = TypeOf res.Item2 Is UpFile
                Dim file As UpFile = If(tempVar, CType(res.Item2, UpFile), Nothing)
                If tempVar Then
                    Call (New FileInfo("PGPT.bin")).Delete()
                    If DownloadUpFile(result:=file, "PGPT.bin") Then
                        Dim go = get_command_result()
                        Dim scmd = go.Item1
                        Dim result = go.Item2
                        If $"{result}" = "START" Then
                            Return scmd = "CMD:START"
                        End If
                    End If
                End If
            End If
            Return False
        End Function
        Public Function read_to_bytes(ByVal addr As Long, ByVal length As Long, ByVal parttype As Object) As Byte()
            Console.WriteLine($"read_tobyte: {addr:x} {length:x}  {parttype}")
            Dim storage? As Integer = Nothing
            Dim partinfo = getstorage(parttype, length)
            If partinfo.Item2 = Nothing Then
                Return Nothing
            End If
            Dim wow = partinfo
            storage = wow.Item1
            parttype = wow.Item2
            length = wow.Item2
            Dim success = send_command(cmd.cmd_read_flash(partition:=$"{parttype}", offset:=addr, length:=length), True)
            If CBool(success) Then
                Console.WriteLine($"read_tobyte: {addr:x} {length:x}  {parttype}")
                Dim result = get_command_result()
                If result.Item1 = "CMD:UPLOAD-FILE" Then
                    Dim data = DownloadUpFileRaw(CType(result.Item2, UpFile))
                    result = get_command_result()
                    Console.WriteLine($"read_start: {result} ")
                    If $"{result.Item2}" = "START" Then
                        Return data
                    End If
                End If
            End If
            Return Nothing
        End Function

        Public Function FlashDownload(ByVal mem_offset As Long, ByVal mem_length As Long, ByVal partition As String, ByVal filepath As Object, Optional ByVal parttype As Object = Nothing) As Boolean
            Dim storage? As Integer = Nothing
            If parttype Is Nothing Then
                parttype = If(daconfig.flashtype = "emmc", "user", "lu3")
            End If



            Dim partinfo = getstorage(parttype, mem_length)



            If partinfo.Item2 = Nothing Then
                Return False
            End If
            Dim wow = partinfo
            storage = wow.Item1
            Console.WriteLine($"is heeeeeeeeeee 1")
            parttype = wow.Item2
            Console.WriteLine($"is heeeeeeeeeee 2")
         '   mem_length = wow.Item2

            Console.WriteLine($"is heeeeeeeeeee 3")


            Console.WriteLine($"write_flash -> {partition}  {mem_offset}  {mem_length}  {parttype}")
            Dim command = cmd.cmd_write_partition(partition:=partition)
            Dim result = send_command(command, True)
            If DirectCast(result, Boolean) Then
                Dim success = get_command_result()
                senexist()
                success = get_command_result()
                senexist()
                success = get_command_result()
                If success.Item1 = "CMD:DOWNLOAD-FILE" Then
                    If UploadSprase(CType(success.Item2, DwnFile), data:=filepath) Then
                        Return True
                    End If
                End If
            End If
            Return False
        End Function
        Public Function FlashUpgrade(ByVal partitions As List(Of partitionaddr), ByVal filexml As String) As Boolean
            RichLogs($" ⦁ Flash Mode :", Color.White)
            RichLogs($"Frimware Upgrade", Color.GreenYellow, True, True)
            RichLogs($" ⦁ Analyzing", Color.White)
            RichLogs($" {Path.GetFileName(filexml)}", Color.GreenYellow)
            RichLogs($"...", Color.White)
            Dim update = cmd.cmd_flash_update(partitions, filexml, Directory.GetCurrentDirectory())
            Dim command = Encoding.UTF8.GetBytes(update).Concat(New Byte(0) {}).ToArray()
            Dim success = send_command(command, True)
            If DirectCast(success, Boolean) Then
                Dim xml = File.ReadAllBytes(filexml)
                If get_command_result().Item1 <> "CMD:DOWNLOAD-FILE" Then
                    Return False
                End If
                If Not ack_value(xml.Length) Then
                    Return False
                End If
                If get_response() <> "OK" Then
                    Return False
                End If
                If Not ack_value(0) Then
                    Return False
                End If
                If get_response() <> "OK" Then
                    Return False
                End If
                If Not xsend(xml) Then
                    Return False
                End If
                If get_response() <> "OK" Then
                    Return False
                End If
                If Not senexist() Then
                    Return False
                End If
                If get_command_result().Item1 <> "CMD:FILE-SYS-OPERATION" Then
                    Return False
                End If
                If Not sendack() Then
                    Return False
                End If
                If get_command_result().Item1 <> "CMD:FILE-SYS-OPERATION" Then
                    Return False
                End If
                If get_command_result().Item1 <> "CMD:FILE-SYS-OPERATION" Then
                    Return False
                End If
                Dim pos As Integer = 0
                success = False
                For Each part In partitions
                    If Not DirectCast(success, Boolean) Then
                        RichLogs("OK", Color.GreenYellow, True, True)
                    End If
                    success = True
                    RichLogs(" Writing ", Color.White, False, False)
                    RichLogs(part.partname, Color.DeepSkyBlue, True, True)
                    RichLogs(" ...", Color.White, False, False)
                    If Not senexist() Then
                        Exit For
                    End If
                    If get_command_result().Item1 <> "CMD:FILE-SYS-OPERATION" Then
                        Exit For
                    End If
                    If Not senexist() Then
                        Exit For
                    End If
                    Dim xnxx = get_command_result()
                    Dim cmd = xnxx.Item1
                    Dim res = xnxx.Item2
                    Console.WriteLine($"sendx============CMD:DOWNLOAD-FILE============== {cmd} {res}")
                    If cmd IsNot "CMD:DOWNLOAD-FILE" Then
                        Exit For
                    End If
                    If UploadSprase(CType(res, DwnFile), CType(res, DwnFile).source_file) Then
                        RichLogs("OK", Color.GreenYellow, True, True)
                        pos += 1
                    Else
                        Exit For
                    End If
                Next part
                If pos = partitions.Count Then
                    Return True
                Else
                    RichLogs("Failed", Color.Red, True, True)
                End If
            End If
            Return False
        End Function
        Public Function FlashformatAll(ByVal partitions As List(Of partitionaddr), ByVal filexml As String) As Boolean
            RichLogs($" ⦁ Flash Mode :", Color.White)
            RichLogs($"Format + Download", Color.GreenYellow, True, True)
            RichLogs($" ⦁ Formating All Partitions... ", Color.White)
            Dim success = send_command(cmd.cmd_erase_all(partition:="ALL", 0))
            If CBool(success) Then
                RichLogs("OK", Color.FromArgb(0, 192, 0), True, True)
                RichLogs($" ⦁ Analyzing", Color.White)
                RichLogs($" {Path.GetFileName(filexml)}", Color.GreenYellow)
                RichLogs($"...", Color.White)
                success = send_command(cmd.cmd_flash_all(partitions, filexml), True)
                If CBool(success) Then
                    Dim xml = File.ReadAllBytes(filexml)
                    If get_command_result().Item1 <> "CMD:DOWNLOAD-FILE" Then
                        Return False
                    End If
                    If Not ack_value(xml.Length) Then
                        Return False
                    End If
                    If get_response() <> "OK" Then
                        Return False
                    End If
                    If Not ack_value(0) Then
                        Return False
                    End If
                    If get_response() <> "OK" Then
                        Return False
                    End If
                    If Not xsend(xml) Then
                        Return False
                    End If
                    If get_response() <> "OK" Then
                        Return False
                    End If
                    If get_command_result().Item1 <> "CMD:FILE-SYS-OPERATION" Then
                        Return False
                    End If
                    Dim pos As Integer = 0
                    success = False
                    For Each part In partitions
                        If Not CBool(success) Then
                            RichLogs("OK", Color.GreenYellow, True, True)
                        End If
                        success = True
                        RichLogs(" Writing ", Color.White, False, False)
                        RichLogs(part.partname, Color.DeepSkyBlue, True, True)
                        RichLogs(" ...", Color.White, False, False)
                        If Not senexist() Then
                            Return False
                        End If
                        If get_command_result().Item1 <> "CMD:FILE-SYS-OPERATION" Then
                            Return False
                        End If
                        If Not senexist() Then
                            Return False
                        End If
                        Dim xnxx = get_command_result()
                        Dim cmd = xnxx.Item1
                        Dim res = xnxx.Item2
                        Console.WriteLine($"file download: {cmd}  {res}")
                        If cmd IsNot "CMD:DOWNLOAD-FILE" Then
                            Exit For
                        End If
                        If UploadSprase(CType(res, DwnFile), CType(res, DwnFile).source_file) Then
                            RichLogs("OK", Color.GreenYellow, True, True)
                            pos += 1
                        Else
                            Exit For
                        End If
                    Next part
                    If pos = partitions.Count Then
                        Return True
                    Else
                        RichLogs("Failed", Color.Red, True, True)
                    End If
                Else
                    RichLogs("Failed", Color.Red, True, True)
                End If
            Else
                RichLogs("Failed", Color.Red, True, True)
            End If
            Return False
        End Function
        Public Function format_flash(ByVal addr As Long, ByVal length As Long, Optional ByVal parttype As Object = Nothing, Optional ByVal display As Boolean = False) As Boolean
            Dim storage? As Integer = Nothing
            If parttype Is Nothing Then
                parttype = If(daconfig.flashtype = "emmc", "user", "lu3")
            End If
            Dim wq = getstorage(parttype, length)
            storage = wq.Item1
            parttype = wq.Item2
            length = wq.Item3
            If storage = 0 Then
                Return False
            End If
            Dim command = cmd.cmd_erase_flash(partition:=DirectCast(parttype, String), offset:=addr, length:=length)
            Console.WriteLine($"FormaFlash -> {command}")
            Dim respon = send_command(command)
            If DirectCast(respon, Boolean) Then
                Return True
            Else
                Return False
            End If
        End Function
        Public Function upload_da() As Boolean
            If upload_da1() Then
                ProcessLog("Sending 2nd DA...")
                RichLogs($"Sending 2nd DA...", Color.White)
                Dim adress = &H40000000UI
                Dim host = &H8CDCE0UI
                If daconfig.da_loader.region(2).m_start_addr = &H80000000UI Then
                    adress = &H80000000UI
                End If
                If Not boot_to_new(adress, daconfig.da2, host) Then
                    Return False
                End If
                RichLogs("OK", Color.GreenYellow, True, True)
                Console.WriteLine($"setup_hw_init")
                change_usb_speed()
                RichLogs($"SLA Status : ", Color.White)
                Dim status = check_sla()
                If status = "ENABLED" Then
                    RichLogs("ENABLED", Color.Red, True, True)
                    ProcessLog("Authorizing SLA Settings...")
                    RichLogs($"Authorizing SLA Settings...", Color.White)
                    Dim gettoken = get_dev_info()
                    Dim rnd = String.Empty
                    Dim hrid = String.Empty
                    Dim socid = String.Empty
                    For Each keys In gettoken
                        Console.WriteLine($"{keys.Key} {keys.Value}")
                        If $"{keys.Key}" = "rnd" Then
                            rnd = $"{keys.Value}"
                        End If
                        If $"{keys.Key}" = "hrid" Then
                            hrid = $"{keys.Value}"
                        End If
                        If $"{keys.Key}" = "socid" Then
                            socid = $"{keys.Value}"
                        End If
                    Next keys
                    If String.IsNullOrEmpty(rnd) AndAlso String.IsNullOrEmpty(hrid) Then
                        RichLogs("Failed Get token Devices", Color.Red, True, True)
                        Return False
                    End If
                    Console.WriteLine($"{hrid}{rnd}")
                    Dim auth As String = String.Empty
                    Dim credit = 0
                    Dim serviceid = 0
                    Dim mtk = "mtk_v6"
                    If User_List.Patch = "auth-v2" Then
                        credit = prices_list.TANZANITE.Item1
                        serviceid = prices_list.TANZANITE.Item2
                        mtk = "TANZANITE"
                        auth = Convert.ToBase64String($"0200000001340220{socid}0310{rnd}".HexToBytes()).UrlEncode()
                    ElseIf User_List.Patch = "auth-v12" Then
                        credit = prices_list.DEGAS.Item1
                        serviceid = 11 ' prices_list.DEGAS.Item2
                        auth = Convert.ToBase64String($"0200000001340220{socid}0310{rnd}".HexToBytes()).UrlEncode()
                        mtk = "DEGAS"
                    ElseIf User_List.Patch = "auth-v22" Then
                        credit = prices_list.MALACHITE_OLD.Item1
                        serviceid = prices_list.MALACHITE_OLD.Item2
                        auth = Convert.ToBase64String($"{hrid}{rnd}".HexToBytes()).UrlEncode()
                        mtk = "MALACHITE_OLD"
                    ElseIf User_List.Patch = "auth" Then
                        credit = prices_list.mtkv6old.Item1
                        serviceid = prices_list.mtkv6old.Item2
                        mtk = "mtk_v6"
                    End If
                    Console.WriteLine($"auth lengh: {auth}")
                    Dim result As DialogResult = XtraMessageBox.Show($"This Method Uses Credit: {credit & vbNewLine}Are you sure you want to continue?", Main.namesoftware, MessageBoxButtons.YesNo, MessageBoxIcon.Information)
                    If result = DialogResult.No Then
                        RichLogs("Failed", Color.Red, True, True)
                        RichLogs("User Canceled", Color.Red, True, True)
                        Return False
                    End If
                    If User_Reg.Login.Credit > 0 AndAlso User_Reg.Login.Credit - credit >= 0 Then
                        Dim xz = OOps.loplop(auth, mtk, serviceid)
                        Dim success = xz.Item1
                        Dim Data = xz.Item2
                        If Not success Then
                            Return False
                        End If
                        Console.WriteLine(auth)
                        Dim sla = handle_sla(data:=Data)
                        If Not sla Then
                            RichLogs("Failed", Color.Red, True, True)
                            RichLogs("Info : China devices Unsupported Process", Color.Red, True, True)
                            Return False
                        End If
                        RichLogs("OK", Color.GreenYellow, True, True)
                    Else
                        RichLogs("Failed", Color.Red, True, True)
                        RichLogs($"Info : Credit Balance Not Enough!", Color.Red, True, True)
                        Return False
                    End If

                Else
                    RichLogs("DISABLED", Color.GreenYellow, True, True)
                End If
                reinit(display:=True)
                check_lifecycle()
                'RichLogs("DEBUGS LOGS UPLOAD DA", Color.GreenYellow, True, True)
                Return True
            End If
            Return False
        End Function
        Public Function upload_da_multi(brand As String) As Boolean
            If upload_da1() Then
                RichLogs($"Sending 2nd DA...", Color.White)
                ProcessLog("Sending 2nd DA...")
                If Not boot_to(daconfig.da_loader.region(2).m_start_addr, daconfig.da2) Then
                    Return False
                End If
                RichLogs("OK", Color.GreenYellow, True, True)
                Console.WriteLine($"setup_hw_init")
                change_usb_speed()
                RichLogs($"SLA status : ", Color.White)
                Dim status = check_sla()
                If status = "ENABLED" Then
                    RichLogs("ENABLED", Color.Red, True, True)
                    ProcessLog("Authorizing SLA Settings...")
                    RichLogs($"Authorizing SLA Settings...", Color.White)
                    Dim mem As Long = &HFA08528
                    Dim auth As Byte() = "554E4C4F434B544F4F4C5A51363734384852464639313547364A3556353048574D42365343575959464E47545A4C5841324832554C4D303343375347314E504D574A35384D5947504A5943553436353754524B524B574248365A4D4A58535657565552424255304A4B5842514C394B563931574533414B504C31454853454E504E354E30554A4C3342534D42504830375A4351425A4138454E4559534531464E4E5A55424B3656565A5531485351475242424E333742545754304E4D5650354C564E44415838334A35324B564757323753464C544E4743554E595550424448525654345A4156374841594C374C43465A375A413141504D534E38000000000000".HexToBytes()
                    Dim len As Long = &H0
                    If User_List.Patch = "auth-v7" Then
                        mem = &HFA08528
                        auth = "554E4C4F434B544F4F4C5A51363734384852464639313547364A3556353048574D42365343575959464E47545A4C5841324832554C4D303343375347314E504D574A35384D5947504A5943553436353754524B524B574248365A4D4A58535657565552424255304A4B5842514C394B563931574533414B504C31454853454E504E354E30554A4C3342534D42504830375A4351425A4138454E4559534531464E4E5A55424B3656565A5531485351475242424E333742545754304E4D5650354C564E44415838334A35324B564757323753464C544E4743554E595550424448525654345A4156374841594C374C43465A375A413141504D534E38000000000000".HexToBytes()
                    ElseIf User_List.Patch = "auth-v6" Then
                        mem = &H0
                        auth = "46177D7539E98DF6D6FF46C2E5BB459A059F91E5100EA9AE5908804F009E339372BD94D937C366B0320CD58ED905997D2D529E6285E3358EDE178C33BDD067295F4B18E701C39B96A7B6F4C8B8CE3DAC115BAF30254561CC5A64FB9FDCD45A28F7058EBC0A707EC5146C296FF72E7C33C0CC254A2F2A78F6C7BD9D2692B2145C2334A10BEE6D8B9303D8F368E630B49AA2C783A170A5449F7E9DCFF8C8EA8690F05B6F3ED4D3DED5B1FAB30A82E93FBFC91D3B4F03728597AB27E3A4F06600D76FA0D50DE3D8BAD6E0CF45654DBA23121F601130C2AB61B3F4C867E5BC0FD6B25C3F9FEBCD1B3393EF6406AF8C440CE3454C3689AE88405F8A2B875EC0C32A9B".HexToBytes()
                    End If
                    Dim sla = handle_sla_multi(mem, auth)
                    If Not sla Then
                        RichLogs("Failed", Color.Red, True, True)
                        RichLogs("Info:devices Unsupported Process", Color.Red, True, True)
                        Return False
                    End If
                    RichLogs("OK", Color.GreenYellow, True, True)
                Else
                    RichLogs("DISABLED", Color.GreenYellow, True, True)
                End If
                reinit(display:=True)
                check_lifecycle()
                Return True
            End If
            Return False
        End Function
        Private Function handle_sla(Optional ByVal data() As Byte = Nothing) As Boolean
            Dim command = cmd.cmd_security_set_flash_policy(host_mem_offset:=&H4C799E0, length:=data.Length)
            Console.WriteLine($"handle_sla: {command}")
            Dim result = send_command(command)
            If TypeOf result Is DwnFile Or TypeOf result Is DwnFile Then
                Return UploadSprase(DirectCast(result, DwnFile), data)
            Else
                Return False
            End If
        End Function
        Private Function handle_sla_multi(host_mem_offset As Long, Optional ByVal data() As Byte = Nothing) As Boolean
            Dim command = cmd.cmd_security_set_flash_policy(host_mem_offset:=host_mem_offset, length:=data.Length)
            Console.WriteLine($"handle_sla: {command}")
            Dim result = send_command(command)
            If TypeOf result Is DwnFile Or TypeOf result Is DwnFile Then
                Return UploadSprase(DirectCast(result, DwnFile), data)
            Else
                Return False
            End If
        End Function
        Private Function get_dev_info() As Dictionary(Of String, String)
            Dim command = cmd.cmd_get_dev_info()
            send_command(command, noack:=True)
            Dim result = get_command_result()
            Dim tempVar As Boolean = TypeOf result.Item2 Is UpFile
            Dim upload As UpFile = If(tempVar, CType(result.Item2, UpFile), Nothing)
            If tempVar Then
                Dim data = DownloadUpFile(upload)
                result = get_command_result()
                sendack()
                If $"{result.Item2}" = "OK" Then
                    Console.WriteLine($"get_dev_info: {Encoding.UTF8.GetString(data)}")
                    Dim content = New Dictionary(Of String, String)()
                    If data.IndexOf(Encoding.UTF8.GetBytes("rnd")) <> -1 Then
                        content("rnd") = get_field(data, "rnd")
                    End If
                    If data.IndexOf(Encoding.UTF8.GetBytes("hrid")) <> -1 Then
                        content("hrid") = get_field(data, "hrid")
                    End If
                    If data.IndexOf(Encoding.UTF8.GetBytes("socid")) <> -1 Then
                        content("socid") = get_field(data, "socid")
                    End If
                    result = get_command_result()
                    If $"{result.Item2}" = "START" Then
                        Return content
                    End If
                End If
            End If
            Return Nothing
        End Function

        Private Function patch_da(ByVal da1() As Byte, ByVal da2() As Byte) As (Byte(), Byte())
            Dim da1sig_len = daconfig.da_loader.region(1).m_sig_len
            Dim da2sig_len = daconfig.da_loader.region(2).m_sig_len
            Dim foc = mtk.daloader.compute_hash_pos(da1, da2, da1sig_len, da2sig_len, daconfig.da_loader.v6)
            Dim hashaddr = foc.Item1
            Dim hashmode = foc.Item2
            Dim hashlen = foc.Item3
            If hashaddr <> 0 Then
                da1 = xmlft.patch_da1(da1)
                da2 = xmlft.patch_da2(da2)
                da1 = mtk.daloader.fix_hash(da1, da2, hashaddr, hashmode, hashlen)
                patch = True
                daconfig.da2 = da2.Take(hashlen).ToArray()
            Else
                patch = False
                daconfig.da2 = da2.Take(CInt(da2.Length - da2sig_len)).ToArray()
            End If
            Return (da1, da2)
        End Function
        Public Function upload_da1() As Boolean
            daconfig.da1 = Nothing
            daconfig.da2 = Nothing
            If daconfig.download Is Nothing Then
                RichLogs("Failed", Color.Red, True, True)
                Return False
            End If
            Dim bootldr = New MemoryStream(daconfig.download)
            Using bootldr
                bootldr.Seek(0, SeekOrigin.Begin)
                Dim hwcode = daconfig.da_loader.hw_code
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
                If patch OrElse Not mtk.config.target_config("sbc") Then
                    Dim xc = patch_da(da1, da2)
                    da1 = da1
                    da2 = da2
                Else
                    daconfig.da2 = da2.Take(CInt(da2.Length - da2sig_len)).ToArray()
                End If
                daconfig.da1 = da1
                If Not mtk.preloader.send_da(CInt(da1address), CInt(da1size), CInt(da1sig_len), daconfig.da1) Then
                    Return False
                End If
                RichLogs("OK", Color.GreenYellow, True, True)
                RichLogs("Jumping DA...", Color.White)
                ProcessLog("Jumping DA...")
                If Not mtk.preloader.jump_da(CInt(da1address)) Then
                    Return False
                End If
                RichLogs("OK", Color.GreenYellow, True, True)
                RichLogs("Send SYNC signal...", Color.White)
                ProcessLog("Send SYNC signal...")
                Dim cmd = get_command_result()
                If cmd.Item1 = "CMD:START" Then
                    If Not setup_env() Then
                        Return False
                    End If
                    RichLogs("OK", Color.GreenYellow, True, True)
                    ProcessLog("Setup device parametres...")
                    RichLogs("Setup device parametres...", Color.White)
                    Console.WriteLine($"setup_hw_init")
                    If Not setup_hw_init() Then
                        Return False
                    End If
                    RichLogs("OK", Color.GreenYellow, True, True)
                    ProcessLog("Setup host info...")
                    RichLogs("Setup host info...", Color.White)
                    Dim time = $"{DateTime.Now:yyyyMMddTHHmmss}"
                    Console.WriteLine($"setup_host_info")
                    If Not setup_host_info(time) Then
                        Return False
                    End If
                    RichLogs("OK", Color.GreenYellow, True, True)
                    Return True
                End If
            End Using
            Return False
        End Function
        Private Function setup_env() As Boolean
            Dim da_log_level = daconfig.uartloglevel
            Dim loglevels As String = "INFO"
            If da_log_level = 0 Then
                loglevels = LogLevel.TRACE
            ElseIf da_log_level = 1 Then
                loglevels = LogLevel.DEBUG
            ElseIf da_log_level = 2 Then
                loglevels = LogLevel.INFO
            ElseIf da_log_level = 3 Then
                loglevels = LogLevel.WARN
            ElseIf da_log_level = 4 Then
                loglevels = LogLevel.ERROR
            End If
            Dim system_os As String = FtSystemOSE.OS_WIN
            Dim command = cmd.cmd_set_runtime_parameter(da_log_level:=loglevels, system_os:=system_os)
            Return DirectCast(send_command(command), Boolean)
        End Function
        Private Function setup_hw_init() As Boolean
            Try
                Dim command = $"{cmd.cmd_host_supported_command()}" 'host: "CMD:DOWNLOAD-FILE^1@CMD:DOWNLOAD-FILE^1.1@CMD:DOWNLOAD-FILE^2@CMD:FILE-SYS-OPERATION^1@CMD:PROGRESS-REPORT^1@CMD:UPLOAD-FILE^1@")
                If Not DirectCast(send_command(command), Boolean) Then
                    RichLogs("Fail host support", Color.Red, True, True)
                    Return False
                End If
                Delay(0.05)
                If Not DirectCast(send_command(cmd.cmd_notify_init_hw()), Boolean) Then
                    RichLogs("Fail init hw", Color.Red, True, True)
                    Return False
                End If
                Return True
            Catch
                RichLogs("Fail usb connection, try another usb cable", Color.GreenYellow, True, True)
                Return False
            End Try
        End Function
        Private Function setup_host_info(Optional ByVal hostinfo As String = "") As Boolean
            Return CBool(send_command(cmd.cmd_set_host_info(host:=hostinfo)))
        End Function

        Private Function check_sla() As String
            Dim data = get_sys_property(key:="DA.SLA", length:=&H200000)
            If data.Length <= 0 Then
                Return String.Empty
            End If
            Dim stdata = Encoding.UTF8.GetString(data)
            If stdata.Contains("item key=") Then
                Dim tmp As String = stdata.Substring(stdata.IndexOf("item key=") + 8)
                Dim res As String = tmp.Substring(tmp.IndexOf(">") + 1, tmp.IndexOf("<") - tmp.IndexOf(">") - 1)
                Console.WriteLine($"check_sla: {res}")
                Return res
            End If
            Return stdata
        End Function

        Private Function get_sys_property(Optional ByVal key As String = "DA.SLA", Optional ByVal length As Integer = &H200000) As Byte()
            Dim xcv = send_command(cmd.cmd_get_sys_property(key:=key, length:=length), noack:=True)
            Dim result = get_command_result()
            Dim tempVar As Boolean = TypeOf result.Item2 Is UpFile
            Dim upload As UpFile = If(tempVar, CType(result.Item2, UpFile), Nothing)
            If tempVar Then
                Dim data = DownloadUpFile(upload)
                result = get_command_result()
                sendack()
                If $"{result.Item2}" = "OK" Then
                    result = get_command_result()
                    If $"{result.Item2}" = "START" Then
                        Return data
                    End If
                End If
            End If
            Return New Byte() {}
        End Function
        Private Function change_usb_speed() As Boolean
            Dim speed = send_command(cmd.cmd_can_higher_usb_speed(host_mem_offset:=&H112F324), noack:=True) ' CMD:CAN-HIGHER-USB-SPEED
            Console.WriteLine($"can_higher_usb_speed: {speed}")
            If CBool(speed) Then
                Dim xnxx = get_command_result()
                Dim scmd = xnxx.Item1
                Dim result = xnxx.Item2
                Console.WriteLine($"can_higher_usb_speed: {scmd}  {result}")
                If TypeOf result Is UpFile Or TypeOf result Is UpFile Then
                    Dim data = DownloadUpFile(CType(result, UpFile))
                    xnxx = get_command_result()
                    scmd = xnxx.Item1
                    result = xnxx.Item2
                    sendack()
                    Console.WriteLine($"usb speeder: {scmd}  {result}")
                    If $"{result}" = "OK" Then
                        xnxx = get_command_result()
                        scmd = xnxx.Item1
                        result = xnxx.Item2
                        Console.WriteLine($"can_higher_usb_speed 3: {scmd}  {result}")
                        If $"{result}" = "START" Then
                            Return True
                        Else
                            Return False
                        End If
                    End If
                Else
                    If scmd = "CMD:END" Then
                        sendack()
                        xnxx = get_command_result()
                        scmd = xnxx.Item1
                        result = xnxx.Item2
                        Console.WriteLine($"check_lifecycle err: {scmd}  {result}")
                        If $"{result}" = "START" Then
                            Return True
                        Else
                            Return False
                        End If
                    End If
                End If
            End If
            Return False
        End Function
        Private Function check_lifecycle() As Boolean
            Dim cycle = send_command(cmd.cmd_emmc_control([function]:="LIFE-CYCLE-STATUS"), noack:=True)
            If CBool(cycle) Then
                Console.WriteLine($"check_lifecycle: {cycle}")
                Dim xnxx = get_command_result()
                Dim scmd = xnxx.Item1
                Dim result = xnxx.Item2
                Console.WriteLine($"check_lifecycle: {scmd}  {result}")
                If TypeOf result Is UpFile Or TypeOf result Is UpFile Then
                    Dim data = DownloadUpFile(CType(result, UpFile))
                    xnxx = get_command_result()
                    scmd = xnxx.Item1
                    result = xnxx.Item2
                    sendack()
                    Console.WriteLine($"check_lifecycle: {scmd}  {result}")
                    If $"{result}" = "OK" Then
                        xnxx = get_command_result()
                        scmd = xnxx.Item1
                        result = xnxx.Item2
                        Console.WriteLine($"check_lifecycle 2: {scmd}  {result}")
                        If $"{result}" = "START" Then
                            Return Encoding.UTF8.GetString(data) = "OK" & vbNullChar
                        End If
                    End If
                Else
                    If scmd = "CMD:END" Then
                        sendack()
                        xnxx = get_command_result()
                        scmd = xnxx.Item1
                        result = xnxx.Item2
                        Console.WriteLine($"check_lifecycle err: {scmd}  {result}")
                        If $"{result}" = "START" Then
                            Return True
                        Else
                            Return False
                        End If
                    End If
                End If
            End If
            Return False
        End Function
        Private Function boot_to_new(ByVal addr As Long, ByVal data() As Byte, ByVal host As Long) As Boolean
            Dim result = send_command(cmd.cmd_boot_to(at_addr:=addr, jmp_addr:=addr, length:=data.Length, host_offset:=host), noack:=False)
            If TypeOf result Is DwnFile Or TypeOf result Is DwnFile Then
                UploadSprase(CType(result, DwnFile), data)
                Return True
            Else
                Return False
            End If
        End Function

        Private Function boot_to(ByVal addr As Long, ByVal data() As Byte, Optional ByVal display As Boolean = True, Optional ByVal timeout As Double = 0.5) As Boolean
            Dim result = send_command(cmd.cmd_boot_to(at_addr:=addr, jmp_addr:=addr, length:=data.Length), noack:=False)
            If TypeOf result Is DwnFile Or TypeOf result Is DwnFile Then

                UploadSprase(CType(result, DwnFile), data)

                Return True
            Else
                Return False
            End If
        End Function
        Private Function DownloadUpFile(ByVal result As UpFile) As Byte()
            If Not (TypeOf result Is UpFile) Then
                Return New Byte() {}
            End If
            Dim resp = get_response()
            If resp.Contains("OK@") Then
                Dim split = resp.Split("@"c)(1)
                Dim length = Convert.ToInt64(split.Substring(2), 16)
                sendack()
                Dim sresp = get_response()
                If sresp = "OK" Then
                    sendack()
                    Dim data = New Byte(length - 1) {}
                    Dim offset = 0
                    Dim bytestoread = length
                    Do While bytestoread > 0
                        Dim tmp = get_response_data()
                        tmp.CopyTo(data, offset)
                        bytestoread -= tmp.Length
                        offset += tmp.Length
                    Loop
                    sendack()
                    Return data
                End If
            End If
            Return New Byte() {}
        End Function
        Private Function UploadSprase(ByVal result As DwnFile, Optional ByVal data As Object = Nothing, Optional ByVal mem_length? As Long = Nothing) As Boolean
            Dim stream As Stream = Nothing
            Dim length As Long = 0
            Dim tempVar As Boolean = TypeOf data Is String
            Dim filename As String = If(tempVar, DirectCast(data, String), Nothing)
            If tempVar Then
                stream = New FileStream(filename, FileMode.Open, FileAccess.Read)
                length = (New FileInfo(filename)).Length
            Else
                Dim tempVar2 As Boolean = TypeOf data Is Byte()
                Dim bytes() As Byte = If(tempVar2, DirectCast(data, Byte()), Nothing)
                If tempVar2 Then
                    stream = New MemoryStream(bytes)
                    length = bytes.Length
                End If
            End If
            If mem_length IsNot Nothing Then
                length = mem_length.Value
            End If
            ack_value(length)
            Dim resp = get_response()
            If resp = "OK" Then
                Dim bytestowrite = length
                Dim write_packet_size = result.packet_length
                If bytestowrite <= write_packet_size Then
                    write_packet_size = bytestowrite
                End If
                Using stream
                    Dim pos As Long = 0
                    Do While bytestowrite > 0
                        If bytestowrite = pos Then
                            Exit Do
                        End If
                        ack_value(0)
                        resp = get_response()
                        If Not resp.Contains("OK") Then
                            Return False
                        End If
                        If (bytestowrite - pos) < write_packet_size Then
                            write_packet_size = bytestowrite - pos
                            Dim buffer(write_packet_size - 1) As Byte
                            stream.Read(buffer, 0, CInt(write_packet_size))
                            If Not xsend(buffer) Then
                                Return False
                            End If
                            pos += buffer.Length
                            ProcessBar1(pos, bytestowrite)
                            ProcessLog("Writing Block " & Passhex($"{pos:x}"))
                            resp = get_response()
                            If Not resp.Contains("OK") Then
                                Exit Do
                            End If
                        Else
                            Dim buffer(write_packet_size - 1) As Byte
                            stream.Read(buffer, 0, CInt(write_packet_size))
                            If Not xsend(buffer) Then
                                Return False
                            End If
                            pos += buffer.Length
                            ProcessBar1(pos, bytestowrite)
                            ProcessLog("Writing Block " & Passhex($"{pos:x}"))
                            resp = get_response()
                            If Not resp.Contains("OK") Then
                                Exit Do
                            End If
                        End If
                    Loop
                    Dim xnxx = get_command_result()
                    Dim cmd = xnxx.Item1
                    Dim res = xnxx.Item2
                    Console.WriteLine($"final writing: {cmd}  {res}")
                    If cmd Is "CMD:FILE-SYS-OPERATION" Then
                        Return cmd Is "CMD:FILE-SYS-OPERATION"
                    ElseIf cmd Is "CMD:END" AndAlso $"{res}" = "OK" Then
                        sendack()
                        xnxx = get_command_result()
                        cmd = xnxx.Item1
                        res = xnxx.Item2
                        Console.WriteLine($"Flash Upgrade 0 : {cmd} repor: {res}")
                        If $"{res}" = "START" Then
                            Return cmd Is "CMD:START"
                        Else
                            Return cmd Is "CMD:START"
                        End If
                    ElseIf cmd Is "CMD:END" AndAlso $"{res}".Contains("not authenticated") Then
                        Return False

                    ElseIf cmd Is "CMD:END" AndAlso $"{res}".ToLowerInvariant().Contains("security deny") Then
                        RichLogs($"security deny Writing ", Color.Red, True)
                        xnxx = get_command_result()
                        cmd = xnxx.Item1
                        res = xnxx.Item2
                        If $"{res}" = "START" Then
                            Return cmd Is "CMD:START"
                        Else
                            Return cmd Is "CMD:START"
                        End If
                    Else
                        sendack()
                        xnxx = get_command_result()
                        cmd = xnxx.Item1
                        res = xnxx.Item2
                        Console.WriteLine($"Flash Upgrade 1: {cmd} repor: {res}")
                        If $"{res}" = "START" Then
                            Return True ' cmd Is "CMD:START"
                        Else
                            Return False ' cmd Is "CMD:START"
                        End If
                    End If
                End Using
            End If
            Return False
        End Function
        Private Function DownloadUpFileRaw(ByVal result As UpFile) As Byte()
            If TypeOf result Is UpFile Then
                Dim resp = get_response()
                If resp.Contains("OK") Then
                    sendack()
                    Dim tmp = resp.Split("@"c)(1)
                    Dim length = Convert.ToInt64(tmp.Substring(2), 16)
                    Dim sresp = get_response()
                    If sresp.Contains("OK") Then
                        sendack()
                        Dim data = New Byte(length - 1) {}
                        Dim bytesread = 0
                        Dim bytestoread = length
                        Do While bytestoread > 0
                            Dim temp = get_response_data()
                            Array.Copy(temp, 0, data, bytesread, temp.Length)
                            bytestoread -= temp.Length
                            bytesread += temp.Length
                            sendack()
                            resp = get_response()
                            If Not resp.Contains("OK") Then
                                Exit Do
                            Else
                                sendack()
                            End If
                            ProcessBar1(bytesread, length)
                            ProcessLog("Reading Block " & Passhex($"{bytesread:x}"))
                        Loop
                        If data.Length = length Then
                            Return data
                        End If
                    End If
                End If
            End If
            Return New Byte() {}
        End Function
        Private Function DownloadUpFile(ByVal result As UpFile, ByVal filename As String) As Boolean
            If TypeOf result Is UpFile Then
                Dim resp = get_response()
                If resp.Contains("OK@") Then
                    sendack()
                    Dim sss = resp.Split("@"c)(1)
                    Dim length = Convert.ToInt64(sss.Substring(2), 16)
                    Dim sresp = get_response()
                    If sresp.Contains("OK@") Then
                        sendack()
                        Dim bytesread = 0
                        Dim bytestoread = length
                        Using stream As New FileStream(filename, FileMode.Append, FileAccess.Write)
                            Do While bytestoread > 0
                                Dim tmp = get_response_data()
                                bytestoread -= tmp.Length
                                bytesread += tmp.Length
                                stream.Write(tmp, 0, tmp.Length)
                                sendack()
                                resp = get_response()
                                If Not resp.Contains("OK") Then
                                    Return False
                                Else
                                    sendack()
                                End If
                                ProcessBar1(stream.Length, length)
                                ProcessLog("Reading Block " & Passhex($"{stream.Length:x}"))
                            Loop
                            If stream.Length = length Then
                                stream.Close()
                                Return True
                            End If
                        End Using
                    End If
                End If
            End If
            Return False

        End Function
        Public Function progres_report() As (String, String)
            sendack()
            Dim cmd As String, data As String = String.Empty
            Do While data <> "OK!EOT"
                data = get_response()
                sendack()
            Loop
            data = get_response()
            cmd = get_field(data, "command")
            If cmd = "CMD:PROGRESS-REPORT" Then
                Return progres_report()
            End If
            Return (data, cmd)
        End Function
        Public Function get_command_result() As (String, Object)
            Dim result = ""
            Dim data = get_response()
            Dim cmd = get_field(data, "command")
            Console.WriteLine($"response_result: {cmd}")
            If cmd = "" AndAlso data.Contains("OK@") Then
                sendack()
                Dim length = Convert.ToInt64(data.Split("@"c)(1).Substring(2), 16)
                Dim sresp = get_response()
                Console.WriteLine($"command data: {sresp}")
                If sresp = "OK" Then
                    sendack()
                    Dim redata = New Byte(length - 1) {}
                    Dim bytesread = 0
                    Dim bytestoread = length
                    Do While bytestoread > 0
                        Dim tmp = get_response_data()
                        Array.Copy(tmp, 0, redata, bytesread, tmp.Length)
                        bytestoread -= tmp.Length
                        bytesread += tmp.Length
                    Loop
                    sendack()
                    Return (cmd, Encoding.UTF8.GetString(redata))
                End If
            End If
            If cmd = "CMD:PROGRESS-REPORT" Then
                Dim xw = progres_report()
                data = xw.Item1
                cmd = xw.Item2
            End If
            If cmd = "CMD:START" Then
                sendack()
                Return (cmd, "START")
            ElseIf cmd = "CMD:DOWNLOAD-FILE" Then
                sendack()
                Dim checksum = get_field(data, "checksum")
                Dim info = get_field(data, "info")
                Dim source_file = get_field(data, "source_file")
                Dim packet_length = Convert.ToInt64(get_field(data, "packet_length"), 16)
                Return (cmd, New DwnFile(checksum, info, source_file, packet_length))
            ElseIf cmd = "CMD:UPLOAD-FILE" Then
                sendack()
                Dim checksum = get_field(data, "checksum")
                Dim info = get_field(data, "info")
                Dim target_file = get_field(data, "target_file")
                Dim packet_length = Convert.ToInt64(get_field(data, "packet_length"), 16)
                Return (cmd, New UpFile(checksum, info, target_file, packet_length))
            ElseIf cmd = "CMD:FILE-SYS-OPERATION" Then
                Dim key = get_field(data, "key")
                Dim file_path = get_field(data, "file_path")
                sendack()
                Return (cmd, New FileSysOp(key, file_path))
            ElseIf cmd = "CMD:END" Then
                result = get_field(data, "result")
                ' Console.WriteLine($"cmd end final: {result} message {data}");
                If result <> "OK" AndAlso data.Contains("message") Then
                    Return (cmd, get_field(data, "message"))
                End If
            End If
            Return (cmd, result) 'result
        End Function
        Private Function get_response(Optional ByVal retunrow As Boolean = False) As String
            Dim sync = winUsb.readmtk(&HC)
            If &HC = sync.Length Then
                Dim magic = BitConverter.ToUInt32(sync, 0) = &HFEEEEEEFUI
                Dim datatype = BitConverter.ToInt32(sync, 4) = &H1
                If magic AndAlso datatype Then
                    Dim length = BitConverter.ToInt32(sync, 8)
                    Dim data = winUsb.readmtk(length)
                    If data.Length = length Then
                        If retunrow Then
                            Return Encoding.UTF8.GetString(data)
                        Else
                            Return Encoding.UTF8.GetString(data).TrimEnd(ControlChars.NullChar)
                        End If
                    End If
                End If
            End If
            Return String.Empty
        End Function
        Public Function get_response_data() As Byte()
            Dim sync = winUsb.readmtk(&HC)
            If &HC = sync.Length Then
                Dim magic = BitConverter.ToUInt32(sync, 0) = &HFEEEEEEFUI
                Dim datatype = BitConverter.ToInt32(sync, 4) = &H1
                If magic AndAlso datatype Then
                    Dim length = BitConverter.ToInt32(sync, 8)
                    Dim usbepsz As Integer = winUsb.devices.max_to_read
                    Dim data(length - 1) As Byte
                    Dim bytestoread As Integer = length
                    Dim offset As Integer = 0
                    Do While bytestoread > 0
                        Dim sz = Math.Min(usbepsz, bytestoread)
                        Dim tmp() As Byte = winUsb.readmtk(sz)
                        Array.Copy(tmp, 0, data, offset, tmp.Length)
                        bytestoread -= tmp.Length
                        offset += tmp.Length
                    Loop
                    If data.Length = length Then
                        Return data
                    End If
                End If
            End If
            Return New Byte() {}
        End Function
        Public Function sendack() As Boolean
            Return xsend("OK")
        End Function
        Private Function senexist() As Boolean
            Return xsend("OK@NOT-EXISTS")
        End Function
        Private Function ack_value(ByVal length As Long) As Boolean
            Return xsend($"OK@0x{length:x}")
        End Function
        Public Function xsend(ByVal databytes As Object, Optional ByVal datatype As DataType = DataType.DT_PROTOCOL_FLOW, Optional ByVal is64bit As Boolean = False) As Boolean
            If TypeOf databytes Is Integer Or TypeOf databytes Is Integer Then
                If is64bit Then
                    databytes = BitConverter.GetBytes(DirectCast(databytes, Long))
                Else
                    databytes = BitConverter.GetBytes(DirectCast(databytes, Integer))
                End If
            Else
                If TypeOf databytes Is String Or TypeOf databytes Is String Then
                    databytes = Encoding.UTF8.GetBytes(DirectCast(databytes, String)).Concat(New Byte(0) {}).ToArray()
                Else
                    databytes = DirectCast(databytes, Byte())
                End If
            End If
            Dim param = TryCast(databytes, Byte())
            Dim magic = BitConverter.GetBytes(DA.xml.Cmd.MAGIC).Concat(BitConverter.GetBytes(CInt(datatype))).Concat(BitConverter.GetBytes(param.Length)).ToArray()
            If Not winUsb.writemtk(magic) Then
                Return False
            End If
            Return winUsb.writemtk(param)
        End Function
        Private Function send_command(ByVal xml As Object, Optional ByVal noack As Boolean = False) As Object
            If TypeOf xml Is String Then
                Console.Write(String.Format("xml: {0}" & vbLf, xml))
            End If
            If Not xsend(xml) Then
                Return False
            End If
            Dim cmd = String.Empty
            Dim result As Object = get_response()
            Console.WriteLine(String.Format(vbLf & "send_command: {0}", result))
            If $"{result}" = "OK" Then
                If noack Then
                    Return noack
                End If
                Dim xnxx = get_command_result()
                cmd = xnxx.Item1
                result = xnxx.Item2
                Console.WriteLine($"read end: {cmd}  {result}")
                If cmd = "CMD:END" Then
                    If Not sendack() Then
                        Return False
                    End If
                    If $"{result}".Contains("2nd DA address is invalid. reset." & vbCrLf) Then
                        Return False
                    End If
                    xnxx = get_command_result()
                    cmd = xnxx.Item1
                    result = xnxx.Item2
                    Console.WriteLine($"2nd DA: {cmd}  {result}")
                    If cmd = "CMD:START" AndAlso $"{result}" = "START" Then
                        Return True
                    Else
                        Return False
                    End If
                Else
                    Return result
                End If
            ElseIf $"{result}" = "ERR!UNSUPPORTED" Then
                Dim xnxx = get_command_result()
                cmd = xnxx.Item1
                result = xnxx.Item2
                Console.WriteLine($"unsuport 1: {cmd}   {result}")
                sendack()
                xnxx = get_command_result()
                cmd = xnxx.Item1
                result = xnxx.Item2
                Console.WriteLine($"unsuport 2: {cmd}   {result}")
                If cmd = "CMD:START" Then
                    Return False
                Else
                    Return False
                End If
            ElseIf $"{result}".Contains("ERR") Then
                Return False
            ElseIf String.IsNullOrEmpty($"{result}") Then
                Return False
            Else
                Return True
            End If
        End Function

        Private Sub reinit(Optional ByVal display As Boolean = False)
            Dim storage = get_hw_info(display)
            If storage.storagetype = "EMMC" Then
                emmc = New EmmcInfo With {
                    .gp1_size = storage.gp1_size,
                    .gp2_size = storage.gp2_size,
                    .gp3_size = storage.gp3_size,
                    .gp4_size = storage.gp4_size,
                    .rpmb_size = storage.rpmb_size,
                    .boot1_size = storage.boot1_size,
                    .boot2_size = storage.boot2_size
                }
                daconfig.flashtype = "emmc"
                daconfig.flashsize = storage.user_size
                daconfig.rpmbsize = storage.rpmb_size
                daconfig.boot1size = storage.boot1_size
                daconfig.boot2size = storage.boot2_size
                config.pagesize = 512
                mtk.daloader.daconfig.pagesize = 512
                mtk.daloader.daconfig.flashsize = storage.user_size
            ElseIf storage.storagetype = "NAND" Then
                daconfig.flashtype = "nand"
                daconfig.flashsize = storage.total_size
                daconfig.rpmbsize = 0
                daconfig.boot1size = &H400000
                daconfig.boot2size = &H400000
            ElseIf storage.storagetype = "UFS" Then
                ufs = New UfsInfo With {
                    .lu1_size = storage.lua0_size,
                    .lu2_size = storage.lua1_size,
                    .lu3_size = storage.lua2_size,
                    .lu4_size = storage.lua3_size
                }
                daconfig.flashtype = "ufs"
                daconfig.flashsize = storage.lua0_size
                daconfig.rpmbsize = storage.lua1_size
                daconfig.boot1size = storage.lua1_size
                daconfig.boot2size = storage.lua2_size
                config.pagesize = 4096
                mtk.daloader.daconfig.pagesize = CInt(storage.block_size)
                mtk.daloader.daconfig.flashsize = storage.lua2_size
            End If
        End Sub
        Private Function get_hw_info(Optional ByVal display As Boolean = False) As StorageInfo
            send_command(cmd.cmd_get_hw_info(), noack:=True)
            Dim xnxx = get_command_result()
            Dim scmd = xnxx.Item1
            Dim result = xnxx.Item2
            Dim tempVar As Boolean = TypeOf result Is UpFile
            Dim file As UpFile = If(tempVar, CType(result, UpFile), Nothing)
            If tempVar Then
                Dim data = DownloadUpFile(file)
                xnxx = get_command_result()
                Dim xcmd = xnxx.Item1
                Dim sresult = xnxx.Item2
                sendack()
                If $"{sresult}" = "OK" Then
                    xnxx = get_command_result()
                    Dim tcmd = xnxx.Item1
                    Dim tresult = xnxx.Item2
                    If $"{tresult}" = "START" Then
                        storage = New StorageInfo()
                        Dim storages = get_field(data, "storage")
                        storage.storagetype = storages
                        If storages = "UFS" Then
                            storage.block_size = Convert.ToInt64(get_field(data, "block_size"), 16)
                            storage.lua0_size = Convert.ToInt64(get_field(data, "lua0_size"), 16)
                            storage.lua1_size = Convert.ToInt64(get_field(data, "lua1_size"), 16)
                            storage.lua2_size = Convert.ToInt64(get_field(data, "lua2_size"), 16)
                            storage.lua3_size = Convert.ToInt64(get_field(data, "lua3_size"), 16)
                            storage.ram_size = get_field(data, "ram_size")
                            storage.battery_voltage = get_field(data, "battery_voltage")
                            storage.random_id = get_field(data, "random_id")
                            storage.vendor_id = get_field(data, "ufs_vendor_id")
                            storage.cid = get_field(data, "id")
                            If String.IsNullOrEmpty(storage.cid) Then
                                storage.cid = get_field(data, "ufs_cid")
                            End If
                            storage.fwver = get_field(data, "ufs_fwver")
                            If display Then
                                RichLogs("Hardware info", Color.White, True, True)
                                RichLogs(" ⦁ Storage type : ", Color.White)
                                RichLogs("UFS", Color.DeepSkyBlue, True, True)
                                If Not String.IsNullOrEmpty(storage.random_id) Then
                                    RichLogs(" ⦁ Random_ID : ", Color.White)
                                    RichLogs(storage.random_id, Color.DeepSkyBlue, True, True)
                                End If
                                If Not String.IsNullOrEmpty(storage.fwver) Then
                                    RichLogs(" ⦁ FwVer : ", Color.White)
                                    RichLogs(storage.fwver, Color.DeepSkyBlue, True, True)
                                End If
                                If Not String.IsNullOrEmpty(storage.battery_voltage) Then
                                    RichLogs(" ⦁ Battery_volt : ", Color.White)
                                    RichLogs(storage.battery_voltage, Color.DeepSkyBlue, True, True)
                                End If
                                If Not String.IsNullOrEmpty(storage.vendor_id) Then
                                    RichLogs(" ⦁ Manufacturer ID : ", Color.White)
                                    RichLogs(storage.vendor_id, Color.DeepSkyBlue, True, False)
                                    RichLogs(" - " & emmcid(storage.vendor_id), Color.DeepSkyBlue, True, True)
                                End If
                                If Not String.IsNullOrEmpty(storage.ram_size) Then
                                    RichLogs(" ⦁ INT RAM : ", Color.White)

                                    RichLogs($"{(storage.ram_size)}", Color.DeepSkyBlue, True, True)
                                End If
                                RichLogs(" ⦁ UFS LUN 0 : ", Color.White)
                                RichLogs($"{(storage.lua0_size)}", Color.DeepSkyBlue, True, True)
                                RichLogs(" ⦁ UFS LUN 1 : ", Color.White)
                                RichLogs($"{(storage.lua1_size)}", Color.DeepSkyBlue, True, True)
                                RichLogs(" ⦁ UFS LUN 2 : ", Color.White)
                                RichLogs($"{(storage.lua2_size)}", Color.DeepSkyBlue, True, True)
                                RichLogs(" ⦁ UFS BLOCK : ", Color.White)
                                RichLogs($"0x{storage.block_size}", Color.DeepSkyBlue, True, True)
                                If Not String.IsNullOrEmpty(storage.cid) Then
                                    RichLogs(" ⦁ UFS CID : ", Color.White)
                                    RichLogs(storage.cid, Color.DeepSkyBlue, True, True)
                                End If
                            End If
                        ElseIf storages = "EMMC" Then
                            storage.block_size = Convert.ToUInt32(get_field(data, "block_size"), 16)
                            storage.boot1_size = Convert.ToUInt32(get_field(data, "boot1_size"), 16)
                            storage.boot2_size = Convert.ToUInt32(get_field(data, "boot2_size"), 16)
                            storage.rpmb_size = Convert.ToUInt32(get_field(data, "rpmb_size"), 16)
                            storage.user_size = Convert.ToUInt32(get_field(data, "user_size"), 16)
                            storage.gp1_size = Convert.ToUInt32(get_field(data, "gp1_size"), 16)
                            storage.gp2_size = Convert.ToUInt32(get_field(data, "gp2_size"), 16)
                            storage.gp3_size = Convert.ToUInt32(get_field(data, "gp3_size"), 16)
                            storage.gp4_size = Convert.ToUInt32(get_field(data, "gp4_size"), 16)
                            storage.cid = get_field(data, "id")
                            If String.IsNullOrEmpty(storage.cid) Then
                                storage.cid = get_field(data, "emmc_cid")
                            End If
                            If display Then

                            End If
                        ElseIf storages = "NAND" Then
                            storage.block_size = Convert.ToUInt32(get_field(data, "block_size"), 16)
                            storage.page_size = Convert.ToUInt32(get_field(data, "page_size"), 16)
                            storage.spare_size = Convert.ToUInt32(get_field(data, "spare_size"), 16)
                            storage.total_size = Convert.ToUInt32(get_field(data, "total_size"), 16)
                            storage.cid = get_field(data, "id")
                            storage.page_parity_size = Convert.ToUInt32(get_field(data, "page_parity_size"), 16)
                            storage.sub_type = get_field(data, "sub_type")
                            If display Then

                            End If
                        End If
                        Return storage
                    End If
                End If
            End If
            Return Nothing
        End Function
        Public Function getstorage(ByVal parttype As Object, ByVal length As Long) As (Integer, Object, Long)
            Dim storage = 1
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
            Return partitiontype_and_size(storage, parttype, length)
        End Function
        Private Function partitiontype_and_size(Optional ByVal storage As Integer = 0, Optional ByVal parttype As Object = Nothing, Optional ByVal length As Long = 0) As (Integer, Object, Long)
            If storage = DaStorage.MTK_DA_STORAGE_EMMC Or storage = DaStorage.MTK_DA_STORAGE_SDMMC Then
                storage = 1
                If parttype Is Nothing Or $"{parttype}" = "user" Then
                    parttype = "EMMC-USER"
                ElseIf $"{parttype}" = "boot1" Then
                    parttype = "EMMC-BOOT1"
                    If daconfig.flashtype = "emmc" Then
                        length = Math.Min(length, emmc.boot1_size)
                    End If
                ElseIf $"{parttype}" = "boot2" Then
                    parttype = "EMMC-BOOT2"
                    If daconfig.flashtype = "emmc" Then
                        length = Math.Min(length, emmc.boot2_size)
                    End If
                ElseIf $"{parttype}" = "gp1" Then
                    parttype = "EMMC-GP1"
                    If daconfig.flashtype = "emmc" Then
                        length = Math.Min(length, emmc.gp1_size)
                    End If
                End If
            ElseIf storage = DaStorage.MTK_DA_STORAGE_UFS Then
                If parttype Is Nothing OrElse $"{parttype}" = "lu3" OrElse $"{parttype}" = "user" Then
                    parttype = "UFS-LUA2"
                    length = Math.Min(length, ufs.lu3_size)
                ElseIf $"{parttype}" = "lu1" OrElse $"{parttype}" = "boot1" Then
                    parttype = "UFS-LUA0"
                    length = Math.Min(length, ufs.lu1_size)
                ElseIf $"{parttype}" = "lu2" OrElse $"{parttype}" = "boot2" Then
                    parttype = "UFS-LUA1"
                    length = Math.Min(length, ufs.lu2_size)
                ElseIf $"{parttype}" = "lu4" OrElse $"{parttype}" = "rpmb" Then
                    parttype = "UFS-LUA3"
                    length = Math.Min(length, ufs.lu4_size)
                End If
            ElseIf {DaStorage.MTK_DA_STORAGE_NAND, DaStorage.MTK_DA_STORAGE_NAND_MLC, DaStorage.MTK_DA_STORAGE_NAND_SLC, DaStorage.MTK_DA_STORAGE_NAND_TLC, DaStorage.MTK_DA_STORAGE_NAND_SPI, DaStorage.MTK_DA_STORAGE_NAND_AMLC}.Contains(storage) Then
                parttype = "NAND-WHOLE" ' NAND-AREA0
                length = Math.Min(length, nand.total_size)
            ElseIf {DaStorage.MTK_DA_STORAGE_NOR, DaStorage.MTK_DA_STORAGE_NOR_PARALLEL, DaStorage.MTK_DA_STORAGE_NOR_SERIAL}.Contains(storage) Then
                parttype = "NOR-WHOLE" 'NOR-AREA0
                length = Math.Min(length, nor.available_size)
            End If
            Return (storage, parttype, length)
        End Function
        Public Function emmcid(ByVal s As String) As String
            s = s.ToLowerInvariant()
            If s = "0xa8" Then
                Return "UNKOWN"
            ElseIf s = "0x15" Or s = "0x1ce" Then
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
    End Class
End Namespace
