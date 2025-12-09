<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form3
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
        DataGridView1 = New DataGridView()
        Button1 = New Button()
        Button2 = New Button()
        Button3 = New Button()
        t1 = New TextBox()
        t2 = New TextBox()
        t3 = New TextBox()
        t4 = New TextBox()
        CType(DataGridView1, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' DataGridView1
        ' 
        DataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        DataGridView1.Location = New Point(362, 8)
        DataGridView1.Name = "DataGridView1"
        DataGridView1.RowHeadersWidth = 51
        DataGridView1.Size = New Size(719, 360)
        DataGridView1.TabIndex = 0
        ' 
        ' Button1
        ' 
        Button1.Location = New Point(107, 28)
        Button1.Name = "Button1"
        Button1.Size = New Size(149, 80)
        Button1.TabIndex = 1
        Button1.Text = "products"
        Button1.UseVisualStyleBackColor = True
        ' 
        ' Button2
        ' 
        Button2.Location = New Point(107, 134)
        Button2.Name = "Button2"
        Button2.Size = New Size(149, 80)
        Button2.TabIndex = 2
        Button2.Text = "sales"
        Button2.UseVisualStyleBackColor = True
        ' 
        ' Button3
        ' 
        Button3.Location = New Point(107, 231)
        Button3.Name = "Button3"
        Button3.Size = New Size(149, 80)
        Button3.TabIndex = 3
        Button3.Text = "users"
        Button3.UseVisualStyleBackColor = True
        ' 
        ' t1
        ' 
        t1.Location = New Point(66, 317)
        t1.Name = "t1"
        t1.Size = New Size(125, 27)
        t1.TabIndex = 5
        ' 
        ' t2
        ' 
        t2.Location = New Point(66, 362)
        t2.Name = "t2"
        t2.Size = New Size(125, 27)
        t2.TabIndex = 6
        ' 
        ' t3
        ' 
        t3.Location = New Point(75, 411)
        t3.Name = "t3"
        t3.Size = New Size(125, 27)
        t3.TabIndex = 7
        ' 
        ' t4
        ' 
        t4.Location = New Point(66, 341)
        t4.Name = "t4"
        t4.Size = New Size(125, 27)
        t4.TabIndex = 8
        ' 
        ' Form3
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(1081, 450)
        Controls.Add(t4)
        Controls.Add(t3)
        Controls.Add(t2)
        Controls.Add(t1)
        Controls.Add(Button3)
        Controls.Add(Button2)
        Controls.Add(Button1)
        Controls.Add(DataGridView1)
        Name = "Form3"
        Text = "Form3"
        CType(DataGridView1, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents DataGridView1 As DataGridView
    Friend WithEvents Button1 As Button
    Friend WithEvents Button2 As Button
    Friend WithEvents Button3 As Button
    Friend WithEvents t1 As TextBox
    Friend WithEvents t2 As TextBox
    Friend WithEvents t3 As TextBox
    Friend WithEvents t4 As TextBox
End Class
