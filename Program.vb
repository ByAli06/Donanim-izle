Imports System.Threading

Module Program
    ' Uygulamanız için benzersiz bir isim (GUID kullanmak en güvenlisidir)
    Private Const MUTEX_ADI As String = "Global\MySystemMonitorApp_UniqueMutexID_B5A3C9E1"

    ' Mutex nesnesini tutacak değişken. (SHARED KELİMESİ KALDIRILDI)
    Private mutex As Mutex

    ' Uygulamanın giriş noktası
    <STAThread()>
    Sub Main()
        ' Try to acquire the mutex (Mutex'i almaya çalış)
        Dim ownsMutex As Boolean = False

        Try
            ' Kilit zaten alınmış mı kontrol et
            mutex = New Mutex(True, MUTEX_ADI, ownsMutex)

            If ownsMutex Then
                ' Kilit başarıyla alındı: Bu ilk örnektir.
                ' Uygulamayı başlat
                Application.EnableVisualStyles()
                Application.SetCompatibleTextRenderingDefault(False)
                Application.Run(New Form1()) ' Ana formunuzun adını kullanın (Form1)

                ' Uygulama kapanırken Mutex'i serbest bırak
                mutex.ReleaseMutex()
            Else
                ' Kilit zaten alınmış: Başka bir örnek zaten çalışıyor.
                ' Hiçbir şey yapma (ya da kullanıcıya bir mesaj göster)
                MessageBox.Show("Donanın izle örneği zaten çalışıyor.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Information)
            End If

        Catch ex As Exception
            MessageBox.Show("Uygulama başlatma hatası: " & ex.Message)
        Finally
            ' Mutex nesnesi mevcutsa temizle
            If mutex IsNot Nothing Then
                mutex.Close()
            End If
        End Try

    End Sub

End Module