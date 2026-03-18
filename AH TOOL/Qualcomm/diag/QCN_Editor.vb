Imports System.Globalization
Imports System.IO
Imports System.Text
Imports System.Threading
Imports DevExpress.XtraEditors
Imports AH_Tools.ColokToolUI
Imports AH_Tools.AH_Tools.Qmslphone

Public Class QCN_Editor
    Public Qcn As String = String.Empty
    Public imei1 As String = String.Empty
    Public imei2 As String = String.Empty
    Public extra1 As String = String.Empty
    Public extra2 As String = String.Empty
    Public Sub New()
        cmdex = New RichTextBox
    End Sub
    Public Function IMEI_fixing(IMEIinput As String, IMEIinput2 As String) As String

        Dim imei = IMEIinput
        Dim firstChar = Convert.ToChar(imei.Substring(0, 1))  ' 08 8A 36 01 02 34 38 03 87 --> 863102043833078
        Dim nextChar = imei.Substring(2)

        Dim separate As Char() = nextChar.ToCharArray()

        Dim MyList As ArrayList = New ArrayList()

        MyList.Add(firstChar)
        MyList.Add(separate(1))
        MyList.Add(separate(0))
        MyList.Add(separate(3))
        MyList.Add(separate(2))
        MyList.Add(separate(5))
        MyList.Add(separate(4))
        MyList.Add(separate(7))
        MyList.Add(separate(6))
        MyList.Add(separate(9))
        MyList.Add(separate(8))
        MyList.Add(separate(11))
        MyList.Add(separate(10))
        MyList.Add(separate(13))
        MyList.Add(separate(12))

        Dim sb As StringBuilder = New StringBuilder()
        If MyList.Count = 15 Then
            For i = 0 To 14
                sb.Append(MyList(i))
            Next
        End If

        Return Assign(IMEIinput2, sb.ToString())

    End Function
    Private Shared Function Assign(Of T)(ByRef target As T, value As T) As T
        target = value
        Return value
    End Function
    Public Sub DualSimReg(save As String, Optional write As Boolean = False)
        If write Then
            RichLogs(" ⦁ IMEI 1 : ", Color.White, False, False)
            RichLogs(ImeiDotnet.IMEI1, Color.DeepSkyBlue, True, True)
            RichLogs(" ⦁ IMEI 2 : ", Color.White, False, False)
            RichLogs(ImeiDotnet.IMEI2, Color.DeepSkyBlue, True, True)
            RichLogs("Generating QCN for Dual SIM...", Color.White, False, False)
        End If
        Dim strArray1 = IMEIreverse(ImeiDotnet.IMEI1)
        Dim strArray2 = IMEIreverse(ImeiDotnet.IMEI2)
        Dim binaryReader As BinaryReader = New BinaryReader(File.Open(Qcn, FileMode.Open), Encoding.ASCII)
        Dim binaryWriter As BinaryWriter = New BinaryWriter(File.Open(save, FileMode.Create), Encoding.ASCII)
        Dim num1 As Long = Integer.Parse(imei2) ' pointer imei1
        Dim num2 As Long = Integer.Parse(imei1) ' pointer imei2
        Dim num3 = binaryReader.BaseStream.Length ' pointer last this file
        Try
            Do
                Dim num4 As Byte = binaryReader.ReadByte()
                binaryWriter.Write(num4)
                If binaryReader.BaseStream.Position = num1 Then
                    Dim index = 0
                    While index < strArray1.Length
                        binaryWriter.Write(Byte.Parse(strArray1(index), NumberStyles.AllowHexSpecifier))
                        Interlocked.Increment(index)
                    End While
                    binaryReader.BaseStream.Position = binaryReader.BaseStream.Position + strArray1.Length
                ElseIf binaryReader.BaseStream.Position = num2 Then
                    Dim index1 = 0

                    While index1 < strArray2.Length
                        binaryWriter.Write(Byte.Parse(strArray2(index1), NumberStyles.AllowHexSpecifier))
                        Interlocked.Increment(index1)
                    End While
                    binaryReader.BaseStream.Position = binaryReader.BaseStream.Position + strArray2.Length
                End If
            Loop While binaryReader.BaseStream.Position <> num3
        Catch ex As EndOfStreamException
            If write Then
                RichLogs("Failed", Color.Red, True, True)
                RichLogs(ex.Message, Color.Red, True, True)
            Else
                XtraMessageBox.Show(ex.Message, "Error !", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End If
        Catch ex As ArgumentException
            If write Then
                RichLogs("Failed", Color.Red, True, True)
                RichLogs(ex.Message, Color.Red, True, True)
            Else
                XtraMessageBox.Show(ex.Message, "Error !", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End If
        Finally
            binaryReader.Close()
            binaryReader.Dispose()
            binaryWriter.Close()
            binaryWriter.Dispose()
            If write Then
                RichLogs("OK", Color.GreenYellow, True, True)
            Else
                XtraMessageBox.Show("Completed Successfully !", "Successful...", MessageBoxButtons.OK, MessageBoxIcon.Asterisk)
            End If
        End Try
    End Sub

    Public Sub SingleSimReg(save As String, Optional write As Boolean = False)
        If write Then
            RichLogs(" ⦁ IMEI 1 : ", Color.White, False, False)
            RichLogs(ImeiDotnet.IMEI1, Color.DeepSkyBlue, True, True)
            RichLogs("Generating QCN for Single SIM...", Color.White, False, False)
        End If
        Dim strArray1 = IMEIreverse(ImeiDotnet.IMEI1)
        Dim strArray2 = New String(14) {}
        For i = 0 To 14
            strArray2(i) = "00"
        Next
        Dim binaryReader As BinaryReader = New BinaryReader(File.Open(Qcn, FileMode.Open), Encoding.ASCII)
        Dim binaryWriter As BinaryWriter = New BinaryWriter(File.Open(save, FileMode.Create), Encoding.ASCII)
        Dim num1 As Long = Integer.Parse(imei2) ' pointer imei1
        Dim num2 As Long = Integer.Parse(imei1) ' pointer imei2
        Dim num3 = binaryReader.BaseStream.Length ' pointer last this file
        Try
            Do
                Dim num4 As Byte = binaryReader.ReadByte()
                binaryWriter.Write(num4)
                If binaryReader.BaseStream.Position = num1 Then
                    Dim index = 0
                    While index < strArray1.Length
                        binaryWriter.Write(Byte.Parse(strArray1(index), NumberStyles.AllowHexSpecifier))
                        Interlocked.Increment(index)
                    End While
                    binaryReader.BaseStream.Position = binaryReader.BaseStream.Position + strArray1.Length
                ElseIf binaryReader.BaseStream.Position = num2 Then
                    Dim index1 = 0

                    While index1 < strArray2.Length
                        binaryWriter.Write(Byte.Parse(strArray2(index1), NumberStyles.AllowHexSpecifier))
                        Interlocked.Increment(index1)
                    End While
                    binaryReader.BaseStream.Position = binaryReader.BaseStream.Position + strArray2.Length
                End If
            Loop While binaryReader.BaseStream.Position <> num3
        Catch ex As EndOfStreamException
            If write Then
                RichLogs("Failed", Color.Red, True, True)
                RichLogs(ex.Message, Color.Red, True, True)
            Else
                XtraMessageBox.Show(ex.Message, "Error !", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End If
        Catch ex As ArgumentException
            If write Then
                RichLogs("Failed", Color.Red, True, True)
                RichLogs(ex.Message, Color.Red, True, True)
            Else
                XtraMessageBox.Show(ex.Message, "Error !", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End If
        Finally
            binaryReader.Close()
            binaryReader.Dispose()
            binaryWriter.Close()
            binaryWriter.Dispose()
            If write Then
                RichLogs("OK", Color.GreenYellow, True, True)
            Else
                XtraMessageBox.Show("Completed Successfully !", "Successful...", MessageBoxButtons.OK, MessageBoxIcon.Asterisk)
            End If
        End Try
    End Sub
    Public Sub Sim2Only(save As String, Optional write As Boolean = False)
        If write Then
            RichLogs(" ⦁ IMEI 2 : ", Color.White, False, False)
            RichLogs(ImeiDotnet.IMEI2, Color.DeepSkyBlue, True, True)
            RichLogs("Generating QCN for SIM 2 Only...", Color.White, False, False)
        End If
        Dim strArray1 = New String(14) {}
        Dim strArray2 = IMEIreverse(ImeiDotnet.IMEI2)
        For i = 0 To 14
            strArray1(i) = "00"
        Next
        Dim binaryReader As BinaryReader = New BinaryReader(File.Open(Qcn, FileMode.Open), Encoding.ASCII)
        Dim binaryWriter As BinaryWriter = New BinaryWriter(File.Open(save, FileMode.Create), Encoding.ASCII)
        Dim num1 As Long = Integer.Parse(imei2) ' pointer imei1
        Dim num2 = CLng(Integer.Parse(imei1)) - 7 ' pointer imei2
        Dim num3 = binaryReader.BaseStream.Length ' pointer last this file
        Try
            Do
                Dim num4 As Byte = binaryReader.ReadByte()
                binaryWriter.Write(num4)
                If binaryReader.BaseStream.Position = num1 Then
                    Dim index = 0
                    While index < strArray1.Length
                        binaryWriter.Write(Byte.Parse(strArray1(index), NumberStyles.AllowHexSpecifier))
                        Threading.Interlocked.Increment(index)
                    End While
                    binaryReader.BaseStream.Position = binaryReader.BaseStream.Position + strArray1.Length
                ElseIf binaryReader.BaseStream.Position = num2 Then
                    Dim index1 = 0
                    While index1 < strArray2.Length
                        binaryWriter.Write(Byte.Parse(strArray2(index1), NumberStyles.AllowHexSpecifier))
                        Interlocked.Increment(index1)
                    End While
                    binaryReader.BaseStream.Position = binaryReader.BaseStream.Position + strArray2.Length
                End If
            Loop While binaryReader.BaseStream.Position <> num3
        Catch ex As EndOfStreamException
            If write Then
                RichLogs("Failed", Color.Red, True, True)
                RichLogs(ex.Message, Color.Red, True, True)
            Else
                XtraMessageBox.Show(ex.Message, "Error !", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End If
        Catch ex As ArgumentException
            If write Then
                RichLogs("Failed", Color.Red, True, True)
                RichLogs(ex.Message, Color.Red, True, True)
            Else
                XtraMessageBox.Show(ex.Message, "Error !", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End If
        Finally
            binaryReader.Close()
            binaryReader.Dispose()
            binaryWriter.Close()
            binaryWriter.Dispose()
            If write Then
                RichLogs("OK", Color.GreenYellow, True, True)
            Else
                XtraMessageBox.Show("Completed Successfully !", "Successful...", MessageBoxButtons.OK, MessageBoxIcon.Asterisk)
            End If
        End Try
    End Sub

    Public Function IMEIreverse(text As String) As String()
        Dim charArray As Char() = text.ToCharArray()
        Array.Reverse(CType(charArray, Array))
        Dim str As String = New String(charArray) & "A"
        Dim strArray = New String(7) {}
        Dim num = str.Length
        Dim index = 0
        If num <> 0 Then
            Do
                Dim startIndex = num - 2
                strArray(index) = str.Substring(startIndex, 2)
                num = startIndex
                Interlocked.Increment(index)
            Loop While num <> 0
        End If
        Return strArray
    End Function
    Public cmdex As RichTextBox
    Public Sub QCNread(SourceQCN As String)
        Dim fs As FileStream = New FileStream(SourceQCN, FileMode.Open, FileAccess.Read)
        Try
            Dim bytes = File.ReadAllBytes(SourceQCN)
            fs.Read(bytes, 0, Convert.ToInt32(fs.Length))
            Dim hex = BitConverter.ToString(bytes)
            Dim cizgilibyte As String() = hex.Split(New Char() {"-"c}).ToArray()
            Dim cizgikaldir = String.Join("", cizgilibyte)
            cmdex.Text = cizgikaldir
            Dim sayac = 0
            Dim sayac2 = 0
            Dim bulunan_deger = 0
            Dim MyList As ArrayList = New ArrayList()
            Dim MyList2 As ArrayList = New ArrayList()
            For i = 0 To 1
                bulunan_deger = cmdex.Text.IndexOf("01002602000008", sayac)
                MyList.Add(cmdex.Text.Substring(bulunan_deger + 14, 16))
                sayac = bulunan_deger + 30
                sayac2 = sayac - 16
                MyList2.Add(sayac2 / 2)
            Next
            extra1 = MyList(0).ToString()
            extra2 = MyList(1).ToString()
            imei1 = MyList2(0).ToString() 'imei1 pointer
            imei2 = MyList2(1).ToString() 'imei2 pointer
            Console.WriteLine(extra1)
            Console.WriteLine(extra2)
            Console.WriteLine(imei1)
            Console.WriteLine(imei2)
        Catch ex As EndOfStreamException
            XtraMessageBox.Show(ex.Message, "Error !", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Catch ex As ArgumentException
            XtraMessageBox.Show(ex.Message, "Error !", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            fs.Close()
            fs.Dispose()
        End Try
    End Sub
    Private Shared Function IMEInumberCheck(n As Integer) As Integer
        Dim a = 0
        While n > 0
            a = a + n Mod 10
            n = n / 10
        End While
        Return a
    End Function

    Private Shared Function IMEIControl(n As Long) As Boolean
        Dim s As String = n.ToString()
        Dim len = s.Length
        If len <> 15 Then
            Return False
        End If
        Dim sum = 0
        For i = len To 1 Step -1
            Dim d As Integer = n Mod 10
            If i Mod 2 = 0 Then d = 2 * d
            sum += IMEInumberCheck(d)
            n = n / 10
        Next
        Return sum Mod 10 = 0
    End Function
End Class
