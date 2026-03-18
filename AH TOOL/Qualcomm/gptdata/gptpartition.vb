Namespace AH_Tools.Qualcomm.gptdata
	Public Class gptlist
		Public Shared active_a As Integer = 0
		Public Shared active_b As Integer = 0
		Public Shared gptpartlist As List(Of gptlist)
		Public Property partition As List(Of gptefi)
		Public Sub New(Optional ByVal partition As List(Of gptefi) = Nothing)
			Me.partition = partition
		End Sub
	End Class
	Public Class gptefi
		Public Shared uefi As List(Of gptefi)
		Public Property sector_size As Integer
		Public Property file_sector_offset As Integer
		Public Property filename As String
		Public Property label As String
		Public Property num_partition_sectors As String
		Public Property partofsingleimage As Boolean
		Public Property physical_partition_number As Integer
		Public Property readbackverify As Boolean
		Public Property size_in_KB As String
		Public Property sparse As Boolean
		Public Property start_byte_hex As String
		Public Property start_sector As String
		Public Property guid As Guid
		Public Sub New(ByVal sector_size As Integer, ByVal file_sector_offset As Integer, ByVal filename As String, ByVal label As String, ByVal num_partition_sectors As String, ByVal partofsingleimage As Boolean, ByVal physical_partition_number As Integer, ByVal readbackverify As Boolean, ByVal size_in_KB As String, ByVal sparse As Boolean, ByVal start_byte_hex As String, ByVal start_sector As String, ByVal guid As Guid)
			Me.sector_size = sector_size
			Me.file_sector_offset = file_sector_offset
			Me.filename = filename
			Me.label = label
			Me.num_partition_sectors = num_partition_sectors
			Me.partofsingleimage = partofsingleimage
			Me.physical_partition_number = physical_partition_number
			Me.readbackverify = readbackverify
			Me.size_in_KB = size_in_KB
			Me.sparse = sparse
			Me.start_byte_hex = start_byte_hex
			Me.start_sector = start_sector
			Me.guid = guid
		End Sub
	End Class
	Public Class rawxml
		Public Shared rows As New List(Of rawxml)()
		Public sector_size As String
		Public filename As String
		Public label As String
		Public addfile As String
		Public num_partition_sectors As String
		Public start_sector As String
		Public physical_partition_number As String
		Public filedata As String
		Public Sub New(ByVal sector_size As String, ByVal filename As String, ByVal label As String, ByVal addfile As String, ByVal num_partition_sectors As String, ByVal physical_partition_number As String, ByVal start_sector As String, ByVal filedata As String)
			Me.sector_size = sector_size
			Me.filename = filename
			Me.label = label
			Me.addfile = addfile
			Me.num_partition_sectors = num_partition_sectors
			Me.physical_partition_number = physical_partition_number
			Me.start_sector = start_sector
			Me.filedata = filedata
		End Sub
	End Class
	Public Class xmlrows
		Public Shared xmlrow As New List(Of xmlrows)()
		Public sector_size As String
		Public filename As String
		Public label As String
		Public num_partition_sectors As String
		Public physical_partition_number As String
		Public start_sector As String
		Public Sub New(ByVal sector_size As String, ByVal filename As String, ByVal label As String, ByVal num_partition_sectors As String, ByVal physical_partition_number As String, ByVal start_sector As String)
			Me.sector_size = sector_size
			Me.filename = filename
			Me.label = label
			Me.num_partition_sectors = num_partition_sectors
			Me.physical_partition_number = physical_partition_number
			Me.start_sector = start_sector
		End Sub
	End Class
End Namespace
