using System.Collections;

SiraliListe liste = new SiraliListe();
liste.Ekle(30, "nisan");
liste.Ekle(10, "mayıs");
liste.Ekle(20, "şubat");

Console.WriteLine($"Eleman sayısı: {liste.ElemanSayisi}");
Console.WriteLine($"Sıralı anahtarlar: {string.Join(", ", liste.Anahtarlar)}");
Console.WriteLine($"Değerler: {string.Join(", ", liste.Degerler)}");

foreach (DictionaryEntry kayit in liste)
    Console.WriteLine($"{kayit.Key}: {kayit.Value} | Hash kodu: {liste.HashUret(kayit.Key)}");

liste.Sil(anahtar: 20);
Console.WriteLine($"20 anahtarı silindi: {string.Join(", ", liste.Anahtarlar)}");
liste.Sil(indeks: 0);
Console.WriteLine($"0. indeks silindi: {string.Join(", ", liste.Anahtarlar)}");

liste.Temizle();
Console.WriteLine($"Temizlendikten sonra eleman sayısı: {liste.ElemanSayisi}");
