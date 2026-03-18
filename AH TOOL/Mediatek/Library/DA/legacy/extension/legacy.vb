Imports System.Security.Cryptography
Imports adblib
Namespace AH_Tools.Mediatek.library.DA.dalegacy.extension
    Public Class legacy
        Public Function patch_da2(da2 As Byte()) As Byte()
            Dim da2patched = New Byte(da2.Length - 1) {}
            Array.Copy(da2, da2patched, da2.Length)
            Dim check_addr = da2.IndexOf(New Byte() {&H8, &HB5, &H4F, &HF4, &H50, &H42})
            If check_addr <> -1 Then
                Array.Copy(New Byte() {&H8, &HB5, &H0, &H20, &H8, &HBD}, 0, da2patched, check_addr, 6)
            End If
            Dim check_addr2 = da2.IndexOf(New Byte() {&H30, &HB5, &H85, &HB0, &H3, &HAB})
            If check_addr2 <> -1 Then
                Dim cmdF0 As Byte() = "70B54AF2C864C8F20404636A9847636A0546984706464FF00001286805F10405A36A9847A6F10106002EF6D15A202369BDE870401847".HexToBytes()
                Array.Copy(cmdF0, 0, da2patched, check_addr2, cmdF0.Length)
            End If
            Return da2patched
        End Function
        Public Function fix_hash(da As Byte(), da2 As Byte(), hashpos As Integer, hashmode As Integer, da2sig_len As Integer) As Byte()
            Dim dahash As Byte() = Nothing
            Dim da1 = New Byte(da.Length - 1) {}
            Array.Copy(da, da1, da.Length)
            If hashmode = 1 Then
                dahash = SHA1.Create().ComputeHash(da2.Take(da2sig_len).ToArray())
            ElseIf hashmode = 2 Then
                dahash = SHA256.Create().ComputeHash(da2.Take(da2sig_len).ToArray())
            End If
            Dim orighash = da1.Skip(hashpos).Take(dahash.Length).ToArray()
            Array.Copy(dahash, 0, da1, hashpos, dahash.Length)
            Return da1
        End Function
    End Class

End Namespace