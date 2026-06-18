# C# Asenkron Programlama — Sıfırdan İleriye Tam Rehber

> Bu makale, asenkron programlama hakkında **hiçbir bilgisi olmayan** birinin konuyu
> baştan sona kavraması için yazıldı. Her kavramı bir öncekinin üstüne kuruyoruz;
> her bölümde önce sezgisel bir anlatım, sonra `Examples/` klasöründeki **çalışan
> C# kodunun tam hali**, en sonda da "ne oldu?" yorumu var.
>
> Hızlı bir özet arıyorsan [`README.md`](../README.md) dosyasına bak. Burası ise
> derinlemesine, adım adım anlatımdır.

Projeyi çalıştırmak için:

```bash
cd c:\Users\USER\source\repos\async
dotnet run
```

Program açılınca bir **menü** çıkar; bu makaledeki her bölümün karşılığı olan
numarayı yazıp Enter'a basarak o örneği canlı çalıştırabilirsin.

---

## İçindekiler

1. [Asenkron programlama nedir, neden gerekli?](#1-asenkron-programlama-nedir-neden-gerekli)
2. [Thread (İş Parçacığı)](#2-thread-iş-parçacığı)
3. [ThreadPool (Thread Havuzu)](#3-threadpool-thread-havuzu)
4. [Task (Görev)](#4-task-görev)
5. [Task.Run — CPU işini arka plana atmak](#5-taskrun--cpu-işini-arka-plana-atmak)
6. [Closure (Kapanış) Sorunu — "Neden hep son i?"](#6-closure-kapanış-sorunu--neden-hep-son-i)
7. [async / await — "async yazınca asenkron olur mu?"](#7-async--await--async-yazınca-asenkron-olur-mu)
8. [Task.Delay vs Thread.Sleep](#8-taskdelay-vs-threadsleep)
9. [Task.WhenAll / Task.WhenAny](#9-taskwhenall--taskwhenany)
10. [En kritik ayrım: CPU-bound vs I/O-bound](#10-en-kritik-ayrım-cpu-bound-vs-io-bound)
11. [Sık yapılan yanlışlar](#11-sık-yapılan-yanlışlar)
12. [Özet ve altın kurallar](#12-özet-ve-altın-kurallar)

---

## 1. Asenkron programlama nedir, neden gerekli?

Bir program normalde kodu **yukarıdan aşağıya, sırayla** çalıştırır. Buna **senkron**
(eşzamanlı) çalışma denir: bir satır bitmeden diğerine geçilmez.

Peki bir satır **uzun sürerse**? Örneğin internetten 3 saniyelik bir dosya indirmek,
ya da büyük bir hesap yapmak... Senkron dünyada program o 3 saniye boyunca **donar**,
başka hiçbir şey yapamaz. Bir masaüstü uygulamasıysa pencere kilitlenir; bir web
sunucusuysa o sırada başka kullanıcılara cevap veremez.

**Asenkron** (eşzamansız) programlama tam da bunu çözer: uzun süren bir işi
*başlatırsın*, o iş arka planda sürerken **program başka işlerle ilgilenmeye devam
eder**, iş bitince kaldığın yerden devam edersin.

### Günlük hayattan benzetme: garson

Bir restoranda garsonsun (sen = bilgisayarın bir "thread"i, yani iş hattı):

- **Senkron garson:** Bir masanın yemeği pişerken mutfağın önünde **10 dakika
  kıpırdamadan bekler**. Bu sırada başka masaya bakamaz. Verimsiz.
- **Asenkron garson:** Siparişi mutfağa verir, **başka masalara hizmet etmeye
  gider**, yemek hazır olunca gelir alır. Aynı garson çok daha fazla iş yapar.

İşte asenkron programlamanın bütün amacı bu: **beklerken boş durmamak.**

Şimdi bunu C#'ta sağlayan yapıları en alttan (Thread) en üste (`async`/`await`)
doğru inşa edelim.

---

## 2. Thread (İş Parçacığı)

**Thread**, işlemcide birbirinden bağımsız çalışabilen bir "iş hattı"dır. Her programın
varsayılan olarak **tek bir thread'i** vardır (buna *ana thread* denir) ve kod bu hat
üzerinde akar. Yeni bir thread oluşturursan, kodun bir parçası **aynı anda**, ana
thread'den bağımsız çalışabilir.

Önemli nokta: Bir thread oluşturmak **pahalıdır**. İşletim sisteminden kaynak (yaklaşık
1 MB bellek) ister, oluşturulması ve yok edilmesi zaman alır. Bu yüzden binlerce küçük
iş için tek tek thread açmak **kötü** bir fikirdir — çözümü bir sonraki bölümde
(ThreadPool).

> 📄 Bu kodun çalışan tam hali: [`Examples/01_Thread.cs`](../Examples/01_Thread.cs) — *menüde 1*

```csharp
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
```

**Ne oldu?**
- `new Thread(...)` thread'i sadece **tanımlar**; `.Start()` ile gerçekten başlar.
- İşçi thread ile ana thread **aynı anda** koştuğu için ekranda mesajları **karışık**
  sırada görebilirsin — bu normaldir, paralel çalışmanın işaretidir.
- `.Join()`, "bu thread bitene kadar burada bekle" demektir. Olmasaydı ana thread
  işçiyi beklemeden menüye dönerdi.
- Her thread'in bir **kimliği (ID)** vardır; ana thread ile işçinin ID'leri farklıdır.

---

## 3. ThreadPool (Thread Havuzu)

Thread oluşturmak pahalı olduğu için .NET hazır bir **thread havuzu** tutar. Bir işin
olduğunda yeni thread açmak yerine, havuzdan hazır bir thread **ödünç alırsın**; işin
bitince thread havuza **geri döner** ve başka işler için yeniden kullanılır.

Faydası: thread oluşturma maliyetini ortadan kaldırır, çok sayıda kısa işi verimli
çalıştırır. Pratikte ThreadPool'u doğrudan elle pek kullanmazsın — `Task` ve `Task.Run`
zaten arka planda bu havuzu kullanır. Burada "altta ne var" görmen için elle kullanıyoruz.

> 📄 Çalışan tam hali: [`Examples/02_ThreadPool.cs`](../Examples/02_ThreadPool.cs) — *menüde 2*

```csharp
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
```

**Ne oldu?**
- `ThreadPool.QueueUserWorkItem(...)` bir işi havuza "kuyruğa atar"; .NET boş bir
  thread bulup orada çalıştırır.
- Çıktıda **aynı thread ID'sinin birden çok işte tekrar göründüğünü** görürsün —
  bu, thread'lerin yeniden kullanıldığını, yani havuzun amacının gerçekleştiğini gösterir.
- `Interlocked.Decrement` ve `TaskCompletionSource` burada sadece "tüm işler bitti mi?"
  sorusunu güvenli takip etmek için var; bu işi normalde `Task` ile çok daha kolay
  yapacağız (sonraki bölümler).

---

## 4. Task (Görev)

**Task**, "gelecekte tamamlanacak bir iş sözü/vaadi"dir (İngilizcede *promise* = söz).
Thread'den farkı seviyesidir:

- **Thread:** "Şu an ayrı bir hatta kod çalıştır" — *düşük seviye*, elle yönetilir.
- **Task:** "Bir iş var; bittiğinde sonucu/durumu bana ver" — *yüksek seviye soyutlama*.
  Task altta ThreadPool'u kullanır.

Task'in Thread'e göre güzel yanları:
- **Sonuç döndürebilir:** `Task<int>` gibi (bir sayı döndüren iş).
- **Hata yönetimi kolay:** hata (exception) Task'in içinde taşınır.
- **`await` ile beklenebilir,** zincirlenebilir, birleştirilebilir.

> 📄 Çalışan tam hali: [`Examples/03_Task.cs`](../Examples/03_Task.cs) — *menüde 3*

```csharp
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
```

**Ne oldu?**
- `Task<int>` = "ileride bir `int` üretecek iş". `Task` (tipsiz) = "ileride bitecek,
  ama değer döndürmeyen iş".
- `calculationTask.Status` ile görevin o anki durumuna bakabilirsin (örn.
  `WaitingForActivation`, `RanToCompletion`).
- `await calculationTask`, "bu iş bitene kadar bekle, sonra sonucunu ver" demektir —
  ve beklerken ana thread'i kilitlemez (bunu 7. bölümde göreceğiz).

---

## 5. Task.Run — CPU işini arka plana atmak

`Task.Run(...)`, "şu kod bloğunu ana thread'i meşgul etmeden, thread havuzundaki bir
thread'de çalıştır" demektir.

**Ne zaman kullanılır?** CPU-yoğun işler için: ağır hesaplama, büyük döngüler, görüntü
işleme... yani işlemciyi uzun süre meşgul eden işler. Amaç, ana thread'in (örn. arayüz)
donmaması, akıcı kalmasıdır.

**Ne zaman kullanılmaz?** Dosya/ağ/veritabanı gibi **I/O** işleri için. Bunlar zaten
beklerken thread harcamaz; doğrudan `await` ile kullanılır. Onları `Task.Run`'a sarmak
gereksiz yere thread harcar (bunu 10. bölümde netleştireceğiz).

> 📄 Çalışan tam hali: [`Examples/04_TaskRun.cs`](../Examples/04_TaskRun.cs) — *menüde 4*

```csharp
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
```

**Ne oldu?**
- Ağır hesap `Task.Run` ile **arka plan thread'ine** verildi; bu sırada ana thread boş
  durmadı, `for` döngüsünde başka işler yaptı.
- Çıktıda hesabın thread ID'si ile ana thread'in ID'sinin **farklı** olduğunu görürsün.
- Sonuca ihtiyaç duyduğumuz anda `await heavyCalculation` ile bekledik.

---

## 6. Closure (Kapanış) Sorunu — "Neden hep son i?"

Bu, asenkron koda yeni başlayanların en sık takıldığı tuzaktır. Soru şu:

> "`Task.Run` içinde bir `for` döngüsünde `Console.Write(i)` dersem, neden `0-1-2-3-4`
> değil de hep `i`'nin **son değerini** (örn. `5`) yazıyor?"

Cevap **iki sebebin birleşimi**dir:

1. **Değişkenin kendisi yakalanır, değeri değil.** `for` döngüsündeki `i` tek bir
   değişkendir; döngü boyunca **aynı kutu** (aynı bellek hücresi) kullanılır. Lambda
   `() => ...` bu kutunun *içindeki anlık sayıyı* değil, **kutunun kendisini** yakalar.
   Buna **closure (kapanış)** denir.
2. **Zamanlama.** `Task.Run` işleri arka plana atar ama **hemen** çalıştırmaz. Genelde
   `for` döngüsü çok hızlı biter; görevler asıl çalışmaya başladığında `i` çoktan son
   değerine (örn. `5`) ulaşmıştır. Hepsi aynı kutuya baktığı için hepsi `5` okur.

**Çözüm:** Her tur için **yeni** bir yerel değişkene `i`'nin o anki değerini kopyala.
Böylece her görev kendi ayrı kutusuna bakar.

> 📄 Çalışan tam hali: [`Examples/05_ClosureProblem.cs`](../Examples/05_ClosureProblem.cs) — *menüde 5*

```csharp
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
```

**Gerçek çıktı** (projeyi çalıştırıp menüde `5` seçince):

```
[YANLIŞ] for + Task.Run, doğrudan i kullanımı:
  yanlis -> i = 5
  yanlis -> i = 5
  yanlis -> i = 5
  yanlis -> i = 5
  yanlis -> i = 5
[DOĞRU 1] her tur i'yi yerel değişkene kopyala:
  dogru -> copy = 0
  dogru -> copy = 2
  dogru -> copy = 4
  dogru -> copy = 1
  dogru -> copy = 3
```

**Ne oldu?**
- Yanlış sürümde 5 görevin **hepsi** aynı `i` kutusuna baktı; döngü bitince `i = 5`
  olduğu için hepsi `5` yazdı.
- Doğru sürümde her tur `int copy = i;` ile **yeni bir kutu** oluştu; her görev kendi
  kutusuna baktı → `0,1,2,3,4`. (Sıralar karışık çünkü görevler **paralel** çalışıyor —
  bu beklenen bir durum.)
- `foreach` kullanırsan bu sorun **hiç olmaz**, çünkü `foreach` değişkeni her tur ayrı
  bir kutudur. Sorun özellikle `for` (tek paylaşılan `i`) ile ortaya çıkar.

---

## 7. async / await — "async yazınca asenkron olur mu?"

Sık sorulan soru: *"Bir metodun başına `async` yazınca onu asenkron mu yapıyoruz?"*

**Kısa cevap: HAYIR.** `async` tek başına sihir değildir.

- `async` anahtar kelimesi sadece derleyiciye şunu söyler: **"Bu metodun içinde `await`
  kullanacağım."** Yani bir izin/işarettir; kodu paralel veya asenkron **yapmaz**.
- Asıl işi **`await` + gerçek bir asenkron işlem** yapar. `await`, "bu iş bitene kadar
  bekle **ama** beklerken çağıran thread'i kilitleme, onu serbest bırak" demektir. İş
  bitince metot kaldığı yerden devam eder.
- Eğer `async` bir metodun içinde `await` ile beklenen **gerçek bir asenkron iş yoksa**,
  kod baştan sona **senkron** akar (üstelik derleyici uyarı verir). `async` yazmış olman
  onu hızlandırmaz.

Peki "gerçek asenkron iş" nedir? `Task.Delay`, `HttpClient` (ağ isteği), dosya
okuma/yazma, veritabanı sorguları... Bunlar **bekleme** sırasında thread harcamaz.

> 📄 Çalışan tam hali: [`Examples/06_AsyncAwait.cs`](../Examples/06_AsyncAwait.cs) — *menüde 6*

```csharp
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
```

**Ne oldu?**
- **A)** `FakeAsyncMethod` `async` ile işaretli ama içinde hiç `await` yok → tamamen
  **senkron** çalıştı (sadece birkaç ms işlemci hesabı). `async` yazmak onu asenkron
  yapmadı.
- **B)** `await Task.Delay(500)` öncesi ve sonrası **thread ID'sinin değiştiğini**
  görürsün (örn. `2` → `5`). Çünkü `await` sırasında thread serbest bırakıldı; işe
  devam ederken havuzdan başka bir thread atandı. Bu "beklerken thread harcamama"nın
  kanıtıdır.
- **C)** İki işi **sırayla** `await` edersen süreler **toplanır** (~800 ms). Aynı anda
  çalıştırmak istersen → bir sonraki bölüm: `WhenAll`.

---

## 8. Task.Delay vs Thread.Sleep

İkisi de "bir süre bekle" demek, ama **bekleme şekli** tamamen farklıdır:

| | `Thread.Sleep(1000)` | `await Task.Delay(1000)` |
|---|---|---|
| Tip | Senkron (bloklar) | Asenkron (bloklamaz) |
| Thread'e ne olur? | Thread **meşgul** kalır, 1 sn boyunca boş boş bekler | Thread **serbest bırakılır**, başka işlere bakabilir |
| Döndürdüğü şey | `void` | `Task` (await edilebilir, iptal edilebilir) |
| İptal (CancellationToken) | Yok | Var: `Task.Delay(1000, token)` |

**Benzetme (yine garson):** Yemek 10 dk pişecek. `Thread.Sleep` → garson mutfağın
önünde 10 dk kıpırdamadan bekler, başka masaya bakamaz. `await Task.Delay` → garson
başka masalara hizmet etmeye gider, yemek hazır olunca döner.

**Neden önemli?** Thread havuzu **sınırlı** sayıda thread içerir. Bir web sunucusunda
içeride `Thread.Sleep(2000)` yazarsan o thread 2 sn kilitlenir; çok istek gelince
havuzdaki thread'ler tükenir ve sunucu donar. `await Task.Delay(2000)` thread'i
bıraktığı için aynı thread bu sırada başka istekleri işleyebilir.

**Hangisini ne zaman?**

- **`await Task.Delay`** — neredeyse her zaman: `async` bir metot içindeysen, UI/web
  ortamında, yeniden deneme (retry) aralarında, iptal edilebilir bekleme gerektiğinde.
- **`Thread.Sleep`** — nadiren: `async` olmayan tamamen senkron bir kodda, ya da
  bilinçli olarak bir arka plan thread'ini durdururken.

**Kritik tuzak:** `Task.Delay`'i **`await`'siz** kullanmak çoğu zaman hatadır:

```csharp
Task.Delay(1000);          // YANLIŞ: Task'i başlatır ama beklemez! Kod hiç beklemeden devam eder.
await Task.Delay(1000);    // DOĞRU: gerçekten 1 sn bekler, thread'i bloklamadan.
```

> Bunu canlı görmek için: [`Examples/06_AsyncAwait.cs`](../Examples/06_AsyncAwait.cs)
> içinde `Task.Delay`'in thread'i bırakışı (await öncesi/sonrası ID değişimi),
> [`Examples/01_Thread.cs`](../Examples/01_Thread.cs) içinde de `Thread.Sleep`'in
> thread'i meşgul tutuşu var.

---

## 9. Task.WhenAll / Task.WhenAny

Sık sorulan: *"`Task.WhenAll` ve diğer metotlar ne yapıyor?"*

- **`Task.Delay(ms)`** → belirtilen süre kadar **asenkron** bekler (`Thread.Sleep`'in
  thread bloklamayan hali).
- **`Task.WhenAll(...)`** → verdiğin **tüm** görevler bitene kadar bekler. Görevler
  **aynı anda (paralel)** ilerler. "Hepsi bitsin, sonra devam et" demektir.
- **`Task.WhenAny(...)`** → verdiğin görevlerden **ilk biteni** döndürür. "Hangisi önce
  biterse" demektir. Örn: zaman aşımı (timeout) ya da birkaç sunucudan en hızlı cevabı almak.

**Kilit fikir:** Görevleri **önce başlat** (await etme), **sonra** hepsini birden
`WhenAll` ile bekle. Böylece işler üst üste biner ve toplam süre kısalır.

> 📄 Çalışan tam hali: [`Examples/07_WhenAllWhenAny.cs`](../Examples/07_WhenAllWhenAny.cs) — *menüde 7*

```csharp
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
```

**Gerçek ölçüm** (menüde `7`):

```
1) SIRALI (her birini ayrı ayrı await):
   -> Toplam süre: 3012 ms (~3000, çünkü sırayla)
2) PARALEL (Task.WhenAll ile):
   -> Toplam süre: 1008 ms (~1000, çünkü üçü birlikte koştu)
3) Sonuç toplama: -> Sonuçlar: 4, 9, 16
4) Task.WhenAny: -> HIZLI sunucu önce cevap verdi, onu kullanırız.
```

**Ne oldu?**
- **Sıralı:** her `await` bir öncekini bekledi → 3 × 1000 ≈ **3000 ms**.
- **Paralel:** üç iş `await` edilmeden başlatıldı, sonra `WhenAll` ile birlikte beklendi →
  hepsi aynı anda koştuğu için **~1000 ms** (en uzun işin süresi kadar). İşte asenkronun
  gücü burada.
- `WhenAll`, `Task<int>[]` verince sonuçları **dizi** (`int[]`) olarak toplar.
- `WhenAny`, ilk biteni döndürür; hızlı sunucu (400 ms) yavaşı (1500 ms) geçti.

---

## 10. En kritik ayrım: CPU-bound vs I/O-bound

Bütün asenkron kararlarının özünde tek bir soru yatar: **iş, işlemciyi mi meşgul ediyor,
yoksa bir şeyin "bitmesini" mi bekliyor?**

| | **CPU-bound** | **I/O-bound** |
|---|---|---|
| Ne yapar? | İşlemciyi sürekli çalıştırır | Dışarıdan cevap bekler |
| Örnekler | Ağır hesap, döngü, görüntü/şifreleme işleme | Ağ isteği, dosya, veritabanı |
| Beklerken thread? | Thread **gerçekten** çalışır (gerekli) | Beklerken **hiçbir thread** gerekmez |
| Doğru araç | `Task.Run(() => ...)` ile arka plana at | Doğrudan `await` (ör. `await client.GetAsync(...)`) |
| Yanlış kullanım | — | I/O işini `Task.Run`'a sarmak → boşa thread harcar |

Kısa kural:

> **CPU işi → `Task.Run`. I/O işi → düz `await`.**

I/O işinde "beklemek" bir thread'i meşgul etmez; donanım/işletim sistemi işi yapar,
bittiğinde .NET seni haberdar eder. O yüzden bir HTTP isteğini `Task.Run` içine koymak
yanlıştır — beklerken zaten thread harcanmıyordu, sen `Task.Run` ile gereksiz bir thread
ödünç almış olursun.

---

## 11. Sık yapılan yanlışlar

Asenkron koda yeni başlayanların en çok düştüğü tuzaklar.

> 📄 Çalışan tam hali: [`Examples/08_CommonMistakes.cs`](../Examples/08_CommonMistakes.cs) — *menüde 8*

```csharp
namespace AsyncOgren.Examples;

// =====================================================================
//  8) SIK YAPILAN YANLIŞLAR (Bonus)
// ---------------------------------------------------------------------
//  Asenkron koda yeni başlayanların en çok düştüğü tuzaklar.
// =====================================================================

public static class CommonMistakes
{
    public static async Task RunAsync()
    {
        Console.WriteLine(">> SIK YAPILAN YANLIŞLAR");
        Console.WriteLine();

        // ------------------------------------------------------------
        //  1) .Result ve .Wait() -> bloklar, hatta DEADLOCK yapabilir
        // ------------------------------------------------------------
        Console.WriteLine("  1) .Result / .Wait() kullanımı:");
        Console.WriteLine("     - Bunlar 'await' yerine SENKRON bekleme yapar; çağıran thread'i KİLİTLER.");
        Console.WriteLine("     - Asenkronun tüm faydasını yok eder ve bazı ortamlarda (eski UI,");
        Console.WriteLine("       ASP.NET) DEADLOCK'a (program tamamen kilitlenir) yol açabilir.");
        Console.WriteLine("     - KURAL: 'async all the way' — bir kez async'e girdin mi yukarıya kadar");
        Console.WriteLine("       hep 'await' kullan, .Result/.Wait() yazma.");
        Console.WriteLine();

        // Doğrusu await'tir (burada güvenli ortamda gösterim):
        int correct = await ComputeValueAsync();
        Console.WriteLine($"     [DOĞRU]  await ile: {correct}");

        // Aşağısı KÖTÜ örnek (sadece göstermek için, normalde YAZMA):
        int bad = ComputeValueAsync().Result; // <-- thread'i bloklar; kaçın!
        Console.WriteLine($"     [KÖTÜ]   .Result ile: {bad}  (çalıştı ama thread'i kilitledi)");
        Console.WriteLine();

        // ------------------------------------------------------------
        //  2) 'async void' -> sadece olay (event) işleyicilerinde
        // ------------------------------------------------------------
        Console.WriteLine("  2) 'async void' kullanma:");
        Console.WriteLine("     - 'async void' bir metodu await EDEMEZSİN; bitişini takip edemezsin.");
        Console.WriteLine("     - İçinde hata olursa yakalanamaz ve programı çökertebilir.");
        Console.WriteLine("     - KURAL: async metotlar 'async Task' döndürsün ('async void' sadece");
        Console.WriteLine("       buton tıklama gibi event handler'larda zorunlu olduğunda).");
        Console.WriteLine();

        // ------------------------------------------------------------
        //  3) ConfigureAwait(false) (kısa not)
        // ------------------------------------------------------------
        Console.WriteLine("  3) ConfigureAwait(false) (ileri seviye not):");
        Console.WriteLine("     - Kütüphane (library) kodunda 'await x.ConfigureAwait(false)' yazmak,");
        Console.WriteLine("       'işe kaldığı thread bağlamına geri dönmek zorunda değilim' der;");
        Console.WriteLine("       performansı artırır ve deadlock riskini azaltır.");
        Console.WriteLine("     - Konsol/uygulama kodunda şimdilik takılma; ileride lazım olacak.");
    }

    private static async Task<int> ComputeValueAsync()
    {
        await Task.Delay(200);
        return 42;
    }
}
```

**Ne oldu / nelere dikkat?**
- **`.Result` ve `.Wait()`:** Bir Task'in sonucunu `await` yerine bunlarla almak,
  çağıran thread'i **kilitler** (senkron bekleme). Asenkronun bütün faydasını yok eder
  ve bazı ortamlarda (eski UI, klasik ASP.NET) **deadlock** (program tamamen kilitlenir)
  yapabilir. Kural: **"async all the way"** — bir kez `await` kullandın mı zincirin
  yukarısında da hep `await` kullan.
- **`async void`:** Böyle bir metodu `await` **edemezsin**, bitişini takip edemezsin ve
  içindeki hata yakalanamaz (programı çökertebilir). Kural: async metotlar `async Task`
  döndürsün; `async void` yalnızca buton tıklama gibi **event handler** zorunluluğunda.
- **`ConfigureAwait(false)`:** Kütüphane kodunda performansı artıran/deadlock riskini
  azaltan bir ileri-seviye ayar. Uygulama kodunda şimdilik takılma; ileride öğrenirsin.

---

## 12. Özet ve altın kurallar

**Soyutlama merdiveni** (en alttan en üste):

| Kavram | Nedir | Ne zaman |
|---|---|---|
| **Thread** | Bağımsız iş hattı, oluşturması pahalı | Çok özel, uzun ömürlü arka plan işleri |
| **ThreadPool** | Yeniden kullanılan hazır thread havuzu | Genelde elle değil, Task üzerinden |
| **Task** | "Gelecekte bitecek iş" soyutlaması | Asenkron işin temel birimi |
| **Task.Run** | İşi thread havuzunda çalıştır | **CPU-bound** ağır işler |
| **async/await** | Bloklamadan bekleme/devam etme | Her asenkron akışta |
| **Task.WhenAll/Any** | Çok işi birlikte/ilk biteni bekleme | Paralel işleri toplamak |

**Senin 3 sorunun — tek cümlelik cevaplar:**
1. **Hep son `i` yazılıyor?** Çünkü lambda `i` *değişkenini* (kutusunu) yakalar, değerini
   değil; `Task.Run` geç çalıştığında `i` son değerine ulaşmıştır. Çözüm: her tur
   `int copy = i;`.
2. **`async` yazınca asenkron olur mu?** Hayır; `async` sadece "içeride `await`
   kullanacağım" demektir. İşi `await` + gerçek asenkron API yapar.
3. **`Task.WhenAll` ne yapar?** Verilen tüm görevleri **paralel** bekler; toplam süreyi
   "toplam" değil "en uzun iş" kadar yapar. `WhenAny` ise ilk biteni verir.

**Altın kurallar:**
1. **I/O için `await`, CPU için `Task.Run`.**
2. **`async all the way`** — `.Result` / `.Wait()` yazma (bloklar, deadlock riski).
3. **`async void` yazma** (event handler hariç); `async Task` döndür.
4. Paralel istiyorsan görevleri **önce başlat, sonra `WhenAll` ile bekle**.
5. Beklemek için `Thread.Sleep` değil **`await Task.Delay`** kullan (async ortamda).

**Sıradaki adımlar (bu projeden sonra öğrenilecekler):**
- `CancellationToken` — uzun işleri **iptal etme**.
- `try/catch` ile asenkron **hata yönetimi**.
- `IAsyncEnumerable<T>` + `await foreach` — asenkron **akışlar** (stream).
- `SemaphoreSlim` — aynı anda çalışan iş sayısını **sınırlama**.

---

### İlgili dosyalar

| Konu | Kaynak kod | Menü |
|---|---|---|
| Thread | [`Examples/01_Thread.cs`](../Examples/01_Thread.cs) | 1 |
| ThreadPool | [`Examples/02_ThreadPool.cs`](../Examples/02_ThreadPool.cs) | 2 |
| Task | [`Examples/03_Task.cs`](../Examples/03_Task.cs) | 3 |
| Task.Run | [`Examples/04_TaskRun.cs`](../Examples/04_TaskRun.cs) | 4 |
| Closure sorunu | [`Examples/05_ClosureProblem.cs`](../Examples/05_ClosureProblem.cs) | 5 |
| async/await | [`Examples/06_AsyncAwait.cs`](../Examples/06_AsyncAwait.cs) | 6 |
| WhenAll/WhenAny | [`Examples/07_WhenAllWhenAny.cs`](../Examples/07_WhenAllWhenAny.cs) | 7 |
| Sık yapılan yanlışlar | [`Examples/08_CommonMistakes.cs`](../Examples/08_CommonMistakes.cs) | 8 |

Hızlı özet için: [`README.md`](../README.md). Çalıştırmak için: `dotnet run`.
