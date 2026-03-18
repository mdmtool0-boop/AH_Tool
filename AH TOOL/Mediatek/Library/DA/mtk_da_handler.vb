Imports System.Text
Imports adblib
Imports AH_Tools.ColokToolUI

Namespace AH_Tools.Mediatek.library
	Public Class mtk_da_handler
		Private mtk As mtk_class
		Public Sub New(ByVal mtk As mtk_class)
			Me.mtk = mtk
		End Sub

		Public Function dump_preloader_ram() As (Byte(), String)
			Dim responsbyte = mtk.preloader.read32(&H200000, &H10000 / 4)
			If responsbyte Is Nothing Then
				Return (Nothing, String.Empty)
			End If
			Dim data() As Byte = responsbyte.SelectMany(Function(val) BitConverter.GetBytes(val)).ToArray()
			Dim multiplier As Integer = 4096
			Dim idx As Integer = data.IndexOf(Encoding.ASCII.GetBytes(ChrW(&H4D).ToString() & ChrW(&H4D).ToString() & ChrW(&H4D).ToString() & ChrW(&H1).ToString() & ChrW(&H38).ToString() & ChrW(&H0).ToString() & ChrW(&H0).ToString() & ChrW(&H0).ToString()))
			If idx = -1 Then
				Return (Nothing, String.Empty)
			End If
			data = data.Skip(idx).ToArray()
			Dim length = BitConverter.ToInt32(data, &H20)
			data = New Byte() {}
			Dim startidx = idx
			Do
				responsbyte = mtk.preloader.read32(&H200000 + idx, multiplier)
				If responsbyte Is Nothing Then
					Return (Nothing, String.Empty)
				End If
				data = data.Concat(responsbyte.SelectMany(Function(val) BitConverter.GetBytes(val))).ToArray()
				idx += 4 * multiplier
				ProcessBar1(idx - startidx, length)
				If (idx - startidx) > length Then
					Exit Do
				End If
			Loop
			Dim preloader = data.Take(length).ToArray()
			idx = data.IndexOf(Encoding.ASCII.GetBytes("MTK_BLOADER_INFO"))
			If idx = -1 Then
				Return (Nothing, String.Empty)
			End If
			Dim filename = Encoding.ASCII.GetString(data.Skip(idx + &H1B).Take(&H30).ToArray()).TrimEnd(ControlChars.NullChar)
			Return (preloader, filename)
		End Function
	End Class
End Namespace
