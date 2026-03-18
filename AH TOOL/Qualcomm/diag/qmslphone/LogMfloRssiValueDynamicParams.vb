Imports System
Imports System.Runtime.InteropServices

Namespace AH_Tools.Qmslphone
    Public Class LogMfloRssiValueDynamicParams
        Inherits LogMessage
        <StructLayout(LayoutKind.Sequential, Pack:=1, Size:=8)>
        Public Structure MfloRssiValueDynamicParamsType
            Public Interrupt_type As Byte
            Public reserved1 As UShort
            Public reserved2 As Byte
            Public rssi_int_part As UShort
            Public rssi_fract_part As Byte
            Public rssi_value_positive As Byte
        End Structure

        Private Const logSize As Integer = 8
        Public ds As MfloRssiValueDynamicParamsType
        Private pinnedPacket As GCHandle
        Private p As IntPtr

        Public Sub New(msgVal As LogMessage)
            MyBase.New(msgVal.msgID, msgVal.message, displayRawVal:=False)
            pinnedPacket = GCHandle.Alloc(message, GCHandleType.Pinned)
            p = pinnedPacket.AddrOfPinnedObject()
            p = New IntPtr(p.ToInt64() + 16L)
            ds = CType(Marshal.PtrToStructure(p, GetType(MfloRssiValueDynamicParamsType)), MfloRssiValueDynamicParamsType)
        End Sub

        Public Overrides Function ToString() As String
            Return MyBase.ToString() & String.Format(" RSSI: {0}{1}.{2}", If(ds.rssi_value_positive <> 0, "", "-"), ds.rssi_int_part, ds.rssi_fract_part)
        End Function
    End Class
End Namespace
