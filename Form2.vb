Imports System.Media
Imports System.Threading

Public Class Form2
    Private player As System.Media.SoundPlayer
    Private t As System.Threading.Thread
    Private stopRequested As Boolean = False
    Private WithEvents autoCloseTimer As New System.Windows.Forms.Timer()
    Private isAudioPlaying As Boolean = False
    Private Declare Function GetAsyncKeyState Lib "user32" (ByVal vKey As Integer) As Short

    Private Sub ToolStripButton1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ToolStripButton1.Click, Button1.Click, Button2.Click
        Me.Close()
    End Sub

    Private Sub FcsToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles FcsToolStripMenuItem.Click
        '' DO NOT set visibility here, because you have to wait for the thread to start
        'stopRequested = False
        't = New System.Threading.Thread(AddressOf PlayAudioThread)
        't.Start()
    End Sub

    ' This is the separate sub that runs in the background
    Private Sub PlayAudioThread()
        Dim wavPath As String = Application.StartupPath & "\audio1.wav"
        player = New System.Media.SoundPlayer(wavPath)

        ' 1. Show the panel from the background thread safely
        Me.Invoke(New MethodInvoker(AddressOf ShowSecretPanel))

        player.Play()

        While player IsNot Nothing AndAlso Not stopRequested
            System.Threading.Thread.Sleep(100)
        End While

        ' 2. Hide the panel only AFTER the loop ends
        Me.Invoke(New MethodInvoker(AddressOf ShowFinishedMessage))
    End Sub

    ' These must be defined outside the thread sub:
    Private Sub ShowSecretPanel()
        Secret1Flp.Visible = True
    End Sub

    Private Sub ShowFinishedMessage()
        Secret1Flp.Visible = False
    End Sub

    Private Sub Secret1Flp_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Secret1Flp.Click
        ' Get the open instance of Form1
        ' Note: If Form1 is not open, you must create it first
        Dim web As New InterentViewer

        If web IsNot Nothing Then
            web.OpenUrl("https://fchtmlhelp.pages.dev/xfatching/FcRtfEv1/Secret1FlpRedirection.htm")
            web.Show() ' Bring it to the front
            web.Focus()
        End If
    End Sub

    Private Sub Form2_FormClosing(ByVal sender As Object, ByVal e As System.Windows.Forms.FormClosingEventArgs) Handles MyBase.FormClosing
        ' Now this will work because "stopRequested" is visible here
        stopRequested = True

        If player IsNot Nothing Then
            player.Stop()
            player.Dispose()
        End If

        If t IsNot Nothing AndAlso t.IsAlive Then
            t.Abort()
        End If

        Secret3Flp.Visible = False
    End Sub

    Private Sub Secret2Flp_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Secret2Flp.Click
        ' Get the open instance of Form1
        ' Note: If Form1 is not open, you must create it first
        Dim web As New InterentViewer

        If Web IsNot Nothing Then
            Web.OpenUrl("https://fchtmlhelp.pages.dev/xfatching/FcRtfEv1/thewackywatch.com.rtf")
            Web.Show() ' Bring it to the front
            Web.Focus()
        End If
    End Sub

    Private Sub Form1_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles TextBox2.KeyDown
        '' Check if the Insert key was pressed
        'If e.Control AndAlso e.KeyCode = Keys.Insert Then
        '' 1. Show the button
        'Secret2Flp.Visible = True

        '' 2. Start the timer to hide it later
        'Timer1.Start()
        'End If
    End Sub

    Private Sub Timer1_Tick(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Timer1.Tick
        ' 1. Hide the button
        Secret2Flp.Visible = False

        ' 2. Stop the timer so it doesn't keep running
        Timer1.Stop()
    End Sub

    Private Sub Secret3Flp_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Secret3Flp.Click
        Dim appPath As String = Application.StartupPath
        Dim fullPath As String = System.IO.Path.Combine(System.IO.Path.Combine(appPath, "DataExtracting"), "Patched Editor.exe")

        Try
            ' Use Process.Start to open the file
            Process.Start(fullPath)
        Catch ex As Exception
            MsgBox("Your PC don't want to do that...", MsgBoxStyle.Exclamation, "FatChing RichText Editor")
        End Try
    End Sub
End Class