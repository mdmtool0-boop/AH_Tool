Imports System.IO
Imports System.Runtime.InteropServices
Imports System.Text
Imports System.Xml
Imports AH_Tools.ColokToolUI

Namespace AH_Tools.Unisoc
    Public Class Unisoc_PAC
        <StructLayout(LayoutKind.Sequential, Pack:=1)>
        Public Structure PacHeader
            <MarshalAs(UnmanagedType.ByValArray, SizeConst:=24)>
            Public someField As Int16()
            Public someInt As Int32
            <MarshalAs(UnmanagedType.ByValArray, SizeConst:=256)>
            Public productName As Int16()
            <MarshalAs(UnmanagedType.ByValArray, SizeConst:=256)>
            Public firmwareName As Int16()
            Public partitionCount As Int32
            Public partitionsListStart As Int32
            <MarshalAs(UnmanagedType.ByValArray, SizeConst:=5)>
            Public someIntFields1 As Int32()
            <MarshalAs(UnmanagedType.ByValArray, SizeConst:=50)>
            Public productName2 As Int16()
            <MarshalAs(UnmanagedType.ByValArray, SizeConst:=6)>
            Public someIntFields2 As Int16()
            <MarshalAs(UnmanagedType.ByValArray, SizeConst:=2)>
            Public someIntFields3 As Int16()
        End Structure

        <StructLayout(LayoutKind.Sequential, Pack:=1)>
        Public Structure PartitionHeader
            Public length As UInt32
            <MarshalAs(UnmanagedType.ByValArray, SizeConst:=256)>
            Public partitionName As Int16()
            <MarshalAs(UnmanagedType.ByValArray, SizeConst:=512)>
            Public fileName As Int16()
            Public partitionSize As UInt32
            <MarshalAs(UnmanagedType.ByValArray, SizeConst:=2)>
            Public someFileds1 As Int32()
            Public partitionAddrInPac As UInt32
            <MarshalAs(UnmanagedType.ByValArray, SizeConst:=3)>
            Public someFileds2 As Int32()
        End Structure

        Public Class PartInPac
            Public m_partition As String = ""
            Public m_filename As String = ""
            Public m_fileoffset As ULong = 0
            Public m_filelength As ULong = 0
        End Class
        Public Shared Function GetString(ByVal baseString As Int16()) As String
            If baseString Is Nothing OrElse baseString.Length = 0 Then
                Return String.Empty
            End If

            Dim charList As New List(Of Char)()
            For Each Vals In baseString
                Dim c As Char = ChrW(Vals And &HFF)
                If c = ChrW(0) Then
                    Exit For
                End If
                charList.Add(c)
            Next

            Return New String(charList.ToArray())
        End Function
        Public Shared parts As New List(Of PartInPac)
        Public Shared Sub PAC_ext(pacfile As String, tmp4 As String)
            parts.Clear()
            Dim filePath As String = pacfile
            Dim pacHeaderSize As Integer = Marshal.SizeOf(GetType(PacHeader))
            If Not File.Exists(filePath) Then
                Console.WriteLine($"file {filePath} is not find")
                Environment.Exit(1)
            End If
            Dim fileInfo As New FileInfo(filePath)
            If fileInfo.Length < pacHeaderSize Then
                Console.WriteLine($"file {filePath} is not firmware")
                Environment.Exit(1)
            End If
            Try

                Using fs As New FileStream(filePath, FileMode.Open, FileAccess.Read)
                    Using reader As New BinaryReader(fs)
                        Dim pacHeader As PacHeader
                        Dim pacHeaderBytes(pacHeaderSize - 1) As Byte
                        Dim bytesRead As Integer = reader.Read(pacHeaderBytes, 0, pacHeaderSize)
                        If bytesRead <= 0 Then
                            Console.WriteLine("Error while parsing PAC header")
                            Environment.Exit(1)
                        End If
                        Dim gcHandle As GCHandle = GCHandle.Alloc(pacHeaderBytes, GCHandleType.Pinned)
                        pacHeader = DirectCast(Marshal.PtrToStructure(gcHandle.AddrOfPinnedObject(), GetType(PacHeader)), PacHeader)
                        gcHandle.Free()
                        Dim firmwareName As String = GetString(pacHeader.firmwareName)
                        Console.WriteLine($"Firmware name: {firmwareName}")
                        Dim curPos As ULong = CUInt(pacHeader.partitionsListStart)
                        Dim partHeaders(pacHeader.partitionCount - 1) As PartitionHeader
                        For i As Integer = 0 To pacHeader.partitionCount - 1
                            fs.Seek(curPos, SeekOrigin.Begin)
                            Dim length As ULong = reader.ReadUInt32()
                            Dim partHeaderBytes(CInt(length) - 1) As Byte
                            fs.Seek(curPos, SeekOrigin.Begin)
                            reader.Read(partHeaderBytes, 0, CInt(length))
                            gcHandle = GCHandle.Alloc(partHeaderBytes, GCHandleType.Pinned)
                            partHeaders(i) = DirectCast(Marshal.PtrToStructure(gcHandle.AddrOfPinnedObject(), GetType(PartitionHeader)), PartitionHeader)
                            gcHandle.Free()
                            curPos += length
                            Dim partitionName As String = GetString(partHeaders(i).partitionName)
                            Dim fileName As String = GetString(partHeaders(i).fileName)
                            Console.WriteLine($"Partition name: {partitionName}{Environment.NewLine}" &
                                          $"{vbTab}with file name: {fileName}{Environment.NewLine}" &
                                          $"{vbTab}with sec {partHeaders(i).partitionAddrInPac}")


                        Next
                        For i As Integer = 0 To pacHeader.partitionCount - 1
                            Dim partHeader As PartitionHeader = partHeaders(i)
                            If partHeader.partitionSize = 0 Then
                                Continue For
                            End If
                            fs.Seek(partHeader.partitionAddrInPac, SeekOrigin.Begin)
                            Dim partitionName As String = GetString(partHeaders(i).partitionName)
                            Dim fileName As String = GetString(partHeader.fileName)
                            Dim size As String = partHeader.partitionSize
                            Dim offset As String = partHeader.partitionAddrInPac
                            If partitionName.ToLower = "fdl" Then
                                Dim dataOffset As ULong = offset
                                Dim partitionSize As ULong = size
                                reader.BaseStream.Seek(CLng(dataOffset), SeekOrigin.Begin)
                                Dim fileData() As Byte = reader.ReadBytes(CInt(partitionSize))
                                Unisoc_Thread.FDL1pac = fileData
                                Console.WriteLine("fdl1:" & offset)
                                File.WriteAllBytes(tmp4 & "/fdl1.bin", fileData)
                            End If
                            If partitionName.ToLower = "fdl2" Then
                                Dim dataOffset As ULong = offset
                                Dim partitionSize As ULong = size
                                reader.BaseStream.Seek(CLng(dataOffset), SeekOrigin.Begin)
                                Dim fileData() As Byte = reader.ReadBytes(CInt(partitionSize))
                                Unisoc_Thread.FDL2Pac = fileData
                                Console.WriteLine("fdl2:" & offset)
                                File.WriteAllBytes(tmp4 & "/fdl2.bin", fileData)
                            End If
                            If fileName.Contains(".xml") Then
                                Dim partitionSize As ULong = size - 1
                                Dim position As Long = fileInfo.Length - size
                                reader.BaseStream.Seek(CLng(position), SeekOrigin.Begin)
                                Dim buffer(size - 1) As Byte
                                fs.Read(buffer, 0, partitionSize)
                                BMAConfig(buffer, tmp4)
                            End If
                            parts.Add(New PartInPac With {
                                  .m_partition = partitionName,
                                  .m_filename = fileName,
                                  .m_fileoffset = offset,
                                  .m_filelength = size
                                  })
                        Next
                    End Using
                End Using
            Catch ex As Exception
                Console.WriteLine($"An error occurred: {ex.Message}")
                Environment.Exit(1)
            End Try
        End Sub
        Public Shared Function ExtractPacData(StartSector As ULong, EndSector As ULong) As Byte()
            Using reader As New BinaryReader(File.Open(Main.Menu_SPD.PAc_txt, FileMode.Open))
                reader.BaseStream.Seek(CLng(StartSector), SeekOrigin.Begin)
                Return reader.ReadBytes(CInt(EndSector))
            End Using
        End Function
        Public Shared Sub BMAConfig(data As Byte(), tmp4 As String)
            Try
                Dim xmldata = Encoding.ASCII.GetString(data).Replace("</BMAConfig>?", "</BMAConfig>?")
                Dim FDLBase = 0
                Dim xmlDoc As New XmlDocument()
                xmlDoc.LoadXml(xmldata)
                Dim schemeNode = xmlDoc.SelectSingleNode("/BMAConfig/SchemeList/Scheme")
                Dim schemeName = schemeNode.Attributes("name").Value
                Dim fileNodes = schemeNode.SelectNodes("File")
                For Each fileNode As XmlNode In fileNodes
                    Dim id = fileNode.SelectSingleNode("ID").InnerText
                    Dim idAlias = fileNode.SelectSingleNode("IDAlias").InnerText
                    Dim fileType = fileNode.SelectSingleNode("Type").InnerText
                    Dim blockNode = fileNode.SelectSingleNode("Block")
                    Dim blockId = ""
                    If blockNode.Attributes("id") IsNot Nothing Then
                        blockId = blockNode.Attributes("id").Value
                    End If
                    Dim baseAddress = blockNode.SelectSingleNode("Base").InnerText
                    Dim size = blockNode.SelectSingleNode("Size").InnerText
                    Dim flag = fileNode.SelectSingleNode("Flag").InnerText
                    Dim checkFlag = fileNode.SelectSingleNode("CheckFlag").InnerText
                    Dim description = fileNode.SelectSingleNode("Description").InnerText
                    Console.WriteLine($"ID: {id}")
                    Console.WriteLine($"IDAlias: {idAlias}")
                    Console.WriteLine($"Type: {fileType}")
                    Console.WriteLine($"Block ID: {blockId}")
                    Console.WriteLine($"Base Address: {baseAddress}")
                    Console.WriteLine($"Size: {size}")
                    Console.WriteLine($"Flag: {flag}")
                    Console.WriteLine($"CheckFlag: {checkFlag}")
                    Console.WriteLine($"Description: {description}")
                    Console.WriteLine()
                    If Not id.Contains("FDL") Then
                        Main.Menu_SPD.DataViewSPD.Invoke(CType(Sub() Main.Menu_SPD.DataViewSPD.Rows.Add(True, id, blockId, Passhex(Hex(baseAddress.Replace("0x", ""))), size.Replace("0x", ""), size.Replace("0x", ""), fileType, "SKIP"), Action))
                    End If
                    If Equals(idAlias, "FDL1") Then
                        Unisoc_Thread.FDLpac_addr1 = baseAddress.Replace("0x", "")
                    ElseIf Equals(idAlias, "FDL2") Then
                        Unisoc_Thread.FDLpac_addr2 = baseAddress.Replace("0x", "")
                    End If
                Next
                Dim xr1 As XmlTextReader = New XmlTextReader(New StringReader(xmldata))
                While xr1.Read()
                    If xr1.NodeType = XmlNodeType.Element AndAlso Equals(xr1.Name, "Partition") Then
                        Dim Partition = xr1.GetAttribute("id")
                        Dim Size = xr1.GetAttribute("size")
                        Main.Menu_SPD.DataViewSPD.Invoke(New Action(Sub()
                                                                        For Each item As DataGridViewRow In Main.Menu_SPD.DataViewSPD.Rows
                                                                            If Equals(Convert.ToString(item.Cells(Main.Menu_SPD.DataViewSPD.Columns(CInt(2)).Index).Value), Partition) Then
                                                                                item.Cells(Main.Menu_SPD.DataViewSPD.Columns(4).Index).Value = Size + "M"
                                                                            End If
                                                                            If Equals(Convert.ToString(item.Cells(Main.Menu_SPD.DataViewSPD.Columns(CInt(2)).Index).Value), "splloader") Then
                                                                                item.Cells(Main.Menu_SPD.DataViewSPD.Columns(4).Index).Value = "1M"
                                                                                item.Cells(Main.Menu_SPD.DataViewSPD.Columns(5).Index).Value = 1048576
                                                                            End If
                                                                            If Equals(Convert.ToString(item.Cells(Main.Menu_SPD.DataViewSPD.Columns(CInt(2)).Index).Value), "uboot") Then
                                                                                item.Cells(Main.Menu_SPD.DataViewSPD.Columns(4).Index).Value = "1M" '
                                                                                item.Cells(Main.Menu_SPD.DataViewSPD.Columns(5).Index).Value = 1048576
                                                                            End If
                                                                            If Equals(Convert.ToString(item.Cells(Main.Menu_SPD.DataViewSPD.Columns(CInt(2)).Index).Value), "uboot_a") Then
                                                                                item.Cells(Main.Menu_SPD.DataViewSPD.Columns(4).Index).Value = "1M" '
                                                                                item.Cells(Main.Menu_SPD.DataViewSPD.Columns(5).Index).Value = 1048576
                                                                            End If
                                                                            If Equals(Convert.ToString(item.Cells(Main.Menu_SPD.DataViewSPD.Columns(CInt(2)).Index).Value), "uboot_log") Then
                                                                                item.Cells(Main.Menu_SPD.DataViewSPD.Columns(4).Index).Value = "1M" '
                                                                                item.Cells(Main.Menu_SPD.DataViewSPD.Columns(5).Index).Value = 1048576
                                                                            End If
                                                                        Next
                                                                    End Sub))
                        Console.WriteLine("Partition Name :" & Partition & " Size : " & Size)
                    End If
                End While
                For Each entry In parts

                Next
            Catch ex As Exception
                Console.WriteLine($"Terjadi kesalahan: {ex.Message}")
            End Try
        End Sub
    End Class

End Namespace
