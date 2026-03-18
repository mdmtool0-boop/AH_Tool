Imports System.IO
Imports System.Runtime.InteropServices

Namespace AH_Tools.Unisoc
    Public Enum WriteType
        NORMAL
        SPARSE_SINGLE
    End Enum
    Public Enum ChunkType As UInteger
        CHUNK_RAW = &HCAC1UI
        CHUNK_FILL = &HCAC2UI
        CHUNK_DONT_CARE = &HCAC3UI
        CHUNK_CRC32 = &HCAC4UI
        CHUNK_SKIP = &H0UI
    End Enum

    <StructLayout(LayoutKind.Sequential, Pack:=1)>
    Public Structure SparseHeader
        Public magic As UInteger
        Public major_version As UShort
        Public minor_version As UShort
        Public file_hdr_sz As UShort
        Public chunk_hdr_sz As UShort
        Public blk_sz As UInteger
        Public total_blks As UInteger
        Public total_chunks As UInteger
        Public image_checksum As UInteger
    End Structure

    <StructLayout(LayoutKind.Sequential, Pack:=1)>
    Public Structure ChunkHeader
        Public type As ChunkType
        Public chunk_size As UInteger
        Public total_size As UInteger
    End Structure
    Public Class Unisoc_ImageWriter
        Private m_writeType As WriteType
        Private m_outType As OutputType
        Private m_errlog As String
        Private m_label As String
        Private m_basepath As String
        Private m_filename As String
        Private m_file As FileStream
        Private m_imagelen As ULong
        Private m_totalchunks As UInteger
        Private m_chunkcount As UInteger
        Private m_chunktype As ChunkType
        Private m_chunkaddr As Long
        Private m_blksize As Integer = 4096

        Public Sub New(writeType As WriteType, outType As OutputType, ByRef errLog As String)
            m_writeType = writeType
            m_outType = outType
            m_errlog = errLog
        End Sub

        Public Sub SetNames(labelName As String, basePath As String, filename As String)
            m_label = labelName
            m_basepath = basePath.Replace("\", "/")
            m_filename = filename
        End Sub

        Public Function Init(imagelen As ULong) As Boolean
            Select Case m_writeType
                Case WriteType.NORMAL, WriteType.SPARSE_SINGLE
                    m_imagelen = imagelen
                    m_totalchunks = 0
                    m_chunkcount = 0
                    m_chunktype = ChunkType.CHUNK_SKIP

                    Try
                        Dim fullPath As String = Path.Combine(m_basepath, m_filename)
                        m_file = New FileStream(fullPath, FileMode.Create, FileAccess.Write)
                    Catch ex As Exception
                        m_errlog = "FILE OPEN ERROR"
                        Return False
                    End Try
            End Select
            Return True
        End Function

        Public Function AddData(buff As Byte(), len As Integer, sparse As Boolean) As Boolean
            Select Case m_writeType
                Case WriteType.NORMAL
                    Try
                        m_file.Write(buff, 0, len)
                    Catch ex As Exception
                        m_errlog = "FILE WRITE FAILED"
                        Return False
                    End Try

                Case WriteType.SPARSE_SINGLE
                    If sparse Then
                        Try
                            Dim remain As Integer = len Mod m_blksize
                            If remain > 0 Then len -= remain

                            If m_totalchunks = 0 Then
                                If Not WriteSparseHeader(True) Then
                                    Return False
                                End If
                                m_chunktype = ChunkType.CHUNK_SKIP
                                m_chunkaddr = m_file.Position
                            End If

                            Dim collect As Integer = 0
                            While len > 0
                                Dim block(m_blksize - 1) As Byte
                                Array.Copy(buff, collect, block, 0, m_blksize)

                                If Not IsZero(block) Then
                                    ' Raw chunk
                                    If m_chunktype = ChunkType.CHUNK_RAW Then
                                        m_file.Write(block, 0, m_blksize)
                                    Else
                                        If m_totalchunks > 0 Then
                                            If Not WriteChunkHeader(ChunkType.CHUNK_SKIP, m_chunkcount, m_chunkaddr) Then Return False
                                            m_chunkcount = 0
                                            m_chunkaddr = m_file.Length
                                        End If
                                        If Not WriteChunkHeader(ChunkType.CHUNK_RAW, 0, m_file.Position) Then Return False
                                        m_totalchunks += 1
                                        m_file.Write(block, 0, m_blksize)
                                    End If
                                    m_chunktype = ChunkType.CHUNK_RAW
                                Else
                                    ' Skip chunk
                                    If m_chunktype = ChunkType.CHUNK_RAW Then
                                        If Not WriteChunkHeader(ChunkType.CHUNK_RAW, m_chunkcount, m_chunkaddr) Then Return False
                                        m_chunkcount = 0
                                        m_chunkaddr = m_file.Length
                                        m_totalchunks += 1
                                        If Not WriteChunkHeader(ChunkType.CHUNK_SKIP, 0, m_chunkaddr) Then Return False
                                    Else
                                        If m_totalchunks = 0 Then
                                            If Not WriteChunkHeader(ChunkType.CHUNK_SKIP, 0, m_chunkaddr) Then Return False
                                            m_totalchunks += 1
                                        End If
                                    End If
                                    m_chunktype = ChunkType.CHUNK_SKIP
                                End If

                                m_chunkcount += 1
                                collect += m_blksize
                                len -= m_blksize
                            End While

                        Catch ex As Exception
                            m_errlog = ex.Message
                            Return False
                        End Try
                    Else
                        Try
                            m_file.Write(buff, 0, len)
                        Catch ex As Exception
                            m_errlog = "[IO ERR] FAILED TO WRITE DATA"
                            Return False
                        End Try
                    End If
            End Select
            Return True
        End Function

        Public Function Release(sparse As Boolean) As Boolean
            Select Case m_writeType
                Case WriteType.NORMAL
                    m_file.Close()
                Case WriteType.SPARSE_SINGLE
                    If sparse Then
                        If Not WriteChunkHeader(m_chunktype, m_chunkcount, m_chunkaddr) Then Return False
                        If Not WriteSparseHeader(False) Then Return False
                    End If
                    m_file.Close()
            End Select
            Return True
        End Function

        Public Function Remove() As Boolean
            If m_file IsNot Nothing Then
                m_file.Close()
                If m_outType = OutputType.NORMAL_OUT Then
                    File.Delete(Path.Combine(m_basepath, m_filename))
                End If
            End If
            Return True
        End Function

        Private Function WriteSparseHeader(start As Boolean) As Boolean
            Try
                If m_file Is Nothing Then Throw New Exception("[IO ERR] undefined file or buffer")

                If Not start Then
                    m_file.Seek(0, SeekOrigin.Begin)
                End If

                Dim header As New SparseHeader()
                header.magic = &HED26FF3UI
                header.blk_sz = CUInt(m_blksize)
                header.total_blks = CUInt(m_imagelen \ m_blksize)
                header.total_chunks = m_totalchunks

                Dim bytes() As Byte = StructToBytes(header)
                m_file.Write(bytes, 0, bytes.Length)
            Catch ex As Exception
                m_errlog = ex.Message
                Return False
            End Try
            Return True
        End Function

        Private Function WriteChunkHeader(type As ChunkType, chunk_count As UInteger, chunk_addr As Long) As Boolean
            Try
                If m_file Is Nothing Then
                    Throw New Exception("[IO ERR] undefined file or buffer")
                End If

                m_file.Seek(chunk_addr, SeekOrigin.Begin)

                Dim header As New ChunkHeader()
                header.type = type
                header.chunk_size = chunk_count
                header.total_size = CUInt(Marshal.SizeOf(GetType(ChunkHeader)))
                If type = ChunkType.CHUNK_RAW Then
                    header.total_size += (chunk_count * m_blksize)
                End If

                Dim bytes() As Byte = StructToBytes(header)
                m_file.Write(bytes, 0, bytes.Length)
                m_file.Seek(0, SeekOrigin.End)
            Catch ex As Exception
                m_errlog = ex.Message
                Return False
            End Try
            Return True
        End Function

        Private Function StructToBytes(Of T)(str As T) As Byte()
            Dim size As Integer = Marshal.SizeOf(str)
            Dim arr(size - 1) As Byte
            Dim ptr As IntPtr = Marshal.AllocHGlobal(size)
            Marshal.StructureToPtr(str, ptr, True)
            Marshal.Copy(ptr, arr, 0, size)
            Marshal.FreeHGlobal(ptr)
            Return arr
        End Function

        Private Function IsZero(data As Byte()) As Boolean
            For Each b In data
                If b <> 0 Then Return False
            Next
            Return True
        End Function
    End Class
End Namespace
