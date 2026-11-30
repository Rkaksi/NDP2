using System.Collections;

HashTablo tablo = new HashTablo();
tablo.Ekle(1, "Kalem");
tablo.Ekle(9, "Silgi");
tablo.Ekle(2, "Defter");
tablo.Sil(2);
foreach (DictionaryEntry kayit in tablo)
    Console.WriteLine($"{kayit.Key}: {kayit.Value}");
