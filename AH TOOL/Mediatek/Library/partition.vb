Imports System.IO
Imports System.Text
Imports AH_Tools.AH_Tools.Mediatek.config
Imports AH_Tools.AH_Tools.Mediatek.library.DA
Imports AH_Tools.AH_Tools.Mediatek.library.DA.xml
Imports DevExpress.Office
Imports DevExpress.XtraBars.Docking2010.Views.Widget

Namespace AH_Tools.Mediatek.library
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
    End Class
    Public Class UfsInfo
        Public type As Integer = 1
        Public block_size As Long = 0
        Public lu0_size As Long = 0
        Public lu1_size As Long = 0
        Public lu2_size As Long = 0
        Public lu3_size As Long = 0
        Public lu4_size As Long = 0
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
    Public Class Partf
        Public unique As Guid
        Public first_lba As ULong
        Public last_lba As ULong
        Public flags As ULong
        Public sector As ULong
        Public sectors As ULong
        Public type() As Byte
        Public name As String
    End Class
    Public Class partition
        Private mtk As mtk_class
        Private config As mtk_config
        Private readflash As Func(Of Long, Long, String, Boolean, Byte())
        Private read_pmt As Func(Of Boolean, String, (Byte(), List(Of Partf)))
        Public Sub New(ByVal mtk As mtk_class, ByVal readflash As Func(Of Long, Long, String, Boolean, Byte()), ByVal read_pmt As Func(Of Boolean, String, (Byte(), List(Of Partf))))
            Me.mtk = mtk
            Me.config = mtk.config
            Me.readflash = readflash
            Me.read_pmt = read_pmt
        End Sub
        Public Function get_pmt(Optional ByVal backup As Boolean = False, Optional ByVal parttype As String = "user") As (Byte(), List(Of Partf))
            Dim blocksize As Integer = mtk.daloader.daconfig.pagesize
            Dim addr As Integer
            If Not backup Then
                addr = CInt(mtk.daloader.daconfig.flashsize - (2 * blocksize))
            Else
                addr = CInt(mtk.daloader.daconfig.flashsize - (2 * blocksize) + blocksize)
            End If
            Dim data() As Byte = readflash(addr, 2 * config.pagesize, parttype, False)
            Dim magic As UInteger = BitConverter.ToUInt32(data, 0)
            If magic = BitConverter.ToInt32(Encoding.ASCII.GetBytes("PTv3"), 0) OrElse magic = BitConverter.ToInt32(Encoding.ASCII.GetBytes("MPT3"), 0) Then
                Dim partdata(data.Length - 9) As Byte
                Array.Copy(data, 8, partdata, 0, partdata.Length)
                Dim partitions As New List(Of Partf)()
                For partpos As Integer = 0 To 127
                    Dim partinfo As New PMT.PtResident(partdata.Skip(partpos * 96).Take(96).ToArray())
                    If partinfo.name.Take(4).SequenceEqual(New Byte() {&H0, &H0, &H0, &H0}) Then
                        Exit For
                    End If
                    Dim pm As New Partf With {
                        .name = Encoding.UTF8.GetString(partinfo.name).TrimEnd(ControlChars.NullChar),
                        .sector = partinfo.offset \ CULng(config.pagesize),
                        .sectors = partinfo.size \ CULng(config.pagesize),
                        .type = New Byte() {1},
                        .flags = partinfo.mask_flags
                    }
                    Console.WriteLine($"pmt: {pm.name}   {pm.sector}    {pm.sector}")
                    partitions.Add(pm)
                Next partpos
                Return (data, partitions)
            End If
            Return (Nothing, Nothing)
        End Function
        Public Function get_gpt(ByVal gpt_settings As GptSettings, Optional ByVal parttype As String = "user") As (Byte(), Object)
            Dim guid_gpt As gpt = Nothing
            Console.WriteLine("OK HERE " & parttype)


            Console.WriteLine("OK HERE " & config.pagesize)

            Dim data() As Byte = readflash(0, 2 * config.pagesize, parttype, False)
            If data.Length <= 0 Then
                Return (Nothing, Nothing)
            End If




            If data.Take(4).SequenceEqual(Encoding.ASCII.GetBytes("BPI" & ChrW(&H0).ToString())) Then
                guid_gpt = New gpt(gpt_settings.gpt_num_part_entries, gpt_settings.gpt_part_entry_size, gpt_settings.gpt_part_entry_start_lba)
                data = readflash(0, 32 * config.pagesize, parttype, False)
                If data.Length <= 0 Then
                    Return (Nothing, Nothing)
                End If
                guid_gpt.parse_bpi(data, config.pagesize)
                Return (data, guid_gpt)
            End If
            If data.Take(9).SequenceEqual(Encoding.ASCII.GetBytes("EMMC_BOOT")) AndAlso read_pmt IsNot Nothing Then
                Dim partdata = read_pmt(False, parttype)
                If partdata.Item1 Is Nothing Then
                    Return (Nothing, Nothing)
                Else
                    Return (partdata.Item1, partdata.Item2)
                End If
            ElseIf data.Take(8).SequenceEqual(Encoding.ASCII.GetBytes("UFS_BOOT")) AndAlso read_pmt IsNot Nothing Then
                Console.WriteLine("OK HERE " & parttype)

                Dim partdata = read_pmt(False, parttype)
                If partdata.Item1 Is Nothing Then
                    Return (Nothing, Nothing)
                Else
                    Return (partdata.Item1, partdata.Item2)
                End If
            End If
            guid_gpt = New gpt(gpt_settings.gpt_num_part_entries, gpt_settings.gpt_part_entry_size, gpt_settings.gpt_part_entry_start_lba)
            Dim header As gpt.GptHeader = guid_gpt.parseheader(data, config.pagesize)
            If header.signature.SequenceEqual(New Byte() {&H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0}) Then
                data = readflash(mtk.daloader.daconfig.flashsize - &H4000, 2 * config.pagesize, parttype, False)
                If data.Length <= 0 Then
                    Return (Nothing, Nothing)
                End If
                header = guid_gpt.parseheader(data, config.pagesize)
                If header.signature.SequenceEqual(New Byte() {&H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0}) Then
                    Return (Nothing, Nothing)
                End If
            End If
            Dim sectors As Long = CLng(header.first_usable_lba)
            If sectors = 0 Then
                Return (Nothing, Nothing)
            End If
            Console.WriteLine($"redsector: {sectors}  {sectors:x}")
            data = readflash(0, sectors * config.pagesize, parttype, False)
            If data.Length <= 0 Then
                Return (Nothing, Nothing)
            End If
            If Not guid_gpt.parse(data, config.pagesize) Then
                Return (Nothing, Nothing)
            End If
            Return (data, guid_gpt)
        End Function



    End Class

    Public Class GptSettings
        Public gpt_num_part_entries As Integer
        Public gpt_part_entry_size As Integer
        Public gpt_part_entry_start_lba As Integer

        Public Sub New(Optional ByVal gpt_num_part_entries As String = "0", Optional ByVal gpt_part_entry_size As String = "0", Optional ByVal gpt_part_entry_start_lba As String = "0")
            Me.gpt_num_part_entries = Integer.Parse(gpt_num_part_entries)
            Me.gpt_part_entry_size = Integer.Parse(gpt_part_entry_size)
            Me.gpt_part_entry_start_lba = Integer.Parse(gpt_part_entry_start_lba)
        End Sub
    End Class
    Public Class gpt
        Public Class GptHeader
            Public signature() As Byte
            Public revision As UInteger
            Public header_size As UInteger
            Public crc32 As UInteger
            Public reserved As UInteger
            Public current_lba As ULong
            Public backup_lba As ULong
            Public first_usable_lba As ULong
            Public last_usable_lba As ULong
            Public disk_guid() As Byte
            Public part_entry_start_lba As ULong
            Public num_part_entries As UInteger
            Public part_entry_size As UInteger

            Public Sub New(ByVal indata() As Byte)
                Dim sh As New Structhelper(indata)
                signature = sh.bytes(8)
                revision = sh.dword()
                header_size = sh.dword()
                crc32 = sh.dword()
                reserved = sh.dword()
                current_lba = sh.qword()
                backup_lba = sh.qword()
                first_usable_lba = sh.qword()
                last_usable_lba = sh.qword()
                disk_guid = sh.bytes(16)
                part_entry_start_lba = sh.qword()
                num_part_entries = sh.dword()
                part_entry_size = sh.dword()
            End Sub
        End Class
        Public Class GptPartition
            Public type() As Byte
            Public unique() As Byte
            Public first_lba As ULong
            Public last_lba As ULong
            Public flags As ULong
            Public name() As Byte

            Public Sub New(ByVal indata() As Byte)
                Dim sh As New Structhelper(indata)
                type = sh.bytes(16)
                unique = sh.bytes(16)
                first_lba = sh.qword()
                last_lba = sh.qword()
                flags = sh.qword()
                name = sh.bytes(72)
            End Sub
        End Class


        Private num_part_entries As Integer
        Private part_entry_size As Integer
        Private part_entry_start_lba As Integer
        Public partentries As List(Of Partf)
        Private totalsectors As ULong
        Private header As GptHeader
        Private sectorsize As Integer

        Public Sub New(Optional ByVal num_part_entries As Integer = 0, Optional ByVal part_entry_size As Integer = 0, Optional ByVal part_entry_start_lba As Integer = 0)
            Me.num_part_entries = num_part_entries
            Me.part_entry_size = part_entry_size
            Me.part_entry_start_lba = part_entry_start_lba
            Me.partentries = New List(Of Partf)()
        End Sub
        Public Sub parse_bpi(ByVal gptdata() As Byte, Optional ByVal pagesize As Integer = &H200)
            Me.sectorsize = pagesize
            Me.totalsectors = 0
            Me.partentries = New List(Of Partf)()
            Dim pos As Integer = &H800
            Do While pos < gptdata.Length
                Dim rdata() As Byte = gptdata.Skip(pos).Take(&H80).ToArray()
                If BitConverter.ToUInt32(rdata, 16) = 0 Then
                    Exit Do
                End If
                Using rf = New MemoryStream(gptdata)
                    Dim pa As New Partf()
                    rf.Seek(16, SeekOrigin.Begin)
                    Dim guid = gptdata.Skip(16).Take(4).Reverse().Concat(gptdata.Skip(20).Take(2).Reverse().Concat(gptdata.Skip(22).Take(2).Reverse().Concat(gptdata.Skip(24).Take(2).Reverse().Concat(gptdata.Skip(26).Take(6))))).ToArray()
                    pa.unique = New Guid(guid)
                    pa.first_lba = BitConverter.ToUInt64(gptdata.Skip(32).Take(8).ToArray(), 0)
                    pa.last_lba = BitConverter.ToUInt64(gptdata.Skip(40).Take(8).ToArray(), 0)
                    pa.sector = pa.first_lba
                    pa.sectors = pa.last_lba - pa.first_lba + CULng(1)
                    pa.flags = BitConverter.ToUInt64(gptdata.Skip(48).Take(8).ToArray(), 0)
                    pa.name = Encoding.Unicode.GetString(gptdata.Skip(56).Take(72).ToArray()).Replace(ChrW(&H0).ToString() & ChrW(&H0).ToString(), "").TrimEnd(ControlChars.NullChar)
                    pa.type = New Byte() {0}
                    If pa.last_lba > totalsectors Then
                        totalsectors = pa.last_lba
                    End If
                    partentries.Add(pa)
                End Using
                pos += &H80
            Loop
        End Sub
        Public Function parseheader(ByVal gptdata() As Byte, Optional ByVal sector_size As Integer = 512) As GptHeader
            Return New GptHeader(gptdata.Skip(sector_size).Take(&H5C).ToArray())
        End Function

        Public Function parse(ByVal gptdata() As Byte, Optional ByVal sector_size As Integer = 512) As Boolean
            header = New GptHeader(gptdata.Skip(sector_size).Take(&H5C).ToArray())
            sectorsize = sector_size
            If header.signature.SequenceEqual(Encoding.UTF8.GetBytes("EFI PART")) = False Then
                If gptdata.Take(4).SequenceEqual(Encoding.UTF8.GetBytes("BPI" & ChrW(&H0).ToString())) Then
                    Return True
                Else
                    Return False
                End If
            End If
            If header.revision <> &H10000 Then
                Console.WriteLine("Unknown GPT revision.")
                Return False
            End If
            Dim _start As ULong = If(part_entry_start_lba <> 0, CULng(part_entry_start_lba), header.part_entry_start_lba * CULng(sector_size))
            Dim entrysize As UInteger = header.part_entry_size
            partentries = New List(Of Partf)()
            For idx As Integer = 0 To header.num_part_entries - CUInt(1)
                Dim endata() As Byte = gptdata.Skip(CInt(_start) + (idx * CInt(entrysize))).Take(CInt(entrysize)).ToArray()
                If BitConverter.ToUInt64(endata.Skip(16).Take(16).ToArray(), 0) = 0 Then
                    Exit For
                End If
                Dim partentry As New GptPartition(endata)
                Dim pa As New Partf()
                If idx = 0 Then
                    pa.unique = New Guid(New Byte(15) {})
                    pa.sector = 0
                    pa.sectors = header.first_usable_lba
                    pa.name = "pgpt"
                    partentries.Add(pa)
                    pa = New Partf()
                    pa.unique = New Guid(New Byte(15) {})
                    pa.sector = 1
                    pa.sectors = header.first_usable_lba - CULng(1)
                    pa.name = "sgpt"
                    partentries.Add(pa)
                End If
                pa = New Partf()
                Dim guid = partentry.unique.Take(4).Reverse().Concat(partentry.unique.Skip(4).Take(2).Reverse().Concat(partentry.unique.Skip(6).Take(2).Reverse().Concat(partentry.unique.Skip(8).Take(2).Concat(partentry.unique.Skip(10).ToArray())))).ToArray()
                pa.unique = New Guid(guid)
                pa.sector = partentry.first_lba
                pa.sectors = partentry.last_lba - partentry.first_lba + CULng(1)
                pa.flags = partentry.flags
                Dim ptype As UInteger = BitConverter.ToUInt32(partentry.type.Take(4).ToArray(), 0)
                If String.IsNullOrEmpty(System.Enum.GetName(GetType(EfiType), ptype)) Then
                    pa.type = Encoding.ASCII.GetBytes($"{ptype:X}")
                Else
                    pa.type = Encoding.ASCII.GetBytes(System.Enum.GetName(GetType(EfiType), ptype))
                End If

                pa.name = Encoding.Unicode.GetString(partentry.name).Replace(vbNullChar & vbNullChar, "").TrimEnd(ControlChars.NullChar)
                If Encoding.ASCII.GetString(pa.type) = "EFI_UNUSED" Then
                    Continue For
                End If
                partentries.Add(pa)
            Next idx
            totalsectors = header.last_usable_lba + CULng(34)
            If partentries.Count <= 0 Then
                Return False
            End If
            Return True
        End Function
    End Class
    Public Enum EfiType As UInteger
        EFI_UNUSED = &H0
        EFI_MBR = &H24DEE41
        EFI_SYSTEM = &HC12A7328UI
        EFI_BIOS_BOOT = &H21686148
        EFI_IFFS = &HD3BFE2DEUI
        EFI_SONY_BOOT = &HF4019732UI
        EFI_LENOVO_BOOT = &HBFBFAFE7UI
        EFI_MSR = &HE3C9E316UI
        EFI_BASIC_DATA = &HEBD0A0A2UI
        EFI_LDM_META = &H5808C8AA
        EFI_LDM = &HAF9B60A0UI
        EFI_RECOVERY = &HDE94BBA4UI
        EFI_GPFS = &H37AFFC90
        EFI_STORAGE_SPACES = &HE75CAF8FUI
        EFI_HPUX_DATA = &H75894C1E
        EFI_HPUX_SERVICE = &HE2A1E728UI
        EFI_LINUX_DATA = &HFC63DAF
        EFI_LINUX_RAID = &HA19D880FUI
        EFI_LINUX_ROOT32 = &H44479540
        EFI_LINUX_ROOT64 = &H4F68BCE3
        EFI_LINUX_ROOT_ARM32 = &H69DAD710
        EFI_LINUX_ROOT_ARM64 = &HB921B045UI
        EFI_LINUX_SWAP = &H657FD6D
        EFI_LINUX_LVM = &HE6D6D379UI
        EFI_LINUX_HOME = &H933AC7E1UI
        EFI_LINUX_SRV = &H3B8F8425
        EFI_LINUX_DM_CRYPT = &H7FFEC5C9
        EFI_LINUX_LUKS = &HCA7D7CCBUI
        EFI_LINUX_RESERVED = &H8DA63339UI
        EFI_FREEBSD_BOOT = &H83BD6B9DUI
        EFI_FREEBSD_DATA = &H516E7CB4
        EFI_FREEBSD_SWAP = &H516E7CB5
        EFI_FREEBSD_UFS = &H516E7CB6
        EFI_FREEBSD_VINUM = &H516E7CB8
        EFI_FREEBSD_ZFS = &H516E7CBA
        EFI_OSX_HFS = &H48465300
        EFI_OSX_UFS = &H55465300
        EFI_OSX_ZFS = &H6A898CC3
        EFI_OSX_RAID = &H52414944
        EFI_OSX_RAID_OFFLINE = &H52414944
        EFI_OSX_RECOVERY = &H426F6F74
        EFI_OSX_LABEL = &H4C616265
        EFI_OSX_TV_RECOVERY = &H5265636F
        EFI_OSX_CORE_STORAGE = &H53746F72
        EFI_SOLARIS_BOOT = &H6A82CB45
        EFI_SOLARIS_ROOT = &H6A85CF4D
        EFI_SOLARIS_SWAP = &H6A87C46F
        EFI_SOLARIS_BACKUP = &H6A8B642B
        EFI_SOLARIS_USR = &H6A898CC3
        EFI_SOLARIS_VAR = &H6A8EF2E9
        EFI_SOLARIS_HOME = &H6A90BA39
        EFI_SOLARIS_ALTERNATE = &H6A9283A5
        EFI_SOLARIS_RESERVED1 = &H6A945A3B
        EFI_SOLARIS_RESERVED2 = &H6A9630D1
        EFI_SOLARIS_RESERVED3 = &H6A980767
        EFI_SOLARIS_RESERVED4 = &H6A96237F
        EFI_SOLARIS_RESERVED5 = &H6A8D2AC7
        EFI_NETBSD_SWAP = &H49F48D32
        EFI_NETBSD_FFS = &H49F48D5A
        EFI_NETBSD_LFS = &H49F48D82
        EFI_NETBSD_RAID = &H49F48DAA
        EFI_NETBSD_CONCAT = &H2DB519C4
        EFI_NETBSD_ENCRYPT = &H2DB519EC
        EFI_CHROMEOS_KERNEL = &HFE3A2A5DUI
        EFI_CHROMEOS_ROOTFS = &H3CB8E202
        EFI_CHROMEOS_FUTURE = &H2E0A753D
        EFI_HAIKU = &H42465331
        EFI_MIDNIGHTBSD_BOOT = &H85D5E45EUI
        EFI_MIDNIGHTBSD_DATA = &H85D5E45AUI
        EFI_MIDNIGHTBSD_SWAP = &H85D5E45BUI
        EFI_MIDNIGHTBSD_UFS = &H394EF8B
        EFI_MIDNIGHTBSD_VINUM = &H85D5E45CUI
        EFI_MIDNIGHTBSD_ZFS = &H85D5E45DUI
        EFI_CEPH_JOURNAL = &H45B0969E
        EFI_CEPH_ENCRYPT = &H45B0969E
        EFI_CEPH_OSD = &H4FBD7E29
        EFI_CEPH_ENCRYPT_OSD = &H4FBD7E29
        EFI_CEPH_CREATE = &H89C57F98UI
        EFI_CEPH_ENCRYPT_CREATE = &H89C57F98UI
        EFI_OPENBSD = &H824CC7A0UI
        EFI_QNX = &HCEF5A9ADUI
        EFI_PLAN9 = &HC91818F9UI
        EFI_VMWARE_VMKCORE = &H9D275380UI
        EFI_VMWARE_VMFS = &HAA31E02AUI
        EFI_VMWARE_RESERVED = &H9198EFFCUI
    End Enum
End Namespace
