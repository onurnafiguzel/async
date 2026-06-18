# C# Asenkron Programlama — Sıfırdan Öğrenme Projesi

Bu proje, asenkron programlamayı hiç bilmeyen biri için hazırlanmış,
**çalıştırılabilir** ve **bol Türkçe yorumlu** örneklerden oluşur.

## Nasıl çalıştırılır?

```bash
cd c:\Users\USER\source\repos\async
dotnet run
```

Program açılınca bir **menü** görürsün. İlgili numarayı yazıp Enter'a basarak
o konunun örneğini çalıştırırsın. Her örneğin kaynak kodu `Ornekler/` klasöründe,
satır satır açıklamalı olarak durur — kodu okuyarak öğrenmen tasarımın amacı.

| No | Dosya | Konu |
|----|-------|------|
| 1 | `Examples/01_Thread.cs` | Thread — elle iş parçacığı |
| 2 | `Examples/02_ThreadPool.cs` | ThreadPool — hazır thread havuzu |
| 3 | `Examples/03_Task.cs` | Task — "gelecekte bitecek iş sözü" |
| 4 | `Examples/04_TaskRun.cs` | Task.Run — CPU işini arka plana atma |
| 5 | `Examples/05_ClosureProblem.cs` | **Neden hep son `i` yazılıyor?** |
| 6 | `Examples/06_AsyncAwait.cs` | **`async` yazınca asenkron olur mu?** |
| 7 | `Examples/07_WhenAllWhenAny.cs` | **WhenAll / WhenAny ne işe yarar?** |
| 8 | `Examples/08_CommonMistakes.cs` | Sık yapılan hatalar (.Result, async void) |

---

## Temel kavramlar

### Eşzamanlı (senkron) vs Asenkron

- **Senkron:** İşler sırayla yapılır. Bir iş bitmeden sıradakine geçilmez.
  Uzun bir iş (ör. dosya indirme) sürerken program **donar/bekler**.
- **Asenkron:** Uzun süren bir işi başlatıp, o beklerken **başka işlerle**
  ilgilenebilirsin. İş bitince kaldığın yerden devam edersin. Program
  **akıcı/donmadan** çalışır.

### Thread → ThreadPool → Task (soyutlama merdiveni)

| Kavram | Nedir | Seviye |
|--------|-------|--------|
| **Thread** | İşlemcide bağımsız çalışan iş hattı. Oluşturması **pahalı** (~1 MB, kurulum maliyeti). | Düşük seviye |
| **ThreadPool** | Yeniden kullanılan **hazır thread havuzu**. İş gelince havuzdan ödünç alır, bitince geri verir. | Orta seviye |
| **Task** | Bir işin **sonucunu/durumunu/hatasını** temsil eden üst seviye nesne. Altta ThreadPool'u kullanır. `await` edilebilir. | Yüksek seviye |

> Pratikte günlük hayatta neredeyse hep **Task + async/await** kullanırsın.
> Thread ve ThreadPool'u "altta ne olduğunu anlamak" için bilmen yeter.

### CPU-bound mu, I/O-bound mu? (En kritik ayrım)

Hangi aracı seçeceğini bu belirler:

- **CPU-bound** (işlemciyi sürekli meşgul eden: ağır hesap, döngü, görüntü işleme)
  → `Task.Run(() => ...)` ile arka plan thread'ine at. Burada **gerçekten bir thread**
  çalışması gerekir.
- **I/O-bound** (ağ isteği, dosya, veritabanı — çoğunlukla "cevap bekleme")
  → Doğrudan `await` kullan (ör. `await httpClient.GetAsync(...)`).
  Bekleme sırasında **hiçbir thread meşgul olmaz**; bunu `Task.Run`'a sarmak
  gereksiz thread harcar.

---

## Senin 3 sorunun — kısa cevaplar

### 1) `Task.Run` içinde `for` döngüsünde neden hep son `i` yazılıyor?

İki sebep birlikte:

1. **Değişkenin kendisi yakalanır, değeri değil.** `for` döngüsündeki `i`
   tek bir değişkendir (tek kutu). Lambda o kutunun içindeki anlık sayıyı
   değil, **kutunun kendisini** yakalar (buna *closure / kapanış* denir).
2. **Zamanlama.** `Task.Run` işleri hemen çalıştırmaz; `for` döngüsü çok hızlı
   biter. Görevler asıl çalışmaya başladığında `i` çoktan **son değerine**
   ulaşmıştır. Hepsi aynı kutuya baktığından hepsi son değeri okur.

**Çözüm:** Her tur için yeni bir yerel değişkene `i`'nin o anki değerini kopyala:

```csharp
for (int i = 0; i < 5; i++)
{
    int kopya = i;                 // HER TURDA yeni kutu
    Task.Run(() => Console.WriteLine(kopya));   // her görev kendi kutusuna bakar
}
```

> `foreach` kullanırsan bu sorun olmaz (foreach değişkeni her tur ayrı kutudur).
> Detay: `Examples/05_ClosureProblem.cs`.

### 2) Bir metodun başına `async` yazınca onu asenkron mu yapıyoruz?

**Hayır.** `async` sihirli bir kelime değildir; sadece derleyiciye
*"bu metotta `await` kullanacağım"* der. İşi asıl yapan **`await` + gerçek bir
asenkron işlemdir** (ör. `Task.Delay`, `HttpClient`, dosya/DB işlemleri).

İçinde `await` ile beklenen gerçek bir asenkron iş yoksa, metoda `async` yazsan
da kod baştan sona **senkron** akar (üstelik derleyici uyarı verir).

> `await` ne yapar? "Bu iş bitene kadar bekle, **ama** beklerken çağıran thread'i
> kilitleme — onu serbest bırak." İş bitince metot kaldığı yerden devam eder.
> Detay: `Examples/06_AsyncAwait.cs`.

### 3) `Task.WhenAll` ve diğerleri ne işe yarar?

- **`Task.WhenAll(t1, t2, ...)`** — Verdiğin **tüm** görevler bitene kadar bekler.
  Görevler **aynı anda (paralel)** ilerlediği için toplam süre, en uzun işin
  süresi kadardır (toplamı değil). Sonuç döndüren görevlerde sonuçları dizi olarak verir.
- **`Task.WhenAny(t1, t2, ...)`** — **İlk biten** görevi döndürür. Örn: zaman aşımı
  (timeout) ya da birden çok kaynaktan en hızlı cevabı almak için.
- **`Task.Delay(ms)`** — `Thread.Sleep`'in asenkron hâli; thread'i bloklamadan
  belirtilen süre kadar bekler.

```csharp
// Üç işi ÖNCE başlat (await etme), SONRA hepsini birlikte bekle:
Task a = IndirAsync("A");
Task b = IndirAsync("B");
Task c = IndirAsync("C");
await Task.WhenAll(a, b, c);   // ~en uzun işin süresi kadar sürer
```

> Detay: `Examples/07_WhenAllWhenAny.cs`.

---

## Altın kurallar

1. **I/O için `await`, CPU için `Task.Run`.**
2. **`async all the way`** — bir kez `await` kullandın mı yukarı zincirde hep `await`
   kullan; `.Result` / `.Wait()` yazma (bloklar, deadlock riski).
3. **`async void` yazma** (event handler hariç); `async Task` döndür.
4. Paralel istiyorsan görevleri **önce başlat, sonra `WhenAll` ile bekle**.
