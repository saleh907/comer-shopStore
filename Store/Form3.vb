Imports System.Data.SqlClient
Imports System.Data
Public Class Form3
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Try
            con.Open()
            Dim q As String = "select * from products"
            Dim da As New SqlDataAdapter(q, con)
            Dim ds As New DataSet

            da.Fill(ds)
            DataGridView1.DataSource = ds
            DataGridView1.DataMember = ds.Tables(0).ToString
        Catch ex As Exception
            MsgBox("error06=>" & ex.Message())
        Finally
            con.Close()
        End Try
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        con.Open()

        Try

            Dim q = "select * from sales"
            Dim da As New SqlDataAdapter(q, con)
            Dim ds As New DataSet

            da.Fill(ds)
            DataGridView1.DataSource = ds
            DataGridView1.DataMember = ds.Tables(0).TableName
        Catch ex As Exception
            MsgBox("error06=>" & ex.Message)
        Finally
            con.Close()
        End Try
    End Sub
    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        Try
            con.Open()
            Dim q As String = "select * from users"
            Dim da As New SqlDataAdapter(q, con)
            Dim ds As New DataSet

            da.Fill(ds)
            DataGridView1.DataSource = ds
            DataGridView1.DataMember = ds.Tables(0).ToString
        Catch ex As Exception
            MsgBox("error06=>" & ex.Message())
        Finally
            con.Close()
        End Try
    End Sub
End Class