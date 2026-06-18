namespace AsyncOgren.Examples;

// =====================================================================
//  5) CLOSURE (KAPANIŞ) SORUNU  --  SENİN ASIL SORUN!
// ---------------------------------------------------------------------
//  Soru: "Task.Run içinde for döngüsünde Console.Write(i) dersem neden
//         0-1-2 değil de hep i'nin SON değerini yazıyor?"
//
//  CEVAP (iki sebep bir arada):
//
//  1) DEĞİŞKENİN KENDİSİ YAKALANIR, DEĞERİ DEĞİL.
//     'for' döngüsündeki 'i' değişkeni TEK bir değişkendir; döngü
//     boyunca aynı kutu (aynı bellek hücresi) kullanılır. Lambda
//     ( () => ... ) bu kutunun İÇİNDEKİ ANLIK SAYIYI değil, KUTUNUN
//     KENDİSİNİ yakalar. Buna "closure" (kapanış) denir.
//
//  2) ZAMANLAMA.
//     Task.Run işleri arka plana atar ama HEMEN çalışmazlar. Genelde
//     'for' döngüsü çok hızlı biter; görevler asıl çalışmaya başladığında
//     'i' çoktan son değerine (örn. 5'e) ulaşmıştır. Hepsi aynı kutuya
//     baktığı için hepsi 5 okur.
//
//  ÇÖZÜM: Her tur için YENİ bir yerel değişkene 'i'nin o anki DEĞERİNİ
//         kopyala. Böylece her görev kendi ayrı kutusuna bakar.
// =====================================================================

public static class ClosureProblem
{
    public static async Task RunAsync()
    {
        Console.WriteLine(">> CLOSURE (KAPANIŞ) SORUNU");
        Console.WriteLine();

        // ---------------------------------------------------------
        //  YANLIŞ: 'i' doğrudan kullanılıyor (paylaşılan tek kutu)
        // ---------------------------------------------------------
        Console.WriteLine("  [YANLIŞ] for + Task.Run, doğrudan i kullanımı:");
        var wrongTasks = new List<Task>();
        for (int i = 0; i < 5; i++)
        {
            // Bu lambda 'i' KUTUSUNU yakalar. Görev çalıştığında döngü
            // bitmiş ve i = 5 olmuştur -> büyük ihtimalle hep 5 yazar.
            wrongTasks.Add(Task.Run(() =>
            {
                Console.WriteLine($"    yanlis -> i = {i}");
            }));
        }
        await Task.WhenAll(wrongTasks);
        Console.WriteLine("    (Genelde hepsi '5' çıkar; çünkü hepsi aynı i kutusuna baktı.)");
        Console.WriteLine();

        // ---------------------------------------------------------
        //  DOĞRU 1: Her tur için yerel kopya al
        // ---------------------------------------------------------
        Console.WriteLine("  [DOĞRU 1] her tur i'yi yerel değişkene kopyala:");
        var correctTasks = new List<Task>();
        for (int i = 0; i < 5; i++)
        {
            int copy = i; // <-- HER TURDA YENİ bir kutu! i'nin o anki değeri buraya yazılır.
            correctTasks.Add(Task.Run(() =>
            {
                // Artık her görev kendi 'copy' kutusuna bakıyor.
                Console.WriteLine($"    dogru -> copy = {copy}");
            }));
        }
        await Task.WhenAll(correctTasks);
        Console.WriteLine("    (0,1,2,3,4 çıkar — sıraları karışık olabilir, çünkü paralel çalışıyorlar.)");
        Console.WriteLine();

        // ---------------------------------------------------------
        //  DOĞRU 2: foreach kullanırsan sorun OLMAZ
        // ---------------------------------------------------------
        //  Bilgi: C#'ta 'foreach' değişkeni HER TUR YENİDEN oluşturulur,
        //  yani aslında her tur ayrı bir kutudur. Bu yüzden foreach'te
        //  bu sorun yaşanmaz. Sorun özellikle 'for' (tek paylaşılan i)
        //  ile ortaya çıkar.
        Console.WriteLine("  [DOĞRU 2] foreach ile (foreach'te her eleman ayrı kutudur):");
        var foreachTasks = new List<Task>();
        foreach (int number in Enumerable.Range(0, 5))
        {
            foreachTasks.Add(Task.Run(() =>
            {
                Console.WriteLine($"    foreach -> number = {number}");
            }));
        }
        await Task.WhenAll(foreachTasks);
        Console.WriteLine();

        // ---------------------------------------------------------
        //  DOĞRU 3: Sadece paralel hesap istiyorsan Parallel.For
        // ---------------------------------------------------------
        Console.WriteLine("  [DOĞRU 3] Parallel.For (her tur kendi 'i'sini parametre olarak alır):");
        Parallel.For(0, 5, i =>
        {
            // Burada 'i' lambda PARAMETRESİDİR; her çağrı kendi değerini
            // alır, paylaşılan tek kutu yoktur. O yüzden closure sorunu yok.
            Console.WriteLine($"    parallel -> i = {i}");
        });
    }
}
