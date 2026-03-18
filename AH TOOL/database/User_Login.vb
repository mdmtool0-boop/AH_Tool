Imports System.IO
Imports System.Net
Imports System.Text
Imports AH_Tools.ColokToolUI
Public Class User_Login
	Public Shared Sub gokilles()
		For Each texts In New String() {"httpdebugger", "usbmonitor"}
			kill.KillBy_Name(texts)
		Next texts
	End Sub
	Public Shared Function Login_check(ByVal username As String, ByVal password As String) As Boolean
		Try
			Dim msg As String = ""
			gokilles()
			Dim PostData As String = String.Concat(New String() {"username=", username, "&password=", password})
			Dim request As WebRequest = WebRequest.Create(String.Concat(New String() {Encoding.UTF8.GetString(synchronize), "/source/api/login.php"}))
			request.Method = "POST"
			Dim byteArray() As Byte = Encoding.UTF8.GetBytes(PostData)
			request.ContentType = "application/x-www-form-urlencoded"
			request.ContentLength = byteArray.Length
			request.Timeout = 2 * 10000
			Dim requestStream As Stream = request.GetRequestStream()
			requestStream.Write(byteArray, 0, byteArray.Length)
			requestStream.Close()
			Using response As HttpWebResponse = TryCast(request.GetResponse(), HttpWebResponse)
				If response.StatusCode = HttpStatusCode.OK Then
					requestStream = response.GetResponseStream()
					Using streamReader As New StreamReader(requestStream)
						Do While Not streamReader.EndOfStream
							Dim text = streamReader.ReadLine()
							msg = text
							Console.WriteLine(text)
							If text.Contains("ID:") Then
								User_Reg.Login.Userid = text.Substring(text.IndexOf(":") + 2)
							End If
							If text.Contains("username:") Then
								User_Reg.Login.UserName = text.Substring(text.IndexOf(":") + 2)
							End If
							If text.Contains("email:") Then
								User_Reg.Login.Email = text.Substring(text.IndexOf(":") + 2)
							End If
							If text.Contains("password:") Then
								User_Reg.Login.Password = text.Substring(text.IndexOf(":") + 2)
							End If
							If text.Contains("hwid:") Then
								User_Reg.Login.HWid = text.Substring(text.IndexOf(":") + 2)
							End If
							If text.Contains("last:") Then
								User_Reg.Login.Last = text.Substring(text.IndexOf(":") + 2)
							End If
							If text.Contains("time:") Then
								User_Reg.Login.Starttime = text.Substring(text.IndexOf(":") + 2)
							End If
							If text.Contains("expired:") Then
								User_Reg.Login.Experied = text.Substring(text.IndexOf(":") + 2)
							End If
							If text.Contains("credit:") Then
								User_Reg.Login.Credit = Double.Parse(text.Substring(text.IndexOf(":") + 2), System.Globalization.CultureInfo.InvariantCulture)
							End If
							If text.Contains("state:") Then
								User_Reg.Login.State = text.Substring(text.IndexOf(":") + 2)
							End If
							If text.Contains("status:") Then
								User_Reg.Login.Status = text.Substring(text.IndexOf(":") + 2)
							End If
						Loop
					End Using
				End If
			End Using
			If User_Reg.Login.Status = "success" Then
				Return True
			Else
				User_Reg.Login.Status = msg
				Return False
			End If
		Catch err As Exception
			User_Reg.Login.Status = err.Message
			Return False
		End Try
	End Function
	Shared Function Reset_HWID(ByVal email As String, ByVal id As String, ByVal newhwid As String) As Boolean
		Dim getheth As Boolean = False
		Try
			gokilles()
			Dim PostData As String = String.Concat(New String() {"username=", email, "&id=", id, "&newhwid=", newhwid})
			Dim request As WebRequest = WebRequest.Create(String.Concat(New String() {Encoding.UTF8.GetString(synchronize), "/source/api/reset_hwid.php"}))
			request.Method = "POST"
			Dim byteArray() As Byte = Encoding.UTF8.GetBytes(PostData)
			request.ContentType = "application/x-www-form-urlencoded"
			request.ContentLength = byteArray.Length
			request.Timeout = 2 * 10000
			Dim dataStream As Stream = request.GetRequestStream()
			dataStream.Write(byteArray, 0, byteArray.Length)
			dataStream.Close()
			Dim response As WebResponse = request.GetResponse()
			dataStream = response.GetResponseStream()
			Dim reader As New StreamReader(dataStream)
			Do While Not reader.EndOfStream
				Dim line = reader.ReadLine()
				User_Reg.Login.Status = line
				If line = "filed" Then
					Return False
				End If
				getheth = True
			Loop
			reader.Close()
		Catch ex As Exception
			Throw New Exception(ex.Message)
		End Try
		Return getheth
	End Function
	Shared Function Update_last(ByVal email As String, ByVal password As String) As Boolean
		Dim getheth As Boolean = False
		Try
			gokilles()
			Dim PostData As String = String.Concat(New String() {"username=", email, "&password=", password})
			Dim request As WebRequest = WebRequest.Create(String.Concat(New String() {Encoding.UTF8.GetString(synchronize), "/source/api/update_last.php"}))
			request.Method = "POST"
			Dim byteArray() As Byte = Encoding.UTF8.GetBytes(PostData)
			request.ContentType = "application/x-www-form-urlencoded"
			request.ContentLength = byteArray.Length
			request.Timeout = 2 * 10000
			Dim dataStream As Stream = request.GetRequestStream()
			dataStream.Write(byteArray, 0, byteArray.Length)
			dataStream.Close()
			Dim response As WebResponse = request.GetResponse()
			dataStream = response.GetResponseStream()
			Dim reader As New StreamReader(dataStream)
			Do While Not reader.EndOfStream
				Dim line = reader.ReadLine()
				User_Reg.Login.Status = line
				If line = "filed" Then
					Return False
				End If
				getheth = True
			Loop
			reader.Close()
		Catch ex As Exception
			Throw New Exception(ex.Message)
		End Try
		Return getheth
	End Function
	Public Shared Function sendBanned(ByVal email As String, ByVal text As String) As Boolean
		Dim getheth As Boolean = False
		Try
			gokilles()
			Dim PostData As String = String.Concat(New String() {"username=", email, "&text=", text})
			Dim request As WebRequest = WebRequest.Create(String.Concat(New String() {Encoding.UTF8.GetString(synchronize), "/source/api/banned.php"}))
			request.Method = "POST"
			Dim byteArray() As Byte = Encoding.UTF8.GetBytes(PostData)
			request.ContentType = "application/x-www-form-urlencoded"
			request.ContentLength = byteArray.Length
			request.Timeout = 2 * 10000
			Dim dataStream As Stream = request.GetRequestStream()
			dataStream.Write(byteArray, 0, byteArray.Length)
			dataStream.Close()
			Dim response As WebResponse = request.GetResponse()
			dataStream = response.GetResponseStream()
			Dim reader As New StreamReader(dataStream)
			Do While Not reader.EndOfStream
				Dim line = reader.ReadLine()
				User_Reg.Login.Status = line
				If line = "filed" Then
					Return False
				End If
				getheth = True
			Loop
			reader.Close()
		Catch ex As Exception
			Throw New Exception(ex.Message)
		End Try
		Return getheth
	End Function

	Public Shared Function Check_Server(ByVal username As String, ByVal password As String) As Boolean
		Try
			gokilles()
			Dim msg As String = ""
			User_Reg.Login.Status = Nothing
			Dim PostData As String = String.Concat(New String() {"username=", username, "&password=", password})
			Dim request As WebRequest = WebRequest.Create(String.Concat(New String() {Encoding.UTF8.GetString(synchronize), "/source/api/cek_login.php"}))
			request.Method = "POST"
			Dim byteArray() As Byte = Encoding.UTF8.GetBytes(PostData)
			request.ContentType = "application/x-www-form-urlencoded"
			request.ContentLength = byteArray.Length
			request.Timeout = 2 * 10000
			Dim requestStream As Stream = request.GetRequestStream()
			requestStream.Write(byteArray, 0, byteArray.Length)
			requestStream.Close()
			Using response As HttpWebResponse = TryCast(request.GetResponse(), HttpWebResponse)
				If response.StatusCode = HttpStatusCode.OK Then
					requestStream = response.GetResponseStream()
					Using streamReader As New StreamReader(requestStream)
						Do While Not streamReader.EndOfStream
							Dim text = streamReader.ReadLine()
							msg = text
							If text.Contains("ID:") Then
								User_Reg.Login.Userid = text.Substring(text.IndexOf(":") + 2)
							End If
							If text.Contains("username:") Then
								User_Reg.Login.UserName = text.Substring(text.IndexOf(":") + 2)
							End If
							If text.Contains("email:") Then
								User_Reg.Login.Email = text.Substring(text.IndexOf(":") + 2)
							End If
							If text.Contains("password:") Then
								User_Reg.Login.Password = text.Substring(text.IndexOf(":") + 2)
							End If
							If text.Contains("hwid:") Then
								User_Reg.Login.HWid = text.Substring(text.IndexOf(":") + 2)
							End If
							If text.Contains("last:") Then
								User_Reg.Login.Last = text.Substring(text.IndexOf(":") + 2)
							End If
							If text.Contains("time:") Then
								User_Reg.Login.Starttime = text.Substring(text.IndexOf(":") + 2)
							End If
							If text.Contains("expired:") Then
								User_Reg.Login.Experied = text.Substring(text.IndexOf(":") + 2)
							End If
							If text.Contains("credit:") Then
								User_Reg.Login.Credit = Double.Parse(text.Substring(text.IndexOf(":") + 2), System.Globalization.CultureInfo.InvariantCulture)
							End If
							If text.Contains("status:") Then
								User_Reg.Login.Status = text.Substring(text.IndexOf(":") + 2)
							End If
						Loop
					End Using
				End If
			End Using
			Dim ExpiryDate As Date = User_Reg.Login.Experied
			If Not User_Reg.Login.Status = "success" Then
				RichLogs($"Failed", Color.Red, True, True)
				RichLogs($"Info : Internet Is Low! status :" & msg, Color.Red, True, True)
				Return False
			End If
			If User_Reg.Login.HWid = Main.MyHWID Then
				If Not User_Login.Update_last(User_Reg.Login.UserName, password) Then
					RichLogs($"Failed", Color.Red, True, True)
					RichLogs($"Info : Update Last Time Failed!", Color.Red, True, True)
					Return False
				Else
					If ExpiryDate < DateTime.Now Then
						RichLogs($"Failed", Color.Red, True, True)
						RichLogs($"Info : Account Expired :" & User_Reg.Login.Experied, Color.Red, True, True)
						Return False
					Else
						Return True
					End If
				End If
			Else
				Dim loginsekarang As Date = User_Reg.Login.Last
				If loginsekarang.ToString("d/MM/yyyy H") = DateTime.Now.ToString("d/MM/yyyy H") Then
					RichLogs($"Failed", Color.Red, True, True)
					RichLogs($"Info : Your account is logged in at " & loginsekarang.ToString("H:m:ss"), Color.Red, True, True)
					Return False
				End If
				If Reset_HWID(User_Reg.Login.UserName, User_Reg.Login.Userid, Main.MyHWID) Then
					If User_Reg.Login.Status = "filed" Then
						RichLogs($"Failed", Color.Red, True, True)
						RichLogs($"Info : Internet Is Low! status:" & User_Reg.Login.Status, Color.Red, True, True)
						Return False
					End If
					If Not Update_last(User_Reg.Login.UserName, password) Then
						RichLogs($"Failed", Color.Red, True, True)
						RichLogs($"Info : Update Last Time Failed!", Color.Red, True, True)
						Return False
					Else
						If ExpiryDate < DateTime.Now Then
							RichLogs($"Failed", Color.Red, True, True)
							RichLogs($"Info : Account Expired :" & User_Reg.Login.Experied, Color.Red, True, True)
							Return False
						Else
							Return True
						End If
					End If
				Else
					RichLogs($"Failed", Color.Red, True, True)
					RichLogs($"Info : Failed to reset HWID!", Color.Red, True, True)
					Return False
				End If
			End If
			RichLogs($"Failed", Color.Red, True, True)
			RichLogs($"Info : Internet Is Low! status:" & User_Reg.Login.Status, Color.Red, True, True)
			Return False
		Catch err As Exception
			User_Reg.Login.Status = err.Message
			RichLogs($"Failed", Color.Red, True, True)
			RichLogs($"Info : " & User_Reg.Login.Status, Color.Red, True, True)
			Return False
		End Try
		Return False
	End Function
	Public Shared Function Send_Ver(ByVal maile As String, ByVal token As String) As Boolean
		Dim getheth As Boolean = False
		Try
			Dim PostData As String = String.Concat(New String() {"email=", maile, "&code=", token})
			Dim request As WebRequest = WebRequest.Create(String.Concat(New String() {Encoding.UTF8.GetString(synchronize), "/source/api/send_otp.php"}))
			request.Method = "POST"
			Dim byteArray() As Byte = Encoding.UTF8.GetBytes(PostData)
			request.ContentType = "application/x-www-form-urlencoded"
			request.ContentLength = byteArray.Length
			request.Timeout = 2 * 10000
			Dim dataStream As Stream = request.GetRequestStream()
			dataStream.Write(byteArray, 0, byteArray.Length)
			dataStream.Close()
			Dim response As WebResponse = request.GetResponse()
			dataStream = response.GetResponseStream()
			Dim reader As New StreamReader(dataStream)
			Do While Not reader.EndOfStream
				Dim line = reader.ReadLine()
				User_Reg.Login.Status = line
				getheth = True
			Loop
			reader.Close()
		Catch ex As Exception
			Throw New Exception(ex.Message)
		End Try
		Return getheth
	End Function
	Public Shared Function Reset_Password(ByVal email As String, ByVal password As String) As Boolean
		Dim getheth As Boolean = False
		Try
			Dim PostData As String = String.Concat(New String() {"email=", email, "&password=", password})
			Dim request As WebRequest = WebRequest.Create(String.Concat(New String() {Encoding.UTF8.GetString(synchronize), "/source/api/reset_password.php"}))
			request.Method = "POST"
			Dim byteArray() As Byte = Encoding.UTF8.GetBytes(PostData)
			request.ContentType = "application/x-www-form-urlencoded"
			request.ContentLength = byteArray.Length
			request.Timeout = 2 * 10000
			Dim dataStream As Stream = request.GetRequestStream()
			dataStream.Write(byteArray, 0, byteArray.Length)
			dataStream.Close()
			Dim response As WebResponse = request.GetResponse()
			dataStream = response.GetResponseStream()
			Dim reader As New StreamReader(dataStream)
			Do While Not reader.EndOfStream
				Dim line = reader.ReadLine()
				User_Reg.Login.Status = line
				getheth = True
			Loop
			reader.Close()
		Catch ex As Exception
			Throw New Exception(ex.Message)
		End Try
		Return getheth
	End Function
	Public Shared Function AccondId00(ByVal usernama As String, ByVal maile As String, ByVal pasword As String, ByVal hwid As String) As Boolean
		Try
			gokilles()
			Dim PostData As String = String.Concat(New String() {"username=", usernama, "&email=", maile, "&password=", pasword, "&hwid=", hwid})
			Dim request As WebRequest = WebRequest.Create(String.Concat(New String() {Encoding.UTF8.GetString(synchronize), "/source/api/register.php"}))
			request.Method = "POST"
			Dim byteArray() As Byte = Encoding.UTF8.GetBytes(PostData)
			request.ContentType = "application/x-www-form-urlencoded"
			request.ContentLength = byteArray.Length
			request.Timeout = 2 * 10000
			Dim dataStream As Stream = request.GetRequestStream()
			dataStream.Write(byteArray, 0, byteArray.Length)
			dataStream.Close()
			Dim response As WebResponse = request.GetResponse()
			dataStream = response.GetResponseStream()
			Dim reader As New StreamReader(dataStream)
			Do While Not reader.EndOfStream
				Dim line = reader.ReadLine()
				User_Reg.Login.Status = line
				If line = "filed" Then
					Return False
				End If
			Loop
			reader.Close()
			Return True
		Catch ex As Exception
			Return False
		End Try
	End Function

End Class
