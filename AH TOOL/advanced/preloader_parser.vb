Imports System.IO
Imports System.Runtime.InteropServices
Imports System.Text
Imports AH_Tools.ColokToolUI
Public Class preloader_parser
    <StructLayout(LayoutKind.Sequential, Pack:=1)>
    Public Structure gfh_info_t
        Public magic As UInteger
        Public size As Short
        Public type As Short
        <MarshalAs(UnmanagedType.ByValArray, SizeConst:=12)>
        Public id As SByte()
        Public file_version As UInteger
        Public file_type As Short
        Public flash_dev As SByte
        Public sig_type As SByte
        Public load_addr As UInteger
        Public length As UInteger
        Public max_size As UInteger
        Public content_offset As UInteger
        Public sig_length As UInteger
        Public jump_offset As UInteger
        Public addr As UInteger
    End Structure
    Public Function ByteArrayToStructure(Of T As Structure)(bytes As Byte()) As T
        Dim handle As GCHandle = GCHandle.Alloc(bytes, GCHandleType.Pinned)
        Dim stuff As T = Marshal.PtrToStructure(handle.AddrOfPinnedObject(), GetType(T))
        handle.Free()
        Return stuff
    End Function
    Public Function ReadFully(stream As Stream) As Byte()
        Using ms As New MemoryStream()
            stream.CopyTo(ms)
            Return ms.ToArray()
        End Using
    End Function

    Public Function IndexOfSequence(haystack As Byte(), needle As Byte()) As Integer
        For i = 0 To haystack.Length - needle.Length
            Dim found As Boolean = True
            For j = 0 To needle.Length - 1
                If haystack(i + j) <> needle(j) Then
                    found = False
                    Exit For
                End If
            Next
            If found Then Return i
        Next
        Return -1
    End Function
    <StructLayout(LayoutKind.Sequential, Pack:=1, CharSet:=CharSet.Ansi)>
    Public Structure MTKBLOADERINFO
        <MarshalAs(UnmanagedType.ByValArray, SizeConst:=27)>
        Public m_identifier() As Byte

        <MarshalAs(UnmanagedType.ByValArray, SizeConst:=61)>
        Public m_filename() As Byte

        Public m_version As UInteger
        Public m_chksum_seed As UInteger
        Public m_start_addr As UInteger

        <MarshalAs(UnmanagedType.ByValArray, SizeConst:=8)>
        Public m_bin_identifier() As Byte

        Public m_num_emi_settings As UInteger
    End Structure
    Public Function GetEMIFlashDev(data As Byte()) As String
        If data Is Nothing OrElse data.Length = 0 Then
            Return "UNKNOWN"
        End If

        Dim text As String = Encoding.ASCII.GetString(data)

        Dim platforms() As String = {
        "MT6571", "MT6572", "MT6575", "MT6577", "MT6580", "MT6582", "MT6592",
        "MT6595", "MT6735", "MT6737", "MT6739", "MT6752", "MT6753", "MT6755",
        "MT6757", "MT6761", "MT6763", "MT6765", "MT6768", "MT6771", "MT6781",
        "MT6785", "MT6795", "MT6797", "MT6833", "MT6853", "MT6873", "MT6877",
        "MT6885", "MT6893", "MT6983", "MT8127", "MT8163", "MT8167", "MT8173",
        "MT8516", "MT8735", "MT8765", "MT8788", "MT8797"
    }

        For Each plat In platforms
            If text.Contains(plat) Then
                Return plat
            End If
        Next
        ' UFS platform fallback
        If text.Contains("UFS") OrElse text.Contains("ufs") Then
            Return "UFS_PLATFORM"
        End If

        Return "UNKNOWN"
    End Function
    Public Function PrasePreloader(ByRef emiDev As Stream) As Boolean
        emiDev.Seek(0, SeekOrigin.Begin)
        ' Read gfh_info
        Dim gfhInfo As New gfh_info_t()
        Dim gfhSize As Integer = Marshal.SizeOf(gfhInfo)
        Dim gfhBytes(gfhSize - 1) As Byte
        If emiDev.Read(gfhBytes, 0, gfhSize) <> gfhSize Then Return False
        gfhInfo = ByteArrayToStructure(Of gfh_info_t)(gfhBytes)
        If gfhInfo.length = 0 OrElse
           (gfhInfo.magic <> &H14D4D4D AndAlso
            gfhInfo.magic <> &H5F4B544D AndAlso
            gfhInfo.magic <> &H434D4D45 AndAlso
            gfhInfo.magic <> &H5F534655) Then
            Console.WriteLine($"Invalid/unsupported MTK boot region magic: 0x{gfhInfo.magic:X8}")
            Return False
        End If
        Dim emiIdx As Long = 0
        If gfhInfo.magic = &H434D4D45 OrElse gfhInfo.magic = &H5F534655 Then
            Dim seekOffset As Long = If(gfhInfo.magic = &H5F534655, &H1000, &H800)
            emiDev.Seek(seekOffset, SeekOrigin.Begin)
            If emiDev.Read(gfhBytes, 0, gfhSize) <> gfhSize Then Return False
            gfhInfo = ByteArrayToStructure(Of gfh_info_t)(gfhBytes)
            If gfhInfo.length = 0 OrElse gfhInfo.magic <> &H14D4D4D Then
                Console.WriteLine($"Invalid MTK boot region data: 0x{gfhInfo.magic:X8}")
                Return False
            End If
            emiDev.Seek(0, SeekOrigin.Begin)
            Dim fullData As Byte() = ReadFully(emiDev)
            Dim tag As Byte() = Encoding.ASCII.GetBytes("MTK_BLOADER_INFO_v")
            emiIdx = IndexOfSequence(fullData, tag)
            If emiIdx = -1 Then
                Console.WriteLine("Cannot locate MTK_BLOADER_INFO tag")
                Return False
            End If
            emiDev.Seek(0, SeekOrigin.Begin)
        End If
        Dim BldrInfo As Byte()
        Dim platform As String = "MT6752"
        Dim flash_dev As String = GetFlashDevName(gfhInfo.flash_dev)

        If gfhInfo.magic = &H5F4B544D Then
            emiDev.Seek(0, SeekOrigin.Begin)
            BldrInfo = ReadFully(emiDev)
            platform = GetEMIFlashDev(BldrInfo)
        Else
            If gfhInfo.length = 0 OrElse gfhInfo.magic <> &H14D4D4D Then
                Console.WriteLine($"Invalid/unsupported MTK bootloader header")
                Return False
            End If
            emiDev.Seek(0, SeekOrigin.Begin)
            Dim prlInfo As Byte() = ReadFully(emiDev)
            platform = GetEMIFlashDev(prlInfo)
            Dim emilength As UInteger = &H1000UI
            Dim emi_loc As UInteger = gfhInfo.length - gfhInfo.sig_length - CUInt(Marshal.SizeOf(GetType(UInteger)))
            If emiIdx = 0 Then
                emiDev.Seek(emi_loc, SeekOrigin.Begin)
                Dim emilenBuf(3) As Byte
                If emiDev.Read(emilenBuf, 0, 4) <> 4 Then Return False
                emilength = BitConverter.ToUInt32(emilenBuf, 0)
                If emilength = 0 Then Return False
                emiIdx = emi_loc - emilength
            End If
            BldrInfo = New Byte(emilength - 1) {}
            emiDev.Seek(emiIdx, SeekOrigin.Begin)
            If emiDev.Read(BldrInfo, 0, BldrInfo.Length) <> BldrInfo.Length Then
                Return False
            End If
        End If

        Dim bldrSize As Integer = Marshal.SizeOf(GetType(MTKBLOADERINFO))
        Dim bldr As MTKBLOADERINFO = ByteArrayToStructure(Of MTKBLOADERINFO)(BldrInfo)
        Dim emiHdrStr As String = Encoding.ASCII.GetString(bldr.m_identifier).TrimEnd(Chr(0))
        Dim projectId As String = Encoding.ASCII.GetString(bldr.m_filename).TrimEnd(Chr(0))
        If Not emiHdrStr.StartsWith("MTK_BLOADER_INFO_") Then
            Console.WriteLine($"Invalid EMI header: {emiHdrStr}")
            Return False
        End If
        RichLogs("MTK Preloader file info", Color.White, True, True)
        RichLogs(" ⦁ EMI : ", Color.White, False, False)
        RichLogs(projectId, Color.DeepSkyBlue, True, True)
        RichLogs(" ⦁ EMI Ver : ", Color.White, False, False)
        RichLogs(emiHdrStr, Color.DeepSkyBlue, True, True)
        RichLogs(" ⦁ CPU Support : ", Color.White, False, False)
        RichLogs(platform, Color.DeepSkyBlue, True, True)
        RichLogs(" ⦁ CPU Boot : ", Color.White, False, False)
        RichLogs(flash_dev, Color.DeepSkyBlue, True, True)
        RichLogs("Found " & bldr.m_num_emi_settings & " Supported ID", Color.White, True, True)
        Dim emiVer As Byte = Convert.ToByte(emiHdrStr.Substring(18), 16)
        Dim idx As Long = Marshal.SizeOf(GetType(MTKBLOADERINFO))
        If Not flash_dev = "EMMC_BOOT" Then
            idx = 104
        End If
        For i As Integer = 0 To bldr.m_num_emi_settings - 1
            If flash_dev = "EMMC_BOOT" Then
                Dim emi As New MTKEMIInfo()
                emi.m_emi_ver = emiVer
                Dim cfgSize As Integer = Marshal.SizeOf(emi.emi_cfg.emi_emmc.emi_cfg)
                Dim cfgBytes = BldrInfo.Skip(idx).Take(cfgSize).ToArray()
                emi.emi_cfg.emi_emmc.emi_cfg = ByteArrayToStructure(Of EmiCfgStruct_emmc)(cfgBytes)
                idx += 160
                emi.m_emi_info = cfgBytes
                Dim dev_id As Byte() = emi.emi_cfg.emi_emmc.emi_cfg.m_emmc_id
                Dim ds = BitConverter.ToString(dev_id).Replace("-", "").Trim()
                Console.WriteLine(ds)
                If ds = "00000000000000000000000000000000" Then
                    RichLogs(" No storage id information found in preloader file.", Color.GreenYellow, True, True)
                    Return False
                End If
                Array.Resize(dev_id, emi.emi_cfg.emi_emmc.emi_cfg.m_id_length)
                Dim cid_info As New CIDInfo()
                If Not PraseCID(dev_id, cid_info) Then
                    Continue For
                End If
                emi.index = i.ToString("X")
                emi.flash_id = BitConverter.ToString(dev_id).Replace("-", "").ToLower()
                emi.manufacturer_id = cid_info.ManufacturerId
                emi.manufacturer = cid_info.Manufacturer
                emi.ProductName = cid_info.ProductName
                emi.OEMApplicationId = cid_info.OEMApplicationId
                emi.CardBGA = cid_info.CardBGA
                emi.dram_type = get_dram_type(emi.emi_cfg.emi_emmc.emi_cfg.m_type)
                Dim sizeSum = emi.emi_cfg.emi_emmc.emi_cfg.m_dram_rank_size(0) + emi.emi_cfg.emi_emmc.emi_cfg.m_dram_rank_size(1) + emi.emi_cfg.emi_emmc.emi_cfg.m_dram_rank_size(2) + emi.emi_cfg.emi_emmc.emi_cfg.m_dram_rank_size(3)
                emi.dram_size = GetFileSize2(sizeSum)
                RichLogs(" ⦁ ID : " & emi.flash_id & " [" & emi.manufacturer & "][" & emi.ProductName & "] " & emi.dram_type & " DRAM SIZE :" & emi.dram_size, Color.DeepSkyBlue, True, True)
            Else
                Dim emi As New MTKEMIInfo()
                emi.m_emi_ver = emiVer
                Dim cfgSize As Integer = Marshal.SizeOf(emi.emi_cfg.emi_ufs.emi_cfg)
                Dim cfgBytes = BldrInfo.Skip(idx).Take(cfgSize).ToArray()
                emi.emi_cfg.emi_ufs.emi_cfg = ByteArrayToStructure(Of EmiCfgStruct_ufs)(cfgBytes)
                idx += 84
                emi.m_emi_info = cfgBytes
                Dim dev_id As Byte() = emi.emi_cfg.emi_ufs.emi_cfg.m_ufs_id
                If BytesToHextring(dev_id) = "00000000000000000000000000000000" Then
                    RichLogs(" No storage id information found in preloader file.", Color.GreenYellow, True, True)
                    Return False
                End If
                Dim cid_info As New CIDInfo()
                If Not PraseCID(dev_id, cid_info, True) Then
                    Continue For
                End If
                emi.index = i.ToString("X")
                emi.flash_id = BitConverter.ToString(dev_id).Replace("-", "").ToLower()
                emi.manufacturer_id = cid_info.ManufacturerId
                emi.manufacturer = cid_info.Manufacturer
                emi.ProductName = cid_info.ProductName
                emi.OEMApplicationId = cid_info.OEMApplicationId
                emi.CardBGA = cid_info.CardBGA
                emi.dram_type = get_dram_type(emi.emi_cfg.emi_ufs.emi_cfg.m_type)
                RichLogs(" ⦁ ID : " & emi.flash_id & " [" & emi.manufacturer & "][" & emi.ProductName & "] ", Color.DeepSkyBlue, True, True)
            End If
        Next
        Return True
    End Function
    Public Function GetFlashDevName(flashDev As Byte) As String
        Select Case flashDev
            Case &H1 : Return "NOR"
            Case &H2 : Return "NAND_SEQUENTIAL"
            Case &H3 : Return "NAND_TTBL"
            Case &H4 : Return "NAND_FDM50"
            Case &H5 : Return "EMMC_BOOT"
            Case &H6 : Return "EMMC_DATA"
            Case &H7 : Return "SF"
            Case &HC : Return "UFS_BOOT"
            Case Else : Return "Unknown"
        End Select
    End Function
    Public Class MTKEMIInfo
        Public emi_cfg As emi_config
        Public index As String ' {}
        Public flash_id As String ' {}
        Public manufacturer_id As String ' {}
        Public manufacturer As String ' {}
        Public ProductName As String ' {}
        Public OEMApplicationId As String ' {}
        Public CardBGA As String ' {}
        Public dram_type As String ' {}
        Public dram_size As String ' {}
        Public m_emi_info As Byte() ' {}
        Public m_emi_ver As Integer ' {}
        Public Sub New()
            emi_cfg = New emi_config()
            index = String.Empty
            flash_id = String.Empty
            manufacturer_id = String.Empty
            manufacturer = String.Empty
            ProductName = String.Empty
            OEMApplicationId = String.Empty
            CardBGA = String.Empty
            dram_type = String.Empty
            dram_size = String.Empty
            m_emi_info = Nothing
            m_emi_ver = 0
        End Sub
    End Class
    Public Structure CIDInfo
        Public ManufacturerId As String
        Public Manufacturer As String
        Public ProductName As String
        Public OEMApplicationId As String
        Public CardBGA As String
        Public ProductRevision As String
        Public ProductSerialNumber As String
        Public ManufacturingDate As String
    End Structure

    <StructLayout(LayoutKind.Sequential, Pack:=1)>
    Public Structure emi_emmc_cfg
        Public m_sub_ver As UInteger ' {0x00}
        Public m_type As UInteger ' {0x00}
        Public m_id_length As UInteger ' {0x00}
        Public fw_id_length As UInteger ' {0x00}
        <MarshalAs(UnmanagedType.ByValArray, SizeConst:=16)>
        Public m_emmc_id As Byte() ' {0x00}
        <MarshalAs(UnmanagedType.ByValArray, SizeConst:=8)>
        Public m_fw_id As Byte() ' {0x00}
        Public emi_cona_val As UInteger ' {0x00} '@0x3000
        Public emi_conh_val As UInteger ' {0x00}
        <MarshalAs(UnmanagedType.ByValArray, SizeConst:=4)>
        Public m_dram_rank_size() As UInteger
        <MarshalAs(UnmanagedType.ByValArray, SizeConst:=4)>
        Public m_reserved() As UInteger
    End Structure
    <StructLayout(LayoutKind.Sequential, Pack:=1)>
    Public Structure emi_ufs
        Public emi_cfg As EmiCfgStruct_ufs ' !custom/evb6763_64_emmc/inc/custom_MemoryDevice.h
        <MarshalAs(UnmanagedType.ByValArray, SizeConst:=40)>
        Public emi_len As UInteger()

        Public Sub New(dummy As Boolean)
            emi_cfg = New EmiCfgStruct_ufs(True)
            emi_len = New UInteger(39) {}
        End Sub
    End Structure

    <StructLayout(LayoutKind.Sequential, Pack:=1)>
    Public Structure emi_emmc
        Public emi_cfg As EmiCfgStruct_emmc
        <MarshalAs(UnmanagedType.ByValArray, SizeConst:=40)>
        Public emi_len As UInteger()
        Public Sub New(dummy As Boolean)
            emi_cfg = New EmiCfgStruct_emmc(True)
            emi_len = New UInteger(39) {}
        End Sub

    End Structure
    <StructLayout(LayoutKind.Sequential, Pack:=1)>
    Public Structure EmiCfgStruct_ufs
        Public m_sub_ver As UInteger ' {0x00}
        Public m_type As UInteger ' {0x00}
        Public m_id_length As UInteger ' {0x00}
        Public fw_id_length As UInteger ' {0x00}
        <MarshalAs(UnmanagedType.ByValArray, SizeConst:=16)>
        Public m_ufs_id As Byte() ' {0x00}
        <MarshalAs(UnmanagedType.ByValArray, SizeConst:=8)>
        Public m_fw_id As Byte() ' {0x00}
        Public emi_cona_val As UInteger ' {0x00}  EMI_CONA_VAL
        Public emi_conh_val As UInteger ' {0x00}  EMI_CONH_VAL 

        <StructLayout(LayoutKind.Explicit, Pack:=1)>
        Public Structure DramcUnion
            <FieldOffset(0)>
            <MarshalAs(UnmanagedType.ByValArray, SizeConst:=8)>
            Public DRAMC_ACTIME_UNION As UInteger()
            ' 0x00000000, U 00
            ' 0x00000000, U 01
            ' 0x00000000, U 02
            ' 0x00000000, U 03
            ' 0x00000000, U 04
            ' 0x00000000, U 05
            ' 0x00000000, U 06
            ' 0x00000000, U 07
        End Structure

        Public dramc_union As DramcUnion
        <MarshalAs(UnmanagedType.ByValArray, SizeConst:=4)>
        Public m_dram_rank_size As Long() ' {0x00}
        Public Sub New(dummy As Boolean)
            m_sub_ver = &H0UI
            m_type = &H0UI
            m_id_length = &H0UI
            fw_id_length = &H0UI
            m_ufs_id = New Byte(15) {}
            m_fw_id = New Byte(7) {}
            emi_cona_val = &H0UI
            emi_conh_val = &H0UI
            dramc_union = New DramcUnion()
            dramc_union.DRAMC_ACTIME_UNION = New UInteger(7) {}
            m_dram_rank_size = New Long(3) {}
        End Sub
    End Structure
    <StructLayout(LayoutKind.Sequential, Pack:=1)>
    Public Structure EmiCfgStruct_emmc
        Public m_sub_ver As UInteger ' {0x00}
        Public m_type As UInteger ' {0x00}
        Public m_id_length As UInteger ' {0x00}
        Public fw_id_length As UInteger ' {0x00}
        <MarshalAs(UnmanagedType.ByValArray, SizeConst:=16)>
        Public m_emmc_id As Byte() ' {0x00}
        <MarshalAs(UnmanagedType.ByValArray, SizeConst:=8)>
        Public m_fw_id As Byte() ' {0x00}
        Public emi_cona_val As UInteger ' {0x00} '@0x3000
        Public emi_conh_val As UInteger ' {0x00}
        <StructLayout(LayoutKind.Explicit, Pack:=1)>
        Public Structure DramcUnion
            <FieldOffset(0)>
            <MarshalAs(UnmanagedType.ByValArray, SizeConst:=8)>
            Public DRAMC_ACTIME_UNION As UInteger()
            <FieldOffset(0)>
            <MarshalAs(UnmanagedType.ByValArray, SizeConst:=8)>
            Public AcTimeEMI As UInteger() ' AC_TIMING_EXTERNAL_T AcTimeEMI;
        End Structure
        Public dramc_union As DramcUnion
        <MarshalAs(UnmanagedType.ByValArray, SizeConst:=4)>
        Public m_dram_rank_size As Long() ' {0x00}
        Public Sub New(dummy As Boolean)
            m_sub_ver = &H0UI
            m_type = &H0UI
            m_id_length = &H0UI
            fw_id_length = &H0UI
            m_emmc_id = New Byte(15) {}
            m_fw_id = New Byte(7) {}
            emi_cona_val = &H0UI
            emi_conh_val = &H0UI
            dramc_union = New DramcUnion()
            dramc_union.DRAMC_ACTIME_UNION = New UInteger(7) {}
            dramc_union.AcTimeEMI = New UInteger(7) {}
            m_dram_rank_size = New Long(3) {}
        End Sub
    End Structure
    Public Class emi_config
        Public emi_emmc As New emi_emmc(True)
        Public emi_ufs As New emi_ufs(True)
    End Class
    Public Function PraseCID(rawCID As Byte(), ByRef CIDInfo As CIDInfo, Optional ufsId As Boolean = False) As Boolean
        Try
            If ufsId Then
                Dim cidStr As String = Encoding.ASCII.GetString(rawCID).Trim()
                If cidStr.Contains("KM") Then
                    CIDInfo.Manufacturer = "Samsung"
                    CIDInfo.ManufacturerId = "0x1CE"
                ElseIf cidStr.Contains("H9") Then
                    CIDInfo.Manufacturer = "SkHynix"
                    CIDInfo.ManufacturerId = "0x1AD"
                ElseIf cidStr.Contains("MT") Then
                    CIDInfo.Manufacturer = "Micron"
                    CIDInfo.ManufacturerId = "0x12C"
                ElseIf cidStr.Contains("Z") Then
                    CIDInfo.Manufacturer = "Micron"
                    CIDInfo.ManufacturerId = "0x02C"
                ElseIf cidStr.Contains("TH") Then
                    CIDInfo.Manufacturer = "TOSHIBA"
                    CIDInfo.ManufacturerId = "0x198"
                Else
                    CIDInfo.Manufacturer = "Unknown"
                    CIDInfo.ManufacturerId = "0x???"
                End If
                CIDInfo.ProductName = cidStr
                CIDInfo.OEMApplicationId = BitConverter.ToString(rawCID.Skip(2).Take(3).ToArray())
                CIDInfo.CardBGA = "UFS"
            Else
                CIDInfo.ManufacturerId = GetHex(rawCID(0))
                CIDInfo.Manufacturer = GetCardMfr(rawCID(0))
                CIDInfo.OEMApplicationId = Encoding.ASCII.GetString(rawCID.Skip(1).Take(2).ToArray())
                CIDInfo.ProductName = Encoding.ASCII.GetString(rawCID.Skip(3).Take(6).ToArray()).Trim()
                CIDInfo.CardBGA = "eMMC"
            End If
            Return True
        Catch ex As Exception
            Return False
        End Try

    End Function
    Public Function GetHex(b As Byte) As String
        Return "0x" & b.ToString("X2")
    End Function
    Public Function GetCardMfr(mid As Byte) As String
        Select Case mid
            Case &H15 : Return "Samsung"
            Case &H13 : Return "Kingston"
            Case &H11 : Return "Toshiba"
            Case &H90 : Return "SK Hynix"
            Case &H45 : Return "SanDisk"
            Case Else : Return "Unknown"
        End Select
    End Function

    Public Function get_dram_type(type As UShort) As String
        Select Case type
            Case &H1
                Return "Discrete DDR1"
            Case &H2
                Return "Discrete LPDDR2"
            Case &H3
                Return "Discrete LPDDR3"
            Case &H4
                Return "Discrete PCDDR3"
            Case &H101
                Return "MCP(NAND+DDR1)"
            Case &H102
                Return "MCP(NAND+LPDDR2)"
            Case &H103
                Return "MCP(NAND+LPDDR3)"
            Case &H104
                Return "MCP(NAND+PCDDR3)"
            Case &H201
                Return "MCP(eMMC+DDR1)"
            Case &H202
                Return "MCP(eMMC+LPDDR2)"
            Case &H203
                Return "MCP(eMMC+LPDDR3)"
            Case &H204
                Return "MCP(eMMC+PCDDR3)"
            Case &H205
                Return "MCP(eMMC+LPDDR4)"
            Case &H206
                Return "MCP(eMMC+LPDR4X)"
            Case &H306
                Return "uMCP(eUFS+LPDDR4X)"
            Case &H308
                Return "uMCP(eUFS+LPDDR5)"
            Case Else
                Return "Unknown"
        End Select
    End Function



    Public Function get_unit(TheSize As Long) As String
        Dim str As String = "0KB"
        Try
            Dim num As Long = TheSize
            If num >= 1099511627776L Then
                DoubleBytes = TheSize / 1099511627776
                str = String.Concat(FormatNumber(DoubleBytes, 2, TriState.UseDefault, TriState.UseDefault, TriState.UseDefault), " TiB")
            ElseIf num >= 1073741824L AndAlso num <= 1099511627775L Then
                DoubleBytes = TheSize / 1073741824
                str = String.Concat(FormatNumber(DoubleBytes, 2, TriState.UseDefault, TriState.UseDefault, TriState.UseDefault), " GiB")
            ElseIf num >= 1048576L AndAlso num <= 1073741823L Then
                DoubleBytes = TheSize / 1048576
                str = String.Concat(FormatNumber(DoubleBytes, 2, TriState.UseDefault, TriState.UseDefault, TriState.UseDefault), " MiB")
            ElseIf num >= 1024L AndAlso num <= 1048575L Then
                DoubleBytes = TheSize / 1024
                str = String.Concat(FormatNumber(DoubleBytes, 2, TriState.UseDefault, TriState.UseDefault, TriState.UseDefault), " KiB")
            ElseIf num < 0L OrElse num > 1023L Then
                str = ""
            Else
                DoubleBytes = TheSize
                str = String.Concat(FormatNumber(DoubleBytes, 2, TriState.UseDefault, TriState.UseDefault, TriState.UseDefault), " bytes")
            End If
        Catch exception As Exception
            Console.WriteLine(exception)
        End Try
        Return str
    End Function

    Public Function get_hex(num As Long) As String
        Return "0x" & num.ToString("x").ToLower()
    End Function
End Class
