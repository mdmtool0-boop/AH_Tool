Imports System.IO
Imports System.Xml
Public Class User_List
    Public Shared fixfile As List(Of Fixdl) = New List(Of Fixdl)()
    Public Shared da_list As List(Of DA_Type) = New List(Of DA_Type)()
    Public Shared File_Unisoc As List(Of Unisoc_Files) = New List(Of Unisoc_Files)()
    Public Shared Devicelist As List(Of Info) = New List(Of Info)()
    Public Shared buttonInfo As List(Of ButtonInfoType) = New List(Of ButtonInfoType)()
    Public Class Fixdl
        Public Property Devices As String
        Public Property oppocustom As String
        Public Property ocdt As String
        Public Sub New(Devices As String, oppocustom As String, ocdt As String)
            Me.Devices = Devices
            Me.oppocustom = oppocustom
            Me.ocdt = ocdt
        End Sub
    End Class
    Public Class Unisoc_Files
        Public Property Devices As String
        Public Property Fdl1bloc As String
        Public Property Fdl2bloc As String
        Public Sub New(Devices As String, Fdl1bloc As String, Fdl2bloc As String)
            Me.Devices = Devices
            Me.Fdl1bloc = Fdl1bloc
            Me.Fdl2bloc = Fdl2bloc
        End Sub
    End Class
    Public Shared Property Brand As String
    Public Shared Property Devices As String
    Public Shared Property Model As String
    Public Shared Property Platform As String
    Public Shared Property Soc As String
    Public Shared Property Patch As String
    Public Shared Property Beta As String
    Public Shared Property Memory As String

    Public Shared Property EMI_server As String

    Public Class Info
        Public Property Devices As String
        Public Property Models As String
        Public Property Platform As String
        Public Property Soc As String
        Public Property Patch As String
        Public Property BIT As String
        Public Property Memory As String
        Public Property EMI_server As String
        Public Sub New(Devices As String, Models As String, Platform As String, Soc As String, Patch As String, BIT As String, Memory As String, EMI_server As String)
            Me.Devices = Devices
            Me.Models = Models
            Me.Platform = Platform
            Me.Soc = Soc
            Me.Patch = Patch
            Me.BIT = BIT + " "
            Me.Memory = Memory
            Me.EMI_server = EMI_server
        End Sub
    End Class
    Public Shared Function DataSource(path As String, listinfo As List(Of Info)) As List(Of Info)
        Dim xmlTextReader As XmlTextReader = New XmlTextReader(New StringReader(path))
        While xmlTextReader.Read()
            If xmlTextReader.NodeType = XmlNodeType.Element AndAlso Equals(xmlTextReader.Name.ToLower(), "name") Then
                listinfo.Add(New Info(xmlTextReader.GetAttribute("Devices"), xmlTextReader.GetAttribute("Models"), xmlTextReader.GetAttribute("Platform"), xmlTextReader.GetAttribute("Soc"), xmlTextReader.GetAttribute("Patch"), xmlTextReader.GetAttribute("BIT"), xmlTextReader.GetAttribute("Memory"), xmlTextReader.GetAttribute("EMI_server")))
            End If
        End While
        Return listinfo
    End Function
    Public Class ButtonInfoType
        Public Property Devices As String
        Public Property M1 As String
        Public Property M2 As String
        Public Property M3 As String
        Public Property M4 As String
        Public Property M5 As String
        Public Property M6 As String
        Public Property M7 As String
        Public Property M8 As String
        Public Property M9 As String
        Public Property M10 As String
        Public Sub New(Devices As String, M1 As String, M2 As String, M3 As String, M4 As String, M5 As String, M6 As String, M7 As String, M8 As String, M9 As String, M10 As String)
            Me.Devices = Devices
            Me.M1 = M1
            Me.M2 = M2
            Me.M3 = M3
            Me.M4 = M4
            Me.M5 = M5
            Me.M6 = M6
            Me.M7 = M7
            Me.M8 = M8
            Me.M9 = M9
            Me.M10 = M10
        End Sub
    End Class
    Public Class DA_Type
        Public Property Devices As String
        Public Property M1 As String
        Public Property M2 As String
        Public Property M3 As String
        Public Property M4 As String
        Public Property M5 As String
        Public Property M6 As String
        Public Property M7 As String
        Public Property M8 As String
        Public Sub New(Devices As String, M1 As String, M2 As String, M3 As String, M4 As String, M5 As String, M6 As String, M7 As String, M8 As String)
            Me.Devices = Devices
            Me.M1 = M1
            Me.M2 = M2
            Me.M3 = M3
            Me.M4 = M4
            Me.M5 = M5
            Me.M6 = M6
            Me.M7 = M7
            Me.M8 = M8
        End Sub
    End Class
    Public Shared Function Databutton(StringXml As String, buttonfocus As List(Of ButtonInfoType)) As List(Of ButtonInfoType)
        Dim xmlTextReader As XmlTextReader = New XmlTextReader(New StringReader(StringXml))
        While xmlTextReader.Read()
            If xmlTextReader.NodeType = XmlNodeType.Element AndAlso Equals(xmlTextReader.Name.ToLower(), "method") Then
                buttonfocus.Add(New ButtonInfoType(xmlTextReader.GetAttribute("Devices"), xmlTextReader.GetAttribute("M1"), xmlTextReader.GetAttribute("M2"), xmlTextReader.GetAttribute("M3"), xmlTextReader.GetAttribute("M4"), xmlTextReader.GetAttribute("M5"), xmlTextReader.GetAttribute("M6"), xmlTextReader.GetAttribute("M7"), xmlTextReader.GetAttribute("M8"), xmlTextReader.GetAttribute("M9"), xmlTextReader.GetAttribute("M10")))
            End If
        End While
        Return buttonfocus
    End Function
    Public Shared Function Datafixdl(StringXml As String, fix As List(Of Fixdl)) As List(Of Fixdl)
        Dim xmlTextReader As XmlTextReader = New XmlTextReader(New StringReader(StringXml))
        While xmlTextReader.Read()
            If xmlTextReader.NodeType = XmlNodeType.Element AndAlso Equals(xmlTextReader.Name.ToLower(), "ocdtserver") Then
                fix.Add(New Fixdl(xmlTextReader.GetAttribute("Devices"), xmlTextReader.GetAttribute("oppocustom"), xmlTextReader.GetAttribute("ocdt")))
            End If
        End While
        Return fix
    End Function
    Public Shared Function Addr_unisoc(StringXml As String, fix As List(Of Unisoc_Files)) As List(Of Unisoc_Files)
        Dim xmlTextReader As XmlTextReader = New XmlTextReader(New StringReader(StringXml))
        While xmlTextReader.Read()
            If xmlTextReader.NodeType = XmlNodeType.Element AndAlso Equals(xmlTextReader.Name.ToLower(), "formated") Then
                fix.Add(New Unisoc_Files(xmlTextReader.GetAttribute("Devices"), xmlTextReader.GetAttribute("Fdl1bloc"), xmlTextReader.GetAttribute("Fdl2bloc")))
            End If
        End While
        Return fix
    End Function
    Public Shared Function Data_da(StringXml As String, Da_list As List(Of DA_Type)) As List(Of DA_Type)
        Dim xmlTextReader As XmlTextReader = New XmlTextReader(New StringReader(StringXml))
        While xmlTextReader.Read()
            If xmlTextReader.NodeType = XmlNodeType.Element AndAlso Equals(xmlTextReader.Name.ToLower(), "menthod") Then
                Da_list.Add(New DA_Type(xmlTextReader.GetAttribute("Devices"), xmlTextReader.GetAttribute("M1"), xmlTextReader.GetAttribute("M2"), xmlTextReader.GetAttribute("M3"), xmlTextReader.GetAttribute("M4"), xmlTextReader.GetAttribute("M5"), xmlTextReader.GetAttribute("M6"), xmlTextReader.GetAttribute("M7"), xmlTextReader.GetAttribute("M8")))
            End If
        End While
        Return Da_list
    End Function
End Class
