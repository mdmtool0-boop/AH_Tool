
Imports AH_Tools.AH_Tools.usb
Imports AH_Tools.ColokToolUI.Xtra_Mod
Imports AH_Tools.ColokToolUI
Public Class hisi
    Public Shared Flasher As ImageFlasher
    Public Sub New()
        Flasher = New ImageFlasher()
    End Sub
    Public Shared Sub Wait(ByVal interval As Integer)
        Dim th = New Stopwatch()
        th.Start()
        Do
            Application.DoEvents()
        Loop While th.ElapsedMilliseconds < interval
    End Sub
    Public Shared Function Write_Image(data As String, address As UInteger, value As Integer) As Boolean
        Try
            If all_woker.worker.CancellationPending Then
                all_woker.worker.Dispose()
                Return False
            End If
            RichLogs($"Writing ", Color.White)
            RichLogs($"AH_Tools {value}", Color.DeepSkyBlue, True)
            RichLogs("...", Color.White)
            Dim filedata = User_Services.programsdata("HUAWEI", "Kirin", data)
            If filedata Is Nothing Then
                RichLogs($"Failed", Color.Red, True, True)
                RichLogs("Info : Loader Data File corrupt", Color.Red, True, True)
                Return False
            End If
            Wait(2000)
            If Flasher.Write(filedata, address) Then
                RichLogs("OK", Color.GreenYellow, True, True)
                Return True
            End If
            RichLogs($"Failed", Color.Red, True, True)
            RichLogs("Info : Write Data failed!", Color.Red, True, True)
            Return False
        Catch ex As Exception
            RichLogs($"Failed", Color.Red, True, True)
            RichLogs($"Info : {ex.Message}", Color.Red, True, True)
            Return False
        End Try
    End Function
    Public Function UnlockBL(cpid As String, port As String) As Boolean
        ProcessLog("Handshaking...")
        RichLogs("Handshaking...", Color.White)
        Flasher.Open(port)
        RichLogs("OK", Color.GreenYellow, True, True)
        Select Case cpid
            Case "65x_1"
                Dim Loader1 = "001.img"
                Dim Loader2 = "010.img"
                If Write_Image(Loader1, &H20000, 1) Then
                    If Write_Image(Loader2, &H10000000, 2) Then
                        Flasher.Close()
                        Return True
                    End If
                End If
                Flasher.Close()
                Return False
            Case "65x_2"
                Dim Loader1 = "002.img"
                Dim Loader2 = "020.img"
                If Write_Image(Loader1, &H20000, 1) Then
                    If Write_Image(Loader2, &H10000000, 2) Then
                        Flasher.Close()
                        Return True
                    End If
                End If
                Flasher.Close()
                Return False
            Case "659"
                Dim Loader1 = "002.img"
                Dim Loader2 = "020.img"
                If Write_Image(Loader1, &H20000, 1) Then
                    If Write_Image(Loader2, &H10000000, 2) Then
                        Flasher.Close()
                        Return True
                    End If
                End If
                Flasher.Close()
                Return False
            Case "620"
                Dim Loader1 = "KIRIN620_a.img"
                Dim Loader2 = "KIRIN620_b.img"
                If Write_Image(Loader1, &HF9800800UI, 1) Then
                    If Write_Image(Loader2, &H6800000, 2) Then
                        Flasher.Close()
                        Return True
                    End If
                End If
                Flasher.Close()
                Return False
            Case "650"
                Dim Loader1 = "KIRIN650_a.img"
                Dim Loader2 = "KIRIN650_b.img"
                If Write_Image(Loader1, &H20000, 1) Then
                    If Write_Image(Loader2, &H10000000, 2) Then
                        Flasher.Close()
                        Return True
                    End If
                End If
                Flasher.Close()
                Return False
            Case "655"
                Dim Loader1 = "KIRIN655_a.img"
                Dim Loader2 = "KIRIN655_b.img"
                If Write_Image(Loader1, &H20000, 1) Then
                    If Write_Image(Loader2, &H10000000, 2) Then
                        Flasher.Close()
                        Return True
                    End If
                End If
                Flasher.Close()
                Return False
            Case "658"
                Dim Loader1 = "KIRIN658_a.img"
                Dim Loader2 = "KIRIN658_b.img"
                If Write_Image(Loader1, &H20000, 1) Then
                    If Write_Image(Loader2, &H10000000, 2) Then
                        Flasher.Close()
                        Return True
                    End If
                End If
                Flasher.Close()
                Return False
            Case "620_1"
                Dim Loader1 = "003.img"
                Dim Loader2 = "030.img"
                If Write_Image(Loader1, &H20000, 1) Then
                    If Write_Image(Loader2, &H10000000, 2) Then
                        Flasher.Close()
                        Return True
                    End If
                End If
                Flasher.Close()
                Return False
            Case "620_2"
                Dim Loader1 = "004.img"
                Dim Loader2 = "040.img"
                If Write_Image(Loader1, &H20000, 1) Then
                    If Write_Image(Loader2, &H10000000, 2) Then
                        Flasher.Close()
                        Return True
                    End If
                End If
                Flasher.Close()
                Return False
            Case "710"
                Dim Loader1 = "100.img"
                Dim Loader2 = "700.img"
                Dim Loader3 = "120.img"
                Dim Loader4 = "012.img"
                Dim Loader5 = "919.img"
                Dim Loader6 = "033.img"
                Dim Loader7 = "077.img"
                Dim a307 = New Byte() {&HCD, &H0, &HFF, &H0, &H82, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H22, &H1, &H0, &H10, &H0, &H0, &H8C, &H28}
                Dim a308 = New Byte() {&HCD, &H0, &HFF, &H0, &H3, &H0, &H0, &H0, &H0, &H0, &H0, &H1C, &H0, &H4, &H0, &H0, &H0, &H0, &H0, &H0, &H53, &H57, &H56, &H45, &H52, &H53, &H49, &H0, &H0, &H0, &H0, &H0, &H5, &H0, &H0, &H0, &HF4, &HAD, &HC8, &HDA, &H54, &H38, &H33, &H30, &H30, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H1, &H0, &H0, &H0, &H42, &H4F, &H41, &H52, &H44, &H49, &H44, &H0, &H1, &H0, &H0, &H0, &H20, &H0, &H0, &H0, &HAD, &H20, &HF7, &HED, &H4E, &H57, &H35, &H48, &H55, &H44, &H31, &H38, &H42, &H34, &H30, &H32, &H30, &H39, &H38, &H34, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H2, &H0, &H0, &H0, &H53, &H4E, &H0, &H0, &H0, &H0, &H0, &H0, &H1, &H0, &H0, &H0, &H20, &H0, &H0, &H0, &H92, &HB4, &HA8, &HB7, &H48, &H59, &H4A, &H4E, &H57, &H31, &H38, &H41, &H32, &H37, &H30, &H30, &H31, &H38, &H36, &H32, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H3, &H0, &H0, &H0, &H4D, &H41, &H43, &H41, &H44, &H44, &H52, &H0, &H1, &H0, &H0, &H0, &H20, &H0, &H0, &H0, &HCE, &H56, &H79, &H29, &H4D, &H41, &H43, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H4, &H0, &H0, &H0, &H57, &H45, &H42, &H50, &H57, &H44, &H0, &H0, &H1, &H0, &H0, &H0, &H10, &H0, &H0, &H0, &H6D, &HE3, &H7E, &H71, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H5, &H0, &H0, &H0, &H49, &H4D, &H45, &H49, &H0, &H0, &H0, &H0, &H1, &H0, &H0, &H0, &H9, &H0, &H0, &H0, &H84, &HCC, &HF9, &H92, &H49, &H4D, &H45, &H49, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H6, &H0, &H0, &H0, &H52, &H53, &H56, &H36, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H68, &H0, &H0, &H0, &HBE, &HEA, &H9B, &HA, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H7, &H0, &H0, &H0, &H52, &H53, &H56, &H37, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H68, &H0, &H0, &H0, &HD2, &HFE, &H2E, &HEA, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H33, &HC1}
                Dim a309 = New Byte() {&HCD, &H0, &HFF, &H0, &H3, &H0, &H0, &H0, &H0, &H4, &H0, &H1C, &H0, &H4, &H0, &H0, &H8, &H0, &H0, &H0, &H52, &H53, &H56, &H38, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H68, &H0, &H0, &H0, &H83, &H9D, &HD0, &H5E, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H9, &H0, &H0, &H0, &H52, &H53, &H56, &H39, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H68, &H0, &H0, &H0, &HEF, &H89, &H65, &HBE, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &HA, &H0, &H0, &H0, &H52, &H53, &H56, &H31, &H30, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H68, &H0, &H0, &H0, &H41, &H81, &H0, &H25, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &HB, &H0, &H0, &H0, &H52, &H53, &H56, &H31, &H31, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H68, &H0, &H0, &H0, &HC8, &HE6, &H83, &H47, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &HC, &H0, &H0, &H0, &H52, &H53, &H56, &H31, &H32, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H68, &H0, &H0, &H0, &H5E, &H6C, &HB6, &H35, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &HD, &H0, &H0, &H0, &H52, &H53, &H56, &H31, &H33, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H68, &H0, &H0, &H0, &HD7, &HB, &H35, &H57, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &HE, &H0, &H0, &H0, &H52, &H53, &H56, &H31, &H34, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H68, &H0, &H0, &H0, &H94, &H69, &HE1, &HAA, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &HF, &H0, &H0, &H0, &H52, &H53, &H56, &H31, &H35, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H68, &H0, &H0, &H0, &H1D, &HE, &H62, &HC8, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H9F, &HA9}
                Dim a310 = New Byte() {&HCD, &H0, &HFF, &H0, &H3, &H0, &H0, &H0, &H0, &H8, &H0, &H1C, &H0, &H4, &H0, &H0, &H10, &H0, &H0, &H0, &H54, &H50, &H43, &H4F, &H4C, &H4F, &H52, &H0, &H1, &H0, &H0, &H0, &H68, &H0, &H0, &H0, &H94, &H1, &H25, &HD5, &H62, &H6C, &H61, &H63, &H6B, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H11, &H0, &H0, &H0, &H44, &H48, &H43, &H50, &H53, &H45, &H54, &H0, &H1, &H0, &H0, &H0, &H28, &H0, &H0, &H0, &H72, &H5F, &H48, &H3A, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H12, &H0, &H0, &H0, &H43, &H55, &H52, &H50, &H52, &H4F, &H46, &H0, &H1, &H0, &H0, &H0, &H1, &H0, &H0, &H0, &HDB, &H46, &H38, &HEA, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H13, &H0, &H0, &H0, &H46, &H57, &H45, &H4E, &H0, &H0, &H0, &H0, &H1, &H0, &H0, &H0, &H1, &H0, &H0, &H0, &HFD, &HA, &H5D, &HCF, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H14, &H0, &H0, &H0, &H57, &H41, &H4E, &H50, &H49, &H4E, &H47, &H0, &H1, &H0, &H0, &H0, &H1, &H0, &H0, &H0, &HD3, &H6B, &H43, &H4F, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H15, &H0, &H0, &H0, &H49, &H50, &H46, &H4C, &H54, &H45, &H4E, &H0, &H1, &H0, &H0, &H0, &H1, &H0, &H0, &H0, &H8B, &HA5, &H9E, &HEC, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H16, &H0, &H0, &H0, &H54, &H4C, &H54, &H45, &H4E, &H0, &H0, &H0, &H1, &H0, &H0, &H0, &H1, &H0, &H0, &H0, &H5F, &H5E, &HBD, &HFF, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H17, &H0, &H0, &H0, &H49, &H50, &H46, &H4C, &H54, &H30, &H0, &H0, &H1, &H0, &H0, &H0, &H40, &H0, &H0, &H0, &H93, &H91, &H5A, &H6E, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H4A, &HFB}
                Dim a311 = New Byte() {&HCD, &H0, &HFF, &H0, &H3, &H0, &H0, &H0, &H0, &HC, &H0, &H1C, &H0, &H4, &H0, &H0, &H18, &H0, &H0, &H0, &H49, &H50, &H46, &H4C, &H54, &H31, &H0, &H0, &H1, &H0, &H0, &H0, &H40, &H0, &H0, &H0, &H2, &H51, &H83, &H5F, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H19, &H0, &H0, &H0, &H49, &H50, &H46, &H4C, &H54, &H32, &H0, &H0, &H1, &H0, &H0, &H0, &H40, &H0, &H0, &H0, &H96, &H3, &H1D, &H55, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H1A, &H0, &H0, &H0, &H49, &H50, &H46, &H4C, &H54, &H33, &H0, &H0, &H1, &H0, &H0, &H0, &H40, &H0, &H0, &H0, &HE1, &HD3, &HF8, &H1F, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H1B, &H0, &H0, &H0, &H49, &H50, &H46, &H4C, &H54, &H34, &H0, &H0, &H1, &H0, &H0, &H0, &H40, &H0, &H0, &H0, &HBE, &HA6, &H21, &H40, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H1C, &H0, &H0, &H0, &H49, &H50, &H46, &H4C, &H54, &H35, &H0, &H0, &H1, &H0, &H0, &H0, &H40, &H0, &H0, &H0, &HC4, &H54, &H74, &HDF, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H1D, &H0, &H0, &H0, &H49, &H50, &H46, &H4C, &H54, &H36, &H0, &H0, &H1, &H0, &H0, &H0, &H40, &H0, &H0, &H0, &H50, &H6, &HEA, &HD5, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H1E, &H0, &H0, &H0, &H49, &H50, &H46, &H4C, &H54, &H37, &H0, &H0, &H1, &H0, &H0, &H0, &H40, &H0, &H0, &H0, &H27, &HD6, &HF, &H9F, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H1F, &H0, &H0, &H0, &H49, &H50, &H46, &H4C, &H54, &H38, &H0, &H0, &H1, &H0, &H0, &H0, &H40, &H0, &H0, &H0, &HEE, &HEC, &H58, &H6A, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &HDB, &H10}
                Dim a312 = New Byte() {&HCD, &H0, &HFF, &H0, &H90, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H22, &H1, &H0, &H10, &H0, &H0, &HEF, &H4B}
                If Not Write_Image(Loader1, &H22000, 1) Then
                    Flasher.Close()
                    Return False
                End If
                If Not Write_Image(Loader2, &H6000D000, 2) Then
                    Flasher.Close()
                    Return False
                End If
                RichLogs("Patching bootloader... ", Color.White, False, False)
                Flasher.WriteData(a307)
                Flasher.WriteData(a308)
                Flasher.WriteData(a309)
                Flasher.WriteData(a310)
                Flasher.WriteData(a311)
                Flasher.WriteData(a312)
                RichLogs("OK", Color.GreenYellow, True, True)
                Flasher.Close()
                ProcessLog("Waiting for HUAWEI USB COM 1.0...")
                RichLogs("Please disconnect the phone, reconnect the battery", Color.DeepSkyBlue, True, True)
                RichLogs("reconnect the test points. Note, do not turn on the phone", Color.DeepSkyBlue, True, True)
                RichLogs("Waiting for HUAWEI USB COM 1.0... ", Color.White, False, False)
                If Not usbstate.finderusb(New List(Of String)() From {"Ports"}, "Ports") Then
                    RichLogs($"Failed", Color.Red, True, True)
                    RichLogs($"Info : Device Not Found!", Color.Red, True, True)
                    Return False
                End If
                RichLogs(usbstate.portcom, Color.GreenYellow, True, True)
                Flasher.Open(usbstate.portcom)
                If Write_Image(Loader3, &H22000, 1) Then
                    If Write_Image(Loader4, &H6000D000, 2) Then
                        If Write_Image(Loader5, &H24118, 3) Then
                            If Write_Image(Loader6, &H1C800000, 4) Then
                                If Write_Image(Loader7, &H1C000000, 5) Then
                                    Flasher.Close()
                                    RichLogs("Warning: Do not disconnect the battery, only the cable", Color.DeepSkyBlue, True, True)
                                    Return True
                                End If
                            End If
                        End If
                    End If
                End If
                Flasher.Close()
                Return False
            Case "710F"
                Dim Loader1 = "100.img"
                Dim Loader2 = "700.img"
                Dim Loader3 = "120.img"
                Dim Loader4 = "012.img"
                Dim Loader5 = "919.img"
                Dim Loader6 = "033.img"
                Dim Loader7 = "077.img"
                Dim a391 = New Byte() {&HCD, &H0, &HFF, &H7A, &H56}
                Dim a392 As Byte() = {&HCD, &H0, &HFF, &H0, &H2, &H0, &H0, &H0, &H3, &H0, &H0, &H0, &H0, &H0, &HA2, &H0, &H0, &H10, &H0, &H0, &HFF, &HB7}
                Dim a393 = New Byte() {&HCD, &H0, &HFF, &H0, &H3, &H0, &H0, &H0, &H0, &H0, &H0, &H1C, &H0, &H4, &H0, &H0, &H0, &H0, &H0, &H0, &H53, &H57, &H56, &H45, &H52, &H53, &H49, &H0, &H0, &H0, &H0, &H0, &H5, &H0, &H0, &H0, &HF4, &HAD, &HC8, &HDA, &H54, &H38, &H33, &H30, &H30, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H1, &H0, &H0, &H0, &H42, &H4F, &H41, &H52, &H44, &H49, &H44, &H0, &H1, &H0, &H0, &H0, &H20, &H0, &H0, &H0, &HAD, &H20, &HF7, &HED, &H4E, &H57, &H35, &H48, &H55, &H44, &H31, &H38, &H42, &H34, &H30, &H32, &H30, &H39, &H38, &H34, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H2, &H0, &H0, &H0, &H53, &H4E, &H0, &H0, &H0, &H0, &H0, &H0, &H1, &H0, &H0, &H0, &H20, &H0, &H0, &H0, &H92, &HB4, &HA8, &HB7, &H48, &H59, &H4A, &H4E, &H57, &H31, &H38, &H41, &H32, &H37, &H30, &H30, &H31, &H38, &H36, &H32, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H3, &H0, &H0, &H0, &H4D, &H41, &H43, &H41, &H44, &H44, &H52, &H0, &H1, &H0, &H0, &H0, &H20, &H0, &H0, &H0, &HCE, &H56, &H79, &H29, &H4D, &H41, &H43, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H4, &H0, &H0, &H0, &H57, &H45, &H42, &H50, &H57, &H44, &H0, &H0, &H1, &H0, &H0, &H0, &H10, &H0, &H0, &H0, &H6D, &HE3, &H7E, &H71, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H5, &H0, &H0, &H0, &H49, &H4D, &H45, &H49, &H0, &H0, &H0, &H0, &H1, &H0, &H0, &H0, &H9, &H0, &H0, &H0, &H84, &HCC, &HF9, &H92, &H49, &H4D, &H45, &H49, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H6, &H0, &H0, &H0, &H52, &H53, &H56, &H36, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H68, &H0, &H0, &H0, &HBE, &HEA, &H9B, &HA, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H7, &H0, &H0, &H0, &H52, &H53, &H56, &H37, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H68, &H0, &H0, &H0, &HD2, &HFE, &H2E, &HEA, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H33, &HC1}
                Dim a394 = New Byte() {&HCD, &H0, &HFF, &H0, &H3, &H0, &H0, &H0, &H0, &H2, &H0, &H1C, &H0, &H4, &H0, &H0, &H8, &H0, &H0, &H0, &H52, &H53, &H56, &H38, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H68, &H0, &H0, &H0, &H83, &H9D, &HD0, &H5E, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H9, &H0, &H0, &H0, &H52, &H53, &H56, &H39, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H68, &H0, &H0, &H0, &HEF, &H89, &H65, &HBE, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &HA, &H0, &H0, &H0, &H52, &H53, &H56, &H31, &H30, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H68, &H0, &H0, &H0, &H41, &H81, &H0, &H25, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &HB, &H0, &H0, &H0, &H52, &H53, &H56, &H31, &H31, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H68, &H0, &H0, &H0, &HC8, &HE6, &H83, &H47, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &HC, &H0, &H0, &H0, &H52, &H53, &H56, &H31, &H32, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H68, &H0, &H0, &H0, &H5E, &H6C, &HB6, &H35, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &HD, &H0, &H0, &H0, &H52, &H53, &H56, &H31, &H33, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H68, &H0, &H0, &H0, &HD7, &HB, &H35, &H57, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &HE, &H0, &H0, &H0, &H52, &H53, &H56, &H31, &H34, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H68, &H0, &H0, &H0, &H94, &H69, &HE1, &HAA, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &HF, &H0, &H0, &H0, &H52, &H53, &H56, &H31, &H35, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H68, &H0, &H0, &H0, &H1D, &HE, &H62, &HC8, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &HBA, &H70}
                Dim a395 = New Byte() {&HCD, &H0, &HFF, &H0, &H3, &H0, &H0, &H0, &H0, &H4, &H0, &H1C, &H0, &H4, &H0, &H0, &H10, &H0, &H0, &H0, &H54, &H50, &H43, &H4F, &H4C, &H4F, &H52, &H0, &H1, &H0, &H0, &H0, &H68, &H0, &H0, &H0, &H94, &H1, &H25, &HD5, &H62, &H6C, &H61, &H63, &H6B, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H11, &H0, &H0, &H0, &H44, &H48, &H43, &H50, &H53, &H45, &H54, &H0, &H1, &H0, &H0, &H0, &H28, &H0, &H0, &H0, &H72, &H5F, &H48, &H3A, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H12, &H0, &H0, &H0, &H43, &H55, &H52, &H50, &H52, &H4F, &H46, &H0, &H1, &H0, &H0, &H0, &H1, &H0, &H0, &H0, &HDB, &H46, &H38, &HEA, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H13, &H0, &H0, &H0, &H46, &H57, &H45, &H4E, &H0, &H0, &H0, &H0, &H1, &H0, &H0, &H0, &H1, &H0, &H0, &H0, &HFD, &HA, &H5D, &HCF, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H14, &H0, &H0, &H0, &H57, &H41, &H4E, &H50, &H49, &H4E, &H47, &H0, &H1, &H0, &H0, &H0, &H1, &H0, &H0, &H0, &HD3, &H6B, &H43, &H4F, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H15, &H0, &H0, &H0, &H49, &H50, &H46, &H4C, &H54, &H45, &H4E, &H0, &H1, &H0, &H0, &H0, &H1, &H0, &H0, &H0, &H8B, &HA5, &H9E, &HEC, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H16, &H0, &H0, &H0, &H54, &H4C, &H54, &H45, &H4E, &H0, &H0, &H0, &H1, &H0, &H0, &H0, &H1, &H0, &H0, &H0, &H5F, &H5E, &HBD, &HFF, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H17, &H0, &H0, &H0, &H49, &H50, &H46, &H4C, &H54, &H30, &H0, &H0, &H1, &H0, &H0, &H0, &H40, &H0, &H0, &H0, &H93, &H91, &H5A, &H6E, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H1, &H49}
                Dim a396 = New Byte() {&HCD, &H0, &HFF, &H0, &H3, &H0, &H0, &H0, &H0, &H6, &H0, &H1C, &H0, &H4, &H0, &H0, &H18, &H0, &H0, &H0, &H49, &H50, &H46, &H4C, &H54, &H31, &H0, &H0, &H1, &H0, &H0, &H0, &H40, &H0, &H0, &H0, &H2, &H51, &H83, &H5F, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H19, &H0, &H0, &H0, &H49, &H50, &H46, &H4C, &H54, &H32, &H0, &H0, &H1, &H0, &H0, &H0, &H40, &H0, &H0, &H0, &H96, &H3, &H1D, &H55, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H1A, &H0, &H0, &H0, &H49, &H50, &H46, &H4C, &H54, &H33, &H0, &H0, &H1, &H0, &H0, &H0, &H40, &H0, &H0, &H0, &HE1, &HD3, &HF8, &H1F, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H1B, &H0, &H0, &H0, &H49, &H50, &H46, &H4C, &H54, &H34, &H0, &H0, &H1, &H0, &H0, &H0, &H40, &H0, &H0, &H0, &HBE, &HA6, &H21, &H40, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H1C, &H0, &H0, &H0, &H49, &H50, &H46, &H4C, &H54, &H35, &H0, &H0, &H1, &H0, &H0, &H0, &H40, &H0, &H0, &H0, &HC4, &H54, &H74, &HDF, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H1D, &H0, &H0, &H0, &H49, &H50, &H46, &H4C, &H54, &H36, &H0, &H0, &H1, &H0, &H0, &H0, &H40, &H0, &H0, &H0, &H50, &H6, &HEA, &HD5, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H1E, &H0, &H0, &H0, &H49, &H50, &H46, &H4C, &H54, &H37, &H0, &H0, &H1, &H0, &H0, &H0, &H40, &H0, &H0, &H0, &H27, &HD6, &HF, &H9F, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H1F, &H0, &H0, &H0, &H49, &H50, &H46, &H4C, &H54, &H38, &H0, &H0, &H1, &H0, &H0, &H0, &H40, &H0, &H0, &H0, &HEE, &HEC, &H58, &H6A, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &HB5, &H7B}
                Dim a397 = New Byte() {&HCD, &H0, &HFF, &H0, &H10, &H0, &H0, &H0, &H3, &H0, &H0, &H0, &H0, &H0, &HA2, &H0, &H0, &H10, &H0, &H0, &H9C, &HD4}
                If Not Write_Image(Loader1, &H22000, 1) Then
                    Flasher.Close()
                    Return False
                End If
                If Not Write_Image(Loader2, &H6000D000, 2) Then
                    Flasher.Close()
                    Return False
                End If
                RichLogs("Patching bootloader... ", Color.White, False, False)
                Flasher.WriteData(a391)
                Flasher.WriteData(a391)
                Flasher.WriteData(a392)
                Flasher.WriteData(a393)
                Flasher.WriteData(a394)
                Flasher.WriteData(a395)
                Flasher.WriteData(a396)
                Flasher.WriteData(a397)
                RichLogs("OK", Color.GreenYellow, True, True)
                Flasher.Close()
                ProcessLog("Waiting for HUAWEI USB COM 1.0...")
                RichLogs("Please disconnect the phone, reconnect the battery", Color.DeepSkyBlue, True, True)
                RichLogs("reconnect the test points. Note, do not turn on the phone", Color.DeepSkyBlue, True, True)
                RichLogs("Waiting for HUAWEI USB COM 1.0... ", Color.White, False, False)
                If Not usbstate.finderusb(New List(Of String)() From {"Ports"}, "Ports") Then
                    RichLogs($"Failed", Color.Red, True, True)
                    RichLogs($"Info : Device Not Found!", Color.Red, True, True)
                    Return False
                End If
                RichLogs(usbstate.portcom, Color.GreenYellow, True, True)
                Flasher.Open(usbstate.portcom)
                If Write_Image(Loader3, &H22000, 1) Then
                    If Write_Image(Loader4, &H6000D000, 2) Then
                        If Write_Image(Loader5, &H24118, 3) Then
                            If Write_Image(Loader6, &H1C800000, 4) Then
                                If Write_Image(Loader7, &H1C000000, 5) Then
                                    Flasher.Close()
                                    RichLogs("Warning: Do not disconnect the battery, only the cable", Color.DeepSkyBlue, True, True)
                                    Return True
                                End If
                            End If
                        End If
                    End If
                End If
                Flasher.Close()
                Return False
            Case "710_V1"
                Dim Loader1 = "KIRIN710_V1_a.img"
                Dim Loader2 = "KIRIN710_V1_b.img"
                Dim Loader3 = "KIRIN710_V1_c.img"
                If Write_Image(Loader1, &H22000, 1) Then
                    If Write_Image(Loader2, &H6000D000, 2) Then
                        If Write_Image(Loader3, &H1C000000, 3) Then
                            Flasher.Close()
                            Return True
                        End If
                    End If
                End If
                Flasher.Close()
                Return False
            Case "710F_V1"
                Dim Loader1 = "KIRIN710F_V1_a.img"
                Dim Loader2 = "KIRIN710F_V1_b.img"
                Dim Loader3 = "KIRIN710F_V1_c.img"
                If Write_Image(Loader1, &H22000, 1) Then
                    If Write_Image(Loader2, &H6000D000, 2) Then
                        If Write_Image(Loader3, &H1C000000, 3) Then
                            Flasher.Close()
                            Return True
                        End If
                    End If
                End If
                Flasher.Close()
                Return False
            Case "710F_V2"
                Dim Loader1 = "KIRIN710F_V1_a.img"
                Dim Loader2 = "KIRIN710F_V1_b.img"
                Dim Loader3 = "KIRIN710F_V1_c.img"
                If Write_Image(Loader1, &H22000, 1) Then
                    If Write_Image(Loader2, &H6000D000, 2) Then
                        If Write_Image(Loader3, &H1C000000, 3) Then
                            Flasher.Close()
                            Return True
                        End If
                    End If
                End If
                Flasher.Close()
                Return False
            Case "810"
                Dim Loader1 = "KIRIN810_a.img"
                Dim Loader2 = "KIRIN810_b.img"
                Dim Loader3 = "KIRIN810_c.img"
                If Write_Image(Loader1, &H20000, 1) Then
                    If Write_Image(Loader2, &H60000000, 2) Then
                        If Write_Image(Loader3, &H1C000000, 3) Then
                            Flasher.Close()
                            Return True
                        End If
                    End If
                End If
                Flasher.Close()
                Return False
            Case "910"
                Dim Loader1 = "KIRIN910_a.img"
                Dim Loader2 = "KIRIN910_b.img"
                If Write_Image(Loader1, &H20000, 1) Then
                    If Write_Image(Loader2, &H10000000, 2) Then
                        Flasher.Close()
                        Return True
                    End If
                End If
                Flasher.Close()
                Return False
            Case "920"
                Dim Loader1 = "KIRIN920_a.img"
                Dim Loader2 = "KIRIN920_b.img"
                If Write_Image(Loader1, &H20000, 1) Then
                    If Write_Image(Loader2, &H10000000, 2) Then
                        Flasher.Close()
                        Return True
                    End If
                End If
                Flasher.Close()
                Return False
            Case "925"
                Dim Loader1 = "005.img"
                Dim Loader2 = "050.img"
                If Write_Image(Loader1, &H20000, 1) Then
                    If Write_Image(Loader2, &H10000000, 2) Then
                        Flasher.Close()
                        Return True
                    End If
                End If
                Flasher.Close()
                Return False
            Case "930"
                Dim Loader1 = "KIRIN930_a.img"
                Dim Loader2 = "KIRIN930_b.img"
                If Write_Image(Loader1, &H20000, 1) Then
                    If Write_Image(Loader2, &H10000000, 2) Then
                        Flasher.Close()
                        Return True
                    End If
                End If
                Flasher.Close()
                Return False
            Case "935"
                Dim Loader1 = "006.img"
                Dim Loader2 = "060.img"
                If Write_Image(Loader1, &H20000, 1) Then
                    If Write_Image(Loader2, &H10000000, 2) Then
                        Flasher.Close()
                        Return True
                    End If
                End If
                Flasher.Close()
                Return False
            Case "950"
                Dim Loader1 = "007.img"
                Dim Loader2 = "070.img"
                If Write_Image(Loader1, &H20000, 1) Then
                    If Write_Image(Loader2, &H10000000, 2) Then
                        Flasher.Close()
                        Return True
                    End If
                End If
                Flasher.Close()
                Return False
            Case "955"
                Dim Loader1 = "KIRIN955_a.img"
                Dim Loader2 = "KIRIN955_b.img"
                If Write_Image(Loader1, &H20000, 1) Then
                    If Write_Image(Loader2, &H10000000, 2) Then
                        Flasher.Close()
                        Return True
                    End If
                End If
                Flasher.Close()
                Return False
            Case "960"
                Dim Loader1 = "008.img"
                Dim Loader2 = "080.img"
                Dim Loader3 = "800.img"
                If Write_Image(Loader1, &H20000, 1) Then
                    If Write_Image(Loader2, &H6A908000, 2) Then
                        If Write_Image(Loader3, &H1AC00000, 3) Then
                            Flasher.Close()
                            Return True
                        End If
                    End If
                End If
                Flasher.Close()
                Return False
            Case "970"
                Dim Loader1 = "011.img"
                Dim Loader2 = "110.img"
                Dim Loader3 = "101.img"
                If Write_Image(Loader1, &H22000, 1) Then
                    If Write_Image(Loader2, &H60049000, 2) Then
                        If Write_Image(Loader3, &H16800000, 3) Then
                            Flasher.Close()
                            Return True
                        End If
                    End If
                End If
                Flasher.Close()
                Return False
            Case "980"
                Dim Loader1 = "2020.img"
                Dim Loader2 = "0202.img"
                Dim Loader3 = "3030.img"
                Dim Loader4 = "4040.img"
                Dim Loader5 = "0303.img"
                Dim Loader6 = "0404.img"
                Dim Loader7 = "0505.img"
                Dim Loader8 = "5050.img"
                Dim a307 = New Byte() {&HCD, &H0, &HFF, &H0, &H82, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H22, &H1, &H0, &H10, &H0, &H0, &H8C, &H28}
                Dim a308 = New Byte() {&HCD, &H0, &HFF, &H0, &H3, &H0, &H0, &H0, &H0, &H0, &H0, &H1C, &H0, &H4, &H0, &H0, &H0, &H0, &H0, &H0, &H53, &H57, &H56, &H45, &H52, &H53, &H49, &H0, &H0, &H0, &H0, &H0, &H5, &H0, &H0, &H0, &HF4, &HAD, &HC8, &HDA, &H54, &H38, &H33, &H30, &H30, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H1, &H0, &H0, &H0, &H42, &H4F, &H41, &H52, &H44, &H49, &H44, &H0, &H1, &H0, &H0, &H0, &H20, &H0, &H0, &H0, &HAD, &H20, &HF7, &HED, &H4E, &H57, &H35, &H48, &H55, &H44, &H31, &H38, &H42, &H34, &H30, &H32, &H30, &H39, &H38, &H34, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H2, &H0, &H0, &H0, &H53, &H4E, &H0, &H0, &H0, &H0, &H0, &H0, &H1, &H0, &H0, &H0, &H20, &H0, &H0, &H0, &H92, &HB4, &HA8, &HB7, &H48, &H59, &H4A, &H4E, &H57, &H31, &H38, &H41, &H32, &H37, &H30, &H30, &H31, &H38, &H36, &H32, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H3, &H0, &H0, &H0, &H4D, &H41, &H43, &H41, &H44, &H44, &H52, &H0, &H1, &H0, &H0, &H0, &H20, &H0, &H0, &H0, &HCE, &H56, &H79, &H29, &H4D, &H41, &H43, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H4, &H0, &H0, &H0, &H57, &H45, &H42, &H50, &H57, &H44, &H0, &H0, &H1, &H0, &H0, &H0, &H10, &H0, &H0, &H0, &H6D, &HE3, &H7E, &H71, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H5, &H0, &H0, &H0, &H49, &H4D, &H45, &H49, &H0, &H0, &H0, &H0, &H1, &H0, &H0, &H0, &H9, &H0, &H0, &H0, &H84, &HCC, &HF9, &H92, &H49, &H4D, &H45, &H49, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H6, &H0, &H0, &H0, &H52, &H53, &H56, &H36, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H68, &H0, &H0, &H0, &HBE, &HEA, &H9B, &HA, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H7, &H0, &H0, &H0, &H52, &H53, &H56, &H37, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H68, &H0, &H0, &H0, &HD2, &HFE, &H2E, &HEA, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H33, &HC1}
                Dim a309 = New Byte() {&HCD, &H0, &HFF, &H0, &H3, &H0, &H0, &H0, &H0, &H4, &H0, &H1C, &H0, &H4, &H0, &H0, &H8, &H0, &H0, &H0, &H52, &H53, &H56, &H38, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H68, &H0, &H0, &H0, &H83, &H9D, &HD0, &H5E, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H9, &H0, &H0, &H0, &H52, &H53, &H56, &H39, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H68, &H0, &H0, &H0, &HEF, &H89, &H65, &HBE, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &HA, &H0, &H0, &H0, &H52, &H53, &H56, &H31, &H30, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H68, &H0, &H0, &H0, &H41, &H81, &H0, &H25, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &HB, &H0, &H0, &H0, &H52, &H53, &H56, &H31, &H31, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H68, &H0, &H0, &H0, &HC8, &HE6, &H83, &H47, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &HC, &H0, &H0, &H0, &H52, &H53, &H56, &H31, &H32, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H68, &H0, &H0, &H0, &H5E, &H6C, &HB6, &H35, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &HD, &H0, &H0, &H0, &H52, &H53, &H56, &H31, &H33, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H68, &H0, &H0, &H0, &HD7, &HB, &H35, &H57, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &HE, &H0, &H0, &H0, &H52, &H53, &H56, &H31, &H34, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H68, &H0, &H0, &H0, &H94, &H69, &HE1, &HAA, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &HF, &H0, &H0, &H0, &H52, &H53, &H56, &H31, &H35, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H68, &H0, &H0, &H0, &H1D, &HE, &H62, &HC8, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H9F, &HA9}
                Dim a310 = New Byte() {&HCD, &H0, &HFF, &H0, &H3, &H0, &H0, &H0, &H0, &H8, &H0, &H1C, &H0, &H4, &H0, &H0, &H10, &H0, &H0, &H0, &H54, &H50, &H43, &H4F, &H4C, &H4F, &H52, &H0, &H1, &H0, &H0, &H0, &H68, &H0, &H0, &H0, &H94, &H1, &H25, &HD5, &H62, &H6C, &H61, &H63, &H6B, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H11, &H0, &H0, &H0, &H44, &H48, &H43, &H50, &H53, &H45, &H54, &H0, &H1, &H0, &H0, &H0, &H28, &H0, &H0, &H0, &H72, &H5F, &H48, &H3A, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H12, &H0, &H0, &H0, &H43, &H55, &H52, &H50, &H52, &H4F, &H46, &H0, &H1, &H0, &H0, &H0, &H1, &H0, &H0, &H0, &HDB, &H46, &H38, &HEA, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H13, &H0, &H0, &H0, &H46, &H57, &H45, &H4E, &H0, &H0, &H0, &H0, &H1, &H0, &H0, &H0, &H1, &H0, &H0, &H0, &HFD, &HA, &H5D, &HCF, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H14, &H0, &H0, &H0, &H57, &H41, &H4E, &H50, &H49, &H4E, &H47, &H0, &H1, &H0, &H0, &H0, &H1, &H0, &H0, &H0, &HD3, &H6B, &H43, &H4F, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H15, &H0, &H0, &H0, &H49, &H50, &H46, &H4C, &H54, &H45, &H4E, &H0, &H1, &H0, &H0, &H0, &H1, &H0, &H0, &H0, &H8B, &HA5, &H9E, &HEC, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H16, &H0, &H0, &H0, &H54, &H4C, &H54, &H45, &H4E, &H0, &H0, &H0, &H1, &H0, &H0, &H0, &H1, &H0, &H0, &H0, &H5F, &H5E, &HBD, &HFF, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H17, &H0, &H0, &H0, &H49, &H50, &H46, &H4C, &H54, &H30, &H0, &H0, &H1, &H0, &H0, &H0, &H40, &H0, &H0, &H0, &H93, &H91, &H5A, &H6E, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H4A, &HFB}
                Dim a311 = New Byte() {&HCD, &H0, &HFF, &H0, &H3, &H0, &H0, &H0, &H0, &HC, &H0, &H1C, &H0, &H4, &H0, &H0, &H18, &H0, &H0, &H0, &H49, &H50, &H46, &H4C, &H54, &H31, &H0, &H0, &H1, &H0, &H0, &H0, &H40, &H0, &H0, &H0, &H2, &H51, &H83, &H5F, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H19, &H0, &H0, &H0, &H49, &H50, &H46, &H4C, &H54, &H32, &H0, &H0, &H1, &H0, &H0, &H0, &H40, &H0, &H0, &H0, &H96, &H3, &H1D, &H55, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H1A, &H0, &H0, &H0, &H49, &H50, &H46, &H4C, &H54, &H33, &H0, &H0, &H1, &H0, &H0, &H0, &H40, &H0, &H0, &H0, &HE1, &HD3, &HF8, &H1F, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H1B, &H0, &H0, &H0, &H49, &H50, &H46, &H4C, &H54, &H34, &H0, &H0, &H1, &H0, &H0, &H0, &H40, &H0, &H0, &H0, &HBE, &HA6, &H21, &H40, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H1C, &H0, &H0, &H0, &H49, &H50, &H46, &H4C, &H54, &H35, &H0, &H0, &H1, &H0, &H0, &H0, &H40, &H0, &H0, &H0, &HC4, &H54, &H74, &HDF, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H1D, &H0, &H0, &H0, &H49, &H50, &H46, &H4C, &H54, &H36, &H0, &H0, &H1, &H0, &H0, &H0, &H40, &H0, &H0, &H0, &H50, &H6, &HEA, &HD5, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H1E, &H0, &H0, &H0, &H49, &H50, &H46, &H4C, &H54, &H37, &H0, &H0, &H1, &H0, &H0, &H0, &H40, &H0, &H0, &H0, &H27, &HD6, &HF, &H9F, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H1F, &H0, &H0, &H0, &H49, &H50, &H46, &H4C, &H54, &H38, &H0, &H0, &H1, &H0, &H0, &H0, &H40, &H0, &H0, &H0, &HEE, &HEC, &H58, &H6A, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &HDB, &H10}
                Dim a312 = New Byte() {&HCD, &H0, &HFF, &H0, &H90, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H22, &H1, &H0, &H10, &H0, &H0, &HEF, &H4B}
                If Not Write_Image(Loader1, &H22000, 1) Then
                    Flasher.Close()
                    Return False
                End If
                If Not Write_Image(Loader2, &H60049000, 2) Then
                    Flasher.Close()
                    Return False
                End If
                If Not Write_Image(Loader3, &H1A400000, 3) Then
                    Flasher.Close()
                    Return False
                End If
                RichLogs("Patching bootloader... ", Color.White, False, False)
                Flasher.WriteData(a307)
                Flasher.WriteData(a308)
                Flasher.WriteData(a309)
                Flasher.WriteData(a310)
                Flasher.WriteData(a311)
                Flasher.WriteData(a312)
                RichLogs("OK", Color.GreenYellow, True, True)
                Flasher.Close()
                ProcessLog("Waiting for HUAWEI USB COM 1.0...")
                RichLogs("Please disconnect the phone, reconnect the battery", Color.DeepSkyBlue, True, True)
                RichLogs("reconnect the test points. Note, do not turn on the phone", Color.DeepSkyBlue, True, True)
                RichLogs("Waiting for HUAWEI USB COM 1.0... ", Color.White, False, False)
                If Not usbstate.finderusb(New List(Of String)() From {"Ports"}, "Ports") Then
                    RichLogs($"Failed", Color.Red, True, True)
                    RichLogs($"Info : Device Not Found!", Color.Red, True, True)
                    Return False
                End If
                RichLogs(usbstate.portcom, Color.GreenYellow, True, True)
                Flasher.Open(usbstate.portcom)
                If Write_Image(Loader4, &H22000, 1) Then
                    If Write_Image(Loader5, &H60049000, 2) Then
                        If Write_Image(Loader6, &H32B56, 3) Then
                            If Write_Image(Loader7, &H1A000000, 4) Then
                                If Write_Image(Loader8, &H1A400000, 5) Then
                                    Flasher.Close()
                                    RichLogs("Warning: Do not disconnect the battery, only the cable", Color.DeepSkyBlue, True, True)
                                    Return True
                                End If
                            End If
                        End If
                    End If
                End If
                Flasher.Close()
                Return False
            Case "980_V1"
                Dim Loader1 = "KIRIN980_V1_a.img"
                Dim Loader2 = "KIRIN980_V1_b.img"
                Dim Loader3 = "KIRIN980_V1_c.img"
                If Write_Image(Loader1, &H22000, 1) Then
                    If Write_Image(Loader2, &H60049000, 2) Then
                        If Write_Image(Loader3, &H1A400000, 3) Then
                            Flasher.Close()
                            Return True
                        End If
                    End If
                End If
                Flasher.Close()
                Return False
            Case "990"
                Dim Loader1 = "xloader.img"
                Dim Loader2 = "uce.img"
                Dim Loader3 = "fastboot.img"
                Dim Loader4 = "bl2.img"
                If Write_Image(Loader1, &H22000, 1) Then
                    If Write_Image(Loader2, &H60000000, 2) Then
                        If Write_Image(Loader3, &H1A400000, 3) Then
                            If Write_Image(Loader4, &H1E400000, 4) Then
                                Flasher.Close()
                                Return True
                            End If
                        End If
                    End If
                End If
                Flasher.Close()
                Return False
        End Select
        Flasher.Close()
        Return False
    End Function

End Class
