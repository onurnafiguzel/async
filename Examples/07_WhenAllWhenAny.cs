using System.Diagnostics;

namespace AsyncOgren.Examples;

// =====================================================================
//  7) Task.WhenAll / Task.WhenAny / Task.Delay
// ---------------------------------------------------------------------
//  Soru: "Task.WhenAll ve diğer metotlar ne yapıyor?"
//
//  Task.Delay(ms)      -> Belirtilen süre kadar ASENKRON bekler
//                         (Thread.Sleep'in thread bloklamayan hali).
//
//  Task.WhenAll(...)   -> Verdiğin TÜM görevler bitene kadar bekler.
//                         Görevler AYNI ANDA (paralel) ilerler.
//                         "Hepsi bitsin, sonra devam et" demektir.
//
//  Task.WhenAny(...)   -> Verdiğin görevlerden İLK biteni döndürür.
//                         "Hangisi önce biterse" demektir. Örn: timeout,
//                         ya da birkaç sunucudan en hızlı cevap vereni almak.
//
//  KİLİT FİKİR: Görevleri ÖNCE başlat (await etme), sonra hepsini birden
//  WhenAll ile bekle. Böylece işler üst üste biner ve toplam süre kısalır.
// =====================================================================

public static class WhenAllWhenAny
{
    public static async Task RunAsync()
    {
        Console.WriteLine(">> Task.WhenAll / WhenAny ÖRNEĞİ");
        Console.WriteLine();

        // ------------------------------------------------------------
        //  SIRALI: her işi tek tek await et -> süreler TOPLANIR
        // ------------------------------------------------------------
        Console.WriteLine("  1) SIRALI (her birini ayrı ayrı await):");
        var sw = Stopwatch.StartNew();
        await SimulateDownload("Dosya-A", 1000);
        await SimulateDownload("Dosya-B", 1000);
        await SimulateDownload("Dosya-C", 1000);
        Console.WriteLine($"     -> Toplam süre: {sw.ElapsedMilliseconds} ms (~3000, çünkü sırayla)");
        Console.WriteLine();

        // ------------------------------------------------------------
        //  PARALEL: hepsini başlat, sonra WhenAll ile birlikte bekle
        // ------------------------------------------------------------
        Console.WriteLine("  2) PARALEL (Task.WhenAll ile):");
        sw.Restart();

        // DİKKAT: burada await YOK -> üç iş de HEMEN başlar ve aynı anda ilerler.
        Task a = SimulateDownload("Dosya-A", 1000);
        Task b = SimulateDownload("Dosya-B", 1000);
        Task c = SimulateDownload("Dosya-C", 1000);

        // Şimdi üçünün de bitmesini tek seferde bekle.
        await Task.WhenAll(a, b, c);
        Console.WriteLine($"     -> Toplam süre: {sw.ElapsedMilliseconds} ms (~1000, çünkü üçü birlikte koştu)");
        Console.WriteLine();

        // ------------------------------------------------------------
        //  WhenAll sonuç döndüren görevlerle: Task<T>[] -> T[]
        // ------------------------------------------------------------
        Console.WriteLine("  3) Sonuç toplama (Task<int> + WhenAll -> int[]):");
        Task<int>[] calculations =
        [
            SquareAsync(2),
            SquareAsync(3),
            SquareAsync(4),
        ];
        int[] results = await Task.WhenAll(calculations); // tüm sonuçları dizi olarak verir
        Console.WriteLine($"     -> Sonuçlar: {string.Join(", ", results)}");
        Console.WriteLine();

        // ------------------------------------------------------------
        //  WhenAny: ilk biteni al (örnek: timeout / en hızlı cevap)
        // ------------------------------------------------------------
        Console.WriteLine("  4) Task.WhenAny (ilk biten kazanır):");
        Task fast = SimulateDownload("HIZLI-sunucu", 400);
        Task slow = SimulateDownload("YAVAS-sunucu", 1500);

        Task firstFinished = await Task.WhenAny(fast, slow); // ilk biteni döndürür
        Console.WriteLine(firstFinished == fast
            ? "     -> HIZLI sunucu önce cevap verdi, onu kullanırız."
            : "     -> YAVAS sunucu önce bitti (beklenmedik).");
    }

    // Bir indirme/ağ isteğini taklit eder (I/O-bound iş gibi davranır).
    private static async Task SimulateDownload(string name, int ms)
    {
        Console.WriteLine($"     {name} başladı...");
        await Task.Delay(ms);
        Console.WriteLine($"     {name} bitti ({ms} ms)");
    }

    private static async Task<int> SquareAsync(int x)
    {
        await Task.Delay(300);   // biraz gecikme
        return x * x;            // x'in karesini döndür
    }
}
