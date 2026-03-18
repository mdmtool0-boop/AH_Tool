Imports System.Net
Imports System.Net.NetworkInformation
Imports System.Runtime.InteropServices

Namespace AH_Tools.advanced
	Friend Class innet
		<DllImport("wininet.dll")>
		Private Shared Function InternetGetConnectedState(ByRef Description As Integer, ByVal ReservedValue As Integer) As Boolean
		End Function
		Private Shared pos As Integer = 0
		Private Shared Function Connectnet() As Boolean
			Try
				Dim myPing As New Ping()
				Dim host As String = "ah-tool.com"
				Dim buffer(31) As Byte
				Dim timeout As Integer = 1000
				Dim pingOptions As New PingOptions()
				Dim result As PingReply = myPing.Send(host, timeout, buffer, pingOptions)
				Console.WriteLine($"ping: {result.Status}")
				If result.Status = IPStatus.TimedOut Then
					pos += 1
					If pos > 4 Then
						pos = 0
						Return False
					End If
					Return Connectnet()
				Else
					pos = 0
					Return result.Status = IPStatus.Success
				End If
			Catch err As Exception
				Console.WriteLine($"err: {err}")
				Return False
			End Try
		End Function
		Public Shared Function ping() As Boolean
			Try
				ServicePointManager.Expect100Continue = True
				ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12
				If Connectnet() Then
					Return True
				ElseIf Isconnected() Then
					Return True
				Else
					Return False
				End If
			Catch err As Exception
				Console.WriteLine($"err: {err}")
				Return False
			End Try
		End Function
		Public Shared Function Isconnected() As Boolean
			Dim desc As Integer
			Return InternetGetConnectedState(desc, 0)
		End Function
	End Class
End Namespace

