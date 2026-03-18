Imports System.Text

Namespace AH_Tools.Mediatek.Meta
    Module META_EXT
        Public Function CalcChecksumXOR(data As Byte()) As String
            Dim cs As Byte = 0
            For i = 0 To data.Length - 1
                cs = cs Xor data(i)
            Next
            Return cs.ToString("X2")
        End Function
        Public Function StringToHex(text As String) As String
            Dim bytes = Encoding.UTF8.GetBytes(text)
            Dim result = BitConverter.ToString(bytes).Replace("-", "")
            Return result
        End Function
        Public Function PadHexString(hex As String, totalBytes As Integer) As String
            hex = hex.Replace(" ", "")
            Dim currentBytes As Integer = hex.Length / 2
            Dim paddingBytes = totalBytes - currentBytes

            If paddingBytes > 0 Then
                hex += New String("0"c, paddingBytes * 2)
            End If
            Return hex
        End Function
        Public Function UnpackProinfo(input As Byte()) As Byte()
            Dim buff = New Byte(-1) {}
            Try
                buff = input.Skip(26).Take(input.Length - 26 - 1).ToArray()
            Catch __unusedException1__ As Exception
                buff = Nothing
            End Try
            Return buff
        End Function
        Public Function PackProinfo(input As Byte()) As Byte()
            Dim buff = New Byte(-1) {}
            Try
                Dim data = "5504146608000804430018003D0001000004010000000100"
                data += BitConverter.ToString(input).Replace("-", "")
                data += CalcChecksumXOR(HexToBytes(data))
                buff = HexToBytes(data)
            Catch __unusedException1__ As Exception
                buff = Nothing
            End Try
            Return buff
        End Function
        Public Function PatchProinfo(input As Byte(), Optional isEnable As Boolean = True) As Byte()
            Dim buff = New Byte(-1) {}
            Try
                buff = input
                If isEnable Then
                    buff(&H331) = &H1
                    buff(&H332) = &H1
                    buff(&H350) = &HC
                    buff(&H3B6) = &H1
                    buff(&H3B7) = &H1
                Else
                    buff(&H331) = &H2
                    buff(&H332) = &H0
                    buff(&H350) = &H9
                    buff(&H3B6) = &H1
                    buff(&H3B7) = &H0
                End If
            Catch __unusedException1__ As Exception
                buff = Nothing
            End Try
            Return buff
        End Function
        Public Function ExtractString(data As Byte(), Optional head As Integer = 11, Optional tail As Integer = 1) As String
            Try
                If data Is Nothing OrElse data.Length <= head + tail Then Return Nothing

                Dim sb = New StringBuilder()
                data = data.Skip(head).Take(data.Length - head - tail).ToArray()

                For Each b In data
                    If b >= &H20 AndAlso b <= &H7E Then
                        sb.Append(Microsoft.VisualBasic.ChrW(b))
                    Else
                        If sb.Length > 0 Then Return sb.ToString()
                    End If
                Next

                Return If(sb.Length > 0, sb.ToString(), Nothing)
            Catch ex As Exception
                Console.WriteLine(ex.Message)
            End Try
            Return Nothing
        End Function

        Public Function ExtractStrings(data As Byte(), Optional head As Integer = 11, Optional tail As Integer = 1) As String
            Try
                Dim results = New List(Of String)()
                Dim sb = New StringBuilder()

                If data Is Nothing OrElse data.Length <= head + tail Then Return Nothing

                Dim sliced = data.Skip(head).Take(data.Length - head - tail)

                For Each b In sliced
                    If b >= &H20 AndAlso b <= &H7E Then
                        sb.Append(Microsoft.VisualBasic.ChrW(b))
                    Else
                        If sb.Length > 0 Then
                            results.Add(sb.ToString())
                            sb.Clear()
                        End If
                    End If
                Next
                If sb.Length > 0 Then results.Add(sb.ToString())

                Return If(results.Count > 0, String.Join(" ", results), Nothing)
            Catch ex As Exception
                Console.WriteLine(ex.Message)
            End Try
            Return Nothing
        End Function
        Public Function ParseVersionInfo(data As Byte()) As String()
            Dim result(3) As String
            Dim strings As New List(Of String)
            Dim sb As New System.Text.StringBuilder()
            For i As Integer = &HC To data.Length - 1
                If data(i) = 0 Then
                    If sb.Length > 0 Then
                        strings.Add(sb.ToString())
                        sb.Clear()
                    End If
                Else
                    If data(i) >= 32 AndAlso data(i) <= 126 Then
                        sb.Append(ChrW(data(i)))
                    End If
                End If
            Next
            If strings.Count >= 5 Then
                result(0) = strings(0)
                result(1) = strings(1)
                result(2) = strings(2)
                result(3) = strings(4)
            End If
            Return result
        End Function

        Public Function ExtractStringArray(data As Byte(), Optional head As Integer = 11, Optional tail As Integer = 1) As List(Of String)
            Try
                Dim results = New List(Of String)()
                Dim sb = New StringBuilder()
                data = data.Skip(head).Take(data.Length - head - tail).ToArray()
                For Each b In data
                    If b >= &H20 AndAlso b <= &H7E Then
                        sb.Append(Microsoft.VisualBasic.ChrW(b))
                    Else
                        If sb.Length > 0 Then
                            results.Add(sb.ToString())
                            sb.Clear()
                        End If
                    End If
                Next
                If sb.Length > 0 Then
                    results.Add(sb.ToString())
                End If
                Return If(results.Count <> 0, results, Nothing)
            Catch ex As Exception
                Console.WriteLine(ex.Message)
            End Try
            Return Nothing
        End Function

        Public Function FilterBuffer(data As Byte(), Optional header As Integer = 27, Optional tail As Integer = 1) As Byte()
            Try
                Dim inner As Byte() = data.Skip(header).Take(data.Length - header - tail).ToArray()
                Dim hexString = Encoding.ASCII.GetString(inner)
                hexString = New String(hexString.Where(Function(c) "0123456789ABCDEFabcdef".Contains(c)).ToArray())

                If hexString.Length Mod 2 <> 0 Then hexString = hexString.Substring(0, hexString.Length - 1)

                Dim bytes As List(Of Byte) = New List(Of Byte)()
                For i = 0 To hexString.Length - 1 Step 2
                    bytes.Add(Convert.ToByte(hexString.Substring(i, 2), 16))
                Next

                Return bytes.ToArray()
            Catch ex As Exception
                Console.WriteLine($"ERROR: {ex.Message}")
            End Try
            Return Nothing
        End Function
    End Module

End Namespace

