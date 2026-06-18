namespace AsyncOgren.Examples;

// =====================================================================
//  2) THREADPOOL (Thread Havuzu)
// ---------------------------------------------------------------------
//  Thread oluşturmak pahalı olduğu için .NET hazır bir "thread havuzu"
//  tutar. Bir işin olsun: yeni thread açmak yerine havuzdan hazır bir
//  thread ÖDÜNÇ alırsın, işin bitince thread havuza GERİ döner ve başka
//  işler için yeniden kullanılır.
//
//  Faydası: thread oluşturma maliyetini ortadan kaldırır, çok sayıda
//  kısa işi verimli çalıştırır.
//
//  NOT: Pratikte ThreadPool'u doğrudan elle kullanmazsın. 'Task' ve
//  'Task.Run' zaten arka planda bu havuzu kullanır (sonraki örnekler).
//  Burada sadece "altta ne var" görmen için elle kullanıyoruz.
// =====================================================================

public static class ThreadPoolExample
{
    public static async Task RunAsync()
    {
        Console.WriteLine(">> THREADPOOL ÖRNEĞİ");
        Console.WriteLine($"Ana thread ID: {Environment.CurrentManagedThreadId}");
        Console.WriteLine();

        // İşlerin bittiğini anlamak için basit bir sayaç kullanıyoruz.
        // (Gerçek hayatta bunu Task ile çok daha kolay yaparız.)
        int remainingJobs = 5;
        var doneSignal = new TaskCompletionSource();

        for (int i = 0; i < 5; i++)
        {
            int jobNo = i; // (closure! 5. örnekte bunu detaylıca anlatacağız)

            // Havuza bir iş "kuyruğa atıyoruz". .NET, havuzdaki boş bir
            // thread'i bulup bu kodu orada çalıştıracak.
            ThreadPool.QueueUserWorkItem(_ =>
            {
                Console.WriteLine($"  İş #{jobNo} -> thread ID {Environment.CurrentManagedThreadId} üzerinde çalışıyor");
                Thread.Sleep(200); // iş yapıyormuş gibi yapalım

                // Bu iş bitti; kalan iş sayısını güvenli şekilde azalt.
                if (Interlocked.Decrement(ref remainingJobs) == 0)
                    doneSignal.SetResult(); // hepsi bitti -> sinyali ver
            });
        }

        Console.WriteLine("  Tüm işler havuza atıldı. Bitmelerini bekliyorum...");
        Console.WriteLine();

        // Tüm işlerin bitmesini bekle. Dikkat: aynı thread ID'sinin birden
        // çok işte tekrar göründüğünü görebilirsin -> thread'ler yeniden
        // kullanılıyor demektir. İşte havuzun amacı budur.
        await doneSignal.Task;

        Console.WriteLine();
        Console.WriteLine("  Tüm işler bitti.");
    }
}
