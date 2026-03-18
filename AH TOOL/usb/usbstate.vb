Imports System.Threading
Imports AH_Tools.ColokToolUI
Imports DevExpress.XtraEditors

Namespace AH_Tools.usb
	Public Enum state
		connected
		disconected
	End Enum

	Public Enum port
		brom
		preloader
		mediatekda
		ets
		mediatekmetaready
	End Enum
	Public Class usbstate
		Public Shared isport As port
		Public Shared started As state
		Public Shared Property UsbName As String = String.Empty
		Public Shared Property UsbFind As String = String.Empty
		Public Shared Property hardwareId As String = String.Empty
		Public Shared ComboDeviceUsb As New ComboBoxEdit()
		Public Shared Property usbdetek As String = ""
		Public Shared listusb As New List(Of String)() From {"mediatek da", "preloader", "mediatek usb", "samsung mobile", "diagnostic", "usb modem", "bootloader", "9008", "mtp", "adb"}
		Public Shared Property usbFriendly As String
		Public Shared Property portcom As String
		Private usbdevicesconected As Boolean
		Public usblib As New usblibrary()
		Private Shared devicelist As List(Of usblibrary.usblist)
		Public Sub New(ByVal usblib As usblibrary)
			usbdevicesconected = False
			Me.usblib = usblib
			devicelist = New List(Of usblibrary.usblist)()
			AddHandler usblib.USBDeviceAttached, AddressOf USBPort_USBDeviceAttached
			AddHandler usblib.USBDeviceRemoved, AddressOf USBPort_USBDeviceRemoved
			usblib.RegisterForDeviceChange(True, Main.SharedUI.Handle)
			connectasync(listusb)
			usbdevicesconected = False
		End Sub

		Private Sub USBPort_USBDeviceAttached(ByVal sender As Object, ByVal e As usblibrary.USBDeviceEventArgs)
			If Not usbdevicesconected Then
				If connectasync(listusb) Then
					usbdevicesconected = True
				End If
			End If
		End Sub
		Private Sub USBPort_USBDeviceRemoved(ByVal sender As Object, ByVal e As usblibrary.USBDeviceEventArgs)
			If Not usblibrary.setusb(usbdetek, devicelist, True) Then
				usbdevicesconected = False
				Disconnect()
			End If
		End Sub
		Private Shared Sub comboCleared(ByVal clearcom As ComboBoxEdit)
			clearcom.Invoke(Sub()
								clearcom.Properties.Items.Clear()
								clearcom.Clear()
							End Sub)
		End Sub
		Private Shared Sub comboAsync(ByVal clearcom As ComboBoxEdit, ByVal devicesfound As String)
			clearcom.Invoke(Sub()
								clearcom.Properties.Items.AddRange(New Object() {devicesfound})
								clearcom.SelectedItem = clearcom.Properties.Items(0)
							End Sub)

		End Sub
		Public Shared Function connectasync(Optional ByVal usblistname As List(Of String) = Nothing) As Boolean
			comboCleared(ComboDeviceUsb)
			For Each searcing In usblistname
				usbdetek = searcing
				If usblibrary.setusb(searcing, devicelist, True) Then
					For i As Integer = 0 To devicelist.Count - 1
						If devicelist(i).FriendlyName.ToLower().Contains(usbdetek) Or devicelist(i).Description.ToLower().Contains(usbdetek) Then
							If Not String.IsNullOrEmpty(devicelist(i).HardwareID) Then
								hardwareId = devicelist(i).HardwareID
							End If
							If Not String.IsNullOrEmpty(devicelist(i).FriendlyName) Then
								usbFriendly = devicelist(i).Description
								comboAsync(ComboDeviceUsb, devicelist(i).FriendlyName)
							Else
								usbFriendly = devicelist(i).FriendlyName
								comboAsync(ComboDeviceUsb, devicelist(i).Description)
							End If
							If Not String.IsNullOrEmpty(devicelist(i).COMPort) Then
								portcom = devicelist(i).COMPort
							End If
							If usbFriendly.ToLower().Contains("preloader") Then
								isport = port.preloader
							ElseIf usbFriendly.ToLower().Contains("mediatek da") Then
								isport = port.mediatekda
							ElseIf usbFriendly.ToLower().Contains("android") Then
								isport = port.mediatekmetaready
							ElseIf usbFriendly.ToLower().Contains("ets") Then
								isport = port.ets
							Else
								isport = port.brom
							End If
							Connect()
							Return True
						End If
					Next i
				End If
			Next searcing
			Disconnect()
			Return False
		End Function
		Private Shared Sub Connect()
			started = state.connected
		End Sub
		Private Shared Sub Disconnect()
			Try
				winUsb.IsClose()
				started = state.disconected
				hardwareId = String.Empty
				usbFriendly = String.Empty
				portcom = String.Empty
				comboCleared(ComboDeviceUsb)
			Catch
			End Try
		End Sub

		Public Shared Function finderusb(ByVal devicelist As List(Of String), ByVal devicefind As String, Optional ByVal timeout As Integer = 100) As Boolean
			For i As Integer = 0 To timeout - 1
				ProcessBar1(i, 100)
				Thread.Sleep(500)
				Dim parse As Integer = timeout - i
				connectasync(devicelist)
				If usbFriendly.ToLower().Contains(devicefind) Then
					Return True
				End If
				Thread.Sleep(500)
				If parse = -1 Or all_woker.worker.CancellationPending Then
					Exit For
				End If
			Next i
			Return False
		End Function
	End Class
End Namespace
