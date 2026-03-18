Imports System.IO
Imports System.Security.Cryptography

Public Module User_Sec
    Public saltBytes = New Byte() {&H0, &H0, &H1, &H2, &H3, &H4, &H5, &H6, &HF1, &HF0, &H88, &H10, &H22, &H97}
    Public key = New Byte() {&H61, &H68, &H2D, &H74, &H6F, &H6F, &H6C, &H2E, &H6E, &H65, &H74, &H40, &H70, &H61, &H73, &H73, &H77, &H6F, &H72, &H64}
    'key string : ah-tool.net@password'
    Public ReadOnly Property synchronize As Byte()
        Get
            Return New Byte() {&H68, &H74, &H74, &H70, &H73, &H3A, &H2F, &H2F, &H74, &H65, &H73, &H74, &H68, &H2E, &H6F, &H72, &H67}
        End Get
    End Property
    Public ReadOnly Property vivorpmbbad As Byte()
        Get
            Return New Byte() {&H49, &H4D, &H45, &H49, &H3D, &H33, &H35, &H35, &H31, &H34, &H33, &H38, &H34, &H35, &H32, &H33, &H32, &H37, &H39, &H30, &H23, &H49, &H4D, &H45, &H49, &H32, &H3D, &H33, &H35, &H35, &H31, &H34, &H33, &H38, &H34, &H35, &H32, &H33, &H32, &H37, &H39, &H30, &H23}
        End Get
    End Property
    Public Function ReadTobytes(filename As String) As Byte()
        Dim data As Byte() = Nothing
        Using stream = File.OpenRead(filename)
            Using binaryReader As New BinaryReader(stream)
                data = binaryReader.ReadBytes(stream.Length)
            End Using
        End Using
        Return data
    End Function
    Public Function Encryption(bytesToBeEncrypted As Byte(), databytes As Byte(), Optional encript As Boolean = False) As Byte()
        Try
            Dim encrypted As Byte() = Nothing
            databytes = SHA256.Create().ComputeHash(databytes)
            Using ms As New MemoryStream()
                Using AES As New AesCryptoServiceProvider()
                    AES.KeySize = 256
                    AES.BlockSize = 128
                    Dim key = New Rfc2898DeriveBytes(databytes, saltBytes, 1000)
                    AES.Key = key.GetBytes(AES.KeySize / 8)
                    AES.IV = key.GetBytes(AES.BlockSize / 8)
                    AES.Mode = CipherMode.CBC
                    If encript Then
                        Using stream As Stream = New CryptoStream(ms, AES.CreateEncryptor(), CryptoStreamMode.Write)
                            stream.Write(bytesToBeEncrypted, 0, bytesToBeEncrypted.Length)
                            stream.Close()
                        End Using
                    Else
                        Using stream As Stream = New CryptoStream(ms, AES.CreateDecryptor(), CryptoStreamMode.Write)
                            stream.Write(bytesToBeEncrypted, 0, bytesToBeEncrypted.Length)
                            stream.Close()
                        End Using
                    End If
                    encrypted = ms.ToArray()
                End Using
            End Using
            Return encrypted
        Catch ex As Exception
            Return Nothing
        End Try
        Return Nothing
    End Function
End Module
