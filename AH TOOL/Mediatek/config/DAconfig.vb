Imports System.IO
Imports System.Text
Imports adblib
Imports AH_Tools.AH_Tools.Mediatek.library.DA
Namespace AH_Tools.Mediatek.config
    Public Class RamInfo
        Public Type As Long = 0
        Public BaseAddress As Long = 0
        Public Size_Conflict As Long = 0
    End Class
    Public Class Storage
        Public Const MTK_DA_HW_STORAGE_NOR As Integer = 0
        Public Const MTK_DA_HW_STORAGE_NAND As Integer = 1
        Public Const MTK_DA_HW_STORAGE_EMMC As Integer = 2
        Public Const MTK_DA_HW_STORAGE_SDMMC As Integer = 3
        Public Const MTK_DA_HW_STORAGE_UFS As Integer = 4
    End Class

    Public Class DaStorage

        Public Const MTK_DA_STORAGE_EMMC As Integer = &H1
        Public Const MTK_DA_STORAGE_SDMMC As Integer = &H2
        Public Const MTK_DA_STORAGE_UFS As Integer = &H30
        Public Const MTK_DA_STORAGE_NAND As Integer = &H10
        Public Const MTK_DA_STORAGE_NAND_SLC As Integer = &H11
        Public Const MTK_DA_STORAGE_NAND_MLC As Integer = &H12
        Public Const MTK_DA_STORAGE_NAND_TLC As Integer = &H13
        Public Const MTK_DA_STORAGE_NAND_AMLC As Integer = &H14
        Public Const MTK_DA_STORAGE_NAND_SPI As Integer = &H15
        Public Const MTK_DA_STORAGE_NOR As Integer = &H20
        Public Const MTK_DA_STORAGE_NOR_SERIAL As Integer = &H21
        Public Const MTK_DA_STORAGE_NOR_PARALLEL As Integer = &H22
    End Class

    Public Class EmmcPartitionType
        Public Const MTK_DA_EMMC_PART_BOOT1 As Integer = 1
        Public Const MTK_DA_EMMC_PART_BOOT2 As Integer = 2
        Public Const MTK_DA_EMMC_PART_RPMB As Integer = 3
        Public Const MTK_DA_EMMC_PART_GP1 As Integer = 4
        Public Const MTK_DA_EMMC_PART_GP2 As Integer = 5
        Public Const MTK_DA_EMMC_PART_GP3 As Integer = 6
        Public Const MTK_DA_EMMC_PART_GP4 As Integer = 7
        Public Const MTK_DA_EMMC_PART_USER As Integer = 8
        Public Const MTK_DA_EMMC_PART_END As Integer = 9
        Public Const MTK_DA_EMMC_BOOT1_BOOT2 As Integer = 10
    End Class

    Public Class UFSPartitionType
        Public Const UFS_LU0 As Integer = 0
        Public Const UFS_LU1 As Integer = 1
        Public Const UFS_LU2 As Integer = 2
        Public Const UFS_LU3 As Integer = 3
        Public Const UFS_LU4 As Integer = 4
        Public Const UFS_LU5 As Integer = 5
        Public Const UFS_LU6 As Integer = 6
        Public Const UFS_LU7 As Integer = 7
        Public Const UFS_LU8 As Integer = 8
    End Class

    Public Class Memory
        Public Const M_EMMC As Integer = 1
        Public Const M_NAND As Integer = 2
        Public Const M_NOR As Integer = 3
    End Class

    Public Class NandCellUsage
        Public Const CELL_UNI As Integer = 0
        Public Const CELL_BINARY As Integer = 1
        Public Const CELL_TRI As Integer = 2
        Public Const CELL_QUAD As Integer = 3
        Public Const CELL_PENTA As Integer = 4
        Public Const CELL_HEX As Integer = 5
        Public Const CELL_HEPT As Integer = 6
        Public Const CELL_OCT As Integer = 7
    End Class


    Public Class EntryRegion
        Public m_buf As UInteger
        Public m_len As UInteger
        Public m_start_addr As UInteger
        Public m_start_offset As UInteger
        Public m_sig_len As UInteger

        Public Sub New(ByVal data() As Byte)
            Dim sh = New Structhelper(data)
            m_buf = sh.dword()
            m_len = sh.dword()
            m_start_addr = sh.dword()
            m_start_offset = sh.dword()
            m_sig_len = sh.dword()
        End Sub

        Public Overrides Function ToString() As String
            Return $"Buf:{m_buf:X},Len:{m_len:X},Addr:{m_start_addr:X},Offset:{m_start_offset:X},Sig:{m_sig_len:X}"
        End Function
    End Class
    Public Class DA
        Public v6 As Boolean
        Public loader As String
        Public download() As Byte
        Public magic As UShort
        Public hw_code As UShort
        Public hw_sub_code As UShort
        Public hw_version As UShort
        Public sw_version As UShort
        Public reserved1 As UShort
        Public pagesize As UShort
        Public reserved3 As UShort
        Public entry_region_index As UShort
        Public entry_region_count As UShort
        Public region As List(Of EntryRegion)
        Public Sub New(ByVal data() As Byte)
            Dim sh = New Structhelper(data)
            magic = sh.shorts()
            hw_code = sh.shorts()
            hw_sub_code = sh.shorts()
            hw_version = sh.shorts()
            sw_version = sh.shorts()
            reserved1 = sh.shorts()
            pagesize = sh.shorts()
            reserved3 = sh.shorts()
            entry_region_index = sh.shorts()
            entry_region_count = sh.shorts()
            region = New List(Of EntryRegion)()
            For i As Integer = 0 To entry_region_count - 1
                Dim entry_tmp = New EntryRegion(sh.bytes(20))
                region.Add(entry_tmp)
            Next i
        End Sub
        Public Sub SetFilename(ByVal loaderfilename As String)
            loader = loaderfilename
        End Sub
        Public Sub Set_download(ByVal download() As Byte)
            Me.download = download
        End Sub
        Public Overrides Function ToString() As String
            Return $"HWCode:{hw_code:X},HWSubCode:{hw_sub_code:X},HWVer:{hw_version:X},SWVer:{sw_version:X}"
        End Function
    End Class
    Public Class daconfig
        Public config As mtk_config
        Public rpmbsize As Long
        Public boot1size As Long
        Public boot2size As Long
        Public emiver As Integer
        Public emi() As Byte
        Public da1() As Byte
        Public da2() As Byte
        Public da3() As Byte
        Public m_da(2)() As Byte
        Public addresda3 As String = String.Empty
        Public addressDaloop As String = String.Empty
        Public addressDaloop2 As String = String.Empty
        Public da_loader As DA
        Public dasetup As Dictionary(Of Integer, List(Of DA))
        Public loader As String
        Public download() As Byte
        'public byte[] da_download;
        Public flashtype As String
        Public flashsize As Long
        Public uartloglevel As Long
        Public pagesize As Integer
        Public sram As RamInfo
        Public dram As RamInfo

        ' region legacy
        Public sparesize As Integer
        Public readsize As Long

        Public Sub New(ByVal config As mtk_config)
            Me.config = config
            flashsize = 0
            rpmbsize = 0
            boot1size = 0
            boot2size = 0
            flashtype = "emmc"
            pagesize = 512
            da_loader = Nothing
            da1 = Nothing
            da2 = Nothing
            da3 = Nothing
            dasetup = Nothing
            emiver = 0
            emi = Nothing
            uartloglevel = config.uartloglevel
            loader = String.Empty
            download = Nothing
            ' da_download = null;
            sram = Nothing
            dram = Nothing
            sparesize = 0
            readsize = 0
        End Sub
        Public Sub setting_loader(ByVal loaders As List(Of String))
            dasetup = New Dictionary(Of Integer, List(Of DA))()
            For i As Integer = 0 To loaders.Count - 1
                If parse_da_loader(loaders(i), dasetup) Then
                End If
            Next i
        End Sub
        Public Sub setting_loaders(ByVal loaders As List(Of Byte()))
            dasetup = New Dictionary(Of Integer, List(Of DA))()
            For i As Integer = 0 To loaders.Count - 1
                If parse_bytes_loader(loaders(i), dasetup) Then
                End If
            Next i
        End Sub
        Public Function customda(ByVal da() As Byte) As String
            Using bootldr = New BinaryReader(New MemoryStream(da))
                Dim hdr = New Byte(78) {}
                bootldr.Read(hdr, 0, hdr.Length)
                Return Encoding.UTF8.GetString(hdr.Skip(32).ToArray()).Replace(ChrW(&H0).ToString() & ChrW(&H0).ToString(), "").TrimEnd(ControlChars.NullChar)
            End Using
        End Function
        Public Function extract_emi(ByVal preloader() As Byte) As Byte()
            Try
                Dim qq = m_extract_emi(preloader)
                emiver = qq.Item1
                emi = qq.Item2
            Catch e As Exception
                emiver = 0
                emi = Nothing
                Console.WriteLine($"error extract_emi: {e}")
            End Try
            Return preloader
        End Function
        Public Function m_extract_loader(ByVal databytes() As Byte, Optional ByVal emi_name As String = "") As (String, Byte())
            If databytes Is Nothing Then
                Return (String.Empty, New Byte() {})
            End If
            Dim notal = 0
            Dim preloader(databytes.Length - 1) As Byte
            Dim idx As Integer = databytes.IndexOf(New Byte() {&H4D, &H4D, &H4D, &H1, &H38, &H0, &H0, &H0})
            If idx <> -1 Then
                notal += 1
                databytes = databytes.Skip(idx).ToArray()
                Dim length = BitConverter.ToInt32(databytes, &H20)
                preloader = databytes.Take(length).ToArray()
            End If
            idx = databytes.IndexOf(Encoding.ASCII.GetBytes("MTK_BLOADER_INFO"))
            If idx <> -1 Then
                notal += 1
                emi_name = Encoding.ASCII.GetString(databytes.Skip(idx + &H1B).Take(&H30).ToArray()).TrimEnd(ControlChars.NullChar)
            End If
            If notal = 2 Then
                Return (emi_name, preloader)
            Else
                Return ($"preloader_{User_List.Model.Replace("[", "").Replace("]", "")}.bin", preloader)
            End If
        End Function
        Private Function m_extract_emi(ByVal data() As Byte) As (Integer, Byte())
            Dim idx = data.IndexOf(Encoding.ASCII.GetBytes(ChrW(&H4D).ToString() & ChrW(&H4D).ToString() & ChrW(&H4D).ToString() & ChrW(&H1).ToString() & ChrW(&H38).ToString() & ChrW(&H0).ToString() & ChrW(&H0).ToString() & ChrW(&H0).ToString()))
            If idx <> -1 Then
                data = data.Skip(idx).ToArray()
                Dim mlen = BitConverter.ToInt32(data.Skip(&H20).Take(4).ToArray(), 0)
                Dim siglen = BitConverter.ToInt32(data.Skip(&H2C).Take(4).ToArray(), 0)
                data = data.Take(mlen - siglen).ToArray()
                Dim dramsize = BitConverter.ToInt32(data.Skip(data.Length - 4).ToArray(), 0)
                If dramsize = 0 Then
                    data = data.Take(data.Length - &H800).ToArray()
                    dramsize = BitConverter.ToInt32(data.Skip(data.Length - 4).ToArray(), 0)
                End If
                data = data.Skip(data.Length - dramsize - 4).Take(dramsize).ToArray()
            End If
            Dim bldrstring = Encoding.ASCII.GetBytes("MTK_BLOADER_INFO_v")
            Dim len_bldrstring = bldrstring.Length
            idx = data.IndexOf(bldrstring)
            If idx = -1 Then
                Return (0, Nothing)
            ElseIf idx = 0 AndAlso CInt(Math.Truncate(config.chipconfig.damode)) = DAmodes.XFLASH Then
                Dim ver = Integer.Parse(Encoding.ASCII.GetString(data.Skip(idx + len_bldrstring).Take(2).ToArray()).TrimEnd(ChrW(&H0)))
                Return (ver, data)
            Else
                If data.IndexOf(Encoding.ASCII.GetBytes("MTK_BIN")) <> -1 Then
                    Dim emi = data.Skip(data.IndexOf(Encoding.ASCII.GetBytes("MTK_BIN")) + &HC).ToArray()
                    Dim ver = Integer.Parse(Encoding.ASCII.GetString(data.Skip(idx + len_bldrstring).Take(2).ToArray()).TrimEnd(ChrW(&H0)))
                    Return (ver, emi)
                End If
            End If
            Return (0, Nothing)
        End Function
        Private Function parse_da_loader(ByVal loader As String, ByVal dasetup As Dictionary(Of Integer, List(Of DA))) As Boolean
            Try
                Dim loaders = File.ReadAllBytes(loader)
                Dim stream As Stream = New MemoryStream(loaders)
                Using bootldr = New BinaryReader(stream)
                    Dim hdr = New Byte(103) {}
                    bootldr.Read(hdr, 0, hdr.Length)
                    Dim count_da As Integer = BitConverter.ToInt32(bootldr.ReadBytes(4), 0)
                    Dim v6 As Boolean = Encoding.ASCII.GetString(hdr).Contains("MTK_DA_v6")
                    For i As Integer = 0 To count_da - 1
                        bootldr.BaseStream.Seek(&H6C + (i * &HDC), SeekOrigin.Begin)
                        Dim da As New DA(bootldr.ReadBytes(&HDC))
                        da.SetFilename(loader)
                        da.v6 = v6
                        If Not dasetup.ContainsKey(da.hw_code) Then
                            If da.hw_code <> 0 Then
                                dasetup(da.hw_code) = New List(Of DA) From {da}
                            End If
                        Else
                            Dim found As Boolean = False
                            For Each ldr In dasetup(da.hw_code)
                                If da.hw_version = ldr.hw_version AndAlso da.sw_version = ldr.sw_version AndAlso da.hw_sub_code = ldr.hw_sub_code AndAlso da.hw_sub_code <> &H0 Then
                                    found = True
                                    Exit For
                                End If
                            Next ldr
                            If Not found AndAlso da.hw_code <> 0 Then
                                dasetup(da.hw_code).Add(da)
                            End If
                        End If
                    Next i
                    Return True
                End Using
            Catch
                Return False
            End Try
        End Function
        Private Function parse_bytes_loader(ByVal download() As Byte, ByVal dasetup As Dictionary(Of Integer, List(Of DA))) As Boolean
            Try
                Dim stream As Stream = New MemoryStream(download)
                Using bootldr = New BinaryReader(stream)
                    Dim hdr = New Byte(103) {}
                    bootldr.Read(hdr, 0, hdr.Length)
                    Dim count_da As Integer = BitConverter.ToInt32(bootldr.ReadBytes(4), 0)
                    Dim v6 As Boolean = Encoding.ASCII.GetString(hdr).Contains("MTK_DA_v6")
                    For i As Integer = 0 To count_da - 1
                        bootldr.BaseStream.Seek(&H6C + (i * &HDC), SeekOrigin.Begin)
                        Dim da As New DA(bootldr.ReadBytes(&HDC))
                        da.Set_download(download)
                        da.v6 = v6
                        Console.WriteLine($"da setting1:{da.hw_code}  {da.hw_code:X}")
                        If Not dasetup.ContainsKey(da.hw_code) Then
                            If da.hw_code <> 0 Then
                                dasetup(da.hw_code) = New List(Of DA) From {da}
                            End If
                        Else
                            Dim found As Boolean = False
                            For Each ldr In dasetup(da.hw_code)
                                If da.hw_version = ldr.hw_version AndAlso da.sw_version = ldr.sw_version AndAlso da.hw_sub_code = ldr.hw_sub_code AndAlso da.hw_sub_code <> &H0 Then
                                    found = True
                                    Exit For
                                End If
                            Next ldr
                            If Not found AndAlso da.hw_code <> 0 Then
                                dasetup(da.hw_code).Add(da)
                            End If
                        End If
                    Next i
                    Return True
                End Using
            Catch
                Return False
            End Try
        End Function
        Public Function setup() As DA
            Dim dacode As Integer = CInt(Math.Truncate(config.chipconfig.dacode))
            If dasetup.ContainsKey(dacode) Then
                Dim loaders = dasetup(dacode)
                For Each loaderx In loaders
                    If loaderx.hw_version <= CInt(Math.Truncate(config.hwver)) AndAlso loaderx.sw_version <= CInt(Math.Truncate(config.swver)) Then
                        If da_loader Is Nothing Then
                            If loaderx.v6 Then
                                config.chipconfig.damode = DAmodes.XML
                            End If
                            da_loader = loaderx
                            Me.loader = loaderx.loader
                            Console.WriteLine($"setup:{loaderx.loader}")
                        End If
                    End If
                Next loaderx
            End If
            If da_loader Is Nothing AndAlso dacode <> &H6261 Then
                Console.WriteLine("No da_loader config set up")
            End If
            Return da_loader
        End Function
        Public Function settings() As DA
            Dim dacode As Integer = CInt(Math.Truncate(config.chipconfig.dacode))
            Console.WriteLine($"da setting1:{dacode}  {dacode:X}")
            If dasetup.ContainsKey(dacode) Then
                Dim loaders = dasetup(dacode)
                For Each loaderx In loaders
                    If loaderx.hw_version <= CInt(Math.Truncate(config.hwver)) AndAlso loaderx.sw_version <= CInt(Math.Truncate(config.swver)) Then
                        If da_loader Is Nothing Then
                            If loaderx.v6 Then
                                config.chipconfig.damode = DAmodes.XML
                            End If
                            da_loader = loaderx
                            Me.download = loaderx.download
                        End If
                    End If
                Next loaderx
            End If
            If da_loader Is Nothing AndAlso dacode <> &H6261 Then
                Console.WriteLine("No da_loader config set up")
            End If
            Return da_loader
        End Function
    End Class
End Namespace
