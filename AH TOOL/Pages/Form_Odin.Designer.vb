<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Form_Odin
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Form_Odin))
        Me.Pnl_odin = New DevExpress.XtraEditors.PanelControl()
        Me.XtraTabControl1 = New DevExpress.XtraTab.XtraTabControl()
        Me.XtraTabPage1 = New DevExpress.XtraTab.XtraTabPage()
        Me.Odin_Control = New DevExpress.XtraEditors.PanelControl()
        Me.XtraTabPage2 = New DevExpress.XtraTab.XtraTabPage()
        Me.cbFlashCSC = New DevExpress.XtraEditors.CheckEdit()
        Me.cbFlashCP = New DevExpress.XtraEditors.CheckEdit()
        Me.cbFlashAP = New DevExpress.XtraEditors.CheckEdit()
        Me.cbFlashBL = New DevExpress.XtraEditors.CheckEdit()
        Me.cbFlashNANDErase = New DevExpress.XtraEditors.CheckEdit()
        Me.Ck_Reboot = New DevExpress.XtraEditors.CheckEdit()
        Me.cbFlashMd5 = New DevExpress.XtraEditors.CheckEdit()
        Me.Button3 = New System.Windows.Forms.Button()
        Me.Btn_job_Flash = New DevExpress.XtraEditors.SimpleButton()
        Me.Button4 = New System.Windows.Forms.Button()
        Me.Button1 = New System.Windows.Forms.Button()
        Me.TxtFlashCSC = New DevExpress.XtraEditors.TextEdit()
        Me.TxtFlashBL = New DevExpress.XtraEditors.TextEdit()
        Me.Button2 = New System.Windows.Forms.Button()
        Me.TxtFlashCP = New DevExpress.XtraEditors.TextEdit()
        Me.TxtFlashAP = New DevExpress.XtraEditors.TextEdit()
        Me.Odin_Woker = New System.ComponentModel.BackgroundWorker()
        CType(Me.Pnl_odin, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Pnl_odin.SuspendLayout()
        CType(Me.XtraTabControl1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.XtraTabControl1.SuspendLayout()
        Me.XtraTabPage1.SuspendLayout()
        CType(Me.Odin_Control, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.XtraTabPage2.SuspendLayout()
        CType(Me.cbFlashCSC.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.cbFlashCP.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.cbFlashAP.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.cbFlashBL.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.cbFlashNANDErase.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Ck_Reboot.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.cbFlashMd5.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TxtFlashCSC.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TxtFlashBL.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TxtFlashCP.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TxtFlashAP.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'Pnl_odin
        '
        Me.Pnl_odin.Appearance.BackColor = System.Drawing.Color.FromArgb(CType(CType(45, Byte), Integer), CType(CType(45, Byte), Integer), CType(CType(48, Byte), Integer))
        Me.Pnl_odin.Appearance.Options.UseBackColor = True
        Me.Pnl_odin.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder
        Me.Pnl_odin.Controls.Add(Me.XtraTabControl1)
        Me.Pnl_odin.Dock = System.Windows.Forms.DockStyle.Fill
        Me.Pnl_odin.Location = New System.Drawing.Point(0, 0)
        Me.Pnl_odin.Name = "Pnl_odin"
        Me.Pnl_odin.Size = New System.Drawing.Size(538, 407)
        Me.Pnl_odin.TabIndex = 1
        '
        'XtraTabControl1
        '
        Me.XtraTabControl1.AppearancePage.HeaderActive.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.XtraTabControl1.AppearancePage.HeaderActive.Options.UseFont = True
        Me.XtraTabControl1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.XtraTabControl1.Location = New System.Drawing.Point(0, 0)
        Me.XtraTabControl1.Name = "XtraTabControl1"
        Me.XtraTabControl1.SelectedTabPage = Me.XtraTabPage1
        Me.XtraTabControl1.Size = New System.Drawing.Size(538, 407)
        Me.XtraTabControl1.TabIndex = 207
        Me.XtraTabControl1.TabPages.AddRange(New DevExpress.XtraTab.XtraTabPage() {Me.XtraTabPage1, Me.XtraTabPage2})
        '
        'XtraTabPage1
        '
        Me.XtraTabPage1.Controls.Add(Me.Odin_Control)
        Me.XtraTabPage1.Name = "XtraTabPage1"
        Me.XtraTabPage1.Size = New System.Drawing.Size(536, 380)
        Me.XtraTabPage1.Text = "Odin Advanced"
        '
        'Odin_Control
        '
        Me.Odin_Control.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Odin_Control.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder
        Me.Odin_Control.Location = New System.Drawing.Point(11, 7)
        Me.Odin_Control.Name = "Odin_Control"
        Me.Odin_Control.Size = New System.Drawing.Size(515, 344)
        Me.Odin_Control.TabIndex = 2
        '
        'XtraTabPage2
        '
        Me.XtraTabPage2.Controls.Add(Me.cbFlashCSC)
        Me.XtraTabPage2.Controls.Add(Me.cbFlashCP)
        Me.XtraTabPage2.Controls.Add(Me.cbFlashAP)
        Me.XtraTabPage2.Controls.Add(Me.cbFlashBL)
        Me.XtraTabPage2.Controls.Add(Me.cbFlashNANDErase)
        Me.XtraTabPage2.Controls.Add(Me.Ck_Reboot)
        Me.XtraTabPage2.Controls.Add(Me.cbFlashMd5)
        Me.XtraTabPage2.Controls.Add(Me.Button3)
        Me.XtraTabPage2.Controls.Add(Me.Btn_job_Flash)
        Me.XtraTabPage2.Controls.Add(Me.Button4)
        Me.XtraTabPage2.Controls.Add(Me.Button1)
        Me.XtraTabPage2.Controls.Add(Me.TxtFlashCSC)
        Me.XtraTabPage2.Controls.Add(Me.TxtFlashBL)
        Me.XtraTabPage2.Controls.Add(Me.Button2)
        Me.XtraTabPage2.Controls.Add(Me.TxtFlashCP)
        Me.XtraTabPage2.Controls.Add(Me.TxtFlashAP)
        Me.XtraTabPage2.Name = "XtraTabPage2"
        Me.XtraTabPage2.Size = New System.Drawing.Size(536, 380)
        Me.XtraTabPage2.Text = "Odin Flasher"
        '
        'cbFlashCSC
        '
        Me.cbFlashCSC.Location = New System.Drawing.Point(22, 117)
        Me.cbFlashCSC.Name = "cbFlashCSC"
        Me.cbFlashCSC.Properties.AllowFocused = False
        Me.cbFlashCSC.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cbFlashCSC.Properties.Appearance.Options.UseFont = True
        Me.cbFlashCSC.Properties.Caption = "  CSC"
        Me.cbFlashCSC.Size = New System.Drawing.Size(54, 19)
        Me.cbFlashCSC.TabIndex = 223
        '
        'cbFlashCP
        '
        Me.cbFlashCP.Location = New System.Drawing.Point(22, 86)
        Me.cbFlashCP.Name = "cbFlashCP"
        Me.cbFlashCP.Properties.AllowFocused = False
        Me.cbFlashCP.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cbFlashCP.Properties.Appearance.Options.UseFont = True
        Me.cbFlashCP.Properties.Caption = "  CP"
        Me.cbFlashCP.Size = New System.Drawing.Size(54, 19)
        Me.cbFlashCP.TabIndex = 222
        '
        'cbFlashAP
        '
        Me.cbFlashAP.Location = New System.Drawing.Point(22, 53)
        Me.cbFlashAP.Name = "cbFlashAP"
        Me.cbFlashAP.Properties.AllowFocused = False
        Me.cbFlashAP.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cbFlashAP.Properties.Appearance.Options.UseFont = True
        Me.cbFlashAP.Properties.Caption = "  AP"
        Me.cbFlashAP.Size = New System.Drawing.Size(54, 19)
        Me.cbFlashAP.TabIndex = 221
        '
        'cbFlashBL
        '
        Me.cbFlashBL.Location = New System.Drawing.Point(22, 20)
        Me.cbFlashBL.Name = "cbFlashBL"
        Me.cbFlashBL.Properties.AllowFocused = False
        Me.cbFlashBL.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cbFlashBL.Properties.Appearance.Options.UseFont = True
        Me.cbFlashBL.Properties.Caption = "  BL"
        Me.cbFlashBL.Size = New System.Drawing.Size(54, 19)
        Me.cbFlashBL.TabIndex = 220
        '
        'cbFlashNANDErase
        '
        Me.cbFlashNANDErase.Location = New System.Drawing.Point(158, 181)
        Me.cbFlashNANDErase.Name = "cbFlashNANDErase"
        Me.cbFlashNANDErase.Properties.AllowFocused = False
        Me.cbFlashNANDErase.Properties.Caption = "NAND Erase"
        Me.cbFlashNANDErase.Size = New System.Drawing.Size(101, 19)
        Me.cbFlashNANDErase.TabIndex = 219
        '
        'Ck_Reboot
        '
        Me.Ck_Reboot.EditValue = True
        Me.Ck_Reboot.Location = New System.Drawing.Point(82, 156)
        Me.Ck_Reboot.Name = "Ck_Reboot"
        Me.Ck_Reboot.Properties.AllowFocused = False
        Me.Ck_Reboot.Properties.Caption = "Reboot After Flash"
        Me.Ck_Reboot.Size = New System.Drawing.Size(125, 19)
        Me.Ck_Reboot.TabIndex = 218
        '
        'cbFlashMd5
        '
        Me.cbFlashMd5.Location = New System.Drawing.Point(82, 181)
        Me.cbFlashMd5.Name = "cbFlashMd5"
        Me.cbFlashMd5.Properties.AllowFocused = False
        Me.cbFlashMd5.Properties.Caption = "Flash Md5"
        Me.cbFlashMd5.Size = New System.Drawing.Size(101, 19)
        Me.cbFlashMd5.TabIndex = 217
        '
        'Button3
        '
        Me.Button3.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Button3.BackColor = System.Drawing.Color.FromArgb(CType(CType(37, Byte), Integer), CType(CType(37, Byte), Integer), CType(CType(38, Byte), Integer))
        Me.Button3.FlatAppearance.BorderSize = 0
        Me.Button3.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.Button3.ForeColor = System.Drawing.Color.FromArgb(CType(CType(37, Byte), Integer), CType(CType(37, Byte), Integer), CType(CType(38, Byte), Integer))
        Me.Button3.Image = CType(resources.GetObject("Button3.Image"), System.Drawing.Image)
        Me.Button3.Location = New System.Drawing.Point(485, 22)
        Me.Button3.Name = "Button3"
        Me.Button3.Size = New System.Drawing.Size(19, 16)
        Me.Button3.TabIndex = 216
        Me.Button3.UseVisualStyleBackColor = False
        '
        'Btn_job_Flash
        '
        Me.Btn_job_Flash.AllowFocus = False
        Me.Btn_job_Flash.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Btn_job_Flash.ImageOptions.Image = Global.AH_Tools.My.Resources.Resources.flash
        Me.Btn_job_Flash.ImageOptions.ImageToTextAlignment = DevExpress.XtraEditors.ImageAlignToText.LeftCenter
        Me.Btn_job_Flash.Location = New System.Drawing.Point(358, 159)
        Me.Btn_job_Flash.Name = "Btn_job_Flash"
        Me.Btn_job_Flash.ShowFocusRectangle = DevExpress.Utils.DefaultBoolean.[True]
        Me.Btn_job_Flash.Size = New System.Drawing.Size(151, 41)
        Me.Btn_job_Flash.TabIndex = 207
        Me.Btn_job_Flash.Text = "Flash"
        '
        'Button4
        '
        Me.Button4.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Button4.BackColor = System.Drawing.Color.FromArgb(CType(CType(37, Byte), Integer), CType(CType(37, Byte), Integer), CType(CType(38, Byte), Integer))
        Me.Button4.FlatAppearance.BorderSize = 0
        Me.Button4.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.Button4.ForeColor = System.Drawing.Color.FromArgb(CType(CType(37, Byte), Integer), CType(CType(37, Byte), Integer), CType(CType(38, Byte), Integer))
        Me.Button4.Image = CType(resources.GetObject("Button4.Image"), System.Drawing.Image)
        Me.Button4.Location = New System.Drawing.Point(485, 118)
        Me.Button4.Name = "Button4"
        Me.Button4.Size = New System.Drawing.Size(19, 16)
        Me.Button4.TabIndex = 215
        Me.Button4.UseVisualStyleBackColor = False
        '
        'Button1
        '
        Me.Button1.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Button1.BackColor = System.Drawing.Color.FromArgb(CType(CType(37, Byte), Integer), CType(CType(37, Byte), Integer), CType(CType(38, Byte), Integer))
        Me.Button1.FlatAppearance.BorderSize = 0
        Me.Button1.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.Button1.ForeColor = System.Drawing.Color.FromArgb(CType(CType(37, Byte), Integer), CType(CType(37, Byte), Integer), CType(CType(38, Byte), Integer))
        Me.Button1.Image = CType(resources.GetObject("Button1.Image"), System.Drawing.Image)
        Me.Button1.Location = New System.Drawing.Point(485, 54)
        Me.Button1.Name = "Button1"
        Me.Button1.Size = New System.Drawing.Size(19, 16)
        Me.Button1.TabIndex = 211
        Me.Button1.UseVisualStyleBackColor = False
        '
        'TxtFlashCSC
        '
        Me.TxtFlashCSC.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TxtFlashCSC.Location = New System.Drawing.Point(82, 114)
        Me.TxtFlashCSC.Name = "TxtFlashCSC"
        Me.TxtFlashCSC.Properties.AllowFocused = False
        Me.TxtFlashCSC.Properties.AutoHeight = False
        Me.TxtFlashCSC.Size = New System.Drawing.Size(427, 26)
        Me.TxtFlashCSC.TabIndex = 214
        '
        'TxtFlashBL
        '
        Me.TxtFlashBL.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TxtFlashBL.Location = New System.Drawing.Point(82, 18)
        Me.TxtFlashBL.Name = "TxtFlashBL"
        Me.TxtFlashBL.Properties.AllowFocused = False
        Me.TxtFlashBL.Properties.AutoHeight = False
        Me.TxtFlashBL.Size = New System.Drawing.Size(427, 26)
        Me.TxtFlashBL.TabIndex = 208
        '
        'Button2
        '
        Me.Button2.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Button2.BackColor = System.Drawing.Color.FromArgb(CType(CType(37, Byte), Integer), CType(CType(37, Byte), Integer), CType(CType(38, Byte), Integer))
        Me.Button2.FlatAppearance.BorderSize = 0
        Me.Button2.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.Button2.ForeColor = System.Drawing.Color.FromArgb(CType(CType(37, Byte), Integer), CType(CType(37, Byte), Integer), CType(CType(38, Byte), Integer))
        Me.Button2.Image = CType(resources.GetObject("Button2.Image"), System.Drawing.Image)
        Me.Button2.Location = New System.Drawing.Point(485, 86)
        Me.Button2.Name = "Button2"
        Me.Button2.Size = New System.Drawing.Size(19, 16)
        Me.Button2.TabIndex = 213
        Me.Button2.UseVisualStyleBackColor = False
        '
        'TxtFlashCP
        '
        Me.TxtFlashCP.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TxtFlashCP.Location = New System.Drawing.Point(82, 82)
        Me.TxtFlashCP.Name = "TxtFlashCP"
        Me.TxtFlashCP.Properties.AllowFocused = False
        Me.TxtFlashCP.Properties.AutoHeight = False
        Me.TxtFlashCP.Size = New System.Drawing.Size(427, 26)
        Me.TxtFlashCP.TabIndex = 212
        '
        'TxtFlashAP
        '
        Me.TxtFlashAP.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TxtFlashAP.Location = New System.Drawing.Point(82, 50)
        Me.TxtFlashAP.Name = "TxtFlashAP"
        Me.TxtFlashAP.Properties.AllowFocused = False
        Me.TxtFlashAP.Properties.AutoHeight = False
        Me.TxtFlashAP.Size = New System.Drawing.Size(427, 26)
        Me.TxtFlashAP.TabIndex = 210
        '
        'Odin_Woker
        '
        Me.Odin_Woker.WorkerReportsProgress = True
        Me.Odin_Woker.WorkerSupportsCancellation = True
        '
        'Form_Odin
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.Controls.Add(Me.Pnl_odin)
        Me.Name = "Form_Odin"
        Me.Size = New System.Drawing.Size(538, 407)
        CType(Me.Pnl_odin, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Pnl_odin.ResumeLayout(False)
        CType(Me.XtraTabControl1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.XtraTabControl1.ResumeLayout(False)
        Me.XtraTabPage1.ResumeLayout(False)
        CType(Me.Odin_Control, System.ComponentModel.ISupportInitialize).EndInit()
        Me.XtraTabPage2.ResumeLayout(False)
        CType(Me.cbFlashCSC.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.cbFlashCP.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.cbFlashAP.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.cbFlashBL.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.cbFlashNANDErase.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Ck_Reboot.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.cbFlashMd5.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TxtFlashCSC.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TxtFlashBL.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TxtFlashCP.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TxtFlashAP.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents Pnl_odin As DevExpress.XtraEditors.PanelControl
    Friend WithEvents XtraTabControl1 As DevExpress.XtraTab.XtraTabControl
    Friend WithEvents XtraTabPage1 As DevExpress.XtraTab.XtraTabPage
    Friend WithEvents XtraTabPage2 As DevExpress.XtraTab.XtraTabPage
    Friend WithEvents Btn_job_Flash As DevExpress.XtraEditors.SimpleButton
    Private WithEvents Button4 As Button
    Private WithEvents Button1 As Button
    Friend WithEvents TxtFlashCSC As DevExpress.XtraEditors.TextEdit
    Friend WithEvents TxtFlashBL As DevExpress.XtraEditors.TextEdit
    Private WithEvents Button2 As Button
    Friend WithEvents TxtFlashCP As DevExpress.XtraEditors.TextEdit
    Friend WithEvents TxtFlashAP As DevExpress.XtraEditors.TextEdit
    Friend WithEvents Odin_Control As DevExpress.XtraEditors.PanelControl
    Private WithEvents Button3 As Button
    Friend WithEvents cbFlashCSC As DevExpress.XtraEditors.CheckEdit
    Friend WithEvents cbFlashCP As DevExpress.XtraEditors.CheckEdit
    Friend WithEvents cbFlashAP As DevExpress.XtraEditors.CheckEdit
    Friend WithEvents cbFlashBL As DevExpress.XtraEditors.CheckEdit
    Friend WithEvents cbFlashNANDErase As DevExpress.XtraEditors.CheckEdit
    Friend WithEvents Ck_Reboot As DevExpress.XtraEditors.CheckEdit
    Friend WithEvents cbFlashMd5 As DevExpress.XtraEditors.CheckEdit
    Friend WithEvents Odin_Woker As System.ComponentModel.BackgroundWorker
End Class
