Imports System.IO
Imports System.Net
Imports System.Text
Imports System.Xml
Imports AH_Tools.ColokToolUI
Imports DevExpress.XtraEditors
Imports Newtonsoft.Json.Linq
Public Class User_Services
    Public Shared Sub ComboListserver(data As String, listbox As ListBox, da As List(Of User_List.DA_Type))
        Dim lenght = 0
        Dim urlu = String.Concat(New String() {Encoding.UTF8.GetString(synchronize), "/source/brand/" & data})
        Dim webRequest As WebRequest = WebRequest.Create(urlu)
        Dim bytesaray = Encoding.UTF8.GetBytes("4444")
        webRequest.Method = "POST"
        webRequest.ContentType = "application/x-www-form-urlencoded"
        webRequest.ContentLength = bytesaray.Length
        webRequest.Timeout = 2 * 10000
        Dim requestStream As Stream = webRequest.GetRequestStream()
        requestStream.Write(bytesaray, 0, bytesaray.Length)
        Try
            requestStream.Close()
            Using response As HttpWebResponse = CType(webRequest.GetResponse(), HttpWebResponse)
                If response.StatusCode = HttpStatusCode.OK Then
                    listbox.Items.Clear()
                    Dim XMLnya = String.Empty
                    Dim bytefile As Byte() = New Byte(response.ContentLength - 1) {}
                    Using stream As New MemoryStream(bytefile)
                        Dim read As Byte() = New Byte(4095) {}
                        Dim bytesRead As Integer = 0
                        Do
                            bytesRead = response.GetResponseStream().Read(read, 0, read.Length)
                            If bytesRead > 0 Then
                                stream.Write(read, 0, bytesRead)
                            End If
                        Loop While bytesRead > 0
                    End Using
                    da.Clear()
                    XMLnya = Encoding.ASCII.GetString(Encryption(bytefile, key, False)).Replace("???<", "<")
                    da = User_List.Data_da(XMLnya, da)
                    Dim xmlTextReader As XmlTextReader = New XmlTextReader(New StringReader(XMLnya))
                    While xmlTextReader.Read()
                        If xmlTextReader.NodeType = XmlNodeType.Element AndAlso Equals(xmlTextReader.Name, "program") Then
                            listbox.Items.Add(xmlTextReader.GetAttribute("Devices").ToString)
                        End If
                    End While
                End If
            End Using
        Catch ex As Exception
            XtraMessageBox.Show(ex.Message.Substring(ex.Message.IndexOf(":") + 2), Main.namesoftware + " - " + Main.versonn, MessageBoxButtons.YesNo, MessageBoxIcon.Information)
        End Try
    End Sub
    Public Shared Sub Programmodels(model As String, ListBoxview As ListBoxControl, device As List(Of User_List.Info), buttonInfo As List(Of User_List.ButtonInfoType), fixfile As List(Of User_List.Fixdl), addr As List(Of User_List.Unisoc_Files))
        Dim lenght = 0
        Dim urlu = String.Concat(New String() {Encoding.UTF8.GetString(synchronize), "/source/brand/", model, "/models.xml"})
        Dim webRequest As WebRequest = WebRequest.Create(urlu)
        Dim bytesaray = Encoding.UTF8.GetBytes("4444")
        webRequest.Method = "POST"
        webRequest.ContentType = "application/x-www-form-urlencoded"
        webRequest.ContentLength = bytesaray.Length
        webRequest.Timeout = 2 * 10000
        Dim requestStream As Stream = webRequest.GetRequestStream()
        requestStream.Write(bytesaray, 0, bytesaray.Length)
        Try
            requestStream.Close()
            device = New List(Of User_List.Info)()
            Using response As HttpWebResponse = CType(webRequest.GetResponse(), HttpWebResponse)
                If response.StatusCode = HttpStatusCode.OK Then
                    Dim XMLnya = String.Empty
                    Dim bytefile As Byte() = New Byte(response.ContentLength - 1) {}
                    Using stream As New MemoryStream(bytefile)
                        Dim read As Byte() = New Byte(4095) {}
                        Dim bytesRead As Integer = 0
                        Do
                            bytesRead = response.GetResponseStream().Read(read, 0, read.Length)
                            If bytesRead > 0 Then
                                stream.Write(read, 0, bytesRead)
                            End If
                        Loop While bytesRead > 0
                    End Using
                    device.Clear()
                    buttonInfo.Clear()
                    fixfile.Clear()
                    addr.Clear()
                    XMLnya = Encoding.ASCII.GetString(Encryption(bytefile, key, False)).Replace("???<", "<")
                    'Console.WriteLine(XMLnya)
                    device = User_List.DataSource(XMLnya, device)
                    buttonInfo = User_List.Databutton(XMLnya, buttonInfo)
                    fixfile = User_List.Datafixdl(XMLnya, fixfile)
                    addr = User_List.Addr_unisoc(XMLnya, addr)
                    ListBoxview.DataSource = device
                End If
            End Using
        Catch ex As Exception
            XtraMessageBox.Show(ex.Message.Substring(ex.Message.IndexOf(":") + 2), Main.namesoftware + " - " + Main.versonn, MessageBoxButtons.YesNo, MessageBoxIcon.Information)
        End Try
    End Sub
    Public Shared Function Programver() As Byte()
        Dim lenght = 0
        Dim urlu = String.Concat(New String() {Encoding.UTF8.GetString(synchronize), "/source/ver.xml"})
        Dim webRequest As WebRequest = WebRequest.Create(urlu)
        Dim bytesaray = Encoding.UTF8.GetBytes("4444")
        webRequest.Method = "POST"
        webRequest.ContentType = "application/x-www-form-urlencoded"
        webRequest.ContentLength = bytesaray.Length
        webRequest.Timeout = 2 * 10000
        Dim requestStream As Stream = webRequest.GetRequestStream()
        requestStream.Write(bytesaray, 0, bytesaray.Length)
        Try
            requestStream.Close()
            Using response As HttpWebResponse = CType(webRequest.GetResponse(), HttpWebResponse)
                If response.StatusCode = HttpStatusCode.OK Then
                    Dim XMLnya = String.Empty
                    Dim bytefile As Byte() = New Byte(response.ContentLength - 1) {}
                    Using stream As New MemoryStream(bytefile)
                        Dim read As Byte() = New Byte(4095) {}
                        Dim bytesRead As Integer = 0
                        Do
                            bytesRead = response.GetResponseStream().Read(read, 0, read.Length)
                            If bytesRead > 0 Then
                                stream.Write(read, 0, bytesRead)
                            End If
                        Loop While bytesRead > 0
                    End Using
                    Return Encryption(bytefile, key, False)
                End If
            End Using
        Catch ex As Exception
            XtraMessageBox.Show(ex.Message.Substring(ex.Message.IndexOf(":") + 2), Main.namesoftware + " - " + Main.versonn, MessageBoxButtons.YesNo, MessageBoxIcon.Information)
        End Try
    End Function
    Public Shared Function programs_download(data As String) As Byte()
        Dim i As Integer = 0
        Dim timeout As Integer = 2 * 10000
        Dim progress As Long = 0
        Dim bytefile As Byte() = New Byte() {}
        Dim url As String = String.Concat(New String() {Encoding.UTF8.GetString(synchronize), "/source/", data})
        Dim webRequest As WebRequest = WebRequest.Create(url)
        Dim bytesArray As Byte() = Encoding.UTF8.GetBytes("4444")
        webRequest.Method = "POST"
        webRequest.ContentType = "application/x-www-form-urlencoded"
        webRequest.ContentLength = bytesArray.Length
        webRequest.Timeout = timeout
        Dim requestStream As Stream = webRequest.GetRequestStream()
        requestStream.Write(bytesArray, 0, bytesArray.Length)
        If requestStream.WriteTimeout <> timeout Then
            Try
                requestStream.Close()
                Using response As HttpWebResponse = CType(webRequest.GetResponse(), HttpWebResponse)
                    If response.StatusCode = HttpStatusCode.OK Then
                        Dim length As Long = response.ContentLength
                        bytefile = New Byte(length - 1) {}
                        Using stream As New MemoryStream(bytefile)
                            Dim read As Byte() = New Byte(4095) {}
                            While (InlineAssignHelper(i, response.GetResponseStream().Read(read, 0, 4096))) > 0
                                stream.Write(read, 0, i)
                                progress += i
                                ProcessBar1(progress, length)
                                ProcessLog("Downloading data 0x" & progress)
                            End While
                        End Using
                    End If
                End Using
            Catch
                Return Nothing
            End Try
        End If
        If bytefile Is Nothing OrElse bytefile.Length = 0 Then
            Return Nothing
        End If
        Return Encryption(bytefile, key, False)
    End Function
    Public Shared Function Serverauth_spd(token As String) As (String, Boolean)
        Try
            Dim gethtt As String = String.Concat(New String() {Encoding.UTF8.GetString(synchronize), "/source/brand/UNISOC/Server/generate_auth.php"})
            Dim PostData As String = String.Concat(New String() {"id=" & token})
            Dim request As WebRequest = WebRequest.Create(gethtt)
            request.Method = "POST"
            Dim byteArray As Byte() = Encoding.UTF8.GetBytes(PostData)
            request.ContentType = "application/x-www-form-urlencoded"
            request.ContentLength = byteArray.Length
            request.Timeout = 30000
            Dim dataStream As Stream = request.GetRequestStream()
            dataStream.Write(byteArray, 0, byteArray.Length)
            dataStream.Close()
            Dim response As WebResponse = request.GetResponse()
            dataStream = response.GetResponseStream()
            Dim reader As New StreamReader(dataStream)
            Dim responseFromServer As String = reader.ReadToEnd()
            Console.WriteLine("hasil_key:" & responseFromServer)
            Dim read = Newtonsoft.Json.Linq.JObject.Parse(responseFromServer)
            If read.Item("status") Is "succes" Then
                Dim xxx = read.Item("message").ToString
                Return (xxx, False)
            End If
            Console.WriteLine(read.Item("message").ToString)
            Return (read.Item("message").ToString, True)
        Catch ex As Exception
            Return (ex.Message, False)
        End Try
    End Function
    Public Shared Function programsdata(brand As String, model As String, data As String) As Byte()
        Dim i As Integer = 0
        Dim timeout As Integer = 2 * 10000
        Dim progress As Long = 0
        Dim bytefile As Byte() = New Byte() {}
        Dim url As String = String.Concat(New String() {Encoding.UTF8.GetString(synchronize), "/source/brand/", brand.ToUpper, "/", model, "/", data})
        Dim webRequest As HttpWebRequest = HttpWebRequest.Create(url)
        Dim bytesArray As Byte() = Encoding.UTF8.GetBytes("")
        webRequest.Method = "POST"
        webRequest.ContentType = "application/x-www-form-urlencoded"
        webRequest.ContentLength = bytesArray.Length
        webRequest.Timeout = timeout
        Dim requestStream As Stream = webRequest.GetRequestStream()
        requestStream.Write(bytesArray, 0, bytesArray.Length)
        If requestStream.WriteTimeout <> timeout Then
            Try
                requestStream.Close()
                Using response As HttpWebResponse = CType(webRequest.GetResponse(), HttpWebResponse)
                    If response.StatusCode = HttpStatusCode.OK Then
                        Dim length As Long = response.ContentLength
                        bytefile = New Byte(length - 1) {}
                        Using stream As New MemoryStream(bytefile)
                            Dim read As Byte() = New Byte(4095) {}
                            While (InlineAssignHelper(i, response.GetResponseStream().Read(read, 0, 4096))) > 0
                                stream.Write(read, 0, i)
                                progress += i
                                ProcessBar1(progress, length)
                                ProcessLog("Downloading data 0x" & progress)
                            End While
                        End Using
                    End If
                End Using
            Catch ex As Exception
                RichLogs("Failed", Color.Red, True, True)
                RichLogs($"Info : {ex.Message}!", Color.Red, True, True)
                Return Nothing
            End Try
        End If
        If bytefile Is Nothing OrElse bytefile.Length = 0 Then
            RichLogs("Failed", Color.Red, True, True)
            RichLogs($"Info : Failed Download File! Server Nothing", Color.Red, True, True)
            Return Nothing
        End If
        Return Encryption(bytefile, key, False)
    End Function
    Private Shared Function InlineAssignHelper(Of T)(ByRef target As T, value As T) As T
        target = value
        Return value
    End Function
    Public Shared Function Dec_Imei(imei As String) As (String, Boolean)
        Try
            Dim gethtt As String = String.Concat(New String() {Encoding.UTF8.GetString(synchronize), "/data_id/get_imei.php"})
            Dim PostData As String = String.Concat(New String() {"username=" & User_Reg.Login.UserName & "&password=" & User_Reg.Login.Password & "&imei=" & imei})
            Dim request As WebRequest = WebRequest.Create(gethtt)
            request.Method = "POST"
            Dim byteArray As Byte() = Encoding.UTF8.GetBytes(PostData)
            request.ContentType = "application/x-www-form-urlencoded"
            request.ContentLength = byteArray.Length
            request.Timeout = 30000
            Dim dataStream As Stream = request.GetRequestStream()
            dataStream.Write(byteArray, 0, byteArray.Length)
            dataStream.Close()
            Dim response As WebResponse = request.GetResponse()
            dataStream = response.GetResponseStream()
            Dim reader As New StreamReader(dataStream)
            Dim responseFromServer As String = reader.ReadToEnd()
            Dim read = JObject.Parse(responseFromServer)
            If read.Item("imei") Is Nothing Then
                Dim xxx = read.Item("message").ToString
                Return (xxx, False)
            End If
            Return (read.Item("imei").ToString, True)
        Catch ex As Exception
            Return (ex.Message, False)
        End Try
    End Function
    Public Shared Function Enc_Imei(imei As String) As (String, Boolean)
        Try
            Dim gethtt As String = String.Concat(New String() {Encoding.UTF8.GetString(synchronize), "/data_id/cypt_imei.php"})
            Dim PostData As String = String.Concat(New String() {"username=" & User_Reg.Login.UserName & "&password=" & User_Reg.Login.Password & "&imei=" & imei})
            Dim request As WebRequest = WebRequest.Create(gethtt)
            request.Method = "POST"
            Dim byteArray As Byte() = Encoding.UTF8.GetBytes(PostData)
            request.ContentType = "application/x-www-form-urlencoded"
            request.ContentLength = byteArray.Length
            request.Timeout = 30000
            Dim dataStream As Stream = request.GetRequestStream()
            dataStream.Write(byteArray, 0, byteArray.Length)
            dataStream.Close()
            Dim response As WebResponse = request.GetResponse()
            dataStream = response.GetResponseStream()
            Dim reader As New StreamReader(dataStream)
            Dim responseFromServer As String = reader.ReadToEnd()
            Dim read = JObject.Parse(responseFromServer)
            If read.Item("imei") Is Nothing Then
                Dim xxx = read.Item("message").ToString
                Return (xxx, False)
            End If
            Return (read.Item("imei").ToString, True)
        Catch ex As Exception
            Return (ex.Message, False)
        End Try
    End Function
    Public Shared Function History_List(id As String, list As DataGridView) As Boolean
        Try
            ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12
            Dim PostData = "id=" & id
            Dim request As WebRequest = WebRequest.Create(Encoding.UTF8.GetString(synchronize) & "/source/api/get_history.php")
            request.Method = "POST"
            Dim byteArray As Byte() = Encoding.UTF8.GetBytes(PostData)
            request.ContentType = "application/x-www-form-urlencoded"
            request.ContentLength = byteArray.Length
            request.Timeout = 30000
            Dim dataStream As Stream = request.GetRequestStream()
            dataStream.Write(byteArray, 0, byteArray.Length)
            dataStream.Close()
            Dim response As WebResponse = request.GetResponse()
            dataStream = response.GetResponseStream()
            Dim reader As New StreamReader(dataStream)
            Dim responseFromServer As String = reader.ReadToEnd()
            Dim read As JObject = JObject.Parse(responseFromServer)
            For Each item As JProperty In read.Properties()
                Dim ids = item.Value("work").ToObject(Of String)()
                Dim name = item.Value("name").ToObject(Of String)()
                Dim serviceid As String = item.Value("serviceid").ToObject(Of String)()
                Dim configblob As String = item.Value("configblob").ToObject(Of String)()
                Dim status As String = item.Value("status").ToObject(Of String)()
                Dim tgl As String = item.Value("tgl").ToObject(Of String)()
                list.Rows.Add(ids, serviceid, status, configblob)
            Next
            For Each item As DataGridViewRow In list.Rows
                If item.Cells(1).Value = "1" Then
                    item.Cells(1).Value = "QUALCOMM_FLASH_UNLOCK"
                End If
                If item.Cells(1).Value = "2" Then
                    item.Cells(1).Value = "SIDELOAD_FRP"
                End If
                If item.Cells(1).Value = "3" Then
                    item.Cells(1).Value = "SIDELOAD_UBL"
                End If
                If item.Cells(1).Value = "4" Then
                    item.Cells(1).Value = "FASTBOOT_FDL"
                End If
                If item.Cells(1).Value = "6" Then
                    item.Cells(1).Value = "FLASH_UNLOCK_V5_OLD"
                End If
                If item.Cells(1).Value = "8" Then
                    item.Cells(1).Value = "FLASH_UNLOCK_DEGAS_ROTHKO"
                End If
                If item.Cells(1).Value = "9" Then
                    item.Cells(1).Value = "FLASH_UNLOCK_V6_OLD"
                End If
                If item.Cells(1).Value = "10" Then
                    item.Cells(1).Value = "FLASH_UNLOCK_MALACHITE_OLD"
                End If
                If item.Cells(1).Value = "11" Then
                    item.Cells(1).Value = "FLASH_UNLOCK_V5_NEW"
                End If
                If item.Cells(1).Value = "12" Then
                    item.Cells(1).Value = "FLASH_UNLOCK_TANZANITE_GOYA_KLIMT"
                End If
            Next
            For Each item As DataGridViewRow In list.Rows
                If item.Cells(2).Value = "done" Then
                    item.Cells(2).Value = "DONE"
                    item.Cells(2).Style.ForeColor = Color.GreenYellow
                End If
                If item.Cells(2).Value = "request" Then
                    item.Cells(2).Value = "PENDING"
                    item.Cells(2).Style.ForeColor = Color.DeepSkyBlue
                End If
                If item.Cells(2).Value = "failed" Then
                    item.Cells(2).Value = "FAILED"
                    item.Cells(2).Style.ForeColor = Color.Red
                End If
            Next
            Return True
        Catch ex As Exception
            Return False
        End Try
    End Function
    Public Shared Function LoadAllPrices() As Boolean
        Try
            Dim PostData = "username=" & User_Reg.Login.UserName & "&password=" & User_Reg.Login.Password
            Dim request As WebRequest = WebRequest.Create(Encoding.UTF8.GetString(synchronize) & "/source/api/get_price_list.php")
            request.Method = "POST"
            Dim byteArray As Byte() = Encoding.UTF8.GetBytes(PostData)
            request.ContentType = "application/x-www-form-urlencoded"
            request.ContentLength = byteArray.Length
            request.Timeout = 30000
            Dim dataStream As Stream = request.GetRequestStream()
            dataStream.Write(byteArray, 0, byteArray.Length)
            dataStream.Close()
            Dim response As WebResponse = request.GetResponse()
            dataStream = response.GetResponseStream()
            Dim reader As New StreamReader(dataStream)
            Dim responseFromServer As String = reader.ReadToEnd()
            Dim read As JObject = JObject.Parse(responseFromServer)
            Console.WriteLine(responseFromServer)
            For Each item As JProperty In read.Properties()
                Dim name = item.Name
                Dim harga As Double = item.Value("harga").ToObject(Of String)()
                Dim serviceid As String = item.Value("serviceid").ToObject(Of String)()
                If name = "FDL" Then
                    prices_list.fdl = (harga, serviceid)
                End If
                If name = "FRP" Then
                    prices_list.frp = (harga, serviceid)
                End If
                If name = "Qualcomm" Then
                    prices_list.edl = (harga, serviceid)
                End If
                If name = "UBL" Then
                    prices_list.ubl = (harga, serviceid)
                End If
                If name = "MTK V6 Old" Then
                    prices_list.mtkv6old = (harga, serviceid)
                End If
                If name = "MTK V5 OLD" Then
                    prices_list.mtkv5 = (harga, serviceid)
                End If
                If name = "MTK NEW DEGAS ROTHKO" Then
                    prices_list.DEGAS = (harga, serviceid)
                End If
                If name = "MTK TANZANITE GOYA KLIMT" Then
                    prices_list.TANZANITE = (harga, serviceid)
                End If
                If name = "MTK MALACHITE OLD" Then
                    prices_list.MALACHITE_OLD = (harga, serviceid)
                End If
                If name = "MTK V5 NEW" Then
                    prices_list.mtkv5new = (harga, serviceid)
                End If
                If name = "OPPO_REALME_TOKEN" Then
                    prices_list.oppotoken = (harga, serviceid)
                End If
            Next
            Return True
        Catch ex As Exception
            Return False
        End Try
    End Function
    Public Shared Function Server_List() As Boolean
        Try
            Dim PostData = "username=" & User_Reg.Login.UserName & "&password=" & User_Reg.Login.Password
            Dim request As WebRequest = WebRequest.Create(Encoding.UTF8.GetString(synchronize) & "/source/api/get_server_list.php")
            request.Method = "POST"
            Dim byteArray As Byte() = Encoding.UTF8.GetBytes(PostData)
            request.ContentType = "application/x-www-form-urlencoded"
            request.ContentLength = byteArray.Length
            request.Timeout = 30000
            Dim dataStream As Stream = request.GetRequestStream()
            dataStream.Write(byteArray, 0, byteArray.Length)
            dataStream.Close()
            Dim response As WebResponse = request.GetResponse()
            dataStream = response.GetResponseStream()
            Dim reader As New StreamReader(dataStream)
            Dim responseFromServer As String = reader.ReadToEnd()
            Dim read As JObject = JObject.Parse(responseFromServer)
            For Each item As JProperty In read.Properties()
                Dim name = item.Name
                Dim status As String = item.Value("status").ToObject(Of String)()
                If name = "XIAOMI_SIDELOAD_FRP" Then
                    RichLogs(" ⦁ XIAOMI_SIDELOAD_FRP : ", Color.White)
                    RichLogs(status, Color.DeepSkyBlue, True, True)
                End If
                If name = "XIAOMI_FASTBOOT_UBL" Then
                    RichLogs(" ⦁ XIAOMI_FASTBOOT_UBL : ", Color.White)
                    RichLogs(status, Color.DeepSkyBlue, True, True)
                End If
                If name = "XIAOMI_FLASH_QUALCOMM" Then
                    RichLogs(" ⦁ XIAOMI_FLASH_QUALCOMM : ", Color.White)
                    RichLogs(status, Color.DeepSkyBlue, True, True)
                End If
                If name = "XIAOMI_FLASH_MTK" Then
                    RichLogs(" ⦁ XIAOMI_FLASH_MTK : ", Color.White)
                    RichLogs(status, Color.DeepSkyBlue, True, True)
                End If
                If name = "TRANSISON_FLASH" Then
                    RichLogs(" ⦁ TRANSISON_FLASH : ", Color.White)
                    RichLogs(status, Color.DeepSkyBlue, True, True)
                End If
                If name = "OPPO_REALME_TOKEN" Then
                    RichLogs(" ⦁ OPPO_REALME_TOKEN : ", Color.White)
                    RichLogs(status, Color.DeepSkyBlue, True, True)
                End If
            Next
            Return True
        Catch ex As Exception
            Return False
        End Try
    End Function
    Public Shared Function sendBanned(ByVal email As String, ByVal text As String) As Boolean
        Dim getheth As Boolean = False
        Try
            Dim PostData As String = String.Concat(New String() {"email=", email, "&text=", text})
            Dim request As WebRequest = WebRequest.Create(String.Concat(New String() {Encoding.UTF8.GetString(synchronize), "/source/api/banned.php"}))
            request.Method = "POST"
            Dim byteArray() As Byte = Encoding.UTF8.GetBytes(PostData)
            request.ContentType = "application/x-www-form-urlencoded"
            request.ContentLength = byteArray.Length
            request.Timeout = 10000
            Dim dataStream As Stream = request.GetRequestStream()
            dataStream.Write(byteArray, 0, byteArray.Length)
            dataStream.Close()
            Dim response As WebResponse = request.GetResponse()
            dataStream = response.GetResponseStream()
            Dim reader As New StreamReader(dataStream)
            Do While Not reader.EndOfStream
                Dim line = reader.ReadLine()
                getheth = True
            Loop
            reader.Close()
        Catch ex As Exception
            Throw New Exception(ex.Message)
        End Try
        Return getheth
    End Function
    Public Shared Function send_token(ByVal imei As String, ByVal timestam As String) As Boolean
        Try
            Dim resp As HttpWebResponse = Nothing
            Dim PostData = "id=" & User_Reg.Login.Userid & "&imei=" & imei & "&timestam=" & timestam
            Dim ulr = Encoding.UTF8.GetString(synchronize) & "/source/api/oppo_realme_token.php"
            Dim request As HttpWebRequest = CType(WebRequest.Create(ulr), HttpWebRequest)
            Console.WriteLine(PostData)
            request.Method = "POST"
            Dim byteArray As Byte() = Encoding.UTF8.GetBytes(PostData)
            request.ContentType = "application/x-www-form-urlencoded"
            request.ContentLength = byteArray.Length
            request.Timeout = 2 * 10000
            Dim dataStream As Stream = request.GetRequestStream()
            dataStream.Write(byteArray, 0, byteArray.Length)
            dataStream.Close()
            Dim response As HttpWebResponse = TryCast(request.GetResponse(), HttpWebResponse)
            dataStream = response.GetResponseStream()
            Dim reader As New StreamReader(dataStream)
            Dim responseFromServer As String = reader.ReadToEnd()
            Dim read As JObject = JObject.Parse(responseFromServer)
            Console.WriteLine(responseFromServer)
            request.Abort()
            If read("status") Is Nothing Or $"{read("status")}" <> "OK" Then
                RichLogs("Failed", Color.Red, True, True)
                RichLogs($"{read("message")}", Color.Red, True)
                Return False
            End If
            RichLogs("OK", Color.GreenYellow, True, True)
            RichLogs($"{read("message")}", Color.DeepSkyBlue, True, True)
            If Not read("token") Is Nothing Then
                RichLogs("Your Token : ", Color.White, False, False)
                RichLogs($"{read("token")}", Color.GreenYellow, True)
                Return True
            End If
            Return True
        Catch ex As Exception
            RichLogs("Failed", Color.Red, True, True)
            RichLogs($"{ex.Message}", Color.Red, True)
            Return False
        End Try
    End Function
    Public Shared Function read_token(ByVal imei As String, ByVal timestam As String) As Boolean
        Try
            Dim resp As HttpWebResponse = Nothing
            Dim PostData = "id=" & User_Reg.Login.Userid & "&imei=" & imei & "&timestam=" & timestam
            Dim ulr = Encoding.UTF8.GetString(synchronize) & "/source/api/oppo_realme_read.php"
            Dim request As HttpWebRequest = CType(WebRequest.Create(ulr), HttpWebRequest)
            Console.WriteLine(PostData)
            request.Method = "POST"
            Dim byteArray As Byte() = Encoding.UTF8.GetBytes(PostData)
            request.ContentType = "application/x-www-form-urlencoded"
            request.ContentLength = byteArray.Length
            request.Timeout = 2 * 10000
            Dim dataStream As Stream = request.GetRequestStream()
            dataStream.Write(byteArray, 0, byteArray.Length)
            dataStream.Close()
            Dim response As HttpWebResponse = TryCast(request.GetResponse(), HttpWebResponse)
            dataStream = response.GetResponseStream()
            Dim reader As New StreamReader(dataStream)
            Dim responseFromServer As String = reader.ReadToEnd()
            Dim read As JObject = JObject.Parse(responseFromServer)
            Console.WriteLine(responseFromServer)
            request.Abort()
            If read("status") Is Nothing Or $"{read("status")}" <> "OK" Then
                RichLogs("Failed", Color.Red, True, True)
                RichLogs($"{read("message")}", Color.Red, True)
                Return False
            End If
            RichLogs("OK", Color.GreenYellow, True, True)
            RichLogs($"{read("message")}", Color.DeepSkyBlue, True, True)
            If Not read("token") Is Nothing Then
                RichLogs("Your Token : ", Color.White, False, False)
                RichLogs($"{read("token")}", Color.GreenYellow, True)
                Return True
            End If
            Return True
        Catch ex As Exception
            RichLogs("Failed", Color.Red, True, True)
            RichLogs($"{ex.Message}", Color.Red, True)
            Return False
        End Try
    End Function
End Class
