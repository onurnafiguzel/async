namespace AsyncOgren.Examples;

// =====================================================================
//  3) TASK (Görev)
// ---------------------------------------------------------------------
//  Task = "gelecekte tamamlanacak bir iş sözü/vaadi".
//  İngilizcede buna "promise" (söz) denir.
//
//  Thread ile farkı:
//   - Thread:  "ŞU AN ayrı bir hatta kod çalıştır" (düşük seviye).
//   - Task:    "BİR İŞ var; bittiğinde sonucu/durumu bana ver"
//              (yüksek seviye soyutlama). Task altta ThreadPool'u kullanır.
//
//  Task'in Thread'e göre güzel yanları:
//   - Sonuç döndürebilir:  Task<int> gibi.
//   - Hata yönetimi kolay:  hata (exception) Task içinde taşınır.
//   - 'await' ile beklenebilir, zincirlenebilir, birleştirilebilir.
// =====================================================================

public static class TaskExample
{
    public static async Task RunAsync()
    {
        Console.WriteLine(">> TASK ÖRNEĞİ");
        Console.WriteLine();

        // ---- Sonuç döndüren bir Task: Task<int> ----
        // Task.Run, içindeki kodu thread havuzunda çalıştırır ve sonucunu
        // bir Task<int> olarak temsil eder. Henüz beklemedik!
        Task<int> calculationTask = Task.Run(() =>
        {
            Console.WriteLine($"  Hesap thread ID {Environment.CurrentManagedThreadId} üzerinde yapılıyor...");
            int sum = 0;
            for (int i = 1; i <= 100; i++)
                sum += i;
            return sum; // bu değer Task<int>'in "sonucu" olur
        });

        // Görevin o anki durumuna bakabiliriz (henüz bitmemiş olabilir).
        Console.WriteLine($"  Görev oluşturuldu. Şu anki durum: {calculationTask.Status}");

        // 'await' = "bu Task bitene kadar bekle, sonra sonucunu bana ver".
        // Beklerken ana thread'i KİTLEMEZ (bunu 6. örnekte anlatacağız).
        int result = await calculationTask;

        Console.WriteLine($"  Görev bitti. Durum: {calculationTask.Status}");
        Console.WriteLine($"  1'den 100'e kadar toplam = {result}");
        Console.WriteLine();

        // ---- Sonuç döndürmeyen bir Task (sadece "iş") ----
        Task simpleTask = Task.Run(() =>
        {
            Thread.Sleep(200);
            Console.WriteLine("  Basit görev tamamlandı (bir şey döndürmedi).");
        });

        await simpleTask; // sadece bitmesini bekliyoruz
        Console.WriteLine("  Tüm görevler tamam.");
    }
}
