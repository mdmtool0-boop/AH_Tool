Imports System.IO
Imports System.Text
Imports AH_Tools.ColokToolUI

Namespace AH_Tools.Qmslphone
    Public Class DiagInfo
        Public portnum As Integer
        Public Usbdiag As String
    End Class
    Public Class Diagphone
        Public phone As Phone
        Private timeout As UInteger = 10000
        Public Sub New(phone As Phone)
            Me.phone = phone
        End Sub
        Public Sub Write_imeiphone(info As DiagInfo, imei As String, index As Integer)
            phone.SetLibraryMode(LibraryModeEnum.QPhoneMS)
            phone.ConnectToServer(info.portnum, timeout)
            phone.SendSPC(Encoding.ASCII.GetBytes("000000"))
            If WriteIMEI_Dual(imei, index) Then
                RichLogs("OK", Color.GreenYellow, True, True)
            Else
                RichLogs("Failed", Color.Red, True, True)
            End If
            DisconnectServer()
        End Sub
        Public Function WriteIMEI_Dual(imei As String, index As Integer) As Boolean
            Try
                phone.WriteIMEI_DualSIM(imei, index)
                Return True
            Catch
                Return False
            End Try
        End Function
        Public Sub Read_Writecrt(info As DiagInfo, crtfile As String, readcrt As Boolean)
            If ConnectDevice2(info) Then
                If readcrt Then
                    Dim filenya = "/" & User_List.Model.Replace("[", "").Replace("]", "") & "_" & Imei1.imei & "_" & Imei2.imei & "_" & DateTime.Now.ToString("ddMMyyyy") & ".bin"
                    RichLogs("Reading critical_info... ", Color.White, False, False)
                    If Readcritical_info(crtfile & filenya) Then
                        RichLogs("OK", Color.GreenYellow, True, True)
                        RichLogs("Saving : ", Color.White, False, False)
                        RichLink("FILE:" & crtfile & filenya, Color.DeepSkyBlue)
                    Else
                        RichLogs("Failed", Color.Red, True, True)
                    End If
                Else
                    RichLogs("Writing critical_info... ", Color.White, False, False)
                    If Not writecritical_info(crtfile) Then
                        RichLogs("Failed", Color.Red, True, True)
                    Else
                        RichLogs("OK", Color.GreenYellow, True, True)
                    End If
                End If
                DisconnectServer()
            End If
        End Sub
        Public Sub Read_WriteQcn(info As DiagInfo, qcnfile As String, dual As Boolean, readqcn As Boolean, writeqcn As Boolean)
            If ConnectDevice(info, dual) Then
                If readqcn Then
                    Dim sw As String = Nothing
                    If SWVersion Is Nothing Then
                        sw = "OTHER"
                    Else
                        sw = SWVersion
                    End If
                    Dim filenya = "/" & User_List.Model.Replace("[", "").Replace("]", "") & "_" & sw & "_" & Imei1.imei & DateTime.Now.ToString("ddMMyyyy") & ".qcn"
                    RichLogs("Reading... ", Color.White, False, False)
                    If ReadmobileQcn(qcnfile & filenya) Then
                        RichLogs("OK", Color.GreenYellow, True, True)
                        RichLogs("Saving : ", Color.White, False, False)
                        RichLink("FILE:" & qcnfile & filenya, Color.DeepSkyBlue)
                    Else
                        RichLogs("Failed", Color.Red, True, True)
                    End If
                ElseIf writeqcn Then
                    RichLogs("Writing QCN... ", Color.White, False, False)
                    If Not WritemobileQcn(qcnfile) Then
                        RichLogs("Failed", Color.Red, True, True)
                    End If
                End If
                DisconnectServer()
            End If
        End Sub
        Public Sub Infos(info As DiagInfo)
            ipro = 0
            SetLibraryMode()
            If Not ConnectPort(info) Then
                RichLogs("Failed", Color.Red, True, True)
                DisconnectServer()
                Return
            End If
            ReadSoftware_info()
            If Not SendSPC(Encoding.UTF8.GetBytes("000000")) Then
                RichLogs("Failed", Color.Red, True, True)
                DisconnectServer()
                Return
            End If
            ReadImei_info()
            DisconnectServer()
        End Sub
        Public Function ConnectDevice2(info As DiagInfo) As Boolean
            ipro = 0
            SetLibraryMode()
            If Not ConnectPort(info) Then
                RichLogs("Failed", Color.Red, True, True)
                DisconnectServer()
                Return False
            End If
            ReadSoftware_info()
            If Not SendSPC(Encoding.UTF8.GetBytes("000000")) Then
                RichLogs("Failed", Color.Red, True, True)
                DisconnectServer()
                Return False
            End If
            ReadImei_info()
            AddHandler phone.OnNvEvent, AddressOf PhoneOnNvEvent
            Return True
        End Function
        Public Function ConnectDevice(info As DiagInfo, dual As Boolean) As Boolean
            ipro = 0
            SetLibraryMode()
            If Not ConnectPort(info) Then
                RichLogs("Failed", Color.Red, True, True)
                DisconnectServer()
                Return False
            End If
            ReadSoftware_info()
            If Not SendSPC(Encoding.UTF8.GetBytes("000000")) Then
                RichLogs("Failed", Color.Red, True, True)
                DisconnectServer()
                Return False
            End If
            ReadImei_info()
            If Not SetSIMDual(dual) Then
                RichLogs("Failed", Color.Red, True, True)
                DisconnectServer()
                Return False
            End If
            phone.EnableQcnNvItemCallBacks()
            AddHandler phone.OnNvEvent, AddressOf PhoneOnNvEvent
            Return True
        End Function
        Private ipro As Integer = 0
        Public Sub PhoneOnNvEvent(obj As Object, status As String)
            Dim array = status.Split(New Char() {","c})
            Dim start = array(2).Substring(array(2).LastIndexOf(":") + 2).Replace(array(2).Substring(array(2).IndexOf("%")), "")
            If Not String.IsNullOrEmpty(status) Then
                If ipro = 100 Then ipro = 0
                ipro += 1
                Console.WriteLine(ipro)
                ProcessBar1(ipro)
            End If
        End Sub
        Public Sub DisconnectServer()
            phone.DisconnectServer()
            phone.DisconnectAllServers()
        End Sub
        Public Sub SetLibraryMode()
            RichLogs("Opening Port...", Color.White, False, False)
            phone.SetLibraryMode(LibraryModeEnum.QPhoneMS)
            RichLogs("OK", Color.GreenYellow, True, True)
        End Sub
        Public Function ConnectPort(info As DiagInfo) As Boolean
            RichLogs("Connecting to server...", Color.White, False, False)
            Try
                phone.ConnectToServer(info.portnum, timeout)
                If phone.IsPhoneConnected() Then
                    RichLogs("OK", Color.GreenYellow, True, True)
                    Return True
                Else
                    Return False
                End If

            Catch
                Return False
            End Try
        End Function
        Public SWVersion As String
        Public MSM_SW As String
        Public MSM_HW As String
        Public Sub ReadSoftware_info()
            RichLogs("Reading Information...", Color.White, False, True)
            SWVersion = Nothing
            MSM_SW = Nothing
            MSM_HW = Nothing
            phone.DIAG_EXT_BUILD_ID_F(SWVersion, MSM_SW, MSM_HW)
            RichLogs(" ⦁ Msm ver : ", Color.White, False, False)
            RichLogs(MSM_HW, Color.DeepSkyBlue, True, True)
            RichLogs(" ⦁ Model : ", Color.White, False, False)
            RichLogs(MSM_SW, Color.DeepSkyBlue, True, True)
            RichLogs(" ⦁ Software : ", Color.White, False, False)
            RichLogs(SWVersion, Color.DeepSkyBlue, True, True)
        End Sub

        Public Function SendSPC(SPC As Byte()) As Boolean
            RichLogs("Sending SPC... ", Color.White, False, False)
            Try
                phone.SendSPC(SPC)
                RichLogs("OK", Color.GreenYellow, True, True)
                Return True
            Catch
                Return False
            End Try
        End Function
        Public Imei1 As Imei_Info = Nothing
        Public Imei2 As Imei_Info = Nothing
        Public Sub ReadImei_info()
            RichLogs(" ⦁ IMEI1 : ", Color.White, False, False)
            Imei1 = Nothing
            phone.ReadIMEI_DualSIM(Imei1, 0)
            RichLogs(Imei1.imei, Color.DeepSkyBlue, True, True)
            Imei2 = Nothing
            phone.ReadIMEI_DualSIM(Imei2, 1)
            RichLogs(" ⦁ IMEI2 : ", Color.White, False, False)
            RichLogs(Imei2.imei, Color.DeepSkyBlue, True, True)
        End Sub

        Public Function SetSIMDual(dual As Boolean) As Boolean
            Try
                If dual Then
                    RichLogs("Preparing Phone... ", Color.White, False, False)
                    phone.NV_SetTargetSupportMultiSIM(True)
                    RichLogs("OK", Color.GreenYellow, True, True)
                    Return True
                Else
                    RichLogs("Preparing Phone... ", Color.White, False, False)
                    phone.NV_SetTargetSupportMultiSIM(True)
                    RichLogs("OK", Color.GreenYellow, True, True)
                    Return True
                End If
            Catch
                Return False
            End Try
        End Function
        Public Function Readcritical_info(FilePath As String) As Boolean
            Dim targett = "./oem/critical_info"
            Dim ResultCode = -1
            Try
                phone.EFSReadFile(FilePath, targett)
                Return True
            Catch
                Return False
            End Try
        End Function
        Public Function writecritical_info(FilePath As String) As Boolean
            Dim targett = "./oem/critical_info"
            Dim ResultCode = -1
            Try
                phone.EFSWriteFile(FilePath, targett)
                Return True
            Catch
                Return False
            End Try
        End Function
        Public Function ReadmobileQcn(FilePath As String) As Boolean
            Dim ResultCode = -1
            Try
                phone.BackupNVFromMobileToQCN(FilePath, ResultCode)
                Return True
            Catch
                Return False
            End Try
        End Function
        Public Function WritemobileQcn(FilePath As String) As Boolean
            Dim nvItemsCount = -1
            Dim ResultCode As Integer = Nothing
            Try
                phone.LoadNVsFromQCN(FilePath, nvItemsCount, ResultCode)
                Dim i = 10
                Dim qcnresult = False
                While Not qcnresult AndAlso i > 0
                    i -= 1
                    Try
                        phone.NV_WriteNVsToMobile(ResultCode)
                        qcnresult = True
                    Catch ex As Exception
                        RichLogs(" " & ex.Message, Color.Red, True, True)
                    End Try
                End While
                If qcnresult Then
                    RichLogs("OK", Color.GreenYellow, True, True)
                    RichLogs("Syncronizing... ", Color.White, False, False)
                    phone.EFS_SyncWithWait(10000)
                    RichLogs("OK", Color.GreenYellow, True, True)
                    Return True
                Else
                    Return False
                End If
            Catch
                Return False
            End Try
        End Function

        Public Function RebootNormal(delay As Integer) As Boolean
            RichLogs("Rebooting... ", Color.White, False, False)
            Try
                phone.ResetPhone(delay)
                Return True
            Catch
                Return False
            End Try
        End Function
    End Class
End Namespace
