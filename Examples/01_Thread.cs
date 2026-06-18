namespace AsyncOgren.Examples;

// =====================================================================
//  1) THREAD (İş Parçacığı)
// ---------------------------------------------------------------------
//  Thread = işlemcide birbirinden bağımsız çalışabilen bir "iş hattı".
//  Programın varsayılan olarak TEK bir thread'i vardır (ana thread).
//  Yeni bir Thread oluşturursan, kodun bir parçası AYNI ANDA, ana
//  thread'den bağımsız çalışabilir.
//
//  ÖNEMLİ: Bir Thread oluşturmak PAHALIDIR. İşletim sisteminden kaynak
//  (yaklaşık 1 MB bellek) ister ve oluşturması/yok etmesi zaman alır.
//  Bu yüzden binlerce iş için tek tek Thread açmak KÖTÜ bir fikirdir.
//  (Onun çözümü bir sonraki örnek: ThreadPool.)
// =====================================================================

public static class ThreadExample
{
    public static Task RunAsync()
    {
        Console.WriteLine(">> THREAD ÖRNEĞİ");
        Console.WriteLine($"Ana thread ID: {Environment.CurrentManagedThreadId}");
        Console.WriteLine();

        // Yeni bir thread oluşturuyoruz. İçine çalıştırmasını istediğimiz
        // kodu (bir metot/lambda) veriyoruz. DİKKAT: 'new Thread(...)'
        // demek thread'i HEMEN başlatmaz; sadece tanımlar.
        Thread workerThread = new Thread(() =>
        {
            // Bu kod, ana thread'den AYRI bir thread'de çalışır.
            Console.WriteLine($"  [İşçi thread] çalışmaya başladı. ID: {Environment.CurrentManagedThreadId}");
            for (int i = 0; i < 3; i++)
            {
                Thread.Sleep(300); // 300 ms uyu (bu thread'i meşgul tutar)
                Console.WriteLine($"  [İşçi thread] adım {i}");
            }
            Console.WriteLine("  [İşçi thread] işini bitirdi.");
        });

        // .Start() çağırınca thread GERÇEKTEN başlar ve yukarıdaki lambda
        // ayrı bir hatta çalışmaya başlar.
        workerThread.Start();

        // Bu satır ANA thread'de çalışır. İşçi thread ayrı çalıştığı için
        // bu mesaj, işçinin mesajlarıyla karışık görünebilir.
        Console.WriteLine("  [Ana thread] işçiyi başlattım, ben de devam ediyorum...");

        // .Join() = "bu thread bitene kadar BURADA bekle".
        // Bunu yazmazsak ana thread işçiyi beklemeden menüye dönerdi.
        workerThread.Join();

        Console.WriteLine("  [Ana thread] işçi bitti, kontrol bana döndü.");

        // Bu örnek aslında senkron çalışıyor (Join ile bekliyoruz),
        // o yüzden bekleyecek async iş yok. Tamamlanmış bir Task döndürüyoruz.
        return Task.CompletedTask;
    }
}
