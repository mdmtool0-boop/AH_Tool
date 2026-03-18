Imports System
Imports System.Runtime.InteropServices

Namespace AH_Tools.Qmslphone
    Public Class LogMessage
        Inherits AsyncMessage
        <StructLayout(LayoutKind.Sequential, Pack:=1, Size:=16)>
        Public Structure LogMeasurementHdrType
            Public cmdCode As Byte
            Public more As Byte
            Public length As UShort
            Public length2 As UShort
            Public logCode As UShort
            Public timeStamp As ULong
        End Structure

        Protected Const logHdrSize As Integer = 16
        Private Const HeaderLen As Integer = 16
        Private pinnedPacket As GCHandle
        Private p As IntPtr
        Public logHdr As LogMeasurementHdrType
        Private displayRaw As Boolean
        Public Sub New(logCodeVal As UShort, messageVal As Byte())
            MyBase.New(logCodeVal, messageVal)
            displayRaw = True
            overlayStructure(logCodeVal, messageVal)
        End Sub

        Public Sub New(logCodeVal As UShort, messageVal As Byte(), displayRawVal As Boolean)
            MyBase.New(logCodeVal, messageVal)
            displayRaw = displayRawVal
            overlayStructure(logCodeVal, messageVal)
        End Sub

        Private Sub overlayStructure(logCodeVal As UShort, messageVal As Byte())
            pinnedPacket = GCHandle.Alloc(messageVal, GCHandleType.Pinned)
            p = pinnedPacket.AddrOfPinnedObject()
            logHdr = CType(Marshal.PtrToStructure(p, GetType(LogMeasurementHdrType)), LogMeasurementHdrType)
        End Sub

        Public Function getPayloadByte(stIndex As Integer) As Byte
            Return message(stIndex + 16)
        End Function

        Public Function getPayloadShort(stIndex As Integer) As Short
            Return getShort(stIndex + 16)
        End Function

        Public Function getPayloadWord(stIndex As Integer) As UShort
            Return getWord(stIndex + 16)
        End Function

        Public Function getPayloadUint32(stIndex As Integer) As UInteger
            Return method_0(stIndex + 16)
        End Function

        Public Function getPayloadUint64(stIndex As Integer) As ULong
            Return method_1(stIndex + 16)
        End Function

        Public Function getTimeStamp() As String
            Dim num As Double = logHdr.timeStamp >> 16
            num *= 1.0 / 800.0
            Dim num2 As Integer = num / 86400.0
            num -= num2 * 86400.0
            Dim num3 As Integer = num / 3600.0
            num -= num3 * 3600.0
            Dim num4 As Integer = num / 60.0
            num -= num4 * 60.0
            Return $"{num3:00}:{num4:00}:{num:00.000}"
        End Function

        Public Overrides Function ToString() As String
            Dim text As String = $"0x{logHdr.logCode:X} {getTimeStamp()} "
            If displayRaw Then
                Return text & MyBase.ToString()
            End If
            Return text
        End Function
    End Class
End Namespace
