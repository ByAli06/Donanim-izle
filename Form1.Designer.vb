<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form1
    Inherits System.Windows.Forms.Form

    'Form, bileşen listesini temizlemeyi bırakmayı geçersiz kılar.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Windows Form Tasarımcısı tarafından gerektirilir
    Private components As System.ComponentModel.IContainer

    'NOT: Aşağıdaki yordam Windows Form Tasarımcısı için gereklidir
    'Windows Form Tasarımcısı kullanılarak değiştirilebilir.  
    'Kod düzenleyicisini kullanarak değiştirmeyin.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Me.components = New System.ComponentModel.Container()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Form1))
        Me.Button2 = New System.Windows.Forms.Button()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.Timer1 = New System.Windows.Forms.Timer(Me.components)
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.Label7 = New System.Windows.Forms.Label()
        Me.Label8 = New System.Windows.Forms.Label()
        Me.NotifyIcon1 = New System.Windows.Forms.NotifyIcon(Me.components)
        Me.ContextMenuStrip1 = New System.Windows.Forms.ContextMenuStrip(Me.components)
        Me.ToolStripSeparator1 = New System.Windows.Forms.ToolStripSeparator()
        Me.KapatToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.ToolStripSeparator2 = New System.Windows.Forms.ToolStripSeparator()
        Me.KarakterSec = New System.Windows.Forms.Button()
        Me.Renk1Sec = New System.Windows.Forms.Button()
        Me.Renk2Sec = New System.Windows.Forms.Button()
        Me.NotifyIcon2 = New System.Windows.Forms.NotifyIcon(Me.components)
        Me.FontDialog1 = New System.Windows.Forms.FontDialog()
        Me.ColorDialog1 = New System.Windows.Forms.ColorDialog()
        Me.rbTopLeft = New System.Windows.Forms.RadioButton()
        Me.rbTopRight = New System.Windows.Forms.RadioButton()
        Me.rbBottomLeft = New System.Windows.Forms.RadioButton()
        Me.rbBottomRight = New System.Windows.Forms.RadioButton()
        Me.FontDialog2 = New System.Windows.Forms.FontDialog()
        Me.ColorDialog2 = New System.Windows.Forms.ColorDialog()
        Me.Karakter2Sec = New System.Windows.Forms.Button()
        Me.Renk3Sec = New System.Windows.Forms.Button()
        Me.GroupBox1 = New System.Windows.Forms.GroupBox()
        Me.CheckBox1 = New System.Windows.Forms.CheckBox()
        Me.CheckBox2 = New System.Windows.Forms.CheckBox()
        Me.GroupBox2 = New System.Windows.Forms.GroupBox()
        Me.Renk4Sec = New System.Windows.Forms.Button()
        Me.Renk5Sec = New System.Windows.Forms.Button()
        Me.cbSideBySide = New System.Windows.Forms.CheckBox()
        Me.cbRam = New System.Windows.Forms.CheckBox()
        Me.cbGpuLoad = New System.Windows.Forms.CheckBox()
        Me.cbCpuLoad = New System.Windows.Forms.CheckBox()
        Me.cbGpuTemp = New System.Windows.Forms.CheckBox()
        Me.cbCpuTemp = New System.Windows.Forms.CheckBox()
        Me.GroupBox3 = New System.Windows.Forms.GroupBox()
        Me.CheckBox3 = New System.Windows.Forms.CheckBox()
        Me.cbBaslat = New System.Windows.Forms.CheckBox()
        Me.Button1 = New System.Windows.Forms.Button()
        Me.Label10 = New System.Windows.Forms.Label()
        Me.Label9 = New System.Windows.Forms.Label()
        Me.NotifyIcon3 = New System.Windows.Forms.NotifyIcon(Me.components)
        Me.ContextMenuStrip1.SuspendLayout()
        Me.GroupBox1.SuspendLayout()
        Me.GroupBox2.SuspendLayout()
        Me.GroupBox3.SuspendLayout()
        Me.SuspendLayout()
        '
        'Button2
        '
        Me.Button2.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Button2.Cursor = System.Windows.Forms.Cursors.Hand
        Me.Button2.FlatStyle = System.Windows.Forms.FlatStyle.Popup
        Me.Button2.ForeColor = System.Drawing.Color.LawnGreen
        Me.Button2.Location = New System.Drawing.Point(137, 411)
        Me.Button2.Margin = New System.Windows.Forms.Padding(4)
        Me.Button2.Name = "Button2"
        Me.Button2.Size = New System.Drawing.Size(245, 66)
        Me.Button2.TabIndex = 23
        Me.Button2.Text = "İzlemeyi Başlat"
        Me.Button2.UseVisualStyleBackColor = True
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Arial", 15.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(162, Byte))
        Me.Label1.ForeColor = System.Drawing.Color.DarkOrange
        Me.Label1.Location = New System.Drawing.Point(17, 39)
        Me.Label1.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(47, 24)
        Me.Label1.TabIndex = 24
        Me.Label1.Text = "Cpu"
        '
        'Timer1
        '
        Me.Timer1.Interval = 1000
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.Label2.Font = New System.Drawing.Font("Arial", 15.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(162, Byte))
        Me.Label2.ForeColor = System.Drawing.Color.DarkOrange
        Me.Label2.Location = New System.Drawing.Point(175, 83)
        Me.Label2.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(22, 24)
        Me.Label2.TabIndex = 26
        Me.Label2.Text = "0"
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Font = New System.Drawing.Font("Arial", 15.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(162, Byte))
        Me.Label3.ForeColor = System.Drawing.Color.DarkOrange
        Me.Label3.Location = New System.Drawing.Point(17, 124)
        Me.Label3.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(54, 24)
        Me.Label3.TabIndex = 27
        Me.Label3.Text = "GPU"
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Font = New System.Drawing.Font("Arial", 15.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(162, Byte))
        Me.Label4.ForeColor = System.Drawing.Color.DarkOrange
        Me.Label4.Location = New System.Drawing.Point(178, 173)
        Me.Label4.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(22, 24)
        Me.Label4.TabIndex = 29
        Me.Label4.Text = "0"
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Font = New System.Drawing.Font("Arial", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(162, Byte))
        Me.Label5.ForeColor = System.Drawing.Color.DarkOrange
        Me.Label5.Location = New System.Drawing.Point(18, 220)
        Me.Label5.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(43, 18)
        Me.Label5.TabIndex = 30
        Me.Label5.Text = "RAM"
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Font = New System.Drawing.Font("Arial", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(162, Byte))
        Me.Label6.ForeColor = System.Drawing.Color.DarkOrange
        Me.Label6.Location = New System.Drawing.Point(18, 262)
        Me.Label6.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(56, 18)
        Me.Label6.TabIndex = 31
        Me.Label6.Text = "Label6"
        '
        'Label7
        '
        Me.Label7.AutoSize = True
        Me.Label7.Font = New System.Drawing.Font("Arial", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(162, Byte))
        Me.Label7.ForeColor = System.Drawing.Color.DarkOrange
        Me.Label7.Location = New System.Drawing.Point(18, 301)
        Me.Label7.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(56, 18)
        Me.Label7.TabIndex = 32
        Me.Label7.Text = "Label7"
        '
        'Label8
        '
        Me.Label8.AutoSize = True
        Me.Label8.Font = New System.Drawing.Font("Arial", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(162, Byte))
        Me.Label8.ForeColor = System.Drawing.Color.DarkOrange
        Me.Label8.Location = New System.Drawing.Point(18, 339)
        Me.Label8.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label8.Name = "Label8"
        Me.Label8.Size = New System.Drawing.Size(56, 18)
        Me.Label8.TabIndex = 33
        Me.Label8.Text = "Label8"
        '
        'NotifyIcon1
        '
        Me.NotifyIcon1.ContextMenuStrip = Me.ContextMenuStrip1
        Me.NotifyIcon1.Text = "NotifyIcon1"
        Me.NotifyIcon1.Visible = True
        '
        'ContextMenuStrip1
        '
        Me.ContextMenuStrip1.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.ToolStripSeparator1, Me.KapatToolStripMenuItem, Me.ToolStripSeparator2})
        Me.ContextMenuStrip1.Name = "ContextMenuStrip1"
        Me.ContextMenuStrip1.RenderMode = System.Windows.Forms.ToolStripRenderMode.System
        Me.ContextMenuStrip1.Size = New System.Drawing.Size(118, 38)
        '
        'ToolStripSeparator1
        '
        Me.ToolStripSeparator1.Name = "ToolStripSeparator1"
        Me.ToolStripSeparator1.Size = New System.Drawing.Size(114, 6)
        '
        'KapatToolStripMenuItem
        '
        Me.KapatToolStripMenuItem.Font = New System.Drawing.Font("Arial", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(162, Byte))
        Me.KapatToolStripMenuItem.ForeColor = System.Drawing.Color.Black
        Me.KapatToolStripMenuItem.Name = "KapatToolStripMenuItem"
        Me.KapatToolStripMenuItem.Size = New System.Drawing.Size(117, 22)
        Me.KapatToolStripMenuItem.Text = "&Kapat"
        Me.KapatToolStripMenuItem.TextImageRelation = System.Windows.Forms.TextImageRelation.TextBeforeImage
        '
        'ToolStripSeparator2
        '
        Me.ToolStripSeparator2.Name = "ToolStripSeparator2"
        Me.ToolStripSeparator2.Size = New System.Drawing.Size(114, 6)
        '
        'KarakterSec
        '
        Me.KarakterSec.Cursor = System.Windows.Forms.Cursors.Hand
        Me.KarakterSec.FlatStyle = System.Windows.Forms.FlatStyle.Popup
        Me.KarakterSec.Location = New System.Drawing.Point(223, 37)
        Me.KarakterSec.Margin = New System.Windows.Forms.Padding(4)
        Me.KarakterSec.Name = "KarakterSec"
        Me.KarakterSec.Size = New System.Drawing.Size(124, 61)
        Me.KarakterSec.TabIndex = 6
        Me.KarakterSec.Text = "Font Seç"
        Me.KarakterSec.UseVisualStyleBackColor = True
        '
        'Renk1Sec
        '
        Me.Renk1Sec.Cursor = System.Windows.Forms.Cursors.Hand
        Me.Renk1Sec.FlatAppearance.BorderColor = System.Drawing.Color.Black
        Me.Renk1Sec.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.Renk1Sec.Location = New System.Drawing.Point(13, 120)
        Me.Renk1Sec.Margin = New System.Windows.Forms.Padding(4)
        Me.Renk1Sec.Name = "Renk1Sec"
        Me.Renk1Sec.Size = New System.Drawing.Size(158, 58)
        Me.Renk1Sec.TabIndex = 7
        Me.Renk1Sec.Text = "Cpu Renk Seç"
        Me.Renk1Sec.UseVisualStyleBackColor = True
        '
        'Renk2Sec
        '
        Me.Renk2Sec.Cursor = System.Windows.Forms.Cursors.Hand
        Me.Renk2Sec.FlatAppearance.BorderColor = System.Drawing.Color.Black
        Me.Renk2Sec.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.Renk2Sec.Location = New System.Drawing.Point(188, 120)
        Me.Renk2Sec.Margin = New System.Windows.Forms.Padding(4)
        Me.Renk2Sec.Name = "Renk2Sec"
        Me.Renk2Sec.Size = New System.Drawing.Size(159, 57)
        Me.Renk2Sec.TabIndex = 8
        Me.Renk2Sec.Text = "GPU Renk Seç"
        Me.Renk2Sec.UseVisualStyleBackColor = True
        '
        'NotifyIcon2
        '
        Me.NotifyIcon2.ContextMenuStrip = Me.ContextMenuStrip1
        Me.NotifyIcon2.Text = "NotifyIcon1"
        Me.NotifyIcon2.Visible = True
        '
        'ColorDialog1
        '
        Me.ColorDialog1.AnyColor = True
        Me.ColorDialog1.FullOpen = True
        '
        'rbTopLeft
        '
        Me.rbTopLeft.AutoSize = True
        Me.rbTopLeft.Cursor = System.Windows.Forms.Cursors.Hand
        Me.rbTopLeft.ForeColor = System.Drawing.Color.Gray
        Me.rbTopLeft.Location = New System.Drawing.Point(188, 26)
        Me.rbTopLeft.Margin = New System.Windows.Forms.Padding(4)
        Me.rbTopLeft.Name = "rbTopLeft"
        Me.rbTopLeft.Size = New System.Drawing.Size(73, 22)
        Me.rbTopLeft.TabIndex = 10
        Me.rbTopLeft.Text = "Sol üst"
        Me.rbTopLeft.UseVisualStyleBackColor = True
        '
        'rbTopRight
        '
        Me.rbTopRight.AutoSize = True
        Me.rbTopRight.Cursor = System.Windows.Forms.Cursors.Hand
        Me.rbTopRight.ForeColor = System.Drawing.Color.Gray
        Me.rbTopRight.Location = New System.Drawing.Point(265, 26)
        Me.rbTopRight.Margin = New System.Windows.Forms.Padding(4)
        Me.rbTopRight.Name = "rbTopRight"
        Me.rbTopRight.Size = New System.Drawing.Size(79, 22)
        Me.rbTopRight.TabIndex = 11
        Me.rbTopRight.Text = "Sağ üst"
        Me.rbTopRight.UseVisualStyleBackColor = True
        '
        'rbBottomLeft
        '
        Me.rbBottomLeft.AutoSize = True
        Me.rbBottomLeft.Cursor = System.Windows.Forms.Cursors.Hand
        Me.rbBottomLeft.ForeColor = System.Drawing.Color.Gray
        Me.rbBottomLeft.Location = New System.Drawing.Point(188, 59)
        Me.rbBottomLeft.Margin = New System.Windows.Forms.Padding(4)
        Me.rbBottomLeft.Name = "rbBottomLeft"
        Me.rbBottomLeft.Size = New System.Drawing.Size(69, 22)
        Me.rbBottomLeft.TabIndex = 12
        Me.rbBottomLeft.Text = "Sol alt"
        Me.rbBottomLeft.UseVisualStyleBackColor = True
        '
        'rbBottomRight
        '
        Me.rbBottomRight.AutoSize = True
        Me.rbBottomRight.Cursor = System.Windows.Forms.Cursors.Hand
        Me.rbBottomRight.ForeColor = System.Drawing.Color.Gray
        Me.rbBottomRight.Location = New System.Drawing.Point(266, 59)
        Me.rbBottomRight.Margin = New System.Windows.Forms.Padding(4)
        Me.rbBottomRight.Name = "rbBottomRight"
        Me.rbBottomRight.Size = New System.Drawing.Size(75, 22)
        Me.rbBottomRight.TabIndex = 13
        Me.rbBottomRight.Text = "Sağ alt"
        Me.rbBottomRight.UseVisualStyleBackColor = True
        '
        'ColorDialog2
        '
        Me.ColorDialog2.FullOpen = True
        '
        'Karakter2Sec
        '
        Me.Karakter2Sec.Cursor = System.Windows.Forms.Cursors.Hand
        Me.Karakter2Sec.FlatStyle = System.Windows.Forms.FlatStyle.Popup
        Me.Karakter2Sec.Location = New System.Drawing.Point(223, 89)
        Me.Karakter2Sec.Margin = New System.Windows.Forms.Padding(4)
        Me.Karakter2Sec.Name = "Karakter2Sec"
        Me.Karakter2Sec.Size = New System.Drawing.Size(124, 45)
        Me.Karakter2Sec.TabIndex = 19
        Me.Karakter2Sec.Text = "Font Seç"
        Me.Karakter2Sec.UseVisualStyleBackColor = True
        '
        'Renk3Sec
        '
        Me.Renk3Sec.Cursor = System.Windows.Forms.Cursors.Hand
        Me.Renk3Sec.FlatAppearance.BorderColor = System.Drawing.Color.Black
        Me.Renk3Sec.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.Renk3Sec.ForeColor = System.Drawing.Color.White
        Me.Renk3Sec.Location = New System.Drawing.Point(223, 139)
        Me.Renk3Sec.Margin = New System.Windows.Forms.Padding(4)
        Me.Renk3Sec.Name = "Renk3Sec"
        Me.Renk3Sec.Size = New System.Drawing.Size(124, 40)
        Me.Renk3Sec.TabIndex = 20
        Me.Renk3Sec.Text = "Cpu Rengi"
        Me.Renk3Sec.UseVisualStyleBackColor = True
        '
        'GroupBox1
        '
        Me.GroupBox1.Controls.Add(Me.CheckBox1)
        Me.GroupBox1.Controls.Add(Me.CheckBox2)
        Me.GroupBox1.Controls.Add(Me.KarakterSec)
        Me.GroupBox1.Controls.Add(Me.Renk1Sec)
        Me.GroupBox1.Controls.Add(Me.Renk2Sec)
        Me.GroupBox1.ForeColor = System.Drawing.Color.White
        Me.GroupBox1.Location = New System.Drawing.Point(12, 12)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(373, 203)
        Me.GroupBox1.TabIndex = 36
        Me.GroupBox1.TabStop = False
        Me.GroupBox1.Text = "Sistem Tepsisinde Göster"
        '
        'CheckBox1
        '
        Me.CheckBox1.AutoSize = True
        Me.CheckBox1.Checked = Global.islemciSicakligi.My.MySettings.Default.gostercpu
        Me.CheckBox1.Cursor = System.Windows.Forms.Cursors.Hand
        Me.CheckBox1.DataBindings.Add(New System.Windows.Forms.Binding("Checked", Global.islemciSicakligi.My.MySettings.Default, "gostercpu", True, System.Windows.Forms.DataSourceUpdateMode.OnPropertyChanged))
        Me.CheckBox1.ForeColor = System.Drawing.Color.Gray
        Me.CheckBox1.Location = New System.Drawing.Point(14, 37)
        Me.CheckBox1.Margin = New System.Windows.Forms.Padding(4)
        Me.CheckBox1.Name = "CheckBox1"
        Me.CheckBox1.Size = New System.Drawing.Size(192, 22)
        Me.CheckBox1.TabIndex = 4
        Me.CheckBox1.Text = "İşlemci sıcaklığını göster"
        Me.CheckBox1.UseVisualStyleBackColor = True
        '
        'CheckBox2
        '
        Me.CheckBox2.AutoSize = True
        Me.CheckBox2.Checked = Global.islemciSicakligi.My.MySettings.Default.gostergpu
        Me.CheckBox2.Cursor = System.Windows.Forms.Cursors.Hand
        Me.CheckBox2.DataBindings.Add(New System.Windows.Forms.Binding("Checked", Global.islemciSicakligi.My.MySettings.Default, "gostergpu", True, System.Windows.Forms.DataSourceUpdateMode.OnPropertyChanged))
        Me.CheckBox2.ForeColor = System.Drawing.Color.Gray
        Me.CheckBox2.Location = New System.Drawing.Point(14, 76)
        Me.CheckBox2.Margin = New System.Windows.Forms.Padding(4)
        Me.CheckBox2.Name = "CheckBox2"
        Me.CheckBox2.Size = New System.Drawing.Size(178, 22)
        Me.CheckBox2.TabIndex = 5
        Me.CheckBox2.Text = "GPU sıcaklığını göster"
        Me.CheckBox2.UseVisualStyleBackColor = True
        '
        'GroupBox2
        '
        Me.GroupBox2.Controls.Add(Me.Renk4Sec)
        Me.GroupBox2.Controls.Add(Me.Renk5Sec)
        Me.GroupBox2.Controls.Add(Me.cbSideBySide)
        Me.GroupBox2.Controls.Add(Me.cbRam)
        Me.GroupBox2.Controls.Add(Me.cbGpuLoad)
        Me.GroupBox2.Controls.Add(Me.cbCpuLoad)
        Me.GroupBox2.Controls.Add(Me.cbGpuTemp)
        Me.GroupBox2.Controls.Add(Me.cbCpuTemp)
        Me.GroupBox2.Controls.Add(Me.rbTopLeft)
        Me.GroupBox2.Controls.Add(Me.Renk3Sec)
        Me.GroupBox2.Controls.Add(Me.Karakter2Sec)
        Me.GroupBox2.Controls.Add(Me.rbTopRight)
        Me.GroupBox2.Controls.Add(Me.rbBottomLeft)
        Me.GroupBox2.Controls.Add(Me.rbBottomRight)
        Me.GroupBox2.ForeColor = System.Drawing.Color.White
        Me.GroupBox2.Location = New System.Drawing.Point(12, 222)
        Me.GroupBox2.Name = "GroupBox2"
        Me.GroupBox2.Size = New System.Drawing.Size(373, 291)
        Me.GroupBox2.TabIndex = 37
        Me.GroupBox2.TabStop = False
        Me.GroupBox2.Text = "Ekranda Göster"
        '
        'Renk4Sec
        '
        Me.Renk4Sec.Cursor = System.Windows.Forms.Cursors.Hand
        Me.Renk4Sec.FlatAppearance.BorderColor = System.Drawing.Color.Black
        Me.Renk4Sec.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.Renk4Sec.Location = New System.Drawing.Point(223, 185)
        Me.Renk4Sec.Margin = New System.Windows.Forms.Padding(4)
        Me.Renk4Sec.Name = "Renk4Sec"
        Me.Renk4Sec.Size = New System.Drawing.Size(124, 43)
        Me.Renk4Sec.TabIndex = 22
        Me.Renk4Sec.Text = "GPU Rengi"
        Me.Renk4Sec.UseVisualStyleBackColor = True
        '
        'Renk5Sec
        '
        Me.Renk5Sec.Cursor = System.Windows.Forms.Cursors.Hand
        Me.Renk5Sec.FlatAppearance.BorderColor = System.Drawing.Color.Black
        Me.Renk5Sec.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.Renk5Sec.Location = New System.Drawing.Point(223, 233)
        Me.Renk5Sec.Margin = New System.Windows.Forms.Padding(4)
        Me.Renk5Sec.Name = "Renk5Sec"
        Me.Renk5Sec.Size = New System.Drawing.Size(124, 42)
        Me.Renk5Sec.TabIndex = 21
        Me.Renk5Sec.Text = "Ram Rengi"
        Me.Renk5Sec.UseVisualStyleBackColor = True
        '
        'cbSideBySide
        '
        Me.cbSideBySide.AutoSize = True
        Me.cbSideBySide.Checked = Global.islemciSicakligi.My.MySettings.Default.sc1
        Me.cbSideBySide.Cursor = System.Windows.Forms.Cursors.Hand
        Me.cbSideBySide.DataBindings.Add(New System.Windows.Forms.Binding("Checked", Global.islemciSicakligi.My.MySettings.Default, "sc1", True, System.Windows.Forms.DataSourceUpdateMode.OnPropertyChanged))
        Me.cbSideBySide.ForeColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.cbSideBySide.Location = New System.Drawing.Point(16, 40)
        Me.cbSideBySide.Margin = New System.Windows.Forms.Padding(4)
        Me.cbSideBySide.Name = "cbSideBySide"
        Me.cbSideBySide.Size = New System.Drawing.Size(141, 22)
        Me.cbSideBySide.TabIndex = 9
        Me.cbSideBySide.Text = "Yan Yana Göster"
        Me.cbSideBySide.UseVisualStyleBackColor = True
        '
        'cbRam
        '
        Me.cbRam.AutoSize = True
        Me.cbRam.Checked = Global.islemciSicakligi.My.MySettings.Default.sc6
        Me.cbRam.Cursor = System.Windows.Forms.Cursors.Hand
        Me.cbRam.DataBindings.Add(New System.Windows.Forms.Binding("Checked", Global.islemciSicakligi.My.MySettings.Default, "sc6", True, System.Windows.Forms.DataSourceUpdateMode.OnPropertyChanged))
        Me.cbRam.ForeColor = System.Drawing.Color.Gray
        Me.cbRam.Location = New System.Drawing.Point(14, 243)
        Me.cbRam.Margin = New System.Windows.Forms.Padding(4)
        Me.cbRam.Name = "cbRam"
        Me.cbRam.Size = New System.Drawing.Size(169, 22)
        Me.cbRam.TabIndex = 18
        Me.cbRam.Text = "Ram kullanım miktarı"
        Me.cbRam.UseVisualStyleBackColor = True
        '
        'cbGpuLoad
        '
        Me.cbGpuLoad.AutoSize = True
        Me.cbGpuLoad.Checked = Global.islemciSicakligi.My.MySettings.Default.sc5
        Me.cbGpuLoad.Cursor = System.Windows.Forms.Cursors.Hand
        Me.cbGpuLoad.DataBindings.Add(New System.Windows.Forms.Binding("Checked", Global.islemciSicakligi.My.MySettings.Default, "sc5", True, System.Windows.Forms.DataSourceUpdateMode.OnPropertyChanged))
        Me.cbGpuLoad.ForeColor = System.Drawing.Color.Gray
        Me.cbGpuLoad.Location = New System.Drawing.Point(14, 202)
        Me.cbGpuLoad.Margin = New System.Windows.Forms.Padding(4)
        Me.cbGpuLoad.Name = "cbGpuLoad"
        Me.cbGpuLoad.Size = New System.Drawing.Size(170, 22)
        Me.cbGpuLoad.TabIndex = 17
        Me.cbGpuLoad.Text = "GPU kullanım miktarı"
        Me.cbGpuLoad.UseVisualStyleBackColor = True
        '
        'cbCpuLoad
        '
        Me.cbCpuLoad.AutoSize = True
        Me.cbCpuLoad.Checked = Global.islemciSicakligi.My.MySettings.Default.sc3
        Me.cbCpuLoad.Cursor = System.Windows.Forms.Cursors.Hand
        Me.cbCpuLoad.DataBindings.Add(New System.Windows.Forms.Binding("Checked", Global.islemciSicakligi.My.MySettings.Default, "sc3", True, System.Windows.Forms.DataSourceUpdateMode.OnPropertyChanged))
        Me.cbCpuLoad.ForeColor = System.Drawing.Color.Gray
        Me.cbCpuLoad.Location = New System.Drawing.Point(14, 124)
        Me.cbCpuLoad.Margin = New System.Windows.Forms.Padding(4)
        Me.cbCpuLoad.Name = "cbCpuLoad"
        Me.cbCpuLoad.Size = New System.Drawing.Size(165, 22)
        Me.cbCpuLoad.TabIndex = 15
        Me.cbCpuLoad.Text = "Cpu kullanım miktarı"
        Me.cbCpuLoad.UseVisualStyleBackColor = True
        '
        'cbGpuTemp
        '
        Me.cbGpuTemp.AutoSize = True
        Me.cbGpuTemp.Checked = Global.islemciSicakligi.My.MySettings.Default.sc4
        Me.cbGpuTemp.Cursor = System.Windows.Forms.Cursors.Hand
        Me.cbGpuTemp.DataBindings.Add(New System.Windows.Forms.Binding("Checked", Global.islemciSicakligi.My.MySettings.Default, "sc4", True, System.Windows.Forms.DataSourceUpdateMode.OnPropertyChanged))
        Me.cbGpuTemp.ForeColor = System.Drawing.Color.Gray
        Me.cbGpuTemp.Location = New System.Drawing.Point(14, 165)
        Me.cbGpuTemp.Margin = New System.Windows.Forms.Padding(4)
        Me.cbGpuTemp.Name = "cbGpuTemp"
        Me.cbGpuTemp.Size = New System.Drawing.Size(119, 22)
        Me.cbGpuTemp.TabIndex = 16
        Me.cbGpuTemp.Text = "GPU sıcaklığı"
        Me.cbGpuTemp.UseVisualStyleBackColor = True
        '
        'cbCpuTemp
        '
        Me.cbCpuTemp.AutoSize = True
        Me.cbCpuTemp.Checked = Global.islemciSicakligi.My.MySettings.Default.sc2
        Me.cbCpuTemp.Cursor = System.Windows.Forms.Cursors.Hand
        Me.cbCpuTemp.DataBindings.Add(New System.Windows.Forms.Binding("Checked", Global.islemciSicakligi.My.MySettings.Default, "sc2", True, System.Windows.Forms.DataSourceUpdateMode.OnPropertyChanged))
        Me.cbCpuTemp.ForeColor = System.Drawing.Color.Gray
        Me.cbCpuTemp.Location = New System.Drawing.Point(14, 89)
        Me.cbCpuTemp.Margin = New System.Windows.Forms.Padding(4)
        Me.cbCpuTemp.Name = "cbCpuTemp"
        Me.cbCpuTemp.Size = New System.Drawing.Size(114, 22)
        Me.cbCpuTemp.TabIndex = 14
        Me.cbCpuTemp.Text = "Cpu sıcaklığı"
        Me.cbCpuTemp.UseVisualStyleBackColor = True
        '
        'GroupBox3
        '
        Me.GroupBox3.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.GroupBox3.Controls.Add(Me.CheckBox3)
        Me.GroupBox3.Controls.Add(Me.cbBaslat)
        Me.GroupBox3.Controls.Add(Me.Button1)
        Me.GroupBox3.Controls.Add(Me.Label10)
        Me.GroupBox3.Controls.Add(Me.Label9)
        Me.GroupBox3.Controls.Add(Me.Button2)
        Me.GroupBox3.Controls.Add(Me.Label8)
        Me.GroupBox3.Controls.Add(Me.Label1)
        Me.GroupBox3.Controls.Add(Me.Label2)
        Me.GroupBox3.Controls.Add(Me.Label3)
        Me.GroupBox3.Controls.Add(Me.Label7)
        Me.GroupBox3.Controls.Add(Me.Label4)
        Me.GroupBox3.Controls.Add(Me.Label6)
        Me.GroupBox3.Controls.Add(Me.Label5)
        Me.GroupBox3.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.GroupBox3.ForeColor = System.Drawing.Color.White
        Me.GroupBox3.Location = New System.Drawing.Point(398, 12)
        Me.GroupBox3.Name = "GroupBox3"
        Me.GroupBox3.Size = New System.Drawing.Size(399, 501)
        Me.GroupBox3.TabIndex = 35
        Me.GroupBox3.TabStop = False
        Me.GroupBox3.Text = "Kullanım ve Sıcaklık Değerleri"
        '
        'CheckBox3
        '
        Me.CheckBox3.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.CheckBox3.AutoSize = True
        Me.CheckBox3.Checked = Global.islemciSicakligi.My.MySettings.Default.izleme
        Me.CheckBox3.Cursor = System.Windows.Forms.Cursors.Hand
        Me.CheckBox3.DataBindings.Add(New System.Windows.Forms.Binding("Checked", Global.islemciSicakligi.My.MySettings.Default, "izleme", True, System.Windows.Forms.DataSourceUpdateMode.OnPropertyChanged))
        Me.CheckBox3.ForeColor = System.Drawing.Color.Gray
        Me.CheckBox3.Location = New System.Drawing.Point(217, 377)
        Me.CheckBox3.Margin = New System.Windows.Forms.Padding(4)
        Me.CheckBox3.Name = "CheckBox3"
        Me.CheckBox3.Size = New System.Drawing.Size(159, 22)
        Me.CheckBox3.TabIndex = 34
        Me.CheckBox3.Text = "Açılışta izle ve gizle"
        Me.CheckBox3.UseVisualStyleBackColor = True
        '
        'cbBaslat
        '
        Me.cbBaslat.AutoSize = True
        Me.cbBaslat.Checked = Global.islemciSicakligi.My.MySettings.Default.AutoStartEnabled
        Me.cbBaslat.Cursor = System.Windows.Forms.Cursors.Hand
        Me.cbBaslat.DataBindings.Add(New System.Windows.Forms.Binding("Checked", Global.islemciSicakligi.My.MySettings.Default, "AutoStartEnabled", True, System.Windows.Forms.DataSourceUpdateMode.OnPropertyChanged))
        Me.cbBaslat.ForeColor = System.Drawing.Color.Gray
        Me.cbBaslat.Location = New System.Drawing.Point(19, 377)
        Me.cbBaslat.Margin = New System.Windows.Forms.Padding(4)
        Me.cbBaslat.Name = "cbBaslat"
        Me.cbBaslat.Size = New System.Drawing.Size(155, 22)
        Me.cbBaslat.TabIndex = 21
        Me.cbBaslat.Text = "Başlangıçta çalıştır"
        Me.cbBaslat.UseVisualStyleBackColor = True
        '
        'Button1
        '
        Me.Button1.Cursor = System.Windows.Forms.Cursors.Hand
        Me.Button1.FlatStyle = System.Windows.Forms.FlatStyle.Popup
        Me.Button1.Location = New System.Drawing.Point(18, 411)
        Me.Button1.Margin = New System.Windows.Forms.Padding(4)
        Me.Button1.Name = "Button1"
        Me.Button1.Size = New System.Drawing.Size(111, 66)
        Me.Button1.TabIndex = 22
        Me.Button1.Text = "Gizle"
        Me.Button1.UseVisualStyleBackColor = True
        '
        'Label10
        '
        Me.Label10.AutoSize = True
        Me.Label10.Font = New System.Drawing.Font("Arial", 15.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(162, Byte))
        Me.Label10.ForeColor = System.Drawing.Color.DarkOrange
        Me.Label10.Location = New System.Drawing.Point(17, 172)
        Me.Label10.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label10.Name = "Label10"
        Me.Label10.Size = New System.Drawing.Size(156, 24)
        Me.Label10.TabIndex = 28
        Me.Label10.Text = "GPU Kullanımı :"
        '
        'Label9
        '
        Me.Label9.AutoSize = True
        Me.Label9.Font = New System.Drawing.Font("Arial", 15.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(162, Byte))
        Me.Label9.ForeColor = System.Drawing.Color.DarkOrange
        Me.Label9.Location = New System.Drawing.Point(17, 82)
        Me.Label9.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label9.Name = "Label9"
        Me.Label9.Size = New System.Drawing.Size(149, 24)
        Me.Label9.TabIndex = 25
        Me.Label9.Text = "Cpu Kullanımı :"
        '
        'NotifyIcon3
        '
        Me.NotifyIcon3.ContextMenuStrip = Me.ContextMenuStrip1
        Me.NotifyIcon3.Icon = CType(resources.GetObject("NotifyIcon3.Icon"), System.Drawing.Icon)
        Me.NotifyIcon3.Text = "Sıcaklık ölçer"
        '
        'Form1
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(9.0!, 18.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.FromArgb(CType(CType(42, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(42, Byte), Integer))
        Me.ClientSize = New System.Drawing.Size(814, 531)
        Me.ContextMenuStrip = Me.ContextMenuStrip1
        Me.Controls.Add(Me.GroupBox3)
        Me.Controls.Add(Me.GroupBox2)
        Me.Controls.Add(Me.GroupBox1)
        Me.Font = New System.Drawing.Font("Arial", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(162, Byte))
        Me.ForeColor = System.Drawing.Color.DarkOrange
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Margin = New System.Windows.Forms.Padding(4)
        Me.MaximumSize = New System.Drawing.Size(1080, 570)
        Me.MinimumSize = New System.Drawing.Size(824, 570)
        Me.Name = "Form1"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "By ali - Donanım izle"
        Me.ContextMenuStrip1.ResumeLayout(False)
        Me.GroupBox1.ResumeLayout(False)
        Me.GroupBox1.PerformLayout()
        Me.GroupBox2.ResumeLayout(False)
        Me.GroupBox2.PerformLayout()
        Me.GroupBox3.ResumeLayout(False)
        Me.GroupBox3.PerformLayout()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents Button2 As Button
    Friend WithEvents Label1 As Label
    Friend WithEvents Timer1 As Timer
    Friend WithEvents Label2 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents Label5 As Label
    Friend WithEvents Label6 As Label
    Friend WithEvents Label7 As Label
    Friend WithEvents Label8 As Label
    Friend WithEvents NotifyIcon1 As NotifyIcon
    Friend WithEvents KarakterSec As Button
    Friend WithEvents Renk1Sec As Button
    Friend WithEvents Renk2Sec As Button
    Friend WithEvents NotifyIcon2 As NotifyIcon
    Friend WithEvents FontDialog1 As FontDialog
    Friend WithEvents ColorDialog1 As ColorDialog
    Friend WithEvents CheckBox1 As CheckBox
    Friend WithEvents CheckBox2 As CheckBox
    Friend WithEvents cbCpuTemp As CheckBox
    Friend WithEvents cbGpuTemp As CheckBox
    Friend WithEvents cbRam As CheckBox
    Friend WithEvents rbTopLeft As RadioButton
    Friend WithEvents rbTopRight As RadioButton
    Friend WithEvents rbBottomLeft As RadioButton
    Friend WithEvents rbBottomRight As RadioButton
    Friend WithEvents FontDialog2 As FontDialog
    Friend WithEvents ColorDialog2 As ColorDialog
    Friend WithEvents Karakter2Sec As Button
    Friend WithEvents Renk3Sec As Button
    Friend WithEvents cbSideBySide As CheckBox
    Friend WithEvents cbGpuLoad As CheckBox
    Friend WithEvents cbCpuLoad As CheckBox
    Friend WithEvents GroupBox1 As GroupBox
    Friend WithEvents GroupBox2 As GroupBox
    Friend WithEvents GroupBox3 As GroupBox
    Friend WithEvents Label10 As Label
    Friend WithEvents Label9 As Label
    Friend WithEvents Button1 As Button
    Friend WithEvents NotifyIcon3 As NotifyIcon
    Friend WithEvents cbBaslat As CheckBox
    Friend WithEvents ContextMenuStrip1 As ContextMenuStrip
    Friend WithEvents KapatToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents ToolStripSeparator1 As ToolStripSeparator
    Friend WithEvents ToolStripSeparator2 As ToolStripSeparator
    Friend WithEvents CheckBox3 As CheckBox
    Friend WithEvents Renk4Sec As Button
    Friend WithEvents Renk5Sec As Button
End Class
