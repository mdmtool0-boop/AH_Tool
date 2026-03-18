Imports System.IO
Imports AH_Tools.AH_Tools.Qualcomm
Imports Microsoft.VisualBasic.CompilerServices
Public Class Form_XML
    Public Shared Property LoadFolder As String
    Shared Sub New()
        LoadFolder = ""
    End Sub

    Public Sub New()
        MyBase.New()
        InitializeComponent()
        AddHandler Load, New EventHandler(AddressOf LoadMenu)
    End Sub
    Public Sub LoadMenu(sender As Object, e As EventArgs)
        LoadFolder = qualcom.Folderraw
        Dim directoryInfo As New DirectoryInfo(LoadFolder)
        Dim fileInfos As New List(Of FileInfo)()
        Dim files As FileInfo() = directoryInfo.GetFiles()
        Dim num As Integer = 0
        While num < files.Length
            Dim fileInfo As FileInfo = files(num)
            If fileInfo IsNot Nothing AndAlso Operators.CompareString(Path.GetExtension(fileInfo.ToString().ToLower()), ".xml", False) = 0 Then
                DataView.Rows.Add(True, fileInfo.ToString())
            End If
            num += 1
        End While
        CkboxPartition.Checked = True
    End Sub

    Private Sub SimpleButton1_Click(sender As Object, e As EventArgs) Handles SimpleButton1.Click
        Dim enumerator As IEnumerator = Nothing
        Dim strxml As String = ""
        For Each item As DataGridViewRow In DataView.Rows
            If Convert.ToBoolean(item.Cells(CInt(0)).Value) Then
                strxml = String.Concat(strxml, item.Cells(1).Value, ",")
            End If
        Next
        Main.Menu_QC.Loadsss(strxml)
        Close()
    End Sub

    Private Sub CkboxPartition_CheckedChanged(sender As Object, e As EventArgs) Handles CkboxPartition.CheckedChanged
        For Each item As DataGridViewRow In DataView.Rows
            For i As Integer = 0 To item.Cells.Count - 1
                If CkboxPartition.Checked Then
                    item.Cells(0).Value = True
                Else
                    item.Cells(0).Value = False
                End If
            Next i
        Next item
    End Sub
End Class