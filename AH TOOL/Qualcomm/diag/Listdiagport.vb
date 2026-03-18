Imports System.Collections.Generic
Imports System.Management

Namespace AH_Tools.Qmslphone
    Public Class Listdiagport
        Public Class Info
            Public Property DiagPort As String
            Public Property UsbCom As String
            Public Sub New(DiagPort As String, UsbCom As String)
                Me.DiagPort = DiagPort
                Me.UsbCom = UsbCom
            End Sub
        End Class

        Public Shared Function ListAllportxx() As List(Of Info)
            Dim list As List(Of Info) = New List(Of Info)()
            list.Clear()
            Dim managementObjectSearcher As ManagementObjectSearcher = New ManagementObjectSearcher("root\cimv2", "SELECT * FROM Win32_PnPEntity  WHERE Name LIKE '%Diagnostics%' OR Name like '%DIAG%' ")
            For Each managementBaseObject As ManagementBaseObject In managementObjectSearcher.[Get]()
                Dim managementObject As ManagementObject = CType(managementBaseObject, ManagementObject)
                If managementBaseObject("Caption") IsNot Nothing AndAlso managementBaseObject("Caption").ToString().ToLower().Contains("diag") Then
                    list.Add(New Info(managementObject(CStr("Name")).ToString().Substring(managementObject(CStr("Name")).ToString().IndexOf(CStr("(")) + 4).Replace(")", ""), managementObject(CStr("Name")).ToString()))
                End If
            Next
            Return list
        End Function
    End Class
End Namespace

