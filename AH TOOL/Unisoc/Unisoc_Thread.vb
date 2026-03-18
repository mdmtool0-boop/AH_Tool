Imports System.IO
Imports System.Runtime.InteropServices
Imports System.Text
Imports System.Text.RegularExpressions
Imports System.Threading
Imports adblib.Fastbootlib.fastboot
Imports AH_Tools.AH_Tools.Unisoc.api
Imports AH_Tools.AH_Tools.Unisoc.Unisoc_CMD
Imports AH_Tools.AH_Tools.usb
Imports AH_Tools.ColokToolUI
Imports Newtonsoft.Json.Linq

Namespace AH_Tools.Unisoc
    Public Class Unisoc_Thread
        Public Shared FDLpac_addr1 As String
        Public Shared FDLpac_addr2 As String
        Public Shared FDL1pac As Byte()
        Public Shared FDL2Pac As Byte()
        Public Shared m_err As String
        Public Shared REAL_IMEI1 As String
        Public Shared REAL_IMEI2 As String
        Public Shared m_code As UShort
        Public Shared m_errlog As String
        Public Shared m_chksumMode As ChecksumMode
        Public Shared m_currentCmd As CmdPktType
        Public Shared m_socType As SocType
        Public Shared CheckError As New Unisoc_ErrorCodeHelper
        Public Shared m_writer As Unisoc_ImageWriter
        Public Shared DiagPayload As Byte() = StringToByteArray("7E 00 00 00 00 08 00 FE 81 7E")
        'diag reset 
        Public Shared Function sw16(ByVal value As UShort) As UShort
            Return CUShort(((value And &HFF) << 8) Or (value >> 8))
        End Function
        Public Shared Function sw32(value As UInt32) As UInt32
            Return ((value And &HFF) << 24) Or ((value And &HFF00) << 8) Or ((value >> 8) And &HFF00) Or ((value >> 24) And &HFF)
        End Function
        Public Shared m_handle As Unisoc_Serial
        Public Shared Function InitatDevice(portme As String, procescpu As Boolean) As Boolean
            Try
                Dim bufferLength As UInteger = 1024
                Dim buffer = Marshal.AllocHGlobal(CInt(bufferLength))
                Dim data = New Byte(CInt(bufferLength) - 1) {}
                ProcessLog("Connection to devices...")
                RichLogs("Connection to devices... ", Color.White, False, False)
                PortIO.PortOpen(portme)
                If PortIO.serialPort.IsOpen Then
                    RichLogs("OK", Color.GreenYellow, True, True)
                    ProcessLog("Switch phone to DIAG mode... ")
                    RichLogs("Switch phone to DIAG mode... ", Color.White, False, False)
                    Dim datameta As Byte() = DiagPayload
                    PortIO.PortWrite(datameta)
                    Dim response = PortIO.PortRead()
                    Dim resp = Encoding.ASCII.GetString(response)
                    Console.WriteLine(BytesToHextring(response))
                    If resp.Contains("SPRD3") OrElse Not BytesToHextring(response).Substring(0, 2) = "00" Then
                        RichLogs($"Failed", Color.Red, True, True)
                        RichLogs($"Info : Do not press any button to enter diag mode.insert the USB cable into the device.", Color.Red, True, True)
                        PortIO.PortClose()
                        Return False
                    Else
                        RichLogs("OK", Color.GreenYellow, True, True)
                        PortIO.PortClose()
                    End If
                Else
                    RichLogs($"Failed", Color.Red, True, True)
                    RichLogs($"Info : Port Not Open", Color.Red, True, True)
                    Return False
                End If
                ProcessLog("Waiting for UniSoC DIAG device.....")
                RichLogs("Waiting for UniSoC DIAG device...", Color.White, False, False)
                Delay(5)
                If usbstate.finderusb(New List(Of String)() From {"sprd"}, "sprd") Then
                    RichLogs("OK", Color.GreenYellow, True, True)
                    ProcessLog("Connecting to MODEM...")
                    RichLogs("Connecting to MODEM...", Color.White, False, False)
                    PortIO.PortOpen(usbstate.portcom)
                    If PortIO.serialPort.IsOpen Then
                        Delay(2)
                        RichLogs("OK", Color.GreenYellow, True, True)
                    Else
                        RichLogs($"Failed", Color.Red, True, True)
                        RichLogs($"Info : Port Not Open", Color.Red, True, True)
                        Return False
                    End If
                Else
                    RichLogs($"Failed", Color.Red, True, True)
                    RichLogs($"Info : Device Not Found!", Color.Red, True, True)
                    Return False
                End If
                Return True
            Catch ex As Exception
                RichLogs($"Failed", Color.Red, True, True)
                RichLogs($"Info : {ex.Message}", Color.Red, True, True)
                Return False
            End Try
        End Function
        Public Shared Function DecodeImeiSpd(bcd() As Byte) As String
            Dim result As String = ""

            ' SPD IMEI exact 8 bytes
            For i = 0 To 7
                Dim b As Byte = bcd(i)

                Dim d1 As Integer = b And &HF         ' low nibble
                Dim d2 As Integer = (b >> 4) And &HF  ' high nibble

                ' SPD: hanya digit 0–9 yang valid
                If d1 <= 9 Then result &= d1.ToString()
                If d2 <= 9 Then result &= d2.ToString()
            Next

            Return result
        End Function
        Public Shared Function EncodeImeiSpd(imei As String) As Byte()
            imei = imei.Trim()
            If imei.Any(Function(c) Not Char.IsDigit(c)) Then
                Throw New Exception("IMEI harus angka semua!")
            End If
            If imei.Length < 15 Then
                Throw New Exception("IMEI harus minimal 15 digit.")
            End If
            If imei.Length > 15 Then
                imei = imei.Substring(0, 15)
            End If
            Dim b(7) As Byte   ' SPD selalu 8 byte
            Dim d0 = CInt(imei(0).ToString())
            b(0) = CByte(&HA0 Or d0)   ' 0xA + digit0
            Dim pos As Integer = 1
            For i = 1 To 14 Step 2
                Dim d1 = CInt(imei(i).ToString())
                Dim d2 = CInt(imei(i + 1).ToString())
                b(pos) = CByte((d2 << 4) Or d1)
                pos += 1
            Next
            Return b
        End Function
        Private Shared Function ExtractLine(text As String, key As String) As String
            Dim idx As Integer = text.IndexOf(key)
            If idx = -1 Then Return ""

            Dim start As Integer = idx + key.Length
            Dim endIdx As Integer = text.IndexOfAny({Chr(10), Chr(13)}, start)
            If endIdx = -1 Then endIdx = text.Length

            Return text.Substring(start, endIdx - start).Trim()
        End Function
        Public Shared Function HexToAscii(hex As String) As String
            Dim sb As New Text.StringBuilder()
            For i = 0 To hex.Length - 2 Step 2
                Dim b As Byte = Convert.ToByte(hex.Substring(i, 2), 16)
                sb.Append(ChrW(b))
            Next
            Return sb.ToString()
        End Function
        Public Shared Function GetBetween(src As String, a As String, b As String) As String
            Dim p1 = src.IndexOf(a)
            If p1 = -1 Then Return ""
            p1 += a.Length

            Dim p2 = src.IndexOf(b, p1)
            If p2 = -1 Then Return ""

            Return src.Substring(p1, p2 - p1).Trim()
        End Function

        Public Shared Function diag_info() As Boolean
            Thread.Sleep(10)
            Dim datameta = HexStringToBytes("7E00000000000800007E") '7E FF FF FF FF 08 00 00 00 7E 7E FF FF FF FF 00 08 00 00 7E
            RichLogs("Reading Hardware information... ", Color.White, False, True)
            PortIO.PortWrite(datameta)
            Thread.Sleep(1000)
            Dim response1 As Byte() = PortIO.PortRead()
            Dim tt As String = BytesToHextring(response1)
            Console.WriteLine("response1:" & tt)
            datameta = HexStringToBytes("7E FF FF FF FF 08 00 00 00 7E 7E FF FF FF FF 00 08 00 00 7E")
            PortIO.PortWrite(datameta)
            Thread.Sleep(1000)
            response1 = PortIO.PortRead()
            Delay(2)
            tt = BytesToHextring(response1)
            Dim respHex = BytesToHextring(response1)
            Dim ascii = HexToAscii(respHex)
            ascii = ascii.Replace(vbTab, " ")
            While ascii.Contains("  ")
                ascii = ascii.Replace("  ", " ")
            End While
            Console.WriteLine("ASCII Response:")
            Console.WriteLine(ascii)

            Dim fields = New String(,) {
    {"Platform Version", "Platform Version"},
    {"Project Version", "Project Version"},
    {"BASE Version", "BASE Version"},
    {"HW Version", "HW Version"}
}

            For i = 0 To fields.GetLength(0) - 1
                Dim key = fields(i, 0) & ": "
                Dim value = GetBetween(ascii, key, vbLf)

                If value <> "" Then
                    RichLogs(" ⦁ " & fields(i, 1) & " : ", Color.White, False, False)
                    RichLogs(value.ToUpper, Color.DeepSkyBlue, True, True)
                End If
            Next
            datameta = HexStringToBytes("7E01000000080000027E")
            PortIO.PortWrite(datameta)
            Thread.Sleep(1000)
            Dim buff As Byte() = PortIO.PortRead()
            Delay(2)
            Dim tmp = buff.Skip(9).Take(55).ToArray()
            Console.WriteLine("build:" & BytesToHextring(tmp))
            datameta = HexStringToBytes("7E000000000A005E8300007E")
            PortIO.PortWrite(datameta)
            Thread.Sleep(1000)
            buff = PortIO.PortRead()
            Console.WriteLine("imeidata:" & BytesToHextring(buff))
            Dim imei1Bytes(7) As Byte
            Dim imei2Bytes(7) As Byte
            Array.Copy(buff, 9, imei1Bytes, 0, 8)
            Array.Copy(buff, 17, imei2Bytes, 0, 8)
            RichLogs("Read device information... ", Color.White, False, True)
            If tmp IsNot Nothing Then
                RichLogs(" ⦁ Description : ", Color.White, False, False)
                RichLogs(Encoding.ASCII.GetString(tmp).ToUpper, Color.DeepSkyBlue, True, True)
            End If
            If imei1Bytes IsNot Nothing Then
                Console.WriteLine("imeidata1:" & BytesToHextring(imei1Bytes))
                RichLogs(" ⦁ IMEI 1 : ", Color.White, False, False)
                REAL_IMEI1 = DecodeImeiSpd(imei1Bytes)
                RichLogs(DecodeImeiSpd(imei1Bytes), Color.DeepSkyBlue, True, True)
            End If
            If imei2Bytes IsNot Nothing Then
                Console.WriteLine("imeidata2:" & BytesToHextring(imei2Bytes))
                RichLogs(" ⦁ IMEI 2 : ", Color.White, False, False)
                REAL_IMEI2 = DecodeImeiSpd(imei2Bytes)
                RichLogs(DecodeImeiSpd(imei2Bytes), Color.DeepSkyBlue, True, True)
            End If
            Return True
        End Function
        Public Shared Function ExtractSubstring(source As String, startDelimiter As String, endDelimiter As String) As String
            If Not source.Contains(startDelimiter) Then
                Return String.Empty
            End If
            If Not source.Contains(endDelimiter) Then
                Return String.Empty
            End If
            Dim startIndex As Integer = source.IndexOf(startDelimiter) + startDelimiter.Length
            Dim endIndex As Integer = source.IndexOf(endDelimiter, startIndex)
            If endIndex = -1 Then
                Return ""
            End If
            If endDelimiter = "" Then
                Return source.Substring(startIndex)
            End If
            Return source.Substring(startIndex, endIndex - startIndex)
        End Function
        Public Shared Function HexToString(ByVal Hex As Byte()) As String
            Dim Hes = BitConverter.ToString(Hex)
            Dim Hen = Hes.Replace("-", "")

            Dim Text As New StringBuilder(Hex.Length \ 2)
            For i As Integer = 0 To Hen.Length - 2 Step 2
                Dim byteValue As UInteger = Convert.ToUInt32(Hen.Substring(i, 2), 16)
                If byteValue >= 32 AndAlso byteValue <= 126 Then
                    Text.Append(Convert.ToChar(byteValue))
                Else
                    Text.Append("?")
                End If
            Next

            Dim regex As New Regex("\s+")
            Dim outputString As String = regex.Replace(Text.ToString, " ")
            Return outputString.Substring(0, 15)
        End Function
        Public Shared Function diag_reboot() As Boolean
            RichLogs("Rebooting device... ", Color.White, False, False)
            Thread.Sleep(10)
            Dim dataformat = StringToByteArray("7E 00 00 00 00 08 00 0C 08 7E")
            PortIO.PortWrite(dataformat)
            RichLogs("OK", Color.GreenYellow, True, True)
            Return True
        End Function
        Public Shared Function GenerateImei(imei1 As String, imei2 As String) As Byte()
            Dim header() As Byte = {&H7, &H0, &H0, &H0, &H74, &H0, &H5E, &H3}
            Dim reqData As New List(Of Byte)
            reqData.AddRange(header)
            ' IMEI1
            reqData.AddRange(EncodeImeiSpd(imei1))
            ' IMEI2
            reqData.AddRange(EncodeImeiSpd(imei2))
            For i = 1 To 90
                reqData.Add(0)
            Next
            Dim finalReqData As Byte() = reqData.ToArray()
            Dim crc = sw16(checksumSprdXModem(finalReqData, CType(finalReqData.Length, UInteger)))
            Dim crcBytes As Byte() = BitConverter.GetBytes(crc)
            reqData.AddRange(crcBytes)
            reqData.Insert(0, &H7E)
            reqData.Add(&H7E)
            Return reqData.ToArray()
        End Function

        Public Shared Function diag_Writeimei(imei1chek As Boolean, imei2chek As Boolean) As Boolean
            Try
                Thread.Sleep(10)
                Dim datameta = HexStringToBytes("7E00000000000800007E") '7E FF FF FF FF 08 00 00 00 7E 7E FF FF FF FF 00 08 00 00 7E
                RichLogs("Reading Hardware information... ", Color.White, False, True)
                PortIO.PortWrite(datameta)
                Thread.Sleep(1000)
                Dim response1 As Byte() = PortIO.PortRead()
                Dim tt As String = BytesToHextring(response1)
                Console.WriteLine("response1:" & tt)
                datameta = HexStringToBytes("7E FF FF FF FF 08 00 00 00 7E 7E FF FF FF FF 00 08 00 00 7E")
                PortIO.PortWrite(datameta)
                Thread.Sleep(1000)
                response1 = PortIO.PortRead()
                Delay(2)
                tt = BytesToHextring(response1)
                Dim respHex = BytesToHextring(response1)
                Dim ascii = HexToAscii(respHex)
                ascii = ascii.Replace(vbTab, " ")
                While ascii.Contains("  ")
                    ascii = ascii.Replace("  ", " ")
                End While
                Console.WriteLine("ASCII Response:")
                Console.WriteLine(ascii)

                Dim fields = New String(,) {
    {"Platform Version", "Platform Version"},
    {"Project Version", "Project Version"},
    {"BASE Version", "BASE Version"},
    {"HW Version", "HW Version"}
}

                For i = 0 To fields.GetLength(0) - 1
                    Dim key = fields(i, 0) & ": "
                    Dim value = GetBetween(ascii, key, vbLf)

                    If value <> "" Then
                        RichLogs(" ⦁ " & fields(i, 1) & " : ", Color.White, False, False)
                        RichLogs(value.ToUpper, Color.DeepSkyBlue, True, True)
                    End If
                Next
                datameta = HexStringToBytes("7E01000000080000027E")
                PortIO.PortWrite(datameta)
                Thread.Sleep(1000)
                Dim buff As Byte() = PortIO.PortRead()
                Delay(2)
                Dim tmp = buff.Skip(9).Take(55).ToArray()
                Console.WriteLine("build:" & BytesToHextring(tmp))
                RichLogs("Read device information... ", Color.White, False, True)
                If tmp IsNot Nothing Then
                    RichLogs(" ⦁ Description : ", Color.White, False, False)
                    RichLogs(Encoding.ASCII.GetString(tmp).ToUpper, Color.DeepSkyBlue, True, True)
                End If
                RichLogs("Repair Security... ", Color.White, False, False)
                Dim imeiwrite1 = ""
                Dim imeiwrite2 = ""
                If imei1chek Then
                    imeiwrite1 = Main.Menu_SPD.Txt_Imei1Flash.Text
                Else
                    imeiwrite1 = REAL_IMEI1
                End If
                If imei2chek Then
                    imeiwrite2 = Main.Menu_SPD.Txt_Imei2Flash.Text
                Else
                    imeiwrite2 = REAL_IMEI2
                End If
                Thread.Sleep(10)
                Dim dataimei = GenerateImei(imeiwrite1, imeiwrite2)
                Console.WriteLine("GenerateImei:" & BytesToHexString(dataimei))
                PortIO.PortWrite(dataimei)
                Thread.Sleep(1000)
                Dim response = PortIO.PortRead()
                Delay(2)
                Console.WriteLine("read1:" & BytesToHexString(response))
                datameta = HexStringToBytes("7E070000000A005E0100007E")
                PortIO.PortWrite(datameta)
                Thread.Sleep(1000)
                response = PortIO.PortRead()
                Delay(2)
                Console.WriteLine("read2:" & BytesToHexString(response))
                RichLogs("OK", Color.GreenYellow, True, True)
                datameta = HexStringToBytes("7E0800000009000D07007E")
                RichLogs("Check New Security.... ", Color.White, False, False)
                PortIO.PortWrite(dataimei)
                Thread.Sleep(1000)
                response = PortIO.PortRead()
                Console.WriteLine("read3:" & BytesToHexString(response))
                RichLogs("OK", Color.GreenYellow, True, True)
                RichLogs("Reading New IMEI... ", Color.White, False, True)
                datameta = HexStringToBytes("7E000000000A005E8300007E")
                PortIO.PortWrite(datameta)
                Thread.Sleep(1000)
                buff = PortIO.PortRead()
                Console.WriteLine("imeidata:" & BytesToHextring(buff))
                Dim imei1Bytes(7) As Byte
                Dim imei2Bytes(7) As Byte
                Array.Copy(buff, 9, imei1Bytes, 0, 8)
                Array.Copy(buff, 17, imei2Bytes, 0, 8)
                If imei1Bytes IsNot Nothing Then
                    Console.WriteLine("imeidata1:" & BytesToHextring(imei1Bytes))
                    RichLogs(" ⦁ IMEI 1 : ", Color.White, False, False)
                    RichLogs(DecodeImeiSpd(imei1Bytes), Color.DeepSkyBlue, True, True)
                End If
                If imei2Bytes IsNot Nothing Then
                    Console.WriteLine("imeidata2:" & BytesToHextring(imei2Bytes))
                    RichLogs(" ⦁ IMEI 2 : ", Color.White, False, False)
                    RichLogs(DecodeImeiSpd(imei2Bytes), Color.DeepSkyBlue, True, True)
                End If
                Return True
            Catch ex As Exception
                Return False
            End Try
        End Function
        Public Shared Function diag_frpformat() As Boolean
            diag_info()
            Thread.Sleep(1000)
            RichLogs("Resetting FRP... ", Color.White, False, False)
            Dim response = PortIO.PortRead()
            Console.WriteLine("read1:" & BytesToHexString(response))
            Dim dataformat = StringToByteArray("7E 02 00 00 00 18 00 68 00 41 54 2B 53 50 44 49 41 47 3D 22 41 54 5A 22 0D 7E")
            PortIO.PortWrite(dataformat)
            Thread.Sleep(1000)
            response = PortIO.PortRead()
            Console.WriteLine("read2:" & BytesToHexString(response))
            dataformat = StringToByteArray("7E 03 00 00 00 21 00 68 00 41 54 2B 53 50 44 49 41 47 3D 22 61 74 23 23 72 65 73 65 74 70 73 77 22 0D 7E")
            PortIO.PortWrite(dataformat)
            Thread.Sleep(1000)
            response = PortIO.PortRead()
            Console.WriteLine("read3:" & BytesToHexString(response))
            dataformat = StringToByteArray("7E 04 00 00 00 21 00 68 00 41 54 2B 53 50 44 49 41 47 3D 22 61 74 23 23 72 65 73 65 74 66 72 70 22 0D 7E")
            PortIO.PortWrite(dataformat)
            Thread.Sleep(1000)
            response = PortIO.PortRead()
            Console.WriteLine("read4:" & BytesToHexString(response))
            dataformat = StringToByteArray("00 00 7E 05 00 00 00 24 00 68 00 41 54 2B 53 50 44 49 41 47 3D 22 41 54 2B 46 41 43 54 4F 52 53 54 3D 30 2C 30 22 0D 7E")
            PortIO.PortWrite(dataformat)
            Thread.Sleep(1000)
            response = PortIO.PortRead()
            Console.WriteLine("read5:" & BytesToHexString(response))
            dataformat = StringToByteArray("7E 06 00 00 00 20 00 68 00 41 54 2B 53 50 44 49 41 47 3D 22 41 54 2B 46 52 50 52 45 53 45 54 22 0D 7E")
            PortIO.PortWrite(dataformat)
            Thread.Sleep(1000)
            response = PortIO.PortRead()
            Console.WriteLine("read6:" & BytesToHexString(response))
            dataformat = StringToByteArray("00 7E 07 00 00 00 20 00 68 00 41 54 2B 53 50 44 49 41 47 3D 22 41 54 2B 45 54 53 52 45 53 45 54 22 0D 7E")
            PortIO.PortWrite(dataformat)
            Thread.Sleep(1000)
            response = PortIO.PortRead()
            Console.WriteLine("read7:" & BytesToHexString(response))
            dataformat = StringToByteArray("00 7E 07 00 00 00 20 00 68 00 41 54 2B 53 50 44 49 41 47 3D 22 41 54 2B 45 54 53 52 45 53 45 54 22 0D 7E")
            PortIO.PortWrite(dataformat)
            response = PortIO.PortRead()
            Console.WriteLine("read8:" & BytesToHexString(response))
            RichLogs("OK", Color.GreenYellow, True, True)
            Return True
        End Function
        Public Shared Function diag_format() As Boolean
            diag_info()
            Thread.Sleep(1000)
            RichLogs("Resetting userdata... ", Color.White, False, False)
            Dim response = PortIO.PortRead()
            Console.WriteLine("read1:" & BytesToHexString(response))
            Dim dataformat = StringToByteArray("7E 02 00 00 00 18 00 68 00 41 54 2B 53 50 44 49 41 47 3D 22 41 54 5A 22 0D 7E")
            PortIO.PortWrite(dataformat)
            Thread.Sleep(1000)
            response = PortIO.PortRead()
            Console.WriteLine("read2:" & BytesToHexString(response))
            dataformat = StringToByteArray("7E 03 00 00 00 21 00 68 00 41 54 2B 53 50 44 49 41 47 3D 22 61 74 23 23 72 65 73 65 74 70 73 77 22 0D 7E")
            PortIO.PortWrite(dataformat)
            Thread.Sleep(1000)
            response = PortIO.PortRead()
            Console.WriteLine("read3:" & BytesToHexString(response))
            dataformat = StringToByteArray("7E 04 00 00 00 21 00 68 00 41 54 2B 53 50 44 49 41 47 3D 22 61 74 23 23 72 65 73 65 74 66 72 70 22 0D 7E")
            PortIO.PortWrite(dataformat)
            Thread.Sleep(1000)
            response = PortIO.PortRead()
            Console.WriteLine("read4:" & BytesToHexString(response))
            dataformat = StringToByteArray("00 00 7E 05 00 00 00 24 00 68 00 41 54 2B 53 50 44 49 41 47 3D 22 41 54 2B 46 41 43 54 4F 52 53 54 3D 30 2C 30 22 0D 7E")
            PortIO.PortWrite(dataformat)
            Thread.Sleep(1000)
            response = PortIO.PortRead()
            Console.WriteLine("read5:" & BytesToHexString(response))
            dataformat = StringToByteArray("7E 06 00 00 00 20 00 68 00 41 54 2B 53 50 44 49 41 47 3D 22 41 54 2B 46 52 50 52 45 53 45 54 22 0D 7E")
            PortIO.PortWrite(dataformat)
            Thread.Sleep(1000)
            response = PortIO.PortRead()
            Console.WriteLine("read6:" & BytesToHexString(response))
            dataformat = StringToByteArray("00 7E 07 00 00 00 20 00 68 00 41 54 2B 53 50 44 49 41 47 3D 22 41 54 2B 45 54 53 52 45 53 45 54 22 0D 7E")
            PortIO.PortWrite(dataformat)
            Thread.Sleep(1000)
            response = PortIO.PortRead()
            Console.WriteLine("read7:" & BytesToHexString(response))
            dataformat = StringToByteArray("00 7E 07 00 00 00 20 00 68 00 41 54 2B 53 50 44 49 41 47 3D 22 41 54 2B 45 54 53 52 45 53 45 54 22 0D 7E")
            PortIO.PortWrite(dataformat)
            response = PortIO.PortRead()
            Console.WriteLine("read8:" & BytesToHexString(response))
            RichLogs("OK", Color.GreenYellow, True, True)
            Return True
        End Function
        Public Shared Function Init_format() As Boolean
            Try
                m_handle.setTimeout(300, 300)
                SPD_Hardware()
                RichLogs("Reading Partition...", Color.White, False, False)
                Dim entries As New List(Of DiskEntry)
                ReadGPT(entries)
                RichLogs("[" & entries.Count & "]", Color.GreenYellow, True, True)
                m_handle.setTimeout(120000, 120000)
                read_sytem_info(entries)
                RichLogs("Reseting Data...", Color.White, False, False)
                Format_data()
                RichLogs("Reseting FRP...", Color.White, False, False)
                Dim tuple = SearchEntries(entries, "persist")
                Dim value As Boolean = tuple.value
                Dim sizes As ULong = tuple.size
                If value Then
                    FormatFile("persist", sizes)
                End If
                Return Reboot()
            Catch ex As Exception
                RichLogs($"Failed", Color.Red, True, True)
                RichLogs($"Info : {ex.Message}", Color.Red, True, True)
                Return False
            End Try
        End Function
        Public Shared Function Init_gpt() As Boolean
            Try
                m_handle.setTimeout(300, 300)
                SPD_Hardware()
                RichLogs("Reading Partition...", Color.White, False, False)
                Dim entries As New List(Of DiskEntry)
                ReadGPT(entries)
                RichLogs("[" & entries.Count & "]", Color.GreenYellow, True, True)
                m_handle.setTimeout(120000, 120000)
                read_sytem_info(entries)
                For Each entry In entries
                    Main.Menu_SPD.DataViewSPD.Invoke(Sub() Main.Menu_SPD.DataViewSPD.Rows.Add(New Object() {False, entry.m_partition, "double click to add files", Passhex(Hex(entry.m_filelength)), GetFileSize(entry.m_length), entry.m_length, PartSPD(entry.m_partition), String.Empty}))
                Next
                If Not Main.Menu_SPD.DataViewSPD.RowCount = 0 Then
                    Main.Menu_SPD.SimpleButton5.Invoke(Sub() Main.Menu_SPD.SimpleButton5.Enabled = True)
                    Main.Menu_SPD.SimpleButton6.Invoke(Sub() Main.Menu_SPD.SimpleButton6.Enabled = True)
                    Main.Menu_SPD.SimpleButton3.Invoke(Sub() Main.Menu_SPD.SimpleButton3.Enabled = True)
                End If
                Return True
            Catch ex As Exception
                RichLogs($"Failed", Color.Red, True, True)
                RichLogs($"Info : {ex.Message}", Color.Red, True, True)
                Return False
            End Try
        End Function
        Public Shared Function PartSPD(part As String) As String
            Dim result As String = "CODE2"
            If part.Contains("userdata") Then
                result = "YAFFS_IMG2"
            End If
            If part.Contains("cache") Then
                result = "YAFFS_IMG2"
            End If
            If part.Contains("fixnv") Then
                result = "NV_COMM"
            End If
            If part.Contains("splloader") Then
                result = "UBOOT_LOADER2"
            End If
            If part.Contains("uboot") Then
                result = "UBOOT_LOADER2"
            End If
            Return result
        End Function
        Public Shared Function Init_formatfrp() As Boolean
            Try
                m_handle.setTimeout(300, 300)
                SPD_Hardware()
                RichLogs("Reading Partition...", Color.White, False, False)
                Dim entries As New List(Of DiskEntry)
                ReadGPT(entries)
                RichLogs("[" & entries.Count & "]", Color.GreenYellow, True, True)
                m_handle.setTimeout(120000, 120000)
                read_sytem_info(entries)
                RichLogs("Reseting FRP...", Color.White, False, False)
                Dim tuple = SearchEntries(entries, "persist")
                Dim value As Boolean = tuple.value
                Dim sizes As ULong = tuple.size
                If value Then
                    FormatFile("persist", sizes)
                End If
                Return Reboot()
            Catch ex As Exception
                RichLogs($"Failed", Color.Red, True, True)
                RichLogs($"Info : {ex.Message}", Color.Red, True, True)
                Return False
            End Try
        End Function
        Public Shared Function Init_formatsafe1() As Boolean
            Try
                m_handle.setTimeout(300, 300)
                SPD_Hardware()
                RichLogs("Reading Partition...", Color.White, False, False)
                Dim entries As New List(Of DiskEntry)
                ReadGPT(entries)
                RichLogs("[" & entries.Count & "]", Color.GreenYellow, True, True)
                m_handle.setTimeout(120000, 120000)
                read_sytem_info(entries)
                RichLogs("Reseting Safe...", Color.White, False, False)
                Dim misc = SearchEntries(entries, "misc")
                Dim misc_value As Boolean = misc.value
                Dim misc_size = misc.size
                If misc_value Then
                    WritePartition("misc", misc_size, CurDir() & "/data/misc/emmc_para_1")
                End If
                RichLogs("Reseting FRP...", Color.White, False, False)
                Dim tuple = SearchEntries(entries, "persist")
                Dim value As Boolean = tuple.value
                Dim sizes As ULong = tuple.size
                If value Then
                    FormatFile("persist", sizes)
                End If
                Return Reboot()
            Catch ex As Exception
                RichLogs($"Failed", Color.Red, True, True)
                RichLogs($"Info : {ex.Message}", Color.Red, True, True)
                Return False
            End Try
        End Function
        Public Shared Function Init_formatsafe2() As Boolean
            Try
                m_handle.setTimeout(300, 300)
                SPD_Hardware()
                RichLogs("Reading Partition...", Color.White, False, False)
                Dim entries As New List(Of DiskEntry)
                ReadGPT(entries)
                RichLogs("[" & entries.Count & "]", Color.GreenYellow, True, True)
                m_handle.setTimeout(120000, 120000)
                read_sytem_info(entries)
                RichLogs("Reseting Safe...", Color.White, False, False)
                Dim misc = SearchEntries(entries, "misc")
                Dim misc_value As Boolean = misc.value
                Dim misc_size = misc.size
                If misc_value Then
                    WritePartition("misc", misc_size, CurDir() & "/data/misc/emmc_para_1")
                End If
                RichLogs("Reseting FRP...", Color.White, False, False)
                Dim tuple = SearchEntries(entries, "persist")
                Dim value As Boolean = tuple.value
                Dim sizes As ULong = tuple.size
                If value Then
                    FormatFile("persist", sizes)
                End If
                Return Reboot()
            Catch ex As Exception
                RichLogs($"Failed", Color.Red, True, True)
                RichLogs($"Info : {ex.Message}", Color.Red, True, True)
                Return False
            End Try
        End Function
        Public Shared Function SearchEntries(entry As List(Of DiskEntry), partitions As String) As (value As Boolean, size As ULong)
            If entry.Count <= 0 Then
                Return (False, 0)
            End If
            For i As Integer = 0 To entry.Count - 1
                If partitions = entry(i).m_partition Then
                    Return (True, entry(i).m_length)
                End If
            Next
            Return (False, 0)
        End Function
        Public Shared Function WritePartition(partname As String, partsize As ULong, location As String) As Boolean
            m_code = 0
            m_errlog = String.Empty
            Dim buff() As Byte = File.ReadAllBytes(location)
            Dim len As Long = partsize
            Dim writen As Long = 0
            Dim buffLen As UInt64 = &H1000
            If partsize > &HFFFFFF Then
                buffLen = &H3180
            End If
            Try
                Dim argData_Start As Byte() = CheckPartition(partname, partsize)
                writeRequest(CmdPktType.BSL_CMD_START_DATA, argData_Start)
                If Not readAck() Then
                    RichLogs("Failed", Color.Red, True, True)
                    RichLogs("ERROR:" & CheckError.GetDescription(m_code), Color.Silver, True, True)
                    Return False
                End If
                While len > 0
                    ProcessBar1(writen, buff.Length)
                    ProcessLog("Writing block 0x" & Passhex($"{writen:x}"))
                    If len > buffLen Then
                        writeRequest(CmdPktType.BSL_CMD_MIDST_DATA, TakeByte(buff, writen, buffLen))
                        If Not readAck() Then
                            RichLogs("Failed", Color.Red, True, True)
                            RichLogs("ERROR:" & CheckError.GetDescription(m_code), Color.Silver, True, True)
                            Return False
                        End If
                        len -= buffLen
                        writen += buffLen
                    Else
                        writeRequest(CmdPktType.BSL_CMD_MIDST_DATA, TakeByte(buff, writen, len))
                        If Not readAck() Then
                            RichLogs("Failed", Color.Red, True, True)
                            RichLogs("ERROR:" & CheckError.GetDescription(m_code), Color.Silver, True, True)
                            Return False
                        End If
                        len = 0
                    End If
                End While
                ' BSL_CMD_END_DATA
                writeRequest(CmdPktType.BSL_CMD_END_DATA, Nothing)
                If Not readAck() Then
                    RichLogs("Failed", Color.Red, True, True)
                    RichLogs("ERROR:" & CheckError.GetDescription(m_code), Color.Silver, True, True)
                    Return False
                End If
                RichLogs("OK", Color.GreenYellow, True, True)
                Return True
            Catch ex As Exception
                RichLogs("Failed", Color.Red, True, True)
                RichLogs(ex.Message, Color.Red, True, True)
                Return False
            End Try
        End Function
        Public Shared Function InitspdDevice(portme As String, procescpu As Boolean) As Boolean
            Try
                ProcessLog("Connection to devices...")
                m_chksumMode = ChecksumMode.XMODEM
                m_currentCmd = CmdPktType.BSL_PKT_TYPE_MIN
                m_socType = SocType.SOC_TYPE_OLD
                RichLogs("Connection to devices... ", Color.White, False, False)
                m_handle = New Unisoc_Serial(Unisoc_Serial.IO_TYPE.SYNC_IO)
                m_handle.setPortname(portme)
                m_handle.setErrlog(m_err)
                If Not m_handle.open Then
                    RichLogs("Failed", Color.Red, True, True)
                    Return False
                End If
                RichLogs("OK", Color.GreenYellow, True, True)
                m_handle.setTimeout(3000, 3000)
                Return SendLoader(procescpu)
            Catch ex As Exception
                RichLogs($"Failed", Color.Red, True, True)
                RichLogs($"Info : {ex.Message}", Color.Red, True, True)
                Return False
            End Try
        End Function
        Public Shared Function RandomBound(min As Integer, max As Integer) As Integer
            Static rnd As New Random()
            Return rnd.Next(min, max + 1)
        End Function
        Public Shared bufflen As Integer = &H210
        Public Shared Function SendLoader(procescpu As Boolean) As Boolean
            Dim res As Byte() = New Byte(1023) {}
            m_chksumMode = ChecksumMode.XMODEM
            If procescpu Then
                ProcessLog("Handshaking...")
                RichLogs("Handshaking... ", Color.White, False, False)
                Dim info = readVersion()
                writeRequest(CmdPktType.BSL_CMD_CONNECT)
                If Not readAck() Then
                    RichLogs("Failed", Color.Red, True, True)
                    RichLogs("ERROR:" & CheckError.GetDescription(m_code), Color.Silver, True, True)
                End If
                RichLogs("OK", Color.GreenYellow, True, True)
                RichLogs(" ⦁ Protocol : ", Color.White, False, False)
                RichLogs(info, Color.DeepSkyBlue, True, True)
                RichLogs("Sending FDL...", Color.White, False, False)
                Dim fdl = FDL1pac
                Dim pkt As New List(Of Byte)()
                Dim dataPkt As New DataPkt()
                dataPkt.addr = sw32(HexToDec(FDLpac_addr1))
                dataPkt.size = sw32(fdl.Length)
                pkt.AddRange(BitConverter.GetBytes(dataPkt.addr))
                pkt.AddRange(BitConverter.GetBytes(dataPkt.size))
                writeRequest(CmdPktType.BSL_CMD_START_DATA, pkt.ToArray)
                If Not readAck() Then
                    RichLogs("Failed", Color.Red, True, True)
                    RichLogs("ERROR:" & CheckError.GetDescription(m_code), Color.Silver, True, True)
                    Return False
                End If
                Dim len As Integer = fdl.Length
                Dim written As Integer = 0
                bufflen = &H210
                While len > 0
                    Dim writelen As Integer = Math.Min(len, bufflen)
                    Dim pkt_mid As Byte() = New Byte(writelen - 1) {}
                    Array.Copy(fdl, written, pkt_mid, 0, writelen)
                    writeRequest(CmdPktType.BSL_CMD_MIDST_DATA, pkt_mid)
                    If Not readAck() Then
                        RichLogs("Failed", Color.Red, True, True)
                        RichLogs("ERROR:" & CheckError.GetDescription(m_code), Color.Silver, True, True)
                        Return False
                    End If
                    written += writelen
                    len -= writelen
                    ProcessBar1(written, fdl.Length)
                    ProcessLog("Sending Loader " & Passhex($"{written:x}"))
                End While
                writeRequest(CmdPktType.BSL_CMD_END_DATA)
                If Not readAck() Then
                    RichLogs("Failed", Color.Red, True, True)
                    RichLogs("ERROR:" & CheckError.GetDescription(m_code), Color.Silver, True, True)
                    Return False
                End If
                writeRequest(CmdPktType.BSL_CMD_EXEC_DATA)
                If Not readAck() Then
                    RichLogs("Failed", Color.Red, True, True)
                    RichLogs("ERROR:" & CheckError.GetDescription(m_code), Color.Silver, True, True)
                    Return False
                End If
                RichLogs("OK", Color.GreenYellow, True, True)
                RichLogs("Sending NAND_FDL... ", Color.White, False, False)
                m_chksumMode = ChecksumMode.FDL
                Dim cc = ""
                For i = 0 To 12
                    cc = readVersion2()
                    If Not cc = "" Then
                        Exit For
                    End If
                Next
                If cc = "" Then
                    RichLogs("Failed", Color.Red, True, True)
                    RichLogs("ERROR:" & CheckError.GetDescription(m_code), Color.Silver, True, True)
                    Return False
                End If
                writeRequest(CmdPktType.BSL_CMD_CONNECT)
                If Not readAck() Then
                    RichLogs("Failed", Color.Red, True, True)
                    RichLogs("ERROR:" & CheckError.GetDescription(m_code), Color.Silver, True, True)
                    Return False
                End If
                Dim fdl2 = FDL2Pac
                Dim pkt2 As New List(Of Byte)()
                Dim dataPkt2 As New DataPkt()
                dataPkt2.addr = sw32(HexToDec(FDLpac_addr2))
                dataPkt2.size = sw32(fdl2.Length)
                pkt2.AddRange(BitConverter.GetBytes(dataPkt2.addr))
                pkt2.AddRange(BitConverter.GetBytes(dataPkt2.size))
                writeRequest(CmdPktType.BSL_CMD_START_DATA, pkt2.ToArray)
                If Not readAck() Then
                    RichLogs("Failed", Color.Red, True, True)
                    RichLogs("ERROR:" & CheckError.GetDescription(m_code), Color.Silver, True, True)
                    Return False
                End If
                len = fdl2.Length
                written = 0
                bufflen = &H840
                While len > 0
                    Dim writelen As Integer = Math.Min(len, bufflen)
                    Dim pkt_mid As Byte() = New Byte(writelen - 1) {}
                    Array.Copy(fdl2, written, pkt_mid, 0, writelen)
                    writeRequest(CmdPktType.BSL_CMD_MIDST_DATA, pkt_mid)
                    If Not readAck() Then
                        RichLogs("Failed", Color.Red, True, True)
                        RichLogs("ERROR:" & CheckError.GetDescription(m_code), Color.Silver, True, True)
                        Return False
                    End If
                    written += writelen
                    len -= writelen
                    ProcessBar1(written, fdl2.Length)
                    ProcessLog("Sending Loader " & Passhex($"{written:x}"))
                End While
                writeRequest(CmdPktType.BSL_CMD_END_DATA)
                If Not readAck() Then
                    RichLogs("Failed", Color.Red, True, True)
                    RichLogs("ERROR:" & CheckError.GetDescription(m_code), Color.Silver, True, True)
                    Return False
                End If
                RichLogs("OK", Color.GreenYellow, True, True)
                RichLogs(" ⦁ Boot Ver : ", Color.White, False, False)
                RichLogs(cc, Color.DeepSkyBlue, True, True)
                ProcessLog("Checking Connection... ")
                RichLogs("Checking Connection... ", Color.White, False, False)
                writeRequest(CmdPktType.BSL_CMD_EXEC_DATA)
                ReDim res(66)
                For i = 0 To 9
                    Dim retlen As Integer = readdata(res, &H42)
                    If Not retlen = -1 Then
                        Array.Resize(res, retlen)
                        Exit For
                    End If
                Next
            Else
                m_chksumMode = ChecksumMode.XMODEM
                RichLogs("Reading database...", Color.White, False, False)
                Console.WriteLine("soc=" & Main.Menu_SPD.SoCSPD)
                SearchHwConfig(Main.Menu_SPD.SoCSPD)
                RichLogs("OK", Color.GreenYellow, True, True)
                RichLogs("Handshaking... ", Color.White, False, False)
                Dim info = readVersion()
                writeRequest(CmdPktType.BSL_CMD_CONNECT)
                If Not readAck() Then
                    RichLogs("Failed", Color.Red, True, True)
                    RichLogs("ERROR:" & CheckError.GetDescription(m_code), Color.Silver, True, True)
                    Return False
                End If
                RichLogs("OK", Color.GreenYellow, True, True)
                RichLogs(" ⦁ Protocol : ", Color.White, False, False)
                RichLogs(info, Color.GreenYellow, True, True)
                RichLogs("Sending payload...", Color.White, False, False)
                Dim payload = User_Services.programs_download("brand/UNISOC/" & m_hwinfo.m_description & "_payload.bin")
                Dim pkt As New List(Of Byte)()
                Dim dataPkt As New DataPkt()
                dataPkt.addr = sw32(m_hwinfo.m_payloadAddr)
                dataPkt.size = sw32(payload.Length)
                pkt.AddRange(BitConverter.GetBytes(dataPkt.addr))
                pkt.AddRange(BitConverter.GetBytes(dataPkt.size))
                writeRequest(CmdPktType.BSL_CMD_START_DATA, pkt.ToArray)
                If Not readAck() Then
                    RichLogs("Failed", Color.Red, True, True)
                    RichLogs("ERROR:" & CheckError.GetDescription(m_code), Color.Silver, True, True)
                    Return False
                End If
                Dim len As Integer = payload.Length
                Dim written As Integer = 0
                bufflen = &H210
                While len > 0
                    Dim writelen As Integer = Math.Min(len, bufflen)
                    Dim pkt5 As Byte() = New Byte(writelen - 1) {}
                    Array.Copy(payload, written, pkt5, 0, writelen)
                    writeRequest(CmdPktType.BSL_CMD_MIDST_DATA, pkt5)
                    If Not readAck() Then
                        RichLogs("Failed", Color.Red, True, True)
                        RichLogs("ERROR:" & CheckError.GetDescription(m_code), Color.Silver, True, True)
                        Return False
                    End If
                    written += writelen
                    len -= writelen
                    ProcessBar1(written, payload.Length)
                    ProcessLog("Sending payload 0x" & Passhex($"{written:x}"))
                End While
                writeRequest(CmdPktType.BSL_CMD_END_DATA)
                If Not readAck() Then
                    RichLogs("Failed", Color.Red, True, True)
                    RichLogs("ERROR:" & CheckError.GetDescription(m_code), Color.Silver, True, True)
                    Return False
                End If
                RichLogs("OK", Color.GreenYellow, True, True)
                ProcessLog("Sending authdata... ")
                RichLogs("Sending authdata... ", Color.White, False, False)
                Dim req As New List(Of Byte)()
                For i As Integer = 0 To 199
                    Dim addr As UInt32 = m_hwinfo.m_randomAddr + (CUShort(RandomBound(1, CUShort(m_hwinfo.m_randomBound))) * 8UI)
                    Dim val As UInt32 = CUInt(RandomBound(1, &HFFFF))
                    dataPkt = New DataPkt With {
                    .addr = sw32(addr),
                    .size = sw32(4UI)
                }
                    req.Clear()
                    req.AddRange(StructToBytes(dataPkt))
                    writeRequest(CmdPktType.BSL_CMD_START_DATA, req.ToArray())
                    If Not readAck() Then
                        RichLogs("Failed", Color.Red, True, True)
                        RichLogs("ERROR:" & CheckError.GetDescription(m_code), Color.Silver, True, True)
                        Return False
                    End If
                    Dim valBuff(3) As Byte
                    Buffer.BlockCopy(BitConverter.GetBytes(val), 0, valBuff, 0, 4)
                    writeRequest(CmdPktType.BSL_CMD_MIDST_DATA, valBuff)
                    If Not readAck() Then
                        RichLogs("Failed", Color.Red, True, True)
                        RichLogs("ERROR:" & CheckError.GetDescription(m_code), Color.Silver, True, True)
                        Return False
                    End If
                Next
                dataPkt = New DataPkt With {
                .addr = sw32(m_hwinfo.m_keyAddr),
                .size = sw32(If(m_hwinfo.m_keyValue > &HFFFFFFFFUI, 8UI, 4UI))
                }
                req.Clear()
                req.AddRange(StructToBytes(dataPkt))
                writeRequest(CmdPktType.BSL_CMD_START_DATA, req.ToArray())
                If Not readAck() Then
                    RichLogs("Failed", Color.Red, True, True)
                    RichLogs("ERROR:" & CheckError.GetDescription(m_code), Color.Silver, True, True)
                    Return False
                End If
                If m_hwinfo.m_keyValue > &HFFFFFFFFUI Then
                    Dim buff(7) As Byte
                    Buffer.BlockCopy(BitConverter.GetBytes(CULng(m_hwinfo.m_keyValue)), 0, buff, 0, 8)
                    writeRequest(CmdPktType.BSL_CMD_MIDST_DATA, buff)
                Else
                    Dim buff(3) As Byte
                    Buffer.BlockCopy(BitConverter.GetBytes(CUInt(m_hwinfo.m_keyValue)), 0, buff, 0, 4)
                    writeRequest(CmdPktType.BSL_CMD_MIDST_DATA, buff)
                End If
                Dim keyload = ReadPacket()
                If BytesToHextring(keyload) = "" Then
                    RichLogs("failed", Color.Red, True, True)
                    RichLogs("ERROR:AUTH KEY READ ERROR!", Color.Red, True, True)
                    Return False
                End If
                Console.WriteLine("keyload:" & BytesToHextring(keyload))
                ' ============================
                ' CONNECT SERVER (boot key)
                ' ============================
                Dim Key(15) As Byte
                GetBootKey(keyload, Key)
                Console.WriteLine("key:" & BytesToHextring(Key))
                If Key.Length = 0 Then
                    Console.WriteLine("ALGO KEY NOT LOADED")
                    Return False
                End If
                Console.WriteLine("key:" & BytesToHextring(Key))
                RichLogs("OK", Color.GreenYellow, True, True)
                For i = 0 To 1
                    RichLogs("Sending preloader" & i + 1 & "...", Color.White, False, False)
                    Dim preloader = User_Services.programs_download("brand/UNISOC/" & m_hwinfo.m_description & "_preloader" & i + 1 & ".bin")
                    If preloader.Length = 0 Then
                        RichLogs("failed", Color.Red, True, True)
                        RichLogs("ERROR:file not found", Color.Red, True, True)
                        Return False
                    End If
                    Console.WriteLine("preloader size=" & preloader.Length)
                    Console.WriteLine("before =" & BytesToHextring(preloader))
                    Unisoc_lib.rc4Skip(Key, Key.Length, 0, preloader, preloader.Length)
                    Console.WriteLine("after =" & BytesToHextring(preloader))
                    Dim address As UInt32 = If(i = 0, m_hwinfo.m_preload1Addr, m_hwinfo.m_preload2Addr)
                    dataPkt = New DataPkt With {
                    .addr = sw32(address),
                    .size = sw32(preloader.Length)
                    }
                    req.Clear()
                    req.AddRange(StructToBytes(dataPkt))
                    writeRequest(CmdPktType.BSL_CMD_START_DATA, req.ToArray())
                    Console.WriteLine("ack")
                    If Not readAck() Then
                        RichLogs("Failed", Color.Red, True, True)
                        RichLogs("ERROR:" & CheckError.GetDescription(m_code), Color.Silver, True, True)
                        Return False
                    End If
                    len = preloader.Length
                    written = 0
                    bufflen = &H210
                    While len > 0
                        Dim writelen As Integer = Math.Min(len, bufflen)
                        Dim chunk As Byte() = preloader.Skip(written).Take(writelen).ToArray()
                        writeRequest(CmdPktType.BSL_CMD_MIDST_DATA, chunk)
                        If Not readAck() Then
                            RichLogs("Failed", Color.Red, True, True)
                            RichLogs("ERROR:" & CheckError.GetDescription(m_code), Color.Silver, True, True)
                            Return False
                        End If
                        written += writelen
                        len -= writelen
                        ProcessBar1(written, preloader.Length)
                        ProcessLog("Sending preloader 0x" & Passhex($"{written:x}"))
                    End While
                    Console.WriteLine("end")
                    writeRequest(CmdPktType.BSL_CMD_END_DATA)
                    If Not readAck() Then
                        RichLogs("Failed", Color.Red, True, True)
                        RichLogs("ERROR:" & CheckError.GetDescription(m_code), Color.Silver, True, True)
                    End If
                    Console.WriteLine("exec")
                    writeRequest(CmdPktType.BSL_CMD_EXEC_DATA)
                    If Not readAck() Then
                        RichLogs("Failed", Color.Red, True, True)
                        RichLogs("ERROR:" & CheckError.GetDescription(m_code), Color.Silver, True, True)
                    End If
                    RichLogs("OK", Color.GreenYellow, True, True)
                Next
                ProcessLog("Booting loader... ")
                RichLogs("Booting loader...", Color.White, False, False)
                m_chksumMode = ChecksumMode.FDL
                Dim cc As String = ""
                For i = 0 To 12
                    cc = readVersion2()
                    If Not cc = "" Then
                        Exit For
                    End If
                    If i = 9 Then
                        RichLogs("Failed", Color.Red, True, True)
                        RichLogs("ERROR:" & CheckError.GetDescription(m_code), Color.Silver, True, True)
                        Return False
                    End If
                Next
                writeRequest(CmdPktType.BSL_CMD_CONNECT)
                If Not readAck() Then
                    RichLogs("Failed", Color.Red, True, True)
                    RichLogs("ERROR:" & CheckError.GetDescription(m_code), Color.Silver, True, True)
                    Return False
                End If
                RichLogs("OK", Color.GreenYellow, True, True)
                RichLogs(" ⦁ Boot Ver : ", Color.White, False, False)
                RichLogs(cc, Color.DeepSkyBlue, True, True)
                For i = 0 To 1
                    RichLogs("Sending FDL " & i + 1 & "...", Color.White, False, False)
                    Dim loader = User_Services.programs_download("brand/UNISOC/" & m_hwinfo.m_description & "_loader" & i + 1 & ".bin")
                    Console.WriteLine("preloader size= " & loader.Length)
                    Console.WriteLine("before = " & BytesToHextring(loader))
                    Unisoc_lib.rc4Skip(Key, Key.Length, 0, loader, loader.Length)
                    Console.WriteLine("after = " & BytesToHextring(loader))
                    Dim pkt2 As New List(Of Byte)()
                    Dim dp As New DataPkt With {
                    .addr = sw32(If(i = 0, m_hwinfo.m_fdl1Addr, m_hwinfo.m_fdl2Addr)),
                    .size = sw32(loader.Length)
                    }
                    pkt2.AddRange(StructToBytes(dp))
                    writeRequest(CmdPktType.BSL_CMD_START_DATA, pkt2.ToArray())
                    If Not readAck() Then
                        RichLogs("Failed", Color.Red, True, True)
                        RichLogs("ERROR:" & CheckError.GetDescription(m_code), Color.Silver, True, True)
                        Return False
                    End If
                    len = loader.Length
                    written = 0
                    bufflen = If(i = 0, &H210, &H840)
                    While len > 0
                        Dim writelen As Integer = Math.Min(len, bufflen)
                        Dim chunk As Byte() = loader.Skip(written).Take(writelen).ToArray()
                        writeRequest(CmdPktType.BSL_CMD_MIDST_DATA, chunk)
                        If Not readAck() Then
                            RichLogs("Failed", Color.Red, True, True)
                            RichLogs("ERROR:" & CheckError.GetDescription(m_code), Color.Silver, True, True)
                            Return False
                        End If
                        written += writelen
                        len -= writelen
                        ProcessBar1(written, loader.Length)
                        ProcessLog("Sending loader 0x" & Hex(written))
                    End While
                    writeRequest(CmdPktType.BSL_CMD_END_DATA)
                    If Not readAck() Then
                        RichLogs("Failed", Color.Red, True, True)
                        RichLogs("ERROR:" & CheckError.GetDescription(m_code), Color.Silver, True, True)
                        Return False
                    End If
                    RichLogs("OK", Color.GreenYellow, True, True)
                Next
                ProcessLog("Checking Connection... ")
                RichLogs("Checking Connection... ", Color.White, False, False)
                writeRequest(CmdPktType.BSL_CMD_EXEC_DATA)
                ReDim res(66)
                For i = 0 To 9
                    Dim retlen As Integer = readdata(res, &H42)
                    If Not retlen = -1 Then
                        Array.Resize(res, retlen)
                        Exit For
                    End If
                Next
            End If
            If m_code = CmdPktType.BSL_REP_INCOMPATIBLE_PARTITION Then
                Dim infos As Byte() = New Byte(&H31) {}
                Array.Copy(res, 0, infos, 0, &H32)
                If Encoding.ASCII.GetString(infos).StartsWith("newt") Then
                    m_socType = SocType.SOC_TYPE_NEW
                End If
                writeRequest(CmdPktType.BSL_CMD_DISABLE_TRANSCODE)
                If Not readAck() Then
                    RichLogs("Failed", Color.Red, True, True)
                    RichLogs("ERROR:" & CheckError.GetDescription(m_code), Color.Silver, True, True)
                    Return False
                End If
                writeRequest(CmdPktType.BSL_CMD_UNKNOWN0)
                If Not readAck() Then
                    RichLogs("Failed", Color.Red, True, True)
                    RichLogs("ERROR:" & CheckError.GetDescription(m_code), Color.Silver, True, True)
                    Return False
                End If
                RichLogs("OK", Color.GreenYellow, True, True)
                Return True
            End If
            RichLogs("Failed", Color.Red, True, True)
            RichLogs("ERROR:" & CheckError.GetDescription(m_code), Color.Silver, True, True)
            Return False
        End Function
        Public Shared Function StructToBytes(Of T)(ByVal str As T) As Byte()
            Dim size As Integer = Marshal.SizeOf(GetType(T))
            Dim arr(size - 1) As Byte

            Dim ptr As IntPtr = Marshal.AllocHGlobal(size)
            Try
                Marshal.StructureToPtr(str, ptr, False)
                Marshal.Copy(ptr, arr, 0, size)
            Finally
                Marshal.FreeHGlobal(ptr)
            End Try

            Return arr
        End Function
        Public Shared Function ReadHwConfig() As Boolean
            Try
                Dim data As String = Encoding.UTF8.GetString(My.Resources.sprd_config)
                Console.WriteLine(data)
                m_config.Clear()
                For Each pair In JObject.Parse(data)
                    Dim cfg As New hw_config With {
                        .m_name = pair.Key,
                        .m_description = pair.Value.Value(Of String)("name"),
                        .m_payloadAddr = pair.Value.Value(Of UInteger)("payload_addr"),
                        .m_randomAddr = pair.Value.Value(Of UInteger)("random_addr"),
                        .m_randomBound = pair.Value.Value(Of UInteger)("random_bound"),
                        .m_keyAddr = pair.Value.Value(Of UInteger)("key_addr"),
                        .m_keyValue = pair.Value.Value(Of ULong)("key_value"),
                        .m_preload1Addr = pair.Value.Value(Of UInteger)("preloader1_addr"),
                        .m_preload2Addr = pair.Value.Value(Of UInteger)("preloader2_addr"),
                        .m_fdl1Addr = pair.Value.Value(Of UInteger)("fdl1_addr"),
                        .m_fdl2Addr = pair.Value.Value(Of UInteger)("fdl2_addr")
                    }
                    m_config.Add(cfg)
                Next
                Return True
            Catch ex As Exception
                Debug.WriteLine(ex.Message)
                Return False
            End Try
        End Function
        Public Shared m_config As New List(Of hw_config)
        Public Shared m_hwinfo As hw_config
        Public Shared Sub SearchHwConfig(name As String)
            Console.WriteLine("cari")
            Dim lbl As String = name.ToLower().Trim()
            For Each e As hw_config In m_config
                Dim lblcompare As String = e.m_name.ToLower().Trim()
                If lbl = lblcompare Then
                    m_hwinfo = e
                    Exit Sub
                End If
            Next
            Throw New Exception("chip not supported")
        End Sub
        <StructLayout(LayoutKind.Sequential, Pack:=1)>
        Public Structure hw_config
            Public m_name As String
            Public m_description As String
            Public m_payloadAddr As UInteger
            Public m_randomAddr As UInteger
            Public m_randomBound As UInteger
            Public m_keyAddr As UInteger
            Public m_keyValue As ULong
            Public m_preload1Addr As UInteger
            Public m_preload2Addr As UInteger
            Public m_fdl1Addr As UInteger
            Public m_fdl2Addr As UInteger
        End Structure
        <StructLayout(LayoutKind.Sequential, Pack:=1)>
        Public Structure manual_config
            Public Fdl1_data As Byte()
            Public m_fdl1Addr As UInteger
            Public m_fdl2Addr As UInteger
        End Structure

        Public Shared Function readAck() As Boolean
            Dim buff As Byte() = New Byte(&H8 - 1) {}
            m_code = 0
            Dim readlen As Integer = m_handle.readSprd(buff, &H8, m_currentCmd, m_chksumMode)
            Console.WriteLine("readdata:" & BytesToHextring(buff))
            If buff(0) <> &H7E Then
                Console.WriteLine("invalod:" & buff(0))
                Return False
            End If
            Dim tmp As Byte() = New Byte(readlen - 2 - 1) {}
            Array.Copy(buff, 1, tmp, 0, readlen - 2)
            If m_currentCmd <> CmdPktType.BSL_CMD_READ_MIDST Then
                Dim list As New List(Of Byte)(tmp)
                Dim i As Integer = 0
                While i <= list.Count - 2
                    If list(i) = &H7D AndAlso list(i + 1) = &H5D Then
                        list.RemoveAt(i + 1)
                    ElseIf list(i) = &H7D AndAlso list(i + 1) = &H5E Then
                        list.RemoveAt(i + 1)
                        list(i) = &H7E
                    End If
                    i += 1
                End While
                tmp = list.ToArray()
            End If
            Dim cmdBytes(1) As Byte
            Array.Copy(tmp, 0, cmdBytes, 0, 2)
            If BitConverter.IsLittleEndian Then
                Array.Reverse(cmdBytes)
            End If
            Dim command As Integer = BitConverter.ToUInt16(cmdBytes, 0)
            m_code = command
            If m_code = CmdPktType.BSL_REP_ACK OrElse
               (m_currentCmd = CmdPktType.BSL_CMD_CHECK_BAUD AndAlso m_code = CmdPktType.BSL_REP_VER) OrElse
               (m_currentCmd = CmdPktType.BSL_CMD_EXEC_DATA AndAlso m_code = CmdPktType.BSL_REP_INCOMPATIBLE_PARTITION) OrElse
               (m_currentCmd = CmdPktType.BSL_CMD_READ_FLASH AndAlso m_code = CmdPktType.BSL_REP_READ_FLASH) OrElse
               (m_currentCmd = CmdPktType.BSL_CMD_READ_MIDST AndAlso m_code = CmdPktType.BSL_REP_READ_FLASH) OrElse
               (m_currentCmd = CmdPktType.BSL_CMD_MIDST_DATA AndAlso m_code = CmdPktType.BSL_REP_WRITE_PRELOAD) OrElse
               (m_currentCmd = CmdPktType.BSL_CMD_READ_PARTITION AndAlso m_code = CmdPktType.BSL_REP_READ_PARTITION) OrElse
               (m_currentCmd = CmdPktType.BSL_CMD_RPMB_GET_LENGTH AndAlso m_code = CmdPktType.BSL_REP_RPMB_GET_LENGTH) OrElse
               (m_currentCmd = CmdPktType.BSL_CMD_RPMB_GET_COUNTER AndAlso m_code = CmdPktType.BSL_REP_RPMB_GET_COUNTER) OrElse
               (m_currentCmd = CmdPktType.BSL_CMD_RPMB_READ AndAlso m_code = CmdPktType.BSL_REP_RPMB_READ) OrElse
               (m_currentCmd = CmdPktType.BSL_CMD_GET_DEV_TOKEN AndAlso m_code = CmdPktType.BSL_REP_GET_DEV_TOKEN) Then
                Return True
            End If
            Return False
        End Function
        Public Shared Function readVersion() As String
            Dim count As Integer = 0
            Dim cmd As Byte = &H7E
            m_currentCmd = CType(cmd, CmdPktType)
            Dim info = New Byte(-1) {}
            m_handle.setTimeout(10, 10)
Restart:
            If m_handle.writeAsync(New Byte() {cmd}, 1) = 0 Then
                GoTo Restart
            End If
            Console.WriteLine("ok:")
            ReDim info(100)
            Console.WriteLine("Read")
            Dim len As Integer = readResponse(info, info.Length)
            If len = -1 Then
                Return ""
            End If
            Console.WriteLine("mcode:" & m_code)
            Console.WriteLine("len:" & len)
            Console.WriteLine("info:" & BitConverter.ToString(info).Replace("-", "").ToLower)
            m_handle.setTimeout(3000, 3000)
            If Not m_code = CmdPktType.BSL_REP_VER Then
                RichLogs("Failed", Color.Red, True, True)
                RichLogs("ERROR:" & CheckError.GetDescription(m_code), Color.Silver, True, True)
                Return ""
            End If
            Return Encoding.UTF8.GetString(info)
        End Function
        Public Structure DataPkt
            Public addr As UInt32
            Public size As UInt32
        End Structure
        Public Shared Function readResponse(ByVal data As Byte(), ByVal len As Integer) As Integer
            Try
                Dim buff As Byte() = New Byte(&HE - 1) {}
                m_code = 0
                Dim readlen As Integer = m_handle.readSprd(buff, &HE, m_currentCmd, m_chksumMode)
                Console.WriteLine("readdata:" & BitConverter.ToString(buff).Replace("-", "").ToLower)
                If buff.Length = 0 Then
                    Return -1
                End If
                If buff(0) <> &H7E Then
                    Console.WriteLine("invalod:" & buff(0))
                End If
                Dim tmp As Byte() = New Byte(readlen - 2 - 1) {}
                Array.Copy(buff, 1, tmp, 0, readlen - 2)
                If m_currentCmd <> CmdPktType.BSL_CMD_READ_MIDST Then
                    Dim list As New List(Of Byte)(tmp)
                    Dim i As Integer = 0
                    While i <= list.Count - 2
                        If list(i) = &H7D AndAlso list(i + 1) = &H5D Then
                            list.RemoveAt(i + 1)
                        ElseIf list(i) = &H7D AndAlso list(i + 1) = &H5E Then
                            list.RemoveAt(i + 1)
                            list(i) = &H7E
                        End If
                        i += 1
                    End While
                    tmp = list.ToArray()
                    Console.WriteLine("tmp:" & BitConverter.ToString(tmp).Replace("-", "").ToLower)
                End If
                Dim cmdBytes(1) As Byte
                Array.Copy(tmp, 0, cmdBytes, 0, 2)
                If BitConverter.IsLittleEndian Then
                    Array.Reverse(cmdBytes)
                End If
                Dim command As Integer = BitConverter.ToUInt16(cmdBytes, 0)
                Dim lenBytes(1) As Byte
                Array.Copy(tmp, 2, lenBytes, 0, 2)
                If BitConverter.IsLittleEndian Then
                    Array.Reverse(lenBytes)
                End If
                Dim length As Integer = BitConverter.ToUInt16(lenBytes, 0)
                Array.Copy(tmp, 4, data, 0, length)
                m_code = command
                Console.WriteLine("m_code:" & m_code)
                If m_code = CmdPktType.BSL_REP_ACK OrElse
                   (m_currentCmd = CmdPktType.BSL_CMD_CHECK_BAUD AndAlso m_code = CmdPktType.BSL_REP_VER) OrElse
                   (m_currentCmd = CmdPktType.BSL_CMD_EXEC_DATA AndAlso m_code = CmdPktType.BSL_REP_INCOMPATIBLE_PARTITION) OrElse
                   (m_currentCmd = CmdPktType.BSL_CMD_READ_FLASH AndAlso m_code = CmdPktType.BSL_REP_READ_FLASH) OrElse
                   (m_currentCmd = CmdPktType.BSL_CMD_READ_MIDST AndAlso m_code = CmdPktType.BSL_REP_READ_FLASH) OrElse
                   (m_currentCmd = CmdPktType.BSL_CMD_MIDST_DATA AndAlso m_code = CmdPktType.BSL_REP_WRITE_PRELOAD) OrElse
                   (m_currentCmd = CmdPktType.BSL_CMD_READ_PARTITION AndAlso m_code = CmdPktType.BSL_REP_READ_PARTITION) OrElse
                   (m_currentCmd = CmdPktType.BSL_CMD_RPMB_GET_LENGTH AndAlso m_code = CmdPktType.BSL_REP_RPMB_GET_LENGTH) OrElse
                   (m_currentCmd = CmdPktType.BSL_CMD_RPMB_GET_COUNTER AndAlso m_code = CmdPktType.BSL_REP_RPMB_GET_COUNTER) OrElse
                   (m_currentCmd = CmdPktType.BSL_CMD_RPMB_READ AndAlso m_code = CmdPktType.BSL_REP_RPMB_READ) OrElse
                   (m_currentCmd = CmdPktType.BSL_CMD_GET_DEV_TOKEN AndAlso m_code = CmdPktType.BSL_REP_GET_DEV_TOKEN) Then
                    Return buff.Length
                End If
                Return -1
            Catch ex As Exception
                Throw New Exception(ex.Message)
                Return -1
            End Try
        End Function
        Public Shared Function readResponse2(ByVal data As Byte(), ByVal len As Integer) As Integer
            Try
                Dim buff As Byte() = New Byte(&H2A - 1) {}
                m_code = 0
                Dim readlen As Integer = m_handle.readSprd(buff, &H2A, m_currentCmd, m_chksumMode)
                Console.WriteLine("readdata:" & BitConverter.ToString(buff).Replace("-", "").ToLower)
                Console.WriteLine("readlen:" & readlen)
                If buff.Length = 0 Then
                    Return -1
                End If
                If buff(0) <> &H7E Then
                    Console.WriteLine("invalod:" & buff(0))
                    Return -1
                End If
                Dim tmp As Byte() = New Byte(readlen - 2 - 1) {}
                Array.Copy(buff, 1, tmp, 0, readlen - 2)
                If m_currentCmd <> CmdPktType.BSL_CMD_READ_MIDST Then
                    Dim list As New List(Of Byte)(tmp)
                    Dim i As Integer = 0
                    While i <= list.Count - 2
                        If list(i) = &H7D AndAlso list(i + 1) = &H5D Then
                            list.RemoveAt(i + 1)
                        ElseIf list(i) = &H7D AndAlso list(i + 1) = &H5E Then
                            list.RemoveAt(i + 1)
                            list(i) = &H7E
                        End If
                        i += 1
                    End While
                    tmp = list.ToArray()
                    Console.WriteLine("tmp:" & BitConverter.ToString(tmp).Replace("-", "").ToLower)
                End If
                Dim cmdBytes(1) As Byte
                Array.Copy(tmp, 0, cmdBytes, 0, 2)
                If BitConverter.IsLittleEndian Then
                    Array.Reverse(cmdBytes)
                End If
                Dim command As Integer = BitConverter.ToUInt16(cmdBytes, 0)
                Dim lenBytes(1) As Byte
                Array.Copy(tmp, 2, lenBytes, 0, 2)
                If BitConverter.IsLittleEndian Then
                    Array.Reverse(lenBytes)
                End If
                Dim length As Integer = BitConverter.ToUInt16(lenBytes, 0)
                Array.Copy(tmp, 4, data, 0, length)
                m_code = command
                Console.WriteLine("m_code:" & m_code)
                If m_code = CmdPktType.BSL_REP_ACK OrElse
                   (m_currentCmd = CmdPktType.BSL_CMD_CHECK_BAUD AndAlso m_code = CmdPktType.BSL_REP_VER) OrElse
                   (m_currentCmd = CmdPktType.BSL_CMD_EXEC_DATA AndAlso m_code = CmdPktType.BSL_REP_INCOMPATIBLE_PARTITION) OrElse
                   (m_currentCmd = CmdPktType.BSL_CMD_READ_FLASH AndAlso m_code = CmdPktType.BSL_REP_READ_FLASH) OrElse
                   (m_currentCmd = CmdPktType.BSL_CMD_READ_MIDST AndAlso m_code = CmdPktType.BSL_REP_READ_FLASH) OrElse
                   (m_currentCmd = CmdPktType.BSL_CMD_MIDST_DATA AndAlso m_code = CmdPktType.BSL_REP_WRITE_PRELOAD) OrElse
                   (m_currentCmd = CmdPktType.BSL_CMD_READ_PARTITION AndAlso m_code = CmdPktType.BSL_REP_READ_PARTITION) OrElse
                   (m_currentCmd = CmdPktType.BSL_CMD_RPMB_GET_LENGTH AndAlso m_code = CmdPktType.BSL_REP_RPMB_GET_LENGTH) OrElse
                   (m_currentCmd = CmdPktType.BSL_CMD_RPMB_GET_COUNTER AndAlso m_code = CmdPktType.BSL_REP_RPMB_GET_COUNTER) OrElse
                   (m_currentCmd = CmdPktType.BSL_CMD_RPMB_READ AndAlso m_code = CmdPktType.BSL_REP_RPMB_READ) OrElse
                   (m_currentCmd = CmdPktType.BSL_CMD_GET_DEV_TOKEN AndAlso m_code = CmdPktType.BSL_REP_GET_DEV_TOKEN) Then
                    Return buff.Length
                End If
                Return -1
            Catch ex As Exception
                Return -1
            End Try
        End Function
        Public Shared Function readVersion2() As String
            Try
                Dim count As Integer = 0
                Dim cmd As Byte = &H7E
                m_currentCmd = CType(cmd, CmdPktType)
                m_handle.setTimeout(10, 10)
                Dim info = New Byte(-1) {}
Restart:
                If m_handle.writeAsync(New Byte() {cmd}, 1) = 0 Then
                    GoTo Restart
                End If
                Console.WriteLine("ok:")
                ReDim info(42)
                Console.WriteLine("Read")
                Dim len As Integer = readResponse2(info, info.Length)
                If len = -1 Then
                    m_handle.setTimeout(10, 10)
                    Return ""
                End If
                Console.WriteLine("mcode:" & m_code)
                Console.WriteLine("len:" & len)
                Console.WriteLine("info:" & BitConverter.ToString(info).Replace("-", "").ToLower)
                m_handle.setTimeout(3000, 3000)
                If Not m_code = CmdPktType.BSL_REP_VER Then
                    RichLogs("Failed", Color.Red, True, True)
                    RichLogs("ERROR:" & CheckError.GetDescription(m_code), Color.Silver, True, True)
                    Return ""
                End If
                Return Encoding.UTF8.GetString(info)
            Catch ex As Exception
                Return ""
            End Try
        End Function
        Public Shared Function ReadPacket() As Byte()
            Try
                Dim buff As Byte() = New Byte(&HE008 - 1) {}
                m_code = 0
                Dim readlen As Integer = m_handle.readSprd(buff, &HE008, m_currentCmd, m_chksumMode)
                Console.WriteLine("readdata:" & BytesToHextring(buff))
                If buff.Length = 0 Then
                    Return Nothing
                End If
                If buff(0) <> &H7E Then
                    Console.WriteLine("invalod:" & buff(0))
                End If
                Dim tmp As Byte() = buff.Skip(1).Take(readlen - 2).ToArray()
                If m_currentCmd <> CmdPktType.BSL_CMD_READ_MIDST Then
                    Dim list As New List(Of Byte)(tmp)
                    Dim i As Integer = 0
                    While i <= list.Count - 2
                        If list(i) = &H7D AndAlso list(i + 1) = &H5D Then
                            list.RemoveAt(i + 1)
                        ElseIf list(i) = &H7D AndAlso list(i + 1) = &H5E Then
                            list.RemoveAt(i + 1)
                            list(i) = &H7E
                        End If
                        i += 1
                    End While
                    tmp = list.ToArray()
                End If
                Dim rep As reqRep = ByteArrayToStructure(Of reqRep)(tmp.Take(Marshal.SizeOf(GetType(reqRep))).ToArray())
                m_code = sw16(rep.m_state)
                Dim datalen As UInt16 = sw16(rep.m_dataLen)
                tmp = tmp.Skip(Marshal.SizeOf(GetType(reqRep))).Take(datalen).ToArray()
                Dim retlen As Integer = Math.Min(datalen, CType(datalen, Integer))
                If m_code = CmdPktType.BSL_REP_UNSUPPORTED_COMMAND Then
                    Return Encoding.Unicode.GetBytes("UNSUPPORTED_COMMAND")
                End If
                If m_code = CmdPktType.BSL_REP_ACK OrElse
                   (m_currentCmd = CmdPktType.BSL_CMD_CHECK_BAUD AndAlso m_code = CmdPktType.BSL_REP_VER) OrElse
                   (m_currentCmd = CmdPktType.BSL_CMD_EXEC_DATA AndAlso m_code = CmdPktType.BSL_REP_INCOMPATIBLE_PARTITION) OrElse
                   (m_currentCmd = CmdPktType.BSL_CMD_READ_FLASH AndAlso m_code = CmdPktType.BSL_REP_READ_FLASH) OrElse
                   (m_currentCmd = CmdPktType.BSL_CMD_READ_MIDST AndAlso m_code = CmdPktType.BSL_REP_READ_FLASH) OrElse
                   (m_currentCmd = CmdPktType.BSL_CMD_MIDST_DATA AndAlso m_code = CmdPktType.BSL_REP_WRITE_PRELOAD) OrElse
                   (m_currentCmd = CmdPktType.BSL_CMD_READ_PARTITION AndAlso m_code = CmdPktType.BSL_REP_READ_PARTITION) OrElse
                   (m_currentCmd = CmdPktType.BSL_CMD_RPMB_GET_LENGTH AndAlso m_code = CmdPktType.BSL_REP_RPMB_GET_LENGTH) OrElse
                   (m_currentCmd = CmdPktType.BSL_CMD_RPMB_GET_COUNTER AndAlso m_code = CmdPktType.BSL_REP_RPMB_GET_COUNTER) OrElse
                   (m_currentCmd = CmdPktType.BSL_CMD_RPMB_READ AndAlso m_code = CmdPktType.BSL_REP_RPMB_READ) OrElse
                   (m_currentCmd = CmdPktType.BSL_CMD_READ_CHIP_UID AndAlso m_code = CmdPktType.BSL_REP_READ_CHIP_UID) OrElse
                   (m_currentCmd = CmdPktType.BSL_CMD_READ_FLASH_TYPE AndAlso m_code = CmdPktType.BSL_REP_READ_FLASH_TYPE) OrElse
                   (m_currentCmd = CmdPktType.BSL_CMD_READ_FLASH_INFO AndAlso m_code = CmdPktType.BSL_REP_READ_FLASH_INFO) OrElse
                   (m_currentCmd = CmdPktType.BSL_CMD_GET_DEV_TOKEN AndAlso m_code = CmdPktType.BSL_REP_GET_DEV_TOKEN) Then
                    Return tmp
                End If
                Return Nothing
            Catch ex As Exception
                Throw New Exception(ex.Message)
                Return Nothing
            End Try
        End Function
        Public Shared Function readdata(ByRef data As Byte(), ByVal len As Integer) As Integer
            Try
                Dim buff As Byte() = New Byte(len - 1) {}
                m_code = 0
                Dim readlen As Integer = m_handle.readSprd(buff, len, m_currentCmd, m_chksumMode)
                If buff.Length = 0 Then
                    Return -1
                End If
                If buff(0) <> &H7E Then
                    Console.WriteLine("invalod:" & buff(0))
                End If
                Dim tmp As Byte() = buff.Skip(1).Take(readlen - 2).ToArray()
                If m_currentCmd <> CmdPktType.BSL_CMD_READ_MIDST Then
                    Dim list As New List(Of Byte)(tmp)
                    Dim i As Integer = 0
                    While i <= list.Count - 2
                        If list(i) = &H7D AndAlso list(i + 1) = &H5D Then
                            list.RemoveAt(i + 1)
                        ElseIf list(i) = &H7D AndAlso list(i + 1) = &H5E Then
                            list.RemoveAt(i + 1)
                            list(i) = &H7E
                        End If
                        i += 1
                    End While
                    tmp = list.ToArray()
                End If
                Dim rep As reqRep = ByteArrayToStructure(Of reqRep)(tmp.Take(Marshal.SizeOf(GetType(reqRep))).ToArray())
                m_code = sw16(rep.m_state)
                Dim datalen As UInt16 = sw16(rep.m_dataLen)
                tmp = tmp.Skip(Marshal.SizeOf(GetType(reqRep))).Take(datalen).ToArray()
                Dim retlen As Integer = Math.Min(len - 6, CType(datalen, Integer))
                If datalen > 0 AndAlso data IsNot Nothing Then
                    Array.Copy(tmp, 0, data, 0, retlen)
                End If
                If m_code = CmdPktType.BSL_REP_ACK OrElse
                   (m_currentCmd = CmdPktType.BSL_CMD_CHECK_BAUD AndAlso m_code = CmdPktType.BSL_REP_VER) OrElse
                   (m_currentCmd = CmdPktType.BSL_CMD_EXEC_DATA AndAlso m_code = CmdPktType.BSL_REP_INCOMPATIBLE_PARTITION) OrElse
                   (m_currentCmd = CmdPktType.BSL_CMD_READ_FLASH AndAlso m_code = CmdPktType.BSL_REP_READ_FLASH) OrElse
                   (m_currentCmd = CmdPktType.BSL_CMD_READ_MIDST AndAlso m_code = CmdPktType.BSL_REP_READ_FLASH) OrElse
                   (m_currentCmd = CmdPktType.BSL_CMD_MIDST_DATA AndAlso m_code = CmdPktType.BSL_REP_WRITE_PRELOAD) OrElse
                   (m_currentCmd = CmdPktType.BSL_CMD_READ_PARTITION AndAlso m_code = CmdPktType.BSL_REP_READ_PARTITION) OrElse
                   (m_currentCmd = CmdPktType.BSL_CMD_RPMB_GET_LENGTH AndAlso m_code = CmdPktType.BSL_REP_RPMB_GET_LENGTH) OrElse
                   (m_currentCmd = CmdPktType.BSL_CMD_RPMB_GET_COUNTER AndAlso m_code = CmdPktType.BSL_REP_RPMB_GET_COUNTER) OrElse
                   (m_currentCmd = CmdPktType.BSL_CMD_RPMB_READ AndAlso m_code = CmdPktType.BSL_REP_RPMB_READ) OrElse
                   (m_currentCmd = CmdPktType.BSL_CMD_GET_DEV_TOKEN AndAlso m_code = CmdPktType.BSL_REP_GET_DEV_TOKEN) Then
                    Return retlen
                End If
                Return -1
            Catch ex As Exception
                Throw New Exception(ex.Message)
                Return -1
            End Try
        End Function
        Private Shared Function ByteArrayToStructure(Of T)(ByVal bytes() As Byte) As T
            Dim obj As T
            Dim handle As GCHandle = GCHandle.Alloc(bytes, GCHandleType.Pinned)
            Try
                obj = Marshal.PtrToStructure(Of T)(handle.AddrOfPinnedObject())
            Finally
                handle.Free()
            End Try
            Return obj
        End Function
        <StructLayout(LayoutKind.Sequential, Pack:=1)>
        Public Structure reqRep
            Public m_state As UShort
            Public m_dataLen As UShort
        End Structure
        Public Shared Function SPD_Hardware() As Boolean
            RichLogs(" ⦁ CHIP ID :  ", Color.White, False, False)
            writeRequest(CmdPktType.BSL_CMD_READ_CHIP_UID)
            Dim result = ReadPacket()
            RichLogs("0x" & Encoding.UTF8.GetString(result), Color.DeepSkyBlue, True, True)
            RichLogs(" ⦁ FLASH_TYPE :  ", Color.White, False, False)
            writeRequest(CmdPktType.BSL_CMD_READ_FLASH_TYPE)
            result = ReadPacket()
            RichLogs("0x" & Hex(result.Length), Color.DeepSkyBlue, True, True)
            Return True
        End Function
        Public Shared Function ReadGPT(entries As List(Of DiskEntry)) As Boolean
            Try
                writeRequest(CmdPktType.BSL_CMD_READ_PARTITION)
                Dim data = ReadPacket()
                If Not m_code = CmdPktType.BSL_REP_READ_PARTITION Then
                    RichLogs("Failed", Color.Red, True, True)
                    RichLogs("ERROR:" & CheckError.GetDescription(m_code), Color.Silver, True, True)
                    Return False
                End If
                Dim parts As New List(Of sprdPartInfo)
                Dim pos As Integer = 0
                While pos < data.Length
                    If data.Length - pos < Marshal.SizeOf(GetType(sprdPartInfo)) Then
                        Exit While
                    End If
                    Dim part As sprdPartInfo = BytesToStructure(Of sprdPartInfo)(data.Skip(pos).Take(Marshal.SizeOf(Of sprdPartInfo)()).ToArray())
                    parts.Add(part)
                    pos += Marshal.SizeOf(GetType(sprdPartInfo))
                End While
                entries.Add(New DiskEntry With {
                .m_partition = "splloader",
                .m_length = &H100000,
                .m_filelength = &H1000
            })
                For Each part As sprdPartInfo In parts
                    entries.Add(New DiskEntry With {
                    .m_partition = BytesToString(part.m_id, 36),
                    .m_length = CLng(CLng(part.m_size) + CLng(part.m_size)) * 4096,
                    .m_filelength = CLng(part.m_size)
                })
                Next
                Return True
            Catch ex As Exception
                Return False
            End Try
        End Function
        Public Class DiskEntry
            Public m_partition As String = ""
            Public m_mountpoint As String = ""
            Public m_blkname As String = ""
            Public m_parttype As String = ""
            Public m_partid As ULong = 0
            Public m_offset As ULong = 0
            Public m_length As ULong = 0
            Public m_imgname As String = ""
            Public m_filename As String = ""
            Public m_fileoffset As ULong = 0
            Public m_filelength As ULong = 0
            Public m_singleImage As Integer = 0
            Public m_multiImage As Boolean = False
            Public m_totalsplitlength As ULong = 0
            Public m_isdownload As Integer = 0
            Public m_isbackup As Boolean = False
            Public m_iserase As Boolean = False
            Public m_encryption As EncryptionType = EncryptionType.UNENCRYPT
            Public m_updateImg As Boolean = False
            Public Enum EncryptionType
                UNENCRYPT = 0
                ENCRYPT = 1
                SIGNED = 2
            End Enum
        End Class
        <StructLayout(LayoutKind.Sequential, Pack:=1)>
        Public Structure sprdPartInfo
            <MarshalAs(UnmanagedType.ByValArray, SizeConst:=36)>
            Public m_id As UShort() ' UTF-16 (Unicode) nama partisi
            Public m_size As UInteger ' ukuran partisi (dalam KB)
            Public Sub Initialize()
                ReDim m_id(35)
            End Sub
        End Structure
        Public Shared Function BytesToStructure(Of T)(data As Byte(), Optional offset As Integer = 0) As T
            Dim size As Integer = Marshal.SizeOf(GetType(T))
            Dim ptr As IntPtr = Marshal.AllocHGlobal(size)
            Marshal.Copy(data, offset, ptr, size)
            Dim result As T = CType(Marshal.PtrToStructure(ptr, GetType(T)), T)
            Marshal.FreeHGlobal(ptr)
            Return result
        End Function
        Public Shared Function BytesToString(data() As UShort, Optional maxLen As Integer = 36) As String
            Dim sb As New Text.StringBuilder()
            For i = 0 To Math.Min(data.Length, maxLen) - 1
                If data(i) = 0 Then Exit For ' null-terminated
                sb.Append(ChrW(data(i)))
            Next
            Return sb.ToString()
        End Function
        Public Shared Function read_sytem_info(entries As List(Of DiskEntry)) As Boolean
            Dim keynya = Encoding.ASCII.GetBytes("com.android.build.product.fingerprint")
            For Each entry In entries
                If entry.m_partition = "vbmeta_product_a" Then
                    Dim data = ReadPart(entry.m_partition, entry.m_length)
                    If IndexOf(data, keynya) <> -1 Then
                        vbmetainfo = data.Skip(IndexOf(data, keynya)).Take(435).ToArray()
                        Exit For
                    End If
                End If
                If entry.m_partition = "vbmeta_product" Then
                    Dim data = ReadPart(entry.m_partition, entry.m_length)
                    If IndexOf(data, keynya) <> -1 Then
                        vbmetainfo = data.Skip(IndexOf(data, keynya)).Take(435).ToArray()
                        Exit For
                    End If
                End If
                If entry.m_partition = "vbmeta_product_b" Then
                    Dim data = ReadPart(entry.m_partition, entry.m_length)
                    If IndexOf(data, keynya) <> -1 Then
                        vbmetainfo = data.Skip(IndexOf(data, keynya)).Take(435).ToArray()
                        Exit For
                    End If
                End If
            Next
            If vbmetainfo IsNot Nothing Then
                RichLogs("Getting device Info...", Color.White, False, True)
                ReadinfoSPD(vbmetainfo)
            End If
            Return True
        End Function
        Public Shared Sub SPD_PAC()
            If Not Directory.Exists(Path.GetDirectoryName(Main.Menu_SPD.PAc_txt) & "\ImageFiles") Then
                Directory.CreateDirectory(Path.GetDirectoryName(Main.Menu_SPD.PAc_txt) & "\ImageFiles")
            End If
            Dim fw = Path.GetDirectoryName(Main.Menu_SPD.PAc_txt) & "\ImageFiles"
            Unisoc_PAC.PAC_ext(Main.Menu_SPD.PAc_txt, fw)
            Return
        End Sub
        Public Shared vbmetainfo As Byte()
        Public Shared Function ReadinfoSPD(bytes As Byte()) As Boolean
            Dim asciiText As String = Encoding.ASCII.GetString(bytes)
            Dim parts = asciiText.Split(ChrW(0))
            Dim dict As New Dictionary(Of String, String)
            Dim lastKey As String = Nothing
            For Each p In parts
                If String.IsNullOrWhiteSpace(p) Then
                    Continue For
                End If
                Dim clean = Regex.Replace(p, "[^\x20-\x7E]", "")
                If clean.StartsWith("com.android") Then
                    lastKey = clean
                Else
                    If lastKey IsNot Nothing Then
                        dict(lastKey) = clean.Trim()
                        lastKey = Nothing
                    End If
                End If
            Next
            Dim brand As String = ""
            Dim model As String = ""
            Dim androidVer As String = ""
            Dim patch As String = ""
            Dim fingerprint As String = ""
            If dict.ContainsKey("com.android.build.product.fingerprint") Then
                fingerprint = dict("com.android.build.product.fingerprint")
                Dim segs = fingerprint.Split("/"c)
                If segs.Length > 0 Then brand = segs(0)
                If segs.Length > 1 Then model = segs(1)
            End If
            If dict.ContainsKey("com.android.build.product.os_version") Then
                androidVer = dict("com.android.build.product.os_version")
            End If
            If dict.ContainsKey("com.android.build.product.security_patch") Then
                patch = dict("com.android.build.product.security_patch")
            End If
            If Not brand = "" Then
                RichLogs(" ⦁ Brand :  ", Color.White, False, False)
                RichLogs(brand.ToUpper, Color.DeepSkyBlue, True, True)
            End If
            If Not model = "" Then
                RichLogs(" ⦁ Model :  ", Color.White, False, False)
                RichLogs(model, Color.DeepSkyBlue, True, True)
            End If
            If Not androidVer = "" Then
                RichLogs(" ⦁ Android Version :  ", Color.White, False, False)
                RichLogs(Androidverson(androidVer), Color.DeepSkyBlue, True, True)
            End If
            If Not patch = "" Then
                RichLogs(" ⦁ Security Patch :  ", Color.White, False, False)
                RichLogs(patch, Color.DeepSkyBlue, True, True)
            End If
            If Not fingerprint = "" Then
                RichLogs(" ⦁ Fingerprint :  ", Color.White, False, False)
                RichLogs(fingerprint, Color.DeepSkyBlue, True, True)
            End If
            Return True
        End Function
        Public Shared Function Androidverson(ver As String) As String
            Dim dev = "Android " & ver
            If ver = "5.0" Then
                dev = "5.0 [Lollipop]"
            End If
            If ver = "5.0.2" Then
                dev = "5.0.2 [Lollipop]"
            End If
            If ver = "5.1" Then
                dev = "5.1 [Lollipop]"
            End If
            If ver = "5.1.1" Then
                dev = "5.1.1 [Lollipop]"
            End If
            If ver = "6.0" Then
                dev = "6.0 [Marshmallow]"
            End If
            If ver = "6.0.1" Then
                dev = "6.0.1 [Marshmallow]"
            End If
            If ver = "7.1" Then
                dev = "7.1 [Nougat]"
            End If
            If ver = "7.1.0" Then
                dev = "7.1 [Nougat]"
            End If
            If ver = "7.1.2" Then
                dev = "7.1.2 [Nougat]"
            End If
            If ver = "8.0" Then
                dev = "8.0 [Oreo]"
            End If
            If ver = "8.1" Then
                dev = "8.1 [Oreo]"
            End If
            If ver = "8.1.0" Then
                dev = "8.1 [Oreo]"
            End If
            If ver = "8.2.0" Then
                dev = "8.1 [Oreo]"
            End If
            If ver = "9" Then
                dev = "7.1.2 [Pie]"
            End If
            Return dev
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
        Public Shared Function Reboot() As Boolean
            RichLogs("Rebooting...", Color.White, False, False)
            writeRequest(CmdPktType.BSL_CMD_NORMAL_RESET)
            RichLogs("OK", Color.GreenYellow, True, True)
            Return True
        End Function
        Private Shared Function StructureToByteArray(Of T)(ByVal obj As T) As Byte()
            Dim size As Integer = Marshal.SizeOf(obj)
            Dim arr(size - 1) As Byte
            Dim ptr As IntPtr = Marshal.AllocHGlobal(size)
            Try
                Marshal.StructureToPtr(obj, ptr, True)
                Marshal.Copy(ptr, arr, 0, size)
            Finally
                Marshal.FreeHGlobal(ptr)
            End Try
            Return arr
        End Function
        Public Shared Function FormatFile(m_partition As String, m_length As ULong) As Boolean
            m_code = 0
            m_errlog = String.Empty
            Dim ret As Boolean = True
            Try
                Dim pkt = CheckPartition(m_partition, m_length)
                writeRequest(CmdPktType.BSL_CMD_ERASE_FLASH, pkt)
                If Not readAck() Then
                    RichLogs("Failed", Color.Red, True, True)
                    RichLogs("ERROR:" & CheckError.GetDescription(m_code), Color.Silver, True, True)
                    Return False
                End If
                RichLogs("OK", Color.GreenYellow, True, True)
            Catch ex As Exception
                RichLogs("failed", Color.Red, True, True)
                m_errlog = ex.Message
                ret = False
            End Try
            Return ret
        End Function
        Public Shared Function Format_data() As Boolean
            Return FormatFile("userdata", 1048576)
        End Function
        Public Shared Sub writeRequest(ByVal cmd As CmdPktType, Optional ByVal data As Byte() = Nothing)
            m_currentCmd = cmd
            Dim req As reqRep = New reqRep()
            Dim reqData As New List(Of Byte)()
            If data IsNot Nothing AndAlso data.Length > 0 Then
                req.m_state = sw16(CUShort(cmd))
                req.m_dataLen = sw16(CUShort(data.Length))
                Dim hBuffer As GCHandle = GCHandle.Alloc(req, GCHandleType.Pinned)
                Dim ptr As IntPtr = hBuffer.AddrOfPinnedObject()
                Dim reqRepSize As Integer = Marshal.SizeOf(GetType(reqRep))
                Dim reqBytes As Byte() = New Byte(reqRepSize - 1) {}
                Marshal.Copy(ptr, reqBytes, 0, reqRepSize)
                hBuffer.Free()
                reqData.AddRange(reqBytes)
                reqData.AddRange(data)
            Else
                reqData.AddRange(parse_reverse(BitConverter.GetBytes(cmd)))
                reqData.AddRange(BitConverter.GetBytes(CUShort(0)))
            End If
            Dim crc As UShort = 0
            Dim finalReqData As Byte() = reqData.ToArray()
            If m_chksumMode = ChecksumMode.XMODEM Then
                crc = sw16(checksumSprdXModem(finalReqData, CType(finalReqData.Length, UInteger)))
            ElseIf m_chksumMode = ChecksumMode.FDL Then
                crc = sw16(checksumSprdFdl(0, parse_reverse(finalReqData), finalReqData.Length, 2))
            End If
            Dim crcBytes As Byte() = BitConverter.GetBytes(crc)
            reqData.AddRange(crcBytes)
            If m_currentCmd <> CmdPktType.BSL_CMD_READ_MIDST AndAlso
               m_currentCmd <> CmdPktType.BSL_CMD_START_DATA AndAlso
               m_currentCmd <> CmdPktType.BSL_CMD_RPMB_READ AndAlso
               m_currentCmd <> CmdPktType.BSL_CMD_RPMB_WRITE Then
                Dim escapedData As New List(Of Byte)()
                For Each b As Byte In reqData
                    If b = &H7D Then
                        escapedData.Add(&H7D)
                        escapedData.Add(&H5D)
                    ElseIf b = &H7E Then
                        escapedData.Add(&H7D)
                        escapedData.Add(&H5E)
                    Else
                        escapedData.Add(b)
                    End If
                Next
                reqData = escapedData
            End If
            If m_currentCmd = CmdPktType.BSL_CMD_START_DATA AndAlso m_chksumMode = ChecksumMode.XMODEM Then
                Dim escapedData As New List(Of Byte)()
                For Each b As Byte In reqData
                    If b = &H7D Then
                        escapedData.Add(&H7D)
                        escapedData.Add(&H5D)
                    ElseIf b = &H7E Then
                        escapedData.Add(&H7D)
                        escapedData.Add(&H5E)
                    Else
                        escapedData.Add(b)
                    End If
                Next
                reqData = escapedData
            End If
            reqData.Insert(0, &H7E)
            reqData.Add(&H7E)
            Dim finalRequestData As Byte() = reqData.ToArray()
            Console.WriteLine("write:" & BytesToHextring(finalRequestData))
            If m_handle.writeAsync(finalRequestData, finalRequestData.Length) = 0 Then
                RichLogs("Failed", Color.Red, True, True)
                RichLogs("ERROR:" & m_errlog, Color.Silver, True, True)
                Return
            End If
        End Sub
        Private Shared Function StringToIntPtr(str As String) As IntPtr
            Dim bytes As Byte() = Encoding.UTF8.GetBytes(str)
            Dim ptr As IntPtr = Marshal.AllocHGlobal(bytes.Length + 1)
            Marshal.Copy(bytes, 0, ptr, bytes.Length)
            Marshal.WriteByte(ptr, bytes.Length, 0)
            Return ptr
        End Function
        Public Shared Sub string2IntPtr(val As String, ByRef ptr() As UShort)
            If String.IsNullOrEmpty(val) Then
                Exit Sub
            End If

            If ptr Is Nothing Then
                Exit Sub
            End If
            Dim valBytes() As Byte = Encoding.ASCII.GetBytes(val)
            For i As Integer = 0 To Math.Min(valBytes.Length, ptr.Length) - 1
                ptr(i) = CUShort(valBytes(i) And &HFFFFUS)
            Next
        End Sub
        Public Shared Function ReadPartition(partname As String, partsize As ULong) As Boolean
            Try
                m_code = 0
                m_errlog = String.Empty
                Dim ret As Boolean = True
                Dim sparse As Boolean = False
                Dim buff(&HE000) As Byte
                Dim totalLen As UInt64 = partsize
                Dim currentOffset As UInt64 = 0
                Dim totalCollect As UInt64 = 0
                Dim currentReadLen As UInt64 = 0
                Dim is64Bit As Boolean = totalLen > &HFFFFFFFF
                Dim sparseCheck As Boolean = False
                Const buffLen As UInt64 = &HE000
                Dim argData As New List(Of Byte)
                If is64Bit Then
                    Dim arg As New cmdReadStart64 With {
                        .m_partition = New UShort(35) {}
                    }
                    string2IntPtr(partname, arg.m_partition)
                    arg.m_length = partsize
                    arg.m_rev = 0UL
                    argData.AddRange(StructureToByteArray(arg))
                Else
                    Dim arg As New cmdReadStart32 With {
                        .m_partition = New UShort(35) {}
                    }
                    string2IntPtr(partname, arg.m_partition)
                    arg.m_length = CUInt(partsize)
                    argData.AddRange(StructureToByteArray(arg))
                End If
                writeRequest(CmdPktType.BSL_CMD_READ_START, argData.ToArray)
                If Not readAck() Then
                    RichLogs("Failed", Color.Red, True, True)
                    RichLogs("ERROR:" & CheckError.GetDescription(m_code), Color.Silver, True, True)
                    Return False
                End If

                Dim stream As New FileStream(Main.Menu_SPD.PAc_save & "/" & partname & ".img", FileMode.Append, FileAccess.Write)
                Using stream
                    While totalLen > 0
                        If all_woker.worker.CancellationPending Then
                            all_woker.worker.CancelAsync()
                            all_woker.worker.Dispose()
                            Return False
                        End If
                        Dim packetLen As UInt32 = Math.Min(CUInt(totalLen), CUInt(buffLen))
                        Dim argMidst As Byte()
                        If is64Bit Then
                            Dim argMidst64 As New cmdReadMidst64()
                            argMidst64.m_length = packetLen
                            argMidst64.m_offset = currentOffset
                            argMidst = StructureToByteArray(argMidst64)
                        Else
                            Dim argMidst32 As New cmdReadMidst32()
                            argMidst32.m_length = packetLen
                            argMidst32.m_offset = currentOffset
                            argMidst = StructureToByteArray(argMidst32)
                        End If
                        writeRequest(CmdPktType.BSL_CMD_READ_MIDST, argMidst)
                        Dim retlen As Integer = readdata(buff, packetLen + 6)
                        If retlen = -1 Then
                            RichLogs("Failed", Color.Red, True, True)
                            RichLogs("ERROR:" & CheckError.GetDescription(m_code), Color.Silver, True, True)
                            Return False
                        End If
                        If buff IsNot Nothing Then
                            stream.Write(buff, 0, buff.Length)
                            Console.WriteLine("Buffer Data : " & buff.Length)
                        End If
                        currentOffset += CUInt(retlen)
                        totalLen -= CUInt(retlen)
                        ProcessBar1(currentOffset, partsize)
                        ProcessLog("Reading Block 0x" & Passhex($"{currentOffset:x}"))
                    End While
                    ' BSL_CMD_READ_END
                    writeRequest(CmdPktType.BSL_CMD_READ_END, Nothing)
                    If Not readAck() Then
                        RichLogs("Failed", Color.Red, True, True)
                        RichLogs("ERROR:" & CheckError.GetDescription(m_code), Color.Silver, True, True)
                        Return False
                    End If
                End Using
                RichLogs("OK", Color.GreenYellow, True, True)
                Return True
            Catch ex As Exception
                RichLogs("Failed", Color.Red, True, True)
                RichLogs(ex.Message, Color.Red, True, True)
                Return False
            End Try
        End Function
        Public Shared Function ReadBuf(ByRef data As Byte(), offset As ULong, len As UInteger, partition As String, id As UInteger) As Boolean
            m_errlog = ""
            m_code = 0
            Try
                Dim retlen As Integer
                If m_socType = SocType.SOC_TYPE_OLD Then ' misalnya: arg::SOC_TYPE_OLD
                    Dim arg As New cmdReadLegacy()
                    arg.m_base = sw32(id)
                    arg.m_length = sw32(len)
                    arg.m_offset = sw32(offset)
                    Dim req = StructureToByteArray(arg)
                    writeRequest(CmdPktType.BSL_CMD_READ_FLASH, req)
                    retlen = readdata(data, len)
                    If retlen = -1 Then
                        RichLogs("Failed", Color.Red, True, True)
                        RichLogs("ERROR:" & CheckError.GetDescription(m_code), Color.Silver, True, True)
                        Return False
                    End If
                    If retlen <> len Then
                        RichLogs("Failed", Color.Red, True, True)
                        RichLogs("ERROR:READ DATA FAILED LEN:0x" & Hex(retlen), Color.Silver, True, True)
                        Return False
                    End If
                Else
                    ' BSL_CMD_READ_START
                    Dim argStart As New cmdReadStart32()
                    string2IntPtr(partition, argStart.m_partition)
                    argStart.m_length = len
                    Dim argData = StructureToByteArray(argStart)
                    writeRequest(CmdPktType.BSL_CMD_READ_START, argData)
                    If Not readAck() Then
                        RichLogs("Failed", Color.Red, True, True)
                        RichLogs("ERROR:" & CheckError.GetDescription(m_code), Color.Silver, True, True)
                        Return False
                    End If
                    ' BSL_CMD_READ_MIDST
                    Const buffLen As UInteger = &HE000
                    While len > 0
                        Dim packetLen As UInteger = Math.Min(len, buffLen)
                        Dim argMidst As New cmdReadMidst32()
                        argMidst.m_length = packetLen
                        argMidst.m_offset = offset
                        Dim argMidstData = StructureToByteArray(argMidst)
                        writeRequest(CmdPktType.BSL_CMD_READ_MIDST, argMidstData)
                        Dim retlenMidst As Integer = readdata(data, packetLen)
                        If retlenMidst = -1 Then
                            RichLogs("Failed", Color.Red, True, True)
                            RichLogs("ERROR:" & CheckError.GetDescription(m_code), Color.Silver, True, True)
                            Return False
                        End If
                        offset += retlenMidst
                        len -= retlenMidst
                    End While
                    ' BSL_CMD_READ_END
                    writeRequest(CmdPktType.BSL_CMD_READ_END)
                    If Not readAck() Then
                        RichLogs("Failed", Color.Red, True, True)
                        RichLogs("ERROR:" & CheckError.GetDescription(m_code), Color.Silver, True, True)
                        Return False
                    End If
                End If
            Catch ex As Exception
                RichLogs("Failed", Color.Red, True, True)
                RichLogs("ERROR:" & ex.Message.ToUpper, Color.Silver, True, True)
                Return False
            End Try

            Return True
            Return True
        End Function

        Public Shared Function ReadFile(entry As DiskEntry) As Boolean
            m_code = 0
            m_errlog = String.Empty
            Dim ret As Boolean = True
            Dim sparse As Boolean = False
            Dim buff() As Byte = Nothing
            Try
                ' Init writer
                m_writer = New Unisoc_ImageWriter(WriteType.NORMAL, OutputType.NORMAL_OUT, m_errlog)
                m_writer.SetNames(entry.m_partition, Main.Menu_SPD.PAc_save, entry.m_partition)
                If Not m_writer.Init(entry.m_length) Then
                    RichLogs("Failed", Color.Red, True, True)
                    RichLogs("ERROR:" & m_errlog, Color.Silver, True, True)
                    Return False
                End If
                If String.Equals(entry.m_partition, "super", StringComparison.OrdinalIgnoreCase) Then
                    sparse = True
                End If
                If m_socType = SocType.SOC_TYPE_OLD Then
                    ' === Legacy mode (SOC lama, misal Coolpad 7060) ===
                    Dim totalLen As ULong = entry.m_length
                    Dim currentOffset As ULong = 0
                    Dim totalCollect As ULong = 0
                    Dim currentReadLen As ULong = 0
                    Dim sparseCheck As Boolean = False
                    Const buffLen As UInteger = &H3000UI
                    buff = New Byte(buffLen - 1) {}
                    While totalLen > 0
                        Dim packetLen As UInteger = CUInt(Math.Min(totalLen, buffLen))
                        ' === Build arg struct (cmdReadLegacy) ===
                        Dim arg As New cmdReadLegacy With {
                        .m_base = CUInt(entry.m_partid),
                        .m_length = packetLen,
                        .m_offset = CUInt(currentOffset)
                        }
                        Dim argData As Byte() = StructureToByteArray(arg)
                        writeRequest(CmdPktType.BSL_CMD_READ_FLASH, argData)
                        Dim retlen As Integer = readdata(buff, CInt(packetLen + 6))
                        If retlen = -1 Then
                            RichLogs("Failed", Color.Red, True, True)
                            RichLogs("ERROR:" & CheckError.GetDescription(m_code), Color.Silver, True, True)
                            Return False
                        End If
                        ' === Check sparse ext4 ===
                        Console.Write("cek sparse:")
                        If Not sparseCheck AndAlso Not sparse Then
                            Dim data(4095) As Byte
                            Array.Copy(buff, data, 4096)
                            sparse = Unisoc_Ext4.checkExt4Partition(data)
                            sparseCheck = True
                        End If
                        Console.WriteLine(sparse)
                        ' === Add to writer ===
                        If Not m_writer.AddData(buff, retlen, sparse) Then
                            RichLogs("Failed", Color.Red, True, True)
                            RichLogs("ERROR:" & m_errlog, Color.Silver, True, True)
                            Return False
                        End If
                        currentOffset += CULng(retlen)
                        totalLen -= CULng(retlen)
                        ProcessBar1(currentOffset, entry.m_length)
                        ProcessLog("Reading block 0x" & Passhex($"{currentOffset:x}"))
                    End While
                Else
                    ' === New SOC (pakai START / MIDST / END) ===
                    Dim totalLen As ULong = entry.m_length
                    Dim currentOffset As ULong = 0
                    Dim totalCollect As ULong = 0
                    Dim currentReadLen As ULong = 0

                    Dim is64Bit As Boolean = (totalLen > &HFFFFFFFFUI)
                    Dim sparseCheck As Boolean = False
                    Const buffLen As UInteger = &HE000UI

                    ' ==== BSL_CMD_READ_START ====
                    Dim argData As Byte()

                    If is64Bit Then
                        Dim arg As New cmdReadStart64 With {
                        .m_partition = New UShort(35) {},
                        .m_length = entry.m_length,
                        .m_rev = 0
                    }
                        string2IntPtr(entry.m_partition, arg.m_partition)
                        argData = StructureToByteArray(arg)
                    Else
                        Dim arg As New cmdReadStart32 With {
                        .m_partition = New UShort(35) {},
                        .m_length = CUInt(entry.m_length)
                    }
                        string2IntPtr(entry.m_partition, arg.m_partition)
                        argData = StructureToByteArray(arg)
                    End If
                    writeRequest(CmdPktType.BSL_CMD_READ_START, argData)
                    If Not readAck() Then
                        RichLogs("Failed", Color.Red, True, True)
                        RichLogs("ERROR:" & CheckError.GetDescription(m_code), Color.Silver, True, True)
                        Return False
                    End If
                    ' ==== BSL_CMD_READ_MIDST ====
                    buff = New Byte(buffLen - 1) {}
                    While totalLen > 0
                        Dim packetLen As UInteger = CUInt(Math.Min(totalLen, buffLen))
                        If is64Bit Then
                            Dim arg As New cmdReadMidst64 With {
                            .m_length = packetLen,
                            .m_offset = currentOffset
                        }
                            argData = StructureToByteArray(arg)
                        Else
                            Dim arg As New cmdReadMidst32 With {
                            .m_length = CUInt(packetLen),
                            .m_offset = CUInt(currentOffset)
                        }
                            argData = StructureToByteArray(arg)
                        End If
                        writeRequest(CmdPktType.BSL_CMD_READ_MIDST, argData)
                        Dim retlen As Integer = readdata(buff, CInt(packetLen + 6))
                        If retlen = -1 Then
                            RichLogs("Failed", Color.Red, True, True)
                            RichLogs("ERROR:" & CheckError.GetDescription(m_code), Color.Silver, True, True)
                            Return False
                        End If
                        Console.Write("cek sparse:")
                        If Not sparseCheck AndAlso Not sparse Then
                            Dim data(4095) As Byte
                            Array.Copy(buff, data, 4096)
                            sparse = Unisoc_Ext4.checkExt4Partition(data)
                            sparseCheck = True
                        End If
                        Console.WriteLine(sparse)
                        If Not m_writer.AddData(buff, retlen, sparse) Then
                            RichLogs("Failed", Color.Red, True, True)
                            RichLogs("ERROR:" & m_errlog, Color.Silver, True, True)
                            Return False
                        End If
                        currentOffset += CULng(retlen)
                        totalLen -= CULng(retlen)
                        ProcessBar1(currentOffset, entry.m_length)
                        ProcessLog("Reading block 0x" & Passhex($"{currentOffset:x}"))
                    End While
                    ' ==== BSL_CMD_READ_END ====
                    writeRequest(CmdPktType.BSL_CMD_READ_END)
                    If Not readAck() Then
                        RichLogs("Failed", Color.Red, True, True)
                        RichLogs("ERROR:" & CheckError.GetDescription(m_code), Color.Silver, True, True)
                        Return False
                    End If
                End If
                ' === Release writer ===
                If Not m_writer.Release(sparse) Then
                    RichLogs("Failed", Color.Red, True, True)
                    RichLogs("ERROR:" & m_errlog, Color.Silver, True, True)
                End If
                RichLogs("OK", Color.GreenYellow, True, True)
            Catch ex As Exception
                m_errlog = ex.Message
                ret = False
            End Try
            Return ret
        End Function
        Public Shared Function getdata(ByRef buff As Byte(), writen As Integer, bufflen As Integer) As Integer
            Dim data = TakeByte(buff, writen, bufflen)
            buff = data
            Return buff.Length
        End Function
        Public Shared Function WritePartition(partname As String, partsize As ULong, sectore As String, sectoresize As String) As Boolean
            m_code = 0
            m_errlog = String.Empty
            Dim ret As Boolean = True
            Dim buff() As Byte = Nothing
            Try
                Dim totalCollectLen As ULong = 0
                Dim currentWrite As ULong = 0
                Dim progLen As Integer = 0
                Dim pac = Unisoc_PAC.ExtractPacData(sectore, sectoresize)
                If m_socType = SocType.SOC_TYPE_OLD Then
                    Dim buffLen As ULong = &H800UL
                    If pac.Length > &HFFFFFF Then
                        buffLen = &H3180UL
                    End If
                    ' START_DATA
                    Dim argData As New List(Of Byte)
                    Dim chksum As UInteger = checksum32Csum(pac, pac.Length)
                    If chksum <> 0UI Then
                        Dim arg As New cmdWriteLegacyCsum()
                        arg.m_partid = CUInt(partname)
                        arg.m_length = CUInt(pac.Length)
                        arg.m_chksum = chksum
                        argData.AddRange(StructureToByteArray(arg))
                    Else
                        Dim arg As New cmdWriteLegacy()
                        arg.m_partid = CUInt(partname)
                        arg.m_length = CUInt(pac.Length)
                        argData.AddRange(StructureToByteArray(arg))
                    End If
                    writeRequest(CmdPktType.BSL_CMD_START_DATA, argData.ToArray())
                    If Not readAck() Then
                        RichLogs("Failed", Color.Red, True, True)
                        RichLogs("ERROR:" & CheckError.GetDescription(m_code), Color.Silver, True, True)
                        Return False
                    End If
                    ' MIDST_DATA
                    buff = New Byte(buffLen - 1) {}
                    While True
                        Array.Clear(buff, 0, buff.Length)
                        Dim writeLen As Integer = getdata(buff, progLen, buff.Length)
                        If writeLen = 0 Then
                            Exit While
                        End If
                        Dim buffArray As Byte() = buff.Take(writeLen).ToArray()
                        writeRequest(CmdPktType.BSL_CMD_MIDST_DATA, buffArray)
                        If Not readAck() Then
                            RichLogs("Failed", Color.Red, True, True)
                            RichLogs("ERROR:" & CheckError.GetDescription(m_code), Color.Silver, True, True)
                            Return False
                        End If
                        progLen += writeLen
                        ProcessBar1(writeLen, pac.Length)
                        ProcessLog("Writing block 0x" & Passhex($"{writeLen:x}"))
                    End While
                    ' END_DATA
                    writeRequest(CmdPktType.BSL_CMD_END_DATA)
                    If Not readAck() Then
                        RichLogs("Failed", Color.Red, True, True)
                        RichLogs("ERROR:" & CheckError.GetDescription(m_code), Color.Silver, True, True)
                        Return False
                    End If
                    RichLogs("OK", Color.GreenYellow, True, True)
                Else
                    Dim is64Bit As Boolean = pac.Length > UInteger.MaxValue
                    Dim buffLen As ULong = &H20000
                    ' START_DATA
                    Dim argData As New List(Of Byte)
                    Dim chksum As UInteger = checksum32Csum(pac, pac.Length)
                    If is64Bit Then
                        If chksum <> 0UI Then
                            Dim arg As New cmdWriteStart64Csum()
                            string2IntPtr(partname, arg.m_partition)
                            arg.m_length = partsize
                            arg.m_chksum = chksum
                            argData.AddRange(StructureToByteArray(arg))
                        Else
                            Dim arg As New cmdWriteStart64()
                            string2IntPtr(partname, arg.m_partition)
                            arg.m_length = partsize
                            argData.AddRange(StructureToByteArray(arg))
                        End If
                    Else
                        If chksum <> 0UI Then
                            Dim arg As New cmdWriteStart32Csum()
                            string2IntPtr(partname, arg.m_partition)
                            arg.m_length = partsize
                            arg.m_chksum = chksum
                            argData.AddRange(StructureToByteArray(arg))
                        Else
                            Dim arg As New cmdWriteStart32()
                            string2IntPtr(partname, arg.m_partition)
                            arg.m_length = partsize
                            argData.AddRange(StructureToByteArray(arg))
                        End If
                    End If
                    writeRequest(CmdPktType.BSL_CMD_START_DATA, argData.ToArray())
                    If Not readAck() Then
                        RichLogs("Failed", Color.Red, True, True)
                        RichLogs("ERROR:" & CheckError.GetDescription(m_code), Color.Silver, True, True)
                        Return False
                    End If
                    ' MIDST_DOWNLOAD
                    writeRequest(CmdPktType.BSL_CMD_MIDST_DOWNLOAD)
                    If Not readAck() Then
                        RichLogs("Failed", Color.Red, True, True)
                        RichLogs("ERROR:" & CheckError.GetDescription(m_code), Color.Silver, True, True)
                        Return False
                    End If
                    ' WRITE DATA
                    buff = New Byte(buffLen - 1) {}
                    While True
                        Array.Clear(buff, 0, buff.Length)
                        Dim writeLen As Integer = getdata(buff, progLen, buff.Length)
                        If writeLen = 0 Then
                            Exit While
                        End If
                        If Not m_handle.writeAsync(buff, writeLen) Then
                            RichLogs("Failed", Color.Red, True, True)
                            RichLogs("ERROR:" & m_errlog, Color.Silver, True, True)
                            Return False
                        End If
                        If Not readAck() Then
                            RichLogs("Failed", Color.Red, True, True)
                            RichLogs("ERROR:" & CheckError.GetDescription(m_code), Color.Silver, True, True)
                            Return False
                        End If
                        progLen += writeLen
                        ProcessBar1(writeLen, pac.Length)
                        ProcessLog("Writing block 0x" & Passhex($"{writeLen:x}"))
                    End While
                    ' END_DATA
                    writeRequest(CmdPktType.BSL_CMD_END_DATA)
                    If Not readAck() Then
                        RichLogs("Failed", Color.Red, True, True)
                        RichLogs("ERROR:" & CheckError.GetDescription(m_code), Color.Silver, True, True)
                        Return False
                    End If
                    RichLogs("OK", Color.GreenYellow, True, True)
                    Return True
                End If
            Catch ex As Exception
                RichLogs("Failed", Color.Red, True, True)
                RichLogs("ERROR:" & ex.Message, Color.Silver, True, True)
                Return False
            End Try
            Return True
        End Function

        Public Shared Function ReadPart(partname As String, partsize As ULong) As Byte()
            Console.WriteLine(partname & ".img")
            m_code = 0
            m_errlog = String.Empty
            Dim ret As Boolean = True
            Dim sparse As Boolean = False
            Dim buff(&HD000) As Byte
            Dim argData_Start As Byte() = CheckPartition(partname, partsize)
            writeRequest(CmdPktType.BSL_CMD_READ_START, argData_Start)
            If Not readAck() Then
                RichLogs("Failed", Color.Red, True, True)
                RichLogs("ERROR:" & CheckError.GetDescription(m_code), Color.Silver, True, True)
                Return Nothing
            End If
            Dim totalLen As UInt64 = partsize
            Dim currentOffset As UInt64 = 0
            Dim totalCollect As UInt64 = 0
            Dim currentReadLen As UInt64 = 0
            Dim is64Bit As Boolean = totalLen > &HFFFFFFFF
            Dim sparseCheck As Boolean = False
            Const buffLen As UInt64 = &HD000
            Try
                Dim buffer = New List(Of Byte)()
                While totalLen > 0
                    If all_woker.worker.CancellationPending Then
                        all_woker.worker.CancelAsync()
                        all_woker.worker.Dispose()
                        Return {}
                    End If
                    Dim packetLen As UInt32 = Math.Min(CUInt(totalLen), CUInt(buffLen))
                    Dim argMidst As Byte()
                    If is64Bit Then
                        Dim argMidst64 As New cmdReadMidst64()
                        argMidst64.m_length = packetLen
                        argMidst64.m_offset = currentOffset
                        argMidst = StructureToByteArray(argMidst64)
                    Else
                        Dim argMidst32 As New cmdReadMidst32()
                        argMidst32.m_length = packetLen
                        argMidst32.m_offset = currentOffset
                        argMidst = StructureToByteArray(argMidst32)
                    End If
                    writeRequest(CmdPktType.BSL_CMD_READ_MIDST, argMidst)
                    Dim retlen As Integer = readdata(buff, packetLen + 6)
                    If retlen = -1 Then
                        RichLogs("Failed", Color.Red, True, True)
                        RichLogs("ERROR:" & CheckError.GetDescription(m_code), Color.Silver, True, True)
                        Return Nothing
                    End If
                    If buff IsNot Nothing Then
                        buffer.AddRange(buff)
                        Console.WriteLine("Buffer Data : " & buff.Length)
                    End If
                    currentOffset += CUInt(retlen)
                    totalLen -= CUInt(retlen)
                    ProcessBar1(currentOffset, partsize)
                    ProcessLog("Reading block 0x" & Passhex($"{currentOffset:x}"))
                End While
                ' BSL_CMD_READ_END
                writeRequest(CmdPktType.BSL_CMD_READ_END, Nothing)
                If Not readAck() Then
                    RichLogs("Failed", Color.Red, True, True)
                    RichLogs("ERROR:" & CheckError.GetDescription(m_code), Color.Silver, True, True)
                    Return Nothing
                End If
                Return buffer.ToArray()
            Catch ex As Exception
                RichLogs("Failed", Color.Red, True, True)
                RichLogs("ERROR:" & ex.Message, Color.Silver, True, True)
                Return {}
            End Try
        End Function
        Public Shared Function CheckPartition(partname As String, partsize As ULong) As Byte()
            Dim asize As ULong = partsize
            Dim Taken = BitConverter.GetBytes(asize)
            Dim byteA = Encoding.Unicode.GetBytes(partname)
            Dim byteC = TakeByte(Taken, 0, 4)
            Dim lengthA = byteA.Length
            Dim lengthC = byteC.Length
            Dim totalLength As Integer
            Dim is64Bit As Boolean = partsize > &HFFFFFFFFUI
            If is64Bit Then
                totalLength = 88
            Else
                totalLength = 76
            End If
            Dim lengthB = totalLength - (lengthA + lengthC)
            Dim byteB = New Byte(lengthB - 1) {}
            For i = 0 To lengthB - 1
                byteB(i) = 0
            Next
            Dim resultBytes = New Byte(lengthA + lengthB + lengthC - 1) {}
            Array.Copy(byteA, 0, resultBytes, 0, lengthA)
            Array.Copy(byteB, 0, resultBytes, lengthA, lengthB)
            Array.Copy(byteC, 0, resultBytes, lengthA + lengthB, lengthC)
            If is64Bit Then
                Dim A64 = TakeByte(resultBytes, 0, 78)
                Dim B64 = New Byte(0) {&H1}
                Dim C64 = TakeByte(resultBytes, 79, 9)
                resultBytes = A64.Concat(B64).Concat(C64).ToArray()
                Console.WriteLine("Result Bytes 64 : " & BitConverter.ToString(resultBytes).Replace("-", " "))
            Else
                Console.WriteLine("Result Bytes 32: " & BitConverter.ToString(resultBytes).Replace("-", " "))
            End If
            Return resultBytes
        End Function
        Public Shared Function TakeByte(source As Byte(), start As ULong, length As ULong) As Byte()
            Return (From element In source Select element).Skip(start).Take(length).ToArray()
        End Function
        <StructLayout(LayoutKind.Sequential, Pack:=1)>
        Public Structure cmdReadLegacy
            Public m_base As UInteger
            Public m_length As UInteger
            Public m_offset As UInteger
        End Structure
        <StructLayout(LayoutKind.Sequential, Pack:=1)>
        Public Structure cmdReadStart32
            <MarshalAs(UnmanagedType.ByValArray, SizeConst:=36)>
            Public m_partition() As UShort   ' uint16_t[36]
            Public m_length As UInteger      ' uint32_t
        End Structure

        <StructLayout(LayoutKind.Sequential, Pack:=1)>
        Public Structure cmdReadStart64
            <MarshalAs(UnmanagedType.ByValArray, SizeConst:=36)>
            Public m_partition() As UShort   ' uint16_t[36]
            Public m_length As ULong         ' uint64_t
            Public m_rev As ULong            ' uint64_t
        End Structure

        <StructLayout(LayoutKind.Sequential, Pack:=1)>
        Public Structure cmdReadMidst32
            Public m_length As UInteger
            Public m_offset As UInteger
        End Structure

        <StructLayout(LayoutKind.Sequential, Pack:=1)>
        Public Structure cmdReadMidst64
            Public m_length As UInteger
            Public m_offset As ULong
        End Structure

        <StructLayout(LayoutKind.Sequential, Pack:=1)>
        Public Structure cmdWriteLegacyCsum
            Public m_partid As UInteger
            Public m_length As UInteger
            Public m_chksum As UInteger
        End Structure

        <StructLayout(LayoutKind.Sequential, Pack:=1)>
        Public Structure cmdWriteLegacy
            Public m_partid As UInteger
            Public m_length As UInteger
        End Structure
        <StructLayout(LayoutKind.Sequential, Pack:=1)>
        Public Structure cmdWriteStart64Csum
            <MarshalAs(UnmanagedType.ByValArray, SizeConst:=36)>
            Public m_partition() As UShort
            Public m_length As ULong
            Public m_rev As ULong
            Public m_chksum As UInteger
        End Structure
        <StructLayout(LayoutKind.Sequential, Pack:=1)>
        Public Structure cmdWriteStart64
            <MarshalAs(UnmanagedType.ByValArray, SizeConst:=36)>
            Public m_partition() As UShort
            Public m_length As ULong
            Public m_rev As ULong
        End Structure
        <StructLayout(LayoutKind.Sequential, Pack:=1)>
        Public Structure cmdWriteStart32Csum
            <MarshalAs(UnmanagedType.ByValArray, SizeConst:=36)>
            Public m_partition() As UShort
            Public m_length As UInteger
            Public m_chksum As UInteger
        End Structure
        <StructLayout(LayoutKind.Sequential, Pack:=1)>
        Public Structure cmdWriteStart32
            <MarshalAs(UnmanagedType.ByValArray, SizeConst:=36)>
            Public m_partition() As UShort
            Public m_length As UInteger
        End Structure
        ' === Helper Struct ===
        <StructLayout(LayoutKind.Sequential, Pack:=1)>
        Private Structure RpmbCounterArg
            Public counter As UInt32
            Public unknown As UInt16
        End Structure

        <StructLayout(LayoutKind.Sequential, Pack:=1)>
        Private Structure RpmbReadArg
            Public offset As UInt16
            Public length As UInt16
        End Structure

        <StructLayout(LayoutKind.Sequential, Pack:=1)>
        Private Structure RpmbWriteStart
            Public cmd As UInt16
            Public offset As UInt16
            Public length As UInt16
        End Structure

        <StructLayout(LayoutKind.Sequential, Pack:=1)>
        Private Structure RpmbWriteData
            Public cmd As UInt16
            <MarshalAs(UnmanagedType.ByValArray, SizeConst:=&H8000)>
            Public data() As Byte
        End Structure

        <StructLayout(LayoutKind.Sequential, Pack:=1)>
        Private Structure RpmbWriteEnd
            Public cmd As UInt16
        End Structure
        <StructLayout(LayoutKind.Sequential, Pack:=1)>
        Private Structure avbVBMetaImageHeader
            Public cmd As UInt16
            Public flags As Boolean
        End Structure

        ' === Init RPMB ===
        Public Shared Function InitCustomRpmb() As Boolean
            m_rpmbLength = 0
            m_rpmbCounter = 0
            writeRequest(CmdPktType.BSL_CMD_RPMB_GET_LENGTH, Nothing)
            Dim lenBuf(3) As Byte
            Dim retlen = readdata(lenBuf, lenBuf.Length)
            If retlen = -1 Then
                RichLogs("Failed", Color.Red, True, True)
                RichLogs("ERROR:" & CheckError.GetDescription(m_code), Color.Silver, True, True)
                Return False
            End If
            m_rpmbLength = BitConverter.ToUInt32(lenBuf, 0) * 256UI
            Dim counterArg As New RpmbCounterArg()
            writeRequest(CmdPktType.BSL_CMD_RPMB_GET_COUNTER, Nothing)
            retlen = readResponse(StructureToByteArray(counterArg), Marshal.SizeOf(counterArg))
            If retlen = -1 Then
                RichLogs("Failed", Color.Red, True, True)
                RichLogs("ERROR:" & CheckError.GetDescription(m_code), Color.Silver, True, True)
                Return False
            End If
            m_rpmbCounter = counterArg.counter
            Return True
        End Function

        ' === Read buffer ===
        Public Shared Function ReadRpmbBuf(data As Byte(), offset As ULong, len As UInteger) As Boolean
            Dim buf() As Byte = Nothing
            Dim ret As Boolean = True

            Try
                Const blkSize As UInteger = &H8000
                Dim startBlk As UInteger = CUInt(offset \ blkSize)
                Dim numbBlk As UInteger = CUInt(len \ blkSize)
                Dim remain As UInteger = CUInt(offset Mod blkSize)
                If remain > 0 Then numbBlk += 1UI
                If (len Mod blkSize) > 0 Then
                    numbBlk += 1UI
                End If
                Dim unaligned As Boolean = (offset Mod blkSize <> 0) OrElse (len Mod blkSize <> 0)
                If unaligned Then
                    buf = New Byte(numbBlk * blkSize - 1) {}
                    If Not ReadRpmbSectors(buf, startBlk, numbBlk) Then
                        RichLogs("Failed", Color.Red, True, True)
                        RichLogs("ERROR:" & CheckError.GetDescription(m_code), Color.Silver, True, True)
                        Return False
                    End If
                    Buffer.BlockCopy(buf, CInt(remain), data, 0, CInt(len))
                Else
                    If Not ReadRpmbSectors(data, startBlk, numbBlk) Then
                        RichLogs("Failed", Color.Red, True, True)
                        RichLogs("ERROR:" & CheckError.GetDescription(m_code), Color.Silver, True, True)
                        Return False
                    End If
                End If
            Catch ex As Exception
                m_errlog = ex.Message
                ret = False
            End Try
            Return ret
        End Function

        ' === Read sectors ===
        Public Shared Function ReadRpmbSectors(data As Byte(), startBlk As UInteger, blkCount As UInteger) As Boolean
            Dim ret As Boolean = True
            Try
                Const blkSize As UInteger = &H8000
                If ((startBlk * blkSize) + (blkCount * blkSize)) > m_rpmbLength Then
                    Throw New Exception("[ARG ERR] INVALID BACKUP OFFSET OR LENGTH")
                End If
                For i As UInteger = startBlk To startBlk + blkCount - 1
                    Dim arg As New RpmbReadArg With {
                        .offset = CUShort((i * blkSize) \ 256),
                        .length = CUShort(blkSize \ 256)
                    }
                    Dim argData As Byte() = StructureToByteArray(arg)
                    writeRequest(CmdPktType.BSL_CMD_RPMB_READ, argData)
                    If readResponse(data, CInt(blkSize)) = -1 Then
                        RichLogs("Failed", Color.Red, True, True)
                        RichLogs("ERROR:" & CheckError.GetDescription(m_code), Color.Silver, True, True)
                        Return False
                    End If
                    ProcessBar1(CDbl(i), (startBlk + blkCount))
                    ProcessLog("Read Block 0x" & Hex(CDbl(i) / (startBlk + blkCount)))
                Next
            Catch ex As Exception
                m_errlog = ex.Message
                ret = False
            End Try
            Return ret
        End Function

        ' === Write buffer ===
        Public Shared Function WriteRpmbBuf(data As Byte(), offset As ULong, len As UInteger) As Boolean
            Dim buf() As Byte = Nothing
            Dim ret As Boolean = True
            Try
                Const blkSize As UInteger = &H8000
                Dim startBlk As UInteger = CUInt(offset \ blkSize)
                Dim numbBlk As UInteger = CUInt(len \ blkSize)
                Dim remain As UInteger = CUInt(offset Mod blkSize)
                If remain > 0 Then numbBlk += 1UI
                If (len Mod blkSize) > 0 Then numbBlk += 1UI
                Dim unaligned As Boolean = (offset Mod blkSize <> 0) OrElse (len Mod blkSize <> 0)
                If unaligned Then
                    buf = New Byte(numbBlk * blkSize - 1) {}
                    If Not ReadRpmbSectors(buf, startBlk, numbBlk) Then
                        RichLogs("Failed", Color.Red, True, True)
                        RichLogs("ERROR:" & CheckError.GetDescription(m_code), Color.Silver, True, True)
                        Return False
                    End If
                    If data IsNot Nothing Then
                        Buffer.BlockCopy(data, 0, buf, CInt(remain), CInt(len))
                    Else
                        Array.Clear(buf, CInt(remain), CInt(len))
                    End If
                    If Not WriteRpmbSectors(buf, startBlk, numbBlk) Then
                        RichLogs("Failed", Color.Red, True, True)
                        RichLogs("ERROR:" & CheckError.GetDescription(m_code), Color.Silver, True, True)
                        Return False
                    End If
                Else
                    If Not WriteRpmbSectors(data, startBlk, numbBlk) Then
                        RichLogs("Failed", Color.Red, True, True)
                        RichLogs("ERROR:" & CheckError.GetDescription(m_code), Color.Silver, True, True)
                        Return False
                    End If
                End If
            Catch ex As Exception
                m_errlog = ex.Message
                ret = False
            End Try
            Return ret
        End Function

        ' === Write sectors ===
        Public Shared Function WriteRpmbSectors(data As Byte(), startBlk As UInteger, blkCount As UInteger) As Boolean
            Dim ret As Boolean = True
            Try
                Const blkSize As UInteger = &H8000

                If ((startBlk * blkSize) + (blkCount * blkSize)) > m_rpmbLength Then
                    Throw New Exception("[ARG ERR] INVALID BACKUP OFFSET OR LENGTH")
                End If

                If data Is Nothing Then
                    data = New Byte(blkCount * blkSize - 1) {}
                End If
                For i As UInteger = startBlk To startBlk + blkCount - 1
                    ' Start structure
                    Dim startStruc As New RpmbWriteStart With {
                        .cmd = 0,
                        .offset = CUShort((i * blkSize) \ 256),
                        .length = CUShort(blkSize \ 256)
                    }
                    writeRequest(CmdPktType.BSL_CMD_RPMB_WRITE, StructureToByteArray(startStruc))
                    If Not readAck() Then
                        RichLogs("Failed", Color.Red, True, True)
                        RichLogs("ERROR:" & CheckError.GetDescription(m_code), Color.Silver, True, True)
                        Return False
                    End If
                    ' Data structure
                    Dim dataStruct As New RpmbWriteData With {.cmd = 1, .data = New Byte(blkSize - 1) {}}
                    Buffer.BlockCopy(data, CInt((i - startBlk) * blkSize), dataStruct.data, 0, CInt(blkSize))
                    writeRequest(CmdPktType.BSL_CMD_RPMB_WRITE, StructureToByteArray(dataStruct))
                    If Not readAck() Then
                        RichLogs("Failed", Color.Red, True, True)
                        RichLogs("ERROR:" & CheckError.GetDescription(m_code), Color.Silver, True, True)
                        Return False
                    End If
                    ' End structure
                    Dim endStruct As New RpmbWriteEnd With {.cmd = 2}
                    writeRequest(CmdPktType.BSL_CMD_RPMB_WRITE, StructureToByteArray(endStruct))
                    If Not readAck() Then
                        RichLogs("Failed", Color.Red, True, True)
                        RichLogs("ERROR:" & CheckError.GetDescription(m_code), Color.Silver, True, True)
                        Return False
                    End If
                    ProcessBar1(CDbl(i), (startBlk + blkCount))
                    ProcessLog("Write Block 0x" & Hex(CDbl(i) / (startBlk + blkCount)))
                Next
                ' Update counter
                Dim counterStruct As New RpmbCounterArg()
                writeRequest(CmdPktType.BSL_CMD_RPMB_GET_COUNTER, Nothing)
                Dim retlen = readdata(StructureToByteArray(counterStruct), Marshal.SizeOf(counterStruct))
                If retlen = -1 Then
                    RichLogs("Failed", Color.Red, True, True)
                    RichLogs("ERROR:" & CheckError.GetDescription(m_code), Color.Silver, True, True)
                    Return False
                End If
            Catch ex As Exception
                m_errlog = ex.Message
                ret = False
            End Try
            Return ret
        End Function
        Private Shared m_rpmbLength As UInteger
        Private Shared m_rpmbCounter As UInteger


    End Class


End Namespace
