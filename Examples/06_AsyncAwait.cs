using System.Diagnostics;

namespace AsyncOgren.Examples;

// =====================================================================
//  6) ASYNC / AWAIT  --  "async yazınca asenkron olur mu?"
// ---------------------------------------------------------------------
//  Soru: "Bir metodun başına 'async' yazınca onu asenkron mu yapıyoruz?"
//
//  KISA CEVAP: HAYIR. 'async' tek başına sihir değildir.
//
//  - 'async' anahtar kelimesi sadece derleyiciye şunu söyler:
//      "Bu metodun İÇİNDE 'await' kullanacağım."
//    Yani 'async' bir İZİN/işarettir; kodu paralel veya asenkron YAPMAZ.
//
//  - Asıl işi 'await' + GERÇEK asenkron bir işlem yapar.
//    'await', "bu iş bitene kadar bekle AMA beklerken çağıran thread'i
//    KİLİTLEME, onu serbest bırak" demektir. İş bitince metot kaldığı
//    yerden devam eder.
//
//  - Eğer 'async' bir metodun içinde 'await' ile beklenen gerçek bir
//    asenkron iş yoksa, kod baştan sona SENKRON akar (sadece derleyici
//    uyarı verir). async kelimesini eklemiş olman onu hızlandırmaz.
//
//  GERÇEK asenkron işler nelerdir?
//    Task.Delay, HttpClient (ağ isteği), dosya okuma/yazma, veritabanı...
//    Bunlar "bekleme" sırasında thread harcamaz (I/O-bound).
// =====================================================================

public static class AsyncAwaitExample
{
    public static async Task RunAsync()
    {
        Console.WriteLine(">> ASYNC / AWAIT ÖRNEĞİ");
        Console.WriteLine();

        // ------------------------------------------------------------
        //  ÖRNEK A: 'async' var ama içeride GERÇEK asenkron iş yok
        //           -> aslında SENKRON çalışır.
        // ------------------------------------------------------------
        Console.WriteLine("  A) 'async' var ama await'lenen gerçek bir iş yok -> senkron akar:");
        var sw = Stopwatch.StartNew();
        await FakeAsyncMethod(); // 'async' yazılı ama içi senkron
        Console.WriteLine($"     Bitti. Süre: {sw.ElapsedMilliseconds} ms (kod boyunca beklemedik, sadece işlemci çalıştı)");
        Console.WriteLine();

        // ------------------------------------------------------------
        //  ÖRNEK B: await ile GERÇEK asenkron iş (Task.Delay)
        //           Beklerken thread serbest kalır.
        // ------------------------------------------------------------
        Console.WriteLine("  B) await Task.Delay ile gerçek asenkron bekleme:");
        Console.WriteLine($"     await ÖNCESİ thread ID: {Environment.CurrentManagedThreadId}");

        await Task.Delay(500); // 500 ms "bekle"; ama bu sırada thread'i bloklamaz!

        Console.WriteLine($"     await SONRASI thread ID: {Environment.CurrentManagedThreadId}");
        Console.WriteLine("     (Bekleme boyunca hiçbir thread 'meşgul beklemedi' — verimli.)");
        Console.WriteLine();

        // ------------------------------------------------------------
        //  ÖRNEK C: İki işi SIRAYLA await etmek vs aynı anda başlatmak
        // ------------------------------------------------------------
        Console.WriteLine("  C) İki işi sırayla await edersen, süreler TOPLANIR:");
        sw.Restart();
        await DoWork("X", 400); // önce bunu bekle
        await DoWork("Y", 400); // sonra bunu bekle
        Console.WriteLine($"     Toplam süre ~800 ms oldu: {sw.ElapsedMilliseconds} ms");
        Console.WriteLine("     (İkisini AYNI ANDA çalıştırmak istersek -> bir sonraki örnek: WhenAll)");
    }

    // 'async' yazılı ama içinde await yok. Derleyici uyarır; kod senkron akar.
    // (Uyarıyı bilerek susturuyoruz ki örnek derlensin.)
#pragma warning disable CS1998 // async metot await içermiyor
    private static async Task FakeAsyncMethod()
    {
        // Burada hiç 'await' yok -> bu metot tamamen senkron çalışır.
        long sum = 0;
        for (int i = 0; i < 1_000_000; i++)
            sum += i;
        Console.WriteLine($"     (içeride sadece senkron hesap yaptık, toplam={sum})");
    }
#pragma warning restore CS1998

    // GERÇEK asenkron bir iş örneği: bir süre "bekler" gibi yapar.
    private static async Task DoWork(string name, int ms)
    {
        Console.WriteLine($"     {name} başladı");
        await Task.Delay(ms); // gerçek asenkron bekleme
        Console.WriteLine($"     {name} bitti");
    }
}
