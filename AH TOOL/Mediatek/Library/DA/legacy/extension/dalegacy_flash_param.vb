

Imports adblib
Imports AH_Tools.AH_Tools.Mediatek.config

Namespace AH_Tools.Mediatek.library.DA.dalegacy
    Public Class PassInfo
        Public ack As Byte()
        Public m_download_status As UInteger
        Public m_boot_style As UInteger
        Public soc_ok As Byte()

        Public Sub New(data As Byte())
            If data Is Nothing Then
                Return
            End If
            Dim sh = New Structhelper(data)
            ack = sh.bytes()
            m_download_status = sh.dword(True)
            m_boot_style = sh.dword(True)
            soc_ok = sh.bytes()
        End Sub
    End Class

    Public Class sdcinfo
        Public m_sdmmc_info As UInteger
        Public m_sdmmc_ua_size As Long
        Public m_sdmmc_cid As Long()

        Public Sub New(Optional data As Byte() = Nothing)
            If data Is Nothing Then
                Return
            End If
            Dim sh = New structhelper2(data)
            m_sdmmc_info = sh.dword(True)
            m_sdmmc_ua_size = sh.qword(True)
            m_sdmmc_cid = sh.qwords(2, True)
        End Sub

        Public Overrides Function ToString() As String
            Console.WriteLine($"m_sdmmc_info = 0x{m_sdmmc_info:X}")
            Console.WriteLine($"m_sdmmc_ua_size = 0x{m_sdmmc_ua_size:X}")
            Dim cid = BitConverter.GetBytes(m_sdmmc_cid(0)).Concat(BitConverter.GetBytes(m_sdmmc_cid(1))).ToArray()
            Console.WriteLine($"m_sdmmc_cid = {BitConverter.ToString(cid).Replace("-", "")}")
            Return cid.BytesToString()
        End Function
    End Class

    Public Class configinfo
        Public m_int_sram_ret As UInteger
        Public m_int_sram_size As UInteger
        Public m_ext_ram_ret As UInteger
        Public m_ext_ram_type As Byte()
        Public m_ext_ram_chip_select As Byte()
        Public m_ext_ram_size As Long
        Public randomid As Long()

        Public Sub New(data As Byte())
            If data Is Nothing Then
                Return
            End If
            Dim sh = New structhelper2(data)
            m_int_sram_ret = sh.dword(True)
            m_int_sram_size = sh.dword(True)
            m_ext_ram_ret = sh.dword(True)
            m_ext_ram_type = sh.bytes()
            m_ext_ram_chip_select = sh.bytes()
            m_ext_ram_size = sh.qword(True)
            randomid = sh.qwords(2, True)
        End Sub
        Public Overrides Function ToString() As String
            Dim res = $"m_int_sram_ret = 0x{m_int_sram_ret:X}
"
            res += $"m_int_sram_size = 0x{m_int_sram_size:X}
"
            res += $"m_ext_ram_ret = 0x{m_ext_ram_ret:X}
"
            res += $"m_ext_ram_type = 0x{m_ext_ram_type.BytesToString()}
"
            res += $"m_ext_ram_chip_select = 0x{m_ext_ram_chip_select.BytesToString()}
"
            res += $"m_ext_ram_size = 0x{m_ext_ram_size:X}
"
            res += $"randomid = 0x{randomid(0):X}{randomid(1):X}
"
            Return res
        End Function
    End Class

    Public Class nandinfo64
        Public m_nand_info As UInteger
        Public m_nand_chip_select As Byte()
        Public m_nand_flash_id As UShort
        Public m_nand_flash_size As Long
        Public m_nand_flash_id_count As UShort
        Public Property info2 As nandinfo2

        Public Sub New(Optional data As Byte() = Nothing)
            If data Is Nothing Then
                Return
            End If
            Dim sh = New Structhelper(data)
            m_nand_info = sh.dword(True)
            m_nand_chip_select = sh.bytes()
            m_nand_flash_id = sh.shorts(True)
            m_nand_flash_size = sh.qword(True)
            m_nand_flash_id_count = sh.shorts(True)
            info2 = Nothing
        End Sub

        Public Overrides Function ToString() As String
            Dim res = $"m_nand_info = 0x{m_nand_info:X}
"
            res += $"m_nand_chip_select = 0x{m_nand_chip_select:X}
"
            res += $"m_nand_flash_id = 0x{m_nand_flash_id:X}
"
            res += $"m_nand_flash_size = 0x{m_nand_flash_size:X}
"
            res += $"m_nand_flash_id_count = 0x{m_nand_flash_id_count:X}
"
            Return res
        End Function
    End Class

    Public Class nandinfo2
        Public m_nand_pagesize As UShort
        Public m_nand_sparesize As UShort
        Public m_nand_pages_per_block As UShort
        Public m_nand_io_interface As Byte()
        Public m_nand_addr_cycle As Byte()
        Public m_nand_bmt_exist As Byte()

        Public Sub New(Optional data As Byte() = Nothing)
            If data Is Nothing Then
                Return
            End If
            Dim sh = New Structhelper(data)
            m_nand_pagesize = sh.shorts(True)
            m_nand_sparesize = sh.shorts(True)
            m_nand_pages_per_block = sh.shorts(True)
            m_nand_io_interface = sh.bytes()
            m_nand_addr_cycle = sh.bytes()
            m_nand_bmt_exist = sh.bytes()
        End Sub

        Public Overrides Function ToString() As String
            Dim res = $"m_nand_pagesize = 0x{m_nand_pagesize:X}
"
            res += $"m_nand_sparesize = 0x{m_nand_sparesize:X}
"
            res += $"m_nand_pages_per_block = 0x{m_nand_pages_per_block:X}
"
            res += $"m_nand_io_interface = 0x{m_nand_io_interface:X}
"
            res += $"m_nand_addr_cycle = 0x{m_nand_addr_cycle:X}
"
            res += $"m_nand_bmt_exist = 0x{m_nand_bmt_exist:X}
"
            Return res
        End Function
    End Class

    Public Class emmcinfo
        Public daconfig As daconfig
        Public m_emmc_ret As UInteger
        Public m_emmc_boot1_size As Long
        Public m_emmc_boot2_size As Long
        Public m_emmc_rpmb_size As Long
        Public m_emmc_gp_size As Long()
        Public m_emmc_ua_size As Long
        Public m_emmc_cid As Long()
        Public m_emmc_fwver As Byte()
        Public Sub New(data As Byte(), daconfig As daconfig)
            Me.daconfig = daconfig
            If data Is Nothing Then
                Return
            End If
            Dim sh = New structhelper2(data)
            m_emmc_ret = sh.dword(True)
            m_emmc_boot1_size = sh.qword(True)
            m_emmc_boot2_size = sh.qword(True)
            m_emmc_rpmb_size = sh.qword(True)
            m_emmc_gp_size = sh.qwords(4, True)
            m_emmc_ua_size = sh.qword(True)
            m_emmc_cid = sh.qwords(2, True)
            m_emmc_fwver = sh.bytes(8)
#Region "emmc_info"
            daconfig.flashtype = "emmmc"
            daconfig.boot1size = m_emmc_boot1_size
            daconfig.boot2size = m_emmc_boot2_size
            daconfig.rpmbsize = m_emmc_rpmb_size
            daconfig.flashsize = m_emmc_ua_size
#End Region
        End Sub
        Public Overrides Function ToString() As String
            Dim res = $"m_emmc_ret = 0x{m_emmc_ret:X}
"
            res += $"m_emmc_boot1_size = 0x{m_emmc_boot1_size:X}
"
            res += $"m_emmc_boot2_size = 0x{m_emmc_boot2_size:X}
"
            res += $"m_emmc_rpmb_size = 0x{m_emmc_rpmb_size:X}
"
            res += $"m_emmc_gp_size[0] = 0x{m_emmc_gp_size(0):X}
"
            res += $"m_emmc_gp_size[1] = 0x{m_emmc_gp_size(1):X}
"
            res += $"m_emmc_gp_size[2] = 0x{m_emmc_gp_size(2):X}
"
            res += $"m_emmc_gp_size[3] = 0x{m_emmc_gp_size(3):X}
"
            res += $"m_emmc_ua_size = 0x{m_emmc_ua_size:X}
"
            Dim cid = BitConverter.GetBytes(m_emmc_cid(0)).Concat(BitConverter.GetBytes(m_emmc_cid(1))).ToArray()
            res += $"m_emmc_cid = {BitConverter.ToString(cid).Replace("-", "")}
"
            res += $"m_emmc_fwver = {BitConverter.ToString(m_emmc_fwver).Replace("-", "")}
"

            Return res
        End Function
    End Class

    Public Class nandinfo32
        Public m_nand_info As UInteger
        Public m_nand_chip_select As Byte()
        Public m_nand_flash_id As UShort
        Public m_nand_flash_size As UInteger
        Public m_nand_flash_id_count As UShort
        Public info2 As nandinfo2

        Public Sub New(Optional data As Byte() = Nothing)
            If data Is Nothing Then
                Return
            End If
            Dim sh = New Structhelper(data)
            m_nand_info = sh.dword(True)
            m_nand_chip_select = sh.bytes()
            m_nand_flash_id = sh.shorts(True)
            m_nand_flash_size = sh.dword(True)
            m_nand_flash_id_count = sh.shorts(True)
            info2 = Nothing
        End Sub

        Public Overrides Function ToString() As String
            Dim res = $"m_nand_info = 0x{m_nand_info:X}
"
            res += $"m_nand_chip_select = 0x{m_nand_chip_select:X}
"
            res += $"m_nand_flash_id = 0x{m_nand_flash_id:X}
"
            res += $"m_nand_flash_size = 0x{m_nand_flash_size:X}
"
            res += $"m_nand_flash_id_count = 0x{m_nand_flash_id_count:X}
"
            Return res
        End Function
    End Class

    Public Class norinfo
        Public m_nor_ret As UInteger
        Public m_nor_chip_select As Byte()
        Public m_nor_flash_id As UShort
        Public m_nor_flash_size As UInteger
        Public m_nor_flash_dev_code As UShort()
        Public m_nor_flash_otp_status As UInteger
        Public m_nor_flash_otp_size As UInteger

        Public Sub New(Optional data As Byte() = Nothing)
            If data Is Nothing Then
                Return
            End If
            Dim sh = New structhelper2(data)
            m_nor_ret = sh.dword(True)
            m_nor_chip_select = sh.bytes(2)
            m_nor_flash_id = sh.shorts(True)
            m_nor_flash_size = sh.dword(True)
            m_nor_flash_dev_code = sh.ushorts(4, True)
            m_nor_flash_otp_status = sh.dword(True)
            m_nor_flash_otp_size = sh.dword(True)
        End Sub
        Public Overrides Function ToString() As String
            Dim res = $"m_nor_ret = {m_nor_ret:X}
"
            res += $"m_nor_chip_select = {BitConverter.ToString(m_nor_chip_select).Replace("-", "")}
"
            res += $"m_nor_flash_id = {m_nor_flash_id:X}
"
            res += $"m_nor_flash_size = {m_nor_flash_size:X}
"
            Dim val = BitConverter.GetBytes(m_nor_flash_dev_code(0)).Concat(BitConverter.GetBytes(m_nor_flash_dev_code(1))).Concat(BitConverter.GetBytes(m_nor_flash_dev_code(2))).Concat(BitConverter.GetBytes(m_nor_flash_dev_code(3))).ToArray()
            res += $"m_nor_flash_dev_code = {BitConverter.ToString(val).Replace("-", "")}
"
            res += $"m_nor_flash_otp_status = {m_nor_flash_otp_status:X}
"
            res += $"m_nor_flash_otp_size = {m_nor_flash_otp_size:X}
"
            res += $"m_sdmmc_cid = {BitConverter.ToString(val).Replace("-", "")}
"
            Return res
        End Function
    End Class

End Namespace

