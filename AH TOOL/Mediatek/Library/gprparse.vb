Imports adblib
Imports System.IO
Imports System.Text
Imports System.Text.RegularExpressions

Namespace AH_Tools.Mediatek.library
	Public Class gprparse
		Public listguid As New List(Of guid)()
		Public Class guid
			Public patname As String '30d37af5c2398844b09b00cb43c9ccd4
			Public uuid As String
			Public Sub New(ByVal patname As String, ByVal uuid As String)
				Me.patname = patname
				Me.uuid = uuid
			End Sub
		End Class
		Public guidmanual As New List(Of String)() From {"30d37af5c23988449bb000cb43c9ccd4", "976d68fe4435414abe21167e25b61b6f", "a843b11ca8b1574bb251945c5119e8fe", "3b349e3bc8cd7f4d9fa6b6812e50ab62", "792c6a5f1766854bac02c2975a14d2d7", "0b05e24ab55df74faad35730534be63d", "39099b1f6be1c94ba5bcdc2ee969d801", "21c722d7ee0db84c8a832c63cd1393c7", "a87921e0b5cea94888314f1c9c5a8695", "819ab084d2faac41890e407c24975e74", "efa5f0e81b8dea429c2a835cd77de363", "75e1f0d5e1a6b74d94c0f82ad032950b", "e156901d39e1ca4f8c0bb75fd74d81c6", "0b219277a8b6d545ad913361ed14c608", "b96d8a1332101d4591e90fa38ff94fbb", "4c936d75e350914caf4602d824169ca7", "67c2f3a32155dd42a7243bdec20c7c6f", "2acd688cc9cc5d4c8b5734ae9b2dd481", "f8eb5c6aa754894b8d1dc5eb140b095b", "f85bd6a0dee8074194341d318c843d37", "bbc0f04627f2b64eb82f66408e13e36d", "31c1c2fb92631742b51e548a6edb03d0", "81a995e185e234478025ec323e9589d9", "f85290e23a5d974eadb55f312ce6610a", "d7ab3c9c5da3454b8c57b80775426b35", "319709e7a695a645a1e51b6aba032cf1", "abe173826f846844b999ee2ea8e50a16", "f17264d2bc9e1d42ba14311296457c90", "e9cb2cb75520f446a1674a069c201738", "f320159cc5c2894b8242fe4c61208a9e", "3f5f2d904a43e74d8988321e88c9b8aa", "c874cebee2d863489bfe5b0b66bb920f", "cf4213ffbeb7d544a25ea435addd2702", "1b8fdaa407fe3b4395cb84a5f23e477b", "155e63c2aa614e459c40ebe1bdf19b9b", "90122d4da3365d4fafb4319f8ab6dcd8", "f012cefdeba7f7408350960972e6cb57", "a2afbb0fa94a904489835329328505fd", "2f4b6ea7cb31ba40826ac0cb0b73c856", "30c04af50470024d9481bbf982036807", "e210c3c47e4ad377481861e2d8bb5e86", "0f713437130fb91a734c12a08ec50837", "2fb0a5857337b3181049718cde95107e", "a683ce6f735248471145c205ebb4b8ad", "a3e64536e3a7b2194941172c10190eef", "b4920bf62f0eb691fb4a2d0b643bab4b", "feed5cd0b720b36859f24fe25317f2fc", "670b065474fa825c611644821e54dced", "fb28a1c0d1599e0af0e8ea3d36a9d658", "f8a7f5f5ecf8a13bcbc94e2a7cbc7d07", "8a616d73795b0b539dac895339690613", "c62a34a2404c2cb0514fe90d46f93454", "746f9d33b8bc2bf0694aae0152bcadc0", "a322d12c4261a9311288cb60fbead9be", "d17b9bc0465e0c4597d5adf4072a8d6b", "b8658a44d4a5b0bdddebbf4ea3ceafc6", "74e3b1b17f8c8ab4d575ce0ca20f1183", "d47dd324f8ca6e1a45be89e4b0705843", "107b9537ef6740143b896200484311b6", "8b971c440953aa1f913c32c5f087e9ae", "26b55f57238dc461fed5e9e040eb0741", "", "", "", "", "", "", ""}
		Public Function manual_pgpt(ByVal discsize As Long, ByVal repair_pgpt As Boolean) As Byte()
			Try
				Dim sectorcrc32header As Integer = 512 + 16
				Dim startarrarpart As Integer = &H400
				Dim sectorcrc32part As Integer = &H258
				Dim pgpt(17407) As Byte '17408
				Using streamGpt As New MemoryStream(pgpt)
					Dim addongpt() As Byte = "000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000ee00000001000000ff7f8f0e00000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000055aa".HexToBytes()
					streamGpt.Write(addongpt, 0, addongpt.Length)
					Dim Gptsig() As Byte = Encoding.UTF8.GetBytes("EFI PART")
					streamGpt.Write(Gptsig, 0, Gptsig.Length)
					Dim GptRev() As Byte = BitConverter.GetBytes(&H10000)
					streamGpt.Write(GptRev, 0, GptRev.Length)
					Dim GptHeadersize() As Byte = BitConverter.GetBytes(&H5C)
					streamGpt.Write(GptHeadersize, 0, GptHeadersize.Length)
					Dim GptcrcZero() As Byte = BitConverter.GetBytes(&H0)
					streamGpt.Write(GptcrcZero, 0, GptcrcZero.Length)
					Dim GptReserved() As Byte = BitConverter.GetBytes(&H0)
					streamGpt.Write(GptReserved, 0, GptReserved.Length)
					Dim GptCurLba() As Byte = BitConverter.GetBytes(CLng(&H1))
					streamGpt.Write(GptCurLba, 0, GptCurLba.Length)
					Dim GptBacklba() As Byte = BitConverter.GetBytes((discsize - 512) \ 512)
					streamGpt.Write(GptBacklba, 0, GptBacklba.Length)
					Dim GptFirstLba() As Byte = BitConverter.GetBytes(CLng(&H22))
					streamGpt.Write(GptFirstLba, 0, GptFirstLba.Length)
					Dim GptLastlba() As Byte = BitConverter.GetBytes((discsize - 17408) \ 512)
					streamGpt.Write(GptLastlba, 0, GptLastlba.Length)
					Dim GptDiskGuid() As Byte = Enumerable.Repeat(CByte(&H0), &H10).ToArray()
					streamGpt.Write(GptDiskGuid, 0, GptDiskGuid.Length)
					Dim startlba() As Byte = BitConverter.GetBytes(CLng(&H2))
					streamGpt.Write(startlba, 0, startlba.Length)
					Dim Gptnum() As Byte = BitConverter.GetBytes(&H80)
					streamGpt.Write(Gptnum, 0, Gptnum.Length)
					Dim GptnumEntry() As Byte = BitConverter.GetBytes(&H80)
					streamGpt.Write(GptnumEntry, 0, GptnumEntry.Length)
					Dim GptCrc32Part = BitConverter.GetBytes(&HE6433098UI)
					streamGpt.Write(GptCrc32Part, 0, GptCrc32Part.Length)
					Dim GptCrcHeader() As Byte = GetCRC32(Gptsig.Concat(GptRev).Concat(GptHeadersize).Concat(GptcrcZero).Concat(GptReserved).Concat(GptCurLba).Concat(GptBacklba).Concat(GptFirstLba).Concat(GptLastlba).Concat(GptDiskGuid).Concat(Gptnum).Concat(GptnumEntry).Concat(GptCrc32Part).ToArray())
					Dim partguid = "A2A0D0EBE5B9334487C068B6B72699C7"
					Dim partid As String = ""
					Dim firstLba = ""
					Dim lastlba = ""
					Dim flags = "0000000000000000"
					Dim partname = ""
					Dim partindex As Integer = 0
					Dim offsetnow As Long = 0
					Dim offsetuserdata As Long = 0
					Dim offsetotp As Long = 0
					Dim lenOtp As Long = 0
					Dim startuserdata As Long = 0
					Dim offsetflashinfo As Long = 0
					Dim lenFlashinfo As Long = 0
					streamGpt.Seek(startarrarpart, 0)
					If gptaddr.address.Count > 0 Then
						For Each partition As gptaddr In gptaddr.address
							If partition.name = "preloader" Then
								Continue For
							End If
							If partition.name = "pgpt" Then
								Continue For
							End If
							If partition.name = "sgpt" Then
								Continue For
							End If
							If repair_pgpt Then
								If partition.name = "userdata" Then
									offsetuserdata = startarrarpart + offsetnow
									startuserdata = partition.start
								End If
								If partition.name = "otp" Then
									offsetotp = startarrarpart + offsetnow
									lenOtp = partition.size
								End If
								If partition.name = "flashinfo" Then
									offsetflashinfo = startarrarpart + offsetnow
									lenFlashinfo = partition.size
								End If
							End If
							partid = guidmanual(partindex)
							'Console.WriteLine($"partguid: {partition.name} - {partid}");
							firstLba = BitConverter.GetBytes(partition.start \ 512).BytesToString()
							lastlba = BitConverter.GetBytes((partition.start + partition.size - 512) \ 512).BytesToString()
							partname = fix_hash(Encoding.ASCII.GetBytes(partition.name.Replace(" ", "")).BytesToString())
							'Console.WriteLine($"fixhash:{partname}");
							Dim hexarray = $"{partguid}{partid}{firstLba}{lastlba}{flags}{partname}".Replace(" ", "")
							hexarray = Regex.Replace(hexarray, "^0+", "")
							Dim zero = 256 - hexarray.Length
							Dim tembyte() As Byte = $"{hexarray}{addzero(zero)}".HexToBytes()
							partindex += 1
							streamGpt.Write(tembyte, 0, tembyte.Length)
							offsetnow += tembyte.Length
						Next partition
					End If
					If repair_pgpt Then
						' INSTANT VB WARNING: Instant VB cannot determine whether both operands of this division are integer types - if they are then you should use the VB integer division operator:
						Dim lenSgpt = &H4200 / 512
						Dim lastlbaFlasinfo = (discsize \ 512) - lenSgpt - 1
						Dim templba = lastlbaFlasinfo - (lenFlashinfo \ 512) + 1
						Dim gtx = BitConverter.GetBytes(templba)
						Dim gty = BitConverter.GetBytes(lastlbaFlasinfo)
						streamGpt.Seek(offsetflashinfo + 32, SeekOrigin.Begin)
						streamGpt.Write(gtx, 0, gtx.Length)
						streamGpt.Write(gty, 0, gty.Length)
						Dim lensotp = lenOtp \ 512
						Dim lastofsOtp = templba - 1
						Dim startoffotp = lastofsOtp - lensotp + 1
						Dim fgh = BitConverter.GetBytes(startoffotp)
						Dim fgj = BitConverter.GetBytes(lastofsOtp)
						streamGpt.Seek(offsetotp + 32, SeekOrigin.Begin)
						streamGpt.Write(fgh, 0, fgh.Length)
						streamGpt.Write(fgj, 0, fgj.Length)
						Dim dkny = BitConverter.GetBytes(startoffotp - 1)
						streamGpt.Seek(offsetuserdata + 40, SeekOrigin.Begin)
						streamGpt.Write(dkny, 0, dkny.Length)
					End If
					Dim i = 128 * 128
					Dim bufcrcparts(i - 1) As Byte
					streamGpt.Seek(&H400, SeekOrigin.Begin)
					streamGpt.Read(bufcrcparts, 0, bufcrcparts.Length)
					Dim crcpartarray = GetCRC32(bufcrcparts)
					streamGpt.Seek(sectorcrc32part, SeekOrigin.Begin)
					streamGpt.Write(crcpartarray, 0, crcpartarray.Length)
					Dim bufcrcheader(91) As Byte
					streamGpt.Seek(512, SeekOrigin.Begin)
					streamGpt.Read(bufcrcheader, 0, bufcrcheader.Length)
					Dim crcheader = GetCRC32(bufcrcheader)
					'Console.WriteLine($"crcheader: {crcheader.Length}  {crcheader.BytesToString()}");
					streamGpt.Seek(sectorcrc32header, SeekOrigin.Begin)
					streamGpt.Write(crcheader, 0, crcheader.Length)
				End Using
				Return pgpt
			Catch
				Return Nothing
			End Try
		End Function
		Public Function auto_pgpt(ByVal discsize As Long, ByVal repair_pgpt As Boolean) As Byte()
			Try
				Dim sectorcrc32header As Integer = 512 + 16
				Dim startarrarpart As Integer = &H400
				Dim sectorcrc32part As Integer = &H258
				Dim pgpt(17407) As Byte '17408 32768
				Using streamGpt As New MemoryStream(pgpt)
					Dim addongpt() As Byte = "000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000ee00000001000000ff7f8f0e00000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000055aa".HexToBytes()
					streamGpt.Write(addongpt, 0, addongpt.Length)
					Dim Gptsig() As Byte = Encoding.UTF8.GetBytes("EFI PART")
					streamGpt.Write(Gptsig, 0, Gptsig.Length)
					Dim GptRev() As Byte = BitConverter.GetBytes(&H10000)
					streamGpt.Write(GptRev, 0, GptRev.Length)
					Dim GptHeadersize() As Byte = BitConverter.GetBytes(&H5C)
					streamGpt.Write(GptHeadersize, 0, GptHeadersize.Length)
					Dim GptcrcZero() As Byte = BitConverter.GetBytes(&H0)
					streamGpt.Write(GptcrcZero, 0, GptcrcZero.Length)
					Dim GptReserved() As Byte = BitConverter.GetBytes(&H0)
					streamGpt.Write(GptReserved, 0, GptReserved.Length)
					Dim GptCurLba() As Byte = BitConverter.GetBytes(CLng(&H1))
					streamGpt.Write(GptCurLba, 0, GptCurLba.Length)
					Dim GptBacklba() As Byte = BitConverter.GetBytes((discsize - 512) \ 512)
					streamGpt.Write(GptBacklba, 0, GptBacklba.Length)
					Dim GptFirstLba() As Byte = BitConverter.GetBytes(CLng(&H22))
					streamGpt.Write(GptFirstLba, 0, GptFirstLba.Length)
					Dim GptLastlba() As Byte = BitConverter.GetBytes((discsize - 17408) \ 512)
					streamGpt.Write(GptLastlba, 0, GptLastlba.Length)
					Dim GptDiskGuid() As Byte = Enumerable.Repeat(CByte(&H0), &H10).ToArray()
					streamGpt.Write(GptDiskGuid, 0, GptDiskGuid.Length)
					Dim startlba() As Byte = BitConverter.GetBytes(CLng(&H2))
					streamGpt.Write(startlba, 0, startlba.Length)
					Dim Gptnum() As Byte = BitConverter.GetBytes(&H80)
					streamGpt.Write(Gptnum, 0, Gptnum.Length)
					Dim GptnumEntry() As Byte = BitConverter.GetBytes(&H80)
					streamGpt.Write(GptnumEntry, 0, GptnumEntry.Length)
					Dim GptCrc32Part = BitConverter.GetBytes(&HE6433098UI)
					streamGpt.Write(GptCrc32Part, 0, GptCrc32Part.Length)
					Dim GptCrcHeader() As Byte = GetCRC32(Gptsig.Concat(GptRev).Concat(GptHeadersize).Concat(GptcrcZero).Concat(GptReserved).Concat(GptCurLba).Concat(GptBacklba).Concat(GptFirstLba).Concat(GptLastlba).Concat(GptDiskGuid).Concat(Gptnum).Concat(GptnumEntry).Concat(GptCrc32Part).ToArray())
					Dim partguid = "A2A0D0EBE5B9334487C068B6B72699C7"
					Dim partid As String = ""
					Dim firstLba = ""
					Dim lastlba = ""
					Dim flags = "0000000000000000"
					Dim partname = ""
					Dim partindex As Integer = 0
					Dim offsetnow As Long = 0
					Dim offsetuserdata As Long = 0
					Dim offsetotp As Long = 0
					Dim lenOtp As Long = 0
					Dim startuserdata As Long = 0
					Dim offsetflashinfo As Long = 0
					Dim lenFlashinfo As Long = 0
					streamGpt.Seek(startarrarpart, 0)
					If gptaddr.address.Count > 0 Then
						For Each partition As gptaddr In gptaddr.address
							If partition.name = "preloader" Then
								Continue For
							End If
							If partition.name = "pgpt" Then
								Continue For
							End If
							If partition.name = "sgpt" Then
								Continue For
							End If
							If repair_pgpt Then
								If partition.name = "userdata" Then
									offsetuserdata = startarrarpart + offsetnow
									startuserdata = partition.start
								End If
								If partition.name = "otp" Then
									offsetotp = startarrarpart + offsetnow
									lenOtp = partition.size
								End If
								If partition.name = "flashinfo" Then
									offsetflashinfo = startarrarpart + offsetnow
									lenFlashinfo = partition.size
								End If
							End If
							For Each guidname In listguid
								If partition.name.ToLower() = guidname.patname.ToLower() Then
									partid = guidname.uuid
								End If
							Next guidname
							'Console.WriteLine($"partguid: {partition.name} - {partid}");
							firstLba = BitConverter.GetBytes(partition.start \ 512).BytesToString()
							lastlba = BitConverter.GetBytes((partition.start + partition.size - 512) \ 512).BytesToString()
							partname = fix_hash(Encoding.ASCII.GetBytes(partition.name.Replace(" ", "")).BytesToString())
							Dim hexarray = $"{partguid}{partid}{firstLba}{lastlba}{flags}{partname}".Replace(" ", "")
							hexarray = Regex.Replace(hexarray, "^0+", "")
							Dim zero = 256 - hexarray.Length
							Dim tembyte() As Byte = $"{hexarray}{addzero(zero)}".HexToBytes()
							partindex += 1
							streamGpt.Write(tembyte, 0, tembyte.Length)
							offsetnow += tembyte.Length
						Next partition
					End If
					If repair_pgpt Then
						' INSTANT VB WARNING: Instant VB cannot determine whether both operands of this division are integer types - if they are then you should use the VB integer division operator:
						Dim lenSgpt = &H4200 / 512
						Dim lastlbaFlasinfo = (discsize \ 512) - lenSgpt - 1
						Dim templba = lastlbaFlasinfo - (lenFlashinfo \ 512) + 1
						Dim gtx = BitConverter.GetBytes(templba)
						Dim gty = BitConverter.GetBytes(lastlbaFlasinfo)
						streamGpt.Seek(offsetflashinfo + 32, SeekOrigin.Begin)
						streamGpt.Write(gtx, 0, gtx.Length)
						streamGpt.Write(gty, 0, gty.Length)
						Dim lensotp = lenOtp \ 512
						Dim lastofsOtp = templba - 1
						Dim startoffotp = lastofsOtp - lensotp + 1
						Dim fgh = BitConverter.GetBytes(startoffotp)
						Dim fgj = BitConverter.GetBytes(lastofsOtp)
						streamGpt.Seek(offsetotp + 32, SeekOrigin.Begin)
						streamGpt.Write(fgh, 0, fgh.Length)
						streamGpt.Write(fgj, 0, fgj.Length)
						Dim dkny = BitConverter.GetBytes(startoffotp - 1)
						streamGpt.Seek(offsetuserdata + 40, SeekOrigin.Begin)
						streamGpt.Write(dkny, 0, dkny.Length)
					End If
					Dim i = 128 * 128
					Dim bufcrcparts(i - 1) As Byte
					streamGpt.Seek(&H400, SeekOrigin.Begin)
					streamGpt.Read(bufcrcparts, 0, bufcrcparts.Length)
					Dim crcpartarray = GetCRC32(bufcrcparts)
					streamGpt.Seek(sectorcrc32part, SeekOrigin.Begin)
					streamGpt.Write(crcpartarray, 0, crcpartarray.Length)
					Dim bufcrcheader(91) As Byte
					streamGpt.Seek(512, SeekOrigin.Begin)
					streamGpt.Read(bufcrcheader, 0, bufcrcheader.Length)
					Dim crcheader = GetCRC32(bufcrcheader)
					'Console.WriteLine($"crcheader: {crcheader.Length}  {crcheader.BytesToString()}");
					streamGpt.Seek(sectorcrc32header, SeekOrigin.Begin)
					streamGpt.Write(crcheader, 0, crcheader.Length)
				End Using
				Return pgpt
			Catch
				Return Nothing
			End Try
		End Function
		Public Function addzero(ByVal lenadd As Integer) As String
			Dim tem As String = ""
			For i As Integer = 0 To lenadd - 1
				tem &= "0"
			Next i
			Return tem
		End Function
		Public Function fix_hash(ByVal pname As String) As String
			Dim temp As String = String.Empty
			For i As Integer = 0 To pname.Length - 1
				temp &= pname.Substring(i, 2) & "00"
				i += 1
			Next i
			Return temp
		End Function
		Public Function GetCRC32(ByVal sBytenya() As Byte) As Byte()
			Dim FS As New MemoryStream(sBytenya)
			Dim CRC32Result As Long = &HFFFFFFFFUI
			Dim buffer(4095) As Byte
			Dim ReadSize As Integer = 4096
			Dim Count As Integer = FS.Read(buffer, 0, ReadSize)
			Dim CRC32Table(255) As Long
			Dim DWPolynomial As Long = &HEDB88320UI
			Dim DWCRC As Long
			Dim n As Long
			For i As Integer = 0 To 255
				DWCRC = i
				For j As Integer = 8 To 1 Step -1
					If (DWCRC And 1) <> 0 Then
						DWCRC = ((DWCRC And &HFFFFFFFEUI) \ 2) And &H7FFFFFFF
						DWCRC = DWCRC Xor DWPolynomial
					Else
						DWCRC = ((DWCRC And &HFFFFFFFEUI) \ 2) And &H7FFFFFFF
					End If
				Next j
				CRC32Table(i) = DWCRC
			Next i
			Do While Count > 0
				For i As Integer = 0 To Count - 1
					n = (CRC32Result And &HFF) Xor buffer(i)
					CRC32Result = ((CRC32Result And &HFFFFFF00UI) \ &H100) And &HFFFFFF
					CRC32Result = CRC32Result Xor CRC32Table(n)
				Next i
				Count = FS.Read(buffer, 0, ReadSize)
			Loop
			Return BitConverter.GetBytes(CInt(Not CRC32Result))
		End Function
	End Class
End Namespace
