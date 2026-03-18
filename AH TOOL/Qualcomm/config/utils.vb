Imports System.Text

Namespace AH_Tools.Qualcomm.config
	Public Class Structhelper
		Private pos As Integer = 0
		Private data() As Byte
		Public Sub New(ByVal data() As Byte, Optional ByVal pos As Integer = 0)
			Me.pos = 0
			Me.data = data
		End Sub
		Public Function qword(Optional ByVal big As Boolean = False) As ULong
			Dim e As String = If(big, ">", "<")
			Dim dat As ULong = BitConverter.ToUInt64(data, pos)
			pos += 8
			Return dat
		End Function

		Public Function dword(Optional ByVal big As Boolean = False) As UInteger
			Dim e As String = If(big, ">", "<")
			Dim dat As UInteger = BitConverter.ToUInt32(data, pos)
			pos += 4
			Return dat
		End Function

		Public Function dwords(Optional ByVal dwords_Conflict As Integer = 1, Optional ByVal big As Boolean = False) As UInteger()
			Dim e As String = If(big, ">", "<")
			Dim dat(dwords_Conflict - 1) As UInteger
			For i As Integer = 0 To dwords_Conflict - 1
				dat(i) = BitConverter.ToUInt32(data, pos)
				pos += 4
			Next i
			Return dat
		End Function
		Public Function qwords(Optional ByVal qwords_Conflict As Integer = 1, Optional ByVal big As Boolean = False) As ULong()
			Dim e As String = If(big, ">", "<")
			Dim dat(qwords_Conflict - 1) As ULong
			For i As Integer = 0 To qwords_Conflict - 1
				dat(i) = BitConverter.ToUInt64(data, pos)
				pos += 8
			Next i
			Return dat
		End Function

		Public Function shorts(Optional ByVal big As Boolean = False) As UShort
			Dim e As String = If(big, ">", "<")
			Dim dat As UShort = BitConverter.ToUInt16(data, pos)
			pos += 2
			Return dat
		End Function

		Public Function ushorts(ByVal shorts As Integer, Optional ByVal big As Boolean = False) As UShort()
			Dim e As String = If(big, ">", "<")
			Dim dat(shorts - 1) As UShort
			For i As Integer = 0 To shorts - 1
				dat(i) = BitConverter.ToUInt16(data, pos)
				pos += 2
			Next i
			Return dat
		End Function

		Public Function bytes(Optional ByVal rlen As Integer = 1) As Byte()
			Dim dat(rlen - 1) As Byte
			Array.Copy(data, pos, dat, 0, rlen)
			pos += rlen
			If rlen = 1 Then
				Return New Byte() {dat(0)}
			End If
			Return dat
		End Function

		Public Function strings(Optional ByVal rlen As Integer = 1) As String
			Dim dat As String = Encoding.UTF8.GetString(data, pos, rlen)
			pos += rlen
			Return dat
		End Function

		Public Function getpos() As Integer
			Return pos
		End Function

		Public Sub seek(ByVal pos As Integer)
			Me.pos = pos
		End Sub
	End Class
End Namespace
