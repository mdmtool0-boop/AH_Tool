Imports System.Xml

Namespace AH_Tools.Qualcomm.config
	Public Class FIREHOSE_RESPONSE_PACKET
		Public logBufNodes As IList(Of XmlNode)
		Public logNodes As IList(Of XmlNode)
		Public responseNode As Object
		Public success As Boolean
	End Class
	Public Structure SPARSE_HEADER
		Public dwMagic As Integer
		Public wVerMajor As Short
		Public wVerMinor As Short
		Public wSparseHeaderSize As Short
		Public wChunkHeaderSize As Short
		Public dwBlockSize As Integer
		Public dwTotalBlocks As Integer
		Public dwTotalChunks As Integer
		Public dwImageChecksum As Integer
	End Structure
	Public Structure CHUNK_HEADER
		Public wChunkType As Short
		Public dwChunkSize As Integer
		Public dwTotalSize As Integer
	End Structure
	Public Structure FIREHOSE_CONFIG
		Public Version As Integer
		Public MemoryName As String
		Public SkipWrite As Integer
		Public SkipStorageInit As Integer
		Public ZLPAwareHost As Integer
		Public ActivePartition As Integer
		Public MaxPayloadSizeToTargetInBytes As Integer
		Public AckRawDataEveryNumPackets As Integer
		Public MaxPayloadSizeFromTargetInBytes As Integer
	End Structure
	Public Class firehose_pkt
		Public Function pkt_fhConfigs(ByVal MemName As String) As String
			Dim config As New FIREHOSE_CONFIG With {
				.Version = 4,
				.MemoryName = MemName,
				.SkipWrite = 0,
				.ZLPAwareHost = 1,
				.SkipStorageInit = 0,
				.ActivePartition = 0,
				.AckRawDataEveryNumPackets = 1,
				.MaxPayloadSizeToTargetInBytes = 1048576,
				.MaxPayloadSizeFromTargetInBytes = 8192
			}
			Dim s = $"<?xml version=""1.0""?><data><configure MemoryName=""{config.MemoryName}"" ZLPAwareHost=""{config.ZLPAwareHost}"" SkipStorageInit=""{config.SkipStorageInit}"" SkipWrite=""{config.SkipWrite}"" MaxPayloadSizeToTargetInBytes=""{config.MaxPayloadSizeToTargetInBytes}"""
			Return String.Format("<?xml version=""1.0""?><data><configure MemoryName=""{0}"" ZLPAwareHost=""{1}"" SkipStorageInit=""{2}"" SkipWrite=""{3}"" MaxPayloadSizeToTargetInBytes=""{4}""/></data>", New Object() {config.MemoryName, config.ZLPAwareHost, config.SkipStorageInit, config.SkipWrite.ToString(), config.MaxPayloadSizeToTargetInBytes})
		End Function
		Public Function pkt_fhConfig_(ByVal MemName As String) As String
			Dim config As New FIREHOSE_CONFIG With {
				.Version = 4,
				.MemoryName = MemName,
				.SkipWrite = 0,
				.ZLPAwareHost = 1,
				.SkipStorageInit = 0,
				.ActivePartition = 0,
				.AckRawDataEveryNumPackets = 1,
				.MaxPayloadSizeToTargetInBytes = 1048576,
				.MaxPayloadSizeFromTargetInBytes = 8192
			}
			Return $"<?xml version = ""1.0"" ?><data>.<configure MemoryName=""{MemName}""  ZLPAwareHost=""{config.ZLPAwareHost}"" SkipStorageInit=""{config.SkipStorageInit}"" SkipWrite=""{config.SkipWrite}"" MaxPayloadSizeToTargetInBytes=""{config.MaxPayloadSizeToTargetInBytes}""/></data>"
		End Function
		Public Function pkt_fhConfig(ByVal MemName As String) As String
			Dim fIREHOSE_CONFIG As New FIREHOSE_CONFIG With {
				.Version = 4,
				.MemoryName = MemName,
				.SkipWrite = 0,
				.ZLPAwareHost = 1,
				.SkipStorageInit = 0,
				.ActivePartition = 0,
				.MaxPayloadSizeToTargetInBytes = 16384,
				.AckRawDataEveryNumPackets = 1
			}
			Return $"<?xml version = ""1.0""?><data><configure MemoryName=""{fIREHOSE_CONFIG.MemoryName}"" ZLPAwareHost=""{fIREHOSE_CONFIG.ZLPAwareHost}"" SkipStorageInit=""{fIREHOSE_CONFIG.SkipStorageInit}"" SkipWrite=""{fIREHOSE_CONFIG.SkipWrite}"" MaxPayloadSizeToTargetInBytes=""{fIREHOSE_CONFIG.MaxPayloadSizeToTargetInBytes}""/></data>"
		End Function
		Public Function pkt_sha26diggest(ByVal sectorsize As String, ByVal NumPartitionSector As String, ByVal StartSector As String, ByVal PhysicalPartition As String) As String
			Return String.Format("<?xml version=""1.0"" ?><data><getsha256digest SECTOR_SIZE_IN_BYTES=""{0}"" num_partition_sectors=""{1}"" start_sector=""{2}"" physical_partition_number=""{3}""/></data>", sectorsize, NumPartitionSector, StartSector, PhysicalPartition)
		End Function
		Public Function pkt_setAckRaw(ByVal val As Integer) As String
			Return String.Format("<?xml version=""1.0"" ?><data><configure AckRawData=""{0}""/></data>", val)
		End Function


		Public skipauth() As String = {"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"}
		Public Function pkt_peekMem(ByVal address64 As UInteger, ByVal size As Integer) As String
			Return String.Format(" <?xml version=""1.0"" ?><data><peek address64=""{0}"" SizeInBytes=""{1}""/></data>", address64, size)
		End Function

		Public Function pkt_storage(ByVal drive As Integer) As String
			Return $"<?xml version=""1.0"" ?><data><getStorageInfo physical_partition_number=""{drive}""/></data>"
		End Function

		Public Function pkt_ProgramUFS(ByVal nPartSectors As Integer, ByVal fileName As String, ByVal startSector As Integer, ByVal lun As Integer) As String
			Return String.Format(" <?xml version=""1.0"" ?><data><program SECTOR_SIZE_IN_BYTES=""4096"" filename=""{0}"" num_partition_sectors=""{1}"" physical_partition_number=""0"" start_sector=""{2}""/></data>", fileName, nPartSectors, lun.ToString())
		End Function
		Public Function pkt_ping() As String
			Return "<?xml version=""1.0"" ?><data><nop verbose=""0""  value=""ping""/></data>"
		End Function
		Public Function bootconfig() As String
			Return "<?xml version=""1.0"" ?><data><setbootablestoragedrive value=""0"" /></data>"
		End Function
		Public Function reqauth() As String
			Return "<?xml version=""1.0"" ?><data><sig TargetName=""req"" verbose=""1"" /></data>"
		End Function
		Public Function setbootablestorage(ByVal value As Integer) As String
			Return $"<?xml version=""1.0"" ?><data><setbootablestoragedrive verbose=""{value}""  value=""1""/></data>"
		End Function
		Public Function pkt_readSecBoot() As String
			Return "<?xml version=""1.0"" ?><data><getSecureBootStatus/></data>"
		End Function

		Public Function pkt_readSerialNumber() As String
			Return "<?xml version=""1.0"" ?><data><getserialnum /></data>"
		End Function

		Public Function pkt_readimei() As String
			Return "<?xml version=""1.0"" ?><data><readIMEI len=""32""/></data>"
		End Function
		Public Function sign() As String
			Return "<?xml version=""1.0"" ?><data> <sig TargetName=""sig"" size_in_bytes=""256"" verbose=""1""/></data>"
		End Function

		Public Function pkt_sendnop() As String
			Return "<?xml version=""1.0"" ?><data><nop /></data>"
		End Function

		Public Function pkt_sendreset() As String
			Return "<?xml version=""1.0"" ?><data><power value=""reset""/></data>"
		End Function
		Public Function pkt_tag() As String
			Return "<?xml version=""1.0"" ?><data> <poke SizeInBytes=""4"" address64=""0x08062F04"" value=""1""/></data>"
		End Function
		Public Function pkt_read(ByVal sector_size As Integer, ByVal num_partition_sectors As Integer, ByVal physical_partition_number As Integer, ByVal start_sector As String) As String
			Return $"<?xml version = ""1.0""?><data><read SECTOR_SIZE_IN_BYTES=""{sector_size}"" num_partition_sectors=""{num_partition_sectors}"" physical_partition_number=""{physical_partition_number}"" start_sector=""{start_sector}""/></data>"
		End Function

		Public Function pkt_programer(ByVal sector_size As Integer, ByVal num_partition_sectors As Long, ByVal physical_partition_number As Long, ByVal start_sector As String) As String
			Return $"<?xml version = ""1.0""?><data><program SECTOR_SIZE_IN_BYTES=""{sector_size}"" file_sector_offset=""0"" num_partition_sectors=""{num_partition_sectors}"" physical_partition_number=""{physical_partition_number}"" start_sector=""{start_sector}""/></data>"
		End Function
		Public Function pkt_program(ByVal sector_size As String, ByVal num_partition_sectors As String, ByVal physical_partition_number As String, ByVal start_sector As String) As String
			Return $"<?xml version = ""1.0""?><data><program SECTOR_SIZE_IN_BYTES=""{sector_size}"" file_sector_offset=""0"" num_partition_sectors=""{num_partition_sectors}"" physical_partition_number=""{physical_partition_number}"" start_sector=""{start_sector}""/></data>"
		End Function
		Public Function pkt_erase(ByVal sector_size As String, ByVal num_partition_sectors As String, ByVal physical_partition_number As String, ByVal start_sector As String) As String
			Return $"<?xml version = ""1.0""?><data><erase SECTOR_SIZE_IN_BYTES=""{sector_size}"" file_sector_offset=""0"" num_partition_sectors=""{num_partition_sectors}"" physical_partition_number=""{physical_partition_number}"" start_sector=""{start_sector}""/></data>"
		End Function
		Public Function pkt_patch(ByVal sector_size As String, ByVal byte_offset As String, ByVal filename As String, ByVal physical_partition_number As String, ByVal size_in_bytes As String, ByVal start_sector As String, ByVal value As String, ByVal what As String) As String
			Return $"<?xml version = ""1.0""?><data><patch SECTOR_SIZE_IN_BYTES=""{sector_size}"" byte_offset=""{byte_offset}"" filename=""{filename}"" physical_partition_number=""{physical_partition_number}"" size_in_bytes=""{size_in_bytes}"" start_sector=""{start_sector}"" value=""{value}"" what=""{what}""/></data>"
		End Function
	End Class
End Namespace

