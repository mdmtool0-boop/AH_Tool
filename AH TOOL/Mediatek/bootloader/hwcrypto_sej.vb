Imports System.IO
Imports System.Text
Imports AH_Tools.ColokToolUI
Public Module Constants
    Public Const AES_CBC_MODE As Integer = 1
    Public Const AES_SW_KEY As Integer = 0
    Public Const AES_HW_KEY As Integer = 1
    Public Const AES_HW_WRAP_KEY As Integer = 2
    Public Const AES_KEY_128 As Integer = 16
    Public Const AES_KEY_256 As Integer = 32

    Public regval As Dictionary(Of String, Integer) = New Dictionary(Of String, Integer) From {
    {"HACC_CON", &H0},
    {"HACC_ACON", &H4},
    {"HACC_ACON2", &H8},
    {"HACC_ACONK", &HC},
    {"HACC_ASRC0", &H10},
    {"HACC_ASRC1", &H14},
    {"HACC_ASRC2", &H18},
    {"HACC_ASRC3", &H1C},
    {"HACC_AKEY0", &H20},
    {"HACC_AKEY1", &H24},
    {"HACC_AKEY2", &H28},
    {"HACC_AKEY3", &H2C},
    {"HACC_AKEY4", &H30},
    {"HACC_AKEY5", &H34},
    {"HACC_AKEY6", &H38},
    {"HACC_AKEY7", &H3C},
    {"HACC_ACFG0", &H40},
    {"HACC_ACFG1", &H44},
    {"HACC_ACFG2", &H48},
    {"HACC_ACFG3", &H4C},
    {"HACC_AOUT0", &H50},
    {"HACC_AOUT1", &H54},
    {"HACC_AOUT2", &H58},
    {"HACC_AOUT3", &H5C},
    {"HACC_SW_OTP0", &H60},
    {"HACC_SW_OTP1", &H64},
    {"HACC_SW_OTP2", &H68},
    {"HACC_SW_OTP3", &H6C},
    {"HACC_SW_OTP4", &H70},
    {"HACC_SW_OTP5", &H74},
    {"HACC_SW_OTP6", &H78},
    {"HACC_SW_OTP7", &H7C},
    {"HACC_SECINIT0", &H80},
    {"HACC_SECINIT1", &H84},
    {"HACC_SECINIT2", &H88},
    {"HACC_MKJ", &HA0},
    {"HACC_UNK", &HBC}
}
End Module
Public Class HaccReg
    Private sej_base As Integer
    Private read32 As Func(Of Integer, Integer, List(Of Integer))
    Private write32 As Func(Of Integer, List(Of Integer), Boolean)
    Private regval As Dictionary(Of String, Integer)
    Public Sub New(setup As CryptoSetup)
        sej_base = CInt(setup.sej_base)
        read32 = setup.read32
        write32 = setup.write32
    End Sub
    Default Public Property Item(key As String) As Integer
        Get
            Console.WriteLine("key:" & key)
            If Constants.regval.ContainsKey(key) Then
                Console.WriteLine("read32:" & key)
                Dim addr = Constants.regval(key) + sej_base
                Console.WriteLine("addr:" & addr)
                Return read32(addr, 1)(0)
            End If
            Throw New KeyNotFoundException()
        End Get
        Set(value As Integer)
            If Constants.regval.ContainsKey(key) Then
                Console.WriteLine("write32:" & key)
                Dim addr = Constants.regval(key) + sej_base
                write32(addr, New List(Of Integer) From {
                        value
                    })
            Else
                Throw New KeyNotFoundException()
            End If
        End Set
    End Property
End Class

Public Class sej
    Private encrypt As Boolean = True
    Private HACC_AES_DEC As Integer = &H0
    Private HACC_AES_ENC As Integer = &H1
    Private HACC_AES_MODE_MASK As Integer = &H2
    Private HACC_AES_ECB As Integer = &H0
    Private HACC_AES_CBC As Integer = &H2
    Private HACC_AES_TYPE_MASK As Integer = &H30
    Private HACC_AES_128 As Integer = &H0
    Private HACC_AES_192 As Integer = &H10
    Private HACC_AES_256 As Integer = &H20
    Private HACC_AES_CHG_BO_MASK As Integer = &H1000
    Private HACC_AES_CHG_BO_OFF As Integer = &H0
    Private HACC_AES_CHG_BO_ON As Integer = &H1000
    Private HACC_AES_START As Integer = &H1
    Private HACC_AES_CLR As Integer = &H2
    Private HACC_AES_RDY As UInteger = &H8000
    Private HACC_AES_BK2C As Integer = &H10
    Private HACC_AES_R2K As Integer = &H100
    Private HACC_SECINIT0_MAGIC As UInteger = &HAE0ACBEAUI
    Private HACC_SECINIT1_MAGIC As UInteger = &HCD957018UI
    Private HACC_SECINIT2_MAGIC As Integer = &H46293911
    Private g_CFG_RANDOM_PATTERN As UInteger() = {&H2D44BB70, &HA744D227UI, &HD0A9864BUI, &H83FFC244UI, &H7EC8266B, &H43E80FB2, &H1A6348A, &H2067F9A0, &H54536405, &HD546A6B1UI, &H1CC3EC3A, &HDE377A83UI}
    Private g_HACC_CFG_1 As UInteger() = {&H9ED40400UI, &HE884A1, &HE3F083BDUI, &H2F4E6D8A, &HFF838E5CUI, &HE940A0E3UI, &H8D4DECC6UI, &H45FC0989}
    Private g_HACC_CFG_2 As UInteger() = {&HAA542CDAUI, &H55522114, &HE3F083BDUI, &H55522114, &HAA542CDAUI, &HAA542CDAUI, &H55522114, &HAA542CDAUI}
    Private g_HACC_CFG_3 As UInteger() = {&H2684B690, &HEB67A8BEUI, &HA113144CUI, &H177B1215, &H168BEE66, &H1284B684, &HDF3BCE3AUI, &H217F6FA2}
    Private g_HACC_CFG_MTEE As UInteger() = {&H9ED40400UI, &HE884A1, &HE3F083BDUI, &H2F4E6D8A}
    Private sej_base As Integer
    Private CFG_1 As Integer() = {&H9ED40400, &HE884A1, &HE3F083BD, &H2F4E6D8A, &HFF838E5C, &HE940A0E3, &H8D4DECC6, &H45FC0989}
    Private CFG_RANDOM_PATTERN As Integer() = {&H2D44BB70, &HA744D227, &HD0A9864B, &H83FFC244, &H7EC8266B, &H43E80FB2, &H1A6348A, &H2067F9A0, &H54536405, &HD546A6B1, &H1CC3EC3A, &HDE377A83}
    Private read32 As Func(Of Integer, Integer, List(Of Integer))
    Private write32 As Func(Of Integer, List(Of Integer), Boolean)
    Private reg As HaccReg
    Public Sub New(setup As CryptoSetup)
        read32 = setup.read32
        write32 = setup.write32
        reg = New HaccReg(setup)
        sej_base = CInt(setup.sej_base)
    End Sub
    Public Function sej_sec_cfg_sw(data As Byte(), Optional encrypt As Boolean = True) As Byte()
        Console.WriteLine("disini")
        Dim ctx As cryptutils.aes = New cryptutils.aes()
        Return ctx.aes_cbc(Encoding.ASCII.GetBytes("25A1763A21BC854CD569DC23B4782B63"), ToByteArray("57325A5A125497661254976657325A5A"), data, encrypt)
    End Function
    Public Shared Function ToByteArray(hex As String) As Byte()
        Dim numberChars = hex.Length
        Dim bytes = New Byte(numberChars / 2 - 1) {}
        For i = 0 To numberChars - 1 Step 2
            bytes(i / 2) = Convert.ToByte(hex.Substring(i, 2), 16)
        Next
        Return bytes
    End Function
    Public Function sej_sec_cfg_hw_V3(data As Byte(), Optional encrypt As Boolean = True) As Byte()
        Console.WriteLine("aes 128")
        Return hw_aes128_cbc_encrypt(data, encrypt)
    End Function
    Public Function xor_data(data As Byte()) As Byte()
        Console.WriteLine("xor_data")
        Dim i = 0
        For Each val As Integer In CFG_1
            Console.WriteLine("val:" & val)
            Dim valBytes = BitConverter.GetBytes(val)
            Console.WriteLine("valBytes")
            For j = 0 To 3
                Console.WriteLine("j:" & j)
                data(i + j) = data(i + j) Xor valBytes(j)
            Next
            i += 4
            If i = 16 Then
                Exit For
            End If
        Next
        Console.WriteLine(BytesToHexString(data))
        Return data
    End Function
    Public Function sej_sec_cfg_hw(data As Byte(), Optional encrypt As Boolean = True) As Byte()
        Console.WriteLine("sej_sec_cfg_hw")
        If encrypt Then
            data = xor_data(data)
        End If
        Console.WriteLine("SEJ_V3_Init")
        SEJ_V3_Init(encrypt, g_HACC_CFG_1, True)
        Console.WriteLine("sej_run")
        Dim dec = sej_run(data)
        Console.WriteLine("sej_terminate")
        sej_terminate()
        If Not encrypt Then
            dec = xor_data(dec)
        End If
        Return dec
    End Function
    Public Function SecCfgHwV3(data As Byte(), Optional encrypt As Boolean = True) As Byte()
        Return hw_aes128_cbc_encrypt(data, encrypt)
    End Function
    Private Function bytes_to_dwords(buf As Byte()) As Integer()
        Dim res As List(Of Integer) = New List(Of Integer)()
        For i As Integer = 0 To buf.Length / 4 - 1
            res.Add(BitConverter.ToInt32(buf, i * 4))
        Next
        Return res.ToArray()
    End Function
    Public Sub tz_pre_init()
        Return
    End Sub
    Public Function generate_rpmb(meid As Byte(), otp As Byte(), Optional derivedlen As Integer = 32) As Byte()
        sej_set_otp(otp)
        Dim buf = New Byte(-1) {}
        Dim meidBytes = meid
        For i = 0 To derivedlen - 1
            buf = buf.Concat(New Byte() {meidBytes(i Mod meidBytes.Length)}).ToArray()
        Next
        Return hw_aes128_cbc_encrypt(buf, True, g_HACC_CFG_1)
    End Function
    Public Sub sej_set_otp(data As Byte())
        Dim pd = bytes_to_dwords(data)
        reg("HACC_SW_OTP0") = pd(0)
        reg("HACC_SW_OTP1") = pd(1)
        reg("HACC_SW_OTP2") = pd(2)
        reg("HACC_SW_OTP3") = pd(3)
        reg("HACC_SW_OTP4") = pd(4)
        reg("HACC_SW_OTP5") = pd(5)
        reg("HACC_SW_OTP6") = pd(6)
        reg("HACC_SW_OTP7") = pd(7)
    End Sub
    Public Function SEJ_V3_Init(Optional ben As Boolean = True, Optional iv As UInteger() = Nothing, Optional legacy As Boolean = False) As Integer
        Dim acon_setting = HACC_AES_CHG_BO_OFF Or HACC_AES_128
        If iv IsNot Nothing Then
            acon_setting = acon_setting Or HACC_AES_CBC
        End If
        If ben Then
            acon_setting = acon_setting Or HACC_AES_ENC
        Else
            acon_setting = acon_setting Or HACC_AES_DEC
        End If

        Console.WriteLine("acon_setting:" & acon_setting)
        reg("HACC_AKEY0") = 0
        reg("HACC_AKEY1") = 0
        reg("HACC_AKEY2") = 0
        reg("HACC_AKEY3") = 0
        reg("HACC_AKEY4") = 0
        reg("HACC_AKEY5") = 0
        reg("HACC_AKEY6") = 0
        reg("HACC_AKEY7") = 0
        reg("HACC_ACON") = HACC_AES_CHG_BO_OFF Or HACC_AES_CBC Or HACC_AES_128 Or HACC_AES_DEC
        reg("HACC_ACONK") = HACC_AES_BK2C Or HACC_AES_R2K
        reg("HACC_ACON2") = HACC_AES_CLR
        reg("HACC_ACFG0") = CInt(&H9ED40400)
        reg("HACC_ACFG1") = CInt(&HE884A1)
        reg("HACC_ACFG2") = CInt(&HE3F083BD)
        reg("HACC_ACFG3") = CInt(&H2F4E6D8A)
        Console.WriteLine("legacy:" & legacy)
        If legacy Then
            Dim ss = reg("HACC_UNK")
            Console.WriteLine("ss:" & ss)
            reg("HACC_UNK") = ss Or 2
            reg("HACC_ACON2") = &H40000000 Or HACC_AES_CLR
            Dim l = 0
            While l < 20
                Dim mm = reg("HACC_ACON2")
                Console.WriteLine("mm:" & mm)
                Console.WriteLine("l:" & l)
                If mm > 2147483648 Then
                    Exit While
                End If
                l += 1
            End While
            If l = 20 Then
                Console.WriteLine("SEJ_V3_Init results may be wrong")
            End If
            ss = reg("HACC_UNK")
            Console.WriteLine("ss:" & ss)
            reg("HACC_UNK") = CInt(ss And &HFFFFFFFEUI)
            reg("HACC_ACONK") = HACC_AES_BK2C
            reg("HACC_ACON") = acon_setting
        Else
            reg("HACC_UNK") = 1
            For i = 0 To 2
                Dim pos = i * 4
                reg("HACC_ASRC0") = CFG_RANDOM_PATTERN(pos)
                reg("HACC_ASRC1") = CFG_RANDOM_PATTERN(pos + 1)
                reg("HACC_ASRC2") = CFG_RANDOM_PATTERN(pos + 2)
                reg("HACC_ASRC3") = CFG_RANDOM_PATTERN(pos + 3)
                reg("HACC_ACON2") = HACC_AES_START
                Dim l = 0
                While l < 20
                    If (reg("HACC_ACON2") And HACC_AES_RDY) <> 0 Then Exit While
                    l += 1
                End While
                If l = 20 Then
                    Console.WriteLine("SEJ_V3_Init results may be wrong.")
                    Exit For
                End If
            Next
            reg("HACC_ACON2") = HACC_AES_CLR
            reg("HACC_ACFG0") = CInt(&H9ED40400)
            reg("HACC_ACFG1") = CInt(&HE884A1)
            reg("HACC_ACFG2") = CInt(&HE3F083BD)
            reg("HACC_ACFG3") = CInt(&H2F4E6D8A)
            reg("HACC_ACON") = acon_setting
            reg("HACC_ACONK") = 0
        End If
        Return acon_setting
    End Function
    Public Function sej_run(data As Byte()) As Byte()
        Dim pdst As List(Of Byte) = New List(Of Byte)()
        Dim psrc = bytes_to_dwords(data)
        Dim plen = psrc.Length
        Dim pos = 0
        For i As Integer = 0 To plen / 4 - 1
            reg("HACC_ASRC0") = psrc(pos + 0)
            reg("HACC_ASRC1") = psrc(pos + 1)
            reg("HACC_ASRC2") = psrc(pos + 2)
            reg("HACC_ASRC3") = psrc(pos + 3)
            reg("HACC_ACON2") = HACC_AES_START
            Dim l = 0
            While l < 20
                If (reg("HACC_ACON2") And HACC_AES_RDY) <> 0 Then Exit While
                l += 1
            End While
            If l = 20 Then
                Console.WriteLine("SEJ Hardware seems not to be configured correctly. Results may be wrong.")
            End If
            pdst.AddRange(BitConverter.GetBytes(reg("HACC_AOUT0")))
            pdst.AddRange(BitConverter.GetBytes(reg("HACC_AOUT1")))
            pdst.AddRange(BitConverter.GetBytes(reg("HACC_AOUT2")))
            pdst.AddRange(BitConverter.GetBytes(reg("HACC_AOUT3")))
            pos += 4
        Next
        Return pdst.ToArray()
    End Function
    Public Sub sej_terminate()
        reg("HACC_ACON2") = HACC_AES_CLR
        reg("HACC_AKEY0") = 0
        reg("HACC_AKEY1") = 0
        reg("HACC_AKEY2") = 0
        reg("HACC_AKEY3") = 0
        reg("HACC_AKEY4") = 0
        reg("HACC_AKEY5") = 0
        reg("HACC_AKEY6") = 0
        reg("HACC_AKEY7") = 0
    End Sub
    Public Function hw_aes128_cbc_encrypt(buf As Byte(), Optional encrypt As Boolean = True, Optional iv As UInteger() = Nothing) As Byte()
        If iv Is Nothing Then
            iv = g_HACC_CFG_1
        End If
        SEJ_V3_Init(encrypt, iv)
        Dim resp = sej_run(buf)
        sej_terminate()
        Return resp
    End Function
End Class