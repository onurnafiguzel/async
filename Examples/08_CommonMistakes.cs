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
