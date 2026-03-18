Imports adblib
Imports AH_Tools.AH_Tools.Mediatek.config

Imports System.Security.Cryptography
Imports System.Text
Imports System.Threading.Tasks

Namespace AH_Tools.Mediatek.library
    Public Class mtk_daloader
        Public daconfig As daconfig
        Public patch As Boolean = False
        Public mtk As mtk_class

        Public Function compute_hash_pos(ByVal da1() As Byte, ByVal da2() As Byte, ByVal da1sig_len As UInteger, ByVal da2sig_len As UInteger, ByVal v6 As Boolean) As (Integer, Integer, Integer)
            Dim hashlen = da2.Length - da2sig_len
            Dim vx = calc_da_hash(da1, da2.Take(hashlen).ToArray())
            Dim hashmode = vx.Item1
            Dim idx = vx.Item2
            If idx = -1 Then
                hashlen = da2.Length
                vx = calc_da_hash(da1, da2.Take(hashlen).ToArray())
                hashmode = vx.Item1
                idx = vx.Item2
                If idx = -1 AndAlso Not v6 Then
                    hashlen = da2.Length - da2sig_len
                    vx = find_da_hash_V5(da1)
                    hashmode = vx.Item1
                    idx = vx.Item2
                ElseIf idx = -1 AndAlso v6 Then
                    hashlen = da2.Length - da2sig_len
                    vx = find_da_hash_V6(da1, da1sig_len)
                    hashmode = vx.Item1
                    idx = vx.Item2
                    If idx = -1 Then
                        Return (-1, -1, -1)
                    End If
                End If
            End If
            Return (idx, hashmode, CInt(hashlen))
        End Function
        Public Function calc_da_hash(ByVal da1() As Byte, ByVal da2() As Byte) As (Integer, Integer)
            Dim hashdigest = SHA1.Create().ComputeHash(da2)
            Dim hashdigest256 = SHA256.Create().ComputeHash(da2)
            Dim idx = da1.IndexOf(hashdigest)
            Dim hashmode = 1
            If idx = -1 Then
                idx = da1.IndexOf(hashdigest256)
                hashmode = 2
            End If
            Return (hashmode, idx)
        End Function
        Public Function CalcDAHash(ByVal da1() As Byte, ByVal da2() As Byte) As (Integer, Integer)
            Dim hashdigest() As Byte = SHA1.Create().ComputeHash(da2)
            Dim hashdigest256() As Byte = SHA256.Create().ComputeHash(da2)
            Dim idx As Integer = da1.IndexOf(hashdigest)
            Dim hashmode As Integer = 1
            If idx = -1 Then
                idx = da1.IndexOf(hashdigest256)
                hashmode = 2
            End If
            Return (hashmode, idx)
        End Function
        Public Function find_da_hash_V6(ByVal da1() As Byte, ByVal siglen As Integer) As (Integer, Integer)
            Dim pos As Integer = da1.Length - siglen - &H30
            Dim _hash() As Byte = da1.Skip(pos).Take(&H30).ToArray()
            If _hash.Skip(_hash.Length - 4).SequenceEqual(Encoding.ASCII.GetBytes(ChrW(&H0).ToString() & ChrW(&H0).ToString() & ChrW(&H0).ToString() & ChrW(&H0).ToString())) Then
                Return (pos, 2)
            End If
            Return (-1, -1)
        End Function
        Public Function find_da_hash_V5(ByVal da1() As Byte) As (Integer, Integer)
            Dim idx1 As Integer = da1.IndexOf(Encoding.ASCII.GetBytes("MMU MAP: VA"))
            If idx1 <> -1 Then
                Dim hashed() As Byte = da1.Skip(idx1 - &H30).Take(idx1).ToArray()
                If hashed.Skip(hashed.Length - 4).SequenceEqual(Encoding.ASCII.GetBytes(ChrW(&H0).ToString() & ChrW(&H0).ToString() & ChrW(&H0).ToString() & ChrW(&H0).ToString())) Then
                    Console.WriteLine($"SHA256({BitConverter.ToString(hashed.Take(&H20).ToArray())})")
                    Return (idx1 - &H30, 2)
                Else
                    Console.WriteLine($"SHA1({BitConverter.ToString(hashed.Skip(hashed.Length - &H14).ToArray())})")
                    Return (idx1 - &H14, 1)
                End If
            Else
                Console.WriteLine("Error: No hash found")
            End If
            Return (-1, -1)
        End Function
        Public Function fix_hash(ByVal da() As Byte, ByVal da2() As Byte, ByVal hashpos As Integer, ByVal hashmode As Integer, ByVal hashlen As Integer) As Byte()
            Dim da1(da.Length - 1) As Byte
            Array.Copy(da, da1, da.Length)
            Dim dahash() As Byte = Nothing
            If hashmode = 1 Then
                dahash = SHA1.Create().ComputeHash(da2.Take(hashlen).ToArray())
            ElseIf hashmode = 2 Then
                dahash = SHA256.Create().ComputeHash(da2.Take(hashlen).ToArray())
            End If
            Dim orighash() As Byte = da1.Skip(hashpos).Take(dahash.Length).ToArray()
            Array.Copy(dahash, 0, da1, hashpos, dahash.Length)
            Return da1
        End Function
    End Class
End Namespace
