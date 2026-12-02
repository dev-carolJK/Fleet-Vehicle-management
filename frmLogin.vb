
Public Class frmLogin

    Private Sub btnLogin_Click(sender As Object, e As EventArgs) Handles btnLogin.Click

        If txtUsername.Text = "admin" And txtPassword.Text = "1234" Then

            MessageBox.Show("Login successful!",
                            "Fleet Vehicle Management",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information)

        Else

            MessageBox.Show("Invalid username or password.",
                            "Login Failed",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Error)

        End If

    End Sub


    Private Sub btnExit_Click(sender As Object, e As EventArgs) Handles btnExit.Click

        Me.Close()

    End Sub

End Class

