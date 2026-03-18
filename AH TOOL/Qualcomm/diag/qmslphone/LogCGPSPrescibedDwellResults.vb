
Namespace AH_Tools.Qmslphone
    Public Class LogCGPSPrescibedDwellResults
        Inherits LogMessage
        Private Const baseIndex As Integer = 16
        Private Const indexRespType As Integer = 1
        Private Const indexTotalPackets As Integer = 2
        Private Const indexPacketsNum As Integer = 6
        Private Const baseDwellBlockIndex As Integer = 26
        Private Const indexFlags As Integer = 5
        Private Const indexCno As Integer = 9

        Public Sub New(msgVal As LogMessage)
            MyBase.New(msgVal.msgID, msgVal.message)
        End Sub

        Public Function getRespType() As Byte
            Return Message(27)
        End Function

        Public Function getFlags() As Byte
            If Message(17) = 0 Then
                Return Message(31)
            End If
            Return 0
        End Function

        Public Function getCNO() As Double
            If Message(17) = 0 AndAlso (getFlags() And 1) = 1 Then
                Dim num As Double = getWord(35)
                Return num / 10.0
            End If
            Return 0.0
        End Function
    End Class
End Namespace
