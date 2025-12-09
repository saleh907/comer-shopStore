Public Class Form1
    Private Sub Panel1_Paint(sender As Object, e As PaintEventArgs) Handles Panel1.Paint

    End Sub

    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        txtuser.Text = "Username"
        txtuser.Text = "Password"
    End Sub

    Private Sub TextBox2_GotFocus(sender As Object, e As EventArgs) Handles txtuser.GotFocus
        If txtuser.Text = "Username" Then
            txtuser.Text = ""
        End If
    End Sub

    Private Sub TextBox2_LostFocus(sender As Object, e As EventArgs) Handles txtuser.LostFocus
        If txtuser.Text = "" Then
            txtuser.Text = "Username"
        End If
    End Sub


    Private Sub TextBox1_GotFocus(sender As Object, e As EventArgs) Handles txtpass.GotFocus
        If txtpass.Text = "Password" Then
            txtpass.Text = ""
            txtpass.PasswordChar = "•"
        End If
    End Sub

    Private Sub TextBox1_LostFocus(sender As Object, e As EventArgs) Handles txtpass.LostFocus
        If txtpass.Text = "" Then
            txtpass.Text = "Password"
            txtpass.PasswordChar = "•"
        End If
    End Sub

    Private Sub btnLogin_Click(sender As Object, e As EventArgs) Handles btnLogin.Click
        Dim user As String = txtuser.Text
        Dim pass As String = txtPass.Text

        If user = "ehaboo771" And pass = "135792468" Then
            MessageBox.Show("Login Successful!")

            Dim main As New Form1()
            main.Show()
            Me.Hide()
        Else
            MessageBox.Show("Invalid username or password!")
        End If
    End Sub

    Private Sub btnCancel_Click(sender As Object, e As EventArgs) Handles btnCancel.Click
        Me.Close()

    End Sub
End Class
