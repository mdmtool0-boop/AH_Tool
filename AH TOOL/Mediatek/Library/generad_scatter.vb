Imports System.IO

Namespace AH_Tools.Mediatek.library
    Public Class generad_scatter
        Public UPDATE As New List(Of String) From {"system", "recovery", "vbmeta_system", "vbmeta_vendor", "md1img", "spmfw", "efuse", "prism", "optics", "scp1", "scp2", "sspm_1", "sspm_2", "lk", "lk2", "boot", "dtbo", "param", "up_param", "vendor", "exaid", "logo", "odm", "secro", "omr", "tee1", "odmdtbo", "cust", "tee2", "tzar", "super", "vbmeta", "cache", "userdata"}
        Public part_RESERVED As New List(Of String) From {"otp", "flashinfo", "sgpt"}
        Public part_PROTECTED As New List(Of String) From {"persist", "persistent", "proinfo", "nvcfg", "protect1", "persistbak", "protect2", "efs", "sec_efs", "steady", "btd", "bota", "rsv1", "spu", "opporeserve1", "opporeserve2", "opporeserve3", "oppo_custom"}
        Public part_INVISIBLE As New List(Of String) From {"gz1", "gz2", "boot_para", "para", "misc", "expdb", "frp", "nvdata", "md_udc", "gsort", "minidump", "ffu", "metadata", "seccfg", "sec1", "sec2", "keyrefuge", "keydata", "pad", "devinfo", "product", "oemkeystore", "keystore", "box", "systeminfo", "sutinfo", "cda", "deviceinfo", "elabel"}
        Public part_BINREGION As New List(Of String) From {"nvram"}
        Public Function scatter_xml(ByVal cpu As String, ByVal storage As String, ByVal filepath As String) As Boolean
            Dim line = String.Format("<?xml version=""1.0"" encoding=""utf-8""?>" & vbLf)
            line &= String.Format("<root>" & vbLf)
            line &= String.Format("  <general name=""MTK_PLATFORM_CFG"">" & vbLf)
            line &= String.Format("    <config_version name=""V2.2.0"">" & vbLf)
            line &= String.Format("      <platform>{0}</platform>" & vbLf, cpu)
            line &= String.Format("      <project>AH_Tools</project>" & vbLf)
            line &= String.Format("      <storage>{0}</storage>" & vbLf, storage)
            line &= String.Format("      <boot_channel>MSDC_0</boot_channel>" & vbLf)
            line &= String.Format("      <block_size>0x20000</block_size>" & vbLf)
            line &= String.Format("    </config_version>" & vbLf)
            line &= String.Format("  </general>" & vbLf)
            File.WriteAllText(filepath, line)
            Return True

        End Function
        Public Function scatter_txt(ByVal cpu As String, ByVal storage As String, ByVal filepath As String) As Boolean
            Dim streamline = String.Format("############################################################################################################" & vbLf)
            streamline &= String.Format("#" & vbLf)
            streamline &= String.Format("#  General Setting" & vbLf)
            streamline &= String.Format("#" & vbLf)
            streamline &= String.Format("############################################################################################################" & vbLf)
            streamline &= String.Format("- general: MTK_PLATFORM_CFG" & vbLf)
            streamline &= String.Format("  info:" & vbLf)
            streamline &= String.Format("    - config_version: V1.1.2" & vbLf)
            streamline &= String.Format("      platform: {0}" & vbLf, cpu)
            streamline &= String.Format("      project: AH_Tools" & vbLf)
            streamline &= String.Format("      storage: {0}" & vbLf, storage)
            streamline &= String.Format("      boot_channel: MSDC_0" & vbLf)
            streamline &= String.Format("      block_size: 0x20000" & vbLf)
            streamline &= String.Format("############################################################################################################" & vbLf)
            streamline &= String.Format("#" & vbLf)
            streamline &= String.Format("#  Layout Setting" & vbLf)
            streamline &= String.Format("#" & vbLf)
            streamline &= String.Format("############################################################################################################" & vbLf & vbLf)
            File.WriteAllText(filepath, streamline)
            Return True
        End Function
        Public Function preloader_txt(ByVal storage As String, ByVal sys As String, ByVal partition As String, ByVal filename As String, ByVal boot As Integer, ByVal filepath As String) As Boolean
            Dim streamline = String.Format("- partition_index: SYS{0}" & vbLf, sys)
            streamline &= String.Format("  partition_name: {0}" & vbLf, partition)
            streamline &= String.Format("  file_name: {0}" & vbLf, filename)
            streamline &= String.Format("  is_download: true" & vbLf)
            streamline &= String.Format("  type: SV5_BL_BIN" & vbLf)
            streamline &= String.Format("  linear_start_addr: 0x0" & vbLf)
            streamline &= String.Format("  physical_start_addr: 0x0" & vbLf)
            streamline &= String.Format("  partition_size: 0x{0:x}" & vbLf, boot)
            If storage = "EMMC" Then
                streamline &= String.Format("  region: EMMC_BOOT1_BOOT2" & vbLf)
                streamline &= String.Format("  storage: HW_STORAGE_{0}" & vbLf, storage)
            ElseIf storage = "UFS" Then
                streamline &= String.Format("  region: UFS_LU0_LU1" & vbLf)
                streamline &= String.Format("  storage: HW_STORAGE_{0}" & vbLf, storage)
            End If
            streamline &= String.Format("  boundary_check: true" & vbLf)
            streamline &= String.Format("  is_reserved: false" & vbLf)
            streamline &= String.Format("  operation_type: BOOTLOADERS" & vbLf)
            streamline &= String.Format("  is_upgradable: true" & vbLf)
            streamline &= String.Format("  empty_boot_needed: false" & vbLf)
            streamline &= String.Format("  combo_partsize_check: false" & vbLf)
            streamline &= String.Format("  reserve: 0x00" & vbLf & vbLf)
            File.AppendAllText(filepath, streamline)
            Return True
        End Function
        Public Function preloader_xml(ByVal storage As String, ByVal sys As String, ByVal partition As String, ByVal file_name As String, ByVal boot As Integer, ByVal filepath As String) As Boolean
            Dim streamline = String.Format("  <partition_index name=""SYS{0}"">" & vbLf, sys)
            streamline &= String.Format("    <partition_name>{0}</partition_name>" & vbLf, partition)
            streamline &= String.Format("    <file_name>{0}</file_name>" & vbLf, file_name)
            streamline &= String.Format("    <is_download>true</is_download>" & vbLf)
            streamline &= String.Format("    <type>SV5_BL_BIN</type>" & vbLf)
            streamline &= String.Format("    <linear_start_addr>0x0</linear_start_addr>" & vbLf)
            streamline &= String.Format("    <physical_start_addr>0x0</physical_start_addr>" & vbLf)
            streamline &= String.Format("    <partition_size>0x{0:x}</partition_size>" & vbLf, boot \ &H80)
            If storage = "EMMC" Then
                streamline &= String.Format("    <region>EMMC_BOOT1_BOOT2</region>" & vbLf)
                streamline &= String.Format("    <storage>HW_STORAGE_{0}</storage>" & vbLf, storage)
            ElseIf storage = "UFS" Then
                streamline &= String.Format("    <region>UFS_LU0_LU1</region>" & vbLf)
                streamline &= String.Format("    <storage>HW_STORAGE_{0}</storage>" & vbLf, storage)
            End If
            streamline &= String.Format("    <boundary_check>true</boundary_check>" & vbLf)
            streamline &= String.Format("    <is_reserved>false</is_reserved>" & vbLf)
            streamline &= String.Format("    <operation_type>BOOTLOADERS</operation_type>" & vbLf)
            streamline &= String.Format("    <is_upgradable>true</is_upgradable>" & vbLf)
            streamline &= String.Format("    <empty_boot_needed>false</empty_boot_needed>" & vbLf)
            streamline &= String.Format("    <combo_partsize_check>false</combo_partsize_check>" & vbLf)
            streamline &= String.Format("    <reserve>0x00</reserve>" & vbLf)
            streamline &= String.Format("  </partition_index>" & vbLf)
            File.AppendAllText(filepath, streamline)
            Return True
        End Function
        Public Function gpt_txt(ByVal storage As String, ByVal sys As String, ByVal filename As String, ByVal file_name As String, ByVal boot As Integer, ByVal filepath As String) As Boolean
            Dim streamline = String.Format("- partition_index: SYS{0}" & vbLf, sys)
            streamline &= String.Format("  partition_name: {0}" & vbLf, filename)
            streamline &= String.Format("  file_name: {0}" & vbLf, file_name)
            streamline &= String.Format("  is_download: false" & vbLf)
            streamline &= String.Format("  type: NORMAL_ROM" & vbLf)
            streamline &= String.Format("  linear_start_addr: 0x0" & vbLf)
            streamline &= String.Format("  physical_start_addr: 0x0" & vbLf)
            streamline &= String.Format("  partition_size: 0x{0:x}" & vbLf, boot \ &H80)
            If storage = "EMMC" Then
                streamline &= String.Format("  region: EMMC_USER" & vbLf)
                streamline &= String.Format("  storage: HW_STORAGE_{0}" & vbLf, storage)
            ElseIf storage = "UFS" Then
                streamline &= String.Format("  region: UFS_LU2" & vbLf)
                streamline &= String.Format("  storage: HW_STORAGE_{0}" & vbLf, storage)
            End If
            streamline &= String.Format("  boundary_check: true" & vbLf)
            streamline &= String.Format("  is_reserved: false" & vbLf)
            streamline &= String.Format("  operation_type: INVISIBLE" & vbLf)
            streamline &= String.Format("  is_upgradable: false" & vbLf)
            streamline &= String.Format("  empty_boot_needed: false" & vbLf)
            streamline &= String.Format("  combo_partsize_check: false" & vbLf)
            streamline &= String.Format("  reserve: 0x00" & vbLf & vbLf)
            File.AppendAllText(filepath, streamline)
            Return True
        End Function
        Public Function gpt_xml(ByVal storage As String, ByVal sys As String, ByVal partition As String, ByVal file_name As String, ByVal boot As Integer, ByVal filepath As String) As Boolean
            Dim streamline = String.Format("  <partition_index name=""SYS{0}"">" & vbLf, sys)
            streamline &= String.Format("    <partition_name>{0}</partition_name>" & vbLf, partition)
            streamline &= String.Format("    <file_name>{0}</file_name>" & vbLf, file_name)
            streamline &= String.Format("    <is_download>false</is_download>" & vbLf)
            streamline &= String.Format("    <type>NORMAL_ROM</type>" & vbLf)
            streamline &= String.Format("    <linear_start_addr>0x0</linear_start_addr>" & vbLf)
            streamline &= String.Format("    <physical_start_addr>0x0</physical_start_addr>" & vbLf)
            streamline &= String.Format("    <partition_size>0x{0:x}</partition_size>" & vbLf, boot)
            If storage = "EMMC" Then
                streamline &= String.Format("    <region>EMMC_USER</region>" & vbLf)
                streamline &= String.Format("    <storage>HW_STORAGE_{0}</storage>" & vbLf, storage)
            ElseIf storage = "UFS" Then
                streamline &= String.Format("    <region>UFS_LU2</region>" & vbLf)
                streamline &= String.Format("    <storage>HW_STORAGE_{0}</storage>" & vbLf, storage)
            End If
            streamline &= String.Format("    <boundary_check>true</boundary_check>" & vbLf)
            streamline &= String.Format("    <is_reserved>false</is_reserved>" & vbLf)
            streamline &= String.Format("    <operation_type>INVISIBLE</operation_type>" & vbLf)
            streamline &= String.Format("    <is_upgradable>false</is_upgradable>" & vbLf)
            streamline &= String.Format("    <empty_boot_needed>false</empty_boot_needed>" & vbLf)
            streamline &= String.Format("    <combo_partsize_check>false</combo_partsize_check>" & vbLf)
            streamline &= String.Format("    <reserve>0x00</reserve>" & vbLf)
            streamline &= String.Format("  </partition_index>" & vbLf)
            File.AppendAllText(filepath, streamline)
            Return True
        End Function
        Private Function partition_scatter(ByVal storage As String, ByVal sys As String, ByVal partition_name As String, ByVal file_name As String, ByVal is_download As String, ByVal start_addr As String, ByVal partition_size As String, ByVal operation_type As String, ByVal filepath As String) As Boolean
            Dim streamline = String.Format("- partition_index: SYS{0}" & vbLf, sys)
            streamline &= String.Format("  partition_name: {0}" & vbLf, partition_name)
            streamline &= String.Format("  file_name: {0}" & vbLf, file_name)
            streamline &= String.Format("  is_download: {0}" & vbLf, is_download)
            streamline &= String.Format("  type: NORMAL_ROM" & vbLf)
            streamline &= String.Format("  linear_start_addr: {0}" & vbLf, start_addr)
            streamline &= String.Format("  physical_start_addr: {0}" & vbLf, start_addr)
            streamline &= String.Format("  partition_size: {0}" & vbLf, partition_size)
            If storage = "EMMC" Then
                streamline &= String.Format("  region: EMMC_BOOT2" & vbLf)
                streamline &= String.Format("  storage: HW_STORAGE_{0}" & vbLf, storage)
            ElseIf storage = "UFS" Then
                streamline &= String.Format("  region: UFS_LU2" & vbLf)
                streamline &= String.Format("  storage: HW_STORAGE_{0}" & vbLf, storage)
            End If


            streamline &= String.Format("  boundary_check: true" & vbLf)
            streamline &= String.Format("  is_reserved: false" & vbLf)
            streamline &= String.Format("  operation_type: {0}" & vbLf, operation_type)
            streamline &= String.Format("  is_upgradable: false" & vbLf)
            streamline &= String.Format("  empty_boot_needed: false" & vbLf)
            streamline &= String.Format("  combo_partsize_check: false" & vbLf)
            streamline &= String.Format("  reserve: 0x00" & vbLf & vbLf)
            File.AppendAllText(filepath, streamline)
            Return True
        End Function
        Private Function partition_xml(ByVal storage As String, ByVal sys As String, ByVal partition As String, ByVal file_name As String, ByVal is_download As String, ByVal start_addr As String, ByVal partition_size As String, ByVal operation_type As String, ByVal filepath As String) As Boolean
            Dim streamline = String.Format("  <partition_index name=""SYS{0}"">" & vbLf, sys)
            streamline &= String.Format("    <partition_name>{0}</partition_name>" & vbLf, partition)
            streamline &= String.Format("    <file_name>{0}</file_name>" & vbLf, file_name)
            streamline &= String.Format("    <is_download>{0}</is_download>" & vbLf, is_download)
            streamline &= String.Format("    <type>NORMAL_ROM</type>" & vbLf)
            streamline &= String.Format("    <linear_start_addr>{0}</linear_start_addr>" & vbLf, start_addr)
            streamline &= String.Format("    <physical_start_addr>{0}</physical_start_addr>" & vbLf, start_addr)
            streamline &= String.Format("    <partition_size>{0}</partition_size>" & vbLf, partition_size)
            If storage = "EMMC" Then
                streamline &= String.Format("    <region>EMMC_USER</region>" & vbLf)
                streamline &= String.Format("    <storage>HW_STORAGE_{0}</storage>" & vbLf, storage)
            ElseIf storage = "UFS" Then
                streamline &= String.Format("    <region>UFS_LU2</region>" & vbLf)
                streamline &= String.Format("    <storage>HW_STORAGE_{0}</storage>" & vbLf, storage)
            End If
            streamline &= String.Format("    <boundary_check>true</boundary_check>" & vbLf)
            streamline &= String.Format("    <is_reserved>false</is_reserved>" & vbLf)
            streamline &= String.Format("    <operation_type>{0}</operation_type>" & vbLf, operation_type)
            streamline &= String.Format("    <is_upgradable>false</is_upgradable>" & vbLf)
            streamline &= String.Format("    <empty_boot_needed>false</empty_boot_needed>" & vbLf)
            streamline &= String.Format("    <combo_partsize_check>false</combo_partsize_check>" & vbLf)
            streamline &= String.Format("    <reserve>0x00</reserve>" & vbLf)
            streamline &= String.Format("  </partition_index>" & vbLf)
            File.AppendAllText(filepath, streamline)
            Return True
        End Function
        Public Function get_partition_txt(ByVal storage As String, ByVal sys As String, ByVal partition_name As String, ByVal start_addr As String, ByVal partition_size As String, ByVal filepath As String) As Boolean
            Dim is_count As Boolean = False
            For i As Integer = 0 To UPDATE.Count() - 1
                If UPDATE(i) = partition_name Then
                    partition_scatter(storage, sys, UPDATE(i), UPDATE(i) & ".img", "true", start_addr, partition_size, "UPDATE", filepath)
                    is_count = True
                    Return is_count
                End If
            Next i
            For i As Integer = 0 To part_RESERVED.Count() - 1
                If part_RESERVED(i) = partition_name Then
                    partition_scatter(storage, sys, part_RESERVED(i), part_RESERVED(i) & ".img", "true", start_addr, partition_size, "RESERVED", filepath)
                    is_count = True
                    Return is_count
                End If
            Next i
            For i As Integer = 0 To part_PROTECTED.Count() - 1
                If part_PROTECTED(i) = partition_name Then
                    partition_scatter(storage, sys, part_PROTECTED(i), part_PROTECTED(i) & ".img", "true", start_addr, partition_size, "PROTECTED", filepath)
                    is_count = True
                    Return is_count
                End If
            Next i
            For i As Integer = 0 To part_INVISIBLE.Count() - 1
                If part_INVISIBLE(i) = partition_name Then
                    partition_scatter(storage, sys, part_INVISIBLE(i), part_INVISIBLE(i) & ".img", "true", start_addr, partition_size, "INVISIBLE", filepath)
                    is_count = True
                    Return is_count
                End If
            Next i
            For i As Integer = 0 To part_BINREGION.Count() - 1
                If part_BINREGION(i) = partition_name Then
                    partition_scatter(storage, sys, part_BINREGION(i), part_BINREGION(i) & ".img", "true", start_addr, partition_size, "BINREGION", filepath)
                    is_count = True
                    Return is_count
                End If
            Next i
            If Not is_count Then
                partition_scatter(storage, sys, partition_name, partition_name & ".img", "true", start_addr, partition_size, "INVISIBLE", filepath)
                is_count = True
            End If
            Return is_count
        End Function
        Public Function get_partition_xml(ByVal storage As String, ByVal sys As String, ByVal partition_name As String, ByVal start_addr As String, ByVal partition_size As String, ByVal filepath As String) As Boolean
            Dim is_count As Boolean = False
            For i As Integer = 0 To UPDATE.Count() - 1
                If UPDATE(i) = partition_name Then
                    partition_xml(storage, sys, UPDATE(i), UPDATE(i) & ".img", "true", start_addr, partition_size, "UPDATE", filepath)
                    is_count = True
                    Return is_count
                End If
            Next i
            For i As Integer = 0 To part_RESERVED.Count() - 1
                If part_RESERVED(i) = partition_name Then
                    partition_xml(storage, sys, part_RESERVED(i), part_RESERVED(i) & ".img", "true", start_addr, partition_size, "RESERVED", filepath)
                    is_count = True
                    Return is_count
                End If
            Next i
            For i As Integer = 0 To part_PROTECTED.Count() - 1
                If part_PROTECTED(i) = partition_name Then
                    partition_xml(storage, sys, part_PROTECTED(i), part_PROTECTED(i) & ".img", "true", start_addr, partition_size, "PROTECTED", filepath)
                    is_count = True
                    Return is_count
                End If
            Next i
            For i As Integer = 0 To part_INVISIBLE.Count() - 1
                If part_INVISIBLE(i) = partition_name Then
                    partition_xml(storage, sys, part_INVISIBLE(i), part_INVISIBLE(i) & ".img", "true", start_addr, partition_size, "INVISIBLE", filepath)
                    is_count = True
                    Return is_count
                End If
            Next i
            For i As Integer = 0 To part_BINREGION.Count() - 1
                If part_BINREGION(i) = partition_name Then
                    partition_xml(storage, sys, part_BINREGION(i), part_BINREGION(i) & ".img", "true", start_addr, partition_size, "BINREGION", filepath)
                    is_count = True
                    Return is_count
                End If
            Next i
            If Not is_count Then
                partition_xml(storage, sys, partition_name, partition_name & ".img", "true", start_addr, partition_size, "INVISIBLE", filepath)
                is_count = True
            End If
            Return is_count
        End Function
    End Class
End Namespace
