Imports System.Runtime.InteropServices

Namespace AH_Tools.Unisoc
    Public Class Unisoc_Ext4


        Private Const EXT4_SUPERBLOCK_MAGIC As UShort = &HEF53US
        Private Const EXT4_MIN_BLOCK_GROUP_DESCRIPTOR_SIZE As Integer = 32
        Private Const EXT4_MAX_BLOCK_GROUP_DESCRIPTOR_SIZE As Integer = 64
        Private Const EXT4_MAX_BLOCK_SIZE As Integer = 65536
        Private Shared Function GetUInt16LE(buffer() As Byte, offset As Integer) As UShort
            Return CUShort(buffer(offset) Or (buffer(offset + 1) << 8))
        End Function
        Private Shared Function GetUInt32LE(buffer() As Byte, offset As Integer) As UInteger
            Return CUInt(buffer(offset) Or (buffer(offset + 1) << 8) Or (buffer(offset + 2) << 16) Or (buffer(offset + 3) << 24))
        End Function
        Private Shared Function GetUInt64LE(buffer() As Byte, offset As Integer) As ULong
            Dim val As ULong = 0
            For i = 0 To 7
                val = val Or (CULng(buffer(offset + i)) << (8 * i))
            Next
            Return val
        End Function
        <StructLayout(LayoutKind.Sequential, Pack:=1)>
        Public Structure ext4_sblock
            <MarshalAs(UnmanagedType.ByValArray, SizeConst:=1024)>
            Public data() As Byte   ' kita ambil raw 1024 byte superblock
        End Structure
        Public Shared Function checkExt4Partition(data() As Byte) As Boolean
            If data.Length < &H400 + 1024 Then
                Return False
            End If
            Dim sb(1023) As Byte
            Array.Copy(data, &H400, sb, 0, 1024)
            If GetUInt16LE(sb, &H38) <> EXT4_SUPERBLOCK_MAGIC Then
                Return False
            End If
            If GetUInt32LE(sb, &H0) = 0 Then
                Return False
            End If
            Dim blocksCount As ULong = GetUInt32LE(sb, &H4) Or (CULng(GetUInt32LE(sb, &HFC)) << 32)
            If blocksCount = 0 Then
                Return False
            End If
            If GetUInt32LE(sb, &H20) = 0 Then
                Return False
            End If
            If GetUInt32LE(sb, &H28) = 0 Then
                Return False
            End If
            If GetUInt16LE(sb, &H58) < 128 Then
                Return False
            End If
            If GetUInt32LE(sb, &H5C) < 11 Then
                Return False
            End If
            Dim descSize As Integer = GetUInt16LE(sb, &HFE)
            If descSize < EXT4_MIN_BLOCK_GROUP_DESCRIPTOR_SIZE Then
                Return False
            End If
            If descSize > EXT4_MAX_BLOCK_GROUP_DESCRIPTOR_SIZE Then
                Return False
            End If
            Dim bsize As UInteger = 1024UI << GetUInt32LE(sb, &H18)
            If bsize > EXT4_MAX_BLOCK_SIZE Then
                Return False
            End If

            Return True
        End Function
    End Class
End Namespace
