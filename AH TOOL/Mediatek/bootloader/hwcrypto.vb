Imports System.Reflection.Emit
Imports AH_Tools.ColokToolUI
Public Class CryptoSetup
    Public hwcode As Integer?
    Public dxcc_base As Integer?
    Public gcpu_base As Integer?
    Public da_payload_addr As Integer?
    Public sej_base As Integer?
    Public read32 As Func(Of Integer, Integer, List(Of Integer))
    Public write32 As Func(Of Integer, List(Of Integer), Boolean)
    Public writemem As Func(Of Integer, Byte(), Boolean)
    Public blacklist As Object
    Public cqdma_base As Object
    Public ap_dma_mem As Object
    Public meid_addr As Object
    Public socid_addr As Object
    Public prov_addr As Object
    Public efuse_base As Object
End Class
Public Class hwcrypto
    Public sej As sej
    Public dxcc As hwcrypto_dxcc.dxcc
    Public setup As CryptoSetup
    Public read32 As Func(Of Integer, Integer, List(Of Integer))
    Public write32 As Func(Of Integer, List(Of Integer), Boolean)
    Public writemem As Func(Of Integer, Byte(), Boolean)
    Public hwcode As Integer
    Public meid_addr As Object
    Public socid_addr As Object
    Public prov_addr As Object
    Public Sub New(setup As CryptoSetup)
        Me.setup = setup
        hwcode = setup.hwcode
        meid_addr = setup.meid_addr
        socid_addr = setup.socid_addr
        prov_addr = setup.prov_addr
        read32 = setup.read32
        write32 = setup.write32
        writemem = setup.writemem
        sej = New sej(setup)
        dxcc = New hwcrypto_dxcc.dxcc(setup)
    End Sub
    Public Function aes_hwcrypt(Optional data As Byte() = Nothing, Optional iv As Object = Nothing, Optional encrypt As Boolean = True, Optional otp As Object = Nothing, Optional mode As String = "cbc", Optional btype As String = "sej") As Byte()
        If data Is Nothing Then
            data = New Byte() {}
        End If
        If otp Is Nothing Then
            otp = New Byte(31) {} ' 32 bytes initialized to zero
            For i As Integer = 0 To 31
                DirectCast(otp, Byte())(i) = 0
            Next
        Else
            If TypeOf otp Is String Then
                otp = HexStringToBytes(DirectCast(otp, String))
            End If
        End If
        Console.WriteLine("checking metod : " & btype)
        Console.WriteLine("checking mode : " & mode)
        If btype = "sej" Then
            If encrypt Then
                If mode = "cbc" Then
                    Return Me.sej.hw_aes128_cbc_encrypt(buf:=data, encrypt:=True)
                End If
            Else
                If mode = "cbc" Then
                    Return Me.sej.hw_aes128_cbc_encrypt(buf:=data, encrypt:=False)
                End If
            End If
            If mode = "rpmb" Then
                Return Me.sej.generate_rpmb(meid:=data, otp:=otp)
            End If
        ElseIf btype = "gcpu" Then

        ElseIf btype = "dxcc" Then
            If mode = "fde" Then
                Return dxcc.generate_rpmb(1)
            ElseIf mode = "rpmb2" Then
                Return Me.dxcc.generate_rpmb(2)
            ElseIf mode = "rpmb" Then
                Return Me.dxcc.generate_rpmb()
            ElseIf mode = "mirpmb" Then
                Return Me.dxcc.generate_rpmb_mitee()
            ElseIf mode = "itrustee" Then
                Return Me.dxcc.generate_itrustee_fbe()
            ElseIf mode = "prov" Then
                Return Me.dxcc.generate_provision_key()
            ElseIf mode = "sha256" Then
                Return Me.dxcc.generate_sha256(data:=data)
            End If
        Else
            Return New Byte() {}
        End If
        Return Nothing
    End Function
End Class
