Imports System.IO
Imports System.Xml

Namespace AH_Tools.Mediatek
	Public Class mtkx
		Public Shared pathscatter As String = String.Empty
		Public Shared listmtk As New List(Of mtkx)()
		Public Partition_index As String
		Public Partition_name As String
		Public File_name As String
		Public Is_download As String
		Public Type As String
		Public Linear_start_addr As String
		Public Partition_size As String
		Public boundary_check As String
		Public is_reserved As String
		Public operation_type As String
		Public Is_upgradable As String
		Public Region As String
		Public Sub New(ByVal Partition_index As String, ByVal Partition_name As String, ByVal File_name As String, ByVal Is_download As String, ByVal Type As String, ByVal Linear_start_addr As String, ByVal Partition_size As String, ByVal Region As String, ByVal boundary_check As String, ByVal is_reserved As String, ByVal operation_type As String, ByVal Is_upgradable As String)
			Me.Partition_index = Partition_index
			Me.Partition_name = Partition_name
			Me.File_name = File_name
			Me.Is_download = Is_download
			Me.Type = Type
			Me.Linear_start_addr = Linear_start_addr
			Me.Partition_size = Partition_size
			Me.Region = Region
			Me.boundary_check = boundary_check
			Me.is_reserved = is_reserved
			Me.operation_type = operation_type
			Me.Is_upgradable = Is_upgradable
		End Sub
	End Class
	Public Class mtkxml
		Private Shared xmlpatch As String = String.Empty
		Public Shared Property platform As String
		Public Shared Property storage As String
		Private Shared Function IsSupport(ByVal datafile As String, Optional ByVal storages As String = "EMMC") As Boolean
			Dim result As Boolean = False
			Dim texts As String = File.ReadAllText(datafile).Replace("- partition_index:", "+ partition_index:")
			If texts.Contains("<?xml") Then
				xmlpatch = "<?xml version=""1.0"" encoding=""utf-8""?>" & vbLf
				xmlpatch &= "<data>" & vbLf
				If texts.Contains("name=""UFS""") Or texts.Contains($"<storage>UFS") Then
					storages = "UFS"
				End If
				Dim xmlreader As XmlReader = XmlReader.Create(datafile)
				Do While xmlreader.Read()
					If xmlreader.NodeType = XmlNodeType.Element Then
						If xmlreader.Name = "platform" Then
							platform = xmlreader.ReadInnerXml()
							result = True
						End If
						If xmlreader.Name = "storage_type" Then
							storage = xmlreader.GetAttribute("name")
							Console.WriteLine($"storage = {storage}")
						End If
						If xmlreader.Name = "storage" Then
							Dim str = xmlreader.ReadInnerXml()
							If str = storages Then
								storage = str
								Console.WriteLine($"storage = {storage}")
							End If
						End If
						If storage = storages Then
							If xmlreader.Name = "partition_index" Then
								xmlpatch &= String.Format(vbTab & "<program partition_index=""{0}"" ", xmlreader.GetAttribute("name").Replace("SYS", ""))
							ElseIf xmlreader.Name = "partition_name" Then
								xmlpatch &= $"partition_name=""{xmlreader.ReadInnerXml()}"" "
							ElseIf xmlreader.Name = "file_name" Then
								xmlpatch &= $"file_name=""{xmlreader.ReadInnerXml().Replace("NONE", "").Replace("none", "")}"" "
							ElseIf xmlreader.Name = "is_download" Then
								xmlpatch &= $"is_download=""{xmlreader.ReadInnerXml()}"" "
							ElseIf xmlreader.Name = "type" Then
								xmlpatch &= $"type=""{xmlreader.ReadInnerXml()}"" "
							ElseIf xmlreader.Name = "linear_start_addr" Then
								xmlpatch &= $"linear_start_addr=""{xmlreader.ReadInnerXml()}"" "
							ElseIf xmlreader.Name = "partition_size" Then
								xmlpatch &= $"partition_size=""{xmlreader.ReadInnerXml()}"" "
							ElseIf xmlreader.Name = "boundary_check" Then
								xmlpatch &= $"boundary_check=""{xmlreader.ReadInnerXml()}"" "
							ElseIf xmlreader.Name = "is_reserved" Then
								xmlpatch &= $"is_reserved=""{xmlreader.ReadInnerXml()}"" "
							ElseIf xmlreader.Name = "operation_type" Then
								xmlpatch &= $"operation_type=""{xmlreader.ReadInnerXml()}"" "
							ElseIf xmlreader.Name = "is_upgradable" Then
								xmlpatch &= String.Format("is_upgradable=""{0}""/>" & vbLf, xmlreader.ReadInnerXml())
							End If
						End If
					End If
				Loop
				xmlpatch &= "</data>"
				Return result
			Else
				xmlpatch = "<?xml version=""1.0"" encoding=""utf-8""?>" & vbLf
				xmlpatch &= "<data>" & vbLf
				If texts.Contains("storage_type: UFS") Or texts.Contains("storage: UFS") Then
					storages = "UFS"
				End If
				Using reader As New StringReader(texts)
					Do While reader.Peek() <> -1
						Dim text As String = reader.ReadLine()
						If text.Contains("platform:") Then
							platform = text.Substring(text.IndexOf(":") + 2).Replace(" ", "").ToUpper()
							result = True
						End If
						If text.Contains($"storage_type: {storages}") Or text.Contains($"storage: {storages}") Then
							storage = text.Substring(text.IndexOf(":") + 2).Replace(" ", "").ToUpper()
							Console.WriteLine($"storage = {storage}")
						End If
						If storage = storages Then
							If text.Contains("partition_index") Then
								xmlpatch &= $" <program partition_index=""{text.Substring(text.IndexOf(":") + 2).Replace("SYS", "")}"" "
							ElseIf text.Contains("partition_name") Then
								xmlpatch &= $"partition_name=""{text.Substring(text.IndexOf(":") + 2)}"" "
							ElseIf text.Contains("file_name") Then
								xmlpatch &= $"file_name=""{text.Substring(text.IndexOf(":") + 2).Replace("NONE", "").Replace("none", "")}"" "
							ElseIf text.Contains("is_download") Then
								xmlpatch &= $"is_download=""{text.Substring(text.IndexOf(":") + 2)}"" "
							ElseIf text.Contains("type") Then
								xmlpatch &= $"type=""{text.Substring(text.IndexOf(":") + 2)}"" "
							ElseIf text.Contains("linear_start_addr") Then
								xmlpatch &= $"linear_start_addr=""{text.Substring(text.IndexOf(":") + 2)}"" "
							ElseIf text.Contains("partition_size") Then
								xmlpatch &= $"partition_size=""{text.Substring(text.IndexOf(":") + 2)}""/>"
							ElseIf text.Contains("boundary_check") Then
								xmlpatch &= $"boundary_check=""{text.Substring(text.IndexOf(":") + 2)}""/>"
							ElseIf text.Contains("is_reserved") Then
								xmlpatch &= $"is_reserved=""{text.Substring(text.IndexOf(":") + 2)}""/>"
							ElseIf text.Contains("operation_type") Then
								xmlpatch &= $"operation_type=""{text.Substring(text.IndexOf(":") + 2)}""/>"
							ElseIf text.Contains("is_upgradable") Then
								xmlpatch &= $"is_upgradable=""{text.Substring(text.IndexOf(":") + 2)}""/>"
							End If
						End If
					Loop
				End Using
				xmlpatch &= "</data>"
				Return result
			End If
		End Function
		Public Shared Function ScatterTable(ByVal scatterfile As String) As List(Of mtkx)
			If Not IsSupport(scatterfile) Then
				Return New List(Of mtkx)
			End If
			Dim list As New List(Of mtkx)()
			Dim xmlTextReader As New XmlTextReader(New StringReader(xmlpatch))
			Do While xmlTextReader.Read()
				If xmlTextReader.NodeType = XmlNodeType.Element AndAlso xmlTextReader.Name = "program" Then
					list.Add(New mtkx(xmlTextReader.GetAttribute("partition_index"), xmlTextReader.GetAttribute("partition_name"), xmlTextReader.GetAttribute("file_name"), xmlTextReader.GetAttribute("is_download"), xmlTextReader.GetAttribute("type"), xmlTextReader.GetAttribute("linear_start_addr"), xmlTextReader.GetAttribute("partition_size"), xmlTextReader.GetAttribute("region"), xmlTextReader.GetAttribute("boundary_check"), xmlTextReader.GetAttribute("is_reserved"), xmlTextReader.GetAttribute("operation_type"), xmlTextReader.GetAttribute("is_upgradable")))
				End If
			Loop
			Return list
		End Function
	End Class
End Namespace
