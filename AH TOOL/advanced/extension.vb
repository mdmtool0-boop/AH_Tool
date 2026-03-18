Imports System.Globalization
Imports System.IO
Imports System.Security.Cryptography
Imports System.Text
Imports System.Web
Imports adblib

Namespace AH_Tools
    Friend Module extension
        <System.Runtime.CompilerServices.Extension>
        Public Function Addlastminute(ByVal datetime As DateTime, ByVal minut As Integer) As DateTime
            'Return register.servertime.AddMinutes(minut)
        End Function
        Public Function getuuid(Optional ByVal input() As Byte = Nothing) As String
            Try
                Return Environment.MachineName.ToUpper().Substring(8)
            Catch
                Return String.Empty
            End Try
        End Function
        <System.Runtime.CompilerServices.Extension>
        Public Function revdword(ByVal value As Integer) As Integer
            Return BitConverter.ToInt32(BitConverter.GetBytes(value).Reverse().ToArray(), 0)
        End Function
        <System.Runtime.CompilerServices.Extension>
        Public Function status(ByVal temp() As Byte) As Integer
            Try
                Return Convert.ToInt32(temp.BytesToString(), 16)
            Catch
                Return -1
            End Try
        End Function

        <System.Runtime.CompilerServices.Extension>
        Public Function Hex(ByVal value As String) As Long
            Return Long.Parse(value.ToLower().Replace("0x", String.Empty), NumberStyles.HexNumber)
        End Function
        <System.Runtime.CompilerServices.Extension>
        Public Function UrlEncode(ByVal input As String) As String
            Return HttpUtility.UrlEncode(input)
        End Function
        <System.Runtime.CompilerServices.Extension>
        Public Sub Invoke(ByVal control As Control, ByVal action As Action)
            Try
                If control.InvokeRequired Then
                    control.Invoke(New MethodInvoker(AddressOf action.Invoke), Nothing)
                Else
                    action()
                End If
            Catch err As Exception
                Console.WriteLine($"error: {err}")
            End Try
        End Sub
        <System.Runtime.CompilerServices.Extension>
        Public Function GetString(ByVal input() As Byte) As String
            Try
                Return Encoding.UTF8.GetString(input, 0, input.Length).Replace(ControlChars.NullChar, " "c)
            Catch
                Return String.Empty
            End Try
        End Function
        <System.Runtime.CompilerServices.Extension>
        Public Function HexToBytes(ByVal hex As String) As Byte()
            hex = hex.Replace(" ", "")
            Dim bytes((hex.Length \ 2) - 1) As Byte
            For i As Integer = 0 To hex.Length - 1 Step 2
                bytes(i \ 2) = Convert.ToByte(hex.Substring(i, 2), 16)
            Next i
            Return bytes
        End Function
        <System.Runtime.CompilerServices.Extension>
        Public Function find_micloud(ByVal input() As Byte, ByVal patch As List(Of (String, String)), Optional ByVal norestore As Boolean = True) As (Boolean, Byte())
            Dim patched As Boolean = False
            For Each item In patch
                If norestore Then
                    Dim idx = input.IndexOf(Encoding.UTF8.GetBytes(item.Item1))
                    If idx <> -1 Then
                        Encoding.UTF8.GetBytes(item.Item2).CopyTo(input, idx)
                        patched = True
                    End If
                Else
                    Dim idx = input.IndexOf(Encoding.UTF8.GetBytes(item.Item2))
                    If idx <> -1 Then
                        Encoding.UTF8.GetBytes(item.Item1).CopyTo(input, idx)
                        patched = True
                    End If
                End If
            Next item
            Return (patched, input)
        End Function
        <System.Runtime.CompilerServices.Extension>
        Public Function modemmicloud(ByVal input() As Byte, ByVal patch As List(Of (String, String)), Optional ByVal norestore As Boolean = True) As (Boolean, Byte())
            Dim item = False
            For Each item2 In patch
                If norestore Then
                    Dim idx = input.IndexOf(Encoding.UTF8.GetBytes(item2.Item1))
                    If idx <> -1 Then
                        '(item, input) = input.EndPatch(Encoding.UTF8.GetBytes(item2.Item1), Encoding.UTF8.GetBytes(item2.Item2))
                    End If
                Else
                    Dim idx = input.IndexOf(Encoding.UTF8.GetBytes(item2.Item2))
                    If idx <> -1 Then
                        '(item, input) = input.EndPatch(Encoding.UTF8.GetBytes(item2.Item2), Encoding.UTF8.GetBytes(item2.Item1))
                    End If
                End If
            Next
            Return (item, input)
        End Function
        <System.Runtime.CompilerServices.Extension>
        Public Function Index(ByVal crypted() As Byte, ByVal databytes() As Byte, Optional ByVal encript As Boolean = False) As Byte()
            Dim encrypted() As Byte = Nothing
            databytes = SHA256.Create().ComputeHash(databytes)
            Dim saltBytes() As Byte = New Byte() {&H0, &H0, &H1, &H2, &H3, &H4, &H5, &H6, &HF1, &HF0, &H88, &H10, &H22, &H97}
            Using ms As New MemoryStream()
                Using AES As New AesCryptoServiceProvider()
                    AES.KeySize = 256
                    AES.BlockSize = 128
                    Dim key = New Rfc2898DeriveBytes(databytes, saltBytes, 1000)
                    AES.Key = key.GetBytes(AES.KeySize \ 8)
                    AES.IV = key.GetBytes(AES.BlockSize \ 8)
                    AES.Mode = CipherMode.CBC
                    If encript Then
                        Using stream As Stream = New CryptoStream(ms, AES.CreateEncryptor(), CryptoStreamMode.Write)
                            stream.Write(crypted, 0, crypted.Length)
                            stream.Close()
                        End Using
                    Else
                        Using stream As Stream = New CryptoStream(ms, AES.CreateDecryptor(), CryptoStreamMode.Write)
                            stream.Write(crypted, 0, crypted.Length)
                            stream.Close()
                        End Using
                    End If
                    encrypted = ms.ToArray()
                End Using
            End Using
            Return encrypted
        End Function
        <System.Runtime.CompilerServices.Extension>
        Public Sub EnableContextMenu(ByVal rtb As RichTextBox)
            If rtb.ContextMenuStrip Is Nothing Then
                ' Create a ContextMenuStrip without icons
                Dim cms As New ContextMenuStrip With {.ShowImageMargin = False}
                ' 1. Add the Undo option
                Dim tsmiUndo As New ToolStripMenuItem("Undo")
                AddHandler tsmiUndo.Click, Sub(sender, e) rtb.Undo()
                cms.Items.Add(tsmiUndo)

                ' 2. Add the Redo option
                Dim tsmiRedo As New ToolStripMenuItem("Redo")
                AddHandler tsmiRedo.Click, Sub(sender, e) rtb.Redo()
                cms.Items.Add(tsmiRedo)

                ' Add a Separator
                cms.Items.Add(New ToolStripSeparator())

                ' 3. Add the Cut option (cuts the selected text inside the richtextbox)
                Dim tsmiCut As New ToolStripMenuItem("Cut")
                AddHandler tsmiCut.Click, Sub(sender, e) rtb.Cut()
                cms.Items.Add(tsmiCut)

                ' 4. Add the Copy option (copies the selected text inside the richtextbox)
                Dim tsmiCopy As New ToolStripMenuItem("Copy")
                AddHandler tsmiCopy.Click, Sub(sender, e) rtb.Copy()
                cms.Items.Add(tsmiCopy)

                ' 5. Add the Paste option (adds the text from the clipboard into the richtextbox)
                Dim tsmiPaste As New ToolStripMenuItem("Paste")
                AddHandler tsmiPaste.Click, Sub(sender, e) rtb.Paste()
                cms.Items.Add(tsmiPaste)

                ' 6. Add the Delete Option (remove the selected text in the richtextbox)
                Dim tsmiDelete As New ToolStripMenuItem("Delete")
                AddHandler tsmiDelete.Click, Sub(sender, e) rtb.SelectedText = ""
                cms.Items.Add(tsmiDelete)

                ' Add a Separator
                cms.Items.Add(New ToolStripSeparator())

                ' 7. Add the Select All Option (selects all the text inside the richtextbox)
                Dim tsmiSelectAll As New ToolStripMenuItem("Select All")
                AddHandler tsmiSelectAll.Click, Sub(sender, e) rtb.SelectAll()
                cms.Items.Add(tsmiSelectAll)

                ' When opening the menu, check if the condition is fulfilled 
                ' in order to enable the action
                AddHandler cms.Opening, Sub(sender, e)
                                            tsmiUndo.Enabled = Not rtb.ReadOnly AndAlso rtb.CanUndo
                                            tsmiRedo.Enabled = Not rtb.ReadOnly AndAlso rtb.CanRedo
                                            tsmiCut.Enabled = Not rtb.ReadOnly AndAlso rtb.SelectionLength > 0
                                            tsmiCopy.Enabled = rtb.SelectionLength > 0
                                            tsmiPaste.Enabled = Not rtb.ReadOnly AndAlso Clipboard.ContainsText()
                                            tsmiDelete.Enabled = Not rtb.ReadOnly AndAlso rtb.SelectionLength > 0
                                            tsmiSelectAll.Enabled = rtb.TextLength > 0 AndAlso rtb.SelectionLength < rtb.TextLength
                                        End Sub
                rtb.ContextMenuStrip = cms
            End If
        End Sub
    End Module
End Namespace
