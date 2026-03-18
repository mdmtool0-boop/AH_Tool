Imports System
Imports System.Text

Namespace AH_Tools.Qmslphone
    Public Structure Message
        Public type As MessageType
        Public source As String
        Public data As String
        Public timestamp As Date
        Public sequenceNumber As UInteger
        Public truncated As Boolean

        Public Sub New(type As MessageType, source As String, data As Boolean)
            Me.New(type, source, data.ToString())
        End Sub

        Public Sub New(type As MessageType, source As String, data As Char)
            Me.New(type, source, New String(data, 1))
        End Sub

        Public Sub New(type As MessageType, source As String, data As Short)
            Me.New(type, source, data.ToString())
        End Sub

        Public Sub New(type As MessageType, source As String, data As UShort)
            Me.New(type, source, data.ToString())
        End Sub

        Public Sub New(type As MessageType, source As String, data As Integer)
            Me.New(type, source, data.ToString())
        End Sub

        Public Sub New(type As MessageType, source As String, data As UInteger)
            Me.New(type, source, data.ToString())
        End Sub

        Public Sub New(type As MessageType, source As String, data As Long)
            Me.New(type, source, data.ToString())
        End Sub

        Public Sub New(type As MessageType, source As String, data As ULong)
            Me.New(type, source, data.ToString())
        End Sub

        Public Sub New(type As MessageType, source As String, data As Single)
            Me.New(type, source, data.ToString())
        End Sub

        Public Sub New(type As MessageType, source As String, data As Double)
            Me.New(type, source, data.ToString())
        End Sub

        Public Sub New(type As MessageType, source As String, ex As Exception)
            Me.New(type, source, "Source = " & ex.Source & ", Message = " & ex.Message)
        End Sub

        Public Sub New(type As MessageType, source As String, data As String)
            Dim maxMessageSize = Logger.MaxMessageSize
            timestamp = Date.Now
            sequenceNumber = 0UI
            Me.type = type
            Me.source = source
            If data.Length > maxMessageSize Then
                Me.data = data.Substring(0, maxMessageSize)
                truncated = True
            Else
                Me.data = data
                truncated = False
            End If
        End Sub

        Public Sub New(type As MessageType, source As String, data As Byte)
            Me.New(type, source, New Byte(0) {data}, 1)
        End Sub

        Public Sub New(type As MessageType, source As String, data As Byte())
            Me.New(type, source, data, data.Length)
        End Sub

        Public Sub New(type As MessageType, source As String, data As Byte(), dataLength As Integer)
            Dim num = 0
            Dim maxMessageSize = Logger.MaxMessageSize
            timestamp = Date.Now
            sequenceNumber = 0UI
            Me.type = type
            Me.source = source
            Me.data = ""
            Dim num2 = 0
            While True
                If num2 < data.Length Then
                    Dim b = data(num2)
                    num += 1
                    If num <= dataLength Then
                        If Me.data.Length = 0 Then
                            Me.data = "0x" & b.ToString("X2")
                        Else
                            Me.data = Me.data & " 0x" & b.ToString("X2")
                        End If
                        If Me.data.Length > maxMessageSize Then
                            Exit While
                        End If
                    End If
                    num2 += 1
                    Continue While
                End If
                truncated = False
                Return
            End While
            Me.data.Remove(maxMessageSize)
            truncated = True
        End Sub

        Public Overrides Function ToString() As String
            Dim stringBuilder As StringBuilder = New StringBuilder()
            stringBuilder.AppendLine("TI Library Log Message")
            stringBuilder.AppendLine("Timestamp: " & timestamp.ToString())
            stringBuilder.AppendLine("Sequence Number: " & sequenceNumber.ToString())
            stringBuilder.AppendLine("Truncated: " & truncated.ToString())
            stringBuilder.AppendLine("Type: " & type.ToString())
            stringBuilder.AppendLine("Source: " & source.ToString())
            stringBuilder.AppendLine("Data: " & data.ToString())
            Return stringBuilder.ToString()
        End Function
    End Structure
End Namespace
