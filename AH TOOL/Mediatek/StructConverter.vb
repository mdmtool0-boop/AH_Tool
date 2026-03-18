Imports System.Buffers.Binary
Imports System.Runtime.InteropServices

Namespace AH_Tools.Mediatek
    Public Class StructConverter
        Public Shared Function TypeAgnosticGetBytes(Of T)(ByVal val As T, ByVal indian As Boolean) As Byte()
            Dim output = New Byte(Marshal.SizeOf(val) - 1) {}
            Select Case Marshal.SizeOf(val)
                Case 1
                    Return New Byte() {Convert.ToByte(val)}
                Case 2
                    Dim num = Convert.ToUInt16(val)
                    If indian Then
                        BinaryPrimitives.WriteUInt16LittleEndian(output, num)
                    Else
                        BinaryPrimitives.WriteUInt16BigEndian(output, num)
                    End If
                    Return output

                Case 4
                    Dim num = Convert.ToUInt32(val)
                    If indian Then
                        BinaryPrimitives.WriteUInt32LittleEndian(output, num)
                    Else
                        BinaryPrimitives.WriteUInt32BigEndian(output, num)
                    End If
                    Return output
                Case 8
                    Dim num = Convert.ToUInt64(val)
                    If indian Then
                        BinaryPrimitives.WriteUInt64LittleEndian(output, num)
                    Else
                        BinaryPrimitives.WriteUInt64BigEndian(output, num)
                    End If
                    Return output
                Case Else
                    Throw New Exception("unknow type with sizeof " & Marshal.SizeOf(GetType(T)))
            End Select

        End Function



        Public Shared Function FromBuffer(Of T As Structure)(ByVal buffer() As Byte, ByVal LittleEndian As Boolean) As T
            If LittleEndian Then
                Array.Reverse(buffer)
            End If
            Dim temp As New T()
            Dim size As Integer = Marshal.SizeOf(temp)
            Dim ptr As IntPtr = Marshal.AllocHGlobal(size)

            Marshal.Copy(buffer, 0, ptr, size)

            Dim ret As T = DirectCast(Marshal.PtrToStructure(ptr, temp.GetType()), T)
            Marshal.FreeHGlobal(ptr)

            Return ret
        End Function
        Public Shared Function PackBigEndianUInt32(ByVal value As UInteger) As Byte()
            Dim bytes() As Byte = BitConverter.GetBytes(value)
            If BitConverter.IsLittleEndian Then
                Array.Reverse(bytes)
            End If
            Return bytes
        End Function
        Public Shared Function UnpackUInt16(ByVal bytes() As Byte) As Integer
            Dim localBytes() As Byte = CType(bytes.Clone(), Byte())
            If Not BitConverter.IsLittleEndian Then
                Array.Reverse(localBytes)
            End If
            Return BitConverter.ToUInt16(localBytes, 0)
        End Function
        Public Shared Function Unpack(ByVal fmt As String, ByVal bytes() As Byte) As Object()
            If fmt.Length < 1 Then
                Throw New ArgumentException("String Cannot Empty")
            End If
            Dim LittleEndian As Boolean = False
            Dim totalByteLength As Integer = 0
            If fmt.StartsWith(">") Then
                LittleEndian = True
                fmt = fmt.Substring(1)
            ElseIf fmt.StartsWith("<") Then
                fmt = fmt.Substring(1)
            End If
            For Each c As Char In fmt.ToCharArray()
                Select Case c
                    Case "q"c, "Q"c
                        totalByteLength += 8
                    Case "i"c, "I"c
                        totalByteLength += 4
                    Case "h"c, "H"c
                        totalByteLength += 2
                    Case "b"c, "B"c, "x"c
                        totalByteLength += 1
                    Case Else
                        Throw New ArgumentException("Invalid Char In String")
                End Select
            Next c
            If bytes Is Nothing OrElse bytes.Length <> totalByteLength Then
                Throw New ArgumentException("Failed Unpack")

            End If

            Dim byteArrayPosition As Integer = 0
            Dim outputList As New List(Of Object)()
            For Each c As Char In fmt.ToCharArray()
                Select Case c
                    Case "q"c
                        Dim buf = New Byte(7) {}
                        Array.Copy(bytes, byteArrayPosition, buf, 0, 8)
                        Dim i = FromBuffer(Of Long)(buf, LittleEndian)
                        outputList.Add(i)
                        byteArrayPosition += 8
                    Case "Q"c
                        Dim buf = New Byte(7) {}
                        Array.Copy(bytes, byteArrayPosition, buf, 0, 8)
                        Dim i = FromBuffer(Of ULong)(buf, LittleEndian)
                        outputList.Add(i)
                        byteArrayPosition += 8
                    Case "l"c, "i"c
                        Dim buf = New Byte(3) {}
                        Array.Copy(bytes, byteArrayPosition, buf, 0, 4)
                        Dim i = FromBuffer(Of Integer)(buf, LittleEndian)
                        outputList.Add(i)
                        byteArrayPosition += 4
                    Case "L"c, "I"c
                        Dim buf = New Byte(3) {}
                        Array.Copy(bytes, byteArrayPosition, buf, 0, 4)
                        Dim i = FromBuffer(Of UInteger)(buf, LittleEndian)
                        outputList.Add(i)
                        byteArrayPosition += 4
                    Case "h"c
                        Dim buf = New Byte(1) {}
                        Array.Copy(bytes, byteArrayPosition, buf, 0, 2)
                        Dim i = FromBuffer(Of Short)(buf, LittleEndian)
                        outputList.Add(i)
                        byteArrayPosition += 2
                    Case "H"c
                        Dim buf = New Byte(1) {}
                        Array.Copy(bytes, byteArrayPosition, buf, 0, 2)
                        Dim i = FromBuffer(Of UShort)(buf, LittleEndian)
                        outputList.Add(i)
                        byteArrayPosition += 2
                    Case "b"c
                        Dim buf = New Byte(0) {}
                        Array.Copy(bytes, byteArrayPosition, buf, 0, 1)
                        Dim i = FromBuffer(Of SByte)(buf, LittleEndian)
                        outputList.Add(i)
                        byteArrayPosition += 1
                    Case "B"c
                        Dim buf = New Byte(0) {}
                        Array.Copy(bytes, byteArrayPosition, buf, 0, 1)
                        Dim i = FromBuffer(Of Byte)(buf, LittleEndian)
                        outputList.Add(i)
                        byteArrayPosition += 1
                    Case "x"c
                        byteArrayPosition += 1
                    Case Else
                        Throw New ArgumentException("FailedUnpack")
                End Select
            Next c
            Return outputList.ToArray()
        End Function


        Public Shared Function Pack(ByVal fmt As String, ByVal items() As Object) As Byte()
            Dim LittleEndian As Boolean = False
            If fmt.StartsWith("<") Then
                LittleEndian = True
            End If
            Dim outputBytes As New List(Of Byte)()
            For Each o As Object In items
                Dim theseBytes() As Byte = TypeAgnosticGetBytes(o, LittleEndian)
                outputBytes.AddRange(theseBytes)
            Next o
            Return outputBytes.ToArray()
        End Function
    End Class
End Namespace
