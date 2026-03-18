

Imports System.ComponentModel
Imports System.Text
Imports DevExpress.XtraEditors

Namespace ColokToolUI
    Public Module ProgresBar_UI
        Public ProcessBars1 As ProgressBarControl = New ProgressBarControl
        Public Sub ProcessBar1(ByVal Process As Long, ByVal total As Long)
            ProcessBars1.Invoke(CType(Sub() ProcessBars1.EditValue = Process * 100 / total, Action))
        End Sub
        Public Sub ProcessBar1(ByVal Process As Integer)
            Dim val As Integer = Process
            If val > 100 Then
                val = 100
            End If
            ProcessBars1.Invoke(CType(Sub() ProcessBars1.EditValue = val, Action))
        End Sub

    End Module

    Public Module RichLog
        Public RichTextBox1 As New RichTextBox()
        Public Sub RichLogs(ByVal msg As String, ByVal colour As Color, Optional ByVal isBold As Boolean = False, Optional ByVal NextLine As Boolean = False)
            RichTextBox1.Invoke(
            Sub()
                RichTextBox1.SelectionStart = RichTextBox1.Text.Length
                Dim selectionColor As Color = RichTextBox1.SelectionColor
                RichTextBox1.SelectionColor = colour
                If isBold Then
                    RichTextBox1.ScrollToCaret()
                    RichTextBox1.SelectionFont = New Font(RichTextBox1.Font, FontStyle.Bold)
                    RichTextBox1.ScrollToCaret()
                End If
                RichTextBox1.AppendText(msg)
                RichTextBox1.SelectionColor = selectionColor
                RichTextBox1.SelectionFont = New Font(RichTextBox1.Font, FontStyle.Regular)
                If NextLine Then
                    RichTextBox1.ScrollToCaret()
                    If RichTextBox1.TextLength > 0 Then
                        RichTextBox1.AppendText(vbCrLf)
                    End If
                    RichTextBox1.ScrollToCaret()
                End If
            End Sub)
        End Sub
        Public Sub RichLink(msg As String, colour As Color)
            RichTextBox1.Invoke(
            Sub()
                RichTextBox1.SelectionStart = RichTextBox1.Text.Length
                RichTextBox1.SelectionColor = colour
                RichTextBox1.SelectionFont = New Font(RichTextBox1.Font, FontStyle.Bold Or FontStyle.Underline)
                RichTextBox1.AppendText(msg)
                RichTextBox1.AppendText(vbCrLf)
            End Sub)
        End Sub

    End Module
    Module Xtra_Mod
        Public controls As Control.ControlCollection
        Public Sub ProcessLog(ByVal Process As String)
            Main.SharedUI.IM1.Invoke(CType(Sub() Main.SharedUI.IM1.Text = Process, Action))
        End Sub
        Public Sub Delay(dblSecs As Double)
            DateTime.Now.AddSeconds(0.000011574074074074073)
            Dim t As DateTime = DateTime.Now.AddSeconds(0.000011574074074074073).AddSeconds(dblSecs)
            Do While DateTime.Compare(DateTime.Now, t) <= 0
                Application.DoEvents()
            Loop
        End Sub
        Public Function FileOPPOMTK(ByVal input As String) As Boolean
            If input = "nvdata" Then
                Return True
            ElseIf input = "nvram" Then
                Return True
            ElseIf input = "nvdata_a" Then
                Return True
            ElseIf input = "nvram_a" Then
                Return True
            ElseIf input = "seccfg" Then
                Return True
            ElseIf input = "md1img" Then
                Return True
            ElseIf input = "md1img_a" Then
                Return True
            ElseIf input = "preloader" Then
                Return True
            End If
            Return False
        End Function
        Public Sub Elapseddone(Watch As Stopwatch)
            Dim elapsed = Watch.Elapsed
            Dim str1 = String.Format("{00}", elapsed.Minutes)
            Dim str2 = String.Format("{00}", elapsed.Seconds)
            Dim data = String.Empty
            If str1 = 0 Then
                RichLogs("", Color.White, False, True)
                RichLogs("⫘⫘⫘⫘⫘⫘⫘⫘⫘⫘⫘⫘⫘⫘⫘⫘⫘⫘⫘⫘⫘⫘⫘⫘", Color.White, True, True)
                RichLogs(Main.namesoftware & " ", Color.White, True, False)
                RichLogs(Main.versonn, Color.White, True, True)
                data = "Elapsed Time : " & str2 & " Seconds"
                RichLogs(data, Color.White, True, True)
            Else
                RichLogs("", Color.White, False, True)
                RichLogs("⫘⫘⫘⫘⫘⫘⫘⫘⫘⫘⫘⫘⫘⫘⫘⫘⫘⫘⫘⫘⫘⫘⫘⫘", Color.White, True, True)
                RichLogs("", Color.White, False, True)
                RichLogs(Main.namesoftware & " ", Color.White, True, False)
                RichLogs(Main.versonn, Color.White, True, True)
                data = "Elapsed Time : " & str1 & "." & str2 & " Minutes"
                RichLogs(data, Color.White, False, True)
            End If
            ProcessBar1(100, 100)
            ProcessLog("")
        End Sub
        Public Class kill
            Public Shared Sub KillBy_Name(ByVal text As String)
                Dim processes() As Process = Process.GetProcesses()
                For Each process As Process In processes
                    If process.ProcessName.ToLower().Contains(text.ToLower()) Then
                        Try
                            process.Kill()
                        Catch
                        End Try
                        process.WaitForExit()
                    End If
                Next process
            End Sub
        End Class
        Public Class all_woker
            Public Shared e As DoWorkEventArgs
            Public Shared worker As BackgroundWorker
            Public Shared Sub thread(ByVal worker As BackgroundWorker, ByVal e As DoWorkEventArgs)
                all_woker.worker = worker
                all_woker.e = e
            End Sub
            Public Shared Function canceled() As Boolean
                worker.CancelAsync()
                e.Cancel = True
                Return e.Cancel
            End Function
        End Class
        Public Function Passhex(ByVal input As String) As String
            Dim len = input.Length
            If len = 8 Then
                Return "0x" + input
            ElseIf len = 7 Then
                Return "0x0" + input
            ElseIf len = 6 Then
                Return "0x00" + input
            ElseIf len = 5 Then
                Return "0x000" + input
            ElseIf len = 4 Then
                Return "0x0000" + input
            ElseIf len = 3 Then
                Return "0x00000" + input
            ElseIf len = 2 Then
                Return "0x000000" + input
            ElseIf len = 1 Then
                Return "0x0000000" + input
            Else
                Return "0x" + input
            End If
            Return input
        End Function
        Public DoubleBytes As Double
        Public Function GetFileSize(TheSize As Long) As String
            Dim str As String = "0KB"
            Try
                Dim num As Long = TheSize
                If num >= 1099511627776L Then
                    DoubleBytes = TheSize / 1099511627776
                    str = String.Concat(FormatNumber(DoubleBytes, 0, TriState.UseDefault), " TiB")
                ElseIf num >= 1073741824L AndAlso num <= 1099511627775L Then
                    DoubleBytes = TheSize / 1073741824
                    str = String.Concat(FormatNumber(DoubleBytes, 0, TriState.UseDefault), " GiB")
                ElseIf num >= 1048576L AndAlso num <= 1073741823L Then
                    DoubleBytes = TheSize / 1048576
                    str = String.Concat(FormatNumber(DoubleBytes, 0, TriState.UseDefault), " MiB")
                ElseIf num >= 1024L AndAlso num <= 1048575L Then
                    DoubleBytes = TheSize / 1024
                    str = String.Concat(FormatNumber(DoubleBytes, 0, TriState.UseDefault), " KiB")
                ElseIf num < 0L OrElse num > 1023L Then
                    str = ""
                Else
                    DoubleBytes = TheSize
                    str = String.Concat(FormatNumber(DoubleBytes, 0, TriState.UseDefault), " bytes")
                End If
            Catch exception As Exception
                Console.WriteLine(exception)
            End Try
            Return str
        End Function
        Public Function GetFileSize3(TheSize As Long) As String
            Dim str As String = "0 bytes"
            Try
                DoubleBytes = TheSize
                str = String.Concat(FormatNumber(DoubleBytes, 0, TriState.UseDefault), " bytes")
            Catch exception As Exception
                Console.WriteLine(exception)
            End Try
            Return str
        End Function
        Public Function GetFileSize2(TheSize As Long) As String
            Dim str As String = "0KB"
            Try
                Dim num As Long = TheSize
                If num >= 1099511627776L Then
                    DoubleBytes = TheSize / 1099511627776
                    str = String.Concat(FormatNumber(DoubleBytes, 2, TriState.UseDefault, TriState.UseDefault, TriState.UseDefault), " TiB")
                ElseIf num >= 1073741824L AndAlso num <= 1099511627775L Then
                    DoubleBytes = TheSize / 1073741824
                    str = String.Concat(FormatNumber(DoubleBytes, 2, TriState.UseDefault, TriState.UseDefault, TriState.UseDefault), " GiB")
                ElseIf num >= 1048576L AndAlso num <= 1073741823L Then
                    DoubleBytes = TheSize / 1048576
                    str = String.Concat(FormatNumber(DoubleBytes, 2, TriState.UseDefault, TriState.UseDefault, TriState.UseDefault), " MiB")
                ElseIf num >= 1024L AndAlso num <= 1048575L Then
                    DoubleBytes = TheSize / 1024
                    str = String.Concat(FormatNumber(DoubleBytes, 2, TriState.UseDefault, TriState.UseDefault, TriState.UseDefault), " KiB")
                ElseIf num < 0L OrElse num > 1023L Then
                    str = ""
                Else
                    DoubleBytes = TheSize
                    str = String.Concat(FormatNumber(DoubleBytes, 2, TriState.UseDefault, TriState.UseDefault, TriState.UseDefault), " bytes")
                End If
            Catch exception As Exception
                Console.WriteLine(exception)
            End Try
            Return str
        End Function
        Public Function BytesToHextring(input() As Byte) As String
            Return BitConverter.ToString(input).Replace("-", "").ToLower
        End Function
        Public Function ByteArrayToString(ByVal ByteArray As Byte()) As String
            Return Encoding.Unicode.GetString(ByteArray)
        End Function
        Public Function StringToByteArray(ByVal text As String) As Byte()
            Return Encoding.Unicode.GetBytes(text)
        End Function
        Public Function HexStringToBytes(ByVal s As String) As Byte()
            Try
                s = s.Replace(" "c, "")
                Dim nBytes As Integer = s.Length \ 2
                Dim a(nBytes - 1) As Byte

                For i As Integer = 0 To nBytes - 1
                    a(i) = Convert.ToByte(s.Substring(i * 2, 2), 16)
                Next
                Return a
            Catch ex As Exception
                MsgBox(ex.ToString)
            End Try
            Return New Byte() {}
        End Function
        Public Function BytesToHexString(ByVal byteInput() As Byte) As String
            Return BitConverter.ToString(byteInput).Replace("-", Nothing)
        End Function
        Public Function HexToDec(ByVal hexstring As String) As String
            If hexstring = "none" Then
                hexstring = "0"
            End If
            Return CLng("&H" & hexstring.Replace(" ", "").Replace("&H", "")).ToString
        End Function
    End Module
End Namespace