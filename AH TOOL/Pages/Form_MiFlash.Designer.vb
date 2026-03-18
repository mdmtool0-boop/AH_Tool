<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form_MiFlash
    Inherits System.Windows.Forms.UserControl

    'UserControl overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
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
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Form_MiFlash))
        Dim DataGridViewCellStyle1 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle2 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle8 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle9 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle10 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle3 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle4 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle5 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle6 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle7 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Me.Pnl_MI = New DevExpress.XtraEditors.PanelControl()
        Me.ChecxReboot = New DevExpress.XtraEditors.CheckEdit()
        Me.LabelControl3 = New DevExpress.XtraEditors.LabelControl()
        Me.Button3 = New System.Windows.Forms.Button()
        Me.Txt_Fastboot = New DevExpress.XtraEditors.TextEdit()
        Me.CheckEdit2 = New DevExpress.XtraEditors.CheckEdit()
        Me.Disableverity = New DevExpress.XtraEditors.CheckEdit()
        Me.Ck_Readinfo = New DevExpress.XtraEditors.CheckEdit()
        Me.SimpleButton1 = New DevExpress.XtraEditors.SimpleButton()
        Me.PanelControl5 = New DevExpress.XtraEditors.PanelControl()
        Me.VScrollBarDataview = New DevExpress.XtraEditors.VScrollBar()
        Me.CkboxPartition = New System.Windows.Forms.CheckBox()
        Me.DataGridViewFastboot = New System.Windows.Forms.DataGridView()
        Me.MiFlash = New System.ComponentModel.BackgroundWorker()
        Me.dataGridViewCheckBoxColumn2 = New System.Windows.Forms.DataGridViewCheckBoxColumn()
        Me.dataGridViewTextBoxColumn1 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.dataGridViewTextBoxColumn7 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.dataGridViewTextBoxColumn11 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.dataGridViewTextBoxColumn14 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Location = New System.Windows.Forms.DataGridViewTextBoxColumn()
        CType(Me.Pnl_MI, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Pnl_MI.SuspendLayout()
        CType(Me.ChecxReboot.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Txt_Fastboot.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.CheckEdit2.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Disableverity.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Ck_Readinfo.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.PanelControl5, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.PanelControl5.SuspendLayout()
        CType(Me.DataGridViewFastboot, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'Pnl_MI
        '
        Me.Pnl_MI.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder
        Me.Pnl_MI.Controls.Add(Me.ChecxReboot)
        Me.Pnl_MI.Controls.Add(Me.LabelControl3)
        Me.Pnl_MI.Controls.Add(Me.Button3)
        Me.Pnl_MI.Controls.Add(Me.Txt_Fastboot)
        Me.Pnl_MI.Controls.Add(Me.CheckEdit2)
        Me.Pnl_MI.Controls.Add(Me.Disableverity)
        Me.Pnl_MI.Controls.Add(Me.Ck_Readinfo)
        Me.Pnl_MI.Controls.Add(Me.SimpleButton1)
        Me.Pnl_MI.Controls.Add(Me.PanelControl5)
        Me.Pnl_MI.Dock = System.Windows.Forms.DockStyle.Fill
        Me.Pnl_MI.Location = New System.Drawing.Point(0, 0)
        Me.Pnl_MI.Name = "Pnl_MI"
        Me.Pnl_MI.Size = New System.Drawing.Size(538, 560)
        Me.Pnl_MI.TabIndex = 2
        '
        'ChecxReboot
        '
        Me.ChecxReboot.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.ChecxReboot.EditValue = True
        Me.ChecxReboot.Location = New System.Drawing.Point(315, 455)
        Me.ChecxReboot.Name = "ChecxReboot"
        Me.ChecxReboot.Properties.AllowFocused = False
        Me.ChecxReboot.Properties.Caption = "Reboot After Flash"
        Me.ChecxReboot.Size = New System.Drawing.Size(113, 19)
        Me.ChecxReboot.TabIndex = 293
        '
        'LabelControl3
        '
        Me.LabelControl3.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.LabelControl3.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelControl3.Appearance.Options.UseFont = True
        Me.LabelControl3.Location = New System.Drawing.Point(18, 486)
        Me.LabelControl3.Name = "LabelControl3"
        Me.LabelControl3.Size = New System.Drawing.Size(51, 13)
        Me.LabelControl3.TabIndex = 292
        Me.LabelControl3.Text = "Flash File"
        '
        'Button3
        '
        Me.Button3.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Button3.BackColor = System.Drawing.Color.FromArgb(CType(CType(37, Byte), Integer), CType(CType(37, Byte), Integer), CType(CType(38, Byte), Integer))
        Me.Button3.FlatAppearance.BorderSize = 0
        Me.Button3.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.Button3.ForeColor = System.Drawing.Color.FromArgb(CType(CType(37, Byte), Integer), CType(CType(37, Byte), Integer), CType(CType(38, Byte), Integer))
        Me.Button3.Image = CType(resources.GetObject("Button3.Image"), System.Drawing.Image)
        Me.Button3.Location = New System.Drawing.Point(504, 484)
        Me.Button3.Name = "Button3"
        Me.Button3.Size = New System.Drawing.Size(19, 16)
        Me.Button3.TabIndex = 291
        Me.Button3.UseVisualStyleBackColor = False
        '
        'Txt_Fastboot
        '
        Me.Txt_Fastboot.Anchor = CType(((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Txt_Fastboot.Location = New System.Drawing.Point(73, 480)
        Me.Txt_Fastboot.Name = "Txt_Fastboot"
        Me.Txt_Fastboot.Properties.AllowFocused = False
        Me.Txt_Fastboot.Properties.AutoHeight = False
        Me.Txt_Fastboot.Size = New System.Drawing.Size(455, 26)
        Me.Txt_Fastboot.TabIndex = 290
        '
        'CheckEdit2
        '
        Me.CheckEdit2.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.CheckEdit2.Location = New System.Drawing.Point(213, 455)
        Me.CheckEdit2.Name = "CheckEdit2"
        Me.CheckEdit2.Properties.AllowFocused = False
        Me.CheckEdit2.Properties.Caption = "Remove Micloud"
        Me.CheckEdit2.Size = New System.Drawing.Size(113, 19)
        Me.CheckEdit2.TabIndex = 289
        '
        'Disableverity
        '
        Me.Disableverity.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.Disableverity.Location = New System.Drawing.Point(103, 455)
        Me.Disableverity.Name = "Disableverity"
        Me.Disableverity.Properties.AllowFocused = False
        Me.Disableverity.Properties.Caption = "Disable DM-Verity"
        Me.Disableverity.Size = New System.Drawing.Size(113, 19)
        Me.Disableverity.TabIndex = 288
        '
        'Ck_Readinfo
        '
        Me.Ck_Readinfo.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.Ck_Readinfo.EditValue = True
        Me.Ck_Readinfo.Location = New System.Drawing.Point(10, 455)
        Me.Ck_Readinfo.Name = "Ck_Readinfo"
        Me.Ck_Readinfo.Properties.AllowFocused = False
        Me.Ck_Readinfo.Properties.Caption = "Auto Separse"
        Me.Ck_Readinfo.Size = New System.Drawing.Size(113, 19)
        Me.Ck_Readinfo.TabIndex = 287
        '
        'SimpleButton1
        '
        Me.SimpleButton1.AllowFocus = False
        Me.SimpleButton1.Anchor = CType(((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.SimpleButton1.ImageOptions.Image = Global.AH_Tools.My.Resources.Resources.flash
        Me.SimpleButton1.ImageOptions.ImageToTextAlignment = DevExpress.XtraEditors.ImageAlignToText.LeftCenter
        Me.SimpleButton1.Location = New System.Drawing.Point(8, 513)
        Me.SimpleButton1.Name = "SimpleButton1"
        Me.SimpleButton1.ShowFocusRectangle = DevExpress.Utils.DefaultBoolean.[True]
        Me.SimpleButton1.Size = New System.Drawing.Size(520, 34)
        Me.SimpleButton1.TabIndex = 286
        Me.SimpleButton1.Text = "Flash"
        '
        'PanelControl5
        '
        Me.PanelControl5.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.PanelControl5.Controls.Add(Me.VScrollBarDataview)
        Me.PanelControl5.Controls.Add(Me.CkboxPartition)
        Me.PanelControl5.Controls.Add(Me.DataGridViewFastboot)
        Me.PanelControl5.Location = New System.Drawing.Point(8, 9)
        Me.PanelControl5.Name = "PanelControl5"
        Me.PanelControl5.Size = New System.Drawing.Size(522, 442)
        Me.PanelControl5.TabIndex = 285
        '
        'VScrollBarDataview
        '
        Me.VScrollBarDataview.Dock = System.Windows.Forms.DockStyle.Right
        Me.VScrollBarDataview.LargeChange = 100
        Me.VScrollBarDataview.Location = New System.Drawing.Point(503, 2)
        Me.VScrollBarDataview.LookAndFeel.SkinName = "Visual Studio 2013 Dark"
        Me.VScrollBarDataview.LookAndFeel.UseDefaultLookAndFeel = False
        Me.VScrollBarDataview.Name = "VScrollBarDataview"
        Me.VScrollBarDataview.Size = New System.Drawing.Size(17, 438)
        Me.VScrollBarDataview.TabIndex = 49
        Me.VScrollBarDataview.Visible = False
        '
        'CkboxPartition
        '
        Me.CkboxPartition.AutoSize = True
        Me.CkboxPartition.BackColor = System.Drawing.Color.FromArgb(CType(CType(37, Byte), Integer), CType(CType(37, Byte), Integer), CType(CType(38, Byte), Integer))
        Me.CkboxPartition.ForeColor = System.Drawing.Color.Silver
        Me.CkboxPartition.Location = New System.Drawing.Point(11, 5)
        Me.CkboxPartition.Name = "CkboxPartition"
        Me.CkboxPartition.Size = New System.Drawing.Size(15, 14)
        Me.CkboxPartition.TabIndex = 283
        Me.CkboxPartition.UseVisualStyleBackColor = False
        '
        'DataGridViewFastboot
        '
        Me.DataGridViewFastboot.AllowUserToAddRows = False
        Me.DataGridViewFastboot.AllowUserToDeleteRows = False
        Me.DataGridViewFastboot.AllowUserToResizeColumns = False
        Me.DataGridViewFastboot.AllowUserToResizeRows = False
        DataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(CType(CType(37, Byte), Integer), CType(CType(37, Byte), Integer), CType(CType(38, Byte), Integer))
        DataGridViewCellStyle1.SelectionBackColor = System.Drawing.Color.FromArgb(CType(CType(37, Byte), Integer), CType(CType(37, Byte), Integer), CType(CType(38, Byte), Integer))
        Me.DataGridViewFastboot.AlternatingRowsDefaultCellStyle = DataGridViewCellStyle1
        Me.DataGridViewFastboot.BackgroundColor = System.Drawing.Color.FromArgb(CType(CType(37, Byte), Integer), CType(CType(37, Byte), Integer), CType(CType(38, Byte), Integer))
        Me.DataGridViewFastboot.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.DataGridViewFastboot.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.[Single]
        DataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter
        DataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(CType(CType(37, Byte), Integer), CType(CType(37, Byte), Integer), CType(CType(38, Byte), Integer))
        DataGridViewCellStyle2.Font = New System.Drawing.Font("Tahoma", 8.25!)
        DataGridViewCellStyle2.ForeColor = System.Drawing.Color.White
        DataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.FromArgb(CType(CType(37, Byte), Integer), CType(CType(37, Byte), Integer), CType(CType(38, Byte), Integer))
        DataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.DataGridViewFastboot.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle2
        Me.DataGridViewFastboot.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.DataGridViewFastboot.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.dataGridViewCheckBoxColumn2, Me.dataGridViewTextBoxColumn1, Me.dataGridViewTextBoxColumn7, Me.dataGridViewTextBoxColumn11, Me.dataGridViewTextBoxColumn14, Me.Location})
        DataGridViewCellStyle8.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle8.BackColor = System.Drawing.Color.FromArgb(CType(CType(37, Byte), Integer), CType(CType(37, Byte), Integer), CType(CType(38, Byte), Integer))
        DataGridViewCellStyle8.Font = New System.Drawing.Font("Tahoma", 8.25!)
        DataGridViewCellStyle8.ForeColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(240, Byte), Integer), CType(CType(240, Byte), Integer))
        DataGridViewCellStyle8.SelectionBackColor = System.Drawing.Color.FromArgb(CType(CType(37, Byte), Integer), CType(CType(37, Byte), Integer), CType(CType(38, Byte), Integer))
        DataGridViewCellStyle8.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle8.WrapMode = System.Windows.Forms.DataGridViewTriState.[False]
        Me.DataGridViewFastboot.DefaultCellStyle = DataGridViewCellStyle8
        Me.DataGridViewFastboot.Dock = System.Windows.Forms.DockStyle.Fill
        Me.DataGridViewFastboot.EnableHeadersVisualStyles = False
        Me.DataGridViewFastboot.GridColor = System.Drawing.Color.FromArgb(CType(CType(37, Byte), Integer), CType(CType(37, Byte), Integer), CType(CType(38, Byte), Integer))
        Me.DataGridViewFastboot.Location = New System.Drawing.Point(2, 2)
        Me.DataGridViewFastboot.Name = "DataGridViewFastboot"
        Me.DataGridViewFastboot.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.[Single]
        DataGridViewCellStyle9.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle9.BackColor = System.Drawing.Color.FromArgb(CType(CType(37, Byte), Integer), CType(CType(37, Byte), Integer), CType(CType(38, Byte), Integer))
        DataGridViewCellStyle9.Font = New System.Drawing.Font("Tahoma", 8.25!)
        DataGridViewCellStyle9.ForeColor = System.Drawing.Color.White
        DataGridViewCellStyle9.SelectionBackColor = System.Drawing.Color.FromArgb(CType(CType(37, Byte), Integer), CType(CType(37, Byte), Integer), CType(CType(38, Byte), Integer))
        DataGridViewCellStyle9.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle9.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.DataGridViewFastboot.RowHeadersDefaultCellStyle = DataGridViewCellStyle9
        Me.DataGridViewFastboot.RowHeadersVisible = False
        DataGridViewCellStyle10.BackColor = System.Drawing.Color.FromArgb(CType(CType(37, Byte), Integer), CType(CType(37, Byte), Integer), CType(CType(38, Byte), Integer))
        DataGridViewCellStyle10.SelectionBackColor = System.Drawing.Color.FromArgb(CType(CType(37, Byte), Integer), CType(CType(37, Byte), Integer), CType(CType(38, Byte), Integer))
        Me.DataGridViewFastboot.RowsDefaultCellStyle = DataGridViewCellStyle10
        Me.DataGridViewFastboot.ScrollBars = System.Windows.Forms.ScrollBars.Horizontal
        Me.DataGridViewFastboot.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.DataGridViewFastboot.Size = New System.Drawing.Size(518, 438)
        Me.DataGridViewFastboot.TabIndex = 166
        '
        'MiFlash
        '
        Me.MiFlash.WorkerReportsProgress = True
        Me.MiFlash.WorkerSupportsCancellation = True
        '
        'dataGridViewCheckBoxColumn2
        '
        DataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter
        DataGridViewCellStyle3.BackColor = System.Drawing.Color.FromArgb(CType(CType(37, Byte), Integer), CType(CType(37, Byte), Integer), CType(CType(38, Byte), Integer))
        DataGridViewCellStyle3.Font = New System.Drawing.Font("Microsoft Sans Serif", 7.8!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle3.ForeColor = System.Drawing.Color.White
        DataGridViewCellStyle3.NullValue = False
        DataGridViewCellStyle3.SelectionBackColor = System.Drawing.Color.FromArgb(CType(CType(37, Byte), Integer), CType(CType(37, Byte), Integer), CType(CType(38, Byte), Integer))
        DataGridViewCellStyle3.SelectionForeColor = System.Drawing.Color.White
        Me.dataGridViewCheckBoxColumn2.DefaultCellStyle = DataGridViewCellStyle3
        Me.dataGridViewCheckBoxColumn2.HeaderText = " "
        Me.dataGridViewCheckBoxColumn2.Name = "dataGridViewCheckBoxColumn2"
        Me.dataGridViewCheckBoxColumn2.Resizable = System.Windows.Forms.DataGridViewTriState.[False]
        Me.dataGridViewCheckBoxColumn2.Width = 30
        '
        'dataGridViewTextBoxColumn1
        '
        DataGridViewCellStyle4.BackColor = System.Drawing.Color.FromArgb(CType(CType(37, Byte), Integer), CType(CType(37, Byte), Integer), CType(CType(38, Byte), Integer))
        DataGridViewCellStyle4.Font = New System.Drawing.Font("Consolas", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle4.ForeColor = System.Drawing.Color.LightSteelBlue
        DataGridViewCellStyle4.SelectionBackColor = System.Drawing.Color.FromArgb(CType(CType(37, Byte), Integer), CType(CType(37, Byte), Integer), CType(CType(38, Byte), Integer))
        DataGridViewCellStyle4.SelectionForeColor = System.Drawing.Color.White
        Me.dataGridViewTextBoxColumn1.DefaultCellStyle = DataGridViewCellStyle4
        Me.dataGridViewTextBoxColumn1.HeaderText = "Partition"
        Me.dataGridViewTextBoxColumn1.Name = "dataGridViewTextBoxColumn1"
        Me.dataGridViewTextBoxColumn1.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable
        '
        'dataGridViewTextBoxColumn7
        '
        DataGridViewCellStyle5.BackColor = System.Drawing.Color.FromArgb(CType(CType(37, Byte), Integer), CType(CType(37, Byte), Integer), CType(CType(38, Byte), Integer))
        DataGridViewCellStyle5.Font = New System.Drawing.Font("Consolas", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle5.ForeColor = System.Drawing.Color.LightGreen
        DataGridViewCellStyle5.SelectionBackColor = System.Drawing.Color.FromArgb(CType(CType(37, Byte), Integer), CType(CType(37, Byte), Integer), CType(CType(38, Byte), Integer))
        DataGridViewCellStyle5.SelectionForeColor = System.Drawing.Color.White
        Me.dataGridViewTextBoxColumn7.DefaultCellStyle = DataGridViewCellStyle5
        Me.dataGridViewTextBoxColumn7.HeaderText = "Filename"
        Me.dataGridViewTextBoxColumn7.Name = "dataGridViewTextBoxColumn7"
        Me.dataGridViewTextBoxColumn7.ReadOnly = True
        Me.dataGridViewTextBoxColumn7.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable
        '
        'dataGridViewTextBoxColumn11
        '
        DataGridViewCellStyle6.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight
        DataGridViewCellStyle6.BackColor = System.Drawing.Color.FromArgb(CType(CType(37, Byte), Integer), CType(CType(37, Byte), Integer), CType(CType(38, Byte), Integer))
        DataGridViewCellStyle6.Font = New System.Drawing.Font("Consolas", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle6.ForeColor = System.Drawing.Color.White
        DataGridViewCellStyle6.SelectionBackColor = System.Drawing.Color.FromArgb(CType(CType(37, Byte), Integer), CType(CType(37, Byte), Integer), CType(CType(38, Byte), Integer))
        DataGridViewCellStyle6.SelectionForeColor = System.Drawing.Color.White
        Me.dataGridViewTextBoxColumn11.DefaultCellStyle = DataGridViewCellStyle6
        Me.dataGridViewTextBoxColumn11.HeaderText = "Size"
        Me.dataGridViewTextBoxColumn11.Name = "dataGridViewTextBoxColumn11"
        Me.dataGridViewTextBoxColumn11.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable
        Me.dataGridViewTextBoxColumn11.Width = 70
        '
        'dataGridViewTextBoxColumn14
        '
        Me.dataGridViewTextBoxColumn14.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill
        DataGridViewCellStyle7.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight
        DataGridViewCellStyle7.BackColor = System.Drawing.Color.FromArgb(CType(CType(37, Byte), Integer), CType(CType(37, Byte), Integer), CType(CType(38, Byte), Integer))
        DataGridViewCellStyle7.ForeColor = System.Drawing.Color.White
        DataGridViewCellStyle7.SelectionBackColor = System.Drawing.Color.FromArgb(CType(CType(37, Byte), Integer), CType(CType(37, Byte), Integer), CType(CType(38, Byte), Integer))
        DataGridViewCellStyle7.SelectionForeColor = System.Drawing.Color.White
        Me.dataGridViewTextBoxColumn14.DefaultCellStyle = DataGridViewCellStyle7
        Me.dataGridViewTextBoxColumn14.HeaderText = "Command"
        Me.dataGridViewTextBoxColumn14.Name = "dataGridViewTextBoxColumn14"
        '
        'Location
        '
        Me.Location.HeaderText = "Location"
        Me.Location.Name = "Location"
        Me.Location.Visible = False
        '
        'Form_MiFlash
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.FromArgb(CType(CType(45, Byte), Integer), CType(CType(45, Byte), Integer), CType(CType(48, Byte), Integer))
        Me.Controls.Add(Me.Pnl_MI)
        Me.ForeColor = System.Drawing.Color.White
        Me.Name = "Form_MiFlash"
        Me.Size = New System.Drawing.Size(538, 560)
        CType(Me.Pnl_MI, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Pnl_MI.ResumeLayout(False)
        Me.Pnl_MI.PerformLayout()
        CType(Me.ChecxReboot.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Txt_Fastboot.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.CheckEdit2.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Disableverity.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Ck_Readinfo.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.PanelControl5, System.ComponentModel.ISupportInitialize).EndInit()
        Me.PanelControl5.ResumeLayout(False)
        Me.PanelControl5.PerformLayout()
        CType(Me.DataGridViewFastboot, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents Pnl_MI As DevExpress.XtraEditors.PanelControl
    Friend WithEvents PanelControl5 As DevExpress.XtraEditors.PanelControl
    Private WithEvents VScrollBarDataview As DevExpress.XtraEditors.VScrollBar
    Friend WithEvents CkboxPartition As CheckBox
    Public WithEvents DataGridViewFastboot As DataGridView
    Friend WithEvents SimpleButton1 As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents CheckEdit2 As DevExpress.XtraEditors.CheckEdit
    Friend WithEvents Disableverity As DevExpress.XtraEditors.CheckEdit
    Friend WithEvents Ck_Readinfo As DevExpress.XtraEditors.CheckEdit
    Friend WithEvents LabelControl3 As DevExpress.XtraEditors.LabelControl
    Private WithEvents Button3 As Button
    Friend WithEvents Txt_Fastboot As DevExpress.XtraEditors.TextEdit
    Friend WithEvents MiFlash As System.ComponentModel.BackgroundWorker
    Friend WithEvents ChecxReboot As DevExpress.XtraEditors.CheckEdit
    Friend WithEvents dataGridViewCheckBoxColumn2 As DataGridViewCheckBoxColumn
    Friend WithEvents dataGridViewTextBoxColumn1 As DataGridViewTextBoxColumn
    Friend WithEvents dataGridViewTextBoxColumn7 As DataGridViewTextBoxColumn
    Friend WithEvents dataGridViewTextBoxColumn11 As DataGridViewTextBoxColumn
    Friend WithEvents dataGridViewTextBoxColumn14 As DataGridViewTextBoxColumn
    Friend WithEvents Location As DataGridViewTextBoxColumn
End Class
