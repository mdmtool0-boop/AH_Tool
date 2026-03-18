Namespace AH_Tools.Qualcomm
	Public Enum fhloder
		auto
		server
		manual
	End Enum
	Public Enum modecmd
		auto
		oneclick
		flash
	End Enum
	Public Enum command
		[erase]
		writein
		writezero
		readgpt
		flash
		bacup
		micloud
		mienable
		nvdata
		oneclick
		auto
	End Enum

	Public Class qualcom
		Public Shared mode As modecmd = modecmd.flash
		Public Shared loader As fhloder = fhloder.server
		Public Shared cmd As command = command.erase
		Public Shared fhloader() As Byte = Nothing
		Public Shared Property TypeMemory As String = "emmc"
		Public Shared Property sector_size As Integer = 512
		Public Shared msm_cpu As String = String.Empty
		Public Shared maxlun As Integer = 1
		Public Shared process As String = String.Empty
		Public Shared Stringxml As String = String.Empty
		Public Shared Folderraw As String = String.Empty
		Public Shared FolderPach As String = String.Empty
		Public Shared CustomFirhose As String = String.Empty
		Public Shared patchxml As New List(Of String)()
		Public Shared partlist As New List(Of String)()
	End Class
End Namespace
