Imports System.IO
Imports System.Text

Public Class parse_cpio
    Private cpioStream As MemoryStream
    Public Sub New(cpio As Byte())
        cpioStream = New MemoryStream(cpio)
    End Sub
    Private Const S_IFLNK As Integer = &HA000
    Private Const S_IFDIR As Integer = &H4000
    Private Const S_IFREG As Integer = &H8000
    Private Const S_IFMT As Integer = &HF000
    Public Function parsecpio() As List(Of String)
        Dim cpio As MemoryStream = cpioStream
        Dim totalsize As Long = 0
        Dim listsprop As New List(Of String)()
        Dim padding As Func(Of Integer, Integer) = Function(x) (-x + 1 - 1) And 3
        While cpio.Length > totalsize
            Try
                Dim header = read_cpio_header(cpio)
                Dim name As String = header.name
                Dim mode As Integer = header.mode
                Dim filesize As Integer = header.filesize
                totalsize += filesize
                If name <> "invalid" AndAlso (name.Contains("build.prop") OrElse name.Contains("prop.default") OrElse name.Contains("default.prop")) Then
                    Console.WriteLine($"{name}  {filesize}")
                    Dim buffer(filesize - 1) As Byte
                    cpio.Read(buffer, 0, buffer.Length)
                    listsprop.AddRange(Encoding.UTF8.GetString(buffer).Split(vbLf))
                    cpio.Seek(padding(filesize), SeekOrigin.Current)
                End If
                If name = "TRAILER!!!" Then
                    Exit While
                End If
                If (mode And S_IFMT) = S_IFLNK Then
                    Dim location(filesize - 1) As Byte
                    cpio.Read(location, 0, filesize)
                    cpio.Seek(padding(filesize), SeekOrigin.Current)
                ElseIf (mode And S_IFMT) = S_IFREG Then
                    Dim data(filesize - 1) As Byte
                    cpio.Read(data, 0, filesize)
                    cpio.Seek(padding(filesize), SeekOrigin.Current)
                Else
                    cpio.Seek(filesize, SeekOrigin.Current)
                    cpio.Seek(padding(filesize), SeekOrigin.Current)
                End If
            Catch
                Return New List(Of String)()
            End Try
        End While
        Return listsprop
    End Function
    Public Function read_cpio_header(cpio As Stream) As (name As String, mode As Integer, filesize As Integer)
        Dim padding As Func(Of Integer, Integer) = Function(x) (-x + 1 - 1) And 3
        Dim header(5) As Byte
        cpio.Read(header, 0, 6)
        Dim magic As String = Encoding.ASCII.GetString(header)
        If magic <> "070701" Then
            Return ("invalid", 0, header.Length)
        End If
        cpio.Seek(8, SeekOrigin.Current)
        ReDim header(7)
        cpio.Read(header, 0, 8)
        Dim mode As Integer = Convert.ToUInt32(Encoding.ASCII.GetString(header), 16)
        cpio.Seek(32, SeekOrigin.Current)
        cpio.Read(header, 0, 8)
        Dim filesize As Integer = Convert.ToUInt32(Encoding.ASCII.GetString(header), 16)
        cpio.Seek(32, SeekOrigin.Current)
        cpio.Read(header, 0, 8)
        Dim namesize As Integer = Convert.ToUInt32(Encoding.ASCII.GetString(header), 16)
        cpio.Seek(8, SeekOrigin.Current)
        ReDim header(namesize - 2)
        cpio.Read(header, 0, namesize - 1)
        Dim name As String = Encoding.UTF8.GetString(header)
        cpio.Seek(1, SeekOrigin.Current)
        cpio.Seek(padding(namesize + 110), SeekOrigin.Current)
        Return (name, mode, filesize)
    End Function

End Class

