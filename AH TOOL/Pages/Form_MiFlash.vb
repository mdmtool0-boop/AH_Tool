Imports System.IO
Imports System.Xml
Imports adblib.Fastbootlib
Imports AH_Tools.AH_Tools.advanced
Imports AH_Tools.AH_Tools.Mediatek
Imports AH_Tools.ColokToolUI
Imports AH_Tools.ColokToolUI.Xtra_Mod
Imports DevExpress.XtraEditors

Public Class Form_MiFlash
    Public DevicesName As String
    Private fastboot As New fastboot()
    Public Shared totalflash As Integer
    Public Sub Loadinglock()

    End Sub
    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        totalflash = 0
        Dim openFileDialog As New OpenFileDialog() With {
            .Title = "File",
            .InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.MyComputer),
            .FileName = "*.bat*",
            .Filter = "bat file |*.bat* ",
            .FilterIndex = 2,
            .RestoreDirectory = True
        }
        If openFileDialog.ShowDialog() = DialogResult.OK Then
            Txt_Fastboot.Text = IO.Path.Combine(New String() {IO.Path.GetDirectoryName(openFileDialog.FileName)})
            DataGridViewFastboot.Rows.Clear()
            Dim str As String = String.Concat(New String() {IO.File.ReadAllText(openFileDialog.FileName)})
            Dim product As String = str.Substring(str.LastIndexOf("^product: *") + 1)
            product = product.Replace("product: *", "").Replace("""", "").Replace(" || exit /B 1", "").Replace(" || echo Missmatching image and device", "").Replace(" || @echo error : Missmatching image and device && exit /B 1", "")
            Dim resultproduct As New TextBox
            resultproduct.Text = product
            Dim strs As List(Of String) = New List(Of String)()
            Dim lines As String() = resultproduct.Lines
            Dim num As Integer = 0
            While num < CInt(lines.Length)
                Dim textlines As String = lines(num)
                strs.Add(textlines)
                num = num + 1
            End While
            product = strs(0)
            DevicesName = product
            If str.Contains(")") Then
                str = str.Substring(str.LastIndexOf(")") + 1)
            End If
            Dim sizefille As String = ""
            Using stringReader As StringReader = New StringReader(str)
                While stringReader.Peek() <> -1
                    Dim str1 As String = stringReader.ReadLine()
                    Dim command As String = ""
                    Dim partition As String = ""
                    Dim filename As String = ""
                    Dim path As String = Txt_Fastboot.Text & "\images"
                    If str1.Contains("||") Then
                        Dim l As Integer
                        Dim p As Integer
                        l = str1.Length
                        p = str1.IndexOf("||") - 1
                        str1 = str1.Remove(p, l - p)
                        str1 = str1.Replace("fastboot %* ", "").Replace("%~dp0images\", "").Replace("%~dp0\images\", "").Replace("%~dp0images/", "").Replace("%~dp0/images/", "").Replace("pause", "").Replace("::", "").Replace("""", "")
                    Else
                        str1 = str1.Replace("fastboot %* ", "").Replace("%~dp0images\", "").Replace("%~dp0\images\", "").Replace("%~dp0images/", "").Replace("%~dp0/images/", "").Replace("pause", "").Replace("::", "").Replace("""", "")
                    End If

                    If str1 <> String.Empty Then
                        Dim strArrays As String() = str1.Split(" ".ToCharArray(), StringSplitOptions.RemoveEmptyEntries)
                        command = strArrays(0)
                        If command <> "getvar" AndAlso command <> "echo" Then
                            If strArrays.Length = 2 Then
                                partition = strArrays(1)
                                sizefille = ""
                            End If
                            If strArrays.Length = 3 Then
                                partition = strArrays(1)
                                filename = strArrays(2)
                                If IO.File.Exists(path + "\" + filename) Then
                                    Dim infos As New FileInfo(path + "\" + filename)
                                    sizefille = GetFileSize(infos.Length)
                                    path = infos.DirectoryName + "\" + filename
                                Else
                                    filename = ""
                                End If

                            End If
                            If filename = "" Then
                                sizefille = ""
                                path = ""
                            End If
                            totalflash += 1
                            DataGridViewFastboot.Invoke(New Action(Sub()
                                                                       DataGridViewFastboot.Rows.Add(True, partition, filename, sizefille, command, path)
                                                                   End Sub))
                        End If
                    End If
                End While
            End Using
        End If
    End Sub
    Private Sub VScrollBarDataview_Scroll(sender As Object, e As ScrollEventArgs) Handles VScrollBarDataview.Scroll
        DataGridViewFastboot.FirstDisplayedScrollingRowIndex = e.NewValue
    End Sub

    Private Sub DatalistView_RowsAdded(sender As Object, e As DataGridViewRowsAddedEventArgs) Handles DataGridViewFastboot.RowsAdded
        VScrollBarDataview.Visible = DataGridViewFastboot.Rows.Count > 15
        If DataGridViewFastboot.Rows.Count > 15 Then
            VScrollBarDataview.LargeChange = DataGridViewFastboot.Rows.Count - 15
            VScrollBarDataview.Maximum = DataGridViewFastboot.Rows.Count - 15 + VScrollBarDataview.LargeChange - 1
            DataGridViewFastboot.EndEdit()
        End If
    End Sub
    Private Sub DatalistView_Mousewheel(sender As Object, e As MouseEventArgs) Handles DataGridViewFastboot.MouseWheel
        If DataGridViewFastboot.Rows.Count > 15 Then
            If e.Delta > 0 AndAlso DataGridViewFastboot.FirstDisplayedScrollingRowIndex > 0 Then
                DataGridViewFastboot.FirstDisplayedScrollingRowIndex -= 1
            ElseIf e.Delta < 0 Then
                DataGridViewFastboot.FirstDisplayedScrollingRowIndex += 1
            End If
            VScrollBarDataview.Value = DataGridViewFastboot.FirstDisplayedScrollingRowIndex
            DataGridViewFastboot.EndEdit()
        End If
    End Sub

    Private Sub CkboxPartition_CheckedChanged(sender As Object, e As EventArgs) Handles CkboxPartition.CheckedChanged
        If Not all_woker.worker.IsBusy Then
            If DataGridViewFastboot.Rows.Count > 0 Then
                For Each item As DataGridViewRow In DataGridViewFastboot.Rows
                    For i As Integer = 0 To item.Cells.Count - 1
                        If CkboxPartition.Checked Then
                            If item.Cells(5).Value = "" Then
                                item.Cells(0).Value = False
                            Else
                                item.Cells(0).Value = True
                            End If
                        Else
                            item.Cells(0).Value = False
                        End If
                    Next i
                Next item
            Else
                CkboxPartition.Checked = False
            End If
        End If
    End Sub

    Private Sub SimpleButton1_Click(sender As Object, e As EventArgs) Handles SimpleButton1.Click
        If all_woker.worker.IsBusy Then
            Return
        End If
        totalflash = 0
        FastbootCommand.Flash_batfile.Clear()
        FastbootCommand.Stringxml = String.Empty
        For Each item As DataGridViewRow In DataGridViewFastboot.Rows
            Dim CheckBoxCell As DataGridViewCheckBoxCell = TryCast(item.Cells(0), DataGridViewCheckBoxCell)
            If CBool(CheckBoxCell.Value) = True Then
                totalflash += 1
                FastbootCommand.Flash_batfile.Add(New FastbootCommand.flash_all_bat(item.Cells(DataGridViewFastboot.Columns(1).Index).Value.ToString(), item.Cells(DataGridViewFastboot.Columns(2).Index).Value.ToString(), item.Cells(DataGridViewFastboot.Columns(4).Index).Value.ToString(), item.Cells(DataGridViewFastboot.Columns(5).Index).Value.ToString()))
            End If
        Next

        If FastbootCommand.Flash_batfile.Count <= 0 Then
            XtraMessageBox.Show("Not Item Partition Select !!!", Main.namesoftware, MessageBoxButtons.OK, MessageBoxIcon.Question)
            Return
        End If
        mediaset.mode = mode.flash
        mediaset.cmd = flashmode.flashfirware
        RichTextBox1.Clear()
        MiFlash.RunWorkerAsync()
        MiFlash.Dispose()
    End Sub

    Private Sub MiFlash_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles MiFlash.DoWork
        Main.Watch.Reset()
        Main.Watch.Start()
        all_woker.thread(MiFlash, e)
        RichLogs("Checking Connection...", Color.White)
        Dim product As String = String.Empty
        Dim slot As String = String.Empty
        Dim token As String = String.Empty
        Try
            If innet.ping Then
                RichLogs($"OK", Color.GreenYellow, True, True)
                RichLogs("Checking Server...", Color.White)
                If User_Login.Check_Server(User_Reg.Login.UserName, User_Reg.Login.Password) Then
                    RichLogs($"OK", Color.GreenYellow, True, True)
                    RichLog.RichLogs(" ⦁ Username : ", Color.White)
                    RichLog.RichLogs($"{User_Reg.Login.UserName}", Color.DeepSkyBlue, True, True)
                    RichLog.RichLogs(" ⦁ Credit : ", Color.White)
                    RichLog.RichLogs($"{User_Reg.Login.Credit}", Color.DeepSkyBlue, True, True)
                    RichLog.RichLogs(" ⦁ Selected model : ", Color.White)
                    RichLog.RichLogs($"{User_List.Devices} - {User_List.Model}", Color.DeepSkyBlue, True, True)
                    RichLog.RichLogs(" ⦁ Operation : ", Color.White)
                    RichLog.RichLogs("Flashing", Color.DeepSkyBlue, True, True)
                    ProcessLog("Waiting Fastboot Devices...")
                    RichLogs("Waiting Fastboot Devices... ", Color.White)
                    If fastboot.IsOpen(60, all_woker.worker) Then
                        RichLogs($"OK", Color.GreenYellow, True, True)
                        RichLogs(" ⦁ SN : ", Color.White)
                        RichLogs($"{fastboot.SerialNumber}", Color.DeepSkyBlue, True, True)
                        RichLogs(" ⦁ Manufacturer : ", Color.White)
                        RichLogs($"{fastboot.Manufacturer}", Color.DeepSkyBlue, True, True)
                        Dim deviceinfo As List(Of fastboot.deviceinfo) = fastboot.getdevicesinfo(fastboot.getmitoken)
                        If deviceinfo IsNot Nothing AndAlso deviceinfo.Count > 3 Then
                            For Each devices As fastboot.deviceinfo In deviceinfo
                                If devices.Info = "product name:" Then
                                    product = devices.Found
                                ElseIf devices.Info = "active slot:" Then
                                    slot = devices.Found
                                ElseIf devices.Info = "token:" Then
                                    token = devices.Found
                                End If
                                RichLogs($" ⦁ {devices.Info.ToUpper.Replace(":", " : ")}", Color.White)
                                RichLogs($"{devices.Found.ToUpper}", Color.DeepSkyBlue, True, True)
                            Next devices
                        End If
                        FastbootCommand.Stringxml += "<?xml version=""1.0"" ?>" & vbCrLf
                        FastbootCommand.Stringxml += "<data>" & vbCrLf
                        For Each flash_all As FastbootCommand.flash_all_bat In FastbootCommand.Flash_batfile
                            FastbootCommand.Stringxml += String.Concat(New String() {"<program partition=""", flash_all.Partition, """ ", "filename=""", flash_all.Image, """ ", "command=""", flash_all.Command, """ ", "filepath=""", flash_all.Imagefilepath, """/>" & vbCrLf})
                        Next
                        FastbootCommand.Stringxml += "</data>"
                        Console.WriteLine(FastbootCommand.Stringxml)
                        Flash_Allbat(fastboot, FastbootCommand.Stringxml, CBool(Disableverity.Checked))
                        If Not MiFlash.CancellationPending Then
                            If ChecxReboot.Checked Then
                                ProcessLog("Rebooting Devices...")
                                RichLogs("Reboting device... ", Color.White)
                                fastboot.Fastbootcmd($"reboot")
                                RichLogs("OK", Color.GreenYellow, True, True)
                            End If
                        End If
                    Else
                        If all_woker.worker.CancellationPending Then
                            RichLogs($"Failed", Color.Red, True, True)
                            RichLogs($"Info : User Canceled!", Color.Red, True, True)
                        Else
                            RichLogs($"Failed", Color.Red, True, True)
                            RichLogs($"Info : Device Not Found!", Color.Red, True, True)
                        End If
                    End If
                    fastboot.Disconnect()
                End If
            Else
                RichLogs($"Failed", Color.Red, True, True)
                RichLogs($"Info : Internet Is Low!", Color.Red, True, True)
            End If
        Catch ex As Exception
            RichLogs($"Failed", Color.Red, True, True)
            RichLogs($"Info : {ex.Message}", Color.Red, True, True)
        End Try
    End Sub
    Public Class FastbootCommand
        Public Shared Property Action As String
        Public Shared Property Stringxml As String
        Public Shared Property UpdateApp As String

        Public Shared Flash_batfile As List(Of flash_all_bat) = New List(Of flash_all_bat)()

        Public Class flash_all_bat
            Public Property Partition As String
            Public Property Image As String
            Public Property Command As String
            Public Property Imagefilepath As String
            Public Sub New(Partition As String, Image As String, Command As String, Imagefilepath As String)
                Me.Partition = Partition
                Me.Image = Image
                Me.Command = Command
                Me.Imagefilepath = Imagefilepath
            End Sub
        End Class
    End Class
    Public Shared Sub Flash_Allbat(fb As fastboot, xml As String, Optional vbmeta As Boolean = False)
        Dim index = 0
        Dim tot = totalflash
        Dim xmlTextReader As XmlTextReader = New XmlTextReader(New StringReader(xml))
        While xmlTextReader.Read()
            If xmlTextReader.NodeType = XmlNodeType.Element AndAlso Equals(xmlTextReader.Name, "program") Then
                Dim partitions = xmlTextReader.GetAttribute("partition")
                Dim filename = xmlTextReader.GetAttribute("filename")
                Dim command = xmlTextReader.GetAttribute("command")
                Dim filepath = xmlTextReader.GetAttribute("filepath")
                If all_woker.worker.CancellationPending Then
                    Exit While
                End If
                If Equals(command, "flash") Then
                    If File.Exists(filepath) Then
                        index += 1
                        ProcessBar1(index, tot)
                        RichLogs(" Sending ", Color.White, False, False)
                        RichLogs(filename, Color.DeepSkyBlue, True, False)
                        RichLogs(" [" & GetFileSize(New FileInfo(filepath).Length).ToString().ToString() & "]", Color.Silver, True, False)
                        RichLogs("...", Color.White, False, False)
                        ProcessLog("Sending " & partitions & "...")
                        If vbmeta Then
                            If partitions.Contains("vbmeta") Or partitions.Contains("vbmeta_") Then
                                If fb.ReturnFlash(fb.SerialNumber, String.Concat(New String() {" ", "--disable-verity", " ", "--disable-verification", " ", command}), partitions, filepath) Then
                                    RichLogs("OK", Color.GreenYellow, True, True)
                                Else
                                    RichLogs($"Failed", Color.Red, True, True)
                                End If
                            Else
                                If fb.ReturnFlash(fb.SerialNumber, command, partitions, filepath) Then
                                    RichLogs("OK", Color.GreenYellow, True, True)
                                Else
                                    RichLogs($"Failed", Color.Red, True, True)
                                End If
                            End If
                        Else
                            If fb.ReturnFlash(fb.SerialNumber, command, partitions, filepath) Then
                                RichLogs("OK", Color.GreenYellow, True, True)
                            Else
                                RichLogs($"Failed", Color.Red, True, True)
                            End If
                        End If
                    End If
                ElseIf Equals(command, "erase") Then
                    index += 1
                    ProcessBar1(index, tot)
                    RichLogs(" Erasing ", Color.White, False, False)
                    RichLogs(partitions, Color.DeepSkyBlue, True)
                    RichLogs("...", Color.White, False, False)
                    ProcessLog("Erasing " & partitions & "...")
                    If fb.ReturnFlash(fb.SerialNumber, command, partitions, "", False, "") Then
                        RichLogs("OK", Color.GreenYellow, True, True)
                    Else
                        RichLogs($"Failed", Color.Red, True, True)
                    End If
                ElseIf Equals(command, "oem") Then
                    index += 1
                    ProcessBar1(index, tot)
                    RichLogs(" Sending ", Color.White, False, False)
                    RichLogs(partitions, Color.DeepSkyBlue, True)
                    RichLogs("...", Color.White, False, False)
                    ProcessLog("Sending " & partitions & "...")
                    If fb.ReturnFlash(fb.SerialNumber, command, partitions, "", False, "") Then
                        RichLogs("OK", Color.GreenYellow, True, True)
                    Else
                        RichLogs($"Failed", Color.Red, True, True)
                    End If
                End If
            End If
        End While
    End Sub
End Class
