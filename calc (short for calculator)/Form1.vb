Public Class Form1

    Dim Input As String = ""
    Private Sub DEL_Click(sender As Object, e As EventArgs)

    End Sub

    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load


    End Sub

    Private Sub TextBox1_TextChanged(sender As Object, e As EventArgs) Handles TextBox1.TextChanged

    End Sub

    Private Sub b1_Click(sender As Object, e As EventArgs) Handles b1.Click
        txtDisplay.Text += "1"
    End Sub

    Private Sub b2_Click(sender As Object, e As EventArgs) Handles b2.Click
        txtDisplay.Text += "2"
    End Sub

    Private Sub b0_Click(sender As Object, e As EventArgs) Handles b0.Click
        txtDisplay.Text += "0"
    End Sub

    Private Sub b3_Click(sender As Object, e As EventArgs) Handles b3.Click
        txtDisplay.Text += "3"
    End Sub

    Private Sub bdec_Click(sender As Object, e As EventArgs) Handles bdec.Click
        txtDisplay.Text += "."
    End Sub

    Private Sub b4_Click(sender As Object, e As EventArgs) Handles b4.Click
        txtDisplay.Text += "4"
    End Sub

    Private Sub b5_Click(sender As Object, e As EventArgs) Handles b5.Click
        txtDisplay.Text += "5"
    End Sub

    Private Sub b6_Click(sender As Object, e As EventArgs) Handles b6.Click
        txtDisplay.Text += "6"
    End Sub

    Private Sub b9_Click(sender As Object, e As EventArgs) Handles b9.Click
        txtDisplay.Text += "9"
    End Sub

    Private Sub b8_Click(sender As Object, e As EventArgs) Handles b8.Click
        txtDisplay.Text += "8"
    End Sub

    Private Sub b7_Click(sender As Object, e As EventArgs) Handles b7.Click
        txtDisplay.Text += "7"
    End Sub

    Private Sub bsum_Click(sender As Object, e As EventArgs) Handles bsum.Click
        txtDisplay.Text += "+"
    End Sub

    Private Sub bsub_Click(sender As Object, e As EventArgs) Handles bsub.Click
        txtDisplay.Text += "-"
    End Sub

    Private Sub bmul_Click(sender As Object, e As EventArgs) Handles bmul.Click
        txtDisplay.Text += "*"
    End Sub

    Private Sub bdiv_Click(sender As Object, e As EventArgs) Handles bdiv.Click
        txtDisplay.Text += "/"
    End Sub

    Private Sub bper_Click(sender As Object, e As EventArgs) Handles bper.Click
        txtDisplay.Text += "%"
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        txtDisplay.Text = ""
    End Sub

    Private Sub bequ_Click(sender As Object, e As EventArgs) Handles bequ.Click
        Try
            Dim expression As String = txtDisplay.Text
            Dim result As Object = New DataTable().Compute(expression, "")
            txtDisplay.Text = result.ToString()
        Catch ex As Exception
            txtDisplay.Text = ""
        End Try

    End Sub
End Class
