Partial Public Class Main
    Inherits DevExpress.XtraEditors.XtraForm

    ''' <summary>
    ''' Required designer variable.
    ''' </summary>
    Private components As System.ComponentModel.IContainer = Nothing

    ''' <summary>
    ''' Clean up any resources being used.
    ''' </summary>
    ''' <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        If disposing AndAlso (components IsNot Nothing) Then
            components.Dispose()
        End If
        MyBase.Dispose(disposing)
    End Sub

#Region "Windows Form Designer generated code"

    ''' <summary>
    ''' Required method for Designer support - do not modify
    ''' the contents of this method with the code editor.
    ''' </summary>
    Private Sub InitializeComponent()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Main))
        Me.PanelControl1 = New DevExpress.XtraEditors.PanelControl()
        Me.PanelControl2 = New DevExpress.XtraEditors.PanelControl()
        Me.IM2 = New DevExpress.XtraEditors.LabelControl()
        Me.IM1 = New DevExpress.XtraEditors.LabelControl()
        Me.PNL_CELL = New DevExpress.XtraEditors.PanelControl()
        Me.SimpleButton1 = New DevExpress.XtraEditors.SimpleButton()
        Me.Btn_Tele = New DevExpress.XtraEditors.SimpleButton()
        Me.Btn_set = New DevExpress.XtraEditors.SimpleButton()
        Me.Menu_Btn = New DevExpress.XtraEditors.SimpleButton()
        CType(Me.PanelControl1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.PanelControl1.SuspendLayout()
        CType(Me.PanelControl2, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.PanelControl2.SuspendLayout()
        CType(Me.PNL_CELL, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'PanelControl1
        '
        Me.PanelControl1.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder
        Me.PanelControl1.Controls.Add(Me.SimpleButton1)
        Me.PanelControl1.Controls.Add(Me.Btn_Tele)
        Me.PanelControl1.Controls.Add(Me.Btn_set)
        Me.PanelControl1.Controls.Add(Me.Menu_Btn)
        Me.PanelControl1.Dock = System.Windows.Forms.DockStyle.Top
        Me.PanelControl1.Location = New System.Drawing.Point(0, 0)
        Me.PanelControl1.Name = "PanelControl1"
        Me.PanelControl1.Size = New System.Drawing.Size(1006, 46)
        Me.PanelControl1.TabIndex = 0
        '
        'PanelControl2
        '
        Me.PanelControl2.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder
        Me.PanelControl2.Controls.Add(Me.IM2)
        Me.PanelControl2.Controls.Add(Me.IM1)
        Me.PanelControl2.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.PanelControl2.Location = New System.Drawing.Point(0, 644)
        Me.PanelControl2.Name = "PanelControl2"
        Me.PanelControl2.Size = New System.Drawing.Size(1006, 28)
        Me.PanelControl2.TabIndex = 1
        '
        'IM2
        '
        Me.IM2.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.IM2.Appearance.Options.UseTextOptions = True
        Me.IM2.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
        Me.IM2.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None
        Me.IM2.Location = New System.Drawing.Point(838, 9)
        Me.IM2.Name = "IM2"
        Me.IM2.Size = New System.Drawing.Size(160, 13)
        Me.IM2.TabIndex = 1
        '
        'IM1
        '
        Me.IM1.Location = New System.Drawing.Point(9, 8)
        Me.IM1.Name = "IM1"
        Me.IM1.Size = New System.Drawing.Size(18, 13)
        Me.IM1.TabIndex = 0
        Me.IM1.Text = "IM1"
        '
        'PNL_CELL
        '
        Me.PNL_CELL.Appearance.BackColor = System.Drawing.Color.FromArgb(CType(CType(45, Byte), Integer), CType(CType(45, Byte), Integer), CType(CType(48, Byte), Integer))
        Me.PNL_CELL.Appearance.Options.UseBackColor = True
        Me.PNL_CELL.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder
        Me.PNL_CELL.Dock = System.Windows.Forms.DockStyle.Fill
        Me.PNL_CELL.Location = New System.Drawing.Point(0, 46)
        Me.PNL_CELL.Name = "PNL_CELL"
        Me.PNL_CELL.Size = New System.Drawing.Size(1006, 598)
        Me.PNL_CELL.TabIndex = 3
        '
        'SimpleButton1
        '
        Me.SimpleButton1.AllowFocus = False
        Me.SimpleButton1.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.SimpleButton1.ImageOptions.Image = CType(resources.GetObject("SimpleButton1.ImageOptions.Image"), System.Drawing.Image)
        Me.SimpleButton1.ImageOptions.Location = DevExpress.XtraEditors.ImageLocation.MiddleCenter
        Me.SimpleButton1.Location = New System.Drawing.Point(919, 8)
        Me.SimpleButton1.Name = "SimpleButton1"
        Me.SimpleButton1.PaintStyle = DevExpress.XtraEditors.Controls.PaintStyles.Light
        Me.SimpleButton1.Size = New System.Drawing.Size(36, 32)
        Me.SimpleButton1.TabIndex = 9
        Me.SimpleButton1.ToolTip = "My Profil"
        Me.SimpleButton1.Visible = False
        '
        'Btn_Tele
        '
        Me.Btn_Tele.AllowFocus = False
        Me.Btn_Tele.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Btn_Tele.ImageOptions.Image = CType(resources.GetObject("Btn_Tele.ImageOptions.Image"), System.Drawing.Image)
        Me.Btn_Tele.ImageOptions.Location = DevExpress.XtraEditors.ImageLocation.MiddleCenter
        Me.Btn_Tele.Location = New System.Drawing.Point(961, 8)
        Me.Btn_Tele.Name = "Btn_Tele"
        Me.Btn_Tele.PaintStyle = DevExpress.XtraEditors.Controls.PaintStyles.Light
        Me.Btn_Tele.Size = New System.Drawing.Size(36, 32)
        Me.Btn_Tele.TabIndex = 8
        '
        'Btn_set
        '
        Me.Btn_set.AllowFocus = False
        Me.Btn_set.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Btn_set.ImageOptions.Image = CType(resources.GetObject("Btn_set.ImageOptions.Image"), System.Drawing.Image)
        Me.Btn_set.ImageOptions.Location = DevExpress.XtraEditors.ImageLocation.MiddleCenter
        Me.Btn_set.Location = New System.Drawing.Point(877, 8)
        Me.Btn_set.Name = "Btn_set"
        Me.Btn_set.PaintStyle = DevExpress.XtraEditors.Controls.PaintStyles.Light
        Me.Btn_set.Size = New System.Drawing.Size(36, 32)
        Me.Btn_set.TabIndex = 6
        Me.Btn_set.Visible = False
        '
        'Menu_Btn
        '
        Me.Menu_Btn.AllowFocus = False
        Me.Menu_Btn.Enabled = False
        Me.Menu_Btn.ImageOptions.Image = CType(resources.GetObject("Menu_Btn.ImageOptions.Image"), System.Drawing.Image)
        Me.Menu_Btn.ImageOptions.Location = DevExpress.XtraEditors.ImageLocation.MiddleCenter
        Me.Menu_Btn.Location = New System.Drawing.Point(12, 8)
        Me.Menu_Btn.Name = "Menu_Btn"
        Me.Menu_Btn.PaintStyle = DevExpress.XtraEditors.Controls.PaintStyles.Light
        Me.Menu_Btn.Size = New System.Drawing.Size(36, 32)
        Me.Menu_Btn.TabIndex = 1
        '
        'Main
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1006, 672)
        Me.Controls.Add(Me.PNL_CELL)
        Me.Controls.Add(Me.PanelControl2)
        Me.Controls.Add(Me.PanelControl1)
        Me.IconOptions.Image = CType(resources.GetObject("Main.IconOptions.Image"), System.Drawing.Image)
        Me.Name = "Main"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "AH_Tools"
        CType(Me.PanelControl1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.PanelControl1.ResumeLayout(False)
        CType(Me.PanelControl2, System.ComponentModel.ISupportInitialize).EndInit()
        Me.PanelControl2.ResumeLayout(False)
        Me.PanelControl2.PerformLayout()
        CType(Me.PNL_CELL, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents PanelControl1 As DevExpress.XtraEditors.PanelControl
    Friend WithEvents PanelControl2 As DevExpress.XtraEditors.PanelControl
    Friend WithEvents PNL_CELL As DevExpress.XtraEditors.PanelControl
    Friend WithEvents Menu_Btn As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents Btn_Tele As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents Btn_set As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents IM2 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents IM1 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents SimpleButton1 As DevExpress.XtraEditors.SimpleButton

#End Region

End Class
