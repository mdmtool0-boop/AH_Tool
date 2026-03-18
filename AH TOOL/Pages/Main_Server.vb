Public Class Main_Server
    Public Sub Loadinglock()
        lbl_hwid.Text = User_Reg.Login.HWid
        lbl_userid.Text = User_Reg.Login.Userid
        lbl_username.Text = User_Reg.Login.UserName
        lbl_email.Text = User_Reg.Login.Email
        History_view.Rows.Clear()
        User_Services.History_List(User_Reg.Login.Userid, History_view)
    End Sub
    Private Sub SimpleButton1_Click(sender As Object, e As EventArgs) Handles SimpleButton1.Click
        History_view.Rows.Clear()
        User_Services.History_List(User_Reg.Login.Userid, History_view)
    End Sub
End Class
