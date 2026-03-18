Imports System
Imports System.Collections.Generic
Imports System.IO
Imports System.Xml.Serialization

Namespace AH_Tools.Qmslphone
    <Serializable>
    Public Class RFCardInfo
        Private strName As String

        Private strRfid As String

        Private strCa_enabled As String

        Private cardElemets As List(Of rfCardElementInfo)

        Public Property Name As String
            Get
                Return strName
            End Get
            Set(value As String)
                strName = value
            End Set
        End Property

        Public Property RFID As String
            Get
                Return strRfid
            End Get
            Set(value As String)
                strRfid = value
            End Set
        End Property

        Public Property CA_Enabled As Boolean
            Get
                If Equals(strCa_enabled, "true") Then
                    Return True
                End If
                Return False
            End Get
            Set(value As Boolean)
                If value Then
                    strCa_enabled = "true"
                Else
                    strCa_enabled = "false"
                End If
            End Set
        End Property

        Public Property RFCardElements As List(Of rfCardElementInfo)
            Get
                Return cardElemets
            End Get
            Set(value As List(Of rfCardElementInfo))
                cardElemets = value
            End Set
        End Property

        Public Sub SaveData(fileName As String)
            Dim xmlSerializer As XmlSerializer = New XmlSerializer(GetType(RFCardInfo))
            Dim textWriter As TextWriter = New StreamWriter(fileName)
            xmlSerializer.Serialize(textWriter, Me)
            textWriter.Close()
        End Sub

        Public Function LoadData(filename As String) As RFCardInfo
            Dim rFCardInfo As RFCardInfo = New RFCardInfo()
            Dim fileStream As FileStream = Nothing
            Dim xmlSerializer As XmlSerializer = New XmlSerializer(GetType(RFCardInfo))
            fileStream = New FileStream(filename, FileMode.Open, FileAccess.Read, FileShare.Read)
            If fileStream IsNot Nothing Then
                rFCardInfo = CType(xmlSerializer.Deserialize(fileStream), RFCardInfo)
                Name = rFCardInfo.Name
                RFID = rFCardInfo.RFID
                CA_Enabled = rFCardInfo.CA_Enabled
                RFCardElements = rFCardInfo.RFCardElements
                fileStream.Close()
            End If
            Return rFCardInfo
        End Function
    End Class
End Namespace
