Public Class Form1
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click


        Try
            ' Ask for input from TextBox1 (already string)
            Dim number As Integer = Convert.ToInt32(TextBox1.Text)


            Label1.Text = "The number you entered is: " & number.ToString()
        Catch ex As FormatException

            Label1.Text = "Invalid number. Please enter a valid integer."
        End Try
    End Sub




    Private Sub TextBox1_TextChanged(sender As Object, e As EventArgs) Handles TextBox1.TextChanged

    End Sub

    Private Sub Label1_Click(sender As Object, e As EventArgs) Handles Label1.Click

    End Sub
End Class
