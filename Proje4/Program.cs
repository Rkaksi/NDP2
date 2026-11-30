using System.Collections;

HashTablo tablo = new HashTablo();
tablo.Ekle(1, "Kalem");
tablo.Ekle(9, "Silgi");
tablo.Ekle(2, "Defter");

Console.WriteLine($"1'in kova indeksi: {tablo.HashUret(1)}");
Console.WriteLine($"9'un kova indeksi: {tablo.HashUret(9)}");
Console.WriteLine("1 ve 9 aynı kovada ayrı kayıtlar olarak tutulur.");
Console.WriteLine($"Eleman sayısı: {tablo.ElemanSayisi}");
Console.WriteLine($"Anahtarlar: {string.Join(", ", tablo.Anahtarlar)}");
Console.WriteLine($"Değerler: {string.Join(", ", tablo.Degerler)}");

tablo.Sil(1);
Console.WriteLine("1 silindikten sonra kalan kayıtlar:");
foreach (DictionaryEntry kayit in tablo)
    Console.WriteLine($"{kayit.Key}: {kayit.Value}");

tablo.Temizle();
Console.WriteLine($"Temizlendikten sonra eleman sayısı: {tablo.ElemanSayisi}");
