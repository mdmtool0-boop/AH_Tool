
Imports AH_Tools.AH_Tools.Mediatek.library.DA

Namespace AH_Tools.Mediatek.library
    Public Class PMT
        Public Class PtResident
            Public name() As Byte
            Public size As ULong
            Public part_id As ULong
            Public offset As ULong
            Public mask_flags As ULong

            Public Sub New(ByVal data() As Byte)
                Dim sh As New Structhelper(data)
                name = sh.bytes(64)
                size = sh.qword()
                part_id = sh.qword()
                offset = sh.qword()
                mask_flags = sh.qword()
            End Sub
        End Class
        Public Class PtInfo
            Public sequencenumber As Byte
            Public tool_or_sd_update As Byte
            Public mirror_pt_dl As Byte
            Public mirror_pt_has_space As Byte
            Public pt_changed As Byte
            Public pt_has_space As Byte

            Public Sub New(ByVal data() As Byte)
                Dim sh As New Structhelper(data)
                sequencenumber = sh.bytes(1)(0)
                tool_or_sd_update = sh.bytes(1)(0)
                Dim tmp As Byte = sh.bytes(1)(0)
                mirror_pt_dl = CByte((tmp >> 4) And &HF)
                mirror_pt_has_space = CByte(tmp And &HF)
                tmp = sh.bytes(1)(0)
                pt_changed = CByte((tmp >> 4) And &HF)
                pt_has_space = CByte(tmp And &HF)
            End Sub
        End Class
    End Class
End Namespace
