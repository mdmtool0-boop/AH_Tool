Imports System.Runtime.InteropServices

Module Unisoc_lib
    Private Const spdDllName As String = "\data\platform\rdateam08.dll"
    <DllImport(spdDllName, CallingConvention:=CallingConvention.StdCall)>
    Public Function rc4Skip(
    key As Byte(),
    keyLen As Integer,
    skip As Integer,
    data As Byte(),
    dataLen As Integer) As Integer
    End Function

    <DllImport(spdDllName, CallingConvention:=CallingConvention.StdCall)>
    Public Sub GetBootKey(
    token16 As Byte(),
    outKey16 As Byte())
    End Sub
End Module
