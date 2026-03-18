Imports System.IO
Imports System.Text

Namespace AH_Tools.Mediatek.library.DA
	Public Class Structhelper
		Private pos As Integer = 0
		Private data() As Byte

		Public Sub New(ByVal data() As Byte, Optional ByVal pos As Integer = 0)
			Me.pos = pos
			Me.data = data
		End Sub

		Public Function qword(Optional ByVal big As Boolean = False) As ULong
			Dim e = If(big, "big", "little")
			Dim dat As ULong = BitConverter.ToUInt64(data.Skip(pos).Take(8).ToArray(), 0)
			pos += 8
			Return dat
		End Function

		Public Function dword(Optional ByVal big As Boolean = False) As UInteger
			Dim e = If(big, "big", "little")
			Dim dat As UInteger = BitConverter.ToUInt32(data.Skip(pos).Take(4).ToArray(), 0)
			pos += 4
			Return dat
		End Function

		' INSTANT VB NOTE: The parameter dwords was renamed since Visual Basic will not allow parameters with the same case-insensitive name as their enclosing function or property:
		Public Function dwords(Optional ByVal dwords_Conflict As Integer = 1, Optional ByVal big As Boolean = False) As UInteger()
			Dim e = If(big, "big", "little")
			Dim dat(dwords_Conflict - 1) As UInteger
			For i As Integer = 0 To dwords_Conflict - 1
				dat(i) = dword(big)
			Next i
			Return dat
		End Function

		' INSTANT VB NOTE: The parameter qwords was renamed since Visual Basic will not allow parameters with the same case-insensitive name as their enclosing function or property:
		Public Function qwords(Optional ByVal qwords_Conflict As Integer = 1, Optional ByVal big As Boolean = False) As ULong()
			Dim e = If(big, "big", "little")
			Dim dat(qwords_Conflict - 1) As ULong
			For i As Integer = 0 To qwords_Conflict - 1
				dat(i) = qword(big)
			Next i
			Return dat
		End Function

		Public Function shorts(Optional ByVal big As Boolean = False) As UShort
			Dim e = If(big, "big", "little")
			Dim dat As UShort = BitConverter.ToUInt16(data.Skip(pos).Take(2).ToArray(), 0)
			pos += 2
			Return dat
		End Function

		Public Function shorts(ByVal sho As Integer, Optional ByVal big As Boolean = False) As UShort()
			Dim e = If(big, "big", "little")
			Dim dat(sho - 1) As UShort
			For i As Integer = 0 To sho - 1
				dat(i) = shorts(big)
			Next i
			Return dat
		End Function

		Public Function bytes(Optional ByVal rlen As Integer = 1) As Byte()
			Dim dat() As Byte = data.Skip(pos).Take(rlen).ToArray()
			If dat.Length = 0 Then
				Return New Byte() {}
			End If
			pos += rlen
			Return If(rlen = 1, New Byte() {dat(0)}, dat)
		End Function

		Public Function strings(Optional ByVal rlen As Integer = 1) As String
			Dim dat() As Byte = data.Skip(pos).Take(rlen).ToArray()
			pos += rlen
			Return Encoding.UTF8.GetString(dat)
		End Function

		Public Function GetPos() As Integer
			Return pos
		End Function

		Public Sub Seek(ByVal pos As Integer)
			Me.pos = pos
		End Sub
	End Class

	Public Class structhelper2
		Private pos As Integer
		Private data() As Byte

		Public Sub New(ByVal data() As Byte, Optional ByVal pos As Integer = 0)
			Me.pos = 0
			Me.data = data
		End Sub
		Public Function dword(Optional ByVal big As Boolean = False) As UInteger
			Dim e = If(big, ">", "<")
			Dim dat = BitConverter.ToUInt32(data.Skip(pos).Take(4).Reverse().ToArray(), 0)
			pos += 4
			Return dat
		End Function
		' INSTANT VB NOTE: The parameter dwords was renamed since Visual Basic will not allow parameters with the same case-insensitive name as their enclosing function or property:
		Public Function dwords(Optional ByVal dwords_Conflict As Integer = 1, Optional ByVal big As Boolean = False) As UInteger()
			Dim e = If(big, ">", "<")
			Dim dat = Enumerable.Range(0, dwords_Conflict).Select(Function(i) BitConverter.ToUInt32(data.Skip(pos + i * 4).Take(4).Reverse().ToArray(), 0)).ToArray()
			pos += 4 * dwords_Conflict
			Return dat
		End Function
		Public Function qword(Optional ByVal big As Boolean = False) As Long
			Dim e = If(big, ">", "<")
			Dim dat = BitConverter.ToInt64(data.Skip(pos).Take(8).Reverse().ToArray(), 0)
			pos += 8
			Return dat
		End Function
		' INSTANT VB NOTE: The parameter qwords was renamed since Visual Basic will not allow parameters with the same case-insensitive name as their enclosing function or property:
		Public Function qwords(Optional ByVal qwords_Conflict As Integer = 1, Optional ByVal big As Boolean = False) As Long()
			Dim e = If(big, ">", "<")
			Dim dat = Enumerable.Range(0, qwords_Conflict).Select(Function(i) BitConverter.ToInt64(data.Skip(pos + i * 8).Take(8).Reverse().ToArray(), 0)).ToArray()
			pos += 8 * qwords_Conflict
			Return dat
		End Function
		Public Function shorts(Optional ByVal big As Boolean = False) As UShort
			Dim e = If(big, ">", "<")
			Dim dat = BitConverter.ToUInt16(data.Skip(pos).Take(2).Reverse().ToArray(), 0)
			pos += 2
			Return dat
		End Function
		Public Function ushorts(ByVal shorts As Integer, Optional ByVal big As Boolean = False) As UShort()
			Dim e = If(big, ">", "<")
			Dim dat = Enumerable.Range(0, shorts).Select(Function(i) BitConverter.ToUInt16(data.Skip(pos + i * 2).Take(2).Reverse().ToArray(), 0)).ToArray()
			pos += 2 * shorts
			Return dat
		End Function
		Public Function bytes(Optional ByVal rlen As Integer = 1) As Byte()
			Dim dat(rlen - 1) As Byte
			Array.Copy(data, pos, dat, 0, rlen)
			pos += rlen
			Return dat
		End Function
	End Class

	Public Class StructhelperIo
		Private pos As Integer = 0
		Private data As MemoryStream
		Private direction As String

		Public Sub New(Optional ByVal data As MemoryStream = Nothing, Optional ByVal direction As String = "little")
			Me.data = data
			Me.direction = direction
		End Sub

		Public Sub setdata(ByVal data As MemoryStream, Optional ByVal pos As Integer = 0)
			Me.pos = pos
			Me.data = data
		End Sub

		Public Function qword() As Long
			Dim dat(7) As Byte
			data.Read(dat, 0, 8)
			Return BitConverter.ToInt64(dat, 0)
		End Function

		Public Function dword() As Integer
			Dim dat(3) As Byte
			data.Read(dat, 0, 4)
			Return BitConverter.ToInt32(dat, 0)
		End Function

		' INSTANT VB NOTE: The parameter dwords was renamed since Visual Basic will not allow parameters with the same case-insensitive name as their enclosing function or property:
		Public Function dwords(Optional ByVal dwords_Conflict As Integer = 1) As Integer()
			Dim dat(dwords_Conflict - 1) As Integer
			For i As Integer = 0 To dwords_Conflict - 1
				Dim buf(3) As Byte
				data.Read(buf, 0, 4)
				dat(i) = BitConverter.ToInt32(buf, 0)
			Next i
			Return dat
		End Function

		Public Function _short() As Short
			Dim dat(1) As Byte
			data.Read(dat, 0, 2)
			Return BitConverter.ToInt16(dat, 0)
		End Function

		' INSTANT VB NOTE: The parameter shorts was renamed since Visual Basic will not allow parameters with the same case-insensitive name as their enclosing function or property:
		Public Function shorts(ByVal shorts_Conflict As Integer) As Short()
			Dim dat(shorts_Conflict - 1) As Short
			For i As Integer = 0 To shorts_Conflict - 1
				dat(i) = _short()
			Next i
			Return dat
		End Function

		Public Function bytes(Optional ByVal rlen As Integer = 1) As Byte()
			Dim dat(rlen - 1) As Byte
			data.Read(dat, 0, rlen)
			Return dat
		End Function

		Public Function _string(Optional ByVal rlen As Integer = 1) As String
			Dim dat(rlen - 1) As Byte
			data.Read(dat, 0, rlen)
			Return Encoding.ASCII.GetString(dat)
		End Function

		Public Function getpos() As Integer
			Return CInt(data.Position)
		End Function

		Public Sub seek(ByVal pos As Integer)
			data.Seek(pos, SeekOrigin.Begin)
		End Sub
	End Class
End Namespace
