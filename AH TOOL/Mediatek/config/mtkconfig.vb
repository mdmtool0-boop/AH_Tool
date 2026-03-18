Imports adblib
Namespace AH_Tools.Mediatek.config
    Public Class mtk_config
        Public chipconfig As chipconfig
        Public daconfig As daconfig
        Public iot As Boolean = False
        Public swver As Object
        Public uartloglevel As Long = &H2
        Public hwver As Object = &HCA00
        Public hwcode As Object = &H0
        Public hw_sub_code As Object
        Public cpu As String
        Public ptype As String
        Public generatekeys As Object
        Public enforcecrash As Boolean
        Public meid As Object
        Public target_config As Dictionary(Of String, Boolean)
        Public stock As Boolean = False
        Public loader As String = Nothing
        Public is_brom As Boolean
        Public blver As Integer
        Public bromver As Integer
        Public socid As Object
        Public cert As Byte() = Nothing
        Public pagesize As Integer = 512
        Public bmtflag As Integer = 1
        Public bmtblockcount As Integer = 0
        Public bmtpartsize As Integer = 0
        Public preloader As Byte()
        Public otp As Byte()
        Private peek As (Integer, Integer)?
        Public authv5 As Byte() = Convert.FromBase64String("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")
        Public authv6 As Byte() = Convert.FromBase64String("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")
        Public Sub New()
            chipconfig = New chipconfig()
        End Sub
        Public Sub set_da_config(daconfig As daconfig)
            Me.daconfig = daconfig
        End Sub

        Public Function get_meid() As Byte()
            If meid IsNot Nothing Then
                Return CStr(meid).HexToBytes()
            End If
            Return Nothing
        End Function
        Public Sub set_meid(meid As String)
            Me.meid = meid
        End Sub
        Public Function get_otp() As Byte()
            If preloader IsNot Nothing Then
                Dim idx = preloader.IndexOf(New Byte() {&H4D, &H4D, &H4D, &H1, &H30})
                If idx <> -1 Then
                    otp = preloader.Skip(idx + &HC).Take(32).ToArray()
                End If
            End If
            If otp Is Nothing Then
                otp = Enumerable.Repeat(CByte(&H0), 32).ToArray()
            End If
            Return otp
        End Function
        Public Sub init_hwcode(hwcode As Integer)
            Me.hwcode = hwcode
            If chipconfig.hwconfig.ContainsKey(hwcode) Then
                chipconfig = chipconfig.hwconfig(hwcode)
                chipconfig.hw_code = hwcode
            Else
                chipconfig = New chipconfig()
            End If
            default_values(hwcode)
        End Sub

        Private Function default_values(hwcode As Integer) As mtk_config
            If chipconfig.var1 Is Nothing Then chipconfig.var1 = &HA
            If chipconfig.watchdog Is Nothing Then chipconfig.watchdog = &H10007000
            If chipconfig.uart Is Nothing Then chipconfig.uart = &H11002000
            If chipconfig.brom_payload_addr Is Nothing Then chipconfig.brom_payload_addr = &H100A00
            If chipconfig.da_payload_addr Is Nothing Then chipconfig.da_payload_addr = &H200000
            If chipconfig.cqdma_base Is Nothing Then chipconfig.cqdma_base = Nothing
            If chipconfig.gcpu_base Is Nothing Then chipconfig.gcpu_base = Nothing
            If chipconfig.sej_base Is Nothing Then chipconfig.sej_base = Nothing
            If chipconfig.dacode Is Nothing Then chipconfig.dacode = hwcode
            If chipconfig.ap_dma_mem Is Nothing Then chipconfig.ap_dma_mem = &H11000000 + &H1A0
            If chipconfig.damode Is Nothing Then chipconfig.damode = DAmodes.LEGACY
            If chipconfig.dxcc_base Is Nothing Then chipconfig.dxcc_base = Nothing
            If chipconfig.meid_addr Is Nothing Then chipconfig.meid_addr = Nothing
            If chipconfig.socid_addr Is Nothing Then chipconfig.socid_addr = Nothing
            If chipconfig.prov_addr Is Nothing Then chipconfig.prov_addr = Nothing
            Return Me
        End Function
        Public Function get_watchdog_addr(wdt As Integer) As (Object, Object)
            If wdt <> 0 Then
                If wdt = &H10007000 Then
                    Return (wdt, &H22000064)
                ElseIf wdt = &H10212000 Then
                    Return (wdt, &H22000000)
                ElseIf wdt = &H10211000 Then
                    Return (wdt, &H22000064)
                ElseIf wdt = &H10007400 Then
                    Return (wdt, &H22000000)
                ElseIf wdt = &HC0000000 Then
                    Return (wdt, &H2264)
                ElseIf wdt = &H2200 Then
                    If CInt(hwcode) = &H6276 OrElse CInt(hwcode) = &H8163 Then
                        Return (wdt, &H610C0000)
                    ElseIf CInt(hwcode) = &H6251 OrElse CInt(hwcode) = &H6516 Then
                        Return (wdt, &H80030000UI)
                    ElseIf CInt(hwcode) = &H6255 Then
                        Return (wdt, &H701E0000)
                    Else
                        Return (wdt, &H70025000)
                    End If
                Else
                    Return (wdt, &H22000064)
                End If
            End If
            Return (Nothing, Nothing)
        End Function
        Public Function bmtsettings(hwcode As Integer) As (Integer, Integer, Integer)
            If hwcode = &H6592 OrElse hwcode = &H6582 OrElse hwcode = &H8127 OrElse hwcode = &H6571 Then
                If daconfig.flashtype Is "emmc" Then
                    bmtflag = 1
                    bmtblockcount = &HA8
                    bmtpartsize = &H1500000
                End If
            ElseIf hwcode = &H6570 OrElse hwcode = &H8167 OrElse hwcode = &H6580 OrElse hwcode = &H6735 OrElse hwcode = &H6753 OrElse hwcode = &H6755 OrElse hwcode = &H6752 OrElse hwcode = &H6595 OrElse hwcode = &H6795 OrElse hwcode = &H6767 OrElse hwcode = &H6797 OrElse hwcode = &H8163 Then
                bmtflag = 1
                bmtpartsize = 0
            ElseIf hwcode = &H6571 Then
                If daconfig.flashtype Is "nand" Then
                    bmtflag = 0
                    bmtblockcount = &H38
                    bmtpartsize = &HE00000
                ElseIf daconfig.flashtype Is "emmc" Then
                    bmtflag = 1
                    bmtblockcount = &HA8
                    bmtpartsize = &H1500000
                End If
            ElseIf hwcode = &H6575 Then
                If daconfig.flashtype Is "nand" Then
                    bmtflag = 0
                    bmtblockcount = &H50
                ElseIf daconfig.flashtype Is "emmc" Then
                    bmtflag = 1
                    bmtblockcount = &HA8
                    bmtpartsize = &H1500000
                End If
            ElseIf hwcode = &H6582 Then
                If daconfig.flashtype Is "emmc" Then
                    bmtflag = 2
                    bmtblockcount = &HA8
                    bmtpartsize = &H1500000
                End If
            ElseIf hwcode = &H6572 Then
                If daconfig.flashtype Is "nand" Then
                    bmtflag = 0
                    bmtpartsize = &HA00000
                    bmtblockcount = &H50
                ElseIf daconfig.flashtype Is "emmc" Then
                    bmtflag = 0
                    bmtpartsize = &HA8
                    bmtblockcount = &H50
                End If
            ElseIf hwcode = &H6577 OrElse hwcode = &H6583 OrElse hwcode = &H6589 Then
                If daconfig.flashtype Is "nand" Then
                    bmtflag = 0
                    bmtpartsize = &HA00000
                    bmtblockcount = &HA8
                End If
            End If
            Return (bmtflag, bmtblockcount, bmtpartsize)
        End Function
    End Class

End Namespace
