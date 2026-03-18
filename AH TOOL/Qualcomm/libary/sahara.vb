Imports System.IO
Imports System.Runtime.CompilerServices
Imports System.Runtime.InteropServices
Imports System.Text
Imports System.Threading
Imports AH_Tools.AH_Tools.usb
Imports AH_Tools.ColokToolUI

Namespace AH_Tools.Qualcomm.libary
    Public Class sahara
        Public mode As SAHARA_MODE
        Public Sub New(Optional ByVal skipinfo As Boolean = False)

        End Sub
        Private Function HANK_HACK(ByVal mode As SAHARA_MODE) As Boolean
            Me.mode = mode
            Dim packet As New SAHARA_SWITCH_PACKET()
            packet.header.command = SAHARA_CMD.SAHARA_CMD_SWITCH_MODE
            packet.header.size = Marshal.SizeOf(GetType(SAHARA_SWITCH_PACKET))
            packet.mode = SAHARA_MODE.SAHARA_MODE_IMAGE_PENDING
            Dim bytes() As Byte = StructToBytes(packet)
            If Not winUsb.writeqc(bytes) Then
                Return False
            End If
            Dim responsebytes() As Byte = winUsb.readqc()
            If responsebytes.Length = 0 Then
                Return False
            End If
            If Encoding.UTF8.GetString(responsebytes).ToLower().Contains("xml") Then
                Return True
            End If
            Return False
        End Function
        Private Function switch_mode(mode As SAHARA_MODE) As Boolean
            Dim pkt As SAHARA_SWITCH_PACKET = New SAHARA_SWITCH_PACKET()
            pkt.header.command = SAHARA_CMD.SAHARA_CMD_SWITCH_MODE
            pkt.header.size = Marshal.SizeOf(GetType(SAHARA_SWITCH_PACKET))
            pkt.mode = SAHARA_MODE.SAHARA_MODE_IMAGE_PENDING
            Dim bytes = StructToBytes(pkt)
            If winUsb.writeqc(bytes) Then
                Dim responseBytes As Byte() = winUsb.readqc()
                If responseBytes.Length = 48 Then
                    If Not Sending_payload() Then
                        Return False
                    End If
                    Return True
                End If
            End If
            Return False
        End Function
        Private Shared Function Sending_payload() As Boolean
            Try
                Dim num = 0
                Do
                    winUsb.writeqc(Payload_1)
                    Thread.Sleep(10)
                    num += 1
                Loop While num <= 94
                winUsb.writeqc(Payload_0)
                Thread.Sleep(10)
                winUsb.writeqc(Payload_2)
                Thread.Sleep(10)
                winUsb.writeqc(Payload_3)
                Thread.Sleep(10)
                winUsb.writeqc(Payload_4)
                Thread.Sleep(10)
                winUsb.writeqc(Payload_5)
                Thread.Sleep(10)
                winUsb.writeqc(Payload_6)
                Thread.Sleep(10)
                winUsb.writeqc(Payload_7)
                Thread.Sleep(10)
                Dim num2 = 0
                Dim array As Byte() = winUsb.readqc()
                If array.Length = 0 Then
                    Do
                        array = winUsb.readqc()
                        If array.Length <> 0 Then
                            Return True
                        End If
                        num2 += 1
                    Loop While num2 <> 25
                    RichLogs("Failed", Color.Red, True, True)
                    RichLogs("Failed To Sending Payload", Color.Red, False, False)
                    Return False
                End If
            Catch ex As Exception
                RichLogs("Failed", Color.Red, True, True)
                RichLogs($"{ex.Message} ", Color.Red, False, False)
                Return False
            End Try
            Return True
        End Function
        Public Function sahara_start() As Boolean
            ProcessLog("Handshaking devices...")
            RichLogs("Handshaking devices...", Color.White)
            Dim sahara_switch_Mode_packet As New sahara_switch_Mode_packet()
            sahara_switch_Mode_packet.Command = 19
            sahara_switch_Mode_packet.Length = 8
            Dim array(11) As Byte
            Dim recdata = winUsb.readqc(True).ToArray()
            If recdata Is Nothing OrElse recdata.Length = 0 Then
                recdata = New Byte(47) {}
            End If
            Dim sahara_packet As New sahara_packet()
            Dim sahara_hello_packet As sahara_hello_packet = DirectCast(BytesToStuct(recdata, GetType(sahara_hello_packet)), sahara_hello_packet)
            sahara_hello_packet.Reserved = New UInteger(5) {}
            Dim sahara_hello_response As New sahara_hello_response()
            sahara_hello_response.Reserved = New UInteger(5) {}
            Dim sahara_readdata_packet As New sahara_readdata_packet()
            Dim sahara_64b_readdata_packet As New sahara_64b_readdata_packet()
            Dim sahara_end_transfer_packet As New sahara_end_transfer_packet()
            Dim sahara_done_response As New sahara_done_response()
            If sahara_hello_packet.Command <> 1 Then
                If HANK_HACK(SAHARA_MODE.SAHARA_MODE_COMMAND) Then
                    RichLogs("OK", Color.GreenYellow, True, True)
                    mode = SAHARA_MODE.SAHARA_MODE_IMAGE_TX_COMPLETE
                    Return True
                Else
                    RichLogs("Failed", Color.Red, True, True)
                    RichLogs("Device Didn't Give any response, Please Reconect Usb and Try again... !", Color.FromArgb(254, 91, 76), True)
                    Return False
                End If
            End If
            RichLogs("OK", Color.GreenYellow, True, True)
            If User_List.Patch = "auth_v3" Then
                ProcessLog("Sending Payload...")
                RichLogs("Sending Payload...", Color.White, False, False)
                If switch_mode(SAHARA_MODE.SAHARA_MODE_IMAGE_PENDING) Then
                    RichLogs("OK", Color.GreenYellow, True, True)
                Else
                    Return False
                End If
            End If
            sahara_hello_response = New sahara_hello_response()
            RichLogs("Identify Device...", Color.White)
            ProcessLog("Identify Device...")
            sahara_hello_response.Reserved = New UInteger(5) {}
            sahara_hello_response.Command = 2
            sahara_hello_response.Length = 48
            sahara_hello_response.Version = 2
            sahara_hello_response.Version_min = 1
            recdata = StructToBytes(sahara_hello_response, CInt(sahara_hello_response.Length))
            If Not winUsb.writeqc(recdata) Then
                RichLogs("Failed", Color.Red, True, True)
                Return False
            End If
            RichLogs("OK", Color.GreenYellow, True, True)
            If changefirhose(qualcom.loader) Then
                Try
                    RichLogs("Sending Firehouse Loader...", Color.White)
                    ProcessLog("Sending Firehouse Loader... ")
                    Dim transferlength = 0
                    Dim loaderlengh = qualcom.fhloader.Length
                    Dim fileTransfer As New FileTransfer(qualcom.fhloader)
                    Dim success As Boolean
                    Do
                        success = False
                        recdata = winUsb.readqc()
                        If recdata.Length = 0 Then
                            RichLogs("Failed", Color.Red, True, True)
                            Return False
                        End If
                        sahara_packet = DirectCast(BytesToStuct(recdata, GetType(sahara_packet)), sahara_packet)
                        Console.WriteLine("sahara_packet.Command:" & sahara_packet.Command & "sahara_packet.len:" & sahara_packet.Length)
                        If sahara_packet.Command = 3 Then
                            sahara_readdata_packet = DirectCast(BytesToStuct(recdata, GetType(sahara_readdata_packet)), sahara_readdata_packet)
                            transferlength += fileTransfer.transfer(CInt(sahara_readdata_packet.Offset), CInt(sahara_readdata_packet.SLength))
                            ProcessBar1(transferlength, loaderlengh)
                        ElseIf sahara_packet.Command = 18 Then
                            sahara_64b_readdata_packet = DirectCast(BytesToStuct(recdata, GetType(sahara_64b_readdata_packet)), sahara_64b_readdata_packet)
                            transferlength += fileTransfer.transfer(CInt(sahara_64b_readdata_packet.Offset), CInt(sahara_64b_readdata_packet.SLength))
                            ProcessBar1(transferlength, loaderlengh)
                        ElseIf sahara_packet.Command = 4 Then
                            sahara_end_transfer_packet = DirectCast(BytesToStuct(recdata, GetType(sahara_end_transfer_packet)), sahara_end_transfer_packet)
                            If sahara_end_transfer_packet.Status_Conflict <> 0 Then
                                success = False
                            Else
                                success = True
                            End If
                            Exit Do
                        Else
                            RichLogs("Failed Sahara transfer", Color.Red, True, True)
                            Return False
                        End If
                        If all_woker.worker.CancellationPending Then
                            Return False
                        End If
                    Loop While Not success
                    sahara_packet.Command = 5
                    sahara_packet.Length = 8
                    Dim transfer() As Byte = StructToBytes(sahara_packet, 8)
                    For i As Integer = 8 To transfer.Length - 1
                        transfer(i) = 0
                        ProcessBar1(i, transfer.Length)
                    Next i
                    If Not winUsb.writeqc(transfer) Then
                        RichLogs("Failed", Color.Red, True, True)
                        Return False
                    End If
                    recdata = winUsb.readqc()
                    If recdata.Length = 0 Then
                        recdata = New Byte(47) {}
                    End If
                    sahara_done_response = DirectCast(BytesToStuct(recdata, GetType(sahara_done_response)), sahara_done_response)
                    If sahara_done_response.Command = 6 Then
                        RichLogs("OK", Color.GreenYellow, True, True)
                        mode = SAHARA_MODE.SAHARA_MODE_IMAGE_TX_COMPLETE
                        ProcessBar1(recdata.Length, recdata.Length)
                        Return True
                    Else
                        RichLogs($"Failed sahara response#: {sahara_done_response.Command}", Color.Red, True, True)
                    End If
                Catch
                End Try
            End If
            Return False
        End Function
        Private Function changefirhose(ByVal loader As fhloder) As Boolean
            If loader = fhloder.auto Then
                RichLogs("Using Auto Loader Selection...", Color.White)
            ElseIf loader = fhloder.server Then
                RichLogs("Downloading Loader...", Color.White)
                qualcom.fhloader = User_Services.programsdata(User_List.Brand, User_List.Devices + " " + User_List.Model, "programs.bin")
                If qualcom.fhloader IsNot Nothing Then
                    RichLogs("OK", Color.GreenYellow, True, True)
                    Return True
                Else
                    RichLogs("Failed", Color.Red, True, True)
                End If
            ElseIf loader = fhloder.manual Then
                RichLogs("Load Loader...", Color.White)
                If File.Exists(qualcom.CustomFirhose) Then
                    qualcom.fhloader = File.ReadAllBytes(qualcom.CustomFirhose)
                    RichLogs("OK", Color.GreenYellow, True, True)
                    Return True
                Else
                    RichLogs("Failed", Color.Red, True, True)
                End If
            End If
            Return False
        End Function
        Public Function BytesToStuct(ByVal bytes() As Byte, ByVal type As Type) As Object
            Dim length As Integer = Marshal.SizeOf(type)
            If length > bytes.Length Then
                Return Nothing
            End If
            Dim intPtr As IntPtr = Marshal.AllocHGlobal(length)
            Marshal.Copy(bytes, 0, intPtr, length)
            Dim result As Object = Marshal.PtrToStructure(intPtr, type)
            Marshal.FreeHGlobal(intPtr)
            Return result
        End Function
        Public Function StructToBytes(ByVal structObj As Object, Optional ByVal length As Integer = 48) As Byte()
            Dim data(length - 1) As Byte
            Dim intPtr As IntPtr = Marshal.AllocHGlobal(length)
            Marshal.StructureToPtr(structObj, intPtr, False)
            Marshal.Copy(intPtr, data, 0, length)
            Marshal.FreeHGlobal(intPtr)
            Return data
        End Function
    End Class
End Namespace
