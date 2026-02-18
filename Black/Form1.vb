Imports System.Runtime.InteropServices
Imports System.Management

Public Class Form1
    Dim rand As New Random
    Dim Jahat As Integer
    Const Gaam As Integer = 7
    'Const Brights As Integer = 15
    Dim LabWidth As Integer
    Dim LabHeight As Integer
    Dim FormWidth As Integer
    Dim FormHeight As Integer
    Dim NewX As Integer
    Dim NewY As Integer
    Dim sTime As Date
    Dim CurStatus As Boolean
    Dim rRand, gRand, bRand As Integer
    'Dim nTime, tTime, bTime As Integer
    'Dim curBright, bPercent As Integer
    'Dim label2 As New Label

    Public WM_SYSCOMMAND As Integer = &H112
    Public SC_MONITORPOWER As Integer = &HF170
    Public HWND_BROADCAST As Integer = &HFFFF
    Public INPUT_MOUSE As Integer = 0
    Public MOUSEEVENTF_MOVE As Integer = 1


    '<DllImport("user32.dll")>
    'Private Shared Function SendMessage(hWnd As Integer, hMsg As Integer, wParam As Integer, lParam As Integer) As Integer
    'End Function

    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        InitializeComponent()
        Me.TopMost = True
        Me.ShowInTaskbar = False
        Cursor.Hide()
        Me.WindowState = FormWindowState.Maximized
        Jahat = rand.Next(1, 36) * 10
        'MsgBox(Jahat)
        LabWidth = Label1.Width
        LabHeight = Label1.Height
        FormWidth = Me.Width
        FormHeight = Me.Height
        Label1.Left = rand.Next(0, FormWidth - LabWidth)
        Label1.Top = rand.Next(0, FormHeight - LabHeight)
        SetNew()
        Timer1.Enabled = True
        'nTime = 120 'به ثانيه
        'tTime = Timer1.Interval \ 1000
        'bTime = 0
        'curBright = 15
        'bPercent = 100
        sTime = Now()
        CurStatus = True
        'Me.Controls.Add(label2)
        goit()
    End Sub


    <DllImport("user32.dll", SetLastError:=True, CharSet:=CharSet.Auto)>
    Private Shared Function SendMessage(ByVal hWnd As IntPtr, ByVal Msg As UInteger, ByVal wParam As IntPtr, ByVal lParam As IntPtr) As IntPtr
    End Function

    <DllImport("user32.dll", SetLastError:=True)>
        Private Shared Function SendInput(<[In]()> ByVal nInput As UInt32, <[In](), MarshalAs(UnmanagedType.LPArray, ArraySubType:=UnmanagedType.Struct, SizeParamIndex:=0)> ByVal pInputs() As INPUT, <[In]()> ByVal cbInput As Int32) As UInt32
        End Function

        Private Structure INPUT
            Public type As Integer
            Public dx As Integer
            Public dy As Integer
            Public mouseData As Integer
            Public dwFlags As Integer
            Public time As Integer
            Public dwExtraInfo As IntPtr
        End Structure


    Public Sub Disable()
        SendMessage(New IntPtr(HWND_BROADCAST), WM_SYSCOMMAND, SC_MONITORPOWER, New IntPtr(2))
    End Sub

    Public Sub Enable()
        'Dim input = New INPUT()

        'input.type = INPUT_MOUSE
        'input.dx = 1
        'input.dy = 0
        'input.mouseData = 0
        'input.dwFlags = MOUSEEVENTF_MOVE
        'input.time = 0
        'input.dwExtraInfo = IntPtr.Zero

        'SendInput(1, {input}, 28)
    End Sub


    Private Sub Form1_MouseClick(sender As Object, e As MouseEventArgs) Handles Me.MouseClick
        'Me.Cursor = Cursors.PanSouth
        'Timer1.Start()
        'End
        Jahat = rand.Next(1, 36) * 10
        Label1.Left = rand.Next(0, FormWidth - LabWidth)
        Label1.Top = rand.Next(0, FormHeight - LabHeight)
        SetNew()
        goit()
        Timer2.Enabled = True
    End Sub

    Private Sub Form1_KeyPress(sender As Object, e As KeyPressEventArgs) Handles Me.KeyPress
        If Keys.Escape Then
            Try
                Dim mclass As New ManagementClass("WmiMonitorBrightnessMethods") With {
                    .Scope = New ManagementScope("\\.\root\wmi")
                }
                Dim instances As ManagementObjectCollection = mclass.GetInstances()
                For Each instance As ManagementObject In instances
                    Dim brightness As Byte = 100 '50 'In percent.
                    Dim timeout As UInt64 = 1 'In seconds.
                    Dim args As Object() = New Object() {timeout, brightness}
                    'instance.InvokeMethod("WmiSetBrightness", args) 'Only work on the first object.
                    'instance.InvokeMethod("")
                    Exit For
                Next
            Catch ex As ManagementException
                'MessageBox.Show(ex.Message)
            End Try
            End
        End If
    End Sub

    Private Sub Form1_LostFocus(sender As Object, e As EventArgs) Handles Me.LostFocus
        'End
    End Sub

    Sub SetNew()
        'MsgBox(Jahat & " - " & Gaam & " - " & Int(Math.Sin(Jahat) * Gaam) & " - " & Int(Math.Cos(Jahat) * Gaam))
        NewX = Math.Round(Math.Cos((Math.PI / 180) * Jahat) * Gaam, 1)
        NewY = Math.Round(Math.Sin((Math.PI / 180) * Jahat) * Gaam, 1)
        'MsgBox(NewX)
        'Timer1.Stop()
        'MsgBox("Jahat:" & Jahat & " NewX:" & NewX & " NewY:" & NewY & " Sin(" & ((Math.PI / 180) * Jahat) & "):" & Math.Sin((Math.PI / 180) * Jahat) & " Cos(" & ((Math.PI / 180) * Jahat) & "):" & Math.Cos((Math.PI / 180) * Jahat) & " Sin(Jahat)*Gaam:" & ((Math.PI / 180) * Jahat) * Gaam)
    End Sub

    Sub goit()
        Dim CurX As Integer = Label1.Left
        Dim CurY As Integer = Label1.Top
        LabWidth = Label1.Width
        LabHeight = Label1.Height
        If CurX + NewX < 0 Or CurX + NewX + LabWidth > FormWidth Then
            'Me.Cursor = Cursors.PanNorth
            'Timer1.Stop()
            'MsgBox("Jahat:" & Jahat & " CurX:" & CurX & " NewX:" & NewX & " LabWidth:" & LabWidth & " CurX+NewX:" & (CurX + NewX) & " CurX+NewX+LabWidth:" & (CurX + NewX + LabWidth) & " FormWidth:" & FormWidth)
            Jahat = 180 - Jahat '200>340, 100>80
            If Jahat < 0 Then Jahat += 360
            'Jahat = rand.Next(1, 36) * 10
            SetNew()
        End If
        If CurY + NewY < 0 Or CurY + NewY + LabHeight > FormHeight Then
            'Me.Cursor = Cursors.PanNorth
            'Timer1.Stop()
            'MsgBox("Jahat:" & Jahat & " CurY:" & CurY & " NewY:" & NewY & " LabHeight:" & LabHeight & " CurY+NewY:" & (CurY + NewY) & " CurY+NewY+LabHeight:" & (CurY + NewY + LabHeight) & " FormHeight:" & FormHeight)
            Jahat = 360 - Jahat
            'Jahat = rand.Next(1, 36) * 10
            SetNew()
        End If
        'MsgBox(Label1.Text)
        Try
            Dim mclass As New ManagementClass("WmiMonitorBrightnessMethods") With {
                    .Scope = New ManagementScope("\\.\root\wmi")
                }
            Dim instances As ManagementObjectCollection = mclass.GetInstances()
            'bPercent = curBright * 100 \ Brights
            'curBright = curBright - 1
            'If curBright < 0 Then curBright = 0
            'bPercent = bPercent - 25
            'If bPercent < 0 Then bPercent = 0
            For Each instance As ManagementObject In instances
                Dim brightness As Byte = 0 'bPercent '50 'In percent.
                Dim timeout As UInt64 = 1 'In seconds.
                Dim args As Object() = New Object() {timeout, brightness}
                'instance.InvokeMethod("WmiSetBrightness", args) 'Only work on the first object.
                'instance.InvokeMethod("")
                Exit For
            Next
        Catch ex As ManagementException
            'MessageBox.Show(ex.Message)
        End Try
        'Dim NowT As Integer = (nTime \ tTime) - bTime
        'bTime += 1 'tTime \ 1000
        'If NowT <= 0 Then
        '    bTime = 0
        '    SendMessage(Me.Handle.ToInt32(), WM_SYSCOMMAND, SC_MONITORPOWER, 2)
        '    'End
        'End If
        'sTime = sTime.Subtract(TimeSpan.FromMinutes(25))
        Dim mTime As TimeSpan = Now() - sTime
        Dim ShowTime As String = "00:00"
        Dim mSani As Integer = mTime.Seconds
        Dim mDagh As Integer = mTime.Minutes
        Dim mSaat As Integer = mTime.Hours
        Dim mRooz As Integer = mTime.Days
        CurStatus = Not CurStatus
        If CurStatus Then
            ShowTime = ""
            If mSani > 0 Then ShowTime = mSani & " ثانیه"
            If mDagh > 0 Then ShowTime = mDagh & " دقیقه" & If(Len(ShowTime) > 0, " و " & ShowTime, "")
            If mSaat > 0 Then ShowTime = mSaat & " ساعت" & If(Len(ShowTime) > 0, " و " & ShowTime, "")
            If mRooz > 0 Then ShowTime = mRooz & " روز" & If(Len(ShowTime) > 0, " و " & ShowTime, "")
            ShowTime = "از " & ShowTime & " پیش"
        Else
            ShowTime = To2(mDagh) & ":" & To2(mSani)
            If mSaat > 0 Then ShowTime = mSaat & ":" & To2(mDagh) & ":" & To2(mSani)
            If mRooz > 0 Then ShowTime = mRooz & "." & mSaat & ":" & To2(mDagh) & ":" & To2(mSani)
        End If
        Dim cRand As Integer = rand.Next(1, 3)
        rRand = rand.Next(0, 255)
        gRand = rand.Next(0, 255)
        bRand = rand.Next(0, 255)
        If rRand + gRand + bRand < 500 Then
            Select Case cRand
                Case 1
                    rRand = rand.Next(200, 255)
                Case 2
                    gRand = rand.Next(200, 255)
                Case 3
                    bRand = rand.Next(200, 255)
            End Select
        End If
        Label1.ForeColor = Color.FromArgb(rRand, gRand, bRand)
        Label1.Text = "نمایشگر در حال استراحت" & vbCrLf & " (" & ShowTime & ")" '& "(" & NowT & ")" '& " Jahat:" & Jahat & " NewX:" & NewX & " NewY:" & NewY
        'Label1.Text += vbCrLf & rRand & "-" & gRand & "-" & bRand
        Label1.Update()
        Me.Refresh()
        'label2.ForeColor = Color.White
        'label2.Left = Label1.Left + 20
        'label2.Top = Label1.Top + 20
        'label2.AutoSize = True
        'label2.Font = Label1.Font
        'label2.RightToLeft = Label1.RightToLeft
        'label2.TextAlign = Label1.TextAlign
        'label2.Text = Label1.Text
        LabWidth = Label1.Width
        LabHeight = Label1.Height
        If Label1.Left > FormWidth - LabWidth Then Label1.Left = FormWidth - LabWidth
        If Label1.Top > FormHeight - LabHeight Then Label1.Top = FormHeight - LabHeight
        Label1.Left += NewX
        Label1.Top += NewY
        'Label1.Location = New Point(CurX + NewX, CurY + NewY)
        'MsgBox(Label1.Text)
    End Sub

    Function To2(Adad As String) As String
        To2 = Adad
        If Len(Adad) = 1 Then To2 = "0" & To2
    End Function

    Private Sub Timer2_Tick(sender As Object, e As EventArgs) Handles Timer2.Tick
        Disable()
        Timer2.Enabled = False
    End Sub

    Private Sub Timer1_Tick(sender As Object, e As EventArgs) Handles Timer1.Tick
        'MsgBox("Timer")
        goit()
    End Sub

    Private Sub Label1_Click(sender As Object, e As EventArgs) Handles Label1.Click
        'SendMessage(Me.Handle.ToInt32(), WM_SYSCOMMAND, SC_MONITORPOWER, 2)
        'MsgBox(Label1.Width)
        'MsgBox(Label1.Height)
    End Sub

End Class
