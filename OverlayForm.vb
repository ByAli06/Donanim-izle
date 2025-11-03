Imports System.Drawing.Text

Public Class OverlayForm

    ' 1. YENİ DURUM DEĞİŞKENİ: Metin ve rengi bir arada tutan tuple listesi
    ' Bu liste artık (Metin_Satırı, Renk) çiftlerini tutar.
    Private currentStatsWithColors As List(Of Tuple(Of String, Color)) = New List(Of Tuple(Of String, Color))

    ' Renk değişkeni (currentColor) artık gerekli değil, çünkü renkler listede tutuluyor.
    Private currentFont As Font = New Font("Arial", 16, FontStyle.Bold)
    Private currentCorner As String = "TopLeft"

    ' Formun "Tıklanabilir" olmamasını sağlayan API sabitleri
    Private Const WS_EX_TRANSPARENT As Integer = &H20
    Private Const WS_EX_LAYERED As Integer = &H80000

    ''' <summary>
    ''' Formun başlangıç ayarları (Yapılandırıcı)
    ''' </summary>
    Public Sub New()
        InitializeComponent()

        ' Formu tamamen şeffaf, kenarlıksız ve en üstte olacak şekilde ayarla
        Me.FormBorderStyle = FormBorderStyle.None
        Me.TopMost = True
        Me.ShowInTaskbar = False
        Me.StartPosition = FormStartPosition.Manual
        ' Magenta rengini "görünmez" olarak ayarla
        Me.BackColor = Color.Magenta
        Me.TransparencyKey = Color.Magenta
        ' Metnin titreşimsiz çizilmesi için DoubleBuffer'ı aç
        Me.DoubleBuffered = True
        ' Başlangıç boyutu (otomatik boyutlanacak)
        Me.Size = New Size(200, 200)
    End Sub

    ''' <summary>
    ''' Bu formu "Tıklanamaz" (Click-Through) yapar, böylece arkadaki oyun/uygulama
    ''' fare tıklamalarını almaya devam eder.
    ''' </summary>
    Protected Overrides ReadOnly Property CreateParams As CreateParams
        Get
            Dim cp As CreateParams = MyBase.CreateParams
            cp.ExStyle = cp.ExStyle Or WS_EX_TRANSPARENT Or WS_EX_LAYERED
            Return cp
        End Get
    End Property

    ''' <summary>
    ''' Ana Form (Form1) tarafından çağrılan, metin ve rengi güncelleyen yeni fonksiyon.
    ''' Metot adı Form1'deki çağırma ile eşleşmelidir!
    ''' </summary>
    Public Sub UpdateStatsWithColors(statsWithColors As List(Of Tuple(Of String, Color)), font As Font, corner As String)
        Me.currentStatsWithColors = statsWithColors ' Yeni renkli listeyi sakla
        Me.currentFont = font
        Me.currentCorner = corner

        ' Formun boyutunu ve konumunu metne göre ayarla
        ResizeAndPositionForm()

        ' Formun yeniden çizilmesini tetikle (OnPaint olayını çağırır)
        Me.Invalidate()
    End Sub

    ''' <summary>
    ''' Formu metnin boyutuna göre yeniden boyutlandırır ve köşeye yerleştirir.
    ''' </summary>
    Private Sub ResizeAndPositionForm()
        Dim maxWidth As Integer = 0
        Dim totalHeight As Integer = 5 ' Üst boşluk

        ' Metin boyutunu ölçmek için geçici bir grafik nesnesi kullan
        Using g As Graphics = Me.CreateGraphics()
            ' DÖNGÜ GÜNCELLENDİ: Tuple listesi üzerinde dolaş
            For Each statTuple As Tuple(Of String, Color) In Me.currentStatsWithColors
                Dim stat As String = statTuple.Item1 ' Metni tuple'ın birinci elemanından al

                Dim size As SizeF = g.MeasureString(stat, Me.currentFont)
                If size.Width > maxWidth Then maxWidth = CInt(Math.Ceiling(size.Width))
                totalHeight += CInt(Math.Ceiling(size.Height))
            Next
        End Using

        ' Formun boyutunu ayarla
        Me.Size = New Size(maxWidth + 10, totalHeight) ' Sağ ve alt boşluk

        ' Formun konumunu ayarla
        Dim bounds = Screen.PrimaryScreen.Bounds
        Select Case Me.currentCorner
            Case "TopLeft"
                Me.Location = New Point(10, 10)
            Case "TopRight"
                Me.Location = New Point(bounds.Width - Me.Width - 10, 10)
            Case "BottomLeft"
                Me.Location = New Point(10, bounds.Height - Me.Height - 54) ' (Görev çubuğu payı)
            Case "BottomRight"
                Me.Location = New Point(bounds.Width - Me.Width - 10, bounds.Height - Me.Height - 54)
        End Select
    End Sub

    ''' <summary>
    ''' Me.Invalidate() çağrıldığında tetiklenir ve metni ekrana çizer.
    ''' </summary>
    Protected Overrides Sub OnPaint(e As PaintEventArgs)
        MyBase.OnPaint(e)

        e.Graphics.Clear(Color.Magenta)
        e.Graphics.TextRenderingHint = TextRenderingHint.SingleBitPerPixelGridFit

        Dim yPos As Integer = 5 ' İlk metnin Y konumu

        ' DÖNGÜ GÜNCELLENDİ: Tuple listesi üzerinde dolaş ve her satır için kendi rengini kullan
        For Each statTuple As Tuple(Of String, Color) In Me.currentStatsWithColors
            Dim statText As String = statTuple.Item1
            Dim statColor As Color = statTuple.Item2

            ' Her satır için ayrı SolidBrush oluşturulur ve rengi ayarlanır
            Using brush As New SolidBrush(statColor)
                e.Graphics.DrawString(statText, Me.currentFont, brush, 5, yPos)
            End Using

            yPos += Me.currentFont.Height ' Bir sonraki satıra geç
        Next
    End Sub

    Private Sub OverlayForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub
End Class