Imports System.Security.Cryptography

Namespace AH_Tools.Unisoc
    Module Unisoc_Checksum
        Private Sub S_SWAP(ByVal S As Byte(), ByVal a As Integer, ByVal b As Integer)
            Dim t As Byte = S(a)
            S(a) = S(b)
            S(b) = t
        End Sub
        Public Function checksumSprdXModem(ByVal data As Byte(), ByVal length As UInteger) As UShort
            Dim msb As Byte = 0
            Dim lsb As Byte = 0
            Dim p As UInteger = 0
            Dim len As UInteger = length
            While len > 0
                Dim x As Byte = (data(p) Xor msb)
                x = x Xor (x >> 4)
                msb = (lsb Xor (x >> 3) Xor (x << 4)) And &HFF
                lsb = (x Xor (x << 5)) And &HFF
                p += 1
                len -= 1
            End While
            Return CUShort((CUShort(msb) << 8) + lsb)
        End Function

        Public Function parse_reverse(data As Byte()) As Byte()
            Dim a = BitConverter.ToString(data).Replace("-", " ")
            Dim b = StringToByteArray(ReverseBytes(a))
            Return b
        End Function
        Public Function StringToByteArray(hex As String) As Byte()
            hex = hex.Replace(" ", "").Replace("-", "")
            Dim bytes = New Byte(hex.Length / 2 - 1 + 1 - 1) {}
            For i = 0 To bytes.Length - 1
                bytes(i) = Convert.ToByte(hex.Substring(i * 2, 2), 16)
            Next
            Return bytes
        End Function
        Public Function ReverseBytes(value As String) As String
            Dim reversed = ""
            Dim val = value.Replace(" ", "").Replace("-", "")
            For i = val.Length - 2 To 0 Step -2
                reversed += val.Substring(i, 2)
            Next
            Return reversed
        End Function
        Public Function checksumSprdFdl(ByVal data As Byte(), ByVal length As UInteger) As UShort
            Dim sum As UInteger = 0
            Dim srcVal As UShort
            Dim dstVal As UShort
            Dim lsrcVal As UShort
            Dim hsrcVal As UShort
            Dim p As Integer = 0
            Dim len As UInteger = length
            While len > 1
                srcVal = BitConverter.ToUInt16(data, p)
                dstVal = 0
                lsrcVal = (srcVal And &HFF00) >> 8
                hsrcVal = (srcVal And &HFF) << 8
                dstVal = lsrcVal Or hsrcVal
                sum += dstVal
                p += 2
                len -= 2
            End While
            If len = 1 Then
                sum += data(p)
            End If
            sum = (sum >> 16) + (sum And &HFFFF)
            sum += (sum >> 16)
            Return sum
        End Function
        Public Function checksumSprdFdl(crc As UInteger, src As Byte(), len As Integer, final As Integer) As UInteger
            Dim s As Byte() = parse_reverse(src)
            While len > 1
                crc += CUInt(s(1)) << 8 Or s(0)
                s = s.Skip(2).ToArray()
                len -= 2
            End While
            If len <> 0 Then
                crc += s(0)
            End If
            If final <> 0 Then
                crc = CUInt((crc >> 16) + (crc And &HFFFF))
                crc += crc >> 16
                crc = Not crc And &HFFFF

                If len < final Then
                    crc = CUInt(crc >> 8 Or (crc And &HFF) << 8)
                End If
            End If
            Return crc
        End Function
        Public Function calcCrc16Sprd(ByVal data As Byte(), ByVal length As UInteger) As UShort
            Dim crc16Table(255) As UShort
            Dim crc As UShort
            Dim c As UShort
            For i As Integer = 0 To 255
                crc = 0
                c = CUShort(i)
                For j As Integer = 0 To 7
                    If (crc Xor c) And 1 Then
                        crc = CUShort((crc >> 1) Xor &HA001)
                    Else
                        crc = CUShort(crc >> 1)
                    End If
                    c = CUShort(c >> 1)
                Next
                crc16Table(i) = crc
            Next

            Dim crc16Instances As UShort = 0
            Dim p As UInteger = 0

            Dim len As UInteger = length
            While len > 0
                crc16Instances = CUShort(crc16Table((crc16Instances Xor data(p)) And &HFF) Xor (crc16Instances >> 8))
                p += 1
                len -= 1
            End While

            Return crc16Instances
        End Function
        Public Function checksum32Csum(ByVal data As Byte(), ByVal length As Integer) As UInteger
            Dim tmp As UInteger = 0
            Dim p As Integer = 0
            Dim len As Integer = length
            While len > 0
                tmp += data(p)
                p += 1
                len -= 1
            End While
            Return tmp
        End Function
        Public Function rc4Skip7(ByVal key() As Byte, ByVal keylen As UInteger, ByVal skip As UInteger, ByRef data() As Byte, ByVal datalen As UInteger) As Integer
            Dim i As Integer, j As Integer, k As Integer
            Dim S(255) As Byte
            Dim pos As Byte() = data
            Dim kpos As UInteger
            Console.WriteLine("tes1...")
            For i = 0 To 255
                S(i) = CByte(i)
            Next
            j = 0
            kpos = 0
            For i = 0 To 255
                j = (j + S(i) + key(kpos)) And &HFF
                kpos += 1
                If kpos >= keylen Then
                    kpos = 0
                End If
                S_SWAP(i, j, S)
            Next
            Console.WriteLine("tes2...")
            i = 0
            j = 0
            For k = 0 To 0
                i = (i + 1) And &HFF
                j = (j + S(i)) And &HFF
                S_SWAP(i, j, S)
            Next
            Console.WriteLine("tes3...")
            Console.WriteLine("len ..." & datalen)
            For k = 0 To datalen - 1
                Console.WriteLine("k :" & k)
                i = (i + 1) And &HFF
                Console.WriteLine("i :" & i)
                j = (j + S(i)) And &HFF
                Console.WriteLine("j :" & j)
                S_SWAP(i, j, S)
                Console.WriteLine("swap ok")
                pos(k) = pos(k) Xor S((S(i) + S(j)) And &HFF)
                Console.WriteLine("pos:" & pos(k))
            Next
            Return 0
        End Function
        Public Function Rc4Skip2(key As Byte(), keylen As Integer, skip As Integer, data As Byte(), datalen As Integer) As Integer
            Dim S(255) As Byte
            Dim i As Integer, j As Integer, k As Integer
            Dim kpos As Integer
            Console.WriteLine("Inisialisasi S array...")
            ' 
            For i = 0 To 255
                S(i) = CByte(i)
            Next
            Console.WriteLine("KSA...")
            j = 0
            kpos = 0
            For i = 0 To 255
                j = (j + CInt(S(i)) + CInt(key(kpos))) And &HFF
                kpos += 1
                If kpos >= keylen Then
                    kpos = 0
                End If
                Dim temp As Byte = S(i)
                S(i) = S(j)
                S(j) = temp
            Next

            Console.WriteLine("Skip output awal...")
            i = 0
            j = 0
            For k = 0 To skip - 1
                i = (i + 1) And &HFF
                j = (j + CInt(S(i))) And &HFF
                Dim temp As Byte = S(i)
                S(i) = S(j)
                S(j) = temp
            Next

            Console.WriteLine("Enkripsi/Dekripsi...")
            Dim pos As Integer = 0
            For k = 0 To datalen - 1
                i = (i + 1) And &HFF
                j = (j + CInt(S(i))) And &HFF
                Dim temp As Byte = S(i)
                S(i) = S(j)
                S(j) = temp
                data(pos) = CByte(data(pos) Xor S((CInt(S(i)) + CInt(S(j))) And &HFF))
                pos += 1
            Next

            Return 0
        End Function
        Public Function Rc4Skip(key As Byte(), keylen As Integer, skip As Integer, data As Byte(), datalen As Integer) As Integer
            Dim S(255) As Byte
            Dim i As Integer = 0
            Dim j As Integer = 0
            Dim k As Integer = 0
            Dim kpos As Integer = 0

            ' Inisialisasi S box
            For idx As Integer = 0 To 255
                S(idx) = CByte(idx And &HFF)
            Next

            ' Key Scheduling Algorithm (KSA)
            j = 0
            For i = 0 To 255
                j = (j + CInt(S(i)) + CInt(key(kpos))) And &HFF
                kpos += 1
                If kpos >= keylen Then kpos = 0

                ' Swap S(i) <-> S(j)
                Dim tmp As Byte = S(i)
                S(i) = S(j)
                S(j) = tmp
            Next

            ' Buang "skip" byte pertama
            i = 0
            j = 0
            For k = 0 To skip - 1
                i = (i + 1) And &HFF
                j = (j + CInt(S(i))) And &HFF

                ' Swap
                Dim tmp As Byte = S(i)
                S(i) = S(j)
                S(j) = tmp
            Next

            ' PRGA
            Dim pos As Integer = 0
            For k = 0 To datalen - 1
                i = (i + 1) And &HFF
                j = (j + CInt(S(i))) And &HFF

                ' Swap
                Dim tmp As Byte = S(i)
                S(i) = S(j)
                S(j) = tmp

                Dim rnd As Byte = S((CInt(S(i)) + CInt(S(j))) And &HFF)
                data(pos) = CByte((CInt(data(pos)) Xor CInt(rnd)) And &HFF)
                pos += 1
            Next

            Return 0
        End Function

        Private Sub S_SWAP(ByRef i As UInteger, ByRef j As UInteger, ByRef S() As Byte)
            Dim temp As Byte = S(i)
            S(i) = S(j)
            S(j) = temp
        End Sub
        Public Function Rc4SkipCall(key As Byte(), skip As Integer, data As Byte()) As Integer
            Return Rc4Skip(key, key.Length, 0, data, data.Length)
        End Function
        Public Function Rc4Skip0(key As Byte(), keylen As Integer, skip As Integer, data As Byte(), datalen As Integer) As Integer
            Dim S(255) As Byte
            Dim i As Integer, j As Integer, k As Integer
            Dim kpos As Integer = 0

            ' Initialize S-box
            For i = 0 To 255
                S(i) = CByte(i)
            Next

            ' Key-scheduling algorithm (KSA)
            j = 0
            For i = 0 To 255
                j = (j + S(i) + key(kpos)) And &HFF
                Dim temp As Byte = S(i)
                S(i) = S(j)
                S(j) = temp

                kpos += 1
                If kpos >= keylen Then
                    kpos = 0
                End If
            Next

            ' Skip keystream bytes
            i = 0
            j = 0
            For k = 0 To skip - 1
                i = (i + 1) And &HFF
                j = (j + S(i)) And &HFF
                Dim temp As Byte = S(i)
                S(i) = S(j)
                S(j) = temp
            Next

            ' Encrypt/decrypt data
            Dim pos As Integer = 0
            For k = 0 To datalen - 1
                i = (i + 1) And &HFF
                j = (j + S(i)) And &HFF

                Dim temp As Byte = S(i)
                S(i) = S(j)
                S(j) = temp

                Dim index As Integer = (S(i) + S(j)) And &HFF
                data(pos) = CByte(data(pos) Xor S(index))
                pos += 1
            Next
            Return 0
        End Function
    End Module
End Namespace
