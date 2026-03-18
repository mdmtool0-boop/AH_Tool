Imports AH_Tools.AH_Tools.advanced
Imports AH_Tools.ColokToolUI
Imports DevExpress.XtraEditors
Public Class Form_Login
    Public Randomcode As String = "12345678"
    Private Sub Btn_Login_Click(sender As Object, e As EventArgs) Handles Btn_Login.Click
        Try
            Cursor = Cursors.WaitCursor
            Main.SharedUI.status(labelstatus, "Connecting Server...", Color.White)
            If String.IsNullOrEmpty(username_txt.Text) Then
                Main.SharedUI.status(labelstatus, "Email not foud", Color.Red)
                Cursor = Cursors.Default
                Return
            ElseIf String.IsNullOrEmpty(password_txt.Text) Then
                Main.SharedUI.status(labelstatus, "Password not foud", Color.Red)
                Cursor = Cursors.Default
                Return
            End If
            If innet.ping() Then
                Main.SharedUI.status(labelstatus, "Connecting Server...OK", Color.White)
                Delay(0.5)
                Main.SharedUI.status(labelstatus, "Checking Account...", Color.White)
                If User_Login.Login_check(username_txt.Text, password_txt.Text) Then
                    If User_Reg.Login.Status <> "success" Then
                        Main.SharedUI.status(labelstatus, "Checking Account...failed", Color.Red)
                        Cursor = Cursors.Default
                    ElseIf User_Reg.Login.Status = "success" Then
                        Main.SharedUI.status(labelstatus, "Checking Account...OK", Color.White)
                        Delay(1.0)
                        Main.SharedUI.status(labelstatus, "Validating User Licence...", Color.White)
                        Dim ExpiryDate = User_Reg.Login.Experied
                        If User_Reg.Login.HWid = Main.MyHWID Then
                            If Not User_Login.Update_last(User_Reg.Login.UserName, password_txt.Text) Then
                                Main.SharedUI.status(labelstatus, "Validating User Licence...failed", Color.Red)
                                Delay(5.0)
                                Main.SharedUI.status(labelstatus, "Update Last Time Failed", Color.Red)
                                Cursor = Cursors.Default
                            Else
                                If User_Reg.Login.Status = "filed" Then
                                    Main.SharedUI.status(labelstatus, "Checking Account...failed", Color.Red)
                                    Cursor = Cursors.Default
                                    Return
                                End If
                                If ExpiryDate < DateTime.Now Then
                                    Main.SharedUI.status(labelstatus, "Validating User Licence...Failed", Color.White)
                                    Delay(5.0)
                                    Main.SharedUI.status(labelstatus, "Account Expired :" & User_Reg.Login.Experied, Color.Red)
                                Else
                                    Main.SharedUI.status(labelstatus, "Validating User Licence...OK", Color.White)
                                    Main.SharedUI.status(labelstatus, "Checking account security...", Color.White)
                                    Delay(5.0)
                                    If User_Reg.Login.State = "Bloked" Then
                                        Main.SharedUI.status(labelstatus, "Checking account security...Failed", Color.White)
                                        Delay(5.0)
                                        Main.SharedUI.status(labelstatus, "Account has been blocked", Color.White)
                                    Else
                                        Main.SharedUI.status(labelstatus, "Checking account security...OK", Color.White)
                                        Main.SharedUI.SaveAccount(username_txt.Text, password_txt.Text, Remember.Checked)
                                        Main.SharedUI.PNL_CELL.Controls.Clear()
                                        Main.SharedUI.PNL_CELL.Controls.Add(Main.Home_Menu)
                                        Main.Home_Menu.BringToFront()
                                        Main.Home_Menu.Dock = DockStyle.Fill
                                        Main.SharedUI.IM1.Text = User_Reg.Login.Experied
                                        Main.SharedUI.Btn_set.Visible = True
                                        Main.SharedUI.SimpleButton1.Visible = True
                                    End If
                                End If
                            End If
                        Else
                            Dim loginsekarang As Date = User_Reg.Login.Last
                            If loginsekarang.ToString("d/MM/yyyy H") = DateTime.Now.ToString("d/MM/yyyy H") Then
                                Delay(5.0)
                                Main.SharedUI.status(labelstatus, "Your account is logged in at " & loginsekarang.ToString("H:m:ss"), Color.Red)
                                Cursor = Cursors.Default
                            Else
                                Main.SharedUI.status(labelstatus, "Update Hwid To New Computer...", Color.White)
                                If User_Login.Reset_HWID(User_Reg.Login.UserName, User_Reg.Login.Userid, Main.MyHWID) Then
                                    If User_Reg.Login.Status = "filed" Then
                                        Main.SharedUI.status(labelstatus, "Checking Account...failed", Color.Red)
                                        Cursor = Cursors.Default
                                        Return
                                    End If
                                    Main.SharedUI.status(labelstatus, "Update Last to server...", Color.White)
                                    If Not User_Login.Update_last(User_Reg.Login.UserName, password_txt.Text) Then
                                        Main.SharedUI.status(labelstatus, "Update Last to server...failed", Color.Red)
                                        Delay(5.0)
                                        Main.SharedUI.status(labelstatus, "Update Last Time Failed", Color.Red)
                                        Cursor = Cursors.Default
                                    Else
                                        If User_Reg.Login.Status = "filed" Then
                                            Main.SharedUI.status(labelstatus, "Checking Account...failed", Color.Red)
                                            Cursor = Cursors.Default
                                            Return
                                        End If
                                        If ExpiryDate < DateTime.Now Then
                                            Main.SharedUI.status(labelstatus, "Validating User Licence...Failed", Color.White)
                                            Delay(5.0)
                                            Main.SharedUI.status(labelstatus, "Account Expired :" & User_Reg.Login.Experied, Color.Red)
                                        Else
                                            Main.SharedUI.status(labelstatus, "Validating User Licence...OK", Color.White)
                                            Main.SharedUI.status(labelstatus, "Checking account security...", Color.White)
                                            Delay(5.0)
                                            If User_Reg.Login.State = "Bloked" Then
                                                Main.SharedUI.status(labelstatus, "Checking account security...Failed", Color.White)
                                                Delay(5.0)
                                                Main.SharedUI.status(labelstatus, "Account has been blocked", Color.White)
                                            Else
                                                Main.SharedUI.status(labelstatus, "Checking account security...OK", Color.White)
                                                Main.SharedUI.SaveAccount(username_txt.Text, password_txt.Text, Remember.Checked)
                                                Main.SharedUI.PNL_CELL.Controls.Clear()
                                                Main.SharedUI.PNL_CELL.Controls.Add(Main.Home_Menu)
                                                Main.Home_Menu.BringToFront()
                                                Main.Home_Menu.Dock = DockStyle.Fill
                                                Main.SharedUI.IM1.Text = User_Reg.Login.Experied
                                                Main.SharedUI.Btn_set.Visible = True
                                                Main.SharedUI.SimpleButton1.Visible = True
                                            End If
                                        End If
                                    End If
                                Else
                                    Main.SharedUI.status(labelstatus, "Update Hwid To New Computer...failed", Color.Red)
                                End If
                            End If
                        End If
                    Else
                        Delay(1.0)
                        Main.SharedUI.status(labelstatus, User_Reg.Login.Status, Color.Red)
                    End If
                Else
                    Main.SharedUI.status(labelstatus, User_Reg.Login.Status, Color.Red)
                End If
            Else
                Main.SharedUI.status(labelstatus, User_Reg.Login.Status, Color.Red)
            End If
        Catch ex As Exception
            Main.SharedUI.status(labelstatus, $"{ex.Message}", Color.Red)
        End Try
        Cursor = Cursors.Default
    End Sub

    Private Sub Btn_Register_Click(sender As Object, e As EventArgs) Handles Btn_Register.Click
        If Userregisterd.Text = "" Then
            XtraMessageBox.Show("Please Insert UserName", "Confirmation")
            Return
        End If
        If Txt_Email.Text = "" Then
            XtraMessageBox.Show("Please Insert Email", "Confirmation")
            Return
        End If
        If Txt_VerPass.Text = "" Then
            XtraMessageBox.Show("Please Insert Password", "Confirmation")
            Return
        End If
        Cursor = Cursors.WaitCursor
        Main.SharedUI.status(labelstatus, "Connecting to server.... ", Color.White)
        Dim RegHwid = Main.MyHWID
        Try
            If innet.ping() Then
                If User_Login.AccondId00(Userregisterd.Text, Txt_Email.Text, Txt_VerPass.Text, RegHwid) Then
                    Main.SharedUI.status(labelstatus, "Connecting to server.... OK", Color.White)
                    Delay(2)
                    Main.SharedUI.status(labelstatus, "Creating New Account...", Color.White)
                    Delay(2)
                    If User_Reg.Login.Status = "done" Then
                        Main.SharedUI.status(labelstatus, "Creating New Account...Success", Color.White)
                        Delay(2)
                        username_txt.Text = Userregisterd.Text
                        password_txt.Text = Txt_VerPass.Text
                        pnl_reg.Visible = False
                        pnl_log.Visible = True
                        Main.SharedUI.status(labelstatus, "Please Login To Continue", Color.White)
                    Else
                        Main.SharedUI.status(labelstatus, "Creating New Account...fail", Color.Red)
                        Delay(2)
                        Main.SharedUI.status(labelstatus, User_Reg.Login.Status, Color.Red)
                    End If
                End If
            End If
        Catch ex As Exception
            Main.SharedUI.status(labelstatus, ex.Message, Color.Red)
        End Try
        Cursor = Cursors.Default
    End Sub

    Private Sub LinkLabel2_LinkClicked(sender As Object, e As LinkLabelLinkClickedEventArgs) Handles LinkLabel2.LinkClicked
        pnl_reg.Visible = False
        pnl_log.Visible = True
    End Sub

    Private Sub LinkLabel1_LinkClicked(sender As Object, e As LinkLabelLinkClickedEventArgs) Handles LinkLabel1.LinkClicked
        pnl_reg.Visible = True
        pnl_log.Visible = False
    End Sub

    Private Sub LinkLabel3_LinkClicked(sender As Object, e As LinkLabelLinkClickedEventArgs) Handles LinkLabel3.LinkClicked
        pnl_log.Visible = False
        pnl_reg.Visible = False
        pnl_reset.Visible = True
    End Sub

    Private Sub LinkLabel4_LinkClicked(sender As Object, e As LinkLabelLinkClickedEventArgs) Handles LinkLabel4.LinkClicked
        pnl_log.Visible = True
        pnl_reg.Visible = False
        pnl_reset.Visible = False
    End Sub

    Private Sub SimpleButton4_Click(sender As Object, e As EventArgs) Handles SimpleButton4.Click
        Cursor = Cursors.WaitCursor
        If otp_email.Text = "" Then
            XtraMessageBox.Show("Please Insert EMAIL", "Confirmation")
            Cursor = Cursors.Default
            Return
        End If
        Try
            Dim rand As New Random()
            Randomcode = (rand.Next(999999999).ToString())
            Console.WriteLine("code:" & Randomcode)
            Main.SharedUI.status(labelstatus, "Connecting to server....", Color.White)
            If innet.ping() Then
                Delay(2)
                Main.SharedUI.status(labelstatus, "Connecting to server.... OK", Color.White)
                Delay(2)
                Main.SharedUI.status(labelstatus, "Sending OTP To Email...", Color.White)
                If User_Login.Send_Ver(otp_email.Text, Randomcode) Then
                    Main.SharedUI.status(labelstatus, "Sending OTP To Email... OK", Color.White)
                    Delay(2)
                    Main.SharedUI.status(labelstatus, "Connecting to status...", Color.White)
                    If User_Reg.Login.Status = "done" Then
                        Delay(2)
                        Main.SharedUI.status(labelstatus, "Connecting to status...OK", Color.White)
                        Main.SharedUI.status(labelstatus, "The verification email has been sent, please check it", Color.GreenYellow)
                    Else
                        Main.SharedUI.status(labelstatus, User_Reg.Login.Status, Color.White)
                    End If
                Else
                    Main.SharedUI.status(labelstatus, "Sending OTP To Email...fail", Color.White)
                End If
            Else
                Main.SharedUI.status(labelstatus, "Connecting to server....fail", Color.White)
            End If
        Catch ex As Exception
            Main.SharedUI.status(labelstatus, ex.Message, Color.Red)
        End Try
        Cursor = Cursors.Default
    End Sub

    Private Sub SimpleButton3_Click(sender As Object, e As EventArgs) Handles SimpleButton3.Click
        Cursor = Cursors.WaitCursor
        If otp_email.Text = "" Then
            XtraMessageBox.Show("Please Insert OTP Code", "Confirmation")
            Cursor = Cursors.Default
            Return
        End If
        If otp_email.Text = "" Then
            XtraMessageBox.Show("Please Insert New Password", "Confirmation")
            Cursor = Cursors.Default
            Return
        End If
        Try
            Main.SharedUI.status(labelstatus, "Connecting to server....", Color.White)
            If innet.ping() Then
                Delay(2)
                Main.SharedUI.status(labelstatus, "Connecting to server.... OK", Color.White)
                Delay(2)
                Main.SharedUI.status(labelstatus, "Resetting pasword....", Color.White)
                If otp_ver.Text = Randomcode Then
                    If User_Login.Reset_Password(otp_email.Text, otp_pass.Text) Then
                        If User_Reg.Login.Status = "done" Then
                            Delay(2)
                            Main.SharedUI.status(labelstatus, "Resetting pasword....OK", Color.White)
                            Delay(2)
                            Main.SharedUI.status(labelstatus, "Please Login To Continue", Color.GreenYellow)
                        Else
                            Delay(2)
                            Main.SharedUI.status(labelstatus, "Resetting pasword....fail", Color.White)
                        End If
                    Else
                        Delay(2)
                        Main.SharedUI.status(labelstatus, "Resetting pasword....fail", Color.White)
                    End If
                Else
                    Main.SharedUI.status(labelstatus, "Password Has Been Changed Please login", Color.Red)
                End If
            End If
        Catch ex As Exception
            Cursor = Cursors.Default
        End Try
        Cursor = Cursors.Default
    End Sub

    Private Sub SimpleButton2_Click(sender As Object, e As EventArgs) Handles SimpleButton2.Click
        If otp_pass.Properties.UseSystemPasswordChar = True Then
            otp_pass.Properties.UseSystemPasswordChar = False
        Else
            otp_pass.Properties.UseSystemPasswordChar = True
        End If
    End Sub

    Private Sub BtShowpwod_Click(sender As Object, e As EventArgs) Handles BtShowpwod.Click
        If password_txt.Properties.UseSystemPasswordChar = True Then
            password_txt.Properties.UseSystemPasswordChar = False
        Else
            password_txt.Properties.UseSystemPasswordChar = True
        End If
    End Sub

    Private Sub SimpleButton1_Click(sender As Object, e As EventArgs) Handles SimpleButton1.Click
        If Txt_VerPass.Properties.UseSystemPasswordChar = True Then
            Txt_VerPass.Properties.UseSystemPasswordChar = False
        Else
            Txt_VerPass.Properties.UseSystemPasswordChar = True
        End If
    End Sub
End Class
