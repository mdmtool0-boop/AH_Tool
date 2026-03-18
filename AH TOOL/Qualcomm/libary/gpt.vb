Imports System.Text
Imports AH_Tools.AH_Tools.Qualcomm.config
Imports AH_Tools.AH_Tools.Qualcomm.gptdata

Namespace AH_Tools.Qualcomm.libary
	Public Class gptsettings
		Public gpt_num_part_entries As Integer = 0
		Public gpt_part_entry_size As Integer = 0
		Public gpt_part_entry_start_lba As Integer = 0
	End Class
	Public Class partf
		Public lun As Integer
		Public guid As Guid
		Public sector As ULong
		Public last_lba As ULong
		Public flags As ULong
		Public sectors As ULong
		Public size_in_kb As ULong
		Public name As String
	End Class
	Public Class gpt
		Public num_part_entries As Integer
		Public part_entry_size As Integer
		Public part_entry_start_lba As Integer
		Public totalsectors? As ULong
		Public header As gpt_header
		Public sectorsize? As Integer
		Public partentries As List(Of partf)
		Public Sub New(Optional ByVal num_part_entries As Integer = 0, Optional ByVal part_entry_size As Integer = 0, Optional ByVal part_entry_start_lba As Integer = 0)
			Me.num_part_entries = num_part_entries
			Me.part_entry_size = part_entry_size
			Me.part_entry_start_lba = part_entry_start_lba
			Me.totalsectors = Nothing
			Me.header = Nothing
			Me.sectorsize = Nothing
			Me.partentries = New List(Of partf)()
		End Sub
		Public Class gpt_header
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
		Public Class gpt_partition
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
		Private Const AB_FLAG_OFFSET As Integer = 6
		Private Const AB_PARTITION_ATTR_SLOT_ACTIVE As Integer = (&H1 << 2)
		Private Const AB_PARTITION_ATTR_BOOT_SUCCESSFUL As Integer = (&H1 << 6)
		Private Const AB_PARTITION_ATTR_UNBOOTABLE As Integer = (&H1 << 7)

		Public Function parseheader(ByVal gptdata() As Byte, Optional ByVal sectorsize As Integer = 512) As gpt_header
			Return New gpt_header(gptdata.Skip(sectorsize).Take(&H5C).ToArray())
		End Function
		Public Function parse(ByVal gptdata() As Byte, ByVal lun As Integer, ByVal sectorsize As Integer) As Boolean
			Dim header = New gpt_header(gptdata.Skip(sectorsize).Take(&H5C).ToArray())
			Me.sectorsize = sectorsize
			If Not header.signature.SequenceEqual(Encoding.ASCII.GetBytes("EFI PART")) Then
				Return False
			End If
			If header.revision <> &H10000 Then
				Return False
			End If
			Dim _start As Integer
			If part_entry_start_lba <> 0 Then
				_start = part_entry_start_lba
			Else
				_start = CInt(header.part_entry_start_lba) * sectorsize
			End If
			Dim entrysize = CInt(header.part_entry_size)
			partentries = New List(Of partf)()
			Dim num_part_entries = CInt(header.num_part_entries)
			For idx As Integer = 0 To num_part_entries - 1
				Dim data() As Byte = gptdata.Skip(_start + (idx * entrysize)).Take(_start + (idx * entrysize) + entrysize).ToArray()
				If BitConverter.ToInt32(data.Skip(16).Take(16).ToArray(), 0) = 0 Then
					Exit For
				End If
				Dim partentry As New gpt_partition(data)
				Dim pa As New partf With {
					.sector = partentry.first_lba,
					.sectors = partentry.last_lba - partentry.first_lba + CULng(1),
					.lun = lun
				}
				pa.size_in_kb = pa.sectors * CUInt(sectorsize) \ CUInt(1024)
				pa.flags = partentry.flags
				pa.guid = New Guid(partentry.type)
				pa.name = Encoding.Unicode.GetString(partentry.name).Replace(ChrW(&H0).ToString() & ChrW(&H0).ToString(), "").TrimEnd(ControlChars.NullChar)
				For i As Integer = 0 To gptefi.uefi.Count - 1
					If pa.name = gptefi.uefi(i).label Then
						pa.name = $"{pa.name}_{lun}"
					End If
				Next i
				gptefi.uefi.Add(New gptefi(sectorsize, 0, $"{pa.name}.img", pa.name, $"{pa.sectors}", False, lun, False, $"{pa.size_in_kb}.0", False, $"0x{pa.sector * CUInt(sectorsize):X}", $"{pa.sector}", pa.guid))
				partentries.Add(pa)
				If pa.name.Substring(pa.name.Length - 2) = "_a" Then
					Dim active = (pa.flags >> (AB_FLAG_OFFSET * 8)) And &HFFF
					If active = 0 Then
						gptlist.active_b += 1
						Console.WriteLine($"activeslot: b  lun{lun}  {pa.name}")
					ElseIf active = 4 Then
						gptlist.active_a += 1
						Console.WriteLine($"activeslot: a  lun{lun}  {pa.name}")
					End If
				End If
			Next idx
			totalsectors = header.first_usable_lba + header.last_usable_lba
			If partentries.Count <= 0 Then
				Return False
			End If
			If sectorsize = 512 Then
				gptefi.uefi.Add(New gptefi(sectorsize, 0, $"gpt_main{lun}.bin", "PrimaryGPT", "34", True, lun, False, "17.0", False, "0x0", "0", New Guid(New Byte(15) {})))
			ElseIf sectorsize = 4096 Then
				gptefi.uefi.Add(New gptefi(sectorsize, 0, $"gpt_main{lun}.bin", "PrimaryGPT", "6", True, lun, False, "24.0", False, "0x0", "0", New Guid(New Byte(15) {})))
			End If
			Return True
		End Function
	End Class
End Namespace
