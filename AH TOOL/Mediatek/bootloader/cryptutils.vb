Imports System.Security
Imports System.Security.Cryptography

Public Class cryptutils
    Public Class aes
        Public Function aes_cbc(key As Byte(), iv As Byte(), data As Byte(), Optional decrypt As Boolean = True) As Byte()
            Console.WriteLine("proces aes")
            Using cipher = Cryptography.Aes.Create()
                cipher.Mode = CipherMode.CBC
                cipher.Key = key
                cipher.IV = iv
                If decrypt Then
                    Console.WriteLine("ok")
                    Return cipher.CreateDecryptor().TransformFinalBlock(data, 0, data.Length)
                Else
                    Console.WriteLine("ok")
                    Return cipher.CreateEncryptor().TransformFinalBlock(data, 0, data.Length)
                End If
            End Using
        End Function
        Public Function encrypt(data As Byte(), key As Byte(), iv As Byte()) As Byte()
            Using aes As Cryptography.Aes = Cryptography.Aes.Create()
                aes.Key = key
                aes.IV = iv
                aes.Mode = CipherMode.CBC
                aes.Padding = PaddingMode.None
                Dim encryptor = aes.CreateEncryptor(aes.Key, aes.IV)
                Dim encryptedData = encryptor.TransformFinalBlock(data, 0, data.Length)
                Return encryptedData
            End Using
        End Function

        Public Function decrypt(data As Byte(), key As Byte(), iv As Byte()) As Byte()
            Using aes As Cryptography.Aes = Cryptography.Aes.Create()
                aes.Key = key
                aes.IV = iv
                aes.Mode = CipherMode.CBC
                aes.Padding = PaddingMode.None
                Dim decryptor = aes.CreateDecryptor(aes.Key, aes.IV)
                Dim decryptedData = decryptor.TransformFinalBlock(data, 0, data.Length)
                Return decryptedData
            End Using
        End Function
    End Class
End Class
