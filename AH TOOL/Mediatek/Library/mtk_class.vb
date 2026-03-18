Imports adblib
Imports AH_Tools.AH_Tools.Mediatek.config

Namespace AH_Tools.Mediatek.library
	Public Class mtk_class
		Public daloader As mtk_daloader
		Public preloader As mtk_preloader
		Public config As mtk_config
		Public exploit As exploit_handler
		' public mtk_da_handler mtk_da;
		Public Sub New(ByVal thread_ As Thread_Handelmtk)
			Me.daloader = thread_.daloader
			Me.config = thread_.config
			'this.mtk_da = new mtk_da_handler(this);
			Me.exploit = New exploit_handler(Me)
			Me.preloader = thread_.preloader
			Me.config.daconfig = thread_.daconfig
		End Sub
		Public Function patch_preloader_security_da1(ByVal data() As Byte) As Byte()
			Dim patched As Boolean = False
			data = data.ToArray()
			Dim patches = New List(Of (String, String, String)) From {("A3687BB12846", "0123A3602846", "oppo security"), ("B3F5807F01D1", "B3F5807F01D14FF000004FF000007047", "mt6739 c30"), ("B3F5807F04BF4FF4807305F011B84FF0FF307047", "B3F5807F04BF4FF480734FF000004FF000007047", "regular"), ("10B50C680268", "10B5012010BD", "ram blacklist"), ("08B5104B7B441B681B68", "00207047000000000000", "seclib_sec_usbdl_enabled"), ("5072656C6F61646572205374617274", "50617463686564204C205374617274", "Patched loader msg"), ("F0B58BB002AE20250C460746", "002070470000000000205374617274", "sec_img_auth"), ("FFC0F3400008BD", "FF4FF0000008BD", "get_vfy_policy"), ("040007C0", "00000000", "hash_check"), ("CCF20709", "4FF00009", "hash_check2"), (New Byte() {&H14, &H2C, &HF6, AscW("."c), &HFE, &HE7}.BytesToString(), New Byte() {&H0, &H0, &H0, &H0, &H0, &H0}.BytesToString(), "hash_check3")}
			For i As Integer = 0 To patches.Count - 1
				Dim patchvalue = patches(i).Item1.HexToBytes()
				Dim idx = data.IndexOf(patchvalue)
				If idx <> -1 Then
					Dim patch = patches(i).Item2.HexToBytes()
					patch.CopyTo(data, idx)
					Console.WriteLine($"Patched ""{patches(i).Item3}"" in preloader da1")
					patched = True
				End If
			Next i
			If Not patched Then
				Console.WriteLine("Failed to patch preloader security da1")
			End If
			Return data
		End Function
		Public Function patch_preloader_security_da2(ByVal data() As Byte) As Byte()
			Dim patched As Boolean = False
			data = data.ToArray()
			Dim patches = New List(Of (String, String, String)) From {("A3687BB12846", "0123A3602846", "oppo security"), ("B3F5807F01D1", "B3F5807F01D14FF000004FF000007047", "mt6739 c30"), ("B3F5807F04BF4FF4807305F011B84FF0FF307047", "B3F5807F04BF4FF480734FF000004FF000007047", "regular"), ("10B50C680268", "10B5012010BD", "ram blacklist"), ("08B5104B7B441B681B68", "00207047000000000000", "seclib_sec_usbdl_enabled"), ("5072656C6F61646572205374617274", "50617463686564204C205374617274", "Patched loader msg"), ("F0B58BB002AE20250C460746", "002070470000000000205374617274", "sec_img_auth"), ("FFC0F3400008BD", "FF4FF0000008BD", "get_vfy_policy")}
			For i As Integer = 0 To patches.Count - 1
				Dim patchvalue = patches(i).Item1.HexToBytes()
				Dim idx = data.IndexOf(patchvalue)
				If idx <> -1 Then
					Dim patch = patches(i).Item2.HexToBytes()
					patch.CopyTo(data, idx)
					Console.WriteLine($"Patched ""{patches(i).Item3}"" in preloader da2")
					patched = True
				End If
			Next i
			If Not patched Then
				Console.WriteLine("Failed to patch preloader security da2")
			End If
			Return data
		End Function
	End Class
End Namespace
