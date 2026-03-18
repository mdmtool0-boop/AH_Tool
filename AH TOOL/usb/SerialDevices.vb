Imports System.Runtime.InteropServices
Imports System.Threading
Imports Microsoft.Win32.SafeHandles

Namespace AH_Tools.usb
	Public Structure ComPort
		Public port_fd As SafeFileHandle
		Public port_name As String
		Public BaudRate As UInteger
		Public Timeout As Integer ' 1 - 100 delay upto slow
		Public readTimeout As Integer ' 10 - 10000
		Public writeTimeout As Integer ' 10 - 10000
		Public max_to_write As Integer 'max = 0x100000/0x200000
		Public max_to_read As Integer 'max = 0x100000/0x200000
	End Structure
	Public Class SerialDevices
		Implements IDisposable

		Private Const INVALID_PORT_HANDLE_VALUE As Integer = -1
		Public PortName As String
		Public BaudRate As UInteger = 92600
		Public readTimeout As Integer ' 10 - 10000
		Public writeTimeout As Integer ' 10 - 10000
		Public Timeout As Integer ' 1 - 100 delay upto slow
		Public max_to_read As Integer 'max = 0x100000/0x200000
		Public max_to_write As Integer 'max = 0x100000/0x200000
		Public isconnected As Boolean = False
		Private com_port As ComPort
		Private comstart As FileIO.COMSTAT
		Public Function Open() As Boolean
			com_port = New ComPort()
			com_port.port_name = PortName
			com_port.port_fd = New SafeFileHandle(IntPtr.Zero, True)
			Dim port_fd = FileIO.CreateFile($"\\.\{PortName}", FileIO.FileAccess.GENERIC_READ Or FileIO.FileAccess.GENERIC_WRITE, FileIO.FileShareMode.FILE_SHARE_READ Or FileIO.FileShareMode.FILE_SHARE_WRITE, IntPtr.Zero, FileIO.FilePosition.OPEN_EXISTING, FileIO.FileAttributes.FILE_ATTRIBUTE_NORMAL, IntPtr.Zero)
			If port_fd.IsInvalid Then
				isconnected = False
				Return isconnected
			End If
			com_port.port_fd = port_fd
			com_port.BaudRate = BaudRate
			com_port.Timeout = Timeout
			com_port.writeTimeout = writeTimeout
			com_port.readTimeout = readTimeout
			com_port.max_to_write = max_to_write
			com_port.max_to_read = max_to_read
			Dim dcbparams As New FileIO.DCB() With {.DCBlength = CUInt(Marshal.SizeOf(GetType(FileIO.DCB)))}
			If Not FileIO.GetCommState(com_port.port_fd, dcbparams) Then
				isconnected = False
				Return isconnected
			End If
			dcbparams.BaudRate = com_port.BaudRate
			dcbparams.ByteSize = 8
			dcbparams.StopBits = 1
			dcbparams.Parity = 0
			If Not FileIO.SetCommState(com_port.port_fd, dcbparams) Then
				isconnected = False
				Return isconnected
			End If
			Dim timeouts As New FileIO.COMMTIMEOUTS()
			FileIO.GetCommTimeouts(com_port.port_fd, timeouts)

			timeouts.ReadTotalTimeoutMultiplier = com_port.readTimeout
			timeouts.WriteTotalTimeoutMultiplier = com_port.writeTimeout
			timeouts.ReadIntervalTimeout = com_port.Timeout
			timeouts.ReadTotalTimeoutConstant = com_port.Timeout
			timeouts.WriteTotalTimeoutConstant = com_port.Timeout
			If Not FileIO.SetCommTimeouts(com_port.port_fd, timeouts) Then
				Console.WriteLine("Error sett com port timeouts")
				isconnected = False
				Return isconnected
			End If
			If Not FileIO.SetupComm(com_port.port_fd, com_port.max_to_read, com_port.max_to_write) Then
				Console.WriteLine("Error setting com port buffer")
				isconnected = False
				Return isconnected
			End If
			Dim comstart As New FileIO.COMSTAT() With {.Flags = CUInt(Marshal.SizeOf(GetType(FileIO.COMSTAT)))}
			Me.comstart = comstart
			isconnected = True
			Return isconnected
		End Function

		Public Function write(ByVal buffer() As Byte) As Boolean
			If com_port.port_fd Is Nothing Or Not isconnected Then
				Return False
			End If
			Dim bytes_send As Integer = 0
			Dim bytes_to_send As Integer = buffer.Length
			Do While bytes_send < bytes_to_send
				Try
					If Not isconnected Then
						Return False
					End If
					Dim temp_send As Integer
					If FileIO.WriteFile(com_port.port_fd, buffer, Math.Min(bytes_to_send - bytes_send, com_port.max_to_write), temp_send, IntPtr.Zero) Then
						bytes_send += temp_send
					Else
						Return False
					End If

				Catch e As Exception
					Console.WriteLine($"error: {e}")
					Return False
				End Try
			Loop
			Return True
		End Function
		Public Function read(Optional ByVal setting As Boolean = False) As Byte()
			If com_port.port_fd Is Nothing Or Not isconnected Then
				Return New Byte() {}
			End If
			Dim readsize As Integer = 0
			Dim bytes_read As Integer
			If setting Then
				bytes_read = bytesToread
			Else
				bytes_read = com_port.max_to_read
			End If
			Dim bytes_send As Integer = 0
			Dim buffer = New Byte(bytes_read - 1) {}
			Do While bytes_send < bytes_read
				Try
					If Not isconnected Then
						Return New Byte() {}
					End If
					If FileIO.ReadFile(com_port.port_fd, buffer, Math.Min(bytes_read, com_port.max_to_read), readsize, IntPtr.Zero) Then
						bytes_send += buffer.Length
					Else
						Return New Byte() {}
					End If
				Catch e As Exception
					Console.WriteLine($"error: {e}")
					Return New Byte() {}
				End Try
			Loop
			Array.Resize(buffer, readsize)
			Return buffer
		End Function
		Public Function writeusb(ByVal buffer() As Byte) As Boolean
			If com_port.port_fd Is Nothing Or Not isconnected Then
				Return False
			End If
			Dim bytes_sent As Integer = 0
			Dim bytes_to_send As Integer = buffer.Length
			Do While bytes_sent < bytes_to_send
				Try
					If Not isconnected Then
						Return False
					End If
					Dim temp_send As Integer
					If FileIO.WriteFile(com_port.port_fd, buffer, Math.Min(bytes_to_send - bytes_sent, com_port.max_to_write), temp_send, IntPtr.Zero) Then
						bytes_sent += temp_send
					Else
						Return False
					End If
				Catch e As Exception
					Console.WriteLine($"error: {e}")
					Return False
				End Try
			Loop
			Return True
		End Function
		Public Function Meta_read(ByVal buff As Byte(), ByVal len As Integer) As Integer
			If com_port.port_fd Is Nothing Or Not isconnected Then
				Return 0
			End If
			Dim dwread As Integer = 0
			Dim r As Boolean = FileIO.ReadFile(com_port.port_fd, buff, len, dwread, IntPtr.Zero)
			If Not r Then
				Throw New Exception(String.Format("port error status code :0x00 {0}", Hex(Marshal.GetLastWin32Error())))
				Return 0
			End If
			Return dwread
		End Function
		Public Function ReadData(buff As Byte(), len As Integer) As Integer
			Dim total As Integer = 0
			Try
				While len <> 0
					Dim l As Integer = Meta_read(buff, len)
					total += l
					len -= l
					If l = 0 OrElse len = 0 Then
						Exit While
					End If
				End While
			Finally
			End Try
			Return total
		End Function
		Public Function readusb(ByVal resplen? As Integer) As Byte()
			If com_port.port_fd Is Nothing Or Not isconnected Then
				Return New Byte() {}
			End If
			Dim bytesread As Integer = 0
			Dim buffer(resplen.Value - 1) As Byte
			Do While bytesread < resplen
				Try
					Dim readsize As Integer
					If FileIO.ReadFile(com_port.port_fd, buffer, Math.Min(resplen.Value, com_port.max_to_read), readsize, IntPtr.Zero) Then
						bytesread += readsize
					Else
						Return New Byte() {}
					End If
				Catch e As Exception
					Console.WriteLine($"error: {e}")
					Return New Byte() {}
				End Try
			Loop
			Array.Resize(buffer, bytesread)
			Return buffer
		End Function
		Public Function DiscardInBuffer() As Boolean
			Return FileIO.PurgeComm(com_port.port_fd, 10)
		End Function
		Public Function DiscardOutBuffer() As Boolean
			Return FileIO.PurgeComm(com_port.port_fd, 5)
		End Function
		Private ReadOnly Property bytesToread As Integer
			Get
				Dim retval As Integer = 0
				If Not FileIO.ClearCommError(com_port.port_fd, retval, comstart) Then
					Return -1
				End If
				Return CInt(comstart.cbInQue)
			End Get
		End Property
		Public ReadOnly Property IsOpen As Boolean
			Get
				If com_port.port_fd IsNot Nothing AndAlso isconnected Then
					Return True
				Else
					Return False
				End If
			End Get
		End Property
		Public Function IsClose() As Boolean
			Try
				If com_port.port_fd IsNot Nothing Then
					Console.WriteLine("Disconnecting from com port")
					If com_port.port_fd IsNot Nothing Then
						com_port.port_fd.Close()
					End If
					If com_port.port_fd IsNot Nothing Then
						com_port.port_fd.Dispose()
					End If
					com_port.port_fd = Nothing
					isconnected = False
				End If
			Catch
			End Try
			isconnected = False
			Return isconnected
		End Function
		Private Sub IDisposable_Dispose() Implements IDisposable.Dispose
			Dispose()
		End Sub
		Public Sub Dispose()
			Dispose(True)
			GC.SuppressFinalize(Me)
		End Sub
		Protected Overridable Sub Dispose(ByVal disposing As Boolean)
			If disposing Then
				If com_port.port_fd IsNot Nothing Then
					com_port.port_fd.Dispose()
				End If
				If com_port.port_fd IsNot Nothing Then
					com_port.port_fd.Close()
				End If
				com_port.port_fd = Nothing
			End If
			isconnected = False
		End Sub
	End Class
	Public Class FileIO
		Public Enum FileAccess As UInteger ' from winnt.h
			GENERIC_READ = &H80000000UI
			GENERIC_WRITE = &H40000000
		End Enum

		Public Enum FileShareMode As UInteger ' from winnt.h
			FILE_SHARE_READ = &H1
			FILE_SHARE_WRITE = &H2
		End Enum

		Public Enum FilePosition As UInteger ' from winbase.h
			CREATE_NEW = &H1
			CREATE_ALWAYS = &H2
			OPEN_EXISTING = &H3
			OPEN_ALWAYS = &H4
			TRUNCATE_EXISTING = &H5
		End Enum
		Public Enum FileAttributes As UInteger ' from winnt.h
			FILE_ATTRIBUTE_NORMAL = &H80
		End Enum
		<StructLayout(LayoutKind.Sequential)>
		Public Structure COMMTIMEOUTS
			Public ReadIntervalTimeout As Integer
			Public ReadTotalTimeoutMultiplier As Integer
			Public ReadTotalTimeoutConstant As Integer
			Public WriteTotalTimeoutMultiplier As Integer
			Public WriteTotalTimeoutConstant As Integer
		End Structure
		<StructLayout(LayoutKind.Sequential)>
		Public Structure COMSTAT
			Public Flags As UInteger
			Public cbInQue As UInteger
			Public cbOutQue As UInteger
		End Structure
		<StructLayout(LayoutKind.Sequential)>
		Public Structure COMMPROP
			Public wPacketLength As UShort
			Public wPacketVersion As UShort
			Public dwServiceMask As Integer
			Public dwReserved1 As Integer
			Public dwMaxTxQueue As Integer
			Public dwMaxRxQueue As Integer
			Public dwMaxBaud As Integer
			Public dwProvSubType As Integer
			Public dwProvCapabilities As Integer
			Public dwSettableParams As Integer
			Public dwSettableBaud As Integer
			Public wSettableData As UShort
			Public wSettableStopParity As UShort
			Public dwCurrentTxQueue As Integer
			Public dwCurrentRxQueue As Integer
			Public dwProvSpec1 As Integer
			Public dwProvSpec2 As Integer
			Public wcProvChar As Char
		End Structure
		Public Structure DCB
			Public DCBlength As UInteger
			Public BaudRate As UInteger
			Public Flags As UInteger
			Public wReserved As UShort
			Public XonLim As UShort
			Public XoffLim As UShort
			Public ByteSize As Byte
			Public Parity As Byte
			Public StopBits As Byte
			Public XonChar As Byte
			Public XoffChar As Byte
			Public ErrorChar As Byte
			Public EofChar As Byte
			Public EvtChar As Byte
			Public wReserved1 As UShort
		End Structure
		<DllImport("kernel32.dll", CharSet:=CharSet.Auto, SetLastError:=True)>
		Friend Shared Function CreateFile(ByVal lpFileName As String, ByVal dwDesiredAccess As FileAccess, ByVal dwShareMode As FileShareMode, ByVal lpSecurityAttributes As IntPtr, ByVal dwCreationDisposition As FilePosition, ByVal dwFlagsAndAttributes As FileAttributes, ByVal hTemplateFile As IntPtr) As SafeFileHandle
		End Function

		<DllImport("kernel32.dll", CharSet:=CharSet.Auto, SetLastError:=True)>
		Friend Shared Function SetCommTimeouts(ByVal hCommDev As SafeFileHandle, ByRef lpCommTimeouts As COMMTIMEOUTS) As Boolean
		End Function
		<DllImport("kernel32.dll", CharSet:=CharSet.Auto, SetLastError:=True)>
		Friend Shared Function GetCommTimeouts(ByVal hCommDev As SafeFileHandle, ByRef lpCommTimeouts As COMMTIMEOUTS) As Boolean
		End Function

		<DllImport("kernel32.dll", CharSet:=CharSet.Auto, SetLastError:=True)>
		Friend Shared Function WriteFile(ByVal hFile As SafeFileHandle, ByVal lpBuffer() As Byte, ByVal nNumberOfBytesToWrite As Integer, ByRef lpNumberOfBytesWritten As Integer, <[In]> ByRef lpOverlapped As NativeOverlapped) As Boolean
		End Function
		<DllImport("kernel32.dll", CharSet:=CharSet.Auto, SetLastError:=True)>
		Friend Shared Function WriteFile(ByVal hFile As SafeFileHandle, ByVal lpBuffer() As Byte, ByVal nNumberOfBytesToWrite As Integer, ByRef lpNumberOfBytesWritten As Integer, ByVal lpOverlapped As IntPtr) As Boolean
		End Function

		<DllImport("kernel32.dll", CharSet:=CharSet.Auto, SetLastError:=True)>
		Friend Shared Function ReadFile(ByVal hFile As SafeFileHandle, <[In]> <[Out]> ByVal lpBuffer() As Byte, ByVal nNumberOfBytesToRead As Integer, ByRef lpNumberOfBytesRead As Integer, <[In]> ByRef lpOverlapped As NativeOverlapped) As Boolean
		End Function

		<DllImport("kernel32.dll", CharSet:=CharSet.Auto, SetLastError:=True)>
		Friend Shared Function ReadFile(ByVal hFile As SafeFileHandle, <[In]> <[Out]> ByVal lpBuffer() As Byte, ByVal nNumberOfBytesToRead As Integer, ByRef lpNumberOfBytesRead As Integer, ByVal lpOverlapped As IntPtr) As Boolean
		End Function

		<DllImport("kernel32.dll", CharSet:=CharSet.Auto, SetLastError:=True)>
		Friend Shared Function GetOverlappedResult(ByVal hFile As SafeFileHandle, ByRef lpOverlapped As NativeOverlapped, ByRef nNumberOfBytesTransferred As Integer, ByVal bWait As Boolean) As Boolean
		End Function

		<DllImport("kernel32.dll", CharSet:=CharSet.Auto, SetLastError:=True)>
		Friend Shared Function ClearCommError(ByVal hFile As SafeFileHandle, ByRef lpErrors As Integer, ByRef lpStat As COMSTAT) As Boolean
		End Function

		<DllImport("kernel32.dll", CharSet:=CharSet.Auto, SetLastError:=True)>
		Friend Shared Function SetupComm(ByVal hFile As SafeFileHandle, ByVal dwInQueue As Integer, ByVal dwOutQueue As Integer) As Boolean
		End Function

		<DllImport("kernel32.dll", CharSet:=CharSet.Auto, SetLastError:=True)>
		Friend Shared Function GetCommProperties(ByVal hFile As SafeFileHandle, ByRef lpCommProp As COMMPROP) As Boolean
		End Function

		<DllImport("kernel32.dll", CharSet:=CharSet.Auto, SetLastError:=True)>
		Friend Shared Function PurgeComm(ByVal hFile As SafeFileHandle, ByVal dwFlags As UInteger) As Boolean
		End Function

		<DllImport("kernel32.dll", CharSet:=CharSet.Auto, SetLastError:=True)>
		Friend Shared Function GetCommState(ByVal hFile As SafeFileHandle, ByRef lpDCB As DCB) As Boolean
		End Function

		<DllImport("kernel32.dll", CharSet:=CharSet.Auto, SetLastError:=True)>
		Friend Shared Function SetCommState(ByVal hFile As SafeFileHandle, ByRef lpDCB As DCB) As Boolean
		End Function
	End Class
End Namespace
