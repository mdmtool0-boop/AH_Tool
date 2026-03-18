Imports System
Imports System.Runtime.InteropServices

Namespace AH_Tools.Qmslphone
    Public Class LogCGPSMeasurement
        Inherits LogMessage
        <StructLayout(LayoutKind.Sequential, Pack:=1, Size:=28)>
        Public Structure LogCGPSMeasurementHdrType
            Public version As Byte
            Public fcount As UInteger
            Public gps_week As UShort
            Public gps_ms As UInteger
            Public time_bias As UInteger
            Public time_unc As UInteger
            Public freq_bias As UInteger
            Public freq_unc As UInteger
            Public number_svs As Byte
        End Structure

        <StructLayout(LayoutKind.Sequential, Pack:=1, Size:=59)>
        Public Structure LogCGPSMeasurementType
            Public sv_id As Byte
            Public obs_state As Byte
            Public obs_cnt As Byte
            Public good_obs_cnt As Byte
            Public filter_n As Byte
            Public cno As Short
            Public latency As UShort
            Public pre_int As Byte
            Public post_int As UShort
            Public unfilt_ms As Integer
            Public unfilt_sm As Integer
            Public unfilt_time_unc As Integer
            Public unfilt_speed As Integer
            Public unfilt_speed_unc As Integer
            Public meas_status As Integer
            Public misc_status As Byte
            Public multipath_est As Integer
            Public azi_rad As Integer
            Public elev_rad As Integer
            Public carrier_phase_cycles As Integer
            Public carrier_phase_fract As UShort
            Public reserved As Integer
        End Structure

        Private Const hdrSize As Integer = 28
        Private Const recSize As Integer = 59

        Public ds As LogCGPSMeasurementHdrType
        Public dsSv As LogCGPSMeasurementType() = New LogCGPSMeasurementType(31) {}
        Private pinnedPacket As GCHandle
        Private p As IntPtr
        Private pCGPSHdr As IntPtr
        Private pCGPS As IntPtr

        Public Sub New(msgVal As LogMessage)
            MyBase.New(msgVal.msgID, msgVal.message, displayRawVal:=False)
            Message = msgVal.message
            pinnedPacket = GCHandle.Alloc(Message, GCHandleType.Pinned)
            p = pinnedPacket.AddrOfPinnedObject()
            pCGPSHdr = New IntPtr(p.ToInt64() + 16L)
            pCGPS = New IntPtr(pCGPSHdr.ToInt64() + 28L)
            ds = CType(Marshal.PtrToStructure(pCGPSHdr, GetType(LogCGPSMeasurementHdrType)), LogCGPSMeasurementHdrType)
            For i As Integer = 0 To ds.number_svs - 1
                Dim ptr As IntPtr = New IntPtr(pCGPS.ToInt64() + i * 59)
                Dim reference As LogCGPSMeasurementType = CType(Marshal.PtrToStructure(ptr, GetType(LogCGPSMeasurementType)), LogCGPSMeasurementType)
                dsSv(i) = reference
            Next
        End Sub

        Public Function getCNO() As Double
            Return getCNO(0)
        End Function

        Public Function getCNO(svNum As Integer) As Double
            If ds.number_svs > svNum Then
                Dim num As Double = dsSv(svNum).cno
                Return num / 100.0
            End If
            Return 0.0
        End Function

        Public Function getSVID(svNum As Integer) As Integer
            If ds.number_svs > svNum Then
                Return dsSv(svNum).sv_id
            End If
            Return 0
        End Function

        Public Function getGoodObsCnt() As Byte
            Return getGoodObsCnt(0)
        End Function

        Public Function getGoodObsCnt(svNum As Integer) As Byte
            If ds.number_svs > svNum Then
                Return dsSv(svNum).good_obs_cnt
            End If
            Return 0
        End Function

        Public Overrides Function ToString() As String
            Dim text As String = MyBase.ToString() & $"FCount: {ds.fcount}"
            For i = 0 To ds.number_svs - 1
                text = text & Environment.NewLine & $" SV: {getSVID(i):00}" & $" CNO: {getCNO(i):0.00} "
            Next
            Return text
        End Function
    End Class
End Namespace
