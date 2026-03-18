Imports System
Imports System.Runtime.InteropServices

Namespace AH_Tools.Qmslphone
    Public Class LogGPSDemodulationSoftDecisions
        Inherits LogMessage
        <StructLayout(LayoutKind.Sequential, Pack:=1, Size:=49)>
        Public Structure LogGpsDemodSoftDecisionsType
            Public versionId As Byte
            Public sv_id As Byte
            Public w_DemodId As UShort
            Public bitId As UInteger
            <MarshalAs(UnmanagedType.ByValArray, SizeConst:=20)>
            Public softDecisions As Short()
            Public numBits As Byte
        End Structure

        Private Const structSize As Integer = 49
        Private Const NUM_SOFT_DECISIONS As Integer = 20
        Public ds As LogGpsDemodSoftDecisionsType
        Private pinnedPacket As GCHandle
        Private p As IntPtr

        Public Sub New(msgVal As LogMessage)
            MyBase.New(msgVal.msgID, msgVal.message, displayRawVal:=False)
            Message = msgVal.message
            pinnedPacket = GCHandle.Alloc(Message, GCHandleType.Pinned)
            p = pinnedPacket.AddrOfPinnedObject()
            p = New IntPtr(p.ToInt64() + 16L)
        End Sub

        Public Function getNumBits() As Byte
            Return ds.numBits
        End Function

        Public Function getSoftDecisionArray() As Short()
            Dim array = New Short(19) {}
            Dim numBits As Integer = ds.numBits
            For i = 0 To numBits - 1
                array(i) = ds.softDecisions(i)
            Next
            Return array
        End Function
    End Class
End Namespace
