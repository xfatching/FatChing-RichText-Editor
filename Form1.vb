Imports System.Runtime.InteropServices
Imports System.Globalization
Imports System.Threading

Public Class Form1

    Private currentFilePath As String = ""
    Private stringToPrint As String
    Public Shared SelectedLanguage As String = "en-US"
    Private stopRequested As Boolean = False
    Private WithEvents autoCloseTimer As New System.Windows.Forms.Timer()
    Private isAudioPlaying As Boolean = False
    Private Declare Function GetAsyncKeyState Lib "user32" (ByVal vKey As Integer) As Short
    Private player As System.Media.SoundPlayer
    Private t As System.Threading.Thread

    ' Import the Windows API to handle RTF printing
    <DllImport("user32.dll", CharSet:=CharSet.Auto)> _
    Private Shared Function SendMessage(ByVal hWnd As IntPtr, ByVal msg As Integer, ByVal wParam As IntPtr, ByVal lParam As IntPtr) As IntPtr
    End Function

    Private Const WM_USER As Integer = &H400
    Private Const EM_FORMATRANGE As Integer = WM_USER + 57

    <StructLayout(LayoutKind.Sequential)> _
    Private Structure RECT
        Public Left, Top, Right, Bottom As Integer
    End Structure

    <StructLayout(LayoutKind.Sequential)> _
    Private Structure FORMATRANGE
        Public hdc As IntPtr
        Public hdcTarget As IntPtr
        Public rc As RECT
        Public rcPage As RECT
        Public chrgFrom As Integer
        Public chrgTo As Integer
    End Structure

    Private Sub PrintToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles PrintToolStripMenuItem.Click, PrintToolStripButton.Click
        ' Prepare the text
        stringToPrint = RichTextBox1.Text

        ' Set up the dialog
        PrintDialog1.Document = PrintDocument1

        ' Show the dialog and print if the user clicks OK
        If PrintDialog1.ShowDialog() = DialogResult.OK Then
            PrintDocument1.Print()
        End If
    End Sub

    Private Sub PrintPreviewToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles PrintPreviewToolStripMenuItem.Click, PrintPreviewToolStripButton.Click
        ' Assign the document to the preview dialog
        PrintPreviewDialog1.Document = PrintDocument1

        ' Show the preview dialog
        PrintPreviewDialog1.ShowDialog()
    End Sub

    Private Sub PrintSetupToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles PrintSetupToolStripMenuItem.Click
        ' Link the document to the dialog
        PageSetupDialog1.Document = PrintDocument1

        ' Show the dialog and allow the user to modify settings
        PageSetupDialog1.ShowDialog()
    End Sub

    Private Sub CutToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CutToolStripMenuItem.Click
        RichTextBox1.Cut()
    End Sub

    Private Sub CopyToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CopyToolStripMenuItem.Click
        RichTextBox1.Copy()
    End Sub

    Private Sub PasteToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles PasteToolStripMenuItem.Click
        RichTextBox1.Paste()
    End Sub

    Private Sub SelectAllToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles SelectAllToolStripMenuItem.Click
        RichTextBox1.SelectAll()
    End Sub

    Private Sub UndoToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles UndoToolStripMenuItem.Click
        If RichTextBox1.CanUndo Then
            RichTextBox1.Undo()
        End If
    End Sub

    Private Sub RedoToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles RedoToolStripMenuItem.Click
        If RichTextBox1.CanRedo Then
            RichTextBox1.Redo()
        End If
    End Sub

    Private Sub ToggleFontStyle(ByVal style As FontStyle)
        If RichTextBox1.SelectionFont Is Nothing Then Return

        Dim currentFont As Font = RichTextBox1.SelectionFont
        Dim newFontStyle As FontStyle

        ' Check if the style is already applied using Bitwise AND
        If (currentFont.Style And style) = style Then
            ' Remove the style using Bitwise XOR
            newFontStyle = currentFont.Style Xor style
        Else
            ' Apply the style using Bitwise OR
            newFontStyle = currentFont.Style Or style
        End If

        ' Apply the new font to the selection
        RichTextBox1.SelectionFont = New Font(currentFont.FontFamily, currentFont.Size, newFontStyle)
    End Sub

    Private Sub BoldToolStripButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BoldToolStripButton.Click, BoldToolStripMenuItem.Click
        ToggleFontStyle(FontStyle.Bold)
    End Sub

    Private Sub ItalicToolStripButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ItalicToolStripButton.Click, ItalicToolStripMenuItem.Click
        ToggleFontStyle(FontStyle.Italic)
    End Sub

    Private Sub UnderlineToolStripButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles UnderlineToolStripButton.Click, UnderlineToolStripMenuItem.Click
        ToggleFontStyle(FontStyle.Underline)
    End Sub

    Private Sub ChangeFontSize(ByVal amount As Single)
        If RichTextBox1.SelectionFont IsNot Nothing Then
            Dim currentFont As Font = RichTextBox1.SelectionFont
            Dim newSize As Single = currentFont.Size + amount

            ' Ensure size doesn't go below 1
            If newSize < 1 Then newSize = 1

            RichTextBox1.SelectionFont = New Font(currentFont.FontFamily, newSize, currentFont.Style)
        End If
    End Sub

    Private Sub GlowFontToolStripButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles GlowFontToolStripButton.Click, GlowFontToolStripMenuItem.Click
        ChangeFontSize(1)
    End Sub

    Private Sub ShrinkFontToolStripButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ShrinkFontToolStripButton.Click, ShrinkFontToolStripMenuItem.Click
        ChangeFontSize(-1)
    End Sub

    Private Sub AlignLeftToolStripButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles AlignLeftToolStripButton.Click, LeftToolStripMenuItem.Click
        RichTextBox1.SelectionAlignment = HorizontalAlignment.Left
    End Sub

    Private Sub AlignCenterToolStripButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles AlignCenterToolStripButton.Click, CenterToolStripMenuItem.Click
        RichTextBox1.SelectionAlignment = HorizontalAlignment.Center
    End Sub

    Private Sub AlignRightToolStripButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles AlignRightToolStripButton.Click, RightToolStripMenuItem.Click
        RichTextBox1.SelectionAlignment = HorizontalAlignment.Right
    End Sub

    Private Sub SaveToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles SaveToolStripMenuItem.Click, SaveToolStripButton.Click
        ' If we don't have a file path yet, ask the user where to save
        If String.IsNullOrEmpty(currentFilePath) Then
            SaveFileDialog1.Filter = "Rich Text Format (*.rtf)|*.rtf"

            If SaveFileDialog1.ShowDialog() = DialogResult.OK Then
                currentFilePath = SaveFileDialog1.FileName
                RichTextBox1.SaveFile(currentFilePath, RichTextBoxStreamType.RichText)
            End If
        Else
            ' If we already know the path, just save directly to it
            RichTextBox1.SaveFile(currentFilePath, RichTextBoxStreamType.RichText)
            Me.Text = "FatChing RichText Editor [" & System.IO.Path.GetFileName(currentFilePath) & "]"
        End If
    End Sub

    Private Sub SaveAsToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles SaveAsToolStripMenuItem.Click
        ' Create a new SaveFileDialog
        Dim saveFile As New SaveFileDialog()

        ' Set filter to allow saving as RTF or Plain Text
        SaveFileDialog1.Filter = "Rich Text Format (*.rtf)|*.rtf"
        SaveFileDialog1.DefaultExt = "rtf"

        ' Show the dialog and check if user clicked "Save"
        If SaveFileDialog1.ShowDialog() = DialogResult.OK Then
            ' Save the RichTextBox content to the selected file path
            RichTextBox1.SaveFile(SaveFileDialog1.FileName, RichTextBoxStreamType.RichText)
            Me.Text = "FatChing RichText Editor [" & System.IO.Path.GetFileName(currentFilePath) & "]"
        End If
    End Sub

    Private Sub OpenToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles OpenToolStripMenuItem.Click, OpenToolStripButton.Click
        ' Set filter to only show RTF or Text files
        OpenFileDialog1.Filter = "Rich Text Format (*.rtf)|*.rtf"

        ' Show the dialog and check if the user selected a file
        If OpenFileDialog1.ShowDialog() = DialogResult.OK Then
            ' Load the file into the RichTextBox
            RichTextBox1.LoadFile(OpenFileDialog1.FileName, RichTextBoxStreamType.RichText)

            ' Update your tracking variable so the "Save" function knows the path
            currentFilePath = OpenFileDialog1.FileName
            Me.Text = "FatChing RichText Editor [" & System.IO.Path.GetFileName(currentFilePath) & "]"
        End If
    End Sub

    Private Sub DocToPrint_PrintPage(ByVal sender As Object, ByVal e As System.Drawing.Printing.PrintPageEventArgs) Handles PrintDocument1.PrintPage
        ' 1. Declare the handle variable
        Dim hdc As IntPtr = e.Graphics.GetHdc()

        Try
            ' 2. Define the structures
            Dim fmtRange As New FORMATRANGE
            Dim rectToPrint As New RECT
            Dim rectPage As New RECT

            ' 3. Set the coordinates (Twips conversion)
            rectToPrint.Top = e.MarginBounds.Top * 14.4
            rectToPrint.Bottom = e.MarginBounds.Bottom * 14.4
            rectToPrint.Left = e.MarginBounds.Left * 14.4
            rectToPrint.Right = e.MarginBounds.Right * 14.4

            rectPage.Top = e.PageBounds.Top * 14.4
            rectPage.Bottom = e.PageBounds.Bottom * 14.4
            rectPage.Left = e.PageBounds.Left * 14.4
            rectPage.Right = e.PageBounds.Right * 14.4

            ' 4. Assign the handle to the structure
            fmtRange.hdc = hdc
            fmtRange.hdcTarget = hdc
            fmtRange.rc = rectToPrint
            fmtRange.rcPage = rectPage
            fmtRange.chrgFrom = 0
            fmtRange.chrgTo = -1

            ' 5. Send the print message to the RichTextBox
            Dim ptrFmtRange As IntPtr = Marshal.AllocCoTaskMem(Marshal.SizeOf(fmtRange))
            Marshal.StructureToPtr(fmtRange, ptrFmtRange, False)

            ' This is the actual call to send the text to the printer
            SendMessage(RichTextBox1.Handle, EM_FORMATRANGE, New IntPtr(1), ptrFmtRange)

            ' 6. Clean up
            Marshal.FreeCoTaskMem(ptrFmtRange)
            e.HasMorePages = False

        Finally
            ' 7. Release the handle safely
            e.Graphics.ReleaseHdc(hdc)
        End Try
    End Sub

    Private Sub NewToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles NewToolStripMenuItem.Click, NewToolStripButton.Click
        ' 1. Optional: Prompt to save if there is text in the box
        If RichTextBox1.TextLength > 0 Then
            Dim result As DialogResult = MessageBox.Show("Do you want to save changes before starting a new file?", _
                                                         "New Document", MessageBoxButtons.YesNoCancel)

            If result = DialogResult.Yes Then
                ' Call your existing Save routine
                SaveToolStripMenuItem_Click(sender, e)
            ElseIf result = DialogResult.Cancel Then
                ' Stop the process if the user cancels
                Return
            End If
        End If

        ' 2. Clear the editor
        RichTextBox1.Clear()

        ' 3. Reset the file path variable
        currentFilePath = ""

        Me.Text = "FatChing RichText Editor [Untitled]"

        ' 4. Clear undo/redo buffers if desired
        RichTextBox1.ClearUndo()
    End Sub

    Private Sub FontToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles FontToolStripMenuItem.Click

    End Sub

    Private Sub ResetToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ResetToolStripMenuItem.Click
        ' 1. Check if there is text selected
        If RichTextBox1.SelectionLength > 0 Then
            ' 2. Define your "Default" style
            Dim defaultFont As New Font("Arial", 9, FontStyle.Regular)

            ' 3. Apply the default font and color
            RichTextBox1.SelectionFont = defaultFont
            RichTextBox1.SelectionColor = Color.Black

            ' 4. Optional: Reset alignment to left
            RichTextBox1.SelectionAlignment = HorizontalAlignment.Left
        End If
    End Sub

    Private Sub FontToolStripMenuItem1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles FontToolStripMenuItem1.Click, ToolStripButton1.Click
        ' 1. Configure the FontDialog
        FontDialog1.ShowColor = True ' Allows users to change text color too
        FontDialog1.Font = RichTextBox1.SelectionFont
        FontDialog1.Color = RichTextBox1.SelectionColor

        ' 2. Show the dialog and check if the user clicked OK
        If FontDialog1.ShowDialog() = DialogResult.OK Then
            ' 3. Apply the selected font and color to the selected text
            RichTextBox1.SelectionFont = FontDialog1.Font
            RichTextBox1.SelectionColor = FontDialog1.Color
        End If
    End Sub

    Private Sub AboutToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles AboutToolStripMenuItem.Click
        Dim SubWindow1 As New Form2
        SubWindow1.Show()
    End Sub

    Private Sub ApplyStyle(ByVal fontName As String, ByVal fontSize As Single, ByVal isBold As Boolean, ByVal color As Color, ByVal align As HorizontalAlignment)
        If RichTextBox1.SelectionFont Is Nothing Then Return

        Dim style As FontStyle = If(isBold, FontStyle.Bold, FontStyle.Regular)
        RichTextBox1.SelectionFont = New Font(fontName, fontSize, style)
        RichTextBox1.SelectionColor = color
        RichTextBox1.SelectionAlignment = align
    End Sub

    Private Sub TitleToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles TitleToolStripMenuItem.Click
        ApplyStyle("Arial", 24, True, Color.Black, HorizontalAlignment.Center)
    End Sub

    Private Sub SubtitleToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles SubtitleToolStripMenuItem.Click
        ApplyStyle("Arial", 12, True, Color.Black, HorizontalAlignment.Center)
    End Sub

    Private Sub SummaryToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles SummaryToolStripMenuItem.Click
        ApplyStyle("Arial", 9, False, Color.Black, HorizontalAlignment.Left)
    End Sub

    Private Sub CaptionToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CaptionToolStripMenuItem.Click
        ApplyStyle("Arial", 7, False, Color.Gray, HorizontalAlignment.Left)
    End Sub

    Private Sub Form1_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        RichTextBox1.DetectUrls = True

        Thread.CurrentThread.CurrentUICulture = System.Globalization.CultureInfo.InstalledUICulture
    End Sub

    Private Sub ToolStripButton2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ToolStripButton2.Click
        MsgBox("Something wrong happened during loading", MsgBoxStyle.Critical, "FatChing RichText Editor")
    End Sub

    Private Sub UpdateWindowTitle()
        Dim currentLang As String = System.Threading.Thread.CurrentThread.CurrentUICulture.Name

        If String.IsNullOrEmpty(currentFilePath) Then
            Me.Text = "FatChing RichText Editor - [Untitled]"
            If currentLang = "zh-TW" Then
                Me.Text = "FatChing RichText Editor - [未命名]"
            End If
            If currentLang = "zh-CN" Then
                Me.Text = "FatChing RichText Editor - [未命名]"
            End If
            If currentLang = "zh-CHT" Then
                Me.Text = "FatChing RichText Editor - [未命名]"
            End If
            If currentLang = "zh-Hant" Then
                Me.Text = "FatChing RichText Editor - [未命名]"
            End If
            If currentLang = "zh-CHS" Then
                Me.Text = "FatChing RichText Editor - [未命名]"
            End If
            If currentLang = "zh-Hans" Then
                Me.Text = "FatChing RichText Editor - [未命名]"
            End If
        Else
            Me.Text = "FatChing RichText Editor - [" & System.IO.Path.GetFileName(currentFilePath) & "]"
        End If
    End Sub

    Private Sub IndexToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ContentsToolStripMenuItem.Click, IndexToolStripMenuItem.Click, HelpToolStripButton.Click
        Dim helpFilePath As String = Application.StartupPath & "\helpdocumentation.chm"
        Help.ShowHelp(Me, helpFilePath)
    End Sub

    Private Sub DefaultToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles DefaultToolStripMenuItem.Click
        Thread.CurrentThread.CurrentUICulture = CultureInfo.InvariantCulture
    End Sub

    Private Sub EnglishToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles EnglishToolStripMenuItem.Click
        ChangeLanguage("en-US")
    End Sub

    Private Sub ChangeLanguage(ByVal cultureCode As String)
        ' 1. Set the culture for the thread
        Dim culture As New System.Globalization.CultureInfo(cultureCode)
        System.Threading.Thread.CurrentThread.CurrentUICulture = culture

        ' 2. Create the Manager using the correct BaseName
        ' "FatChing_RichText_Editor" must match your Namespace
        ' "Form1" must match the filename of your form
        Dim rm As New System.Resources.ResourceManager("FatChing_RichText_Editor.Form1", GetType(Form1).Assembly)

        ' 3. Apply the resources to the form
        Dim res As New System.ComponentModel.ComponentResourceManager(GetType(Form1))

        ' Loop through all controls and apply
        For Each ctrl As Control In Me.Controls
            res.ApplyResources(ctrl, ctrl.Name, culture)
        Next

        ' Apply to the form itself
        res.ApplyResources(Me, "$this", culture)
    End Sub

    Private Sub ApplyResources(ByVal res As System.ComponentModel.ComponentResourceManager, ByVal ctrl As Control)
        ' Apply to the form itself
        Me.Text = "TESTING LANGUAGE CHANGE (3)"
        res.ApplyResources(ctrl, ctrl.Name)

        ' Apply to all child controls (buttons, labels, menus, etc.)
        For Each child As Control In ctrl.Controls
            ApplyResources(res, child)
        Next

        ' If you have a MenuStrip, you need to apply it separately
        If TypeOf ctrl Is Form Then
            Dim f As Form = DirectCast(ctrl, Form)
            If Not f.MainMenuStrip Is Nothing Then
                For Each item As ToolStripItem In f.MainMenuStrip.Items
                    res.ApplyResources(item, item.Name)
                Next
            End If
        End If
        Me.Text = "TESTING LANGUAGE CHANGE (4)"
    End Sub

    Private Sub ChineseToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ChineseToolStripMenuItem.Click
        ChangeLanguage("zh-TW")
    End Sub

    Private Sub SimplToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles SimplToolStripMenuItem.Click
        ChangeLanguage("zh-CN")
    End Sub

    Public Sub New()
        ' 1. This tells .NET to use the language the user has set for their PC
        ' If the PC is set to Traditional Chinese, this will automatically 
        ' look for the "zh-TW" or "zh-Hant" folder.
        Dim userCulture As System.Globalization.CultureInfo = _
        System.Globalization.CultureInfo.CurrentUICulture

        System.Threading.Thread.CurrentThread.CurrentUICulture = userCulture
        System.Threading.Thread.CurrentThread.CurrentCulture = userCulture

        ' 2. Now draw the UI
        InitializeComponent()

        '' Force the application to use English-US
        'Dim forcedCulture As New System.Globalization.CultureInfo("en-US")
        'System.Threading.Thread.CurrentThread.CurrentUICulture = forcedCulture
        'System.Threading.Thread.CurrentThread.CurrentCulture = forcedCulture

        'InitializeComponent()
    End Sub

    Private Sub From_Closing(ByVal sender As Object, ByVal e As System.Windows.Forms.FormClosingEventArgs) Handles MyBase.FormClosing

    End Sub

    Private Sub BrowserToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BrowserToolStripMenuItem.Click
        Dim Web As New InterentViewer
        Web.OpenUrl("https://xfatching.pages.dev")
        Web.Show()
    End Sub

    Private Sub Form2_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles RichTextBox1.KeyDown
        '' 1. Check for NumPad9
        '' 2. Use GetAsyncKeyState to check if Home is ALSO held down
        '' The value -32768 indicates the key is currently down
        'If e.KeyCode = Keys.Home Then
        '' DO NOT set visibility here, because you have to wait for the thread to start
        'stopRequested = False

        'Form2.Secret3Flp.Visible = True
        'Form2.Show()

        't = New System.Threading.Thread(AddressOf PlayAudioThread2)
        't.Start()
        'End If
    End Sub

    ' This is the separate sub that runs in the background
    Private Sub PlayAudioThread2()
        Dim wavPath As String = Application.StartupPath & "\audio3.wav"
        player = New System.Media.SoundPlayer(wavPath)

        ' 1. Show the panel from the background thread safely

        player.Play()

        While player IsNot Nothing AndAlso Not stopRequested
            System.Threading.Thread.Sleep(100)
        End While

        ' 2. Hide the panel only AFTER the loop ends
        Form2.Secret3Flp.Visible = False
        Form2.Close()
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
    End Sub
End Class
