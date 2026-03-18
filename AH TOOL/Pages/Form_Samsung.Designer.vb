<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Form_Samsung
    Inherits System.Windows.Forms.UserControl

    'UserControl overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Me.PanelControl1 = New DevExpress.XtraEditors.PanelControl()
        Me.PanelControl3 = New DevExpress.XtraEditors.PanelControl()
        Me.GroupControl2 = New DevExpress.XtraEditors.GroupControl()
        Me.LabelControl5 = New DevExpress.XtraEditors.LabelControl()
        Me.ComboDeviceUsb = New DevExpress.XtraEditors.ComboBoxEdit()
        Me.PanelControl4 = New DevExpress.XtraEditors.PanelControl()
        Me.ProgressBarControl1 = New DevExpress.XtraEditors.ProgressBarControl()
        Me.Btn_stop = New DevExpress.XtraEditors.SimpleButton()
        Me.PanelText = New DevExpress.XtraEditors.PanelControl()
        Me.RichTextBox1 = New System.Windows.Forms.RichTextBox()
        Me.PanelControl2 = New DevExpress.XtraEditors.PanelControl()
        Me.XtraTabControl1 = New DevExpress.XtraTab.XtraTabControl()
        Me.XtraTabPage1 = New DevExpress.XtraTab.XtraTabPage()
        Me.Pnl_odin = New DevExpress.XtraEditors.PanelControl()
        Me.XtraTabPage2 = New DevExpress.XtraTab.XtraTabPage()
        Me.mtp_googlemap = New DevExpress.XtraEditors.SimpleButton()
        Me.mtp_samsungstore = New DevExpress.XtraEditors.SimpleButton()
        Me.mtp_youtube = New DevExpress.XtraEditors.SimpleButton()
        Me.mtp_frp23 = New DevExpress.XtraEditors.SimpleButton()
        Me.mtp_andro16 = New DevExpress.XtraEditors.SimpleButton()
        Me.mtp_info = New DevExpress.XtraEditors.SimpleButton()
        Me.mtp_enableadb = New DevExpress.XtraEditors.SimpleButton()
        Me.mtp_frp = New DevExpress.XtraEditors.SimpleButton()
        Me.mtp_reboot = New DevExpress.XtraEditors.SimpleButton()
        Me.mtp_format = New DevExpress.XtraEditors.SimpleButton()
        Me.XtraTabPage3 = New DevExpress.XtraTab.XtraTabPage()
        Me.ADB_Control = New DevExpress.XtraEditors.PanelControl()
        Me.MTP_Woker = New System.ComponentModel.BackgroundWorker()
        CType(Me.PanelControl1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.PanelControl1.SuspendLayout()
        CType(Me.PanelControl3, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.PanelControl3.SuspendLayout()
        CType(Me.GroupControl2, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GroupControl2.SuspendLayout()
        CType(Me.ComboDeviceUsb.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.PanelControl4, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.PanelControl4.SuspendLayout()
        CType(Me.ProgressBarControl1.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.PanelText, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.PanelText.SuspendLayout()
        CType(Me.PanelControl2, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.PanelControl2.SuspendLayout()
        CType(Me.XtraTabControl1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.XtraTabControl1.SuspendLayout()
        Me.XtraTabPage1.SuspendLayout()
        CType(Me.Pnl_odin, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.XtraTabPage2.SuspendLayout()
        Me.XtraTabPage3.SuspendLayout()
        CType(Me.ADB_Control, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'PanelControl1
        '
        Me.PanelControl1.Appearance.BackColor = System.Drawing.Color.FromArgb(CType(CType(45, Byte), Integer), CType(CType(45, Byte), Integer), CType(CType(48, Byte), Integer))
        Me.PanelControl1.Appearance.Options.UseBackColor = True
        Me.PanelControl1.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder
        Me.PanelControl1.Controls.Add(Me.PanelControl3)
        Me.PanelControl1.Controls.Add(Me.PanelControl2)
        Me.PanelControl1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.PanelControl1.Location = New System.Drawing.Point(0, 0)
        Me.PanelControl1.Name = "PanelControl1"
        Me.PanelControl1.Size = New System.Drawing.Size(1022, 587)
        Me.PanelControl1.TabIndex = 1
        '
        'PanelControl3
        '
        Me.PanelControl3.Appearance.BackColor = System.Drawing.Color.FromArgb(CType(CType(45, Byte), Integer), CType(CType(45, Byte), Integer), CType(CType(48, Byte), Integer))
        Me.PanelControl3.Appearance.Options.UseBackColor = True
        Me.PanelControl3.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder
        Me.PanelControl3.Controls.Add(Me.GroupControl2)
        Me.PanelControl3.Controls.Add(Me.PanelControl4)
        Me.PanelControl3.Controls.Add(Me.PanelText)
        Me.PanelControl3.Dock = System.Windows.Forms.DockStyle.Fill
        Me.PanelControl3.Location = New System.Drawing.Point(0, 0)
        Me.PanelControl3.Name = "PanelControl3"
        Me.PanelControl3.Size = New System.Drawing.Size(492, 587)
        Me.PanelControl3.TabIndex = 8
        '
        'GroupControl2
        '
        Me.GroupControl2.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.GroupControl2.Controls.Add(Me.LabelControl5)
        Me.GroupControl2.Controls.Add(Me.ComboDeviceUsb)
        Me.GroupControl2.GroupStyle = DevExpress.Utils.GroupStyle.Light
        Me.GroupControl2.Location = New System.Drawing.Point(10, 12)
        Me.GroupControl2.Name = "GroupControl2"
        Me.GroupControl2.Size = New System.Drawing.Size(474, 54)
        Me.GroupControl2.TabIndex = 33
        Me.GroupControl2.Text = "Connections"
        '
        'LabelControl5
        '
        Me.LabelControl5.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelControl5.Appearance.Options.UseFont = True
        Me.LabelControl5.Location = New System.Drawing.Point(22, 26)
        Me.LabelControl5.Name = "LabelControl5"
        Me.LabelControl5.Size = New System.Drawing.Size(22, 13)
        Me.LabelControl5.TabIndex = 201
        Me.LabelControl5.Text = "USB"
        '
        'ComboDeviceUsb
        '
        Me.ComboDeviceUsb.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.ComboDeviceUsb.Location = New System.Drawing.Point(58, 20)
        Me.ComboDeviceUsb.Name = "ComboDeviceUsb"
        Me.ComboDeviceUsb.Properties.AllowFocused = False
        Me.ComboDeviceUsb.Properties.AutoHeight = False
        Me.ComboDeviceUsb.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.ComboDeviceUsb.Properties.ButtonsStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder
        Me.ComboDeviceUsb.Properties.DropDownRows = 20
        Me.ComboDeviceUsb.Properties.HighlightedItemStyle = DevExpress.XtraEditors.HighlightStyle.Skinned
        Me.ComboDeviceUsb.Properties.Sorted = True
        Me.ComboDeviceUsb.Properties.TextEditStyle = DevExpress.XtraEditors.Controls.TextEditStyles.DisableTextEditor
        Me.ComboDeviceUsb.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.ComboDeviceUsb.Size = New System.Drawing.Size(411, 26)
        Me.ComboDeviceUsb.TabIndex = 31
        '
        'PanelControl4
        '
        Me.PanelControl4.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder
        Me.PanelControl4.Controls.Add(Me.ProgressBarControl1)
        Me.PanelControl4.Controls.Add(Me.Btn_stop)
        Me.PanelControl4.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.PanelControl4.Location = New System.Drawing.Point(0, 558)
        Me.PanelControl4.Name = "PanelControl4"
        Me.PanelControl4.Size = New System.Drawing.Size(492, 29)
        Me.PanelControl4.TabIndex = 32
        '
        'ProgressBarControl1
        '
        Me.ProgressBarControl1.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.ProgressBarControl1.EditValue = 100
        Me.ProgressBarControl1.Location = New System.Drawing.Point(10, 3)
        Me.ProgressBarControl1.Name = "ProgressBarControl1"
        Me.ProgressBarControl1.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder
        Me.ProgressBarControl1.Properties.ShowTitle = True
        Me.ProgressBarControl1.ShowProgressInTaskBar = True
        Me.ProgressBarControl1.Size = New System.Drawing.Size(402, 23)
        Me.ProgressBarControl1.TabIndex = 0
        '
        'Btn_stop
        '
        Me.Btn_stop.AllowFocus = False
        Me.Btn_stop.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Btn_stop.Appearance.BackColor = System.Drawing.Color.DarkRed
        Me.Btn_stop.Appearance.Options.UseBackColor = True
        Me.Btn_stop.Location = New System.Drawing.Point(418, 3)
        Me.Btn_stop.Name = "Btn_stop"
        Me.Btn_stop.Size = New System.Drawing.Size(71, 23)
        Me.Btn_stop.TabIndex = 1
        Me.Btn_stop.Text = "STOP"
        '
        'PanelText
        '
        Me.PanelText.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.PanelText.Controls.Add(Me.RichTextBox1)
        Me.PanelText.Location = New System.Drawing.Point(8, 72)
        Me.PanelText.Name = "PanelText"
        Me.PanelText.Size = New System.Drawing.Size(478, 480)
        Me.PanelText.TabIndex = 30
        '
        'RichTextBox1
        '
        Me.RichTextBox1.BackColor = System.Drawing.Color.FromArgb(CType(CType(37, Byte), Integer), CType(CType(37, Byte), Integer), CType(CType(38, Byte), Integer))
        Me.RichTextBox1.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.RichTextBox1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.RichTextBox1.Font = New System.Drawing.Font("Microsoft New Tai Lue", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.RichTextBox1.ForeColor = System.Drawing.Color.White
        Me.RichTextBox1.Location = New System.Drawing.Point(2, 2)
        Me.RichTextBox1.Name = "RichTextBox1"
        Me.RichTextBox1.Size = New System.Drawing.Size(474, 476)
        Me.RichTextBox1.TabIndex = 1
        Me.RichTextBox1.Text = ""
        Me.RichTextBox1.WordWrap = False
        '
        'PanelControl2
        '
        Me.PanelControl2.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder
        Me.PanelControl2.Controls.Add(Me.XtraTabControl1)
        Me.PanelControl2.Dock = System.Windows.Forms.DockStyle.Right
        Me.PanelControl2.Location = New System.Drawing.Point(492, 0)
        Me.PanelControl2.Name = "PanelControl2"
        Me.PanelControl2.Size = New System.Drawing.Size(530, 587)
        Me.PanelControl2.TabIndex = 0
        '
        'XtraTabControl1
        '
        Me.XtraTabControl1.AppearancePage.HeaderActive.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.XtraTabControl1.AppearancePage.HeaderActive.Options.UseFont = True
        Me.XtraTabControl1.Location = New System.Drawing.Point(1, 3)
        Me.XtraTabControl1.Name = "XtraTabControl1"
        Me.XtraTabControl1.SelectedTabPage = Me.XtraTabPage1
        Me.XtraTabControl1.Size = New System.Drawing.Size(526, 581)
        Me.XtraTabControl1.TabIndex = 0
        Me.XtraTabControl1.TabPages.AddRange(New DevExpress.XtraTab.XtraTabPage() {Me.XtraTabPage1, Me.XtraTabPage2, Me.XtraTabPage3})
        '
        'XtraTabPage1
        '
        Me.XtraTabPage1.Controls.Add(Me.Pnl_odin)
        Me.XtraTabPage1.Name = "XtraTabPage1"
        Me.XtraTabPage1.Size = New System.Drawing.Size(524, 554)
        Me.XtraTabPage1.Text = "Odin Mode"
        '
        'Pnl_odin
        '
        Me.Pnl_odin.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder
        Me.Pnl_odin.Dock = System.Windows.Forms.DockStyle.Fill
        Me.Pnl_odin.Location = New System.Drawing.Point(0, 0)
        Me.Pnl_odin.Name = "Pnl_odin"
        Me.Pnl_odin.Size = New System.Drawing.Size(524, 554)
        Me.Pnl_odin.TabIndex = 1
        '
        'XtraTabPage2
        '
        Me.XtraTabPage2.Controls.Add(Me.mtp_googlemap)
        Me.XtraTabPage2.Controls.Add(Me.mtp_samsungstore)
        Me.XtraTabPage2.Controls.Add(Me.mtp_youtube)
        Me.XtraTabPage2.Controls.Add(Me.mtp_frp23)
        Me.XtraTabPage2.Controls.Add(Me.mtp_andro16)
        Me.XtraTabPage2.Controls.Add(Me.mtp_info)
        Me.XtraTabPage2.Controls.Add(Me.mtp_enableadb)
        Me.XtraTabPage2.Controls.Add(Me.mtp_frp)
        Me.XtraTabPage2.Controls.Add(Me.mtp_reboot)
        Me.XtraTabPage2.Controls.Add(Me.mtp_format)
        Me.XtraTabPage2.Name = "XtraTabPage2"
        Me.XtraTabPage2.Size = New System.Drawing.Size(524, 554)
        Me.XtraTabPage2.Text = "MTP Mode"
        '
        'mtp_googlemap
        '
        Me.mtp_googlemap.AllowFocus = False
        Me.mtp_googlemap.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.mtp_googlemap.ImageOptions.Image = Global.AH_Tools.My.Resources.Resources.google
        Me.mtp_googlemap.ImageOptions.ImageToTextAlignment = DevExpress.XtraEditors.ImageAlignToText.LeftCenter
        Me.mtp_googlemap.Location = New System.Drawing.Point(12, 334)
        Me.mtp_googlemap.Name = "mtp_googlemap"
        Me.mtp_googlemap.ShowFocusRectangle = DevExpress.Utils.DefaultBoolean.[True]
        Me.mtp_googlemap.Size = New System.Drawing.Size(499, 32)
        Me.mtp_googlemap.TabIndex = 42
        Me.mtp_googlemap.Text = "Remove FRP Open Google Map"
        '
        'mtp_samsungstore
        '
        Me.mtp_samsungstore.AllowFocus = False
        Me.mtp_samsungstore.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.mtp_samsungstore.ImageOptions.Image = Global.AH_Tools.My.Resources.Resources.google
        Me.mtp_samsungstore.ImageOptions.ImageToTextAlignment = DevExpress.XtraEditors.ImageAlignToText.LeftCenter
        Me.mtp_samsungstore.Location = New System.Drawing.Point(12, 299)
        Me.mtp_samsungstore.Name = "mtp_samsungstore"
        Me.mtp_samsungstore.ShowFocusRectangle = DevExpress.Utils.DefaultBoolean.[True]
        Me.mtp_samsungstore.Size = New System.Drawing.Size(499, 32)
        Me.mtp_samsungstore.TabIndex = 41
        Me.mtp_samsungstore.Text = "Remove FRP Open Samsung Store"
        '
        'mtp_youtube
        '
        Me.mtp_youtube.AllowFocus = False
        Me.mtp_youtube.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.mtp_youtube.ImageOptions.Image = Global.AH_Tools.My.Resources.Resources.google
        Me.mtp_youtube.ImageOptions.ImageToTextAlignment = DevExpress.XtraEditors.ImageAlignToText.LeftCenter
        Me.mtp_youtube.Location = New System.Drawing.Point(12, 264)
        Me.mtp_youtube.Name = "mtp_youtube"
        Me.mtp_youtube.ShowFocusRectangle = DevExpress.Utils.DefaultBoolean.[True]
        Me.mtp_youtube.Size = New System.Drawing.Size(499, 32)
        Me.mtp_youtube.TabIndex = 40
        Me.mtp_youtube.Text = "Remove FRP Open Youtube"
        '
        'mtp_frp23
        '
        Me.mtp_frp23.AllowFocus = False
        Me.mtp_frp23.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.mtp_frp23.ImageOptions.Image = Global.AH_Tools.My.Resources.Resources.google
        Me.mtp_frp23.ImageOptions.ImageToTextAlignment = DevExpress.XtraEditors.ImageAlignToText.LeftCenter
        Me.mtp_frp23.Location = New System.Drawing.Point(12, 117)
        Me.mtp_frp23.Name = "mtp_frp23"
        Me.mtp_frp23.ShowFocusRectangle = DevExpress.Utils.DefaultBoolean.[True]
        Me.mtp_frp23.Size = New System.Drawing.Size(499, 32)
        Me.mtp_frp23.TabIndex = 39
        Me.mtp_frp23.Text = "Reset FRP 2023"
        '
        'mtp_andro16
        '
        Me.mtp_andro16.AllowFocus = False
        Me.mtp_andro16.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.mtp_andro16.ImageOptions.Image = Global.AH_Tools.My.Resources.Resources.google
        Me.mtp_andro16.ImageOptions.ImageToTextAlignment = DevExpress.XtraEditors.ImageAlignToText.LeftCenter
        Me.mtp_andro16.Location = New System.Drawing.Point(12, 155)
        Me.mtp_andro16.Name = "mtp_andro16"
        Me.mtp_andro16.ShowFocusRectangle = DevExpress.Utils.DefaultBoolean.[True]
        Me.mtp_andro16.Size = New System.Drawing.Size(499, 32)
        Me.mtp_andro16.TabIndex = 38
        Me.mtp_andro16.Text = "Reset FRP Android 16"
        '
        'mtp_info
        '
        Me.mtp_info.AllowFocus = False
        Me.mtp_info.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.mtp_info.ImageOptions.Image = Global.AH_Tools.My.Resources.Resources.information
        Me.mtp_info.ImageOptions.ImageToTextAlignment = DevExpress.XtraEditors.ImageAlignToText.LeftCenter
        Me.mtp_info.Location = New System.Drawing.Point(12, 12)
        Me.mtp_info.Name = "mtp_info"
        Me.mtp_info.ShowFocusRectangle = DevExpress.Utils.DefaultBoolean.[True]
        Me.mtp_info.Size = New System.Drawing.Size(499, 32)
        Me.mtp_info.TabIndex = 37
        Me.mtp_info.Text = "Read Info"
        '
        'mtp_enableadb
        '
        Me.mtp_enableadb.AllowFocus = False
        Me.mtp_enableadb.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.mtp_enableadb.ImageOptions.Image = Global.AH_Tools.My.Resources.Resources.close
        Me.mtp_enableadb.ImageOptions.ImageToTextAlignment = DevExpress.XtraEditors.ImageAlignToText.LeftCenter
        Me.mtp_enableadb.Location = New System.Drawing.Point(12, 194)
        Me.mtp_enableadb.Name = "mtp_enableadb"
        Me.mtp_enableadb.ShowFocusRectangle = DevExpress.Utils.DefaultBoolean.[True]
        Me.mtp_enableadb.Size = New System.Drawing.Size(499, 32)
        Me.mtp_enableadb.TabIndex = 36
        Me.mtp_enableadb.Text = "Enable ADB"
        '
        'mtp_frp
        '
        Me.mtp_frp.AllowFocus = False
        Me.mtp_frp.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.mtp_frp.ImageOptions.Image = Global.AH_Tools.My.Resources.Resources.google
        Me.mtp_frp.ImageOptions.ImageToTextAlignment = DevExpress.XtraEditors.ImageAlignToText.LeftCenter
        Me.mtp_frp.Location = New System.Drawing.Point(12, 82)
        Me.mtp_frp.Name = "mtp_frp"
        Me.mtp_frp.ShowFocusRectangle = DevExpress.Utils.DefaultBoolean.[True]
        Me.mtp_frp.Size = New System.Drawing.Size(499, 32)
        Me.mtp_frp.TabIndex = 35
        Me.mtp_frp.Text = "Reset FRP"
        '
        'mtp_reboot
        '
        Me.mtp_reboot.AllowFocus = False
        Me.mtp_reboot.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.mtp_reboot.ImageOptions.Image = Global.AH_Tools.My.Resources.Resources.reload
        Me.mtp_reboot.ImageOptions.ImageToTextAlignment = DevExpress.XtraEditors.ImageAlignToText.LeftCenter
        Me.mtp_reboot.Location = New System.Drawing.Point(12, 229)
        Me.mtp_reboot.Name = "mtp_reboot"
        Me.mtp_reboot.ShowFocusRectangle = DevExpress.Utils.DefaultBoolean.[True]
        Me.mtp_reboot.Size = New System.Drawing.Size(499, 32)
        Me.mtp_reboot.TabIndex = 34
        Me.mtp_reboot.Text = "Reboot To Download"
        '
        'mtp_format
        '
        Me.mtp_format.AllowFocus = False
        Me.mtp_format.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.mtp_format.ImageOptions.Image = Global.AH_Tools.My.Resources.Resources.clear_format
        Me.mtp_format.ImageOptions.ImageToTextAlignment = DevExpress.XtraEditors.ImageAlignToText.LeftCenter
        Me.mtp_format.Location = New System.Drawing.Point(12, 47)
        Me.mtp_format.Name = "mtp_format"
        Me.mtp_format.ShowFocusRectangle = DevExpress.Utils.DefaultBoolean.[True]
        Me.mtp_format.Size = New System.Drawing.Size(499, 32)
        Me.mtp_format.TabIndex = 33
        Me.mtp_format.Text = "Factory Reset"
        '
        'XtraTabPage3
        '
        Me.XtraTabPage3.Controls.Add(Me.ADB_Control)
        Me.XtraTabPage3.Name = "XtraTabPage3"
        Me.XtraTabPage3.Size = New System.Drawing.Size(524, 554)
        Me.XtraTabPage3.Text = "ADB Mode"
        '
        'ADB_Control
        '
        Me.ADB_Control.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.ADB_Control.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder
        Me.ADB_Control.Location = New System.Drawing.Point(12, 11)
        Me.ADB_Control.Name = "ADB_Control"
        Me.ADB_Control.Size = New System.Drawing.Size(497, 496)
        Me.ADB_Control.TabIndex = 2
        '
        'MTP_Woker
        '
        Me.MTP_Woker.WorkerReportsProgress = True
        Me.MTP_Woker.WorkerSupportsCancellation = True
        '
        'Form_Samsung
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.Controls.Add(Me.PanelControl1)
        Me.Name = "Form_Samsung"
        Me.Size = New System.Drawing.Size(1022, 587)
        CType(Me.PanelControl1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.PanelControl1.ResumeLayout(False)
        CType(Me.PanelControl3, System.ComponentModel.ISupportInitialize).EndInit()
        Me.PanelControl3.ResumeLayout(False)
        CType(Me.GroupControl2, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GroupControl2.ResumeLayout(False)
        Me.GroupControl2.PerformLayout()
        CType(Me.ComboDeviceUsb.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.PanelControl4, System.ComponentModel.ISupportInitialize).EndInit()
        Me.PanelControl4.ResumeLayout(False)
        CType(Me.ProgressBarControl1.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.PanelText, System.ComponentModel.ISupportInitialize).EndInit()
        Me.PanelText.ResumeLayout(False)
        CType(Me.PanelControl2, System.ComponentModel.ISupportInitialize).EndInit()
        Me.PanelControl2.ResumeLayout(False)
        CType(Me.XtraTabControl1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.XtraTabControl1.ResumeLayout(False)
        Me.XtraTabPage1.ResumeLayout(False)
        CType(Me.Pnl_odin, System.ComponentModel.ISupportInitialize).EndInit()
        Me.XtraTabPage2.ResumeLayout(False)
        Me.XtraTabPage3.ResumeLayout(False)
        CType(Me.ADB_Control, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents PanelControl1 As DevExpress.XtraEditors.PanelControl
    Friend WithEvents PanelControl3 As DevExpress.XtraEditors.PanelControl
    Friend WithEvents PanelControl4 As DevExpress.XtraEditors.PanelControl
    Friend WithEvents ProgressBarControl1 As DevExpress.XtraEditors.ProgressBarControl
    Friend WithEvents Btn_stop As DevExpress.XtraEditors.SimpleButton
    Private WithEvents PanelText As DevExpress.XtraEditors.PanelControl
    Public WithEvents RichTextBox1 As RichTextBox
    Friend WithEvents PanelControl2 As DevExpress.XtraEditors.PanelControl
    Friend WithEvents XtraTabControl1 As DevExpress.XtraTab.XtraTabControl
    Friend WithEvents XtraTabPage1 As DevExpress.XtraTab.XtraTabPage
    Friend WithEvents XtraTabPage2 As DevExpress.XtraTab.XtraTabPage
    Friend WithEvents XtraTabPage3 As DevExpress.XtraTab.XtraTabPage
    Friend WithEvents GroupControl2 As DevExpress.XtraEditors.GroupControl
    Friend WithEvents LabelControl5 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents ComboDeviceUsb As DevExpress.XtraEditors.ComboBoxEdit
    Friend WithEvents Pnl_odin As DevExpress.XtraEditors.PanelControl
    Friend WithEvents ADB_Control As DevExpress.XtraEditors.PanelControl
    Friend WithEvents MTP_Woker As System.ComponentModel.BackgroundWorker
    Friend WithEvents mtp_googlemap As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents mtp_samsungstore As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents mtp_youtube As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents mtp_frp23 As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents mtp_andro16 As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents mtp_info As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents mtp_enableadb As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents mtp_frp As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents mtp_reboot As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents mtp_format As DevExpress.XtraEditors.SimpleButton
End Class
