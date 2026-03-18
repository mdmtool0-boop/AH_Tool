Namespace AH_Tools.Mediatek.library.DA.xml
	Public Class XMLCmd
		Private mtk As mtk_class
		Public Sub New(ByVal mtk As mtk_class)
			Me.mtk = mtk
		End Sub
		' INSTANT VB NOTE: The parameter cmd was renamed since Visual Basic will not allow parameters with the same case-insensitive name as their enclosing function or property:
		Public Function cmd(ByVal cmd_Conflict As String, Optional ByVal content As Dictionary(Of String, List(Of String)) = Nothing, Optional ByVal version As String = "1.0") As String
			Dim xmlcmd As String = $"<?xml version=""1.0"" encoding=""utf-8""?><da><version>{version}</version><command>CMD:{cmd_Conflict}</command>"
			If content IsNot Nothing Then
				For Each item In content
					xmlcmd &= $"<{item.Key}>"
					For Each subitem In item.Value
						xmlcmd &= subitem
					Next subitem
					xmlcmd &= $"</{item.Key}>"
				Next item
			End If
			xmlcmd &= "</da>"
			Return xmlcmd
		End Function

		Public Function cmd_set_runtime_parameter(Optional ByVal checksum_level As String = "NONE", Optional ByVal battery_exist As String = "AUTO-DETECT", Optional ByVal da_log_level As String = "INFO", Optional ByVal log_channel As String = "UART", Optional ByVal system_os As String = "WINDOWS", Optional ByVal version As String = "1.1", Optional ByVal initialize_dram As Boolean = True, Optional ByVal usb As String = "HIGH-SPEED") As String
			Dim dram As String = If(initialize_dram, "YES", "NO")
			Dim content = New Dictionary(Of String, List(Of String))() _
				From {
					{
						"arg", New List(Of String) From {$"<checksum_level>{checksum_level}</checksum_level>", $"<battery_exist>{battery_exist}</battery_exist>", $"<da_log_level>{da_log_level}</da_log_level>", $"<log_channel>{log_channel}</log_channel>", $"<system_os>{system_os}</system_os>", $"<usb_speed>{usb}</usb_speed>"}
					},
					{
						"adv", New List(Of String) From {$"<initialize_dram>{dram}</initialize_dram>"}
					}
				}
			Return cmd("SET-RUNTIME-PARAMETER", content, version)
		End Function

		Public Function cmd_boot_to(Optional ByVal at_addr As Long = &H40000000, Optional ByVal jmp_addr As Long = &H40000000, Optional ByVal host_offset As Long = &HE362AB4, Optional ByVal length As Integer = &H6ECF0) As String
			Dim content = New Dictionary(Of String, List(Of String))() _
				From {
					{
						"arg", New List(Of String) From {$"<at_address>0x{at_addr:x}</at_address>", $"<jmp_address>0x{jmp_addr:x}</jmp_address>", $"<source_file>MEM://0x{host_offset:x}:0x{length:x}</source_file>"}
					}
				}
			Return cmd("BOOT-TO", content)
		End Function
		Public Function cmd_host_supported_command(Optional ByVal host As String = "CMD:DOWNLOAD-FILE^1@CMD:FILE-SYS-OPERATION^1@CMD:PROGRESS-REPORT^1@CMD:UPLOAD-FILE^1@") As String
			Dim content = New Dictionary(Of String, List(Of String))() _
				From {
					{
						"arg", New List(Of String) From {$"<host_capability>{host}</host_capability>"}
					}
				}
			Return cmd("HOST-SUPPORTED-COMMANDS", content)
		End Function
		Public Function cmd_set_host_info(Optional ByVal host As String = "") As String
			If host = "" Then
				host = DateTime.Now.ToString("yyyyMMddTHHmmss")
			End If
			Dim content = New Dictionary(Of String, List(Of String))() _
				From {
					{
						"arg", New List(Of String) From {$"<info>{host}</info>"}
					}
				}
			Return cmd("SET-HOST-INFO", content)

		End Function
		Public Function cmd_notify_init_hw() As String
			Dim content = New Dictionary(Of String, List(Of String))() From {
				{"arg", New List(Of String)}
			}
			Return cmd("NOTIFY-INIT-HW", content)
		End Function

		Public Function cmd_get_dev_info(Optional ByVal mem_offset As Long = &H8000000, Optional ByVal length As Long = &H200000) As String
			Dim content = New Dictionary(Of String, List(Of String)) _
				From {
					{
						"arg", New List(Of String) From {$"<target_file>MEM://0x{mem_offset:x}:0x{length:x}</target_file>"}
					}
				}
			Return cmd("SECURITY-GET-DEV-FW-INFO", content)
		End Function
		Public Function cmd_security_set_flash_policy(Optional ByVal host_mem_offset As Long = &H8000000, Optional ByVal length As Long = &H100000) As String
			Dim content = New Dictionary(Of String, List(Of String)) _
				From {
					{
						"arg", New List(Of String) From {$"<source_file>MEM://0x{host_mem_offset:x}:0x{length:x}</source_file>"}
					}
				}
			Return cmd("SECURITY-SET-FLASH-POLICY", content)
		End Function
		Public Function cmd_can_higher_usb_speed(Optional ByVal host_mem_offset As Long = &H14EF5A8, Optional ByVal length As Integer = &H40) As String
			Dim content = New Dictionary(Of String, List(Of String))() _
				From {
					{
						"arg", New List(Of String) From {$"<target_file>MEM://0x{host_mem_offset:x}:0x{length:x}</target_file>"}
					}
				}
			Return cmd("CAN-HIGHER-USB-SPEED", content)
		End Function
		Public Function cmd_get_sys_property(Optional ByVal key As String = "DA.SLA", Optional ByVal host_mem_offset As Long = &HE295020, Optional ByVal length As Long = &H200000) As String
			Dim content = New Dictionary(Of String, List(Of String))() _
				From {
					{
						"arg", New List(Of String) From {$"<key>{key}</key>", $"<target_file>MEM://0x{host_mem_offset:x}:0x{length:x}</target_file>"}
					}
				}
			Return cmd("GET-SYS-PROPERTY", content)
		End Function
		Public Function cmd_get_hw_info(Optional ByVal host_mem_offset As Long = &H69AC020, Optional ByVal length As Long = &H200000) As String
			Dim content = New Dictionary(Of String, List(Of String))() _
				From {
					{
						"arg", New List(Of String) From {$"<target_file>MEM://0x{host_mem_offset:x}:0x{length:x}</target_file>"}
					}
				}
			Return cmd("GET-HW-INFO", content)
		End Function
		Public Function cmd_emmc_control(Optional ByVal [function] As String = "GET-RPMB-STATUS", Optional ByVal mem_offset As Long = &H6BBF020, Optional ByVal mem_length As Long = &H200000) As String
			Dim content = New Dictionary(Of String, List(Of String))() _
				From {
					{
						"arg", New List(Of String) From {$"<function>{[function]}</function>", $"<target_file>MEM://0x{mem_offset:x}:0x{mem_length:x}</target_file>"}
					}
				}
			Return cmd("EMMC-CONTROL", content)
		End Function
		Public Function cmd_read_flash(Optional ByVal partition As String = "EMMC-USER", Optional ByVal offset As Long = 0, Optional ByVal length As Long = &H100000) As String
			Dim content = New Dictionary(Of String, List(Of String))() _
				From {
					{
						"arg", New List(Of String) From {$"<partition>{partition}</partition>", $"<offset>0x{offset:x}</offset>", $"<length>0x{length:x}</length>", "<target_file>ROM_0</target_file>"}
					}
				}
			Return cmd("READ-FLASH", content)
		End Function
		Public Function cmd_write_partition(Optional ByVal partition As String = "SOS") As String
			Dim content = New Dictionary(Of String, List(Of String))() _
				From {
					{
						"arg", New List(Of String) From {$"<partition>{partition}</partition>", $"<source_file>C:\test.bin</source_file>"}
					}
				}
			Return cmd("WRITE-PARTITION", content)
		End Function
		Public Function cmd_reboot(Optional ByVal disconnect As Boolean = False) As String
			Dim action As String = If(disconnect, "DISCONNECT", "IMMEDIATE")
			Dim content = New Dictionary(Of String, List(Of String))() _
				From {
					{
						"arg", New List(Of String) From {$"<action>{action}</action>"}
					}
				}
			Return cmd("REBOOT", content)
		End Function
		Public Function cmd_read_partition(Optional ByVal partition As String = "system", Optional ByVal location As String = "C:/file.bin") As String
			Dim content = New Dictionary(Of String, List(Of String))() _
				From {
					{
						"arg", New List(Of String) From {$"<partition>{partition}</partition>", $"<target_file>""{location}""</target_file>"}
					}
				}
			Return cmd("READ-PARTITION", content)
		End Function
		Public Function cmd_flash_update(ByVal partitions As List(Of partitionaddr), ByVal xml As String, ByVal backup As String) As String
			Dim flashlist = String.Empty
			For Each partition As partitionaddr In partitions
				flashlist &= $"<pt name=""{partition.partname}"">{partition.filepath}</pt>"
			Next partition
			Dim content = New Dictionary(Of String, List(Of String))() _
				From {
					{
						"arg", New List(Of String) From {$"<path_separator>\</path_separator><source_file>{xml}</source_file><backup_folder>{backup}\data</backup_folder><flash_list>{flashlist}</flash_list>"}
					}
				}
			Return cmd("FLASH-UPDATE", content)
		End Function
		Public Function cmd_erase_all(Optional ByVal partition As String = "ALL", Optional ByVal offset As Long = 0) As String
			Dim content = New Dictionary(Of String, List(Of String))() _
				From {
					{
						"arg", New List(Of String) From {$"<partition>{partition}</partition>", $"<offset>0x{offset:x}</offset>", $"<length>MAX</length>"}
					}
				}
			Return cmd("ERASE-FLASH", content)
		End Function
		Public Function cmd_flash_all(ByVal partitions As List(Of partitionaddr), ByVal xml As String) As String
			Dim flashlist = String.Empty
			For Each partition As partitionaddr In partitions
				flashlist &= $"<pt name=""{partition.partname}"">{partition.filepath}</pt>"
			Next partition
			Dim content = New Dictionary(Of String, List(Of String))() _
				From {
					{
						"arg", New List(Of String) From {$"<path_separator>\</path_separator><source_file>{xml}</source_file><flash_list>{flashlist}</flash_list>"}
					}
				}
			Return cmd("FLASH-ALL", content)
		End Function
		Public Function cmd_erase_flash(Optional ByVal partition As String = "EMMC-USER", Optional ByVal offset As Long = 0, Optional ByVal length As Long = &H100000) As String
			Dim content = New Dictionary(Of String, List(Of String))() _
				From {
					{
						"arg", New List(Of String) From {$"<partition>{partition}</partition>", $"<offset>0x{offset:x}</offset>", $"<length>0x{length:x}</length>"}
					}
				}
			Return cmd("ERASE-FLASH", content)
		End Function
	End Class
End Namespace
