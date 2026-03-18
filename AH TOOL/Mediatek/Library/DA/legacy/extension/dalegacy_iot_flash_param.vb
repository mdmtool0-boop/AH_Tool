Imports adblib

Namespace AH_Tools.Mediatek.library.DA.dalegacy
    Public Class ConfigInfoIoT
        Public m_int_sram_ret As UInteger
        Public m_int_sram_size As UInteger
        Public m_ext_ram_ret As UInteger
        Public m_ext_ram_type As Byte()
        Public m_ext_ram_chip_select As Byte()
        Public m_ext_ram_size As UInteger
        Public sf_candidate As Byte()

        Public Sub New(data As Byte())
            Dim sh As Structhelper = New Structhelper(data)
            m_int_sram_ret = sh.dword(True)
            m_int_sram_size = sh.dword(True)
            m_ext_ram_ret = sh.dword(True)
            m_ext_ram_type = sh.bytes()
            m_ext_ram_chip_select = sh.bytes()
            m_ext_ram_size = sh.dword(True)
            sf_candidate = sh.bytes(12)
        End Sub

        Public Overrides Function ToString() As String
            Dim res = $"m_int_sram_ret = 0x{m_int_sram_ret:X}
"
            res += $"m_int_sram_size = 0x{m_int_sram_size:X}
"
            res += $"m_ext_ram_ret = 0x{m_ext_ram_ret:X}
"
            res += $"m_ext_ram_type = 0x{BitConverter.ToUInt32(m_ext_ram_type, 0):X}
"
            res += $"m_ext_ram_chip_select = 0x{BitConverter.ToUInt32(m_ext_ram_chip_select, 0):X}
"
            res += $"m_ext_ram_size = {m_ext_ram_size:X}
"
            res += $"sf_candidate = {sf_candidate.BytesToString()}
"
            Return res.ToString()
        End Function
    End Class

    Public Class EmmcInfoIoT
        Public m_emmc_ret As UInteger?
        Public m_emmc_manufacturer_id As Byte()
        Public m_emmc_product_name As Byte()
        Public m_emmc_partitioned As Byte()
        Public m_emmc_boot1_size As UInteger?
        Public m_emmc_boot2_size As UInteger?
        Public m_emmc_rpmb_size As UInteger?
        Public m_emmc_gp_size As UInteger()
        Public m_emmc_ua_size As UInteger?

        Public Sub New(Optional data As Byte() = Nothing)
            If data Is Nothing Then Return
            Dim sh As Structhelper = New Structhelper(data)
            m_emmc_ret = sh.dword(True)
            m_emmc_manufacturer_id = sh.bytes()
            m_emmc_product_name = sh.bytes(6)
            m_emmc_partitioned = sh.bytes()
            m_emmc_boot1_size = sh.dword(True)
            m_emmc_boot2_size = sh.dword(True)
            m_emmc_rpmb_size = sh.dword(True)
            m_emmc_gp_size = sh.dwords(4, True)
            m_emmc_ua_size = sh.dword(True)
        End Sub

        Public Overrides Function ToString() As String
            Dim res = $"m_emmc_ret = {m_emmc_ret:X}
"
            res += $"m_emmc_manufacturer_id = {m_emmc_manufacturer_id.BytesToString()}
"
            res += $"m_emmc_product_name = {m_emmc_product_name.BytesToString()}
"
            res += $"m_emmc_partitioned = {m_emmc_partitioned.BytesToString()}
"
            res += $"m_emmc_boot1_size = {m_emmc_boot1_size:X}
"
            res += $"m_emmc_boot2_size = {m_emmc_boot2_size:X}
"
            res += $"m_emmc_rpmb_size = {m_emmc_rpmb_size:X}
"
            For i = 0 To m_emmc_gp_size.Length - 1
                res += $"m_emmc_gp_size[{i}] = {m_emmc_gp_size(i):X}
"
            Next
            res += $"m_emmc_ua_size = {m_emmc_ua_size:X}
"
            Return res
        End Function
    End Class

    Public Class nandinfo_iot
        Public m_nand_info As UInteger
        Public m_nand_chip_select As Byte()
        Public m_nand_flash_id As UShort
        Public m_nand_flash_size As UInteger
        Public m_nand_flash_id_count As UShort
        Public m_nand_flash_dev_code As UShort()
        Public m_nand_flash_dev_code_part2 As UShort()
        Public m_nand_pagesize As UShort
        Public m_nand_sparesize As UShort
        Public m_nand_pages_per_block As UShort
        Public m_nand_io_interface As Byte()
        Public m_nand_addr_cycle As Byte()
        Public info2 As nandinfo2

        Public Sub New(Optional data As Byte() = Nothing)
            If data Is Nothing Then
                Return
            End If
            Dim sh = New structhelper2(data)
            m_nand_info = sh.dword(True)
            m_nand_chip_select = sh.bytes()
            m_nand_flash_id = sh.shorts(True)
            m_nand_flash_size = sh.dword(True)
            m_nand_flash_dev_code = sh.ushorts(4, True)
            m_nand_flash_dev_code_part2 = sh.ushorts(4, True)
            m_nand_pagesize = sh.shorts()
            m_nand_sparesize = sh.shorts()
            m_nand_pages_per_block = sh.shorts()
            m_nand_io_interface = sh.bytes()
            m_nand_addr_cycle = sh.bytes()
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
            Dim val = BitConverter.GetBytes(m_nand_flash_dev_code(0)).Concat(BitConverter.GetBytes(m_nand_flash_dev_code(1))).Concat(BitConverter.GetBytes(m_nand_flash_dev_code(2))).Concat(BitConverter.GetBytes(m_nand_flash_dev_code(3))).ToArray()
            res += $"m_nand_flash_dev_code = {BitConverter.ToString(val).Replace("-", "")}
"
            val = BitConverter.GetBytes(m_nand_flash_dev_code_part2(0)).Concat(BitConverter.GetBytes(m_nand_flash_dev_code_part2(1))).Concat(BitConverter.GetBytes(m_nand_flash_dev_code_part2(2))).Concat(BitConverter.GetBytes(m_nand_flash_dev_code_part2(3))).ToArray()
            res += $"m_nand_flash_dev_code_part2 = {BitConverter.ToString(val).Replace("-", "")}
"
            res += $"m_nand_pagesize = 0x{m_nand_pagesize:X}
"
            res += $"m_nand_sparesize = 0x{m_nand_sparesize:X}
"
            res += $"m_nand_pages_per_block = 0x{m_nand_pages_per_block:X}
"
            res += $"m_nand_io_interface = 0x{m_nand_io_interface:X}
"
            res += $"m_nand_addr_cycle = 0x{m_nand_addr_cycle:X}
"
            Return res
        End Function
    End Class

    Public Class NorInfoIoT
        Public m_nor_ret As UInteger
        Public m_nor_chip_select As Byte()
        Public m_nor_flash_id As UShort
        Public m_nor_flash_size As UInteger
        Public m_nor_flash_size_die1 As UInteger
        Public m_nor_flash_dev_code As UShort()
        Public m_nor_flash_otp_status As UInteger
        Public m_nor_flash_otp_size As UInteger
        Public m_nor_flash_id_die2 As UShort
        Public m_nor_flash_size_die2 As UInteger
        Public m_nor_flash_dev_code_die2 As UShort()
        Public m_nor_flash_otp_status_die2 As UInteger
        Public m_nor_flash_otp_size_die2 As UInteger

        Public Sub New(Optional data As Byte() = Nothing)
            If data Is Nothing Then Return
            Dim sh As structhelper2 = New structhelper2(data)
            m_nor_ret = sh.dword(True)
            m_nor_chip_select = sh.bytes(2)
            m_nor_flash_id = sh.shorts(True)
            m_nor_flash_size = sh.dword(True)
            m_nor_flash_size_die1 = sh.dword(True)
            m_nor_flash_dev_code = sh.ushorts(4, True)
            m_nor_flash_otp_status = sh.dword(True)
            m_nor_flash_otp_size = sh.dword(True)
            m_nor_flash_id_die2 = sh.shorts(True)
            m_nor_flash_size_die2 = sh.dword(True)
            m_nor_flash_dev_code_die2 = sh.ushorts(4, True)
            m_nor_flash_otp_status_die2 = sh.dword(True)
            m_nor_flash_otp_size_die2 = sh.dword(True)
        End Sub

        Public Overrides Function ToString() As String
            Dim res = $"m_nor_ret = {m_nor_ret:X}
"
            res += $"m_nor_chip_select = {m_nor_chip_select.BytesToString()}
"
            res += $"m_nor_flash_id = {m_nor_flash_id:X}
"
            res += $"m_nor_flash_size = {m_nor_flash_size:X}
"
            Dim val = BitConverter.GetBytes(m_nor_flash_dev_code(0)).Concat(BitConverter.GetBytes(m_nor_flash_dev_code(1))).Concat(BitConverter.GetBytes(m_nor_flash_dev_code(2))).Concat(BitConverter.GetBytes(m_nor_flash_dev_code(3))).ToArray()
            res += $"m_nor_flash_dev_code = {val.BytesToString()}
"
            res += $"m_nor_flash_otp_status = {m_nor_flash_otp_status:X}
"
            res += $"m_nor_flash_otp_size = {m_nor_flash_otp_size:X}
"
            res += $"m_nor_flash_id_die2 = {m_nor_flash_id_die2:X}
"
            res += $"m_nor_flash_size_die2 = {m_nor_flash_size_die2:X}
"
            val = BitConverter.GetBytes(m_nor_flash_dev_code_die2(0)).Concat(BitConverter.GetBytes(m_nor_flash_dev_code_die2(1))).Concat(BitConverter.GetBytes(m_nor_flash_dev_code_die2(2))).Concat(BitConverter.GetBytes(m_nor_flash_dev_code_die2(3))).ToArray()
            res += $"m_nor_flash_dev_code_die2 = {val.BytesToString()}
"
            res += $"m_nor_flash_otp_status_die2 = {m_nor_flash_otp_status_die2:X}
"
            res += $"m_nor_flash_otp_size_die2 = {m_nor_flash_otp_size_die2:X}
"
            Return res
        End Function
    End Class

End Namespace
