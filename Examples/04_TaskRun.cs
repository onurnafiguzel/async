namespace AsyncOgren.Examples;

// =====================================================================
//  4) TASK.RUN  (CPU işini arka plana atma)
// ---------------------------------------------------------------------
//  Task.Run(...) = "şu kod bloğunu ana thread'i meşgul etmeden, thread
//  havuzundaki bir thread'de çalıştır".
//
//  NE ZAMAN KULLANILIR?
//   - CPU-YOĞUN işler için: ağır hesaplama, döngüler, görüntü işleme...
//     Yani işlemciyi uzun süre meşgul eden işler.
//   - Amaç: ana thread (örn. arayüz / UI) donmasın, akıcı kalsın.
//
//  NE ZAMAN KULLANILMAZ?
//   - I/O işleri için (dosya okuma, ağ isteği, veritabanı): bunlar zaten
//     beklerken thread harcamaz; doğrudan 'await' kullanılır. Onları
//     Task.Run'a sarmak gereksiz thread harcar. (Bkz. 6. örnek.)
// =====================================================================

public static class TaskRunExample
{
    public static async Task RunAsync()
    {
        Console.WriteLine(">> TASK.RUN ÖRNEĞİ");
        Console.WriteLine($"  Ana thread ID: {Environment.CurrentManagedThreadId}");
        Console.WriteLine();

        Console.WriteLine("  Ağır bir hesabı arka plana atıyorum, ana thread serbest...");

        // Ağır (CPU-bound) bir iş düşün: 0'dan 50 milyona kadar topla.
        // Bunu doğrudan burada yapsak, ana thread bu süre boyunca donardı.
        // Task.Run ile havuz thread'ine veriyoruz.
        Task<long> heavyCalculation = Task.Run(() =>
        {
            Console.WriteLine($"    [Arka plan] hesap thread ID {Environment.CurrentManagedThreadId} üzerinde başladı");
            long sum = 0;
            for (int i = 0; i < 50_000_000; i++)
                sum += i;
            return sum;
        });

        // Hesap arka planda dönerken, ana thread BAŞKA işler yapabilir:
        for (int i = 0; i < 3; i++)
        {
            Console.WriteLine($"  [Ana thread] bu arada başka iş yapıyorum... ({i})");
            await Task.Delay(100); // ana thread'i bloklamadan kısa bekleme
        }

        // Şimdi hesabın sonucuna ihtiyacımız var; bitmesini bekleyelim.
        long result = await heavyCalculation;
        Console.WriteLine();
        Console.WriteLine($"  Arka plan hesabı bitti. Sonuç = {result}");
    }
}
