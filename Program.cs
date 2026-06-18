using System.Text;
using AsyncOgren.Examples;

// =====================================================================
//  ASENKRON PROGRAMLAMA ÖĞRENME PROJESİ
// ---------------------------------------------------------------------
//  Bu program bir MENÜ gösterir. Numara yazıp Enter'a basarak istediğin
//  konunun örneğini tek tek çalıştırabilirsin. Her konu "Examples"
//  klasöründe ayrı bir dosyada ve bol Türkçe yorumla yazılmıştır.
//
//  Çalıştırmak için:  dotnet run
// =====================================================================

// Konsolda Türkçe karakterler (ç, ş, ı, ğ...) bozulmasın diye UTF-8.
Console.OutputEncoding = Encoding.UTF8;

while (true)
{
    Console.WriteLine();
    Console.WriteLine("==================================================");
    Console.WriteLine("   C# ASENKRON PROGRAMLAMA - ÖRNEKLER");
    Console.WriteLine("==================================================");
    Console.WriteLine("  1) Thread          - Elle iş parçacığı oluşturma");
    Console.WriteLine("  2) ThreadPool      - Hazır thread havuzu");
    Console.WriteLine("  3) Task            - Task nedir?");
    Console.WriteLine("  4) Task.Run        - CPU işini arka plana atma");
    Console.WriteLine("  5) Closure sorunu  - Neden hep son 'i' yazılıyor?");
    Console.WriteLine("  6) async / await   - 'async' yazınca asenkron olur mu?");
    Console.WriteLine("  7) WhenAll/WhenAny - Birden çok işi birlikte bekleme");
    Console.WriteLine("  8) Yanlış kullanım - .Result, .Wait(), async void");
    Console.WriteLine("  0) Çıkış");
    Console.WriteLine("==================================================");
    Console.Write("Seçimin: ");

    string? choice = Console.ReadLine();
    Console.WriteLine();

    // Her örnek "RunAsync" adlı asenkron bir metot içerir.
    // Biz de onu 'await' ile çağırıp bitmesini bekliyoruz.
    switch (choice?.Trim())
    {
        case "1": await ThreadExample.RunAsync(); break;
        case "2": await ThreadPoolExample.RunAsync(); break;
        case "3": await TaskExample.RunAsync(); break;
        case "4": await TaskRunExample.RunAsync(); break;
        case "5": await ClosureProblem.RunAsync(); break;
        case "6": await AsyncAwaitExample.RunAsync(); break;
        case "7": await WhenAllWhenAny.RunAsync(); break;
        case "8": await CommonMistakes.RunAsync(); break;
        case "0":
            Console.WriteLine("Görüşürüz! 👋");
            return;
        default:
            Console.WriteLine("Geçersiz seçim. Lütfen menüdeki bir numarayı yaz.");
            break;
    }

    Console.WriteLine();
    Console.WriteLine("--- Menüye dönmek için Enter'a bas ---");
    Console.ReadLine();
}
