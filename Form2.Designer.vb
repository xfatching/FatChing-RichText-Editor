<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form2
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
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
        Me.components = New System.ComponentModel.Container
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Form2))
        Me.Button2 = New System.Windows.Forms.Button
        Me.Button1 = New System.Windows.Forms.Button
        Me.GroupBox1 = New System.Windows.Forms.GroupBox
        Me.TextBox2 = New System.Windows.Forms.TextBox
        Me.TextBox1 = New System.Windows.Forms.TextBox
        Me.Label1 = New System.Windows.Forms.Label
        Me.ToolStrip1 = New System.Windows.Forms.ToolStrip
        Me.ToolStripButton1 = New System.Windows.Forms.ToolStripButton
        Me.Secret1Flp = New System.Windows.Forms.ToolStripButton
        Me.Secret2Flp = New System.Windows.Forms.ToolStripButton
        Me.Secret3Flp = New System.Windows.Forms.ToolStripButton
        Me.MenuStrip1 = New System.Windows.Forms.MenuStrip
        Me.SecretsToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem
        Me.FcsToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem
        Me.ToolStripMenuItem1 = New System.Windows.Forms.ToolStripMenuItem
        Me.Timer1 = New System.Windows.Forms.Timer(Me.components)
        Me.GroupBox1.SuspendLayout()
        Me.ToolStrip1.SuspendLayout()
        Me.MenuStrip1.SuspendLayout()
        Me.SuspendLayout()
        '
        'Button2
        '
        Me.Button2.Location = New System.Drawing.Point(120, 268)
        Me.Button2.Name = "Button2"
        Me.Button2.Size = New System.Drawing.Size(75, 24)
        Me.Button2.TabIndex = 17
        Me.Button2.Text = "OK"
        Me.Button2.UseVisualStyleBackColor = True
        '
        'Button1
        '
        Me.Button1.Location = New System.Drawing.Point(201, 268)
        Me.Button1.Name = "Button1"
        Me.Button1.Size = New System.Drawing.Size(75, 24)
        Me.Button1.TabIndex = 16
        Me.Button1.Text = "Cancel"
        Me.Button1.UseVisualStyleBackColor = True
        '
        'GroupBox1
        '
        Me.GroupBox1.Controls.Add(Me.TextBox2)
        Me.GroupBox1.Location = New System.Drawing.Point(12, 168)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(262, 94)
        Me.GroupBox1.TabIndex = 15
        Me.GroupBox1.TabStop = False
        Me.GroupBox1.Text = "Special Terms"
        '
        'TextBox2
        '
        Me.TextBox2.Location = New System.Drawing.Point(6, 15)
        Me.TextBox2.Multiline = True
        Me.TextBox2.Name = "TextBox2"
        Me.TextBox2.ReadOnly = True
        Me.TextBox2.ScrollBars = System.Windows.Forms.ScrollBars.Vertical
        Me.TextBox2.Size = New System.Drawing.Size(250, 74)
        Me.TextBox2.TabIndex = 4
        '
        'TextBox1
        '
        Me.TextBox1.Location = New System.Drawing.Point(10, 64)
        Me.TextBox1.Multiline = True
        Me.TextBox1.Name = "TextBox1"
        Me.TextBox1.ReadOnly = True
        Me.TextBox1.ScrollBars = System.Windows.Forms.ScrollBars.Vertical
        Me.TextBox1.Size = New System.Drawing.Size(265, 98)
        Me.TextBox1.TabIndex = 14
        Me.TextBox1.Text = resources.GetString("TextBox1.Text")
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(11, 42)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(259, 12)
        Me.Label1.TabIndex = 13
        Me.Label1.Text = "FatChing™ RichText Editor v1.0.0.0 FR RetailToWin"
        '
        'ToolStrip1
        '
        Me.ToolStrip1.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.ToolStripButton1, Me.Secret1Flp, Me.Secret2Flp, Me.Secret3Flp})
        Me.ToolStrip1.Location = New System.Drawing.Point(0, 0)
        Me.ToolStrip1.Name = "ToolStrip1"
        Me.ToolStrip1.Size = New System.Drawing.Size(288, 25)
        Me.ToolStrip1.TabIndex = 12
        Me.ToolStrip1.Text = "ToolStrip1"
        '
        'ToolStripButton1
        '
        Me.ToolStripButton1.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image
        Me.ToolStripButton1.Image = CType(resources.GetObject("ToolStripButton1.Image"), System.Drawing.Image)
        Me.ToolStripButton1.ImageTransparentColor = System.Drawing.Color.Magenta
        Me.ToolStripButton1.Name = "ToolStripButton1"
        Me.ToolStripButton1.Size = New System.Drawing.Size(23, 22)
        Me.ToolStripButton1.Text = "E&xit"
        Me.ToolStripButton1.ToolTipText = "Exit"
        '
        'Secret1Flp
        '
        Me.Secret1Flp.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image
        Me.Secret1Flp.Image = CType(resources.GetObject("Secret1Flp.Image"), System.Drawing.Image)
        Me.Secret1Flp.ImageTransparentColor = System.Drawing.Color.Black
        Me.Secret1Flp.Name = "Secret1Flp"
        Me.Secret1Flp.Size = New System.Drawing.Size(23, 22)
        Me.Secret1Flp.Text = "储存文件"
        Me.Secret1Flp.ToolTipText = "Secret Floppy 1"
        Me.Secret1Flp.Visible = False
        '
        'Secret2Flp
        '
        Me.Secret2Flp.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image
        Me.Secret2Flp.Image = CType(resources.GetObject("Secret2Flp.Image"), System.Drawing.Image)
        Me.Secret2Flp.ImageTransparentColor = System.Drawing.Color.Black
        Me.Secret2Flp.Name = "Secret2Flp"
        Me.Secret2Flp.Size = New System.Drawing.Size(23, 22)
        Me.Secret2Flp.Text = "储存文件"
        Me.Secret2Flp.ToolTipText = "Secret Floppy 2"
        Me.Secret2Flp.Visible = False
        '
        'Secret3Flp
        '
        Me.Secret3Flp.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image
        Me.Secret3Flp.Image = CType(resources.GetObject("Secret3Flp.Image"), System.Drawing.Image)
        Me.Secret3Flp.ImageTransparentColor = System.Drawing.Color.Black
        Me.Secret3Flp.Name = "Secret3Flp"
        Me.Secret3Flp.Size = New System.Drawing.Size(23, 22)
        Me.Secret3Flp.Text = "储存文件"
        Me.Secret3Flp.ToolTipText = "Secret Floppy 3"
        Me.Secret3Flp.Visible = False
        '
        'MenuStrip1
        '
        Me.MenuStrip1.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.SecretsToolStripMenuItem, Me.ToolStripMenuItem1})
        Me.MenuStrip1.Location = New System.Drawing.Point(0, 0)
        Me.MenuStrip1.Name = "MenuStrip1"
        Me.MenuStrip1.Size = New System.Drawing.Size(288, 24)
        Me.MenuStrip1.TabIndex = 18
        Me.MenuStrip1.Text = "MenuStrip1"
        Me.MenuStrip1.Visible = False
        '
        'SecretsToolStripMenuItem
        '
        Me.SecretsToolStripMenuItem.DropDownItems.AddRange(New System.Windows.Forms.ToolStripItem() {Me.FcsToolStripMenuItem})
        Me.SecretsToolStripMenuItem.Name = "SecretsToolStripMenuItem"
        Me.SecretsToolStripMenuItem.ShortcutKeys = CType((((System.Windows.Forms.Keys.Control Or System.Windows.Forms.Keys.Alt) _
                    Or System.Windows.Forms.Keys.Shift) _
                    Or System.Windows.Forms.Keys.Space), System.Windows.Forms.Keys)
        Me.SecretsToolStripMenuItem.Size = New System.Drawing.Size(59, 20)
        Me.SecretsToolStripMenuItem.Text = "Secrets"
        '
        'FcsToolStripMenuItem
        '
        Me.FcsToolStripMenuItem.Name = "FcsToolStripMenuItem"
        Me.FcsToolStripMenuItem.ShortcutKeys = CType((((System.Windows.Forms.Keys.Control Or System.Windows.Forms.Keys.Alt) _
                    Or System.Windows.Forms.Keys.Shift) _
                    Or System.Windows.Forms.Keys.D1), System.Windows.Forms.Keys)
        Me.FcsToolStripMenuItem.ShowShortcutKeys = False
        Me.FcsToolStripMenuItem.Size = New System.Drawing.Size(92, 22)
        Me.FcsToolStripMenuItem.Text = "1.fcs"
        '
        'ToolStripMenuItem1
        '
        Me.ToolStripMenuItem1.Name = "ToolStripMenuItem1"
        Me.ToolStripMenuItem1.ShortcutKeys = CType((System.Windows.Forms.Keys.Control Or System.Windows.Forms.Keys.Right), System.Windows.Forms.Keys)
        Me.ToolStripMenuItem1.Size = New System.Drawing.Size(26, 20)
        Me.ToolStripMenuItem1.Text = "2"
        '
        'Timer1
        '
        Me.Timer1.Interval = 50
        '
        'Form2
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 12.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(288, 295)
        Me.Controls.Add(Me.Button2)
        Me.Controls.Add(Me.Button1)
        Me.Controls.Add(Me.GroupBox1)
        Me.Controls.Add(Me.TextBox1)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.ToolStrip1)
        Me.Controls.Add(Me.MenuStrip1)
        Me.MainMenuStrip = Me.MenuStrip1
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "Form2"
        Me.GroupBox1.ResumeLayout(False)
        Me.GroupBox1.PerformLayout()
        Me.ToolStrip1.ResumeLayout(False)
        Me.ToolStrip1.PerformLayout()
        Me.MenuStrip1.ResumeLayout(False)
        Me.MenuStrip1.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents Button2 As System.Windows.Forms.Button
    Friend WithEvents Button1 As System.Windows.Forms.Button
    Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
    Friend WithEvents TextBox2 As System.Windows.Forms.TextBox
    Friend WithEvents TextBox1 As System.Windows.Forms.TextBox
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents ToolStrip1 As System.Windows.Forms.ToolStrip
    Friend WithEvents ToolStripButton1 As System.Windows.Forms.ToolStripButton
    Friend WithEvents Secret1Flp As System.Windows.Forms.ToolStripButton
    Friend WithEvents MenuStrip1 As System.Windows.Forms.MenuStrip
    Friend WithEvents SecretsToolStripMenuItem As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents FcsToolStripMenuItem As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents Secret2Flp As System.Windows.Forms.ToolStripButton
    Friend WithEvents Secret3Flp As System.Windows.Forms.ToolStripButton
    Friend WithEvents ToolStripMenuItem1 As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents Timer1 As System.Windows.Forms.Timer
End Class
