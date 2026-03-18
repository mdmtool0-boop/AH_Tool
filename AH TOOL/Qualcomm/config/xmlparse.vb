Imports System.Text
Imports System.Xml
Imports adblib

Namespace AH_Tools.Qualcomm.config
	Public Class xmlparse
		Public Function xmlrespons(ByVal input() As Byte) As Dictionary(Of String, String)
			Dim lines = Encoding.UTF8.GetString(input).Split(New String() {"<?xml"}, StringSplitOptions.RemoveEmptyEntries)
			Dim content = New Dictionary(Of String, String)()
			For Each line In lines
				If Not String.IsNullOrEmpty(line) Then
					Try
						Dim parser As New XmlDocument()
						parser.LoadXml($"<?xml{line.Replace("INFO: ", "")}")
						For Each atype As XmlNode In parser.DocumentElement.GetElementsByTagName("response")
							For Each fileid As XmlAttribute In atype.Attributes
								content(fileid.Name) = fileid.Value
							Next fileid
						Next atype
					Catch err As Exception
						Console.WriteLine($"xmlrespons error:{err.Message}")
						Return Nothing
					End Try
				End If
			Next line
			Return content
		End Function
		Public Function getlog(ByVal input() As Byte) As List(Of String)
			Dim data = New List(Of String)()
			Dim lines = Encoding.UTF8.GetString(input).Split(New String() {"<?xml"}, StringSplitOptions.RemoveEmptyEntries)
			For Each line In lines
				If Not String.IsNullOrEmpty(line) Then
					Try
						Dim parser = New XmlDocument()
						parser.LoadXml($"<?xml{line.Replace("INFO: ", "")}")
						For Each node As XmlNode In parser.DocumentElement.GetElementsByTagName("log")
							data.Add(node.Attributes("value").Value)
						Next node
					Catch err As Exception
						Console.WriteLine($"getlog error:{err.Message}")
						Exit For
					End Try
				End If
			Next line
			Return data
		End Function

		Public Function siglog(ByVal input() As Byte) As (Boolean, String)
			Dim value As String = String.Empty
			Dim ack As Boolean = False
			Dim lines = Encoding.UTF8.GetString(input).Split(New String() {"<?xml"}, StringSplitOptions.RemoveEmptyEntries)
			For Each line In lines
				If Not String.IsNullOrEmpty(line) Then
					Try
						Dim parser = New XmlDocument()
						parser.LoadXml($"<?xml{line}")
						For Each node As XmlNode In parser.DocumentElement.GetElementsByTagName("sig")
							Console.WriteLine($"1: {node.Attributes("value").Value}")
							value = node.Attributes("value").Value
						Next node
						For Each node As XmlNode In parser.DocumentElement.GetElementsByTagName("response")
							Console.WriteLine($"-2: {node.Attributes("value").Value}")
							ack = node.Attributes("value").Value = "ACK"
						Next node
					Catch err As Exception
						Console.WriteLine($"getlog error:{err.Message}")
						Exit For
					End Try
				End If
			Next line
			Return (ack, value)
		End Function
		Public Function finddata(ByVal input() As Byte) As Byte()
			Dim patches = New List(Of String)() From {"<response value=""ACK"" rawmode=""true"" />", "</data>"}
			For i As Integer = 0 To patches.Count - 1
				Dim value = Encoding.UTF8.GetBytes(patches(i))
				Dim startidx = input.IndexOf(value)
				If startidx <> -1 Then
					input = input.Skip(startidx + value.Length).ToArray()
				End If
			Next i
			Return input
		End Function
		Public Function findxml(ByVal input() As Byte) As Byte()
			input = input.ToArray()
			Dim patches = New List(Of String)() From {"<response value=""ACK"" rawmode=""true"" />", "</data>"}
			For i As Integer = 0 To patches.Count - 1
				Dim value = Encoding.UTF8.GetBytes(patches(i))
				Dim startidx = input.IndexOf(value)
				If startidx <> -1 Then
					input = input.Skip(startidx + value.Length).ToArray()
				End If
				Dim latesresp = Encoding.UTF8.GetBytes("<?xml version=""1.0"" encoding=""UTF-8"" ?>")
				Dim lastidx = input.IndexOf(latesresp)
				If lastidx <> -1 Then
					input = input.Take(lastidx).ToArray()
				End If
			Next i
			Return input
		End Function
	End Class
End Namespace
