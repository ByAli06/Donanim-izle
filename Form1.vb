Imports LibreHardwareMonitor.Hardware
Imports System.Runtime.InteropServices
Imports Microsoft.Win32
Public Class Form1

    ' GDI hafıza sızıntısını önlemek için ikon referanslarını tutar
    Private hIcon_cpu_old As IntPtr = IntPtr.Zero
    Private hIcon_gpu_old As IntPtr = IntPtr.Zero

    ' GDI ikon referansını temizlemek için Windows API fonksiyonu
    <DllImport("user32.dll", CharSet:=CharSet.Auto)>
    Private Shared Function DestroyIcon(hIcon As IntPtr) As Boolean
    End Function

    ' Computer nesnesi, donanım bilgisini toplamak için kullanılır.
    Private ReadOnly computer As New LibreHardwareMonitor.Hardware.Computer()
    Private ReadOnly currentAppName As String = System.IO.Path.GetFileName(Application.ExecutablePath)
    ' Başlatıcı dosyasının hedef adı (örneğin: "DonanimIzleyici!.exe")
    Private ReadOnly launcherAppName As String = System.IO.Path.GetFileNameWithoutExtension(Application.ExecutablePath) & "!.exe"
    ' Başlatıcı dosyasının Kayıt Defteri Anahtar Adı (örneğin: "DonanimIzleyici!")
    Private ReadOnly launcherRegistryKeyName As String = System.IO.Path.GetFileNameWithoutExtension(Application.ExecutablePath) & "!"
    ' Kayıt Defteri anahtarı yolu
    Private Const REGISTRY_KEY_RUN As String = "SOFTWARE\Microsoft\Windows\CurrentVersion\Run"
    ' CPU Çekirdek Sayısı ve Markası için değişkenler
    Private ReadOnly coreCount As Integer = Environment.ProcessorCount
    Private cpuBrandName As String = "Bilinmiyor"
    Private gpuBrandName As String = "Bilinmiyor"
    ' PerformanceCounter'ı Form seviyesinde tanımlayın
    Private ReadOnly ramCounter As New PerformanceCounter("Memory", "Available MBytes")

    Dim TOTAL_RAM_GB As Single = 0

    ' Overlay formunu ana formun içinde tanımla
    Private myOverlay As New OverlayForm()

    ' Form yüklendiğinde donanım taraması bitene kadar Timer'ı kilitler
    Private isHardwareInitialized As Boolean = False

    ''' <summary>
    ''' Uygulamanın Windows başlangıcında çalışıp çalışmayacağını ayarlar (Başlatıcıyı hedefler).
    ''' </summary>
    Private Sub ToggleStartup(enable As Boolean)

        Dim launcherPath As String = System.IO.Path.Combine(Application.StartupPath, launcherAppName)

        Try
            ' Run anahtarını aç (geçici olarak yazma izniyle)
            Using key As RegistryKey = Registry.CurrentUser.OpenSubKey(REGISTRY_KEY_RUN, True)
                If key Is Nothing Then
                    MessageBox.Show("Kayıt Defterine erişilemiyor.", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error)
                    Return
                End If

                If enable Then
                    ' Başlangıçta çalıştırmak için: Başlatıcı dosyasının tam yolunu kaydet
                    If System.IO.File.Exists(launcherPath) Then
                        key.SetValue(launcherRegistryKeyName, launcherPath)
                    Else
                        MessageBox.Show("Başlatıcı dosyası bulunamadı. Lütfen önce dosyayı kopyalayın.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    End If
                Else
                    ' Başlangıçta çalıştırmayı iptal etmek için: Kaydı sil
                    If key.GetValue(launcherRegistryKeyName) IsNot Nothing Then
                        key.DeleteValue(launcherRegistryKeyName)
                    End If
                End If
            End Using
        Catch ex As Exception
            MessageBox.Show($"Başlangıç ayarı güncellenirken hata oluştu: {ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub


    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        ' === My.Settings Kontrolü ===
        ' Kullanıcı daha önce bir font seçmediyse, varsayılan bir font ata
        If My.Settings.Karakter Is Nothing Then
            My.Settings.Karakter = New Font("Arial", 8, FontStyle.Bold)
        End If

        ' Renkler boşsa (ilk çalıştırma), varsayılan renkleri ata
        If My.Settings.Renk1 = Color.Empty Then
            My.Settings.Renk1 = Color.Yellow
        End If
        If My.Settings.Renk2 = Color.Empty Then
            My.Settings.Renk2 = Color.Lime
        End If
        If My.Settings.RadioSecimi = 2 Then
            rbTopRight.Checked = False
            rbTopLeft.Checked = False
            rbBottomRight.Checked = False
            rbBottomLeft.Checked = True
        ElseIf My.Settings.RadioSecimi = 4 Then
            rbTopRight.Checked = False
            rbTopLeft.Checked = False
            rbBottomLeft.Checked = False
            rbBottomRight.Checked = True
        ElseIf My.Settings.RadioSecimi = 1 Then
            rbTopRight.Checked = False
            rbBottomRight.Checked = False
            rbBottomLeft.Checked = False
            rbTopLeft.Checked = True
        ElseIf My.Settings.RadioSecimi = 3 Then
            rbTopLeft.Checked = False
            rbBottomRight.Checked = False
            rbBottomLeft.Checked = False
            rbTopRight.Checked = True
        End If
        KarakterSec.Font = My.Settings.Karakter
        Karakter2Sec.Font = My.Settings.Karakter2
        KarakterSec.Font = New Font(My.Settings.Karakter.FontFamily, 12, KarakterSec.Font.Style)
        Karakter2Sec.Font = New Font(My.Settings.Karakter2.FontFamily, 12, Karakter2Sec.Font.Style)
        ' === Kontrol Sonu ===

        ' === Overlay Ayar Kontrolü ===
        If My.Settings.Karakter2 Is Nothing Then
            My.Settings.Karakter2 = New Font("Arial", 12, FontStyle.Bold)
        End If
        If My.Settings.Renk3 = Color.Empty Then
            My.Settings.Renk3 = Color.Lime ' (Canlı, görünen bir renk)
        End If
        ' === Kontrol Sonu ===
        ' === YENİ ASENKRON YÜKLEME ===
        ' Ağır işlemleri başlat, ancak formun açılmasını bekleme (No Await)
        InitializeHardwareAsync()
    End Sub

    ''' <summary>
    ''' Form açıldıktan sonra arka planda çalışır, donanımı tarar ve etiketleri doldurur.
    ''' </summary>
    Private Async Sub InitializeHardwareAsync()
        Try
            ' Arayüzün donmaması için tüm ağır işlemleri Task.Run içine al
            Await Task.Run(Sub()
                               ' LHM'yi başlat
                               computer.IsCpuEnabled = True
                               computer.IsGpuEnabled = True
                               computer.IsMemoryEnabled = True
                               computer.Open()

                               ' İşlemci Markasını Al
                               Dim cpuHardware = computer.Hardware.FirstOrDefault(Function(h) h.HardwareType = HardwareType.Cpu)
                               If cpuHardware IsNot Nothing Then
                                   cpuBrandName = cpuHardware.Name
                               End If

                               ' Ekran Kartı Markasını Al
                               Dim gpuHardware = computer.Hardware.FirstOrDefault(Function(h) h.HardwareType = HardwareType.GpuNvidia OrElse h.HardwareType = HardwareType.GpuAmd OrElse h.HardwareType = HardwareType.GpuIntel)
                               If gpuHardware IsNot Nothing Then
                                   gpuBrandName = gpuHardware.Name
                               End If

                               ' Toplam RAM Miktarını WMI ile Hesapla
                               Try
                                   Dim searcher As New System.Management.ManagementObjectSearcher("SELECT TotalVisibleMemorySize FROM Win32_OperatingSystem")
                                   For Each queryObj As System.Management.ManagementObject In searcher.Get()
                                       Dim totalKBytes As ULong = CULng(queryObj("TotalVisibleMemorySize"))
                                       TOTAL_RAM_GB = CDbl(totalKBytes) / 1024.0 / 1024.0
                                       Exit For
                                   Next
                               Catch ex As Exception
                                   ' ... (WMI/ComputerInfo yedek kodunuz) ...
                               End Try
                           End Sub)

            ' === İşlemler Bitti, Etiketleri Doldur ===
            Label7.Text = $"İşlemci : {coreCount} Çekirdek - {cpuBrandName}"
            Label8.Text = $"Wind. Sürm: {Environment.OSVersion.VersionString}"
            Label6.Text = $"Ekran Kartı: {gpuBrandName}"

            ' Her şey hazır, Timer'ın çalışmasına izin ver
            isHardwareInitialized = True
            If CheckBox3.Checked Then
                If CheckBox1.Checked = False And CheckBox2.Checked = False Then
                    NotifyIcon3.Visible = True
                End If
                Button2.PerformClick()
                Me.Hide()
            End If
        Catch ex As Exception
            MessageBox.Show($"Donanım başlatılırken kritik hata: {ex.Message}")
        End Try
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        If Timer1.Enabled Then
            Timer1.Stop()
            Button2.Text = "İzlemeyi Başlat"

            ' 1. Formu tamamen kapat ve bellekten temizle (EN İYİ YÖNTEM)
            If myOverlay IsNot Nothing Then
                myOverlay.Close()
                myOverlay.Dispose()
                myOverlay = Nothing ' Nesneyi temizle
                'myOverlay.Hide()
            End If

            'Label1.Text = "İzleme Durduruldu."
            Label1.ForeColor = Color.DarkOrange
            Label2.ForeColor = Color.DarkOrange
            Label9.ForeColor = Color.DarkOrange
            Label10.ForeColor = Color.DarkOrange
            Label3.ForeColor = Color.DarkOrange
            Button2.ForeColor = Color.DeepSkyBlue
            Label5.ForeColor = Color.DarkOrange
            Label4.ForeColor = Color.DarkOrange
            ' --- GÜNCELLENMİŞ TEMİZLİK ---
            CleanUpIcon(NotifyIcon1, hIcon_cpu_old)
            CleanUpIcon(NotifyIcon2, hIcon_gpu_old)
            ' İkonları varsayılan uygulama ikonuna döndür
            NotifyIcon1.Icon = Me.Icon
            NotifyIcon2.Icon = Me.Icon
            ' --- TEMİZLİK SONU ---
        Else
            ' 1. Overlay formunu yeniden oluştur (Çünkü kapatıldı)
            myOverlay = New OverlayForm()
            Timer1.Start()
            Button2.Text = "İzlemeyi Durdur"

            Button2.ForeColor = Color.Lime
            Label1.ForeColor = My.Settings.Renk1
            Label2.ForeColor = My.Settings.Renk1
            Label9.ForeColor = My.Settings.Renk1
            Label5.ForeColor = My.Settings.Renk5
            Label4.ForeColor = My.Settings.Renk2
            Label3.ForeColor = My.Settings.Renk2
            Label10.ForeColor = My.Settings.Renk2
        End If
    End Sub

    Private Function GetCpuTemperature() As Single
        ' Tüm donanım sensörlerini güncelle
        computer.Hardware.FirstOrDefault(Function(h) h.HardwareType = HardwareType.Cpu)?.Update()

        ' CPU donanımını bul
        Dim cpuHardware = computer.Hardware.FirstOrDefault(Function(h) h.HardwareType = HardwareType.Cpu)
        If cpuHardware IsNot Nothing Then
            ' "Sıcaklık" sensörlerini ara
            For Each sensor As ISensor In cpuHardware.Sensors
                If sensor.SensorType = SensorType.Temperature Then
                    ' Tipik olarak "CPU Package" veya "CPU Core" sıcaklığını ararız.
                    If sensor.Name.Contains("Package") OrElse sensor.Name.Contains("Core") Then
                        ' Value, sensörün mevcut değerini döndürür.
                        If sensor.Value.HasValue Then
                            Return sensor.Value.Value
                        End If
                    End If
                End If
            Next
        End If

        Return 0 ' Başarısız olursa 0 döndür
    End Function

    Private Sub Form1_FormClosing(sender As Object, e As FormClosingEventArgs) Handles MyBase.FormClosing
        ' Kapanırken Timer'ı durdur ve LHM kaynaklarını serbest bırak.
        If Timer1.Enabled Then
            Timer1.Stop()
        End If
        My.Settings.Save()
        ' --- GÜNCELLENMİŞ TEMİZLİK ---
        CleanUpIcon(NotifyIcon1, hIcon_cpu_old)
        CleanUpIcon(NotifyIcon2, hIcon_gpu_old)
        ' --- TEMİZLİK SONU ---
        computer.Close()
    End Sub

    Private Sub Timer1_Tick(sender As Object, e As EventArgs) Handles Timer1.Tick
        ' === YENİ KİLİT ===
        ' Arka plandaki donanım taraması bitmediyse bu Tick'i atla
        If Not isHardwareInitialized Then Return
        ' === KİLİT SONU ===

        ' 1. Tüm donanım verilerini güncelle
        computer.Accept(New UpdateVisitor()) ' UpdateVisitor sınıfının tanımlı olduğunu varsayıyoruz.

        ' Veri toplama değişkenleri
        Dim cpuTemp As Single = 0
        Dim cpuLoad As Single = 0
        Dim gpuTemp As Single = 0
        Dim gpuLoad As Single = 0
        Dim ramUsedGB As Single = 0
        Dim ramTotalGB As Single = 0

        ' 2. CPU Verilerini Al (Sıcaklık ve Yük)
        Dim cpuHardware = computer.Hardware.FirstOrDefault(Function(h) h.HardwareType = HardwareType.Cpu)
        If cpuHardware IsNot Nothing Then
            For Each sensor As ISensor In cpuHardware.Sensors
                If sensor.Value.HasValue Then
                    Select Case sensor.SensorType
                        Case SensorType.Temperature
                            If sensor.Name.Contains("Package") OrElse sensor.Name.Contains("Tdie") Then
                                cpuTemp = sensor.Value.Value
                            End If
                        Case SensorType.Load
                            If sensor.Name.Contains("Total") Then
                                cpuLoad = sensor.Value.Value
                            End If
                    End Select
                End If
            Next
        End If

        ' 3. GPU Verilerini Al (Sıcaklık ve Yük - Genişletilmiş Filtre)
        Dim gpuHardware = computer.Hardware.FirstOrDefault(Function(h) h.HardwareType = HardwareType.GpuNvidia OrElse h.HardwareType = HardwareType.GpuAmd OrElse h.HardwareType = HardwareType.GpuIntel)
        If gpuHardware IsNot Nothing Then
            For Each sensor As ISensor In gpuHardware.Sensors
                If sensor.Value.HasValue Then
                    Select Case sensor.SensorType
                        Case SensorType.Temperature
                            ' GPU için sadece "Core" değil, genel sıcaklık adlarını da kontrol et
                            If sensor.Name.Contains("Core") OrElse sensor.Name.Contains("GPU Temp") Then
                                gpuTemp = sensor.Value.Value
                            End If
                        Case SensorType.Load
                            ' GPU Core yükünü al (Load tipinde ve Core/Total içeren)
                            If sensor.Name.Contains("Core") OrElse sensor.Name.Contains("Total") Then
                                gpuLoad = sensor.Value.Value
                            End If
                    End Select
                End If
            Next
        End If

        ' 4. RAM Verilerini Al (Daha güvenilir okuma)
        Dim memoryHardware = computer.Hardware.FirstOrDefault(Function(h) h.HardwareType = HardwareType.Memory)
        If memoryHardware IsNot Nothing Then
            For Each sensor As ISensor In memoryHardware.Sensors
                If sensor.SensorType = SensorType.Data AndAlso sensor.Value.HasValue Then
                    If sensor.Name.Contains("Used") Then
                        ' RAM kullanımı MB cinsinden gelir
                        ramUsedGB = sensor.Value.Value / 1024.0
                    ElseIf sensor.Name.Contains("Total") Then
                        ramTotalGB = sensor.Value.Value / 1024.0
                    End If
                End If
            Next
        End If

        ' Kullanılabilir RAM Miktarı (MB cinsinden)
        Dim availableMB As Single = ramCounter.NextValue()

        ' Kullanılabilir MB'ı GB'a çevir
        Dim availableGB As Single = availableMB / 1024.0

        If TOTAL_RAM_GB > 0 Then
            ' Toplam RAM'den kullanılabilir RAM'i çıkararak kullanılan RAM'i bul
            ramUsedGB = TOTAL_RAM_GB - availableGB
            If ramUsedGB < 0 Then ramUsedGB = 0 ' Negatif sonuçları engelle
        Else
            ramUsedGB = 0 ' Sabit değer bile yoksa
        End If

        If TOTAL_RAM_GB > 0 Then
            Label5.Text = $"RAM: {Math.Round(ramUsedGB, 2)} GB Kullanılıyor / {TOTAL_RAM_GB} GB Toplam"
        Else
            Label5.Text = "RAM: Toplam RAM Sabit Değeri Eksik!"
        End If

        ' Label 1: İşlemci Sıcaklığı
        Label1.Text = $"CPU Sıcaklığı: {Math.Round(cpuTemp, 1)}°C"


        ' Label 2: İşlemci Kullanım Yüzdesi
        Label2.Text = $"{Math.Round(cpuLoad, 1)}%"

        ' Label 3: Ekran Kartı Sıcaklığı
        If gpuTemp > 0 Then
            Label3.Text = $"GPU Sıcaklığı: {Math.Round(gpuTemp, 1)}°C"
        Else
            Label3.Text = "0"
        End If

        ' Label 4: Ekran Kartı Kullanım Yüzdesi
        If gpuLoad > 0 Then
            Label4.Text = $"{Math.Round(gpuLoad, 1)}%"
        Else
            Label4.Text = "0%"
        End If

        ' --- YENİ EKLENEN KISIM ---

        ' 1. Ayarları oku
        Dim userFont As Font = My.Settings.Karakter
        Dim colorCpu As Color = My.Settings.Renk1
        Dim colorGpu As Color = My.Settings.Renk2

        ' 2. CPU İkonunu (NotifyIcon1) Güncelle
        If CheckBox1.Checked Then
            Dim cpuText As String = Math.Round(cpuTemp, 0).ToString()
            UpdateNotifyIcon(NotifyIcon1, cpuText, userFont, colorCpu, hIcon_cpu_old)
            ' Tooltip'i ayarla (Windows'un ikonları ayırmasına yardımcı olabilir)
            NotifyIcon1.Text = $"CPU Sıcaklığı: {cpuText}°C"
        ElseIf hIcon_cpu_old <> IntPtr.Zero Then
            ' CheckBox kapalıysa ve ikon hala çiziliyse, bir kez temizle
            CleanUpIcon(NotifyIcon1, hIcon_cpu_old)
            NotifyIcon1.Text = "CPU İzleme (Devre Dışı)"
        End If

        ' 3. GPU İkonunu (NotifyIcon2) Güncelle
        If CheckBox2.Checked AndAlso gpuTemp > 0 Then
            Dim gpuText As String = Math.Round(gpuTemp, 0).ToString()
            UpdateNotifyIcon(NotifyIcon2, gpuText, userFont, colorGpu, hIcon_gpu_old)
            ' Tooltip'i ayarla
            NotifyIcon2.Text = $"GPU Sıcaklığı: {gpuText}°C"
        ElseIf hIcon_gpu_old <> IntPtr.Zero Then
            ' CheckBox kapalıysa, GPU 0'sa veya okunmadıysa, bir kez temizle
            CleanUpIcon(NotifyIcon2, hIcon_gpu_old)
            NotifyIcon2.Text = "GPU İzleme (Devre Dışı)"
        End If
        ' --- GÜNCELLEME SONU ---

        ' === YENİ OVERLAY GÜNCELLEME BLOĞU ===
        ' >> RENK AYARLARI VE YENİ LİSTE TANIMI <<
        Dim cpuColor As Color = My.Settings.Renk3 ' CPU rengi (Renk3)
        Dim gpuColor As Color = My.Settings.Renk4 ' GPU rengi (Renk4)
        Dim ramColor As Color = My.Settings.Renk5 ' RAM rengi (Renk5)

        ' ESKİ: Dim overlayStats As New List(Of String)
        ' YENİ: Liste, (Metin, Renk) çiftlerini tutacak.
        Dim overlayStatsWithColors As New List(Of Tuple(Of String, Color))

        ' RAM için "availableGB" değişkenine ihtiyacımız var, Timer'ın üst kısımlarından
        ' (Dim availableGB As Single = availableMB / 1024.0) alınmalıdır.

        If cbSideBySide.Checked Then
            ' --- YAN YANA GÖRÜNÜM ---
            Dim allGroups As New List(Of String)

            ' CPU Grubu
            Dim cpuStrings As New List(Of String)
            If cbCpuLoad.Checked Then cpuStrings.Add($"% {Math.Round(cpuLoad, 0)}")
            If cbCpuTemp.Checked Then cpuStrings.Add($"{Math.Round(cpuTemp, 0)} °C")
            If cpuStrings.Count > 0 Then allGroups.Add($"Cpu : {String.Join(" - ", cpuStrings)}")

            ' GPU Grubu
            Dim gpuStrings As New List(Of String)
            If cbGpuLoad.Checked Then gpuStrings.Add($"% {Math.Round(gpuLoad, 0)}")
            If cbGpuTemp.Checked Then gpuStrings.Add($"{Math.Round(gpuTemp, 0)} °C")
            If gpuStrings.Count > 0 Then allGroups.Add($"GPU : {String.Join(" - ", gpuStrings)}")

            ' RAM Grubu
            If cbRam.Checked Then
                allGroups.Add($"Ram : {Math.Round(ramUsedGB, 1)}gb Boşta: {Math.Round(availableGB, 1)}gb")
            End If

            ' Tüm grupları tek bir satırda birleştir (Tüm grup aynı renkte gösterilecek)
            If allGroups.Count > 0 Then
                ' Yan yana görünümde birden fazla grup olduğu için, ana rengi CPU'dan alalım.
                ' Bütün satırın tek bir renkte olması gerekir.
                overlayStatsWithColors.Add(New Tuple(Of String, Color)(String.Join("  |  ", allGroups), cpuColor))
            End If

        Else
            ' --- ALT ALTA GÖRÜNÜM ---
            ' Her metin satırı, kendi rengiyle birlikte tuple olarak eklenir.

            If cbCpuTemp.Checked Then overlayStatsWithColors.Add(New Tuple(Of String, Color)($"Cpu : {Math.Round(cpuTemp, 0)} °C", cpuColor))
            If cbCpuLoad.Checked Then overlayStatsWithColors.Add(New Tuple(Of String, Color)($"Cpu : % {Math.Round(cpuLoad, 0)}", cpuColor))

            If cbGpuTemp.Checked Then overlayStatsWithColors.Add(New Tuple(Of String, Color)($"GPU : {Math.Round(gpuTemp, 0)} °C", gpuColor))
            If cbGpuLoad.Checked Then overlayStatsWithColors.Add(New Tuple(Of String, Color)($"GPU : % {Math.Round(gpuLoad, 0)}", gpuColor))

            If cbRam.Checked Then
                overlayStatsWithColors.Add(New Tuple(Of String, Color)($"Ram : {Math.Round(ramUsedGB, 1)}gb Boşta: {Math.Round(availableGB, 1)}gb", ramColor))
            End If
        End If

        ' === OVERLAY GÜNCELLEME ÇAĞRISI ===
        ' Eğer gösterilecek en az bir veri varsa...
        If overlayStatsWithColors.Count > 0 Then
            Dim overlayFont As Font = My.Settings.Karakter2
            ' overlayColor artık kullanılmıyor, çünkü renkler listede tutuluyor.

            Dim corner As String = "TopLeft"
            If rbTopRight.Checked Then
                corner = "TopRight"
            ElseIf rbBottomLeft.Checked Then
                corner = "BottomLeft"
            ElseIf rbBottomRight.Checked Then
                corner = "BottomRight"
            End If

            ' ARTIK YENİ METOT VE YENİ LİSTE KULLANILIYOR
            myOverlay.UpdateStatsWithColors(overlayStatsWithColors, overlayFont, corner)

            If Not myOverlay.Visible Then
                myOverlay.Show()
            End If
        Else
            ' Eğer hiçbir CheckBox seçili değilse, overlay'i gizle
            If myOverlay.Visible Then
                myOverlay.Hide()
            End If
        End If
        ' === OVERLAY BLOĞU SONU ===

    End Sub

    ''' <summary>
    ''' NotifyIcon'u, My.Settings'ten alınan ayarlara göre dinamik olarak günceller.
    ''' </summary>
    ''' <param name="targetIcon">Güncellenecek NotifyIcon nesnesi (NotifyIcon1 veya NotifyIcon2)</param>
    ''' <param name="text">İkonda gösterilecek metin (örn: "30")</param>
    ''' <param name="baseFont">My.Settings'ten alınan temel font</param>
    ''' <param name="textColor">My.Settings'ten alınan renk</param>
    ''' <param name="hIcon_old">Bu ikonun önceki GDI referansını tutan değişken (ByRef ile)</param>
    Private Sub UpdateNotifyIcon(targetIcon As NotifyIcon, text As String, baseFont As Font, textColor As Color, ByRef hIcon_old As IntPtr)

        Try
            ' 1. 16x16 piksellik bir Bitmap oluştur
            Using bmp As New Bitmap(16, 16)
                Using g As Graphics = Graphics.FromImage(bmp)

                    g.Clear(Color.Transparent)
                    g.TextRenderingHint = Drawing.Text.TextRenderingHint.SingleBitPerPixelGridFit ' orijinal
                    'g.TextRenderingHint = Drawing.Text.TextRenderingHint.AntiAliasGridFit ' kırpılma sorunu denemesi
                    ' 2. Font ve Fırça tanımla
                    ' NOT: Kullanıcının seçtiği font ailesini kullan, ancak boyutu ikon için sabitle (örn: 8pt Bold).
                    Using font As New Font(baseFont.FontFamily, 8, FontStyle.Bold)
                        Using brush As New SolidBrush(textColor)

                            ' 3. Metni tam merkeze çiz
                            Dim sf As New StringFormat()
                            sf.Alignment = StringAlignment.Center
                            sf.LineAlignment = StringAlignment.Center

                            g.DrawString(text, font, brush, New Rectangle(0, 0, 16, 16), sf)
                        End Using
                    End Using
                End Using

                ' 4. Bitmap'ten yeni bir İkon Kolu (Hicon) oluştur
                Dim hIcon_new As IntPtr = bmp.GetHicon()

                ' 5. NotifyIcon'a yeni ikonu ata
                targetIcon.Icon = Icon.FromHandle(hIcon_new)

                ' 6. ÖNCEKİ ikonu hafızadan temizle
                If hIcon_old <> IntPtr.Zero Then
                    DestroyIcon(hIcon_old)
                End If

                ' 7. Yeni ikonun referansını "önceki" olarak sakla
                hIcon_old = hIcon_new

            End Using

        Catch ex As Exception
            Debug.WriteLine($"NotifyIcon güncelleme hatası: {ex.Message}")
        End Try
    End Sub

    ''' <summary>
    ''' Hedef NotifyIcon'u temizler ve GDI hafızasını serbest bırakır.
    ''' </summary>
    Private Sub CleanUpIcon(targetIcon As NotifyIcon, ByRef hIcon_old As IntPtr)
        If hIcon_old <> IntPtr.Zero Then
            DestroyIcon(hIcon_old)
            hIcon_old = IntPtr.Zero
        End If
        ' İkonu gizlemek için Nothing ata (Me.Icon yerine)
        targetIcon.Icon = Nothing
    End Sub

    Private Sub KarakterSec_Click(sender As Object, e As EventArgs) Handles KarakterSec.Click
        ' Kullanıcıya bir font seçtir
        FontDialog1.Font = My.Settings.Karakter
        If FontDialog1.ShowDialog() = DialogResult.OK Then
            My.Settings.Karakter = FontDialog1.Font
            My.Settings.Save() ' Ayarı kaydet
            KarakterSec.Font = New Font(My.Settings.Karakter.FontFamily, 12, KarakterSec.Font.Style)
        End If
    End Sub

    Private Sub Renk1Sec_Click(sender As Object, e As EventArgs) Handles Renk1Sec.Click
        ' CPU (Simge 1) için renk seçtir
        ColorDialog1.Color = My.Settings.Renk1
        If ColorDialog1.ShowDialog() = DialogResult.OK Then
            My.Settings.Renk1 = ColorDialog1.Color
            My.Settings.Save() ' Ayarı kaydet
            SecileneRenkVer()
        End If
    End Sub

    Private Sub Renk2Sec_Click(sender As Object, e As EventArgs) Handles Renk2Sec.Click
        ' GPU (Simge 2) için renk seçtir
        ColorDialog1.Color = My.Settings.Renk2
        If ColorDialog1.ShowDialog() = DialogResult.OK Then
            My.Settings.Renk2 = ColorDialog1.Color
            My.Settings.Save() ' Ayarı kaydet
            SecileneRenkVer()
        End If
    End Sub

    Private Sub Karakter2Sec_Click(sender As Object, e As EventArgs) Handles Karakter2Sec.Click
        FontDialog2.Font = My.Settings.Karakter2
        If FontDialog2.ShowDialog() = DialogResult.OK Then
            My.Settings.Karakter2 = FontDialog2.Font
            My.Settings.Save()
            Karakter2Sec.Font = New Font(My.Settings.Karakter2.FontFamily, 12, Karakter2Sec.Font.Style)
        End If
    End Sub

    Private Sub Renk3Sec_Click(sender As Object, e As EventArgs) Handles Renk3Sec.Click
        ColorDialog2.Color = My.Settings.Renk3
        If ColorDialog2.ShowDialog() = DialogResult.OK Then
            My.Settings.Renk3 = ColorDialog2.Color
            My.Settings.Save()
            SecileneRenkVer()
        End If
    End Sub

    ' UpdateVisitor sınıfı, donanım verilerini güncellemek için kullanılır.
    Public Class UpdateVisitor
        Implements IVisitor

        Public Sub VisitComputer(computer As IComputer) Implements IVisitor.VisitComputer
            For Each hardware As IHardware In computer.Hardware
                hardware.Accept(Me)
            Next
        End Sub

        Public Sub VisitHardware(hardware As IHardware) Implements IVisitor.VisitHardware
            hardware.Update() ' Bu satır, verilerin donanımdan çekilmesini sağlar.
            For Each subHardware As IHardware In hardware.SubHardware
                subHardware.Accept(Me)
            Next
        End Sub

        Public Sub VisitSensor(sensor As ISensor) Implements IVisitor.VisitSensor
            ' Sensörler için ekstra güncelleme gerekmez.
        End Sub

        Public Sub VisitParameter(parameter As IParameter) Implements IVisitor.VisitParameter
            ' Parametreler için ekstra güncelleme gerekmez.
        End Sub
    End Class

    Private Sub SecileneRenkVer()
        If rbBottomRight.Checked = True Then
            rbBottomRight.ForeColor = My.Settings.aktif
        Else
            rbBottomRight.ForeColor = My.Settings.pasif
        End If
        If rbBottomLeft.Checked = True Then
            rbBottomLeft.ForeColor = My.Settings.aktif
        Else
            rbBottomLeft.ForeColor = My.Settings.pasif
        End If
        If rbTopLeft.Checked = True Then
            rbTopLeft.ForeColor = My.Settings.aktif
        Else
            rbTopLeft.ForeColor = My.Settings.pasif
        End If
        If rbTopRight.Checked = True Then
            rbTopRight.ForeColor = My.Settings.aktif
        Else
            rbTopRight.ForeColor = My.Settings.pasif
        End If
        If CheckBox1.Checked = True Then
            CheckBox1.ForeColor = My.Settings.Renk1
        Else
            CheckBox1.ForeColor = My.Settings.pasif
        End If
        If CheckBox2.Checked = True Then
            CheckBox2.ForeColor = My.Settings.Renk2
        Else
            CheckBox2.ForeColor = My.Settings.pasif
        End If
        If CheckBox3.Checked = True Then
            CheckBox3.ForeColor = My.Settings.aktif
        Else
            CheckBox3.ForeColor = My.Settings.pasif
        End If
        If cbSideBySide.Checked = True Then
            cbSideBySide.ForeColor = My.Settings.aktif
        Else
            cbSideBySide.ForeColor = Color.White
        End If
        If cbGpuLoad.Checked = True Then
            cbGpuLoad.ForeColor = My.Settings.Renk4
        Else
            cbGpuLoad.ForeColor = My.Settings.pasif
        End If
        If cbCpuTemp.Checked = True Then
            cbCpuTemp.ForeColor = My.Settings.Renk3
        Else
            cbCpuTemp.ForeColor = My.Settings.pasif
        End If
        If cbCpuLoad.Checked = True Then
            cbCpuLoad.ForeColor = My.Settings.Renk3
        Else
            cbCpuLoad.ForeColor = My.Settings.pasif
        End If
        If cbRam.Checked = True Then
            cbRam.ForeColor = My.Settings.Renk5
        Else
            cbRam.ForeColor = My.Settings.pasif
        End If
        If cbBaslat.Checked = True Then
            cbBaslat.ForeColor = Color.DeepSkyBlue
        Else
            cbBaslat.ForeColor = My.Settings.pasif
        End If
        If cbGpuTemp.Checked = True Then
            cbGpuTemp.ForeColor = My.Settings.Renk4
        Else
            cbGpuTemp.ForeColor = My.Settings.pasif
        End If
        Renk1Sec.FlatAppearance.BorderColor = My.Settings.Renk1
        Renk2Sec.FlatAppearance.BorderColor = My.Settings.Renk2
        Renk3Sec.FlatAppearance.BorderColor = My.Settings.Renk3
        Renk4Sec.FlatAppearance.BorderColor = My.Settings.Renk4
        Renk5Sec.FlatAppearance.BorderColor = My.Settings.Renk5
        Label1.ForeColor = My.Settings.Renk1
        Label2.ForeColor = My.Settings.Renk1
        Label9.ForeColor = My.Settings.Renk1
        Label5.ForeColor = My.Settings.Renk5
        Label4.ForeColor = My.Settings.Renk2
        Label3.ForeColor = My.Settings.Renk2
        Label10.ForeColor = My.Settings.Renk2
    End Sub

    Private Sub rbTopLeft_CheckedChanged(sender As Object, e As EventArgs) Handles rbTopLeft.CheckedChanged
        My.Settings.RadioSecimi = 1
        My.Settings.Save()
        SecileneRenkVer()
    End Sub

    Private Sub rbBottomLeft_CheckedChanged(sender As Object, e As EventArgs) Handles rbBottomLeft.CheckedChanged
        My.Settings.RadioSecimi = 2
        My.Settings.Save()
        SecileneRenkVer()
    End Sub

    Private Sub rbBottomRight_CheckedChanged(sender As Object, e As EventArgs) Handles rbBottomRight.CheckedChanged
        My.Settings.RadioSecimi = 4
        My.Settings.Save()
        SecileneRenkVer()
    End Sub

    Private Sub rbTopRight_CheckedChanged(sender As Object, e As EventArgs) Handles rbTopRight.CheckedChanged
        My.Settings.RadioSecimi = 3
        My.Settings.Save()
        SecileneRenkVer()
    End Sub

    Private Sub cbCpuTemp_CheckedChanged(sender As Object, e As EventArgs) Handles cbCpuTemp.CheckedChanged
        SecileneRenkVer()
    End Sub

    Private Sub cbGpuTemp_CheckedChanged(sender As Object, e As EventArgs) Handles cbGpuTemp.CheckedChanged
        SecileneRenkVer()
    End Sub

    Private Sub cbGpuLoad_CheckedChanged(sender As Object, e As EventArgs) Handles cbGpuLoad.CheckedChanged
        SecileneRenkVer()
    End Sub

    Private Sub cbCpuLoad_CheckedChanged(sender As Object, e As EventArgs) Handles cbCpuLoad.CheckedChanged
        SecileneRenkVer()
    End Sub

    Private Sub cbRam_CheckedChanged(sender As Object, e As EventArgs) Handles cbRam.CheckedChanged
        SecileneRenkVer()
    End Sub

    Private Sub CheckBox1_CheckedChanged(sender As Object, e As EventArgs) Handles CheckBox1.CheckedChanged
        SecileneRenkVer()
        NotifyIcon3.Visible = False
        My.Settings.Save()
    End Sub

    Private Sub CheckBox2_CheckedChanged(sender As Object, e As EventArgs) Handles CheckBox2.CheckedChanged
        SecileneRenkVer()
        NotifyIcon3.Visible = False
        My.Settings.Save()
    End Sub

    Private Sub cbSideBySide_CheckedChanged(sender As Object, e As EventArgs) Handles cbSideBySide.CheckedChanged
        cbSideBySide.Text = If(cbSideBySide.Checked, "Alt Alta Göster", "Yan Yana Göster")
        SecileneRenkVer()
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        If Button2.Text = "İzlemeyi Başlat" And CheckBox1.Checked = True Then
            NotifyIcon3.Visible = True
        ElseIf Button2.Text = "İzlemeyi Başlat" And CheckBox2.Checked = True Then
            NotifyIcon3.Visible = True
        End If
        If CheckBox1.Checked = False And CheckBox2.Checked = False Then
            NotifyIcon3.Visible = True
        End If
        Me.Hide()
    End Sub

    Private Sub NotifyIcon2_MouseDoubleClick(sender As Object, e As MouseEventArgs) Handles NotifyIcon2.MouseDoubleClick
        Me.Show()
    End Sub

    Private Sub NotifyIcon1_MouseDoubleClick(sender As Object, e As MouseEventArgs) Handles NotifyIcon1.MouseDoubleClick
        Me.Show()
    End Sub

    Private Sub NotifyIcon3_MouseDoubleClick(sender As Object, e As MouseEventArgs) Handles NotifyIcon3.MouseDoubleClick
        Me.Show()
    End Sub
    Private Sub cbBaslat_CheckedChanged(sender As Object, e As EventArgs) Handles cbBaslat.CheckedChanged
        SecileneRenkVer()

        If cbBaslat.Checked Then
            ' 1. Dosya Yollarını Tanımla
            Dim sourceFileName As String = "execalistir.exe" ' Proje Kaynaklarındaki dosya adı
            Dim sourcePath As String = Application.StartupPath ' Çalışma klasörü yolu
            Dim targetPath As String = System.IO.Path.Combine(sourcePath, launcherAppName) ' Hedef dosya: "Program Adı!.exe"

            ' 2. Başlatıcı Dosyasını Kontrol Et ve Kopyala
            If Not System.IO.File.Exists(targetPath) Then
                Try
                    ' 1. Kaynaklardan dosyayı Byte dizisi olarak al
                    Dim sourceResourceBytes As Byte() = My.Resources.execalistir

                    If sourceResourceBytes IsNot Nothing Then
                        Try
                            ' 2. Byte dizisini doğrudan hedef dosyaya yaz
                            System.IO.File.WriteAllBytes(targetPath, sourceResourceBytes)

                        Catch ex As Exception
                            MessageBox.Show($"Başlatıcı exe kopyalarken hata oluştu: {ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error)
                            cbBaslat.Checked = False ' Başarısız olursa CheckBox'ı kapat
                            Exit Sub
                        End Try
                    Else
                        MessageBox.Show($"Hata: '{sourceFileName}' kaynaklar bölümünde bulunamadı!", "Kritik Hata", MessageBoxButtons.OK, MessageBoxIcon.Error)
                        cbBaslat.Checked = False
                        Exit Sub
                    End If
                Catch ex As Exception
                    MessageBox.Show($"Başlatıcı exe kopyalarken hata oluştu: {ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error)
                    cbBaslat.Checked = False ' Başarısız olursa CheckBox'ı kapat
                    Exit Sub
                End Try
            End If

            ' 3. Kayıt Defterini Kontrol Et ve Ekle (ToggleStartup metodu bunu yapacak)
            ToggleStartup(True)

        Else
            ' 1. Kayıt Defterinden Sil
            ToggleStartup(False)

            ' 2. Başlatıcı Dosyasını Sil (İsteğe bağlı, ancak temizlik için iyi)
            Dim launcherPath As String = System.IO.Path.Combine(Application.StartupPath, launcherAppName)
            If System.IO.File.Exists(launcherPath) Then
                Try
                    System.IO.File.Delete(launcherPath)
                Catch ex As Exception
                    ' Kullanıcıya göstermeye gerek yok, sessizce hata ayıklama penceresine yazılabilir.
                    Debug.WriteLine($"Başlatıcı exe silerken hata oluştu: {ex.Message}")
                End Try
            End If
        End If
        If cbBaslat.Checked = True Then
            cbBaslat.Text = "Başlangıçta Çalışıyor"
        Else
            cbBaslat.Text = "Başlangıçta Çalıştır"
        End If
        My.Settings.Save()
    End Sub

    Private Sub KapatToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles KapatToolStripMenuItem.Click
        Me.Close()
    End Sub

    Private Sub CheckBox3_CheckedChanged(sender As Object, e As EventArgs) Handles CheckBox3.CheckedChanged

        SecileneRenkVer()
        My.Settings.Save()
    End Sub

    Private Sub Renk4Sec_Click(sender As Object, e As EventArgs) Handles Renk4Sec.Click
        ColorDialog2.Color = My.Settings.Renk4
        If ColorDialog2.ShowDialog() = DialogResult.OK Then
            My.Settings.Renk4 = ColorDialog2.Color
            My.Settings.Save()
            SecileneRenkVer()
        End If
    End Sub

    Private Sub Renk5Sec_Click(sender As Object, e As EventArgs) Handles Renk5Sec.Click
        ColorDialog2.Color = My.Settings.Renk5
        If ColorDialog2.ShowDialog() = DialogResult.OK Then
            My.Settings.Renk5 = ColorDialog2.Color
            My.Settings.Save()
            SecileneRenkVer()
        End If
    End Sub
End Class