Imports System
Imports System.Runtime.InteropServices
Imports System.Text

Namespace AH_Tools.Qmslphone
    Friend Class MassStorageDownload
        Public Delegate Sub SwDownloadEventHandler(sender As Object, information As String)

        Public Enum ValidationMethodOption
            ValidateDuringDownload
            ValidateAfterDownload
        End Enum

        Private Const emmcDownloadDllName As String = "data\misc\eMMCDownload.dll"
        Private swdownloadEMMCloghandlerCallBack_delegate As SWDownloadEMMCLogHandlerCallBack
        Private skipFiles As String = ""
        Private validationMethod As Integer = 1
        Public Event OnSwDownloadEvent As SwDownloadEventHandler

        Public Sub New()
            swdownloadEMMCloghandlerCallBack_delegate = AddressOf swdownloademmcLogHandlerCallBack
        End Sub

        <DllImport(emmcDownloadDllName, SetLastError:=True)>
        Private Shared Function QEMMCLib_UploadEmmcImage(rawProgramFileName As String, patchFileName As String, imageDirectory As String, driveName As String, enableValidation As Boolean, ByRef iErrorCode As UInteger, pSWDLEMMCCallback As SWDownloadEMMCLogHandlerCallBack, Optional skipFiles As String = "") As Byte
        End Function

        <DllImport(emmcDownloadDllName, SetLastError:=True)>
        Private Shared Function QEMMCLib_UploadEmmcImageWithValidation(rawProgramFileName As String, patchFileName As String, imageDirectory As String, driveName As String, ByRef iErrorCode As UInteger, pSWDLEMMCCallback As SWDownloadEMMCLogHandlerCallBack, Optional skipFiles As String = "") As Byte
        End Function

        Private Function swdownloademmcLogHandlerCallBack(msgPtr As IntPtr, MsgSize As Integer) As Boolean
            Try
                Dim array = New Byte(MsgSize - 1) {}
                Marshal.Copy(msgPtr, array, 0, MsgSize)
                Dim uTF8Encoding As UTF8Encoding = New UTF8Encoding()
                Dim [string] = uTF8Encoding.GetString(array)
                UpdateSwDownloadClient([string])
                Return True
            Catch ex As Exception
                Throw ex
            End Try
        End Function

        Public Sub UpdateSwDownloadClient(information As String)
            RaiseEvent OnSwDownloadEvent(Me, information)
        End Sub

        Public Sub MassStorageSetParameters(iValidationMethod As Integer, filenames As String)
            validationMethod = iValidationMethod
            skipFiles = filenames
        End Sub

        Public Sub UploadEmmcImage(rawProgramFileName As String, patchFileName As String, imageDirectory As String, driveName As String, enableValidation As Boolean, ByRef iErrorCode As UInteger, pSWDLEMMCCallback As SWDownloadEMMCLogHandlerCallBack)
            Dim b As Byte = 0
            b = If(Not enableValidation OrElse validationMethod <> 1, QEMMCLib_UploadEmmcImage(rawProgramFileName, patchFileName, imageDirectory, driveName, enableValidation, iErrorCode, pSWDLEMMCCallback, skipFiles), QEMMCLib_UploadEmmcImageWithValidation(rawProgramFileName, patchFileName, imageDirectory, driveName, iErrorCode, pSWDLEMMCCallback, skipFiles))
            If b <> 1 Then
                Throw New Exception("Failed to program the eMMC image to the phone:  " & iErrorCode.ToString())
            End If
        End Sub
    End Class
End Namespace
