Namespace AH_Tools.Mediatek
	Public Enum mode
		flash
		unlock
		adb
		fastboot
	End Enum
	Public Enum fhemi
		auto
		server
		manual
	End Enum
	Public Enum flashmode
		none
		readgpt
		readfirmware
		[erase]
		write
		reboot
		flashfirware
		bypass
		xmlflash
		updateapa
		engfactory
		nvbacup
	End Enum
	Public Enum DlmMode
		DownloadOnly
		DownloadUpgrade
		DownloadFormat
	End Enum

	Public Class mediaset
		Public Shared cmd As flashmode = flashmode.none
		Public Shared mode As mode = mode.flash
		Public Shared emis As fhemi = fhemi.auto
		Public Shared download As DlmMode = DlmMode.DownloadOnly
		Public Shared useserver As Boolean = True
		Public Shared emiserver As Boolean = True
		Public Shared Property process As String
		Public Shared Scatterxml As String = ""
		Public Shared PreloaderPath As String = ""
		Public Shared partlist As New List(Of String)()
		Public Shared CRITICAL_DATA As String = ""
		Public Shared Property devicesname As String
		Public Shared DAdownload() As Byte = Nothing
	End Class
	Public Class Imeimtk
		Public Shared Property IMEI1 As String
		Public Shared Property IMEI2 As String
		Public Shared Property MEID As String
		Public Shared Property RPMB_Save As String
		Public Shared Property IMEI1_Checked As Boolean
		Public Shared Property IMEI2_Checked As Boolean
	End Class
End Namespace
