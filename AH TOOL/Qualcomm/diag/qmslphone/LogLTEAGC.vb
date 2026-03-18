Imports System
Imports System.Runtime.InteropServices

Namespace AH_Tools.Qmslphone
    Public Class LogLTEAGC
        Inherits LogMessage
        <StructLayout(LayoutKind.Sequential, Pack:=1, Size:=8)>
        Public Structure LogLTEAGCType
            Public uint_0 As UInteger
            Public second32bits As UInteger
        End Structure

        Private Const lteAgcLogSize As Integer = 8
        Public logLTEAGCType_0 As LogLTEAGCType
        Private pinnedPacket As GCHandle
        Private p As IntPtr
        Private intptr_0 As IntPtr

        Public Sub New(msgVal As LogMessage)
            MyBase.New(msgVal.msgID, msgVal.message, displayRawVal:=False)
            Message = msgVal.message
            pinnedPacket = GCHandle.Alloc(Message, GCHandleType.Pinned)
            p = pinnedPacket.AddrOfPinnedObject()
            intptr_0 = New IntPtr(p.ToInt64() + 16L)
            logLTEAGCType_0 = CType(Marshal.PtrToStructure(intptr_0, GetType(LogLTEAGCType)), LogLTEAGCType)
        End Sub

        Public Function getRxPath() As Integer
            Dim num As ULong = logLTEAGCType_0.uint_0 << 9
            num >>= 31
            Dim num2 As Integer = Convert.ToInt16(num)
            Dim array = BitConverter.GetBytes(logLTEAGCType_0.uint_0)
            If BitConverter.IsLittleEndian Then
                array = ReverseBytes(array)
            End If
            If (array(1) And &H40) > 0 Then
                Return 1
            End If
            Return 0
        End Function

        Public Function getRssi() As Double
            Dim bytes = BitConverter.GetBytes(logLTEAGCType_0.second32bits)
            If BitConverter.IsLittleEndian Then
                bytes = ReverseBytes(bytes)
            End If
            Return 0.0
        End Function

        Private Function ReverseBytes(inArray As Byte()) As Byte()
            Dim num = inArray.Length - 1
            For i As Integer = 0 To inArray.Length / 2 - 1
                Dim b = inArray(i)
                inArray(i) = inArray(num)
                inArray(num) = b
                num -= 1
            Next
            Return inArray
        End Function
    End Class
End Namespace
