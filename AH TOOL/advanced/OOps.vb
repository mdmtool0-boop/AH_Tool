Imports System.IO
Imports System.Net
Imports System.Text
Imports Newtonsoft.Json.Linq
Imports AH_Tools.ColokToolUI

Namespace AH_Tools.advanced
	Public Class OOps
		Public Shared Function loplop(ByVal configblob As String, userdevice As String, serviceid As String) As (Boolean, Byte())
			Try
				User_Login.gokilles()
				Dim resp As HttpWebResponse = Nothing
				Dim PostData = "username=" & User_Reg.Login.UserName & "&password=" & User_Reg.Login.Password & "&serviceId=" & serviceid & "&configblob=" & configblob & "&userdevice=" & userdevice & "&projectname=" & User_List.Model.Replace("[", "").Replace("]", "") & "&platformname=" & User_List.Platform
				Dim request As WebRequest = WebRequest.Create(Encoding.UTF8.GetString(synchronize) & "/new2/apibridge/main.php")
				Console.WriteLine(PostData)
				request.Method = "POST"
				Dim byteArray As Byte() = Encoding.UTF8.GetBytes(PostData)
				request.ContentType = "application/x-www-form-urlencoded"
				request.ContentLength = byteArray.Length
				request.Timeout = 2 * 10000
				Dim dataStream As Stream = request.GetRequestStream()
				dataStream.Write(byteArray, 0, byteArray.Length)
				dataStream.Close()
				Dim response As WebResponse = request.GetResponse()
				dataStream = response.GetResponseStream()
				Dim reader As New StreamReader(dataStream)
				Using reader
					Dim keys = String.Empty
					Do While Not reader.EndOfStream
						Dim respons = reader.ReadLine()
						Console.WriteLine($"blob key: {respons}")
						Dim read As JObject = JObject.Parse(respons)
						If read("status") Is Nothing Or $"{read("status")}" <> "OK" Then
							RichLogs("Failed", Color.Red, True, True)
							RichLogs($"Info : {read("message")} Request ", Color.Red, True)
							Return (False, New Byte() {})
						Else
							Dim jskey = JObject.Parse($"{read("message")}")
							jskey = JObject.Parse($"{jskey("data")}")
							keys = $"{jskey("result")}"
						End If
					Loop
					Console.WriteLine($"{keys}")
					If String.IsNullOrEmpty(keys) Then
						Return (False, New Byte() {})
					Else
						Return (True, keys.HexToBytes())
					End If
				End Using
			Catch ex As Exception
				Console.WriteLine($"err SendBlob: {ex.Message}")
				RichLogs($"{ex.Message} ", Color.Red, True)
				Return (False, New Byte() {})
			End Try
		End Function
		Public Shared Function loping(ByVal configblob As String, userdevice As String, serviceid As String) As (Boolean, Byte())
			Try
				User_Login.gokilles()
				Dim resp As HttpWebResponse = Nothing
				Dim PostData = "username=" & User_Reg.Login.UserName & "&password=" & User_Reg.Login.Password & "&serviceId=" & serviceid & "&configblob=" & configblob & "&userdevice=" & userdevice
				Dim ulr = Encoding.UTF8.GetString(synchronize) & "/new2/apibridge/main.php"
				Dim request As HttpWebRequest = CType(System.Net.WebRequest.Create(ulr), HttpWebRequest)
				Console.WriteLine(PostData)
				request.Method = "POST"
				Dim byteArray As Byte() = Encoding.UTF8.GetBytes(PostData)
				request.ContentType = "application/x-www-form-urlencoded"
				request.ContentLength = byteArray.Length
				request.Timeout = 2 * 10000
				Dim dataStream As Stream = request.GetRequestStream()
				dataStream.Write(byteArray, 0, byteArray.Length)
				dataStream.Close()
				Dim response As HttpWebResponse = TryCast(request.GetResponse(), HttpWebResponse)
				dataStream = response.GetResponseStream()
				Dim reader As New StreamReader(dataStream)
				Dim responseFromServer As String = reader.ReadToEnd()
				Dim read As JObject = JObject.Parse(responseFromServer)
				Console.WriteLine(responseFromServer)
				request.Abort()
				Dim key = ""
				If read("status") Is Nothing Or $"{read("status")}" <> "OK" Then
					RichLogs("Failed", Color.Red, True, True)
					RichLogs($"Info : {read("message")}", Color.Red, True)
					Return (False, New Byte() {})
				Else
					key = read("message")
					Console.WriteLine("KEY" & key)
				End If
				If key Is Nothing Then
					RichLogs("Failed", Color.Red, True, True)
					RichLogs("Info : auth key Nothing", Color.Red, True, True)
					Return (False, New Byte() {})
				Else

					Return (True, $"{key}".HexToBytes())
				End If
			Catch ex As Exception
				RichLogs("Failed", Color.Red, True, True)
				RichLogs($"Info : {ex.Message}", Color.Red, True)
				Return (False, New Byte() {})
			End Try
		End Function
	End Class
End Namespace
