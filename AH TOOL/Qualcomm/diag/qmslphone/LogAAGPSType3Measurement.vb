Imports System
Imports System.Runtime.InteropServices

Namespace AH_Tools.Qmslphone

    Public Class LogAAGPSType3Measurement
        Inherits LogMessage
        <StructLayout(LayoutKind.Sequential, Pack:=1, Size:=16)>
        Public Structure LogAAGPSMeasurementHdrType3
            Public fcount As UInteger
            Public length As UShort
            Public version As Byte
            Public reserved As ULong
            Public number_svs As Byte
        End Structure

        <StructLayout(LayoutKind.Sequential, Pack:=1, Size:=38)>
        Public Structure LogAAGPSMeasurementType3
            Public sv_id As Byte
            Public health As Byte
            Public elevation As Byte
            Public azimuth As Byte
            Public snr As Short
            Public cno As Short
            Public latency_ms As UShort
            Public pre_int As Byte
            Public post_int As UShort
            Public millisecond As UInteger
            Public sub_millisecond As UInteger
            Public sv_time_unc As UShort
            Public sv_speed As Integer
            Public sv_speed_unc As UInteger
            Public meas_status As UInteger
            Public channel_state As Byte
            Public good_observations As Byte
            Public total_observations As Byte
            Public reserved As Integer
        End Structure

        Private Const hdrSize As Integer = 16
        Private Const recSize As Integer = 38
        Public ds As LogAAGPSMeasurementHdrType3
        Public dsSv As LogAAGPSMeasurementType3() = New LogAAGPSMeasurementType3(31) {}
        Private pinnedPacket As GCHandle
        Private p As IntPtr
        Private intptr_0 As IntPtr
        Private pAAGPS As IntPtr

        Public Sub New(msgVal As LogMessage)
            MyBase.New(msgVal.msgID, msgVal.message, displayRawVal:=False)
            Message = msgVal.message
            pinnedPacket = GCHandle.Alloc(Message, GCHandleType.Pinned)
            p = pinnedPacket.AddrOfPinnedObject()
            intptr_0 = New IntPtr(p.ToInt64() + 16L)
            pAAGPS = New IntPtr(intptr_0.ToInt64() + 16L)
            ds = CType(Marshal.PtrToStructure(intptr_0, GetType(LogAAGPSMeasurementHdrType3)), LogAAGPSMeasurementHdrType3)
            For i As Integer = 0 To ds.number_svs - 1
                Dim ptr As IntPtr = New IntPtr(pAAGPS.ToInt64() + i * 38)
                Dim reference As LogAAGPSMeasurementType3 = CType(Marshal.PtrToStructure(ptr, GetType(LogAAGPSMeasurementType3)), LogAAGPSMeasurementType3)
                dsSv(i) = reference
            Next
        End Sub

        Public Function getCNO() As Double
            Return getCNO(0)
        End Function

        Public Function getCNO(numSV As Integer) As Double
            If ds.number_svs > 0 Then
                Return dsSv(numSV).cno / 10.0
            End If
            Return 0.0
        End Function

        Public Function getGoodObsCnt() As Byte
            Return getGoodObsCnt(0)
        End Function

        Public Function getGoodObsCnt(numSV As Integer) As Byte
            If ds.number_svs > 0 Then
                Return dsSv(numSV).good_observations
            End If
            Return 0
        End Function

        Public Overrides Function ToString() As String
            Dim text As String = MyBase.ToString() & $"FCount: {ds.fcount}"
            For i = 0 To ds.number_svs - 1
                text = text & Environment.NewLine & $" SV: {dsSv(i).sv_id:00}" & $" CNO: {getCNO(i):0.00} "
            Next
            Return text
        End Function
    End Class
End Namespace
