Imports System
Imports System.Runtime.InteropServices

Namespace AH_Tools.Qmslphone
    Public Class LogLTEAntCorrelation
        Inherits LogMessage
        <StructLayout(LayoutKind.Sequential, Pack:=1, Size:=20)>
        Public Structure LogLTEAntCorrelationType
            Public verServSubframeFrameRes As UInteger
            Public rssiRx0 As Integer
            Public rssiRx1 As Integer
            Public rssiCombined As Integer
            Public resNumRecords As UInteger
        End Structure

        <StructLayout(LayoutKind.Sequential, Pack:=1, Size:=12)>
        Public Structure LogLTEAntCorrelationRecordType
            Public txAntRes As UInteger
            Public antCorrReal As Integer
            Public antCorrImag As Integer
        End Structure

        Private Const lteAntCorrSize As Integer = 20
        Private Const lteAntCorrRecordSize As Integer = 12
        Private Const maxlteAntCorrRecords As Integer = 4
        Public logLTEAntCorrelationType_0 As LogLTEAntCorrelationType
        Public LTEAntCorrRecord As LogLTEAntCorrelationRecordType() = New LogLTEAntCorrelationRecordType(3) {}
        Private pinnedPacket As GCHandle
        Private p As IntPtr
        Private intptr_0 As IntPtr
        Private intptr_1 As IntPtr

        Public Sub New(msgVal As LogMessage)
            MyBase.New(msgVal.msgID, msgVal.message, displayRawVal:=False)
            Message = msgVal.message
            pinnedPacket = GCHandle.Alloc(Message, GCHandleType.Pinned)
            p = pinnedPacket.AddrOfPinnedObject()
            intptr_0 = New IntPtr(p.ToInt64() + 16L)
            intptr_1 = New IntPtr(intptr_0.ToInt64() + 20L)
            logLTEAntCorrelationType_0 = CType(Marshal.PtrToStructure(intptr_0, GetType(LogLTEAntCorrelationType)), LogLTEAntCorrelationType)
            Dim numRecords As Integer = getNumRecords()
            ReDim LTEAntCorrRecord(numRecords - 1)
            For i As Integer = 0 To numRecords - 1
                Dim ptr As IntPtr = New IntPtr(intptr_1.ToInt64() + i * 12)
                Dim reference As LogLTEAntCorrelationRecordType = CType(Marshal.PtrToStructure(ptr, GetType(LogLTEAntCorrelationRecordType)), LogLTEAntCorrelationRecordType)
                LTEAntCorrRecord(i) = reference
            Next
        End Sub

        Public Function getNumRecords() As Integer
            Return Convert.ToInt16(logLTEAntCorrelationType_0.resNumRecords >> 30)
        End Function

        Public Function getRssi(antenna As Integer) As Double
            Dim value = If(antenna <> 0, Convert.ToDouble(logLTEAntCorrelationType_0.rssiRx1) / Convert.ToDouble(Math.Pow(2.0, 24.0)), Convert.ToDouble(logLTEAntCorrelationType_0.rssiRx0) / Convert.ToDouble(Math.Pow(2.0, 24.0)))
            Return Math.Round(value, 2)
        End Function

        Public Function getPhase() As Double
            Dim num = 0.0
            Dim num2 = Convert.ToDouble(LTEAntCorrRecord(0).antCorrReal)
            Dim num3 = Convert.ToDouble(LTEAntCorrRecord(0).antCorrImag)
            If num2 = 0.0 Then
                num = If(Not num3 >= 0.0, 4.71238898038469, Math.PI / 2.0)
            Else
                num = Math.Atan(Math.Abs(num3) / Math.Abs(num2))
                If num2 < 0.0 AndAlso num3 >= 0.0 Then
                    num = Math.PI - num
                ElseIf num2 < 0.0 AndAlso num3 < 0.0 Then
                    num = Math.PI + num
                ElseIf num2 > 0.0 AndAlso num3 < 0.0 Then
                    num = Math.PI * 2.0 - num
                End If
            End If
            Return num
        End Function

        Public Function getAntCorrReal() As Integer
            Return LTEAntCorrRecord(0).antCorrReal
        End Function

        Public Function getAntCorrImag() As Integer
            Return LTEAntCorrRecord(0).antCorrImag
        End Function
    End Class
End Namespace
