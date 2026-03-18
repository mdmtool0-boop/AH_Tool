Imports System.Runtime.InteropServices
Imports AH_Tools.ColokToolUI.Xtra_Mod
Imports Microsoft.Win32.SafeHandles
Imports AH_Tools.AH_Tools.Unisoc.Unisoc_Thread
Namespace AH_Tools.Unisoc
    Public Class Unisoc_Serial
        Public Enum IO_TYPE
            SYNC_IO
            ASYNC_IO
        End Enum
        <DllImport("kernel32.dll", SetLastError:=True)>
        Private Shared Function CloseHandle(hObject As IntPtr) As Boolean
        End Function

        <DllImport("kernel32.dll", SetLastError:=True, CharSet:=CharSet.Auto)>
        Private Shared Function CreateFile(lpFileName As String,
                                           dwDesiredAccess As UInteger,
                                           dwShareMode As UInteger,
                                           lpSecurityAttributes As IntPtr,
                                           dwCreationDisposition As UInteger,
                                           dwFlagsAndAttributes As UInteger,
                                           hTemplateFile As IntPtr) As SafeFileHandle
        End Function

        <DllImport("kernel32.dll", SetLastError:=True)>
        Private Shared Function SetCommState(hPort As SafeFileHandle, ByRef lpDCB As DCB) As Boolean
        End Function

        <DllImport("kernel32.dll", SetLastError:=True)>
        Private Shared Function GetCommState(hPort As SafeFileHandle, ByRef lpDCB As DCB) As Boolean
        End Function

        <DllImport("kernel32.dll", SetLastError:=True)>
        Private Shared Function SetupComm(hPort As SafeFileHandle, dwInQueue As UInteger, dwOutQueue As UInteger) As Boolean
        End Function

        <DllImport("kernel32.dll", SetLastError:=True)>
        Private Shared Function ClearCommError(hPort As SafeFileHandle, ByRef lpErrors As UInteger, ByVal lpStat As IntPtr) As Boolean
        End Function

        <DllImport("kernel32.dll", SetLastError:=True)>
        Private Shared Function SetCommTimeouts(hPort As SafeFileHandle, ByRef lpCommTimeouts As COMMTIMEOUTS) As Boolean
        End Function

        <DllImport("kernel32.dll", SetLastError:=True)>
        Private Shared Function PurgeComm(hPort As SafeFileHandle, dwFlags As UInteger) As Boolean
        End Function

        <DllImport("kernel32.dll", SetLastError:=True)>
        Private Shared Function ReadFile(hFile As SafeFileHandle,
                                         lpBuffer As Byte(),
                                         nNumberOfBytesToRead As UInteger,
                                         ByRef lpNumberOfBytesRead As UInteger,
                                         ByRef lpOverlapped As OVERLAPPED) As Boolean
        End Function

        <DllImport("kernel32.dll", SetLastError:=True)>
        Private Shared Function WriteFile(hFile As SafeFileHandle,
                                          lpBuffer As Byte(),
                                          nNumberOfBytesToWrite As UInteger,
                                          ByRef lpNumberOfBytesWritten As UInteger,
                                          ByRef lpOverlapped As OVERLAPPED) As Boolean
        End Function

        <DllImport("kernel32.dll", SetLastError:=True)>
        Private Shared Function WaitForSingleObject(hHandle As IntPtr, dwMilliseconds As UInteger) As UInteger
        End Function

        <DllImport("kernel32.dll", SetLastError:=True)>
        Private Shared Function GetOverlappedResult(hFile As SafeFileHandle,
                                                    ByRef lpOverlapped As OVERLAPPED,
                                                    ByRef lpNumberOfBytesTransferred As UInteger,
                                                    bWait As Boolean) As Boolean
        End Function

        <DllImport("kernel32.dll", SetLastError:=True)>
        Private Shared Function CancelIo(hHandle As SafeFileHandle) As Boolean
        End Function

        <DllImport("kernel32.dll", SetLastError:=True)>
        Private Shared Function FlushFileBuffers(hHandle As SafeFileHandle) As Boolean
        End Function

        <DllImport("kernel32.dll", SetLastError:=True)>
        Private Shared Function EscapeCommFunction(hHandle As SafeFileHandle, dwFunc As UInteger) As Boolean
        End Function

        <DllImport("kernel32.dll", SetLastError:=True)>
        Private Shared Function ClearCommBreak(hHandle As SafeFileHandle) As Boolean
        End Function

        <DllImport("kernel32.dll", SetLastError:=True)>
        Private Shared Function CreateEvent(lpEventAttributes As IntPtr,
                                            bManualReset As Boolean,
                                            bInitialState As Boolean,
                                            lpName As String) As IntPtr
        End Function

        <DllImport("kernel32.dll", SetLastError:=True)>
        Private Shared Function SetEvent(hEvent As IntPtr) As Boolean
        End Function

        <DllImport("kernel32.dll", SetLastError:=True)>
        Private Shared Sub Sleep(dwMilliseconds As UInteger)
        End Sub

        <DllImport("kernel32.dll", SetLastError:=True, CharSet:=CharSet.Auto)>
        Private Shared Function GetLastError() As UInteger
        End Function

        ' Definisikan Struktur
        <StructLayout(LayoutKind.Sequential)>
        Private Structure DCB
            Public DCBlength As UInteger
            Public BaudRate As UInteger
            Public fBinary As UInteger
            Public fParity As UInteger
            Public fOutxCtsFlow As UInteger
            Public fOutxDsrFlow As UInteger
            Public fDtrControl As UInteger
            Public fDsrSensitivity As UInteger
            Public fTXContinueOnXoff As UInteger
            Public fOutX As UInteger
            Public fInX As UInteger
            Public fErrorChar As UInteger
            Public fNull As UInteger
            Public fRtsControl As UInteger
            Public fAbortOnError As UInteger
            Public fDummy2 As UInteger
            Public wReserved As UShort
            Public XonLim As UShort
            Public XoffLim As UShort
            Public ByteSize As Byte
            Public Parity As Byte
            Public StopBits As Byte
            Public XonChar As Char
            Public XoffChar As Char
            Public ErrorChar As Char
            Public EofChar As Char
            Public EvtChar As Char
            <MarshalAs(UnmanagedType.ByValArray, SizeConst:=1)>
            Public wReserved1 As UInteger()
        End Structure

        <StructLayout(LayoutKind.Sequential)>
        Private Structure COMMTIMEOUTS
            Public ReadIntervalTimeout As UInteger
            Public ReadTotalTimeoutMultiplier As UInteger
            Public ReadTotalTimeoutConstant As UInteger
            Public WriteTotalTimeoutMultiplier As UInteger
            Public WriteTotalTimeoutConstant As UInteger
        End Structure

        <StructLayout(LayoutKind.Sequential)>
        Private Structure OVERLAPPED
            Public Internal As UInteger
            Public InternalHigh As UInteger
            Public Offset As UInteger
            Public OffsetHigh As UInteger
            Public hEvent As IntPtr
        End Structure

        ' Konstanta
        Private Const GENERIC_READ As UInteger = &H80000000UI
        Private Const GENERIC_WRITE As UInteger = &H40000000
        Private Const OPEN_EXISTING As UInteger = 3
        Private Const FILE_FLAG_OVERLAPPED As UInteger = &H40000000
        Private Const ERROR_IO_PENDING As UInteger = 997
        Private Const WAIT_OBJECT_0 As UInteger = 0
        Private Const WAIT_TIMEOUT As UInteger = 258
        Private Const PURGE_TXABORT As UInteger = &H1
        Private Const PURGE_RXABORT As UInteger = &H2
        Private Const PURGE_TXCLEAR As UInteger = &H4
        Private Const PURGE_RXCLEAR As UInteger = &H8
        Private Const SETRTS As UInteger = 3
        Private Const SETDTR As UInteger = 5
        Private Const CBR_115200 As UInteger = 115200
        Private Const ONESTOPBIT As UInteger = 0
        Private Const NOPARITY As UInteger = 0
        Private Const ERROR_SUCCESS As UInteger = 0

        ' Variabel Member
        Private m_portHnd As SafeFileHandle
        Private m_readHnd As IntPtr
        Private m_writeHnd As IntPtr
        Private m_readtimeout As UInteger = 30000
        Private m_writetimeout As UInteger = 30000
        Private m_type As IO_TYPE
        Private m_name As String
        Private m_err As String = ""
        Public Sub New(ByVal type As IO_TYPE)
            m_portHnd = New SafeFileHandle(IntPtr.Zero, True)
            m_type = type
        End Sub
        ' Destruktor
        Protected Overrides Sub Finalize()
            Close()
            MyBase.Finalize()
        End Sub

        Public Sub setPortname(ByVal p As String)
            m_name = p
        End Sub

        Public Sub setErrlog(ByVal e As String)
            m_err = e
        End Sub
        Public Function setTimeout(ByVal read As UInteger, ByVal write As UInteger) As Boolean
            m_readtimeout = read
            m_writetimeout = write

            If m_type = IO_TYPE.ASYNC_IO Then
                Return True
            End If
            Return reconfigure()
        End Function

        Public Function getErrlog() As String
            Return m_err
        End Function
        Public Function open() As Boolean
            Try
                If String.IsNullOrEmpty(m_name) Then
                    Throw New Exception("[PORT ERR] EMPTY PORT NUMBER")
                End If

                Dim port As String = String.Format("\\.\{0}", m_name)
                Dim retry As Integer = 20

                While retry > 0
                    m_portHnd = CreateFile(port,
                                           GENERIC_READ Or GENERIC_WRITE,
                                           0, IntPtr.Zero,
                                           OPEN_EXISTING,
                                           If(m_type = IO_TYPE.SYNC_IO, 0, FILE_FLAG_OVERLAPPED),
                                           IntPtr.Zero)

                    If Not m_portHnd.IsInvalid Then
                        Exit While
                    End If
                    Sleep(50)
                    retry -= 1
                End While

                If m_portHnd.IsInvalid Then
                    Throw New Exception("[PORT ERR] FAILED TO CONNECT PORT")
                End If

                Return reconfigure()
            Catch ex As Exception
                m_err = ex.Message
            End Try
            Return False
        End Function

        Public Function reconfigure() As Boolean
            Try
                Dim com_error As UInteger = 0
                ClearCommError(m_portHnd, com_error, IntPtr.Zero)
                SetupComm(m_portHnd, 80 * 1024, 80 * 1024)

                Dim dcbSerialParams As DCB = New DCB()
                dcbSerialParams.DCBlength = Marshal.SizeOf(dcbSerialParams)

                If Not GetCommState(m_portHnd, dcbSerialParams) Then
                    Throw New Exception("[PORT ERR] FAILED TO GET CONFIGURATION SETTINGS")
                End If

                ' Set Configuration
                dcbSerialParams.BaudRate = CBR_115200
                dcbSerialParams.fAbortOnError = 1
                dcbSerialParams.fBinary = 1
                dcbSerialParams.ByteSize = 8
                dcbSerialParams.StopBits = CByte(ONESTOPBIT)
                dcbSerialParams.fParity = 1
                dcbSerialParams.Parity = CByte(NOPARITY)
                dcbSerialParams.fDtrControl = 1 ' DTR_CONTROL_ENABLE
                dcbSerialParams.fRtsControl = 1 ' RTS_CONTROL_ENABLE
                dcbSerialParams.fOutxCtsFlow = 0
                dcbSerialParams.fOutxDsrFlow = 0
                dcbSerialParams.fDsrSensitivity = 0
                dcbSerialParams.fOutX = 0
                dcbSerialParams.fInX = 0

                If Not SetCommState(m_portHnd, dcbSerialParams) Then
                    Throw New Exception("[PORT ERR] FAILED TO SET CONFIGURATION SETTINGS")
                End If

                ClearCommBreak(m_portHnd)
                EscapeCommFunction(m_portHnd, SETRTS)
                EscapeCommFunction(m_portHnd, SETDTR)
                PurgeComm(m_portHnd, PURGE_TXABORT Or PURGE_TXCLEAR Or PURGE_RXABORT Or PURGE_RXCLEAR)

                Dim timeouts As COMMTIMEOUTS = New COMMTIMEOUTS()
                If m_type = IO_TYPE.SYNC_IO Then
                    timeouts.ReadIntervalTimeout = 0
                    timeouts.ReadTotalTimeoutMultiplier = 0
                    timeouts.ReadTotalTimeoutConstant = m_readtimeout
                    timeouts.WriteTotalTimeoutMultiplier = 0
                    timeouts.WriteTotalTimeoutConstant = m_writetimeout
                Else
                    timeouts.ReadIntervalTimeout = &HFFFFFFFFUI ' INFINITE
                    timeouts.ReadTotalTimeoutMultiplier = 0
                    timeouts.ReadTotalTimeoutConstant = 0
                    timeouts.WriteTotalTimeoutMultiplier = 0
                    timeouts.WriteTotalTimeoutConstant = 0
                End If

                If Not SetCommTimeouts(m_portHnd, timeouts) Then
                    Throw New Exception("[PORT ERR] FAILED TO SET TIMEOUT SETTING")
                End If

                If m_type = IO_TYPE.ASYNC_IO Then
                    m_writeHnd = CreateEvent(IntPtr.Zero, False, False, "Write")
                    m_readHnd = CreateEvent(IntPtr.Zero, False, False, "Read")
                End If
            Catch ex As Exception
                m_err = ex.Message
                Return False
            End Try
            Return True
        End Function

        Public Function isOpen() As Boolean
            Return m_portHnd IsNot Nothing AndAlso Not m_portHnd.IsInvalid
        End Function

        Public Sub Close()
            If Not m_portHnd.IsInvalid Then
                Dim err As UInteger = 0
                ClearCommError(m_portHnd, err, IntPtr.Zero)
                m_portHnd.Close()
            End If
            If m_type = IO_TYPE.ASYNC_IO Then
                If m_writeHnd <> IntPtr.Zero Then
                    SetEvent(m_writeHnd)
                    CloseHandle(m_writeHnd)
                    m_writeHnd = IntPtr.Zero
                End If
                If m_readHnd <> IntPtr.Zero Then
                    SetEvent(m_readHnd)
                    CloseHandle(m_readHnd)
                    m_readHnd = IntPtr.Zero
                End If
            End If
        End Sub
        Public Sub flush()
            If m_portHnd.IsInvalid Then
                Return
            End If
            FlushFileBuffers(m_portHnd)
        End Sub

        Public Sub flushInput()
            If m_portHnd.IsInvalid Then
                Return
            End If
            ClearCommError(m_portHnd, 0, IntPtr.Zero)
            PurgeComm(m_portHnd, PURGE_RXCLEAR)
        End Sub

        Public Sub flushOutput()
            If m_portHnd.IsInvalid Then
                Return
            End If
            ClearCommError(m_portHnd, 0, IntPtr.Zero)
            PurgeComm(m_portHnd, PURGE_TXCLEAR)
        End Sub
        Public Function writeAsync(ByVal buff As Byte(), ByVal length As Integer) As Integer
            flushInput()
            flushOutput()
            If m_portHnd.IsInvalid Then
                Return 0
            End If
            Dim ov As OVERLAPPED = New OVERLAPPED()
            ov.hEvent = m_writeHnd
            Dim dwWrite As UInteger = 0
            Dim totalWritten As UInteger = 0
            Dim bytesToWrite As UInteger = CType(length, UInteger)
            Try
                Dim count As UInteger = 0
                While totalWritten < length
                    If Not WriteFile(m_portHnd, buff, bytesToWrite, dwWrite, ov) Then
                        If Not GetOverlappedResult(m_portHnd, ov, dwWrite, True) Then
                            Return 0
                        End If
                        totalWritten += dwWrite
                        bytesToWrite -= dwWrite
                        count = 0
                    Else
                        If dwWrite = 0 Then
                            If count >= m_writetimeout \ 2 Then
                                Return 0
                            End If
                            count += 1
                            Sleep(1)
                            Continue While
                        End If
                        totalWritten += dwWrite
                        bytesToWrite -= dwWrite
                        count = 0
                    End If
                End While
                If totalWritten = 0 Then
                    Return 0
                End If
            Catch ex As Exception
                m_err = ex.Message
                Console.WriteLine("write fail:" & totalWritten & "msg:" & ex.Message)
                CancelIo(m_portHnd)
                ClearCommError(m_portHnd, 0, IntPtr.Zero)
                Return 0
            End Try
            CancelIo(m_portHnd)
            ClearCommError(m_portHnd, 0, IntPtr.Zero)
            Return CInt(totalWritten)
        End Function
        Public Function ReadData() As Byte()
            Dim dwRead As UInteger = 0
            If m_portHnd Is Nothing OrElse m_portHnd.IsInvalid Then
                Throw New Exception("[PORT ERR] PORT ALREADY CLOSED")
            End If
            Dim ov As New OVERLAPPED()
            ov.hEvent = m_readHnd
            Dim buffer = New Byte(1048576) {}
            Dim len As Integer = buffer.Length
            Dim count As UInteger = 0
            Try
                While dwRead < buffer.Length
                    Dim dwReadlen As UInteger = 0
                    Dim offset As Integer = CInt(dwRead)
                    If Not ReadFile(m_portHnd, buffer, CType(len, UInteger), dwReadlen, ov) Then
                        Dim result As UInteger = WaitForSingleObject(m_readHnd, m_readtimeout)
                        If result <> WAIT_OBJECT_0 Then
                            Exit While
                        End If
                        If Not GetOverlappedResult(m_portHnd, ov, dwReadlen, True) Then
                            Exit While
                        End If
                        dwRead += dwReadlen
                        len -= CInt(dwReadlen)
                        count = 0
                        Console.WriteLine("reading a:" & BitConverter.ToString(buffer).Replace("-", "").ToLower)
                        If dwRead > 7 AndAlso buffer(dwRead - 1) Then
                            Exit While
                        End If
                    Else
                        If dwReadlen = 0 Then
                            If count >= m_readtimeout \ 2 Then
                                Throw New Exception(String.Format("[PORT ERR] TIMEOUT"))
                            End If
                            count += 1
                            Sleep(1)
                            Continue While
                        End If
                        dwRead += dwReadlen
                        len -= CInt(dwReadlen)
                        count = 0
                        Console.WriteLine("reading b:" & BitConverter.ToString(buffer).Replace("-", "").ToLower)
                        If dwRead > 7 AndAlso buffer(dwRead - 1) Then
                            Exit While
                        End If
                    End If
                End While
            Catch ex As Exception
                Console.WriteLine(ex.Message)
                m_err = ex.Message
                CancelIo(m_portHnd)
                ClearCommError(m_portHnd, 0, IntPtr.Zero)
                Throw New Exception(ex.Message)
                Return Nothing
            End Try
            CancelIo(m_portHnd)
            ClearCommError(m_portHnd, 0, IntPtr.Zero)
            Return buffer
        End Function

        Public Function readSprd(ByVal buff As Byte(), ByVal length As Integer, ByVal cmd As UShort, ByVal mode As Integer) As Integer
            Dim verifyChecksum =
            Function(data As Byte(), lens As Integer) As Boolean
                Dim tmp As Byte() = New Byte(lens - 2 - 1) {}
                Array.Copy(data, 1, tmp, 0, lens - 2)
                If cmd <> &H11 AndAlso cmd <> &H75 Then
                    Dim list As New List(Of Byte)(tmp)
                    Dim i As Integer = 0
                    While i <= list.Count - 2
                        If list(i) = &H7D Then
                            If list(i + 1) = &H5D Then
                                list.RemoveAt(i + 1)
                            ElseIf list(i + 1) = &H5E Then
                                list.RemoveAt(i + 1)
                                list(i) = &H7E
                            End If
                        End If
                        i += 1
                    End While
                    tmp = list.ToArray()
                End If
                Dim chksum0 As UShort = 0
                If tmp.Length >= 2 Then
                    chksum0 = BitConverter.ToUInt16(tmp, tmp.Length - 2)
                    Array.Resize(tmp, tmp.Length - 2)
                End If
                Dim chksum1 As UShort = 0
                If mode = 0 Then
                    chksum1 = sw16(checksumSprdXModem(tmp, CType(tmp.Length, UInteger)))
                Else
                    chksum1 = sw16(checksumSprdFdl(0, parse_reverse(tmp), tmp.Length, 2))
                End If
                Return chksum0 = chksum1
            End Function
            Dim dwRead As UInteger = 0
            If m_portHnd Is Nothing OrElse m_portHnd.IsInvalid Then
                Return 0
            End If
            Dim ov As New OVERLAPPED()
            ov.hEvent = m_readHnd
            Dim len As Integer = length
            Dim count As UInteger = 0
            Array.Clear(buff, 0, length)
            Try
                While dwRead < length
                    If all_woker.worker.CancellationPending Then
                        all_woker.worker.CancelAsync()
                        all_woker.worker.Dispose()
                        Close()
                        Return 0
                    End If
                    Dim dwReadlen As UInteger = 0
                    Dim offset As Integer = CInt(dwRead)
                    If Not ReadFile(m_portHnd, buff, CType(len, UInteger), dwReadlen, ov) Then
                        Dim result As UInteger = WaitForSingleObject(m_readHnd, m_readtimeout)
                        If result <> WAIT_OBJECT_0 Then
                            Return 0
                        End If
                        If Not GetOverlappedResult(m_portHnd, ov, dwReadlen, True) Then
                            Return 0
                        End If
                        dwRead += dwReadlen
                        len -= CInt(dwReadlen)
                        count = 0
                        Console.WriteLine("reading a:" & BitConverter.ToString(buff).Replace("-", "").ToLower)
                        If dwRead > 7 AndAlso buff(dwRead - 1) = &H7E AndAlso verifyChecksum(buff, CInt(dwRead)) Then
                            Exit While
                        End If
                    Else
                        If dwReadlen = 0 Then
                            If count >= m_readtimeout \ 2 Then
                                Return 0
                            End If
                            count += 1
                            Sleep(1)
                            Continue While
                        End If
                        dwRead += dwReadlen
                        len -= CInt(dwReadlen)
                        count = 0
                        Console.WriteLine("reading b:" & BitConverter.ToString(buff).Replace("-", "").ToLower)
                        If dwRead > 7 AndAlso buff(dwRead - 1) = &H7E AndAlso verifyChecksum(buff, CInt(dwRead)) Then
                            Exit While
                        End If
                    End If
                End While
                If dwRead = 0 Then
                    Return 0
                End If
            Catch ex As Exception
                m_err = ex.Message
                CancelIo(m_portHnd)
                ClearCommError(m_portHnd, 0, IntPtr.Zero)
                Return 0
            End Try
            CancelIo(m_portHnd)
            ClearCommError(m_portHnd, 0, IntPtr.Zero)
            Return CInt(dwRead)
        End Function
    End Class
End Namespace
