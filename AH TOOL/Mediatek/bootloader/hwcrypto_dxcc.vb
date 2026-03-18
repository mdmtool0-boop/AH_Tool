
Imports System.Security.Cryptography
Imports System.Text
Imports AH_Tools.ColokToolUI

Public Class hwcrypto_dxcc
    Public Class dxcc_reg
        Private sej_base As Long
        Private read32 As Func(Of Integer, Integer, List(Of Integer))
        Private write32 As Func(Of Integer, List(Of Integer), Boolean)
        Private writemem As Func(Of Integer, Byte(), Boolean)
        Public Sub New(setup As CryptoSetup)
            Me.sej_base = setup.dxcc_base
            Me.read32 = setup.read32
            Me.write32 = setup.write32
            Me.writemem = setup.writemem
        End Sub
    End Class

    Public Class dxcc
        ' Constant
        Public Const DX_HOST_IRR As Integer = &HA00
        Public Const DX_HOST_ICR As Integer = &HA08
        Public Const DX_DSCRPTR_QUEUE0_WORD0 As Integer = &HE80
        Public Const DX_DSCRPTR_QUEUE0_WORD1 As Integer = &HE84
        Public Const DX_DSCRPTR_QUEUE0_WORD2 As Integer = &HE88
        Public Const DX_DSCRPTR_QUEUE0_WORD3 As Integer = &HE8C
        Public Const DX_DSCRPTR_QUEUE0_WORD4 As Integer = &HE90
        Public Const DX_DSCRPTR_QUEUE0_WORD5 As Integer = &HE94
        Public Const DX_DSCRPTR_QUEUE0_CONTENT As Integer = &HE9C
        Public Const DX_HOST_SEP_HOST_GPR0 As Integer = &HA80
        Public Const DX_HOST_SEP_HOST_GPR1 As Integer = &HA88
        Public Const DX_HOST_SEP_HOST_GPR2 As Integer = &HA90
        Public Const DX_HOST_SEP_HOST_GPR3 As Integer = &HA9C
        Public Const DX_HOST_SEP_HOST_GPR4 As Integer = &HAA0
        Public oem_pubk = "DACD8B5FDA8A766FB7BCAA43F0B16915" & "CE7B47714F1395FDEBCF12A2D41155B0" & "FB587A51FECCCB4DDA1C8E5EB9EB69B8" & "6DAF2C620F6C2735215A5F22C0B6CE37" & "7AA0D07EB38ED340B5629FC2890494B0" & "78A63D6D07FDEACDBE3E7F27FDE4B143" & "F49DB4971437E6D00D9E18B56F02DABE" & "B0000B6E79516D0C8074B5A42569FD0D" & "9196655D2A4030D42DFE05E9F64883E6" & "D5F79A5BFA3E7014C9A62853DC1F21D5" & "D626F4D0846DB16452187DD776E8886B" & "48C210C9E208059E7CAFC997FD2CA210" & "775C1A5D9AA261252FB975268D970C62" & "733871D57814098A453DF92BC6CA1902" & "5CD9D430F02EE46F80DE6C63EA802BEF" & "90673AAC4C6667F2883FB4501FA77455"
        Private hwcode As UInteger
        Private dxcc_base As Long
        Private read32 As Func(Of Integer, Integer, List(Of Integer))
        Private write32 As Func(Of Integer, List(Of Integer), Boolean)
        Private writemem As Func(Of Integer, Byte(), Boolean)
        Private da_payload_addr As Long
        Public reg As dxcc_reg

        Public Sub New(setup As CryptoSetup)
            Me.hwcode = setup.hwcode
            Me.dxcc_base = setup.dxcc_base
            Me.read32 = setup.read32
            Me.write32 = setup.write32
            Me.writemem = setup.writemem
            Me.da_payload_addr = setup.da_payload_addr
            Me.reg = New dxcc_reg(setup)
        End Sub

        Public Function SB_HalClearInterruptBit() As Boolean
            Return Me.write32(Me.dxcc_base + DX_HOST_ICR, New List(Of Integer) From {4})
        End Function

        Public Function SB_CryptoWait() As Integer
            While True
                Dim value = Me.read32(Me.dxcc_base + DX_HOST_IRR, 1)
                If Convert.ToInt32(value(0)) <> 0 Then
                    Return value(0)
                End If
            End While
        End Function

        Public Sub sasi_paldmaunmap(value1 As Object)
            Return
        End Sub

        Public Function sasi_paldmamap(value1 As Object) As Object
            Return value1
        End Function

        Public Sub sasi_sb_adddescsequence(data As Integer())
            Console.WriteLine("sasi_sb_adddescsequence:waiting")
            While True
                Dim value = Me.read32(Me.dxcc_base + DX_DSCRPTR_QUEUE0_CONTENT, 1)
                Console.WriteLine("reading : " & value(0))
                If (Convert.ToInt64(value(0)) << &H1C) <> 0 Then
                    Exit While
                End If
            End While
            Console.WriteLine("write 1 :" & Me.dxcc_base + DX_DSCRPTR_QUEUE0_WORD0, data(0))
            Me.write32(Me.dxcc_base + DX_DSCRPTR_QUEUE0_WORD0, New List(Of Integer) From {data(0)})
            Console.WriteLine("write 2 :" & Me.dxcc_base + DX_DSCRPTR_QUEUE0_WORD0, data(1))
            Me.write32(Me.dxcc_base + DX_DSCRPTR_QUEUE0_WORD1, New List(Of Integer) From {data(1)})
            Console.WriteLine("write 3 :" & Me.dxcc_base + DX_DSCRPTR_QUEUE0_WORD0, data(2))
            Me.write32(Me.dxcc_base + DX_DSCRPTR_QUEUE0_WORD2, New List(Of Integer) From {data(2)})
            Console.WriteLine("write 4 :" & Me.dxcc_base + DX_DSCRPTR_QUEUE0_WORD0, data(3))
            Me.write32(Me.dxcc_base + DX_DSCRPTR_QUEUE0_WORD3, New List(Of Integer) From {data(3)})
            Console.WriteLine("write 5 :" & Me.dxcc_base + DX_DSCRPTR_QUEUE0_WORD0, data(4))
            Me.write32(Me.dxcc_base + DX_DSCRPTR_QUEUE0_WORD4, New List(Of Integer) From {data(4)})
            Console.WriteLine("write 6 :" & Me.dxcc_base + DX_DSCRPTR_QUEUE0_WORD0, data(5))
            Me.write32(Me.dxcc_base + DX_DSCRPTR_QUEUE0_WORD5, New List(Of Integer) From {data(5)})
        End Sub

        Private Function tzcc_clk(value As Boolean) As Integer
            Dim res As Integer
            If value Then
                res = Me.write32(&H1000108C, New List(Of Integer) From {&H18000000})
            Else
                res = Me.write32(&H10001088, New List(Of Integer) From {&H8000000})
            End If
            Return res
        End Function

        Public Function generate_itrustee_fbe(Optional key_sz As Integer = 32) As Byte()
            Dim fdekey As Byte() = New Byte() {}
            Dim dstaddr As Integer = Me.da_payload_addr - &H300
            Me.tzcc_clk(True)
            For ctr As Integer = 0 To key_sz \ 16 - 1
                Dim itrustee As Byte() = Encoding.ASCII.GetBytes("TrustedCorekeymaster" & New String(ChrW(&H7), &H10))
                Dim seed As Byte() = itrustee.Concat(BitConverter.GetBytes(CByte(ctr))).ToArray()
                Dim paddr As Integer = Me.SBROM_AesCmac(1, 0, seed, 0, seed.Length, dstaddr)
                For Each field As Integer In Me.read32(paddr, 4)
                    fdekey = fdekey.Concat(BitConverter.GetBytes(field)).ToArray()
                Next
            Next
            Me.tzcc_clk(False)
            Return fdekey
        End Function

        Public Function generate_rpmb(Optional level As Integer = 0) As Byte()
            Dim rpmb_ikey As Byte() = Encoding.ASCII.GetBytes("RPMB KEY")
            Dim rpmb_salt As Byte() = Encoding.ASCII.GetBytes("SASI")
            For i As Integer = 0 To rpmb_ikey.Length - 1
                rpmb_ikey(i) = CByte(rpmb_ikey(i) + level)
            Next
            For i As Integer = 0 To rpmb_salt.Length - 1
                rpmb_salt(i) = CByte(rpmb_salt(i) + level)
            Next

            Dim keylength As Integer = &H20
            If level > 0 Then
                keylength = &H10
            End If
            Me.tzcc_clk(True)
            Dim dstaddr As Integer = Me.da_payload_addr - &H300
            Dim rpmbkey As Byte() = Me.SBROM_KeyDerivation(1, rpmb_ikey, rpmb_salt, keylength, dstaddr)
            Me.tzcc_clk(False)
            Return rpmbkey
        End Function
        Public Function generate_rpmb_mitee() As Byte()
            Dim rpmb_ikey As Byte() = Xtra_Mod.StringToByteArray("AD1AC6B4BDF4EDB7")
            Dim rpmb_salt As Byte() = Xtra_Mod.StringToByteArray("69EF6584")
            Dim keylength As Integer = &H10
            Console.WriteLine("rpmb_ikey:" & BytesToHexString(rpmb_ikey))
            Console.WriteLine("rpmb_salt:" & BytesToHexString(rpmb_salt))
            Console.WriteLine("keylength:" & keylength)
            Console.WriteLine("write clk... ")
            Me.tzcc_clk(True)
            Dim dstaddr As Integer = Me.da_payload_addr - &H300
            Console.WriteLine("da payload:" & Me.da_payload_addr - &H300)
            Console.WriteLine("SBROM_KeyDerivation... ")
            Dim rpmbkey As Byte() = Me.SBROM_KeyDerivation(1, rpmb_ikey, rpmb_salt, keylength, dstaddr)
            Console.WriteLine("write clk... ")
            Console.WriteLine("rpmbkey:" & BytesToHextring(rpmbkey))
            Me.tzcc_clk(False)
            Return rpmbkey
        End Function
        Private Function salt_func(value As Integer) As Integer
            Dim val As Integer
            Do
                val = Me.read32(Me.dxcc_base + (&H2AF * 4), 1)(0) And 1
            Loop While val = 0
            Me.write32(Me.dxcc_base + (&H2A9 * 4), New List(Of Integer) From {(4 * value) Or &H10000})
            Do
                val = Me.read32(Me.dxcc_base + (&H2AD * 4), 1)(0) << 31
            Loop While val = 0
            Dim res As Integer = Me.read32(Me.dxcc_base + (&H2AB * 4), 1)(0)
            Return res
        End Function

        Public Function generate_provision_key() As Byte()
            Dim plat_key As Byte() = Encoding.ASCII.GetBytes("KEY PLAT")
            Dim prov_key As Byte() = Encoding.ASCII.GetBytes("PROVISION KEY")
            Me.tzcc_clk(True)
            Dim dstaddr As Integer = Me.da_payload_addr - &H300

            Dim salt As Byte() = New SHA256Managed().ComputeHash(Encoding.UTF8.GetBytes(oem_pubk))
            Dim provkey As Byte() = Me.SBROM_KeyDerivation(HwCryptoKey.PROVISIONING_KEY, plat_key, salt, &H10, dstaddr)
            Dim val As Integer
            Do
                val = Me.read32(Me.dxcc_base + &HAF4, 1)(0) And 1
            Loop While val = 0
            Dim platkey As Byte() = Me.SBROM_KeyDerivation(HwCryptoKey.PLATFORM_KEY, prov_key, salt, &H10, dstaddr)
            Me.write32(Me.dxcc_base + &HAC0, New List(Of Integer) From {0})
            Me.write32(Me.dxcc_base + &HAC4, New List(Of Integer) From {0})
            Me.write32(Me.dxcc_base + &HAC8, New List(Of Integer) From {0})
            Me.write32(Me.dxcc_base + &HACC, New List(Of Integer) From {0})
            Dim pdesc As Integer() = hw_desc_init()
            pdesc(0) = 0
            pdesc(1) = &H8000081
            pdesc(2) = 0
            pdesc(3) = 0
            pdesc(4) = &H4801C20
            pdesc(5) = 0
            Me.sasi_sb_adddescsequence(pdesc)
            dstaddr = Me.da_payload_addr - &H300
            Me.SB_HalWaitDescCompletion()
            Me.tzcc_clk(False)
            Return provkey
        End Function

        Public Function generate_sha256(data As Byte()) As Byte()
            Dim dstaddr As Integer = Me.da_payload_addr - &H300
            Me.sbrom_sha256(data, dstaddr)
            Dim result As New List(Of Byte)()
            For Each field As Integer In Me.read32(dstaddr, 8)
                result.AddRange(BitConverter.GetBytes(field))
            Next
            Return result.ToArray()
        End Function

        Public Function SBROM_KeyDerivation(aeskeytype As Integer, label As Byte(), salt As Byte(), requestedlen As Integer, destaddr As Integer) As Byte()
            Dim result As New List(Of Byte)()
            If aeskeytype - 1 > 4 OrElse (1 << (aeskeytype - 1) And &H17) = 0 Then
                Return BitConverter.GetBytes(&HF2000002)
            End If
            If requestedlen > &HFF OrElse (requestedlen << 28) And &HFFFFFFFF Then
                Return BitConverter.GetBytes(&HF2000003)
            End If
            If 0 >= label.Length OrElse label.Length > &H20 Then
                Return BitConverter.GetBytes(&HF2000003)
            End If
            Dim bufferlen As Integer = salt.Length + 3 + label.Length
            Dim iterlength As Integer = (requestedlen + &HF) >> 4
            For i As Integer = 0 To iterlength - 1
                Dim buffer As Byte() = New Byte() {CByte(i + 1)}.Concat(label).Concat(New Byte() {&H0}).Concat(salt).Concat(New Byte() {CByte((8 * requestedlen) And &HFF)}).ToArray()
                Dim dstaddr As Integer = SBROM_AesCmac(aeskeytype, 0, buffer.Take(bufferlen).ToArray(), 0, bufferlen, destaddr)
                If dstaddr <> 0 Then
                    For Each field As Integer In read32(dstaddr, 4)
                        result.AddRange(BitConverter.GetBytes(field))
                    Next
                End If
            Next
            Return result.ToArray()
        End Function
        Private Function SBROM_AesCmac(aesKeyType As Integer, InternalKey As Integer, DataIn As Byte(), dmaMode As Integer, bufferlen As Integer, destaddr As Integer) As Integer
            Dim sramAddr As Integer = destaddr
            Dim ivSramAddr As Integer = sramAddr
            Dim inputSramAddr As Integer = ivSramAddr + AES_IV_COUNTER_SIZE_IN_BYTES
            Dim blockSize As Integer = (DataIn.Length \ &H20) * &H20
            Dim outputSramAddr As Integer = inputSramAddr + blockSize
            Dim keySramAddr As Integer = outputSramAddr + blockSize
            Dim pInternalKey As Integer = keySramAddr
            If InternalKey <> 0 Then
                writemem(keySramAddr, Xtra_Mod.StringToByteArray(InternalKey))
            End If
            If dmaMode <> 0 Then
                dmaMode = dmaMode
            End If
            writemem(inputSramAddr, DataIn.Take(bufferlen).ToArray())
            If SBROM_AesCmacDriver(aesKeyType, pInternalKey, inputSramAddr, dmaMode, bufferlen, sramAddr) Then
                Return sramAddr
            End If
            Return 0
        End Function

        Public Function SB_HalInit() As Boolean
            Return SB_HalClearInterruptBit()
        End Function

        Public Function SB_HalWaitDescCompletion(Optional destptr As Integer = 0) As Integer
            Dim data As New List(Of Integer)()
            SB_HalClearInterruptBit()
            Dim val As Integer = sasi_paldmamap(0)
            data.Add(0) ' 0
            data.Add(&H8000011) ' 1 #DIN_DMA|DOUT_DMA|DIN_CONST
            data.Add(destptr) ' 2
            data.Add(&H8000012) ' 3
            data.Add(&H100) ' 4
            data.Add((destptr >> 32) << 16) ' 5
            sasi_sb_adddescsequence(data.ToArray)
            While True
                If (SB_CryptoWait() And 4) <> 0 Then
                    Exit While
                End If
            End While
            Dim value As Integer = read32(dxcc_base + &HBA0, 1)(0)
            While True
                If value <> 0 Then
                    Exit While
                End If
            End While
            If value = 1 Then
                SB_HalClearInterruptBit()
                sasi_paldmaunmap(val)
                Return 0
            Else
                Return &HF6000001
            End If
        End Function

        Public Function SBROM_AesCmacDriver(aesKeyType As Object, pInternalKey As Long, pDataIn As Long, dmaMod As Integer, blockSize As Integer, pCMacResult As Long) As Boolean
            Dim ivSramAddr As Integer = 0
            Dim keySizeInBytes As Integer
            If aesKeyType = HwCryptoKey.ROOT_KEY Then
                If (read32(dxcc_base + DX_HOST_SEP_HOST_GPR4, 1)(0) And 2) <> 0 Then
                    keySizeInBytes = &H20 ' SEP_AES_256_BIT_KEY_SIZE
                Else
                    keySizeInBytes = &H10 ' SEP_AES_128_BIT_KEY_SIZE
                End If
            Else
                keySizeInBytes = &H10 ' SEP_AES_128_BIT_KEY_SIZE
            End If
            SB_HalInit()
            Dim pdesc As Integer() = hw_desc_init()
            pdesc = hw_desc_set_cipher_mode(pdesc, sep_cipher_mode.SEP_CIPHER_CMAC) ' desc[4]=0x1C00
            pdesc = hw_desc_set_cipher_config0(pdesc, DescDirection.DESC_DIRECTION_ENCRYPT_ENCRYPT)
            pdesc = hw_desc_set_key_size_aes(pdesc, keySizeInBytes) ' desc[4]=0x801C00
            pdesc = hw_desc_set_din_sram(pdesc, ivSramAddr, AES_IV_COUNTER_SIZE_IN_BYTES)
            pdesc = hw_desc_set_din_const(pdesc, 0, AES_IV_COUNTER_SIZE_IN_BYTES) ' desc[1]=0x8000041
            pdesc = hw_desc_set_flow_mode(pdesc, FlowMode.S_DIN_to_AES) ' desc[4]=0x801C20
            pdesc = hw_desc_set_setup_mode(pdesc, SetupOp.SETUP_LOAD_STATE0) ' desc[4]=0x1801C20
            pdesc(1) = pdesc(1) Or &H8000000
            sasi_sb_adddescsequence(pdesc)
            ' Load key
            Dim mdesc As Integer() = hw_desc_init()
            If aesKeyType = HwCryptoKey.USER_KEY Then
                Dim keySramAddr As Integer = pInternalKey
                mdesc = hw_desc_set_din_sram(mdesc, keySramAddr, AES_Key128Bits_SIZE_IN_BYTES)
            End If
            mdesc = hw_desc_set_cipher_do(mdesc, aesKeyType) ' desc[4]=0x8000
            mdesc = hw_desc_set_cipher_mode(mdesc, sep_cipher_mode.SEP_CIPHER_CMAC) ' desc[4]=0x9C00
            mdesc = hw_desc_set_cipher_config0(mdesc, DescDirection.DESC_DIRECTION_ENCRYPT_ENCRYPT)
            mdesc = hw_desc_set_key_size_aes(mdesc, keySizeInBytes) ' desc[4]=0x809C00
            mdesc = hw_desc_set_flow_mode(mdesc, FlowMode.S_DIN_to_AES) ' desc[4]=0x809C20
            mdesc = hw_desc_set_setup_mode(mdesc, SetupOp.SETUP_LOAD_KEY0) ' desc[4]=0x4809C20
            mdesc(4) = mdesc(4) Or ((aesKeyType >> 2) And 3) << 20
            sasi_sb_adddescsequence(mdesc)
            ' Process input data
            Dim rdesc As Integer() = hw_desc_init()
            If dmaMod = DmaMode.DMA_SRAM Then
                rdesc = hw_desc_set_din_sram(rdesc, pDataIn, blockSize)
            Else
                rdesc = hw_desc_set_din_type(rdesc, DmaMode.DMA_DLLI, pDataIn, blockSize, SB_AXI_ID, AXI_SECURE) ' desc[1]=0x3E, desc[0]=0x200E18
            End If
            rdesc = hw_desc_set_flow_mode(rdesc, FlowMode.DIN_AES_DOUT) ' desc[4]=1
            sasi_sb_adddescsequence(rdesc)
            If aesKeyType <> HwCryptoKey.PROVISIONING_KEY Then
                Dim xdesc As Integer() = hw_desc_init()
                xdesc = hw_desc_set_cipher_mode(xdesc, sep_cipher_mode.SEP_CIPHER_CMAC) ' desc[4]=0x1C00
                xdesc = hw_desc_set_cipher_config0(xdesc, DescDirection.DESC_DIRECTION_ENCRYPT_ENCRYPT)
                xdesc = hw_desc_set_setup_mode(xdesc, SetupOp.SETUP_WRITE_STATE0) ' desc[4]=0x8001C00
                xdesc = hw_desc_set_flow_mode(xdesc, FlowMode.S_AES_to_DOUT) ' desc[4]=0x8001C26
                If dmaMod = DmaMode.DMA_SRAM Then
                    xdesc = hw_desc_set_dout_sram(xdesc, pCMacResult, AES_BLOCK_SIZE_IN_BYTES)
                Else
                    xdesc = hw_desc_set_dout_dlli(xdesc, pCMacResult, AES_BLOCK_SIZE_IN_BYTES, SB_AXI_ID, 0) ' desc[2]=0x200E08, desc[3]=0x42
                End If
                xdesc = hw_desc_set_din_nodma(xdesc, 0, 0)
                sasi_sb_adddescsequence(xdesc)
            End If
            Return SB_HalWaitDescCompletion(pCMacResult) = 0
        End Function

        Public Function mtee_decrypt(data As Byte()) As Byte()
            Dim key As Byte() = HexStringToBytes("B936C14D95A99585073E5607784A51F7444B60D6BFD6110F76D004CCB7E1950E")
            Using sha256 As SHA256 = SHA256.Create()
                Dim skey As Byte() = sha256.ComputeHash(key)
                Using aes As Aes = Aes.Create()
                    aes.Key = skey.Take(16).ToArray()
                    aes.IV = skey.Skip(16).ToArray()
                    aes.Mode = CipherMode.CBC
                    Using decryptor As ICryptoTransform = aes.CreateDecryptor()
                        Return decryptor.TransformFinalBlock(data, 0, data.Length)
                    End Using
                End Using
            End Using
        End Function

        Public Function descramble(data As Byte()) As Byte()
            Dim key As Byte() = HexStringToBytes("5C0E349A27DC46034C7B6744A378BD17")
            Dim iv As Byte() = HexStringToBytes("A0B0924686447109F2D51DCDDC93458A")
            Using aes As Aes = Aes.Create()
                aes.Key = key
                aes.IV = iv
                aes.Mode = CipherMode.ECB ' Using ECB as placeholder for CTR mode
                Using decryptor As ICryptoTransform = aes.CreateDecryptor()
                    Return decryptor.TransformFinalBlock(data, 0, data.Length)
                End Using
            End Using
        End Function

        Public Function sbrom_sha256(buffer As Byte(), destaddr As Long) As Integer
            Dim dataptr As Long = destaddr + &H40
            Dim ivptr As Long = destaddr + &H20
            Dim outptr As Long = destaddr
            Me.writemem(&H1000108C, BitConverter.GetBytes(&H18000000))
            Dim iv As Byte() = HexStringToBytes("19CDE05BABD9831F8C68059B7F520E513AF54FA572F36E3C85AE67BB67E6096A")
            Me.writemem(ivptr, iv)
            Me.writemem(dataptr, buffer)
            Me.sbrom_cryptoinitdriver(ivptr, 0)
            Me.sbrom_cryptoupdate(dataptr, outptr, buffer.Length, 1, 0, 3)
            Me.sbrom_cryptofinishdriver(outptr)
            Me.writemem(&H10001088, BitConverter.GetBytes(&H8000000))
            Return 0
        End Function

        Public Sub sbrom_cryptoinitdriver(aesivptr As Long, cryptodrivermode As Integer)
            If (cryptodrivermode And &HFFFFFFFDDL) = 0 Then
                Dim pdesc As Integer() = hw_desc_init()
                pdesc = hw_desc_set_din_type(pdesc, DmaMode.DMA_DLLI, aesivptr, &H20, SB_AXI_ID, AXI_SECURE)
                pdesc = hw_desc_set_flow_mode(pdesc, FlowMode.S_DIN_to_HASH)
                pdesc = hw_desc_set_cipher_mode(pdesc, sep_hash_hw_mode.SEP_HASH_HW_SHA256)
                pdesc = hw_desc_set_setup_mode(pdesc, SetupOp.SETUP_LOAD_STATE0)
                Me.sasi_sb_adddescsequence(pdesc)
                Dim tdesc As Integer() = hw_desc_init()
                tdesc = hw_desc_set_flow_mode(tdesc, FlowMode.S_DIN_to_HASH)
                tdesc = hw_desc_set_cipher_mode(tdesc, sep_hash_hw_mode.SEP_HASH_HW_SHA256)
                tdesc = hw_desc_set_setup_mode(tdesc, SetupOp.SETUP_LOAD_KEY0)
                tdesc = hw_desc_set_din_const(tdesc, 0, &H10)
                Me.sasi_sb_adddescsequence(tdesc)
            End If
        End Sub

        Public Function sbrom_cryptoupdate(inputptr As Long, outputptr As Long, blockSize As Integer, islastblock As Integer, cryptodrivermode As Integer, waitforcrypto As Integer) As Object
            If waitforcrypto <> 2 OrElse Me.SB_HalWaitDescCompletion(Me.dxcc_base) = 0 Then
                If islastblock = 1 AndAlso (cryptodrivermode And &HFFFFFFFDDL) = 0 Then
                    Dim ydesc As Integer() = hw_desc_init()
                    ydesc = hw_desc_set_dout_dlli(ydesc, outputptr, &H10, SB_AXI_ID, 0)
                    ydesc = hw_desc_set_flow_mode(ydesc, FlowMode.S_HASH_to_DOUT)
                    ydesc = hw_desc_set_cipher_mode(ydesc, sep_hash_hw_mode.SEP_HASH_HW_SHA256)
                    ydesc = hw_desc_set_cipher_config1(ydesc, sep_hash_mode.SEP_HASH_SHA256)
                    ydesc = hw_desc_set_setup_mode(ydesc, SetupOp.SETUP_WRITE_STATE1)
                    Me.sasi_sb_adddescsequence(ydesc)
                End If

                Dim udesc As Integer() = hw_desc_init()
                udesc = hw_desc_set_din_type(udesc, DmaMode.DMA_DLLI, inputptr, blockSize, SB_AXI_ID, AXI_SECURE)
                If cryptodrivermode = 0 Then
                    udesc = hw_desc_set_flow_mode(udesc, FlowMode.DIN_HASH)
                End If
                Me.sasi_sb_adddescsequence(udesc)

                If (waitforcrypto = 2 AndAlso islastblock = 0) OrElse waitforcrypto = 3 Then
                    Me.SB_HalWaitDescCompletion(Me.dxcc_base)
                ElseIf waitforcrypto = 0 Then
                    Return 0
                Else
                    Return &HF2000001
                End If
            End If
            Return Nothing
        End Function

        Public Function sbrom_cryptofinishdriver(outputptr As Long) As Object
            Dim fdesc As Integer() = hw_desc_init()
            fdesc = hw_desc_set_dout_dlli(fdesc, outputptr, &H10, SB_AXI_ID, 0)
            fdesc = hw_desc_set_flow_mode(fdesc, FlowMode.S_HASH_to_DOUT)
            fdesc = hw_desc_set_cipher_mode(fdesc, sep_hash_hw_mode.SEP_HASH_HW_SHA256)
            fdesc = hw_desc_set_cipher_config0(fdesc, sep_hash_hw_mode.SEP_HASH_HW_SHA256)
            fdesc = hw_desc_set_cipher_config1(fdesc, sep_hash_mode.SEP_HASH_SHA256)
            fdesc = hw_desc_set_setup_mode(fdesc, SetupOp.SETUP_WRITE_STATE0)
            Me.sasi_sb_adddescsequence(fdesc)
            Return Me.SB_HalWaitDescCompletion(Me.dxcc_base)
        End Function
    End Class
    Public Class DescDirection
        Public Const DESC_DIRECTION_ILLEGAL As UInteger = &HFFFFFFFFUI
        Public Const DESC_DIRECTION_ENCRYPT_ENCRYPT As Integer = 0
        Public Const DESC_DIRECTION_DECRYPT_DECRYPT As Integer = 1
        Public Const DESC_DIRECTION_DECRYPT_ENCRYPT As Integer = 3
        Public Const DESC_DIRECTION_END As Integer = Constant.INT32_MAX
    End Class

    ' SEP Engine Type Constant class
    Public Class sep_engine_type
        Public Const SEP_ENGINE_NULL As Integer = 0
        Public Const SEP_ENGINE_AES As Integer = 1
        Public Const SEP_ENGINE_DES As Integer = 2
        Public Const SEP_ENGINE_HASH As Integer = 3
        Public Const SEP_ENGINE_RC4 As Integer = 4
        Public Const SEP_ENGINE_DOUT As Integer = 5
    End Class

    ' SEP Crypto Algorithm Constant class
    Public Class sep_crypto_alg
        Public Const SEP_CRYPTO_ALG_NULL As UInteger = &HFFFFFFFFUI
        Public Const SEP_CRYPTO_ALG_AES As Integer = 0
        Public Const SEP_CRYPTO_ALG_DES As Integer = 1
        Public Const SEP_CRYPTO_ALG_HASH As Integer = 2
        Public Const SEP_CRYPTO_ALG_RC4 As Integer = 3
        Public Const SEP_CRYPTO_ALG_C2 As Integer = 4
        Public Const SEP_CRYPTO_ALG_HMAC As Integer = 5
        Public Const SEP_CRYPTO_ALG_AEAD As Integer = 6
        Public Const SEP_CRYPTO_ALG_BYPASS As Integer = 7
        Public Const SEP_CRYPTO_ALG_COMBINED As Integer = 8
        Public Const SEP_CRYPTO_ALG_NUM As Integer = 9
        Public Const SEP_CRYPTO_ALG_RESERVE32B As Integer = Constant.INT32_MAX
    End Class

    ' SEP Crypto Direction Constant class
    Public Class sep_crypto_direction
        Public Const SEP_CRYPTO_DIRECTION_NULL As UInteger = &HFFFFFFFFUI
        Public Const SEP_CRYPTO_DIRECTION_ENCRYPT As Integer = 0
        Public Const SEP_CRYPTO_DIRECTION_DECRYPT As Integer = 1
        Public Const SEP_CRYPTO_DIRECTION_DECRYPT_ENCRYPT As Integer = 3
        Public Const SEP_CRYPTO_DIRECTION_RESERVE32B As Integer = Constant.INT32_MAX
    End Class

    ' SEP Cipher Mode Constant class
    Public Class sep_cipher_mode
        Public Const SEP_CIPHER_NULL_MODE As UInteger = &HFFFFFFFFUI
        Public Const SEP_CIPHER_ECB As Integer = 0
        Public Const SEP_CIPHER_CBC As Integer = 1
        Public Const SEP_CIPHER_CTR As Integer = 2
        Public Const SEP_CIPHER_CBC_MAC As Integer = 3
        Public Const SEP_CIPHER_XTS As Integer = 4
        Public Const SEP_CIPHER_XCBC_MAC As Integer = 5
        Public Const SEP_CIPHER_OFB As Integer = 6
        Public Const SEP_CIPHER_CMAC As Integer = 7
        Public Const SEP_CIPHER_CCM As Integer = 8
        Public Const SEP_CIPHER_CBC_CTS As Integer = 11
        Public Const SEP_CIPHER_GCTR As Integer = 12
        Public Const SEP_CIPHER_RESERVE32B As Integer = Constant.INT32_MAX
    End Class

    ' SEP Hash Mode Constant class
    Public Class sep_hash_mode
        Public Const SEP_HASH_NULL As UInteger = &HFFFFFFFFUI
        Public Const SEP_HASH_SHA1 As Integer = 0
        Public Const SEP_HASH_SHA256 As Integer = 1
        Public Const SEP_HASH_SHA224 As Integer = 2
        Public Const SEP_HASH_SHA512 As Integer = 3
        Public Const SEP_HASH_SHA384 As Integer = 4
        Public Const SEP_HASH_MD5 As Integer = 5
        Public Const SEP_HASH_CBC_MAC As Integer = 6
        Public Const SEP_HASH_XCBC_MAC As Integer = 7
        Public Const SEP_HASH_CMAC As Integer = 8
        Public Const SEP_HASH_MODE_NUM As Integer = 9
        Public Const SEP_HASH_RESERVE32B As Integer = Constant.INT32_MAX
    End Class

    ' SEP Hash Hardware Mode Constant class
    Public Class sep_hash_hw_mode
        Public Const SEP_HASH_HW_MD5 As Integer = 0
        Public Const SEP_HASH_HW_SHA1 As Integer = 1
        Public Const SEP_HASH_HW_SHA256 As Integer = 2
        Public Const SEP_HASH_HW_SHA224 As Integer = 10
        Public Const SEP_HASH_HW_SHA512 As Integer = 4
        Public Const SEP_HASH_HW_SHA384 As Integer = 12
        Public Const SEP_HASH_HW_GHASH As Integer = 6
        Public Const SEP_HASH_HW_RESERVE32B As Integer = Constant.INT32_MAX
    End Class

    ' SEP C2 Mode Constant class
    Public Class sep_c2_mode
        Public Const SEP_C2_NULL As UInteger = &HFFFFFFFFUI
        Public Const SEP_C2_ECB As Integer = 0
        Public Const SEP_C2_CBC As Integer = 1
        Public Const SEP_C2_RESERVE32B As Integer = Constant.INT32_MAX
    End Class

    ' SEP Multi2 Mode Constant class
    Public Class sep_multi2_mode
        Public Const SEP_MULTI2_NULL As UInteger = &HFFFFFFFFUI
        Public Const SEP_MULTI2_ECB As Integer = 0
        Public Const SEP_MULTI2_CBC As Integer = 1
        Public Const SEP_MULTI2_OFB As Integer = 2
        Public Const SEP_MULTI2_RESERVE32B As Integer = Constant.INT32_MAX
    End Class

    ' SEP Crypto Key Type Constant class
    Public Class sep_crypto_key_type
        Public Const SEP_USER_KEY As Integer = 0
        Public Const SEP_ROOT_KEY As Integer = 1
        Public Const SEP_PROVISIONING_KEY As Integer = 2
        Public Const SEP_SESSION_KEY As Integer = 3
        Public Const SEP_APPLET_KEY As Integer = 4
        Public Const SEP_END_OF_KEYS As Integer = Constant.INT32_MAX
    End Class

    ' DMA Mode Constant class
    Public Class DmaMode
        Public Const DMA_MODE_NULL As UInteger = &HFFFFFFFFUI
        Public Const NO_DMA As Integer = 0
        Public Const DMA_SRAM As Integer = 1
        Public Const DMA_DLLI As Integer = 2
        Public Const DMA_MLLI As Integer = 3
    End Class

    ' Flow Mode Constant class
    Public Class FlowMode
        Public Const FLOW_MODE_NULL As Integer = -1
        Public Const BYPASS As Integer = 0
        Public Const DIN_AES_DOUT As Integer = 1
        Public Const AES_to_HASH As Integer = 2
        Public Const AES_and_HASH As Integer = 3
        Public Const DIN_DES_DOUT As Integer = 4
        Public Const DES_to_HASH As Integer = 5
        Public Const DES_and_HASH As Integer = 6
        Public Const DIN_HASH As Integer = 7
        Public Const DIN_HASH_and_BYPASS As Integer = 8
        Public Const AESMAC_and_BYPASS As Integer = 9
        Public Const AES_to_HASH_and_DOUT As Integer = 10
        Public Const DIN_RC4_DOUT As Integer = 11
        Public Const DES_to_HASH_and_DOUT As Integer = 12
        Public Const AES_to_AES_to_HASH_and_DOUT As Integer = 13
        Public Const AES_to_AES_to_HASH As Integer = 14
        Public Const AES_to_HASH_and_AES As Integer = 15
        Public Const DIN_MULTI2_DOUT As Integer = 16
        Public Const DIN_AES_AESMAC As Integer = 17
        Public Const HASH_to_DOUT As Integer = 18
        Public Const S_DIN_to_AES As Integer = 32
        Public Const S_DIN_to_AES2 As Integer = 33
        Public Const S_DIN_to_DES As Integer = 34
        Public Const S_DIN_to_RC4 As Integer = 35
        Public Const S_DIN_to_MULTI2 As Integer = 36
        Public Const S_DIN_to_HASH As Integer = 37
        Public Const S_AES_to_DOUT As Integer = 38
        Public Const S_AES2_to_DOUT As Integer = 39
        Public Const S_RC4_to_DOUT As Integer = 41
        Public Const S_DES_to_DOUT As Integer = 42
        Public Const S_HASH_to_DOUT As Integer = 43
        Public Const SET_FLOW_ID As Integer = 44
    End Class

    ' Setup Operation Constant class
    Public Class SetupOp
        Public Const SETUP_LOAD_NOP As Integer = 0
        Public Const SETUP_LOAD_STATE0 As Integer = 1
        Public Const SETUP_LOAD_STATE1 As Integer = 2
        Public Const SETUP_LOAD_STATE2 As Integer = 3
        Public Const SETUP_LOAD_KEY0 As Integer = 4
        Public Const SETUP_LOAD_XEX_KEY As Integer = 5
        Public Const SETUP_WRITE_STATE0 As Integer = 8
        Public Const SETUP_WRITE_STATE1 As Integer = 9
        Public Const SETUP_WRITE_STATE2 As Integer = 10
        Public Const SETUP_WRITE_STATE3 As Integer = 11
    End Class

    ' AES MAC Selector Constant class
    Public Class AesMacSelector
        Public Const AES_SK As Integer = 1
        Public Const AES_CMAC_INIT As Integer = 2
        Public Const AES_CMAC_SIZE0 As Integer = 3
    End Class

    ' Hardware Crypto Key Constant class
    Public Class HwCryptoKey
        Public Const USER_KEY As Integer = 0
        Public Const ROOT_KEY As Integer = 1
        Public Const PROVISIONING_KEY As Integer = 2
        Public Const SESSION_KEY As Integer = 3
        Public Const RESERVED_KEY As Integer = 4
        Public Const PLATFORM_KEY As Integer = 5
        Public Const CUSTOMER_KEY As Integer = 6
        Public Const KFDE0_KEY As Integer = 7
        Public Const KFDE1_KEY As Integer = 9
        Public Const KFDE2_KEY As Integer = 10
        Public Const KFDE3_KEY As Integer = 11
    End Class

    ' Hardware AES Key Size Constant class
    Public Class HwAesKeySize
        Public Const AES_128_KEY As Integer = 0
        Public Const AES_192_KEY As Integer = 1
        Public Const AES_256_KEY As Integer = 2
    End Class

    ' Hardware DES Key Size Constant class
    Public Class HwDesKeySize
        Public Const DES_ONE_KEY As Integer = 0
        Public Const DES_TWO_KEYS As Integer = 1
        Public Const DES_THREE_KEYS As Integer = 2
    End Class


    Public Shared Function hw_desc_init() As Integer()
        Dim res As Integer() = {0, 0, 0, 0, 0, 0}
        Return res
    End Function

    ' Create bitmask based on mask size
    Public Shared Function bitmask(maskSize As Integer) As UInteger
        If maskSize < 32 Then
            Return CUInt((1 << maskSize) - 1)
        Else
            Return &HFFFFFFFFUI
        End If
    End Function

    ' Apply mask and shift to value
    Public Shared Function tovalue(value As UInteger, bitsize As Integer, shift As Integer) As UInteger
        Dim v As UInteger = value And CUInt((1 << bitsize) - 1)
        Return v << shift
    End Function

    ' Set cipher mode in hardware descriptor
    Public Shared Function hw_desc_set_cipher_mode(pDesc As Integer(), cipherMode As UInteger) As Integer()
        Dim shift As Integer, bitsize As Integer
        shift = &HA
        bitsize = &H4
        pDesc(4) = pDesc(4) Or CInt(tovalue(cipherMode, bitsize, shift))
        Console.WriteLine("hw_desc_set_cipher_mode:" & pDesc(4))
        Return pDesc
    End Function

    ' Set cipher config0 in hardware descriptor
    Public Shared Function hw_desc_set_cipher_config0(pDesc As Integer(), cipherConfig As UInteger) As Integer()
        Dim shift As Integer, bitsize As Integer
        shift = &H11
        bitsize = &H2
        pDesc(4) = pDesc(4) Or CInt(tovalue(cipherConfig, bitsize, shift))
        Console.WriteLine("hw_desc_set_cipher_config0:" & pDesc(4))
        Return pDesc
    End Function

    ' Set cipher config1 in hardware descriptor
    Public Shared Function hw_desc_set_cipher_config1(pDesc As Integer(), cipherConfig As UInteger) As Integer()
        Dim shift As Integer, bitsize As Integer
        shift = &H13
        bitsize = &H1
        pDesc(4) = pDesc(4) Or CInt(tovalue(cipherConfig, bitsize, shift))
        Console.WriteLine("hw_desc_set_cipher_config1:" & pDesc(4))
        Return pDesc
    End Function

    ' Set setup mode in hardware descriptor
    Public Shared Function hw_desc_set_setup_mode(pDesc As Integer(), setupMode As UInteger) As Integer()
        Dim shift As Integer, bitsize As Integer
        shift = &H14
        bitsize = &H2
        pDesc(4) = pDesc(4) Or CInt(tovalue(setupMode, bitsize, shift))
        Console.WriteLine("hw_desc_set_setup_mode:" & pDesc(4))
        Return pDesc
    End Function

    ' Set flow mode in hardware descriptor
    Public Shared Function hw_desc_set_flow_mode(pDesc As Integer(), flowMode As UInteger) As Integer()
        Dim shift As Integer, bitsize As Integer
        shift = &H0
        bitsize = &H6
        pDesc(4) = pDesc(4) Or CInt(tovalue(flowMode, bitsize, shift))
        Console.WriteLine("hw_desc_set_flow_mode:" & pDesc(4))
        Return pDesc
    End Function

    ' Set DOUT SRAM in hardware descriptor
    Public Shared Function hw_desc_set_dout_sram(pDesc As Integer(), doutAdr As ULong, doutSize As UInteger) As Integer()
        Dim v = New Object() {&HE88, &H0, &H20}
        Dim shift As Integer = v(1)
        Dim bitsize As Integer = v(2)
        pDesc(2) = pDesc(2) Or CInt(tovalue(CUInt(doutAdr And &HFFFFFFFFUL), bitsize, shift))
        Console.WriteLine("hw_desc_set_dout_sram:" & pDesc(2))
        shift = &H0
        bitsize = &H2
        pDesc(3) = pDesc(3) Or CInt(tovalue(CUInt(DmaMode.DMA_SRAM), bitsize, shift))
        Console.WriteLine("hw_desc_set_dout_sram:" & pDesc(3))
        shift = &H1
        bitsize = &H18
        pDesc(3) = pDesc(3) Or CInt(tovalue(doutSize, bitsize, shift))
        Console.WriteLine("hw_desc_set_dout_sram:" & pDesc(3))
        Return pDesc
    End Function

    ' Set DOUT DLLI in hardware descriptor
    Public Shared Function hw_desc_set_dout_dlli(pDesc As Integer(), doutAdr As ULong, doutSize As UInteger, axiNs As UInteger, lastind As UInteger) As Integer()
        Dim v = New Object() {&HE88, &H0, &H20}
        Dim shift As Integer = v(1)
        Dim bitsize As Integer = v(2)
        pDesc(2) = pDesc(2) Or CInt(tovalue(CUInt(doutAdr And &HFFFFFFFFUL), bitsize, shift))
        Console.WriteLine("hw_desc_set_dout_dlli:" & pDesc(2))
        shift = &H10
        bitsize = &H10
        pDesc(5) = pDesc(5) Or CInt(tovalue(CUInt(((doutAdr >> 32) And &HFFFFFFFFUL) << 16), bitsize, shift))
        Console.WriteLine("hw_desc_set_dout_dlli:" & pDesc(5))
        shift = &H0
        bitsize = &H2
        pDesc(3) = pDesc(3) Or CInt(tovalue(CUInt(DmaMode.DMA_DLLI), bitsize, shift))
        Console.WriteLine("hw_desc_set_dout_dlli:" & pDesc(3))
        shift = &H2
        bitsize = &H18
        pDesc(3) = pDesc(3) Or CInt(tovalue(doutSize, bitsize, shift))
        Console.WriteLine("hw_desc_set_dout_dlli:" & pDesc(3))
        shift = &H1B
        bitsize = &H1
        pDesc(3) = pDesc(3) Or CInt(tovalue(lastind, bitsize, shift))
        Console.WriteLine("hw_desc_set_dout_dlli:" & pDesc(3))
        shift = &H1A
        bitsize = &H1
        pDesc(3) = pDesc(3) Or CInt(tovalue(lastind, bitsize, shift))
        Console.WriteLine("hw_desc_set_dout_dlli:" & pDesc(3))
        Return pDesc
    End Function
    Public Shared Function hw_desc_set_key_size_aes(pDesc As Integer(), keySize As UInteger) As Integer()
        Dim shift As Integer = &H16
        Dim bitsize As Integer = &H2
        pDesc(4) = pDesc(4) Or CInt(tovalue(CUInt((keySize >> 3) - 2), bitsize, shift))
        Console.WriteLine("hw_desc_set_key_size_aes:" & pDesc(4))
        Return pDesc
    End Function
    Public Shared Function hw_desc_set_din_sram(pDesc As Integer(), dinAdr As UInteger, dinSize As UInteger) As Integer()
        Dim v = New Object() {&HE80, &H0, &H20}
        Dim shift As Integer = v(1)
        Dim bitsize As Integer = v(2)
        pDesc(0) = pDesc(0) Or CInt(tovalue(dinAdr And &HFFFFFFFFUI, bitsize, shift))
        shift = &H0
        bitsize = &H2
        pDesc(1) = pDesc(1) Or CInt(tovalue(CUInt(DmaMode.DMA_SRAM), bitsize, shift))
        shift = &H2
        bitsize = &H18
        pDesc(1) = pDesc(1) Or CInt(tovalue(dinSize, bitsize, shift))
        Return pDesc
    End Function
    Public Shared Function hw_desc_set_din_const(pDesc As Integer(), val As UInteger, dinSize As UInteger) As Integer()
        Dim v = New Object() {&HE80, &H0, &H20}
        Dim shift As Integer = v(1)
        Dim bitsize As Integer = v(2)
        pDesc(0) = pDesc(0) Or CInt(tovalue(val And &HFFFFFFFFUI, bitsize, shift))
        shift = &H1B
        bitsize = &H1
        pDesc(1) = pDesc(1) Or CInt(tovalue(1UI, bitsize, shift))
        shift = &H0
        bitsize = &H2
        pDesc(1) = pDesc(1) Or CInt(tovalue(CUInt(DmaMode.DMA_SRAM), bitsize, shift))
        shift = &H2
        bitsize = &H18
        pDesc(1) = pDesc(1) Or CInt(tovalue(dinSize, bitsize, shift))
        Return pDesc
    End Function

    ' Set cipher do in hardware descriptor
    Public Shared Function hw_desc_set_cipher_do(pDesc As Integer(), cipherDo As UInteger) As Integer()
        Dim shift As Integer = &HF
        Dim bitsize As Integer = &H2
        pDesc(4) = pDesc(4) Or CInt(tovalue(cipherDo, bitsize, shift))
        Return pDesc
    End Function

    ' Set DIN no DMA in hardware descriptor
    Public Shared Function hw_desc_set_din_nodma(pDesc As Integer(), dinAdr As UInteger, dinSize As UInteger) As Integer()
        Dim v = New Object() {&HE80, &H0, &H20}
        Dim shift As Integer = v(1)
        Dim bitsize As Integer = v(2)
        pDesc(0) = pDesc(0) Or CInt(tovalue(dinAdr And &HFFFFFFFFUI, bitsize, shift))
        shift = &H0
        bitsize = &H2
        pDesc(1) = pDesc(1) Or CInt(tovalue(CUInt(DmaMode.NO_DMA), bitsize, shift))
        shift = &H2
        bitsize = &H18
        pDesc(1) = pDesc(1) Or CInt(tovalue(dinSize, bitsize, shift))
        Return pDesc
    End Function
    Public Shared Function hw_desc_set_din_type(pDesc As Integer(), dmaMode As UInteger, dinAdr As ULong, dinSize As UInteger, axiId As UInteger, axiNs As UInteger) As Integer()
        Dim v = New Object() {&HE80, &H0, &H20}
        Dim shift As Integer = v(1)
        Dim bitsize As Integer = v(2)
        pDesc(0) = pDesc(0) Or CInt(tovalue(CUInt(dinAdr And &HFFFFFFFFUL), bitsize, shift))
        shift = &H0
        bitsize = &H10
        pDesc(5) = pDesc(5) Or CInt(tovalue(CUInt((dinAdr >> 32) And &HFFFFUL), bitsize, shift))
        shift = &H0
        bitsize = &H2
        pDesc(1) = pDesc(1) Or CInt(tovalue(dmaMode, bitsize, shift))
        shift = &H2
        bitsize = &H18
        pDesc(1) = pDesc(1) Or CInt(tovalue(dinSize, bitsize, shift))
        shift = &H1E
        bitsize = &H2
        pDesc(1) = pDesc(1) Or CInt(tovalue(axiId, bitsize, shift))
        shift = &H1A
        bitsize = &H1
        pDesc(1) = pDesc(1) Or CInt(tovalue(axiNs, bitsize, shift))
        Return pDesc
    End Function
End Class
Public Module Constant
    Public Const AES_IV_COUNTER_SIZE_IN_BYTES As Integer = 16
    Public Const AES_Key128Bits_SIZE_IN_BYTES As Integer = 16
    Public Const AES_BLOCK_SIZE_IN_BYTES As Integer = 16
    Public Const SB_AXI_ID As Integer = 0
    Public Const AXI_SECURE As Integer = 0
    Public Const INT32_MAX As Integer = &H7FFFFFFF
End Module

