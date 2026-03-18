<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Form_Model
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Form_Model))
        Dim ItemTemplateBase1 As DevExpress.XtraEditors.TableLayout.ItemTemplateBase = New DevExpress.XtraEditors.TableLayout.ItemTemplateBase()
        Dim TableColumnDefinition1 As DevExpress.XtraEditors.TableLayout.TableColumnDefinition = New DevExpress.XtraEditors.TableLayout.TableColumnDefinition()
        Dim TemplatedItemElement1 As DevExpress.XtraEditors.TableLayout.TemplatedItemElement = New DevExpress.XtraEditors.TableLayout.TemplatedItemElement()
        Dim TemplatedItemElement2 As DevExpress.XtraEditors.TableLayout.TemplatedItemElement = New DevExpress.XtraEditors.TableLayout.TemplatedItemElement()
        Dim TemplatedItemElement3 As DevExpress.XtraEditors.TableLayout.TemplatedItemElement = New DevExpress.XtraEditors.TableLayout.TemplatedItemElement()
        Dim TemplatedItemElement4 As DevExpress.XtraEditors.TableLayout.TemplatedItemElement = New DevExpress.XtraEditors.TableLayout.TemplatedItemElement()
        Dim TableRowDefinition1 As DevExpress.XtraEditors.TableLayout.TableRowDefinition = New DevExpress.XtraEditors.TableLayout.TableRowDefinition()
        Dim TableRowDefinition2 As DevExpress.XtraEditors.TableLayout.TableRowDefinition = New DevExpress.XtraEditors.TableLayout.TableRowDefinition()
        Me.PanelControl1 = New DevExpress.XtraEditors.PanelControl()
        Me.PictureBox2 = New System.Windows.Forms.PictureBox()
        Me.GroupControl1 = New DevExpress.XtraEditors.GroupControl()
        Me.SearchControl1 = New DevExpress.XtraEditors.SearchControl()
        Me.List_Models = New DevExpress.XtraEditors.ListBoxControl()
        Me.Cmb_brand = New DevExpress.XtraEditors.ComboBoxEdit()
        Me.Btn_Select = New DevExpress.XtraEditors.SimpleButton()
        CType(Me.PanelControl1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.PanelControl1.SuspendLayout()
        CType(Me.PictureBox2, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.GroupControl1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GroupControl1.SuspendLayout()
        CType(Me.SearchControl1.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.List_Models, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Cmb_brand.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'PanelControl1
        '
        Me.PanelControl1.Appearance.BackColor = System.Drawing.Color.FromArgb(CType(CType(45, Byte), Integer), CType(CType(45, Byte), Integer), CType(CType(48, Byte), Integer))
        Me.PanelControl1.Appearance.Options.UseBackColor = True
        Me.PanelControl1.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder
        Me.PanelControl1.Controls.Add(Me.PictureBox2)
        Me.PanelControl1.Controls.Add(Me.GroupControl1)
        Me.PanelControl1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.PanelControl1.Location = New System.Drawing.Point(0, 0)
        Me.PanelControl1.Name = "PanelControl1"
        Me.PanelControl1.Size = New System.Drawing.Size(1004, 562)
        Me.PanelControl1.TabIndex = 0
        '
        'PictureBox2
        '
        Me.PictureBox2.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.PictureBox2.Image = CType(resources.GetObject("PictureBox2.Image"), System.Drawing.Image)
        Me.PictureBox2.Location = New System.Drawing.Point(595, 171)
        Me.PictureBox2.Name = "PictureBox2"
        Me.PictureBox2.Size = New System.Drawing.Size(302, 187)
        Me.PictureBox2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.CenterImage
        Me.PictureBox2.TabIndex = 8
        Me.PictureBox2.TabStop = False
        '
        'GroupControl1
        '
        Me.GroupControl1.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.GroupControl1.Controls.Add(Me.SearchControl1)
        Me.GroupControl1.Controls.Add(Me.Cmb_brand)
        Me.GroupControl1.Controls.Add(Me.Btn_Select)
        Me.GroupControl1.Controls.Add(Me.List_Models)
        Me.GroupControl1.Location = New System.Drawing.Point(8, 11)
        Me.GroupControl1.Name = "GroupControl1"
        Me.GroupControl1.Size = New System.Drawing.Size(461, 542)
        Me.GroupControl1.TabIndex = 6
        Me.GroupControl1.Text = "Device List"
        '
        'SearchControl1
        '
        Me.SearchControl1.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.SearchControl1.Client = Me.List_Models
        Me.SearchControl1.EditValue = ""
        Me.SearchControl1.Location = New System.Drawing.Point(7, 58)
        Me.SearchControl1.Name = "SearchControl1"
        Me.SearchControl1.Properties.AllowFocused = False
        Me.SearchControl1.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.SearchControl1.Properties.Appearance.Options.UseFont = True
        Me.SearchControl1.Properties.AutoHeight = False
        Me.SearchControl1.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Repository.SearchButton()})
        Me.SearchControl1.Properties.Client = Me.List_Models
        Me.SearchControl1.Properties.ShowClearButton = False
        Me.SearchControl1.Size = New System.Drawing.Size(448, 26)
        Me.SearchControl1.TabIndex = 5
        '
        'List_Models
        '
        Me.List_Models.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.List_Models.ItemHeight = 48
        Me.List_Models.Location = New System.Drawing.Point(7, 90)
        Me.List_Models.Name = "List_Models"
        Me.List_Models.ShowFocusRect = False
        Me.List_Models.Size = New System.Drawing.Size(448, 404)
        Me.List_Models.TabIndex = 3
        ItemTemplateBase1.Columns.Add(TableColumnDefinition1)
        TemplatedItemElement1.AnchorAlignment = DevExpress.Utils.AnchorAlignment.Left
        TemplatedItemElement1.Appearance.Normal.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        TemplatedItemElement1.Appearance.Normal.Options.UseFont = True
        TemplatedItemElement1.FieldName = "Devices"
        TemplatedItemElement1.ImageOptions.ImageAlignment = DevExpress.XtraEditors.TileItemContentAlignment.MiddleCenter
        TemplatedItemElement1.ImageOptions.ImageScaleMode = DevExpress.XtraEditors.TileItemImageScaleMode.ZoomInside
        TemplatedItemElement1.Name = "Devices"
        TemplatedItemElement1.Text = "Devices"
        TemplatedItemElement1.TextAlignment = DevExpress.XtraEditors.TileItemContentAlignment.MiddleLeft
        TemplatedItemElement2.AnchorAlignment = DevExpress.Utils.AnchorAlignment.Left
        TemplatedItemElement2.FieldName = "Models"
        TemplatedItemElement2.ImageOptions.ImageAlignment = DevExpress.XtraEditors.TileItemContentAlignment.MiddleCenter
        TemplatedItemElement2.ImageOptions.ImageScaleMode = DevExpress.XtraEditors.TileItemImageScaleMode.ZoomInside
        TemplatedItemElement2.Name = "Models"
        TemplatedItemElement2.RowIndex = 1
        TemplatedItemElement2.Text = "Models"
        TemplatedItemElement2.TextAlignment = DevExpress.XtraEditors.TileItemContentAlignment.MiddleLeft
        TemplatedItemElement3.AnchorAlignment = DevExpress.Utils.AnchorAlignment.Right
        TemplatedItemElement3.AnchorElementIndex = 1
        TemplatedItemElement3.FieldName = "Platform"
        TemplatedItemElement3.ImageOptions.ImageAlignment = DevExpress.XtraEditors.TileItemContentAlignment.MiddleCenter
        TemplatedItemElement3.ImageOptions.ImageScaleMode = DevExpress.XtraEditors.TileItemImageScaleMode.ZoomInside
        TemplatedItemElement3.Name = "Platform"
        TemplatedItemElement3.RowIndex = 1
        TemplatedItemElement3.Text = "Platform"
        TemplatedItemElement3.TextAlignment = DevExpress.XtraEditors.TileItemContentAlignment.MiddleCenter
        TemplatedItemElement4.AnchorAlignment = DevExpress.Utils.AnchorAlignment.Right
        TemplatedItemElement4.AnchorElementIndex = 0
        TemplatedItemElement4.Appearance.Normal.BackColor = System.Drawing.Color.DarkOrange
        TemplatedItemElement4.Appearance.Normal.FontStyleDelta = System.Drawing.FontStyle.Bold
        TemplatedItemElement4.Appearance.Normal.Options.UseBackColor = True
        TemplatedItemElement4.Appearance.Normal.Options.UseFont = True
        TemplatedItemElement4.Appearance.Normal.Options.UseTextOptions = True
        TemplatedItemElement4.Appearance.Normal.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center
        TemplatedItemElement4.Appearance.Normal.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center
        TemplatedItemElement4.FieldName = "BIT"
        TemplatedItemElement4.ImageOptions.ImageAlignment = DevExpress.XtraEditors.TileItemContentAlignment.MiddleCenter
        TemplatedItemElement4.ImageOptions.ImageScaleMode = DevExpress.XtraEditors.TileItemImageScaleMode.ZoomInside
        TemplatedItemElement4.Name = "BIT"
        TemplatedItemElement4.Text = "BIT"
        TemplatedItemElement4.TextAlignment = DevExpress.XtraEditors.TileItemContentAlignment.MiddleCenter
        ItemTemplateBase1.Elements.Add(TemplatedItemElement1)
        ItemTemplateBase1.Elements.Add(TemplatedItemElement2)
        ItemTemplateBase1.Elements.Add(TemplatedItemElement3)
        ItemTemplateBase1.Elements.Add(TemplatedItemElement4)
        ItemTemplateBase1.Name = "template1"
        TableRowDefinition1.Length.Value = 13.0R
        TableRowDefinition2.Length.Value = 13.0R
        ItemTemplateBase1.Rows.Add(TableRowDefinition1)
        ItemTemplateBase1.Rows.Add(TableRowDefinition2)
        Me.List_Models.Templates.Add(ItemTemplateBase1)
        '
        'Cmb_brand
        '
        Me.Cmb_brand.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Cmb_brand.Location = New System.Drawing.Point(7, 26)
        Me.Cmb_brand.Name = "Cmb_brand"
        Me.Cmb_brand.Properties.AllowFocused = False
        Me.Cmb_brand.Properties.AutoHeight = False
        Me.Cmb_brand.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.Cmb_brand.Properties.ButtonsStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder
        Me.Cmb_brand.Properties.DropDownRows = 50
        Me.Cmb_brand.Properties.HighlightedItemStyle = DevExpress.XtraEditors.HighlightStyle.Skinned
        Me.Cmb_brand.Properties.Sorted = True
        Me.Cmb_brand.Properties.TextEditStyle = DevExpress.XtraEditors.Controls.TextEditStyles.DisableTextEditor
        Me.Cmb_brand.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.Cmb_brand.Size = New System.Drawing.Size(448, 26)
        Me.Cmb_brand.TabIndex = 0
        '
        'Btn_Select
        '
        Me.Btn_Select.AllowFocus = False
        Me.Btn_Select.Anchor = CType(((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Btn_Select.ImageOptions.Image = CType(resources.GetObject("Btn_Select.ImageOptions.Image"), System.Drawing.Image)
        Me.Btn_Select.ImageOptions.ImageToTextAlignment = DevExpress.XtraEditors.ImageAlignToText.LeftCenter
        Me.Btn_Select.Location = New System.Drawing.Point(7, 500)
        Me.Btn_Select.Name = "Btn_Select"
        Me.Btn_Select.ShowFocusRectangle = DevExpress.Utils.DefaultBoolean.[True]
        Me.Btn_Select.Size = New System.Drawing.Size(448, 34)
        Me.Btn_Select.TabIndex = 4
        Me.Btn_Select.Text = "Select Models"
        '
        'Form_Model
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.Controls.Add(Me.PanelControl1)
        Me.Name = "Form_Model"
        Me.Size = New System.Drawing.Size(1004, 562)
        CType(Me.PanelControl1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.PanelControl1.ResumeLayout(False)
        CType(Me.PictureBox2, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.GroupControl1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GroupControl1.ResumeLayout(False)
        CType(Me.SearchControl1.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.List_Models, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Cmb_brand.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents PanelControl1 As DevExpress.XtraEditors.PanelControl
    Friend WithEvents Cmb_brand As DevExpress.XtraEditors.ComboBoxEdit
    Friend WithEvents Btn_Select As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents List_Models As DevExpress.XtraEditors.ListBoxControl
    Friend WithEvents GroupControl1 As DevExpress.XtraEditors.GroupControl
    Friend WithEvents SearchControl1 As DevExpress.XtraEditors.SearchControl
    Friend WithEvents PictureBox2 As PictureBox
End Class
