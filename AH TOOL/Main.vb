
Imports System.ComponentModel
Imports System.IO
Imports System.Management
Imports System.Net
Imports System.Security.Cryptography
Imports System.Text
Imports System.Threading
Imports System.Xml
Imports AH_Tools.AH_Tools.advanced
Imports AH_Tools.AH_Tools.usb
Imports AH_Tools.ColokToolUI.Xtra_Mod
Imports DevExpress.XtraEditors
Imports Ionic.Zip
Imports Microsoft.Win32
Partial Public Class Main
    Public Shared SharedUI As New Main()
    Public Shared Watch As Stopwatch
    Public Shared username = ""
    Public Shared password = ""
    Public Shared hwid = ""
    Public Shared MyHWID As String = ""
    Public Property RegKey As RegistryKey
    Public Shared namesoftware As String = "AH_Tools"
    Public Shared versonn As String = "2025.10.01.0"
    Public Shared Home_Menu As Form_Model
    Public Shared Home_Server As Main_Server
    Public Shared Home_Load As Form_Loading
    Public Shared Home_Login As Form_Login
    Public Shared Menu_Mtk As Form_MTK_Universal
    Public Shared Menu_QC As Form_Qualcomm
    Public Shared Menu_odin As Form_Odin
    Public Shared Menu_MiFlash As Form_MiFlash
    Public Shared Menu_Sam As Form_Samsung
    Public Shared Menu_Kirin As Form_Kirin
    Public Shared Menu_SPD As Form_Unisoc
    Public Shared usbstate As usbstate
    Public Shared libcom As New usblibrary()
    Public Sub New()
        InitializeComponent()
        SharedUI = Me
        Watch = New Stopwatch
        Home_Menu = New Form_Model
        Home_Load = New Form_Loading
        Home_Login = New Form_Login
        Menu_Mtk = New Form_MTK_Universal
        Menu_QC = New Form_Qualcomm
        Menu_odin = New Form_Odin
        Menu_Sam = New Form_Samsung
        Menu_Kirin = New Form_Kirin
        Menu_SPD = New Form_Unisoc
        Home_Server = New Main_Server
        Menu_MiFlash = New Form_MiFlash
        all_woker.worker = New BackgroundWorker()
        getdebuging()
    End Sub
    Function PrevInstance() As Boolean
        If UBound(Process.GetProcessesByName(Process.GetCurrentProcess.ProcessName)) > 0 Then
            Return True
        Else
            Return False
        End If
    End Function
    Private Sub getdebuging()
        Call Task.Run(Sub()
                          Do While True
                              Try
                                  For Each proc As Process In Process.GetProcesses()
                                      Dim pname As String = proc.ProcessName.ToLower()
                                      For Each keyword In blacklist
                                          If pname.Contains(keyword) Then
                                              Try
                                                  proc.Kill()
                                              Catch ex As Exception

                                              End Try
                                              Exit For
                                          End If
                                      Next
                                  Next
                              Catch ex As Exception

                              End Try
                              Thread.Sleep(3000)
                          Loop
                      End Sub)

    End Sub
    Private Shared ReadOnly blacklist As String() = {
        "USBlyzer", "usbredirectorlt", "Bus Hound", "FTS Control", "LGComSpy", "USB Protocol Analyzer", "WinHex", "ulatech", "USB@nywhere", "USBTrace",
        "Device Monitoring Studio", "Monitoring", "Snoopy", "SnoopyPro", "Sniff", "SniffUSB", "ftusbrdwks", "ftusbsrvc", "usbmonitor", "usbclient",
        "usbrdwks", "ausbmon", "USB Monitor Pro", "HHD Software", "USBly", "ftusbmon", "USB filter", "Port Monitor", "232Analyzer", "aspmon",
        "Visual USB", "USB over Network", "USB for Remote", "dede", "DeDe", "ollydbg", "Analysing Debugger", "Virtual USB Analyzer", "vusb-analyzer", "RawCap",
        "RTL-SDR", "Beagle", "SmartRF", "Advanced Serial Port Monitor", "KisMAC", "BusDog", "Meterpreter", "USBPcap", "libpcap", "Wireshark",
        "Logix4u", "modprobe", "SysNucleus", "Process Explorer", "AnVir", "System Explorer", "Process Hacker", "Process Monitor", "Free Extended", "DTaskManager",
        "Daphne", "Task Manager DeLuxe", "Moo0 System Monitor", "MiTeC Task Manager", "Sysinternals", "Glarysoft Security Process Explorer", "Glarysoft", "TaskInfo", "WinUtilities Process Security", "Starter Startup Manager",
        "Customized Task Manager", "COMODO KillSwitch", "SolarWinds", "NetFlow", "NetFlow Analyzer", "HTTP Debugger", "Debugger", "HTTPNetworkSniffer", "HttpCanary", "HTTPS Analyzer",
        "Fiddler", "Telerik Fiddler", "Fiddler Web Debugger", "HTTP Debugger", "HTTP Analyzer", "NetLimiter", "Network Monitor", "paessler", "prtg", "PRTG",
        "SINEC", "Web Sniffer", "HTTP Sniffer", "Free HTTP Sniffer", "Zigbee Sniffer", "HttpWatch", "Ethernet", "Packet analyzer", "WebSniffer", "NPM",
        "Nagios", "ipMonitor", "RMM", "Colasoft", "Capsa", "NetworkMiner", "Savvius Omnipeek", "Omnipeek", "ManageEngine NetFlow Analyzer",
        "Sniffer", "EffeTech", "Ace", "EtherBoss", "Charles", "OWASP", "SmartSniff", "HTTP Toolkit", "HttpRequester", "Live HTTP Headers",
        "Proxyman", "HttpFox", "James", "HTTP Header Live", "Surge for Mac", "tcpdump", "WinDump", "TShark", "URL Snooper", "Socket Sniffer",
        "PacketViewer", "Kismet", "EtherApe", "stream sniffer", "URL Helper", "ActionPacked", "Aggregate Network Manager", "AKiPS", "Axence nVision", "CapMon",
        "dopplerVUe", "Foglight", "FrameFlow", "IDERA", "InfoVista", "InterMapper", "IP Host", "JFFNMS", "Kaseya", "kentik", "Klogie",
        "LANsurveyor", "MetaNAV", "Monitoring Genie", "MotaData", "Netcool", "NetCrunch", "NetGong", "NetInfo", "NetXMS", "Nimsoft",
        "Observium", "OpenNMS", "Opsview", "Pandora", "Reconnoiter", "Sentinet3", "ServersCheck", "StableNet", "Switch Center", "SysOrb",
        "SysUpTime", "Tembria", "The Dude", "Uptrends Infra", "Verax NMS", "Zoho", "studio.exe", "USBlyzer.exe", "usbmonitor.exe", "USBTrace.exe",
        "ftusbmon.exe", "ollydbg.exe", "Wireshark.exe", "HTTPDebuggerUI.exe", "Fiddler.exe", "PRTG Enterprise Console.exe", "PRTG GUI Starter.exe", "MegaDumper",
        "Import reconstructor", "x64dbg", "x32dbg", "Immunity", "Debug", "scylla", "disassembly", "ida", "reshacker", "IMMUNITYDEBUGGER",
        "protection_id", "scylla_x64", "dnspy", "de4dot", "Simple Assembly Explorer", "Task Manager", "The Interactive Disassembler", "DotNet",
        "Tex", "Simple USB Logger", "Findle", "CodeCracker", "dumper"
    }
    Private Sub Main_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.Text = namesoftware + " - " + versonn & " - " & Encoding.UTF8.GetString(synchronize)
        IM1.Text = My.Computer.Name & " | " & My.Computer.Info.OSFullName
        IM2.Text = "IP:" & GetIPv4Address()
        If PrevInstance() Then
            XtraMessageBox.Show("The App Is Already Running")
            Me.Close()
            Exit Sub
        End If
    End Sub
    Private Function GetIPv4Address() As String
        GetIPv4Address = String.Empty
        Dim strHostName As String = System.Net.Dns.GetHostName()
        Dim iphe As System.Net.IPHostEntry = System.Net.Dns.GetHostEntry(strHostName)
        For Each ipheal As System.Net.IPAddress In iphe.AddressList
            If ipheal.AddressFamily = System.Net.Sockets.AddressFamily.InterNetwork Then
                GetIPv4Address = ipheal.ToString()
            End If
        Next
    End Function
    Public Function ChckDATA() As Boolean
        Main.Home_Load.ProgressPanel1.Description = "Downloading database..."
        If Not File.Exists(CurDir() & "/data/da/MTK_AllInOne_DA.bin") Then
            If Not DownloadStart("source/download/MTK_AllInOne_DA.bin", CurDir() & "/data/da/MTK_AllInOne_DA.bin") Then
                Return False
            End If
        End If
        If Not File.Exists(CurDir() & "/data/7z/7z.dll") Then
            If Not DownloadStart("source/download/7z.dll", CurDir() & "/data/7z/7z.dll") Then
                Return False
            End If
        End If
        If Not File.Exists(CurDir() & "/data/7z/7z.exe") Then
            If Not DownloadStart("source/download/7z.exe", CurDir() & "/data/7z/7z.exe") Then
                Return False
            End If
        End If
        If Not File.Exists(CurDir() & "/data/misc/download.exe") Then
            If Not DownloadStart("source/download/download.exe", CurDir() & "/data/misc/download.exe") Then
                Return False
            End If
        End If
        If Not File.Exists(CurDir() & "/data/platform/qmsl_msvc.dll") Then
            If Not DownloadStart("source/download/platform.zip", CurDir() & "/data/platform/platform.zip") Then
                Return False
            End If
            Dim ZipToUnpack As String = CurDir() & "/data/platform/platform.zip"
            Dim TargetDir As String = CurDir() & "/data/platform"
            Main.Home_Load.ProgressPanel1.Description = "Extracting database..."
            Using zip1 As ZipFile = ZipFile.Read(ZipToUnpack)
                Dim e As ZipEntry
                For Each e In zip1
                    e.Extract(TargetDir, ExtractExistingFileAction.OverwriteSilently)
                Next
            End Using
            If File.Exists(ZipToUnpack) Then
                File.Delete(ZipToUnpack)
            End If
        End If
        If Not File.Exists(CurDir() & "/data/misc/boot_a.tar") Then
            If Not DownloadStart("source/download/boot_a.tar", CurDir() & "/data/misc/boot_a.tar") Then
                Return False
            End If
        End If
        If Not File.Exists(CurDir() & "/data/misc/boot_b.tar") Then
            If Not DownloadStart("source/download/boot_b.tar", CurDir() & "/data/misc/boot_b.tar") Then
                Return False
            End If
        End If
        If Not File.Exists(CurDir() & "/data/misc/emmc_para_1") Then
            If Not DownloadStart("source/download/emmc_para_1", CurDir() & "/data/misc/emmc_para_1") Then
                Return False
            End If
        End If
        If Not File.Exists(CurDir() & "/data/misc/emmc_para_2") Then
            If Not DownloadStart("source/download/emmc_para_2", CurDir() & "/data/misc/emmc_para_2") Then
                Return False
            End If
        End If
        If Not File.Exists(CurDir() & "/data/misc/emmc_para_3") Then
            If Not DownloadStart("source/download/emmc_para_3", CurDir() & "/data/misc/emmc_para_3") Then
                Return False
            End If
        End If
        If Not File.Exists(CurDir() & "/data/misc/frp.bin") Then
            If Not DownloadStart("source/download/frp.bin", CurDir() & "/data/misc/frp.bin") Then
                Return False
            End If
        End If
        If Not File.Exists(CurDir() & "/data/misc/vivo.bin") Then
            If Not DownloadStart("source/download/vivo.bin", CurDir() & "/data/misc/vivo.bin") Then
                Return False
            End If
        End If
        If Not File.Exists(CurDir() & "/data/misc/MDM64.bin") Then
            If Not DownloadStart("source/download/MDM64.bin", CurDir() & "/data/misc/MDM64.bin") Then
                Return False
            End If
        End If
        If Not File.Exists(CurDir() & "/data/usb_driver/M64/install.exe") Then
            If Not DownloadStart("source/download/usb_driver.zip", CurDir() & "/data/usb_driver/usb_driver.zip") Then
                Return False
            End If
            Dim ZipToUnpack As String = CurDir() & "/data/usb_driver/usb_driver.zip"
            Dim TargetDir As String = CurDir() & "/data/usb_driver"
            Main.Home_Load.ProgressPanel1.Description = "Extracting database..."
            Using zip1 As ZipFile = ZipFile.Read(ZipToUnpack)
                Dim e As ZipEntry
                For Each e In zip1
                    e.Extract(TargetDir, ExtractExistingFileAction.OverwriteSilently)
                Next
            End Using
            If File.Exists(ZipToUnpack) Then
                File.Delete(ZipToUnpack)
            End If
        End If
        Return True
    End Function
    Public Sub Wc_DownloadProgressChanged(ByVal sender As Object, ByVal e As DownloadProgressChangedEventArgs)
        Main.Home_Load.ProgressPanel1.Description = "Downloading database 0x" & Hex(e.BytesReceived)
    End Sub
    Public Sub Wc_DownloadFileCompleted(sender As Object, e As AsyncCompletedEventArgs)
        Main.Home_Load.ProgressPanel1.Description = "Downloading database...Success"
    End Sub
    Public server As String = Encoding.UTF8.GetString(synchronize) & "/"
    Public Function DownloadStart(down, save) As Boolean
        Try
            Dim foldername = Path.GetDirectoryName(save)
            Dim dir = New DirectoryInfo(foldername)
            If Not dir.Exists Then
                dir.Create()
            End If
            Dim wc = New WebClient
            AddHandler wc.DownloadProgressChanged, AddressOf Wc_DownloadProgressChanged
            AddHandler wc.DownloadFileCompleted, AddressOf Wc_DownloadFileCompleted
            wc.DownloadFileAsync(New Uri(server + down), save)
            Do While wc.IsBusy
                Application.DoEvents()
            Loop
            Return True
        Catch ex As Exception
            Return False
        End Try
    End Function
    Public Function ChckUpdate() As Boolean
        Try
            Dim versonnew As String = ""
            Main.Home_Load.ProgressPanel1.Description = "Checking for new verson.."
            Dim st = User_Services.Programver()
            Dim StringXml = Encoding.ASCII.GetString(st).Replace("???<", "<")
            Console.WriteLine(StringXml)
            Dim xmlTextReader As New XmlTextReader(New StringReader(StringXml))
            While xmlTextReader.Read()
                If xmlTextReader.NodeType = XmlNodeType.Element AndAlso Equals(xmlTextReader.Name.ToLower(), "program") Then
                    versonnew = xmlTextReader.GetAttribute("Verson")
                    Exit While
                End If
            End While
            If versonn = versonnew Then
                Main.Home_Load.ProgressPanel1.Description = "Checking for new verson... OK"
            Else
                Delay(2)
                Main.Home_Load.ProgressPanel1.Description = "New version available"
                If XtraMessageBox.Show("New version available Update Now?", "Confirmation", MessageBoxButtons.OKCancel) = DialogResult.OK Then
                    Process.Start(Encoding.UTF8.GetString(synchronize) & "/download/AH_Tools_V" + versonnew + ".rar")
                    Me.Close()
                Else
                    Process.Start(Encoding.UTF8.GetString(synchronize) & "/download/AH_Tools_V" + versonnew + ".rar")
                    Me.Close()
                End If
            End If
            Main.Home_Load.ProgressPanel1.Description = "Your are using the lastest verson!"
            Return True
        Catch ex As Exception
            If XtraMessageBox.Show(ex.Message.ToUpper, "Confirmation", MessageBoxButtons.OK, MessageBoxIcon.Error) = DialogResult.Cancel Then
                Me.Close()
            End If
            Return False
        End Try
        Return True
    End Function
    Private Sub Main_Shown(sender As Object, e As EventArgs) Handles MyBase.Shown
        Main.Home_Load.ProgressPanel1.Description = "Preparing the tools..."
        innet.ping()
        PNL_CELL.Controls.Clear()
        PNL_CELL.Controls.Add(Home_Load)
        Home_Load.BringToFront()
        Home_Load.Dock = DockStyle.Fill
        hwid = Get_HWID()
        MyHWID = hwid.Substring(1, 12)
        RegKey = My.Computer.Registry.CurrentUser.OpenSubKey("Software\AH_Tools", True)
        Delay(3)
        If Not ChckDATA() Then
            Me.Close()
            Return
        End If
        Main.Home_Load.ProgressPanel1.Description = "Checking for new verson. "
        If Not ChckUpdate() Then
            Me.Close()
            Return
        End If
        Main.Home_Load.ProgressPanel1.Description = "Setting up an account..."
        If RegKey Is Nothing Then
            My.Computer.Registry.CurrentUser.CreateSubKey("Software\AH_Tools", False).SetValue("username", "")
            My.Computer.Registry.CurrentUser.CreateSubKey("Software\AH_Tools", False).SetValue("password", "")
            My.Computer.Registry.CurrentUser.CreateSubKey("Software\AH_Tools", False).SetValue("remember", "false")
            PNL_CELL.Controls.Clear()
            PNL_CELL.Controls.Add(Home_Login)
            Home_Login.BringToFront()
            Home_Login.Dock = DockStyle.Fill
            Me.Close()
        Else
            username = RegKey.GetValue("username", "")
            password = RegKey.GetValue("password", "")
            Dim lost As Boolean = RegKey.GetValue("remember", "true")
            If username = "" Then
                PNL_CELL.Controls.Clear()
                PNL_CELL.Controls.Add(Home_Login)
                Home_Login.BringToFront()
                Home_Login.Dock = DockStyle.Fill
            Else
                If lost = True Then
                    If Not Process_Login() Then
                        PNL_CELL.Controls.Clear()
                        PNL_CELL.Controls.Add(Home_Login)
                        Home_Login.BringToFront()
                        Home_Login.Dock = DockStyle.Fill
                        Btn_set.Visible = False
                        SimpleButton1.Visible = False
                    Else
                        PNL_CELL.Controls.Clear()
                        PNL_CELL.Controls.Add(Home_Menu)
                        Home_Menu.BringToFront()
                        Home_Menu.Dock = DockStyle.Fill
                        IM1.Text = My.Computer.Name & " | " & My.Computer.Info.OSFullName
                        Btn_set.Visible = True
                        SimpleButton1.Visible = True
                    End If
                Else
                    PNL_CELL.Controls.Clear()
                    PNL_CELL.Controls.Add(Home_Login)
                    Home_Login.BringToFront()
                    Home_Login.Dock = DockStyle.Fill
                End If
            End If
        End If
    End Sub
    Public Function Process_Login() As Boolean
        Try
            Main.Home_Load.ProgressPanel1.Description = "Connecting Server..."
            If innet.ping() Then
                Delay(1)
                Main.Home_Load.ProgressPanel1.Description = "Checking Account..."
                If User_Login.Login_check(username, password) Then
                    If User_Reg.Login.Status <> "success" Then
                        Main.Home_Load.ProgressPanel1.Description = "Checking Account...failed"
                        Cursor = Cursors.Default
                    ElseIf User_Reg.Login.Status = "success" Then
                        Main.Home_Load.ProgressPanel1.Description = "Validating User Licence..."
                        Dim ExpiryDate As Date = User_Reg.Login.Experied
                        User_Reg.Login.Status = ""
                        If User_Reg.Login.HWid = MyHWID Then
                            If Not User_Login.Update_last(User_Reg.Login.UserName, password) Then
                                Delay(1.0)
                                Main.Home_Load.ProgressPanel1.Description = "Update Last Time Failed"
                                status(Home_Login.labelstatus, "Update Last Time Failed", Color.Red)
                            Else
                                If User_Reg.Login.Status = "filed" Then
                                    Main.Home_Load.ProgressPanel1.Description = User_Reg.Login.Status
                                    status(Home_Login.labelstatus, User_Reg.Login.Status, Color.Red)
                                    Cursor = Cursors.Default
                                End If
                                If ExpiryDate < DateTime.Now Then
                                    Main.Home_Load.ProgressPanel1.Description = "Account Expired :" & User_Reg.Login.Experied
                                    status(Home_Login.labelstatus, "Account Expired :" & User_Reg.Login.Experied, Color.Red)
                                Else
                                    Main.Home_Load.ProgressPanel1.Description = "Checking account security..."
                                    Delay(2)
                                    If User_Reg.Login.State = "Bloked" Then
                                        Main.SharedUI.status(Home_Login.labelstatus, "Account has been blocked", Color.White)
                                    Else
                                        Main.Home_Load.ProgressPanel1.Description = "Checking account security...OK"
                                        Delay(1)
                                        IM1.Text = My.Computer.Name & " | " & My.Computer.Info.OSFullName
                                        Btn_set.Visible = False
                                        SimpleButton1.Visible = False
                                        Return True
                                    End If
                                End If
                            End If
                        Else
                            Dim loginsekarang As Date = User_Reg.Login.Last
                            If loginsekarang.ToString("d/MM/yyyy H") = DateTime.Now.ToString("d/MM/yyyy H") Then
                                Main.Home_Load.ProgressPanel1.Description = "Your account is logged in at " & loginsekarang.ToString("H:m:ss")
                                status(Home_Login.labelstatus, "Your account is logged in at " & loginsekarang.ToString("H:m:ss"), Color.Red)
                                Cursor = Cursors.Default
                            Else
                                If User_Login.Reset_HWID(User_Reg.Login.UserName, User_Reg.Login.Userid, Main.MyHWID) Then
                                    If User_Reg.Login.Status = "filed" Then
                                        Main.Home_Load.ProgressPanel1.Description = User_Reg.Login.Status
                                        status(Home_Login.labelstatus, User_Reg.Login.Status, Color.Red)
                                        Cursor = Cursors.Default
                                    End If
                                    User_Reg.Login.Status = ""
                                    If Not User_Login.Update_last(User_Reg.Login.UserName, password) Then
                                        Delay(1.0)
                                        Main.Home_Load.ProgressPanel1.Description = "Update Last Time Failed"
                                        status(Home_Login.labelstatus, "Update Last Time Failed", Color.Red)
                                    Else
                                        If User_Reg.Login.Status = "filed" Then
                                            Main.Home_Load.ProgressPanel1.Description = User_Reg.Login.Status
                                            status(Home_Login.labelstatus, User_Reg.Login.Status, Color.Red)
                                            Cursor = Cursors.Default
                                        End If
                                        If ExpiryDate < DateTime.Now Then
                                            Main.Home_Load.ProgressPanel1.Description = "Account Expired :" & User_Reg.Login.Experied
                                            status(Home_Login.labelstatus, "Account Expired :" & User_Reg.Login.Experied, Color.Red)
                                        Else
                                            Main.Home_Load.ProgressPanel1.Description = "Checking account security..."
                                            Delay(2)
                                            If User_Reg.Login.State = "Bloked" Then
                                                Main.SharedUI.status(Home_Login.labelstatus, "Account has been blocked", Color.White)
                                            Else
                                                Main.Home_Load.ProgressPanel1.Description = "Checking account security...OK"
                                                Delay(1)
                                                IM1.Text = My.Computer.Name & " | " & My.Computer.Info.OSFullName
                                                Btn_set.Visible = False
                                                SimpleButton1.Visible = False
                                                Return True
                                            End If
                                        End If
                                    End If
                                End If
                            End If
                        End If
                    End If
                End If
            End If
            IM1.Text = My.Computer.Name & " | " & My.Computer.Info.OSFullName
            Return False
        Catch ex As Exception
            Return False
        End Try
    End Function
    Public Sub SaveAccount(ByVal user As String, ByVal pasword As String, ByVal save As Boolean)
        RegKey = My.Computer.Registry.CurrentUser.OpenSubKey("Software\AH_Tools", True)
        If RegKey Is Nothing Then
            My.Computer.Registry.CurrentUser.CreateSubKey("Software\AH_Tools", False).SetValue("username", "")
            My.Computer.Registry.CurrentUser.CreateSubKey("Software\AH_Tools", False).SetValue("password", "")
            My.Computer.Registry.CurrentUser.CreateSubKey("Software\AH_Tools", False).SetValue("remember", "false")
        End If
        If save Then
            RegKey.SetValue("username", user)
            RegKey.SetValue("password", pasword)
            RegKey.SetValue("remember", True)
        Else
            RegKey.SetValue("username", "")
            RegKey.SetValue("password", "")
            RegKey.SetValue("remember", False)
        End If
    End Sub
    Public Sub status(ByVal labelstatus As LabelControl, ByVal message As String, ByVal color As Color)
        BeginInvoke(New Action(Sub()
                                   labelstatus.Visible = True
                                   labelstatus.ForeColor = color
                                   labelstatus.Text = message
                               End Sub))
    End Sub
    Public Shared Function Get_HWID() As String
        Dim hw As New ClsComputerInfo
        Dim cpu, mb, mac As String
        cpu = hw.GetProcessorId()
        mb = hw.GetID()
        mac = hw.GetMACAddress()
        Dim hwide As String = GenerateSHA512String(cpu & mb)
        Return hwide
    End Function

    Public Shared Function GenerateSHA512String(ByVal inputString) As String
        Dim sha512 As SHA512 = SHA512Managed.Create()
        Dim bytes As Byte() = Encoding.UTF8.GetBytes(inputString)
        Dim hash As Byte() = sha512.ComputeHash(bytes)
        Dim stringBuilder As New StringBuilder()
        For i As Integer = 0 To hash.Length - 1
            stringBuilder.Append(hash(i).ToString("X2"))
        Next
        Return stringBuilder.ToString()
    End Function
    Public Class ClsComputerInfo
        Friend Function GetProcessorId() As String
            Dim strProcessorId As String = String.Empty
            Dim query As New SelectQuery("Win32_processor")
            Dim search As New ManagementObjectSearcher(query)
            Dim info As ManagementObject
            For Each info In search.Get()
                strProcessorId = info("processorId").ToString()
            Next
            Return strProcessorId
        End Function

        Friend Function GetMACAddress() As String
            Dim mc As New ManagementClass("Win32_NetworkAdapterConfiguration")
            Dim moc As ManagementObjectCollection = mc.GetInstances()
            Dim MACAddress As String = String.Empty
            For Each mo As ManagementObject In moc
                If MACAddress.Equals(String.Empty) Then
                    If CBool(mo("IPEnabled")) Then MACAddress = mo("MacAddress").ToString()
                    mo.Dispose()
                End If
                MACAddress = MACAddress.Replace(":", String.Empty)
            Next
            Return MACAddress
        End Function
        Friend Function GetID() As String
            Dim value As String = My.User.Name
            Dim byteArray(value.Length()) As Byte
            byteArray = Encoding.Unicode.GetBytes(value)
            Dim finalString As String = Nothing
            For counter As Integer = 0 To byteArray.Length - 1 Step 2
                finalString = finalString & byteArray(counter).ToString(0) & " "
            Next
            Return finalString.Replace(" ", "").Substring(5, 12)
        End Function
    End Class
    Private Sub Menu_Btn_Click(sender As Object, e As EventArgs) Handles Menu_Btn.Click
        PNL_CELL.Controls.Clear()
        PNL_CELL.Controls.Add(Home_Menu)
        Home_Menu.BringToFront()
        Home_Menu.Dock = DockStyle.Fill
        Main.SharedUI.Menu_Btn.Enabled = False
        Main.SharedUI.Btn_set.Visible = False
        SimpleButton1.Visible = False
    End Sub
    Protected Overrides Sub WndProc(ByRef m As Message)
        Dim IsHandled As Boolean = False
        libcom.ProcessWindowsMessage(m.Msg, m.WParam, m.LParam, IsHandled)
        MyBase.WndProc(m)
    End Sub
    Private Sub Main_FormClosing(ByVal sender As Object, ByVal e As FormClosingEventArgs) Handles Me.FormClosing
        Application.Exit()
    End Sub

    Private Sub Btn_FB_Click(sender As Object, e As EventArgs)
        Process.Start("https://www.facebook.com/groups/1232955794493113")
    End Sub

    Private Sub Btn_whasaap_Click(sender As Object, e As EventArgs)
        Process.Start("https://chat.whatsapp.com/LYh93fU1CFrKq3A1wGK7G4")
    End Sub

    Private Sub Btn_Tele_Click(sender As Object, e As EventArgs) Handles Btn_Tele.Click
        Process.Start("https://t.me/ahtooll")
    End Sub

    Private Sub Btn_Youtube_Click(sender As Object, e As EventArgs)
        Process.Start("https://www.youtube.com/@ah-tool.com")
    End Sub

    Private Sub Btn_set_Click(sender As Object, e As EventArgs) Handles Btn_set.Click
        Main.SharedUI.SaveAccount(User_Reg.Login.UserName, User_Reg.Login.UserName, False)
        Application.Exit()
    End Sub

    Private Sub SimpleButton1_Click(sender As Object, e As EventArgs) Handles SimpleButton1.Click
        PNL_CELL.Controls.Clear()
        PNL_CELL.Controls.Add(Home_Server)
        Home_Server.BringToFront()
        Home_Server.Dock = DockStyle.Fill
        Home_Server.Loadinglock()
        Main.SharedUI.Menu_Btn.Enabled = True
    End Sub
End Class
