Namespace AH_Tools.Qualcomm.config
	Public Class GeneratXml
		Public Function GenerateXml(ByVal sectorsize As Integer, ByVal partname As String, ByVal lun As Integer, ByVal start_sector As String, ByVal size As Integer, Optional ByVal [end] As Integer = 128) As String
			Dim wipeall = New String() {"98", "111", "111", "116", "45", "114", "101", "99", "111", "118", "101", "114", "121", "0", "0", "0", "0", "0", "0", "0", "0", "0", "0", "0", "0", "0", "0", "0", "0", "0", "0", "0", "0", "0", "0", "0", "0", "0", "0", "0", "0", "0", "0", "0", "0", "0", "0", "0", "0", "0", "0", "0", "0", "0", "0", "0", "0", "0", "0", "0", "0", "0", "0", "0", "114", "101", "99", "111", "118", "101", "114", "121", "10", "45", "45", "119", "105", "112", "101", "95", "100", "97", "116", "97", "10", "45", "45", "114", "101", "97", "115", "111", "110", "61", "77", "97", "115", "116", "101", "114", "67", "108", "101", "97", "114", "67", "111", "110", "102", "105", "114", "109", "95", "117", "100", "105", "115", "107", "10", "45", "45", "108", "111", "99", "97", "108", "101", "61", "122", "104", "45", "67", "78", "10", "10"}
			Dim stringxml As String = "<?xml version=""1.0"" encoding=""utf - 8""?>" & vbLf & "<patches>" & vbLf
			If partname = "misc" Then
				For i As Integer = 0 To wipeall.Count() - 1 Step size
					If i < 13 Or i > 63 Then
						stringxml &= String.Format("   <patch SECTOR_SIZE_IN_BYTES=""{0}"" byte_offset=""{1}"" filename=""DISK"" physical_partition_number=""{2}"" size_in_bytes=""{3}"" start_sector=""{4}"" value=""{5}"" what=""Zero.""/>" & vbLf, sectorsize, i, lun, size, start_sector, $"{wipeall(i)}")
					End If
				Next i
			Else
				For i As Integer = 0 To [end] Step size
					stringxml &= String.Format("   <patch SECTOR_SIZE_IN_BYTES=""{0}"" byte_offset=""{1}"" filename=""DISK"" physical_partition_number=""{2}"" size_in_bytes=""{3}"" start_sector=""{4}"" value=""0"" what=""Zero.""/>" & vbLf, sectorsize, i, lun, size, start_sector)
				Next i
			End If
			stringxml &= "</patches>"
			Return stringxml
		End Function
	End Class
End Namespace
