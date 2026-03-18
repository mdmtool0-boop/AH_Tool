Imports System
Imports System.Collections.Generic
Imports System.Threading

Namespace AH_Tools.Qmslphone
    Public Module Logger
        Private enabledField As Boolean
        Private maxMessageSizeField As Integer
        Private maxQueueCountField As Integer
        Private messagesAvailableField As ManualResetEvent
        Private q As Queue(Of Message)
        Private messageTypeEnableMap As Boolean()
        Private sequenceNumber As UInteger
        Private sequenceNumberLock As Object
        Public Property Enabled As Boolean
            Get
                Return enabledField
            End Get
            Set(value As Boolean)
                enabledField = value
            End Set
        End Property

        Public Property MaxMessageSize As Integer
            Get
                Return maxMessageSizeField
            End Get
            Set(value As Integer)
                If value < 0 Then
                    Throw New ArgumentOutOfRangeException("MaxMessageSize")
                End If
                maxMessageSizeField = value
            End Set
        End Property

        Public Property MaxQueueCount As Integer
            Get
                Return maxQueueCountField
            End Get
            Set(value As Integer)
                If value < 0 Then
                    Throw New ArgumentOutOfRangeException("MaxQueueCount")
                End If
                SyncLock q
                    maxQueueCountField = value
                    If maxQueueCountField > 0 Then
                        While q.Count > maxQueueCountField
                            Call q.Dequeue()
                        End While
                    End If
                End SyncLock
            End Set
        End Property

        Public ReadOnly Property MessagesAvailable As ManualResetEvent
            Get
                Return messagesAvailableField
            End Get
        End Property

        Sub New()
            enabledField = False
            maxMessageSizeField = 256
            maxQueueCountField = 0
            messagesAvailableField = New ManualResetEvent(initialState:=False)
            q = New Queue(Of Message)()
            sequenceNumber = 0UI
            sequenceNumberLock = New Object()
            Dim array = CType([Enum].GetValues(GetType(MessageType)), MessageType())
            messageTypeEnableMap = New Boolean(array.GetLength(0) - 1) {}
            Dim num = 0
            Dim array2 = array
            For i = 0 To array2.Length - 1
                messageTypeEnableMap(num) = False
                num += 1
            Next
        End Sub

        Public Sub Clear()
            SyncLock q
                Call q.Clear()
                Call messagesAvailableField.Reset()
            End SyncLock
        End Sub

        Public Function GetAllMessages() As List(Of Message)
            Dim list As List(Of Message) = New List(Of Message)()
            SyncLock q
                While q.Count > 0
                    list.Add(q.Dequeue())
                End While
                If q.Count = 0 Then
                    Call messagesAvailableField.Reset()
                End If
            End SyncLock
            Return list
        End Function

        Public Function GetUpToNMessages(n As UInteger) As List(Of Message)
            Dim num = 0UI
            Dim list As List(Of Message) = New List(Of Message)()
            SyncLock q
                While q.Count > 0 AndAlso num < n
                    list.Add(q.Dequeue())
                    num += 1
                End While
                If q.Count = 0 Then
                    Call messagesAvailableField.Reset()
                End If
            End SyncLock
            Return list
        End Function

        Public Sub EnableMessageType(messageType As MessageType)
            messageTypeEnableMap(messageType) = True
        End Sub

        Public Sub DisableMessageType(messageType As MessageType)
            messageTypeEnableMap(messageType) = False
        End Sub

        Public Function IsMessageTypeEnabled(messageType As MessageType) As Boolean
            Return messageTypeEnableMap(messageType)
        End Function

        Public Sub Add(message As Message)
            If Not enabledField OrElse Not messageTypeEnableMap(message.type) Then
                Return
            End If
            SyncLock q
                message.sequenceNumber = sequenceNumber
                If sequenceNumber = UInteger.MaxValue Then
                    sequenceNumber = 0UI
                Else
                    sequenceNumber += 1
                End If
                If q.Count < maxQueueCountField OrElse maxQueueCountField = 0 Then
                    q.Enqueue(message)
                End If
                Call messagesAvailableField.Set()
            End SyncLock
        End Sub
    End Module
End Namespace
