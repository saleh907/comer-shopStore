<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Form1
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(disposing As Boolean)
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
        btnLogin = New Button()
        btnCancel = New Button()
        PictureBox1 = New PictureBox()
        PictureBox2 = New PictureBox()
        PictureBox3 = New PictureBox()
        txtpass = New TextBox()
        txtuser = New TextBox()
        Label1 = New Label()
        Panel1 = New Panel()
        Panel2 = New Panel()
        CType(PictureBox1, ComponentModel.ISupportInitialize).BeginInit()
        CType(PictureBox2, ComponentModel.ISupportInitialize).BeginInit()
        CType(PictureBox3, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' btnLogin
        ' 
        btnLogin.BackColor = Color.DeepSkyBlue
        btnLogin.Location = New Point(256, 261)
        btnLogin.Name = "btnLogin"
        btnLogin.Size = New Size(250, 39)
        btnLogin.TabIndex = 0
        btnLogin.Text = "Login"
        btnLogin.UseVisualStyleBackColor = False
        ' 
        ' btnCancel
        ' 
        btnCancel.BackColor = Color.IndianRed
        btnCancel.Location = New Point(256, 306)
        btnCancel.Name = "btnCancel"
        btnCancel.Size = New Size(250, 41)
        btnCancel.TabIndex = 1
        btnCancel.Text = "Cancel"
        btnCancel.UseVisualStyleBackColor = False
        ' 
        ' PictureBox1
        ' 
        PictureBox1.Image = My.Resources.Resources.store
        PictureBox1.Location = New Point(306, 12)
        PictureBox1.Name = "PictureBox1"
        PictureBox1.Size = New Size(125, 108)
        PictureBox1.SizeMode = PictureBoxSizeMode.Zoom
        PictureBox1.TabIndex = 2
        PictureBox1.TabStop = False
        ' 
        ' PictureBox2
        ' 
        PictureBox2.Image = My.Resources.Resources.people
        PictureBox2.Location = New Point(265, 148)
        PictureBox2.Name = "PictureBox2"
        PictureBox2.Size = New Size(35, 34)
        PictureBox2.SizeMode = PictureBoxSizeMode.Zoom
        PictureBox2.TabIndex = 3
        PictureBox2.TabStop = False
        ' 
        ' PictureBox3
        ' 
        PictureBox3.Image = My.Resources.Resources.password
        PictureBox3.Location = New Point(265, 198)
        PictureBox3.Name = "PictureBox3"
        PictureBox3.Size = New Size(35, 31)
        PictureBox3.SizeMode = PictureBoxSizeMode.Zoom
        PictureBox3.TabIndex = 4
        PictureBox3.TabStop = False
        ' 
        ' txtpass
        ' 
        txtpass.BackColor = SystemColors.ButtonFace
        txtpass.BorderStyle = BorderStyle.None
        txtpass.Location = New Point(306, 206)
        txtpass.Name = "txtpass"
        txtpass.Size = New Size(206, 20)
        txtpass.TabIndex = 6
        ' 
        ' txtuser
        ' 
        txtuser.BackColor = SystemColors.ButtonFace
        txtuser.BorderStyle = BorderStyle.None
        txtuser.Location = New Point(306, 155)
        txtuser.Name = "txtuser"
        txtuser.Size = New Size(200, 20)
        txtuser.TabIndex = 7
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.BackColor = SystemColors.ButtonShadow
        Label1.Font = New Font("Microsoft JhengHei", 10.2F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label1.Location = New Point(341, 394)
        Label1.Name = "Label1"
        Label1.Size = New Size(76, 22)
        Label1.TabIndex = 8
        Label1.Text = "Signout"
        ' 
        ' Panel1
        ' 
        Panel1.BackColor = Color.FromArgb(CByte(128), CByte(128), CByte(255))
        Panel1.Location = New Point(256, 227)
        Panel1.Name = "Panel1"
        Panel1.Size = New Size(250, 2)
        Panel1.TabIndex = 9
        ' 
        ' Panel2
        ' 
        Panel2.BackColor = Color.Blue
        Panel2.Location = New Point(256, 183)
        Panel2.Name = "Panel2"
        Panel2.Size = New Size(250, 2)
        Panel2.TabIndex = 10
        ' 
        ' Form1
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(788, 450)
        Controls.Add(Panel2)
        Controls.Add(Panel1)
        Controls.Add(PictureBox2)
        Controls.Add(txtuser)
        Controls.Add(txtpass)
        Controls.Add(PictureBox3)
        Controls.Add(Label1)
        Controls.Add(PictureBox1)
        Controls.Add(btnCancel)
        Controls.Add(btnLogin)
        Name = "Form1"
        Text = "Form1"
        CType(PictureBox1, ComponentModel.ISupportInitialize).EndInit()
        CType(PictureBox2, ComponentModel.ISupportInitialize).EndInit()
        CType(PictureBox3, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents btnLogin As Button
    Friend WithEvents btnCancel As Button
    Friend WithEvents PictureBox1 As PictureBox
    Friend WithEvents PictureBox2 As PictureBox
    Friend WithEvents PictureBox3 As PictureBox
    Friend WithEvents txtpass As TextBox
    Friend WithEvents txtuser As TextBox
    Friend WithEvents Label1 As Label
    Friend WithEvents Panel1 As Panel
    Friend WithEvents Panel2 As Panel

End Class
