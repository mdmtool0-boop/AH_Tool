Imports System.IO
Imports System.Security.Cryptography
Imports System.Text
Imports AH_Tools.ColokToolUI
Public Class SECCFG_STATUSS
    Public Shared SEC_CFG_COMPLETE_NUM As Integer = &H43434343
    Public Shared SEC_CFG_INCOMPLETE_NUM As Integer = &H49494949
End Class
Public Class SECCFG_ATTRR
    Public Const ATTR_LOCK As Integer = &H6000
    Public Const ATTR_VERIFIED As Integer = &H6001
    Public Const ATTR_CUSTOM As Integer = &H6002
    Public Const ATTR_MP_DEFAULT As Integer = &H6003
    Public Const ATTR_DEFAULT As Integer = &H33333333
    Public Const ATTR_UNLOCK As Integer = &H44444444
End Class
Public Class SIU_STATUS
    Public Const UBOOT_UPDATED_BY_SIU As Integer = &H1
    Public Const BOOT_UPDATED_BY_SIU As Integer = &H10
    Public Const RECOVERY_UPDATED_BY_SIU As Integer = &H100
    Public Const SYSTEM_UPDATED_BY_SIU As Integer = &H1000
End Class
Public Class ROM_TYPE
    Public Const NORMAL_ROM As Integer = &H1
    Public Const YAFFS_IMG As Integer = &H8
End Class
Public Class SEC_IMG_ATTR
    Public Shared ATTR_SEC_IMG_UPDATE As Integer() = {&H10}
    Public Shared ATTR_SEC_IMG_COMPLETE As Integer = &H43434343
    Public Shared ATTR_SEC_IMG_INCOMPLETE As Integer = &H49494949
    Public Shared ATTR_SEC_IMG_FORCE_UPDATE As Integer = &H46464646
End Class
Public Class seccfgV4
    Public hwtype As String
    Public mtk As Integer
    Public magic As Integer
    Public seccfg_ver As Integer
    Public seccfg_size As Integer
    Public lock_state As Integer
    Public critical_lock_state As Integer
    Public sboot_runtime As Integer
    Public endflag As Integer
    Public hash As Byte()
    Public hwc As hwcrypto
    Public Sub New(hwc As hwcrypto)
        hwtype = String.Empty
        Me.hwc = hwc
        mtk = 0
        magic = &H4D4D4D4D
        seccfg_ver = 0
        seccfg_size = 0
        lock_state = 0
        critical_lock_state = 0
        sboot_runtime = 0
        endflag = &H45454545
        hash = New Byte(-1) {}
    End Sub
    Public Function parse(data As Byte()) As Boolean
        Console.WriteLine("StructhelperIo")
        Dim rf = New StructhelperIo(New MemoryStream(data))
        magic = rf.dword()
        seccfg_ver = rf.dword()
        seccfg_size = rf.dword()
        lock_state = rf.dword()
        critical_lock_state = rf.dword()
        sboot_runtime = rf.dword()
        endflag = rf.dword()
        rf.seek(seccfg_size - &H20)
        hash = rf.bytes(&H20)
        If magic <> &H4D4D4D4D OrElse endflag <> &H45454545 Then
            Return False
        End If
        Console.WriteLine("sej_sec_cfg_sw")
        Dim seccfg_data = BitConverter.GetBytes(magic).Concat(BitConverter.GetBytes(seccfg_ver)).Concat(BitConverter.GetBytes(seccfg_size)).Concat(BitConverter.GetBytes(lock_state)).Concat(BitConverter.GetBytes(critical_lock_state)).Concat(BitConverter.GetBytes(sboot_runtime)).Concat(BitConverter.GetBytes(&H45454545)).ToArray()
        Dim hashle = SHA256.Create().ComputeHash(seccfg_data)
        Dim dec_hash = hwc.sej.sej_sec_cfg_sw(hash, False)
        Console.WriteLine("dec_hash")
        Console.WriteLine(ByteArrayToString(dec_hash))
        If hashle.SequenceEqual(dec_hash) Then
            hwtype = "SW"
        Else
            dec_hash = hwc.sej.sej_sec_cfg_hw(hash, False)
            If hashle.SequenceEqual(dec_hash) Then
                hwtype = "V2"
            Else
                dec_hash = hwc.sej.sej_sec_cfg_hw_V3(hash, False)
                If hashle.SequenceEqual(dec_hash) Then
                    hwtype = "V3"
                Else
                    Return False
                End If
            End If
        End If
        Console.WriteLine("hwtype")
        Console.WriteLine(hwtype)
        Return True
    End Function
    Public Function create_oppocfg(Optional lockflag As String = "unlock") As (Boolean, Byte())
        If Equals(lockflag, "unlock") Then
            lock_state = 3
            critical_lock_state = 1
        ElseIf Equals(lockflag, "lock") Then
            lock_state = 1
            critical_lock_state = 0
        End If
        Dim seccfg_data = BitConverter.GetBytes(magic).Concat(BitConverter.GetBytes(seccfg_ver)).Concat(BitConverter.GetBytes(seccfg_size)).Concat(BitConverter.GetBytes(lock_state)).Concat(BitConverter.GetBytes(critical_lock_state)).Concat(BitConverter.GetBytes(sboot_runtime)).Concat(BitConverter.GetBytes(&H45454545)).ToArray()
        Dim dec_hash = SHA256.Create().ComputeHash(seccfg_data)
        Dim enc_hash = New Byte(-1) {}
        If Equals(hwtype, "SW") Then
            enc_hash = hwc.sej.sej_sec_cfg_sw(dec_hash, True)
        ElseIf Equals(hwtype, "V2") Then
            enc_hash = hwc.sej.sej_sec_cfg_hw(dec_hash, True)
        ElseIf Equals(hwtype, "V3") Then
            enc_hash = hwc.sej.sej_sec_cfg_hw_V3(dec_hash, True)
        End If
        Dim data = seccfg_data.Concat(enc_hash).ToArray()
        While data.Length Mod &H200 <> 0
            data = data.Concat(New Byte() {&H0}).ToArray()
        End While
        Return (True, data)
    End Function

    Public Function create(Optional lockflag As String = "unlock") As (Boolean, Byte())
        If Equals(lockflag, "lock") AndAlso lock_state = 1 Then
            RichLogs("Failed", Color.Red, True, True)
            RichLogs("Device is already locked...", Color.GreenYellow, True, True)
            Return (False, Nothing)
        ElseIf Equals(lockflag, "unlock") AndAlso lock_state = 3 Then
            RichLogs("Failed", Color.Red, True, True)
            RichLogs("Device is already unlocked...", Color.GreenYellow, True, True)
            Return (False, Nothing)
        End If
        If Equals(lockflag, "unlock") Then
            lock_state = 3
            critical_lock_state = 1
        ElseIf Equals(lockflag, "lock") Then
            lock_state = 1
            critical_lock_state = 0
        End If
        Dim seccfg_data = BitConverter.GetBytes(magic).Concat(BitConverter.GetBytes(seccfg_ver)).Concat(BitConverter.GetBytes(seccfg_size)).Concat(BitConverter.GetBytes(lock_state)).Concat(BitConverter.GetBytes(critical_lock_state)).Concat(BitConverter.GetBytes(sboot_runtime)).Concat(BitConverter.GetBytes(&H45454545)).ToArray()
        Dim dec_hash = SHA256.Create().ComputeHash(seccfg_data)
        Dim enc_hash = New Byte(-1) {}
        If Equals(hwtype, "SW") Then
            enc_hash = hwc.sej.sej_sec_cfg_sw(dec_hash, True)
        ElseIf Equals(hwtype, "V2") Then
            enc_hash = hwc.sej.sej_sec_cfg_hw(dec_hash, True)
        ElseIf Equals(hwtype, "V3") Then
            enc_hash = hwc.sej.sej_sec_cfg_hw_V3(dec_hash, True)
        End If
        Dim data = seccfg_data.Concat(enc_hash).ToArray()
        While data.Length Mod &H200 <> 0
            data = data.Concat(New Byte() {&H0}).ToArray()
        End While
        Return (True, data)
    End Function
End Class
Public Class seccfgV3
    Private data As Byte()
    Private org_data As Byte()
    Private info As Byte()
    Private magic As Integer
    Private seccfg_ver As Integer
    Private seccfg_size As Integer
    Private seccfg_enc_len As Integer
    Private seccfg_enc_offset As Integer
    Private endflag As Integer
    Private sw_sec_lock_try As Byte
    Private sw_sec_lock_done As Byte
    Private page_size As Short
    Private page_count As Integer
    Private imginfo As Byte()
    Private siu_status As Integer
    Private seccfg_status As Integer
    Private seccfg_attr As Integer
    Private seccfg_ext As Byte()
    Public hwc As hwcrypto
    Public hwtype As String
    Public Sub New(hwc As hwcrypto)
        Me.hwc = hwc
        info = Encoding.ASCII.GetBytes("AND_SECCFG_v" & Microsoft.VisualBasic.Constants.vbNullChar & Microsoft.VisualBasic.Constants.vbNullChar & Microsoft.VisualBasic.Constants.vbNullChar & Microsoft.VisualBasic.Constants.vbNullChar)
        magic = &H4D4D4D4D
        seccfg_ver = 3
        seccfg_size = &H1860
        seccfg_enc_len = &H1000000
        seccfg_enc_offset = 0
        endflag = &H45454545
        sw_sec_lock_try = 0
        sw_sec_lock_done = 0
        page_size = 0
        page_count = 0
        imginfo = New Byte(2079) {}
        siu_status = 0
        seccfg_status = SECCFG_STATUSS.SEC_CFG_COMPLETE_NUM
        seccfg_attr = SECCFG_ATTRR.ATTR_DEFAULT
        seccfg_ext = New Byte(4099) {}
        hwtype = String.Empty
    End Sub
    Public Sub setotp(hwc As hwcrypto)

    End Sub
    Public Function parse(didata As Byte()) As Boolean
        If Not data.Take(&H10).SequenceEqual(Encoding.ASCII.GetBytes("AND_SECCFG_v" & Microsoft.VisualBasic.Constants.vbNullChar & Microsoft.VisualBasic.Constants.vbNullChar & Microsoft.VisualBasic.Constants.vbNullChar & Microsoft.VisualBasic.Constants.vbNullChar)) Then
            Return False
        End If
        Console.WriteLine("start struct")
        Dim rf = New StructhelperIo(New MemoryStream(didata))
        info = rf.bytes(&H10)
        magic = rf.dword()
        seccfg_ver = rf.dword()
        seccfg_size = rf.dword()
        seccfg_enc_offset = rf.dword()
        seccfg_enc_len = rf.dword()
        sw_sec_lock_try = rf.bytes(1)(0)
        sw_sec_lock_done = rf.bytes(1)(0)
        page_size = rf._short()
        page_count = rf.dword()
        data = rf.bytes(seccfg_size - &H2C - 4)
        endflag = rf.dword()
        If magic <> &H4D4D4D4D OrElse endflag <> &H45454545 Then
            Console.WriteLine("Unknown V3 seccfg structure !")
            Return False
        End If
        Console.WriteLine("sej_sec_cfg_sw")
        Dim ret = hwc.sej.sej_sec_cfg_sw(data, False)
        Dim resp = New List(Of Byte()) From {
                BitConverter.GetBytes(&H49494949),
                BitConverter.GetBytes(&H43434343),
                New Byte() {&H0, &H0, &H0, &H0}
            }
        Console.WriteLine("hwtype")
        If Not resp.Any(Function(x) x.SequenceEqual(ret.Take(4).ToArray())) Then
            ret = hwc.sej.sej_sec_cfg_hw_V3(data, False)
            If Not resp.Any(Function(x) x.SequenceEqual(ret.Take(4).ToArray())) Then
                ret = hwc.sej.sej_sec_cfg_hw(data, False)
                If Not resp.Any(Function(x) x.SequenceEqual(ret.Take(4).ToArray())) Then
                    Console.WriteLine("Unknown V3 seccfg encryption !")
                    Return False
                Else
                    hwtype = "V3"
                End If
            Else
                hwtype = "V2"
            End If
        Else
            hwtype = "SW"
        End If
        Console.WriteLine("start 2")
        org_data = ret
        Dim ed = New StructhelperIo(New MemoryStream(ret))
        For i = 0 To 19
            imginfo = imginfo.Concat(ed.bytes(&H68)).ToArray()
        Next
        siu_status = ed.dword()
        seccfg_status = ed.dword()
        If seccfg_status <> SECCFG_STATUSS.SEC_CFG_COMPLETE_NUM AndAlso seccfg_status <> SECCFG_STATUSS.SEC_CFG_INCOMPLETE_NUM Then
            Return False
        End If
        seccfg_attr = ed.dword()
        If seccfg_attr <> SECCFG_ATTRR.ATTR_DEFAULT AndAlso seccfg_attr <> SECCFG_ATTRR.ATTR_UNLOCK AndAlso seccfg_attr <> SECCFG_ATTRR.ATTR_MP_DEFAULT AndAlso seccfg_attr <> SECCFG_ATTRR.ATTR_LOCK AndAlso seccfg_attr <> SECCFG_ATTRR.ATTR_CUSTOM AndAlso seccfg_attr <> SECCFG_ATTRR.ATTR_VERIFIED Then
            Return False
        End If
        seccfg_ext = ed.bytes(&H1000 + 4)
        Return True
    End Function
    Public Function create(Optional lockflag As String = "unlock") As (Boolean, Byte())
        Dim seccfg_attr_new = SECCFG_ATTRR.ATTR_DEFAULT
        If Equals(lockflag, "unlock") Then
            seccfg_enc_len = &H7F20000
            seccfg_attr_new = SECCFG_ATTRR.ATTR_UNLOCK
        ElseIf Equals(lockflag, "lock") Then
            seccfg_enc_len = &H1000000
            seccfg_attr_new = SECCFG_ATTRR.ATTR_DEFAULT
        End If
        If Equals(lockflag, "lock") AndAlso seccfg_attr <> SECCFG_ATTRR.ATTR_UNLOCK Then
            RichLogs("Failed", Color.Red, True, True)
            Return (False, Nothing)
        ElseIf Equals(lockflag, "unlock") AndAlso seccfg_attr <> SECCFG_ATTRR.ATTR_DEFAULT AndAlso seccfg_attr <> SECCFG_ATTRR.ATTR_MP_DEFAULT AndAlso seccfg_attr <> SECCFG_ATTRR.ATTR_CUSTOM AndAlso seccfg_attr <> SECCFG_ATTRR.ATTR_VERIFIED AndAlso seccfg_attr <> SECCFG_ATTRR.ATTR_LOCK Then
            RichLogs("Failed", Color.Red, True, True)
            Return (False, Nothing)
        End If
        Dim data = New Byte(-1) {}
        Dim wf = New MemoryStream(data)
        wf.Write(info, 0, info.Length)
        wf.Write(BitConverter.GetBytes(magic), 0, 4)
        wf.Write(BitConverter.GetBytes(seccfg_ver), 0, 4)
        wf.Write(BitConverter.GetBytes(seccfg_size), 0, 4)
        wf.Write(BitConverter.GetBytes(seccfg_enc_offset), 0, 4)
        wf.Write(BitConverter.GetBytes(seccfg_enc_len), 0, 4)
        wf.Write(BitConverter.GetBytes(sw_sec_lock_try), 0, 1)
        wf.Write(BitConverter.GetBytes(sw_sec_lock_done), 0, 1)
        wf.Write(BitConverter.GetBytes(page_size), 0, 2)
        wf.Write(BitConverter.GetBytes(page_count), 0, 4)
        Dim ed = New MemoryStream()
        For i = 0 To 19
            ed.Write(imginfo.Skip(i * &H68).Take(&H68).ToArray(), 0, imginfo.Length)
        Next
        ed.Write(BitConverter.GetBytes(siu_status), 0, 4)
        ed.Write(BitConverter.GetBytes(seccfg_status), 0, 4)
        ed.Write(BitConverter.GetBytes(seccfg_attr_new), 0, 4)
        ed.Write(seccfg_ext, 0, seccfg_ext.Length)
        data = ed.GetBuffer()
        If Equals(hwtype, "SW") Then
            data = hwc.sej.sej_sec_cfg_sw(data, True)
        ElseIf Equals(hwtype, "V2") Then
            data = hwc.sej.sej_sec_cfg_hw(data, True)
        ElseIf Equals(hwtype, "V3") Then
            data = hwc.sej.sej_sec_cfg_hw_V3(data, True)
        Else
            RichLogs("Failed", Color.Red, True, True)
            Return (False, Nothing)
        End If
        wf.Write(data, 0, data.Length)
        wf.Write(BitConverter.GetBytes(endflag), 0, 4)
        data = wf.GetBuffer()
        While data.Length Mod &H200 <> 0
            data = data.Concat(New Byte() {&H0}).ToArray()
        End While
        Return (True, data)
    End Function
End Class
Public Class StructhelperIo
    Private pos As Integer = 0
    Private data As MemoryStream
    Private direction As String
    Public Sub New(Optional data As MemoryStream = Nothing, Optional direction As String = "little")
        Me.data = data
        Me.direction = direction
    End Sub

    Public Sub setdata(data As MemoryStream, Optional pos As Integer = 0)
        Me.pos = pos
        Me.data = data
    End Sub

    Public Function qword() As Long
        Dim dat = New Byte(7) {}
        data.Read(dat, 0, 8)
        Return BitConverter.ToInt64(dat, 0)
    End Function

    Public Function dword() As Integer
        Dim dat = New Byte(3) {}
        data.Read(dat, 0, 4)
        Return BitConverter.ToInt32(dat, 0)
    End Function

    Public Function dwords(Optional dwordss As Integer = 1) As Integer()
        Dim dat = New Integer(dwordss - 1) {}
        For i As Integer = 0 To dwordss - 1
            Dim buf = New Byte(3) {}
            data.Read(buf, 0, 4)
            dat(i) = BitConverter.ToInt32(buf, 0)
        Next
        Return dat
    End Function

    Public Function _short() As Short
        Dim dat = New Byte(1) {}
        data.Read(dat, 0, 2)
        Return BitConverter.ToInt16(dat, 0)
    End Function

    Public Function shorts(shortss As Integer) As Short()
        Dim dat = New Short(shortss - 1) {}
        For i As Integer = 0 To shortss - 1
            Dim buf = New Byte(1) {}
            data.Read(buf, 0, 2)
            dat(i) = BitConverter.ToInt16(buf, 0)
        Next
        Return dat
    End Function

    Public Function bytes(Optional rlen As Integer = 1) As Byte()
        Dim dat = New Byte(rlen - 1) {}
        data.Read(dat, 0, rlen)
        Return dat
    End Function

    Public Function _string(Optional rlen As Integer = 1) As String
        Dim dat = New Byte(rlen - 1) {}
        data.Read(dat, 0, rlen)
        Return Encoding.ASCII.GetString(dat)
    End Function

    Public Function getpos() As Integer
        Return data.Position
    End Function

    Public Sub seek(pos As Integer)
        data.Seek(pos, SeekOrigin.Begin)
    End Sub
End Class