Imports System.IO
Imports AH_Tools.AH_Tools.Unisoc.Unisoc_Thread

Namespace AH_Tools.Unisoc
    Public Enum InputType
        RAW_IN
        SPARSE_IN
        SPARSABLE_IN
    End Enum
    Public Enum OutputType
        NORMAL_OUT
        NORMAL_CONTINOUS_OUT
        SPARSE_SINGLE_OUT
        SPARSE_MULTI_OUT
    End Enum

    Public Class Unisoc_ImageReader
        Public Enum Protocol
            SPRD_DIAG = 0
            OTHER = 1
        End Enum

        Public Enum OutputType
            NORMAL_OUT = 0
            NORMAL_FORCE_OUT = 1
        End Enum
        Private Const BLKSIZE As Integer = 4096
        ' --- State ---
        Private m_protocol As Protocol
        Private m_outtype As OutputType
        Private m_entry As DiskEntry
        Private m_infile As Stream
        Private m_errlog As String
        Private m_totallen As ULong
        Private m_realoffset As ULong
        Private m_startpacket As Boolean
        Private m_packetlen As ULong
        Private m_packetaddr As ULong

        Private m_sprdChecksum As UInteger
        Private m_sprdNvChecksum As UShort
        Private m_startfile As Boolean = True

        Public Sub New()
        End Sub

        ' === Init reader ===
        Public Function Init(ptl As Protocol, outType As OutputType, entry As DiskEntry, maxlen As ULong, ByRef err As String) As Boolean
            Dim infile = New FileStream(Main.Menu_SPD.PAc_txt, FileMode.Open)
            m_protocol = ptl
            m_outtype = outType
            m_entry = entry
            m_infile = infile
            m_errlog = err
            m_realoffset = 0
            m_totallen = entry.m_filelength
            m_packetaddr = 0
            m_packetlen = 0
            m_startfile = True
            If m_protocol = Protocol.SPRD_DIAG AndAlso entry.m_partition.StartsWith("NV", StringComparison.OrdinalIgnoreCase) Then
                Dim data(entry.m_filelength - 1) As Byte
                infile.Seek(entry.m_fileoffset, SeekOrigin.Begin)
                infile.Read(data, 0, data.Length)
                m_sprdNvChecksum = calcCrc16Sprd(data, data.Length)
                Array.Copy(BitConverter.GetBytes(m_sprdNvChecksum), 0, data, 0, 2)
                m_sprdChecksum = checksum32Csum(data, data.Length)
                Return True
            End If
            Return False
        End Function

        ' === Ambil data untuk dikirim ===
        Public Function GetData(buff() As Byte, len As Integer, ByRef proglen As Integer) As Integer
            proglen = 0
            If m_totallen = 0 Then
                Return 0
            End If
            m_startpacket = False
            If m_packetlen = 0 Then
                m_startpacket = True
                m_packetlen = m_totallen
                m_packetaddr = m_realoffset
            End If
            Dim readlen As Integer = CInt(Math.Min(m_totallen, CULng(len)))
            If m_infile IsNot Nothing Then
                m_infile.Seek(CLng(m_entry.m_fileoffset + m_realoffset), SeekOrigin.Begin)
                Dim tmp(readlen - 1) As Byte
                Dim actuallyRead As Integer = m_infile.Read(tmp, 0, tmp.Length)
                If actuallyRead = 0 Then Return 0
                Array.Copy(tmp, 0, buff, 0, actuallyRead)
                If m_protocol = Protocol.SPRD_DIAG AndAlso m_startfile AndAlso m_sprdChecksum <> 0 AndAlso m_sprdNvChecksum <> 0 Then
                    Dim nvBytes() As Byte = BitConverter.GetBytes(m_sprdNvChecksum)
                    buff(0) = nvBytes(0)
                    buff(1) = nvBytes(1)
                    m_startfile = False
                End If
                readlen = actuallyRead
                m_realoffset += CULng(readlen)
            End If
            m_totallen -= CULng(readlen)
            proglen = readlen
            Return readlen
        End Function
        Public Sub close()
            m_infile.Close()
            m_infile.Dispose()
        End Sub
        Public Function GetStartPacket() As Boolean
            Return m_startpacket
        End Function

        Public Function GetSprdChecksum() As UInteger
            Return m_sprdChecksum
        End Function

    End Class
End Namespace
