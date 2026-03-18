Imports System.IO
Imports System.Text
Imports AH_Tools.ColokToolUI

Namespace AH_Tools.advanced
    Public Class CriticalDataHexParser
        Public Shared Function HexToBytes(hex As String) As Byte()
            Dim bytes((hex.Length \ 2) - 1) As Byte
            For i = 0 To bytes.Length - 1
                bytes(i) = Convert.ToByte(hex.Substring(i * 2, 2), 16)
            Next
            Return bytes
        End Function
        Public Shared Function BytesToAscii(b() As Byte) As String
            Return Encoding.ASCII.GetString(b).Trim(Chr(0))
        End Function
        Public Shared Function IndexOf(data As Byte(), pattern As Byte(), Optional index As Integer = 0) As Integer
            For i = index To data.Length - pattern.Length + 1 - 1
                Dim found = True
                For j = 0 To pattern.Length - 1
                    If data(i + j) <> pattern(j) Then
                        found = False
                        Exit For
                    End If
                Next
                If found Then
                    Return i
                End If
            Next
            Return -1
        End Function
        Public Shared Function ParseCPID(data As Byte()) As String
            Dim st = BytesToAscii(data)
            If IndexOf(data, Encoding.ASCII.GetBytes("criticalData")) <> -1 Then
                Dim criticalData = data.Skip(IndexOf(data, Encoding.ASCII.GetBytes("criticalData"))).ToArray()
                Dim ncrticalDataSign = data.Skip(IndexOf(data, Encoding.ASCII.GetBytes("crticalDataSign"))).ToArray()
                Dim hasil = BytesToAscii(criticalData).Replace(BytesToAscii(ncrticalDataSign), "")
                Return ParseCriticalDataHex(hasil.Replace("criticalData:", "").Replace("\n", ""))
            End If
            Return False
        End Function
        Public Shared Function HexStringToByteArray(ByVal hex As String) As Byte()
            Dim B As Byte() = Enumerable.Range(0, hex.Length).Where(Function(x) x Mod 2 = 0).[Select](Function(x) Convert.ToByte(hex.Substring(x, 2), 16)).ToArray()
            Return Enumerable.Range(0, hex.Length).Where(Function(x) x Mod 2 = 0).[Select](Function(x) Convert.ToByte(hex.Substring(x, 2), 16)).ToArray()
        End Function
        Public Shared Function ParseCriticalDataHex(hex As String) As String
            Try
                Dim offset As Integer = 0
                Dim data = HexToBytes(hex)
                Dim aa As ListBox = New ListBox
                If hex.Substring(0, 8) = "00010052" Then
                    aa.Items.Add(18)
                ElseIf hex.Substring(0, 8) = "0001004a" Then
                    aa.Items.Add(10)
                Else
                    aa.Items.Add(34)
                End If
                Dim imei As String = String.Empty
                aa.Items.Add(15)
                aa.Items.Add(15)
                aa.Items.Add(12)
                aa.Items.Add(12)
                aa.SelectedIndex = 0
                For Each partname As String In New List(Of String)() From {"0001", "020f", "030f", "050c", "060c"}
                    Dim tag As UShort = IndexOf(data, HexToBytes(partname))
                    Dim length = aa.SelectedItem
                    Dim value(length - 1) As Byte
                    Console.WriteLine(length)
                    Array.Copy(data, offset + 6, value, 0, length)
                    If length = 18 And tag.ToString("X4") = "0000" Then
                        RichLogs(" ⦁ CPID : ", Color.White, False, False)
                        RichLogs(BytesToAscii(value), Color.DeepSkyBlue, True, True)
                    ElseIf length = 34 And tag.ToString("X4") = "0000" Then
                        RichLogs(" ⦁ CPID : ", Color.White, False, False)
                        RichLogs(BytesToAscii(value), Color.DeepSkyBlue, True, True)
                    ElseIf length = 10 And tag.ToString("X4") = "0000" Then
                        Console.WriteLine(value)
                        RichLogs(" ⦁ CPID : ", Color.White, False, False)
                        RichLogs(BytesToAscii(value), Color.DeepSkyBlue, True, True)
                    ElseIf length = 15 And tag.ToString("X4") = "0028" Then
                        RichLogs(" ⦁ IMEI 1 : ", Color.White, False, False)
                        RichLogs(BytesToAscii(value), Color.DeepSkyBlue, True, True)
                        imei = BytesToAscii(value)
                    ElseIf length = 15 And tag.ToString("X4") = "0039" Then
                        RichLogs(" ⦁ IMEI 2 : ", Color.White, False, False)
                        RichLogs(BytesToAscii(value), Color.DeepSkyBlue, True, True)
                    ElseIf length = 15 And tag.ToString("X4") = "0018" Then
                        RichLogs(" ⦁ IMEI 1 : ", Color.White, False, False)
                        RichLogs(BytesToAscii(value), Color.DeepSkyBlue, True, True)
                        imei = BytesToAscii(value)
                    ElseIf length = 15 And tag.ToString("X4") = "0029" Then
                        RichLogs(" ⦁ IMEI 2 : ", Color.White, False, False)
                        RichLogs(BytesToAscii(value), Color.DeepSkyBlue, True, True)
                    ElseIf length = 12 And tag.ToString("X4") = "003A" Then
                        RichLogs(" ⦁ WiFi MAC : ", Color.White, False, False)
                        Dim st = String.Join(":", Enumerable.Range(0, value.Length \ 2).Select(Function(j) BytesToAscii(value).Substring(j * 2, 2)))
                        RichLogs(st, Color.DeepSkyBlue, True, True)
                    ElseIf length = 12 And tag.ToString("X4") = "004A" Then
                        RichLogs(" ⦁ WiFi MAC : ", Color.White, False, False)
                        Dim st = String.Join(":", Enumerable.Range(0, value.Length \ 2).Select(Function(j) BytesToAscii(value).Substring(j * 2, 2)))
                        RichLogs(st, Color.DeepSkyBlue, True, True)
                    ElseIf length = 12 And tag.ToString("X4") = "0058" Then
                        RichLogs(" ⦁ Bluetooth MAC : ", Color.White, False, False)
                        Dim st = String.Join(":", Enumerable.Range(0, value.Length \ 2).Select(Function(j) BytesToAscii(value).Substring(j * 2, 2)))
                        RichLogs(st, Color.DeepSkyBlue, True, True)
                    ElseIf length = 12 And tag.ToString("X4") = "0048" Then
                        RichLogs(" ⦁ Bluetooth MAC : ", Color.White, False, False)
                        Dim st = String.Join(":", Enumerable.Range(0, value.Length \ 2).Select(Function(j) BytesToAscii(value).Substring(j * 2, 2)))
                        RichLogs(st, Color.DeepSkyBlue, True, True)
                    ElseIf length = 15 And tag.ToString("X4") = "0010" Then
                        Console.WriteLine(value)
                        RichLogs(" ⦁ IMEI 1 : ", Color.White, False, False)
                        RichLogs(BytesToAscii(value), Color.DeepSkyBlue, True, True)
                        imei = BytesToAscii(value)
                    ElseIf length = 15 And tag.ToString("X4") = "0021" Then
                        Console.WriteLine(value)
                        RichLogs(" ⦁ IMEI 2 : ", Color.White, False, False)
                        RichLogs(BytesToAscii(value), Color.DeepSkyBlue, True, True)
                    ElseIf length = 12 And tag.ToString("X4") = "0032" Then
                        RichLogs(" ⦁ WiFi MAC : ", Color.White, False, False)
                        Console.WriteLine(value)
                        Dim st = String.Join(":", Enumerable.Range(0, value.Length \ 2).Select(Function(j) BytesToAscii(value).Substring(j * 2, 2)))
                        RichLogs(st, Color.DeepSkyBlue, True, True)
                    ElseIf length = 12 And tag.ToString("X4") = "0040" Then
                        Console.WriteLine(value)
                        RichLogs(" ⦁ Bluetooth MAC : ", Color.White, False, False)
                        Dim st = String.Join(":", Enumerable.Range(0, value.Length \ 2).Select(Function(j) BytesToAscii(value).Substring(j * 2, 2)))
                        RichLogs(st, Color.DeepSkyBlue, True, True)
                    Else
                        Console.WriteLine("tag:" & tag.ToString("X4") & " length:" & length)
                    End If
                    If aa.SelectedIndex = 4 Then
                        Return imei
                    End If
                    aa.SelectedIndex += 1
                    offset += 2 + length
                Next
                Return imei
            Catch ex As Exception
                RichLogs(ex.Message, Color.Red, True, True)
                Return Nothing
            End Try
        End Function
    End Class
End Namespace
